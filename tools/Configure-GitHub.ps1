# Applies the board structure based on the user's Budget App project.
# Deliberately preserves repository/project privacy and existing board items.
. (Join-Path $PSScriptRoot 'GitHubApi.ps1')

$projectId = 'PVT_kwHOAFPpsc4BwQ4B'
$source = Graph 'query { user(login:"clroscott") { projectV2(number:3) { fields(first:50) { nodes { ... on ProjectV2Field { name dataType } ... on ProjectV2SingleSelectField { name dataType options { name color description } } } } views(first:20) { nodes { name fields(first:50) { nodes { ... on ProjectV2Field { name } ... on ProjectV2SingleSelectField { name } ... on ProjectV2IterationField { name } } } } } } } }'
$target = Graph 'query { node(id:"PVT_kwHOAFPpsc4BwQ4B") { ... on ProjectV2 { fields(first:50) { nodes { ... on ProjectV2Field { id name } ... on ProjectV2SingleSelectField { id name options { id name } } ... on ProjectV2IterationField { id name } } } views(first:20) { nodes { id name layout } } } } }'
$fields = @($target.node.fields.nodes)
$status = $fields | Where-Object name -eq 'Status'
$statusNames = @('Feedback', 'Future Ideas', 'Planned', 'Backlog', 'Ready', 'In progress', 'Blocked', 'Testing/Review', 'Done')
$options = foreach ($name in $statusNames) {
    $existing = $status.options | Where-Object { $_.name -ieq $name -or ($name -eq 'Backlog' -and $_.name -eq 'Todo') }
    $sourceName = if ($name -eq 'Feedback') { 'Mikaela Feedback' } else { $name }
    $sourceOption = ($source.user.projectV2.fields.nodes | Where-Object name -eq 'Status').options | Where-Object name -eq $sourceName
    $option = @{ name = $name; color = $sourceOption.color; description = [string]$sourceOption.description }
    if ($existing) { $option.id = $existing.id }
    $option
}
$null = Graph 'mutation($input:UpdateProjectV2FieldInput!) { updateProjectV2Field(input:$input) { projectV2Field { ... on ProjectV2SingleSelectField { id } } } }' @{ input = @{ fieldId = $status.id; singleSelectOptions = @($options) } }

foreach ($name in @('Priority', 'Size', 'Estimate', 'Iteration', 'Start date', 'Target date')) {
    if ($fields.name -contains $name) { continue }
    $inputData = @{ projectId = $projectId; name = $name }
    if ($name -in @('Priority', 'Size')) {
        $inputData.dataType = 'SINGLE_SELECT'
        $inputData.singleSelectOptions = @((($source.user.projectV2.fields.nodes | Where-Object name -eq $name).options) | ForEach-Object { @{ name = $_.name; color = $_.color; description = [string]$_.description } })
    }
    elseif ($name -eq 'Estimate') { $inputData.dataType = 'NUMBER' }
    elseif ($name -eq 'Iteration') {
        $inputData.dataType = 'ITERATION'
        # Empty schedule: match the field without inventing sprint commitments.
        $inputData.iterationConfiguration = @{ startDate = '2026-12-21'; duration = 14; iterations = @() }
    }
    else { $inputData.dataType = 'DATE' }
    $null = Graph 'mutation($input:CreateProjectV2FieldInput!) { createProjectV2Field(input:$input) { projectV2Field { ... on ProjectV2Field { id name } ... on ProjectV2SingleSelectField { id name } ... on ProjectV2IterationField { id name } } } }' @{ input = $inputData }
    Write-Output "Created field: $name"
}

$currentFields = Graph 'query { node(id:"PVT_kwHOAFPpsc4BwQ4B") { ... on ProjectV2 { fields(first:50) { nodes { ... on ProjectV2Field { id name } ... on ProjectV2SingleSelectField { id name } ... on ProjectV2IterationField { id name } } } } } }'
$viewMutation = 'mutation($input:CreateProjectV2ViewInput!) { createProjectV2View(input:$input) { projectV2View { id name } } }'
$existingViews = @($target.node.views.nodes)
foreach ($view in @(
    @{ name='Board'; layout='BOARD_LAYOUT'; filter='' },
    @{ name='Backlog'; layout='TABLE_LAYOUT'; filter='' },
    @{ name='Current iteration'; layout='BOARD_LAYOUT'; filter='iteration:@current' },
    @{ name='Roadmap'; layout='ROADMAP_LAYOUT'; filter='' },
    @{ name='My items'; layout='TABLE_LAYOUT'; filter='assignee:@me' }
)) {
    $existing = $existingViews | Where-Object name -eq $view.name
    if (-not $existing -and $view.name -eq 'Board') { $existing = $existingViews | Where-Object name -eq 'View 1' }
    if ($existing) { $viewId = $existing.id }
    else {
        $created = Graph $viewMutation @{ input = @{ projectId = $projectId; name = $view.name; layout = $view.layout } }
        $viewId = $created.createProjectV2View.projectV2View.id
    }
    $referenceView = $source.user.projectV2.views.nodes | Where-Object name -eq $view.name
    $visibleFields = @($referenceView.fields.nodes | ForEach-Object {
        $fieldName = $_.name
        ($currentFields.node.fields.nodes | Where-Object name -eq $fieldName).id
    })
    $viewInput = @{ viewId=$viewId; name=$view.name; layout=$view.layout; filter=$view.filter }
    if ($view.layout -ne 'ROADMAP_LAYOUT') { $viewInput.configuration = @{visibleFieldIds=$visibleFields} }
    $null = Graph 'mutation($input:UpdateProjectV2ViewInput!) { updateProjectV2View(input:$input) { projectV2View { id name } } }' @{ input = $viewInput }
    Write-Output "Configured view: $($view.name)"
}

$repoId = (gh api repos/clroscott/Animal-RPG --jq .node_id).Trim()
if ($LASTEXITCODE -ne 0) { throw 'Could not resolve Animal RPG repository.' }
$null = Graph 'mutation($project:ID!, $repo:ID!) { linkProjectV2ToRepository(input:{projectId:$project,repositoryId:$repo}) { repository { nameWithOwner } } }' @{ project=$projectId; repo=$repoId }
Write-Output 'Linked Animal RPG project to repository. Privacy unchanged.'
