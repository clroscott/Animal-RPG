param([switch]$Apply, [switch]$Reprioritize)
. (Join-Path $PSScriptRoot 'GitHubApi.ps1')
$projectId = 'PVT_kwHOAFPpsc4BwQ4B'
$plan = @(Get-Content -LiteralPath (Join-Path $projectRoot 'docs/development-backlog.json') -Raw | ConvertFrom-Json)
$keys = @{}
foreach ($task in $plan) {
    if (-not $task.key -or $keys.ContainsKey($task.key)) { throw 'Every task must have a unique stable key.' }
    $keys[$task.key] = $task
    if (-not $task.title -or -not $task.why -or -not $task.evidence -or @($task.acceptance).Count -lt 2 -or -not $task.boundary) {
        throw "Incomplete task: $($task.key)"
    }
}
$visiting = @{}; $visited = @{}
function Visit([string]$Key) {
    if (-not $keys.ContainsKey($Key)) { throw "Unknown dependency: $Key" }
    if ($visiting[$Key]) { throw "Cyclic dependency: $Key" }
    if ($visited[$Key]) { return }
    $visiting[$Key] = $true
    foreach ($dependency in $keys[$Key].dependsOn) { Visit $dependency }
    $visiting[$Key] = $false; $visited[$Key] = $true
}
foreach ($task in $plan) { Visit $task.key }
if (-not $Apply) {
    foreach ($task in $plan) { Write-Output "$($task.key) [$($task.priority) / $($task.status) / $($task.size)] $($task.title)" }
    Write-Output "Validated $($plan.Count) tasks and their dependency graph. No GitHub changes."
    return
}

$fieldsResult = Graph 'query { node(id:"PVT_kwHOAFPpsc4BwQ4B") { ... on ProjectV2 { fields(first:50) { nodes { ... on ProjectV2SingleSelectField { id name options { id name } } } } } } }'
$fields = @($fieldsResult.node.fields.nodes)
foreach ($task in $plan) {
    foreach ($fieldName in @('Status','Priority','Size')) {
        $field = $fields | Where-Object name -eq $fieldName
        if (-not ($field.options | Where-Object name -eq $task.($fieldName.ToLowerInvariant()))) { throw "Unknown $fieldName on $($task.key)" }
    }
}
$items = [System.Collections.Generic.List[object]]::new()
$cursor = $null
do {
    $page = Graph 'query($after:String) { node(id:"PVT_kwHOAFPpsc4BwQ4B") { ... on ProjectV2 { items(first:100,after:$after) { pageInfo { hasNextPage endCursor } nodes { id content { __typename ... on DraftIssue { id title body } ... on Issue { title } ... on PullRequest { title } } } } } } }' @{after=$cursor}
    foreach ($item in $page.node.items.nodes) { $items.Add($item) }
    $cursor = $page.node.items.pageInfo.endCursor
} while ($page.node.items.pageInfo.hasNextPage)

# Preflight every match before mutating: preserve unrelated cards and never guess
# which duplicate draft the user intended. Existing starter titles are migration keys.
$matchesByKey = @{}
foreach ($task in $plan) {
    $marker = "<!-- animal-rpg-plan:$($task.key) -->"
    $matches = @($items | Where-Object {
        $_.content.__typename -eq 'DraftIssue' -and (
            ([string]$_.content.body).Contains($marker) -or $_.content.title -eq $task.title -or
            ($task.existingTitle -and $_.content.title -eq $task.existingTitle))
    })
    if ($matches.Count -gt 1) { throw "Ambiguous board drafts for $($task.key); resolve duplicates before applying." }
    if ($matches.Count -eq 1) { $matchesByKey[$task.key] = $matches[0] }
}

$receipt = @()
foreach ($task in $plan) {
    $marker = "<!-- animal-rpg-plan:$($task.key) -->"
    $dependencies = if (@($task.dependsOn).Count) { $task.dependsOn -join ', ' } else { 'None' }
    $acceptanceText = @($task.acceptance | ForEach-Object { "- [ ] $_" }) -join "`n"
    $body = @(
        "**Plan key:** $($task.key)", "**Stage:** $($task.stage)", "**Depends on:** $dependencies", '',
        "**Why:** $($task.why)", '', "**Code/design evidence:** $($task.evidence)", '', '### Acceptance',
        $acceptanceText, '', "**Design boundary:** $($task.boundary)", '',
        'Planning defaults and dependencies are in docs/development-backlog.json; decisions remain governed by the living design and session notes.', '', $marker
    ) -join "`n"
    $existing = $matchesByKey[$task.key]
    if ($existing) {
        $itemId = $existing.id; $draftId = $existing.content.id
        if ($existing.content.title -ne $task.title -or $existing.content.body -ne $body) {
            $null = Graph 'mutation($input:UpdateProjectV2DraftIssueInput!) { updateProjectV2DraftIssue(input:$input) { draftIssue { id } } }' @{input=@{draftIssueId=$draftId; title=$task.title; body=$body}}
        }
    }
    else {
        $created = Graph 'mutation($input:AddProjectV2DraftIssueInput!) { addProjectV2DraftIssue(input:$input) { projectItem { id content { ... on DraftIssue { id } } } } }' @{input=@{projectId=$projectId; title=$task.title; body=$body}}
        $itemId = $created.addProjectV2DraftIssue.projectItem.id; $draftId = $created.addProjectV2DraftIssue.projectItem.content.id
    }
    if (-not $existing -or $Reprioritize) {
        foreach ($fieldName in @('Status','Priority','Size')) {
            $field = $fields | Where-Object name -eq $fieldName
            $option = $field.options | Where-Object name -eq $task.($fieldName.ToLowerInvariant())
            $null = Graph 'mutation($input:UpdateProjectV2ItemFieldValueInput!) { updateProjectV2ItemFieldValue(input:$input) { projectV2Item { id } } }' @{input=@{projectId=$projectId; itemId=$itemId; fieldId=$field.id; value=@{singleSelectOptionId=$option.id}}}
        }
    }
    $receipt += @{key=$task.key; itemId=$itemId; draftId=$draftId; created=(-not $existing)}
    Write-Output "$($task.key): $($task.title)"
}
$receipt | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $payloadDir 'development-sync.json') -Encoding utf8
Write-Output "Synced $($plan.Count) plan drafts. Existing priorities/statuses changed only when -Reprioritize was supplied."
