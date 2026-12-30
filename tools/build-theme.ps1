param(
    [string]$GameRoot = 'E:\game\GDAkk\Koikatu',
    [string]$OutDir = '',
    [switch]$Deploy
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrEmpty($OutDir)) { $OutDir = Join-Path $root 'out' }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$csc = Join-Path $root '_tools\roslyn\tasks\net472\csc.exe'
if (-not (Test-Path $csc)) { throw "csc not found: $csc" }

$managed = Join-Path $GameRoot 'CharaStudio_Data\Managed'
$core = Join-Path $GameRoot 'BepInEx\core'
$hostPlugin = Join-Path $OutDir 'KK_SceneBrowser.dll'
$themeSrc = Join-Path $root 'src\KK_SceneBrowser.EndfieldTheme'
$tokens = Join-Path $themeSrc 'tokens.json'
foreach ($p in @($csc, $hostPlugin, $tokens)) { if (-not (Test-Path $p)) { throw "missing: $p" } }

$refNames = @(
    "$managed\mscorlib.dll",
    "$managed\System.dll",
    "$managed\System.Core.dll",
    "$managed\UnityEngine.dll",
    "$core\BepInEx.dll",
    $hostPlugin
)
foreach ($r in $refNames) { if (-not (Test-Path $r)) { throw "missing reference: $r" } }

$out = Join-Path $OutDir 'KK_SceneBrowser.EndfieldTheme.dll'
$args = @('/nologo', '/noconfig', '/target:library', '/nostdlib+', '/langversion:11', '/optimize+',
    '/debug:portable', "/out:$out", "/resource:$tokens,EndfieldTheme.tokens.json") + ($refNames | ForEach-Object { "/r:$_" }) + (Join-Path $themeSrc 'EndfieldThemePlugin.cs')

& $csc @args
if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }
Write-Host "OK -> $out"

if ($Deploy) {
    $plugins = Join-Path (Join-Path $GameRoot 'BepInEx\plugins') 'KK_SceneBrowser'
    New-Item -ItemType Directory -Force -Path $plugins | Out-Null
    $target = Join-Path $plugins 'KK_SceneBrowser.EndfieldTheme.dll'
    if (Test-Path $target) {
        $bak = "$target.bak_" + (Get-Date -Format 'yyyyMMdd_HHmmss')
        Copy-Item $target $bak -Force
        Write-Host "backup -> $bak"
    }
    Copy-Item $out $target -Force
    Write-Host "deployed -> $target"
}
