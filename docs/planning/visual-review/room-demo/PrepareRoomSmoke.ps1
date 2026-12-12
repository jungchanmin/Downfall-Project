# Run on the prepared review copy only. Never distribute this build.
param([Parameter(Mandatory)][string]$Project)
$ErrorActionPreference='Stop'
$src=Join-Path $Project 'Assets/Scripts/Survival'
$file="$src/DayOneSurvivalView.cs"
$view=Get-Content $file -Raw
if (!$view.Contains('roomView.DrawCan(') -or !$view.Contains('public sealed class DayOneSurvivalView')) { throw 'Expected fresh review project' }
$view.Replace('sealed class DayOneSurvivalView','sealed partial class DayOneSurvivalView').Replace('() => unifiedCan.Resolve(eventDice)', '() => unifiedCan.Resolve(new TestDice(successCase ? 6 : 5))') | Set-Content $file
$file="$src/RoomReview.cs"
$room=Get-Content $file -Raw
$room.Replace('return GUI.Button(rect,GUIContent.none,GUIStyle.none);', @"
if (Downfall.Survival.DayOneSurvivalView.PointerMode) return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        return (title != "식량 1 지급" || (rect.y > 400) == Downfall.Survival.DayOneSurvivalView.secondRow)
            && Downfall.Survival.DayOneSurvivalView.Consume(title);
"@) | Set-Content $file
Copy-Item "$PSScriptRoot/RoomSmoke.cs" "$src/RoomSmoke.cs"
& "$PSScriptRoot/PrepareRoomPointer.ps1" -Project $Project
