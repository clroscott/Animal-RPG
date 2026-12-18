param(
    [ValidateSet('Game', 'Editor', 'Check')]
    [string]$Mode = 'Game',
    [string]$GodotPath
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $projectRoot
try {
    if ($Mode -eq 'Check') {
        dotnet run --project Checks/AnimalRPG.Checks.csproj
        if ($LASTEXITCODE -ne 0) { throw 'Character rule checks failed.' }
    }
    if (-not $GodotPath) {
        $portableEditor = Get-ChildItem -LiteralPath '.tools/godot' -Recurse -Filter '*_console.exe' -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($portableEditor) { $GodotPath = $portableEditor.FullName }
        else {
            $onPath = Get-Command godot,godot4 -ErrorAction SilentlyContinue | Select-Object -First 1
            if ($onPath) { $GodotPath = $onPath.Source }
        }
    }
    if (-not $GodotPath -or -not (Test-Path -LiteralPath $GodotPath)) {
        throw 'Godot .NET editor not found. Pass -GodotPath with its executable path, or extract it under .tools/godot.'
    }
    dotnet build AnimalRPG.csproj --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Godot C# build failed.' }
    if ($Mode -eq 'Editor') { & $GodotPath --path $projectRoot --editor }
    elseif ($Mode -eq 'Check') {
        New-Item -ItemType Directory -Path 'artifacts' -Force | Out-Null
        & $GodotPath --headless --log-file artifacts/godot-smoke.log --path $projectRoot -- --smoke-test
        if ($LASTEXITCODE -ne 0) { throw 'Character creator smoke test failed.' }
        & $GodotPath --headless --log-file artifacts/lineage-lab-smoke.log --path $projectRoot -- --lineage-lab --smoke-test
    }
    else { & $GodotPath --path $projectRoot }
    if ($LASTEXITCODE -ne 0) { throw "Godot exited with code $LASTEXITCODE." }
}
finally { Pop-Location }
