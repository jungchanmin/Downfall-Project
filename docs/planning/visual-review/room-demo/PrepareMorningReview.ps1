param([Parameter(Mandatory)][string]$Repository,[Parameter(Mandatory)][string]$Destination)
$ErrorActionPreference='Stop'
# Export only the tested survival snapshot to a new folder.
$root=New-Item -ItemType Directory -Path $Destination
git -C $Repository archive --format=zip "--output=$root/source.zip" 386b70ec126587a4bd13438c254471983f673c78 UnityProject
if ($LASTEXITCODE) { throw 'Fetch the #60 commit before preparing this review.' }
Expand-Archive "$root/source.zip" $root.FullName
$assets="$root/UnityProject/Assets"
$stream=New-Item -ItemType Directory "$assets/StreamingAssets"
foreach ($file in 'avatars','people','walk','interior','kitchen','quiet-room','quiet-kitchen','omen-room','omen-kitchen') {
    Copy-Item "$PSScriptRoot/$file.png" $stream.FullName
}
$room=Get-Content "$PSScriptRoot/RoomReview.cs" -Raw
$room=$room.Replace('void OnGUI()', 'public void Draw(System.Action beginMeals)').Replace('if (Button(new Rect(1660,965,210,65),"시연 종료")) Application.Quit();','if (Button(new Rect(1660,965,210,65),"식사 시작 〉")) beginMeals();')
if (!$room.Contains('beginMeals();') -or $room.Contains('void OnGUI()')) {throw 'Room adapter mismatch'}
$room=$room.Replace('sealed class RoomReview','sealed partial class RoomReview')
Copy-Item "$PSScriptRoot/RoomCan.cs" "$assets/Scripts/Survival/RoomCan.cs"
Copy-Item "$PSScriptRoot/RoomMeals.cs" "$assets/Scripts/Survival/RoomMeals.cs"
$room | Set-Content "$assets/Scripts/Survival/RoomReview.cs" -Encoding utf8
$path="$assets/Scripts/Survival/DayOneSurvivalView.cs"
$view=Get-Content $path -Raw
$hook=@'
            if (host.Cycle.CurrentPhase == DayPhase.Morning && showThreeTimingEvent &&
                threeTimingDemo != null && threeTimingDemo.PendingEvent == UnifiedCan &&
                !showSourceText && !showPoolDemo)
            {
                if (roomView == null) roomView = gameObject.AddComponent<RoomReview>();
                roomView.enabled = false;
                var check = unifiedCan.Result;
                var story = check == null ? sourceIntro : check.Success ? sourceSuccess : sourceFailure;
                var verdict = check == null ? null : (check.Success ? "성공" : "실패") +
                    $"   /   정신 {CanInPocketPrototype.TestSanity} → {unifiedCan.Sanity}" +
                    $"   /   멘탈 {CanInPocketPrototype.TestMental} → {unifiedCan.Mental}   (시험 수치)";
                roomView.DrawCan(story == null ? "원문을 찾을 수 없습니다." : story.text, verdict,
                    () => unifiedCan.Resolve(eventDice), () =>
                    {
                        if (!unifiedHistory.TryRecord(UnifiedCan, unifiedCan.Result.Success))
                            throw new System.InvalidOperationException("Unified test event was already recorded.");
                        threeTimingDemo.FinishEvent();
                        AdvanceThreeTimingEvents();
                    });
                return;
            }
            if (host.Cycle.CurrentPhase == DayPhase.Morning && threeTimingDemo != null &&
                threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.Meals &&
                !showSourceText && !showPoolDemo && !showThreeTimingEvent && !showBeforeMealTest && !showAfterMealTest)
            {
                if (roomView == null) roomView = gameObject.AddComponent<RoomReview>();
                roomView.enabled = false;
                roomView.DrawMeals(survival, RequestThreeTimingEnd);
                return;
            }
            if (host.Cycle.CurrentPhase == DayPhase.Morning && threeTimingDemo != null &&
                threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.FreeInteraction &&
                !showSourceText && !showPoolDemo && !showThreeTimingEvent)
            {
                if (roomView == null) roomView = gameObject.AddComponent<RoomReview>();
                roomView.enabled = true;
                roomView.Draw(() =>
                {
                    threeTimingDemo.StartMeals();
                    AdvanceThreeTimingEvents();
                    roomView.enabled = false;
                });
                return;
            }
            var previousMatrix = GUI.matrix;
'@
$view=$view.Replace('private bool threeTimingEnabled;', "private RoomReview roomView;`n        private bool threeTimingEnabled = true;").Replace('            var previousMatrix = GUI.matrix;', $hook)
if (!$view.Contains('roomView.Draw(') -or !$view.Contains('private RoomReview roomView;')) { throw 'Survival adapter mismatch' }
$view | Set-Content $path -Encoding utf8
