<#
.SYNOPSIS
Builds and packs Spkl.OnPrem, Spkl.OnPrem.Attributes and Spkl.OnPrem.Templates,
and zips the web resources kit spkl-webresources-<Version>.zip.

.DESCRIPTION
The version comes from <Version> in Directory.Build.props. The template's references to
Spkl.OnPrem and Spkl.OnPrem.Attributes must use the same version, otherwise packing stops.

.PARAMETER OutputDirectory
Folder the .nupkg files and the web resources kit zip are written to.
#>
param(
    [Parameter(Mandatory = $true)][string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

function Invoke-DotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($args -join ' ') failed with exit code $LASTEXITCODE" }
}

$version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props'))).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw 'No <Version> in Directory.Build.props.' }

$templateReferences = Get-ChildItem (Join-Path $root 'templates\solution') -Recurse -Filter '*.csproj' |
    Select-String -Pattern '<PackageReference Include="(Spkl\.OnPrem(\.Attributes)?)" Version="([^"]+)"'
$mismatches = $templateReferences | Where-Object { $_.Matches[0].Groups[3].Value -ne $version }
if ($mismatches) {
    throw "Template package versions differ from $version in Directory.Build.props:`n$($mismatches -join "`n")"
}

Write-Host "Packing version $version to $OutputDirectory"

Invoke-DotNet build (Join-Path $root 'spkl\CrmSvcUtilFilteringService') -c Release
Invoke-DotNet pack (Join-Path $root 'spkl\spkl\spkl.csproj') -c Release -o $OutputDirectory `
    '-p:NuspecFile=Package\spkl.nuspec' '-p:NuspecBasePath=Package' "-p:NuspecProperties=version=$version"
Invoke-DotNet pack (Join-Path $root 'spkl\Spkl.Attributes') -c Release -o $OutputDirectory
Invoke-DotNet pack (Join-Path $root 'templates\Spkl.OnPrem.Templates.csproj') -c Release -o $OutputDirectory

$kitName = "spkl-webresources-$version"
$kitDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ([System.IO.Path]::GetRandomFileName())
$toolDirectory = Join-Path $kitDirectory '.spkl'
$binDirectory = Join-Path $root 'spkl\spkl\bin\Release\net48'

Write-Host "Creating $kitName.zip"
New-Item -ItemType Directory -Path $toolDirectory -Force | Out-Null
Get-ChildItem (Join-Path $root 'kits\webresources') -Force | Copy-Item -Destination $kitDirectory -Recurse -Force
Copy-Item (Join-Path $root 'MIT-License.txt') $kitDirectory
Get-ChildItem $binDirectory -Recurse -File -Include '*.exe', '*.dll', '*.config' | ForEach-Object {
    $target = Join-Path $toolDirectory $_.FullName.Substring($binDirectory.Length + 1)
    New-Item -ItemType Directory -Path (Split-Path $target) -Force | Out-Null
    Copy-Item $_.FullName $target
}
if (-not (Test-Path (Join-Path $toolDirectory 'spkl.exe'))) { throw "spkl.exe not found in $binDirectory" }

Add-Type -AssemblyName System.IO.Compression.FileSystem
$kitZip = Join-Path (Resolve-Path $OutputDirectory) "$kitName.zip"
if (Test-Path $kitZip) { Remove-Item $kitZip }
[System.IO.Compression.ZipFile]::CreateFromDirectory($kitDirectory, $kitZip)
Remove-Item $kitDirectory -Recurse -Force
