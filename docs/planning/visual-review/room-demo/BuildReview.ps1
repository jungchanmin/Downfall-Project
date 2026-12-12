# Run under PowerShell 7 with a prepared disposable Unity project.
param(
    [Parameter(Mandatory)][ValidateSet('Playable','AutomatedTest')][string]$Channel,
    [Parameter(Mandatory)][string]$Builds,
    [Parameter(Mandatory)][string]$Project,
    [string]$Unity='C:/Program Files/Unity/Hub/Editor/6000.3.28f1/Editor/Unity.exe',
    [switch]$InstallStaged
)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Builds)
if ((Split-Path $root -Leaf) -ne 'Builds') { throw 'Expected Builds directory' }
$stage=Join-Path $root ".stage-$Channel"
$target=Join-Path $root $Channel
$archive=Join-Path $root Archive
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$src=Join-Path $Project Assets/Scripts/Survival
if (!(Test-Path "$src/RoomMorning.cs") -or ((Test-Path "$src/RoomPointer.cs") -ne ($Channel -eq 'AutomatedTest')) -or
    ((Test-Path "$src/RoomSmoke.cs") -ne ($Channel -eq 'AutomatedTest'))) { throw 'Wrong review project' }
foreach ($path in $root,$stage,$target,$archive) {
    if ((Test-Path -LiteralPath $path) -and ((Get-Item -LiteralPath $path).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Refusing linked folder $path"
    }
}
if (!$InstallStaged) {
    [IO.Directory]::CreateDirectory($root) | Out-Null
    if (Test-Path -LiteralPath $stage) { throw "Inspect existing stage $stage" }
    $log=Join-Path $root "$Channel-$stamp.log"
    & $Unity -batchmode -nographics -quit -projectPath $Project -executeMethod DownfallDevelopmentBuild.BuildDayOneWindows -downfallBuildOutput "$stage/Downfall.exe" -logFile $log | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Unity build failed. See $log" }
}
foreach ($file in 'Downfall.exe','UnityPlayer.dll','Downfall_Data/boot.config','Downfall_Data/Managed/Downfall.Survival.dll') {
    if (!(Test-Path -LiteralPath "$stage/$file" -PathType Leaf)) { throw "Missing $file" }
}
if (Select-String -Path "$stage/Downfall_Data/boot.config" -Pattern 'player-connection-|wait-for-native-debugger=1|profiler-enable=1') {
    throw 'Player connection or debugging is enabled'
}
$assembly=[Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes("$stage/Downfall_Data/Managed/Downfall.Survival.dll"))
if ($assembly.Contains('successCase') -ne ($Channel -eq 'AutomatedTest') -or ($assembly.Contains('pendingInput') -ne ($Channel -eq 'AutomatedTest'))) { throw 'Unexpected player assembly' }
[IO.Directory]::CreateDirectory($archive) | Out-Null
$backup=Join-Path $archive "$Channel-$stamp"
if (Test-Path -LiteralPath $target) {
    if (!(Test-Path -LiteralPath "$target/Downfall.exe")) { throw 'Unexpected existing destination' }
    if (Get-Process Downfall -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq (Join-Path $target Downfall.exe) }) { throw "Close $Channel first" }
    [IO.Compression.ZipFile]::CreateFromDirectory($target,"$backup.zip")
    [IO.Directory]::Move($target,$backup)
}
try { [IO.Directory]::Move($stage,$target) }
catch {
    if (Test-Path -LiteralPath $backup) { [IO.Directory]::Move($backup,$target) }
    throw
}
Write-Output "$target/Downfall.exe"
