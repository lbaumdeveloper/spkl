<#
.SYNOPSIS
Runs a spkl web resource task against the spkl.json in this folder, using the spkl.exe in .spkl.

.PARAMETER Task
webresources, download-webresources, get-webresources or whoami.

.PARAMETER Profile
Optional spkl.json profile.

.PARAMETER Connection
Optional connection string. Defaults to $env:SPKL_CONNECTION; when empty spkl shows the interactive login.

.PARAMETER DryRun
webresources only: show what would be created and updated without writing anything.

.PARAMETER Prefix
get-webresources only: publisher prefix, e.g. new.

.PARAMETER Overwrite
download-webresources only: overwrite existing local files.
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('webresources', 'download-webresources', 'get-webresources', 'whoami')]
    [string]$Task,
    [string]$Profile,
    [string]$Connection = $env:SPKL_CONNECTION,
    [switch]$DryRun,
    [string]$Prefix,
    [switch]$Overwrite
)

$ErrorActionPreference = 'Stop'

$spkl = Join-Path $PSScriptRoot '.spkl\spkl.exe'
if (-not (Test-Path $spkl)) {
    throw "spkl.exe not found in $(Split-Path $spkl). Copy the complete .spkl folder from the spkl-webresources zip."
}

$configPath = Join-Path $PSScriptRoot 'spkl.json'
if (-not (Test-Path $configPath)) {
    throw "spkl.json not found in $PSScriptRoot."
}

$config = Get-Content $configPath -Raw | ConvertFrom-Json
foreach ($entry in @($config.webresources)) {
    if (-not $entry) { continue }
    if ($entry.solution -eq '<SolutionUniqueName>') {
        throw "Set 'solution' in $configPath to the unique name of your solution."
    }
    $root = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, "$($entry.root)")).TrimEnd('\', '/')
    $toolFolder = Join-Path $PSScriptRoot '.spkl'
    if ($toolFolder.StartsWith($root + [System.IO.Path]::DirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "'root' $($entry.root) in $configPath contains the .spkl folder. Point it to the sub-folder that holds the web resources, e.g. WebResources\."
    }
}

Write-Host "Using $spkl"

$arguments = @($Task, $PSScriptRoot)
if ($Connection) { $arguments += $Connection }
if ($Profile) { $arguments += "/p:$Profile" }
if ($DryRun) { $arguments += '/dry-run' }
if ($Prefix) { $arguments += "/s:$Prefix" }
if ($Overwrite) { $arguments += '/o' }

& $spkl @arguments
exit $LASTEXITCODE
