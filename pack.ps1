#!/usr/bin/env pwsh
# Makes the package in artifacts/packages: pack.ps1 [-Tag v1.0.0]
param([string]$Tag)

$ErrorActionPreference = 'Stop'
$output = "$PSScriptRoot/artifacts/packages"
if ([IO.Directory]::Exists($output)) { [IO.Directory]::Delete($output, $true) }
dotnet pack "$PSScriptRoot/SshdSharp/SshdSharp.csproj" -c Release -o $output '-nologo' '-v:q'
if ($LASTEXITCODE -ne 0) { throw 'The package was not made.' }
$version = ([xml][IO.File]::ReadAllText("$PSScriptRoot/Directory.Build.props")).SelectSingleNode('//Version').InnerText
if ($Tag -and $Tag -cne "v$version") { throw "The tag $Tag is not that of version $version." }
foreach ($file in [IO.Directory]::GetFiles($output, '*.nupkg')) {
    if (-not [IO.File]::Exists([IO.Path]::ChangeExtension($file, '.snupkg'))) { throw "$file has no symbols." }
    "$([IO.Path]::GetFileName($file)): $([Math]::Round([IO.FileInfo]::new($file).Length / 1KB)) KB"
}
