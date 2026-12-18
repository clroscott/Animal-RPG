# Adds missing starter drafts only. Re-running never resets an existing item's status.
. (Join-Path $PSScriptRoot 'GitHubApi.ps1')
$projectId = 'PVT_kwHOAFPpsc4BwQ4B'
$state = Graph 'query { node(id:"PVT_kwHOAFPpsc4BwQ4B") { ... on ProjectV2 { items(first:100) { pageInfo { hasNextPage } nodes { id content { ... on DraftIssue { title } ... on Issue { title } ... on PullRequest { title } } } } fields(first:50) { nodes { ... on ProjectV2SingleSelectField { id name options { id name } } } } } } }'
if ($state.node.items.pageInfo.hasNextPage) { throw 'Board has more than 100 items; paginate before seeding.' }
$backlog = Get-Content -LiteralPath (Join-Path $projectRoot 'docs/starter-backlog.json') -Raw | ConvertFrom-Json
foreach ($task in $backlog) {
    if ($state.node.items.nodes.content.title -contains $task.title) { Write-Output "Already exists: $($task.title)"; continue }
    $draft = Graph 'mutation($input:AddProjectV2DraftIssueInput!) { addProjectV2DraftIssue(input:$input) { projectItem { id } } }' @{ input = @{ projectId = $projectId; title = $task.title; body = $task.body } }
    $itemId = $draft.addProjectV2DraftIssue.projectItem.id
    foreach ($fieldName in @('Status', 'Priority', 'Size')) {
        $field = $state.node.fields.nodes | Where-Object name -eq $fieldName
        $option = $field.options | Where-Object name -eq $task.($fieldName.ToLowerInvariant())
        if (-not $option) { throw "Missing board option: $fieldName" }
        $null = Graph 'mutation($input:UpdateProjectV2ItemFieldValueInput!) { updateProjectV2ItemFieldValue(input:$input) { projectV2Item { id } } }' @{ input = @{ projectId = $projectId; itemId = $itemId; fieldId = $field.id; value = @{ singleSelectOptionId = $option.id } } }
    }
    Write-Output "Added: $($task.title) [$($task.status)]"
}
