$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$payloadDir = Join-Path $projectRoot 'artifacts/github-setup'
New-Item -ItemType Directory -Path $payloadDir -Force | Out-Null

function Graph([string]$Query, [hashtable]$Variables = @{}) {
    $payload = Join-Path $payloadDir 'request.json'
    @{ query = $Query; variables = $Variables } | ConvertTo-Json -Depth 30 | Set-Content -LiteralPath $payload -Encoding utf8
    $raw = gh api graphql --input $payload
    if ($LASTEXITCODE -ne 0) { throw 'GitHub GraphQL operation failed.' }
    $result = $raw | ConvertFrom-Json
    if ($result.errors) { throw ($result.errors | ConvertTo-Json -Depth 10) }
    return $result.data
}
