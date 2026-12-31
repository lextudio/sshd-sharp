#!/usr/bin/env pwsh
# Converts Apache MINA SSHD to C#: into SshdSharp/, one folder for each namespace, and SshdSharp/resources. Needs git, a JDK 25 and the
# converter, a checkout of https://github.com/lextudio/sharpen beside this one.
#
#   gen/convert.ps1 [-Sharpen folder]
#
# sources.json names the commit of MINA SSHD, what is left out of it (leftOut), what has a counterpart written in C# in SshdSharp/own (replaced)
# and the libraries it is compiled with, from Maven Central. sshd.patch holds the changes of the Java sources, stubs/ the Java side of what
# exists in C# only. The work is done in gen/work.
param([string]$Sharpen = "$PSScriptRoot/../../sharpen")
$ErrorActionPreference = 'Stop'
Import-Module "$Sharpen/converter/Converter.psm1" -Force
$work = "$PSScriptRoot/work"
$target = [IO.Path]::GetFullPath("$PSScriptRoot/../SshdSharp")
$sources = [IO.File]::ReadAllText("$PSScriptRoot/sources.json") | ConvertFrom-Json

$library = "$work/library"
Clear-Folder $library
foreach ($jar in Get-Jars $sources.libraries "$work/libraries") {
    # The converter reads the classes from a folder.
    [IO.Compression.ZipFile]::ExtractToDirectory($jar, $library, $true)
}

Get-Sources $sources.repository $sources.commit "$PSScriptRoot/sshd.patch" "$work/sshd"
# All modules go into one folder of sources.
Clear-Folder "$work/java"
foreach ($module in $sources.modules) { Copy-Folder "$work/sshd/$module/src/main/java" "$work/java" '*.java' }
foreach ($file in [IO.Directory]::GetFiles("$work/java", 'package-info.java', [IO.SearchOption]::AllDirectories)) { [IO.File]::Delete($file) }
Remove-Listed "$work/java/org/apache/sshd" $sources.leftOut
Copy-Folder "$PSScriptRoot/stubs" "$work/java" '*.java'

# With properties for getters and setters, as C# has them.
Convert-Java "$work/java" $library @{ 'org.apache.sshd' = 'SshdSharp' } "$work/cs" @() 'org.apache.sshd'
Remove-Listed "$work/cs/org/apache/sshd" $sources.replaced.ForEach({ [IO.Path]::ChangeExtension($_, '.cs') })

foreach ($folder in [IO.Directory]::GetDirectories($target, 'SshdSharp*') + "$target/resources") { if ([IO.Directory]::Exists($folder)) { [IO.Directory]::Delete($folder, $true) } }
Copy-Converted "$work/cs" $target
foreach ($module in 'sshd-common', 'sshd-core') { Copy-Folder "$work/sshd/$module/src/main/filtered-resources/org" "$target/resources/org" '*' }
$file = "$target/resources/org/apache/sshd/sshd-version.properties"
[IO.File]::WriteAllText($file, [IO.File]::ReadAllText($file).Replace('${pom.version}', $sources.version).Replace('${pom.groupId}', 'org.apache.sshd').Replace('${pom.artifactId}', 'sshd-common'))
Write-Host "$([IO.Directory]::GetFiles($target, '*.cs', [IO.SearchOption]::AllDirectories).Length) files in $target"
