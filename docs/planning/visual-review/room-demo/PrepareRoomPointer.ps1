# Called by PrepareRoomSmoke.ps1 after the smoke adapter is installed.
param([Parameter(Mandatory)][string]$Project)
$ErrorActionPreference='Stop'
$src=Join-Path $Project 'Assets/Scripts/Survival'
$file="$src/DayOneSurvivalView.cs"
$view=Get-Content $file -Raw
if (!(Test-Path "$src/RoomSmoke.cs") -or !$view.Contains('private void OnGUI()')) { throw 'Expected prepared smoke project' }
$view.Replace('private void OnGUI()', 'private void DrawPlayer()') | Set-Content $file
Copy-Item "$PSScriptRoot/RoomPointer.cs" "$src/RoomPointer.cs"
# Unity recalculates mousePosition from the OS cursor when GUI.matrix changes.
foreach ($name in 'RoomReview','RoomCan','RoomMeals','RoomMorning') {
    $path="$src/$name.cs"
    $code=Get-Content $path -Raw
    $pattern='(?s)GUI\.matrix = Matrix4x4\.TRS\(.*?;'
    if ([regex]::Matches($code,$pattern).Count -ne 1) { throw "Expected one room transform in $name" }
    $code=$code.Replace('GUI.EndScrollView();', 'GUI.EndScrollView(); Downfall.Survival.DayOneSurvivalView.MapPointer();')
    ($code -replace $pattern, '$0 Downfall.Survival.DayOneSurvivalView.MapPointer();').TrimEnd() | Set-Content $path
}
