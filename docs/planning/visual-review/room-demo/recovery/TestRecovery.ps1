# PowerShell 7 and .NET 11 SDK. No Unity project or player data is modified.
param([Parameter(Mandatory)][string]$Repository)
$ErrorActionPreference='Stop'
$rev='386b70ec126587a4bd13438c254471983f673c78'
$work=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ("df-recovery-"+[guid]::NewGuid()))
Write-Output $work.FullName
$src='UnityProject/Assets/Scripts'
git -C $Repository archive --format=zip "--output=$work/input.zip" $rev "$src/Check" "$src/Survival/CanInPocketPrototype.cs" "$src/Survival/EventOutcomeHistoryPrototype.cs"
if ($LASTEXITCODE) {throw 'Missing review snapshot or sources'}
Expand-Archive "$work/input.zip" $work.FullName
Copy-Item "$PSScriptRoot/RecoveryTrial.cs" $work.FullName
@"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
</Project>
"@ | Set-Content "$work/Trial.csproj"
'<configuration><packageSources><clear /></packageSources></configuration>' | Set-Content "$work/NuGet.Config"
dotnet build "$work/Trial.csproj" --configuration Release --nologo --verbosity quiet
if ($LASTEXITCODE) { throw 'Trial compile failed' }
& "$work/bin/Release/net11.0/Trial.exe"
if ($LASTEXITCODE) { throw 'Recovery trial failed' }
