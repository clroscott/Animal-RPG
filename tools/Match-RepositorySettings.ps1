param([switch]$MakePublic)
. (Join-Path $PSScriptRoot 'GitHubApi.ps1')

function Rest([string]$Method, [string]$Endpoint, $Body = $null) {
    $arguments = @('api', '--method', $Method, $Endpoint)
    if ($null -ne $Body) {
        $payload = Join-Path $payloadDir 'repository-request.json'
        $Body | ConvertTo-Json -Depth 30 | Set-Content -LiteralPath $payload -Encoding utf8
        $arguments += @('--input', $payload)
    }
    $raw = gh @arguments
    if ($LASTEXITCODE -ne 0) { throw "GitHub REST operation failed: $Method $Endpoint" }
    if ($raw) { return ($raw | ConvertFrom-Json) }
}

$reference = Rest GET 'repos/clroscott/BudgetApp'
$target = Rest GET 'repos/clroscott/Animal-RPG'
if ($target.visibility -ne 'public') {
    if (-not $MakePublic) { throw 'Animal RPG must be public for this setup. Pass -MakePublic only with explicit authorization.' }
    gh repo edit clroscott/Animal-RPG --visibility public --accept-visibility-change-consequences
    if ($LASTEXITCODE -ne 0) { throw 'Repository visibility change failed.' }
    Write-Output 'Animal RPG repository is now public.'
}

$settings = @{}
foreach ($name in @('has_issues','has_projects','has_wiki','has_discussions','allow_squash_merge','allow_merge_commit',
    'allow_rebase_merge','allow_auto_merge','allow_update_branch','delete_branch_on_merge','web_commit_signoff_required',
    'squash_merge_commit_title','squash_merge_commit_message','merge_commit_title','merge_commit_message')) {
    $settings[$name] = $reference.$name
}
$null = Rest PATCH 'repos/clroscott/Animal-RPG' $settings
$security = @{}
foreach ($name in @('secret_scanning','secret_scanning_push_protection','secret_scanning_non_provider_patterns','secret_scanning_validity_checks')) {
    if ($reference.security_and_analysis.$name) { $security[$name] = @{status=$reference.security_and_analysis.$name.status} }
}
$null = Rest PATCH 'repos/clroscott/Animal-RPG' @{security_and_analysis=$security}
$null = Rest PUT 'repos/clroscott/Animal-RPG/vulnerability-alerts'
$null = Rest PUT 'repos/clroscott/Animal-RPG/automated-security-fixes'

$actions = Rest GET 'repos/clroscott/BudgetApp/actions/permissions'
$null = Rest PUT 'repos/clroscott/Animal-RPG/actions/permissions' @{enabled=$actions.enabled; allowed_actions=$actions.allowed_actions; sha_pinning_required=$actions.sha_pinning_required}
$workflow = Rest GET 'repos/clroscott/BudgetApp/actions/permissions/workflow'
$null = Rest PUT 'repos/clroscott/Animal-RPG/actions/permissions/workflow' @{default_workflow_permissions=$workflow.default_workflow_permissions; can_approve_pull_request_reviews=$workflow.can_approve_pull_request_reviews}

$sourceRule = Rest GET 'repos/clroscott/BudgetApp/rulesets/18154143'
$rule = @{name=$sourceRule.name; target=$sourceRule.target; enforcement=$sourceRule.enforcement;
    conditions=$sourceRule.conditions; rules=@($sourceRule.rules); bypass_actors=@($sourceRule.bypass_actors)}
$existing = @(Rest GET 'repos/clroscott/Animal-RPG/rulesets') | Where-Object name -eq $rule.name
if ($existing) { $applied = Rest PUT "repos/clroscott/Animal-RPG/rulesets/$($existing.id)" $rule }
else { $applied = Rest POST 'repos/clroscott/Animal-RPG/rulesets' $rule }
$rule | ConvertTo-Json -Depth 30 | Set-Content -LiteralPath (Join-Path $projectRoot '.github/main-ruleset.json') -Encoding utf8
Write-Output "Matched repository settings, security features and Actions permissions. Active ruleset: $($applied.id)"
