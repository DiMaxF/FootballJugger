param(
    [Parameter(Mandatory = $true)]
    [string]$BuildDir
)
$ErrorActionPreference = "Stop"
$srcIndex = Join-Path $BuildDir "index.html"
$srcBuild = Join-Path $BuildDir "Build"
if (-not (Test-Path $srcIndex)) { throw "Нет index.html в $BuildDir" }
if (-not (Test-Path $srcBuild)) { throw "Нет папки Build в $BuildDir" }
$dst = Join-Path $PSScriptRoot "app\src\main\assets\game"
if (Test-Path $dst) { Remove-Item $dst -Recurse -Force }
New-Item $dst -ItemType Directory | Out-Null
Copy-Item $srcIndex $dst
Copy-Item $srcBuild (Join-Path $dst "Build") -Recurse
$streaming = Join-Path $BuildDir "StreamingAssets"
if (Test-Path $streaming) { Copy-Item $streaming (Join-Path $dst "StreamingAssets") -Recurse }
Write-Output "Скопировано в $dst"
