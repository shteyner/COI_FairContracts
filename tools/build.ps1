param(
    [string]$GameRoot = "C:\Program Files (x86)\Steam\steamapps\common\Captain of Industry",
    [switch]$Deploy
)

$ErrorActionPreference = "Stop"
$project = Split-Path -Parent $PSScriptRoot
$managed = Join-Path $GameRoot "Captain of Industry_Data\Managed"
$vswhere = "C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild/**/Bin/MSBuild.exe'
if (-not $msbuild) { throw "Visual Studio Build Tools were not found" }
$csc = Join-Path (Split-Path -Parent $msbuild) "Roslyn\csc.exe"
if (-not (Test-Path $csc)) { throw "Roslyn compiler not found: $csc" }

$outDir = Join-Path $project "bin\Release\net48"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$references = @(
    "Mafi.dll", "Mafi.Core.dll", "netstandard.dll", "System.dll", "System.Core.dll"
) | ForEach-Object { "-reference:$(Join-Path $managed $_)" }
$sources = Get-ChildItem -Path $project -Filter "*.cs" | ForEach-Object { $_.FullName }
$arguments = @(
    "-nologo", "-target:library", "-langversion:latest", "-optimize+",
    "-out:$(Join-Path $outDir 'FairContracts.dll')"
) + $references + $sources
& $csc $arguments
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }

$dist = Join-Path $project "dist\FairContracts"
if (Test-Path $dist) { Remove-Item -Recurse -Force $dist }
New-Item -ItemType Directory -Force -Path $dist | Out-Null
Copy-Item (Join-Path $outDir "FairContracts.dll") $dist
Copy-Item (Join-Path $project "manifest.json") $dist
Copy-Item (Join-Path $project "thumbnail.png") $dist

if ($Deploy) {
    $installed = Join-Path $env:APPDATA "Captain of Industry\Mods\FairContracts"
    New-Item -ItemType Directory -Force -Path $installed | Out-Null
    Copy-Item (Join-Path $dist "*") $installed -Recurse -Force
    Write-Host "Installed FairContracts. Restart the game to load it."
}
Write-Host "Built: $(Join-Path $outDir 'FairContracts.dll')"
