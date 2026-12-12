param([Parameter(Mandatory)][string]$Repository,[Parameter(Mandatory)][string]$Destination)
$ErrorActionPreference='Stop'
# Export only the tested survival snapshot to a new folder.
$revision='386b70ec126587a4bd13438c254471983f673c78'
git -C $Repository cat-file -e "$revision^{commit}"
if ($LASTEXITCODE) { throw "Missing #60 snapshot. Fetch $revision from the project repository first." }
$root=New-Item -ItemType Directory -Path $Destination
git -C $Repository archive --format=zip "--output=$root/source.zip" $revision UnityProject
if ($LASTEXITCODE) { throw 'Could not export the Unity project.' }
Expand-Archive "$root/source.zip" $root.FullName
$assets="$root/UnityProject/Assets"
$stream=New-Item -ItemType Directory "$assets/StreamingAssets"
foreach ($file in 'avatars','people','walk','interior','kitchen','quiet-room','quiet-kitchen','omen-room','omen-kitchen') {
    Copy-Item "$PSScriptRoot/$file.png" $stream.FullName
}
$room=Get-Content "$PSScriptRoot/RoomReview.cs" -Raw
$room=$room.Replace('void OnGUI()', 'public void Draw(System.Action beginMeals)').Replace('if (Button(new Rect(1660,965,210,65),"시연 종료")) Application.Quit();','if (DrawChecklist()) beginMeals();')
if (!$room.Contains('beginMeals();') -or $room.Contains('void OnGUI()')) {throw 'Room adapter mismatch'}
$room=$room.Replace('sealed class RoomReview','sealed partial class RoomReview')
Copy-Item "$PSScriptRoot/RoomSupplies.cs" "$assets/Scripts/Survival/RoomSupplies.cs"
Copy-Item "$PSScriptRoot/RoomVillage.cs" "$assets/Scripts/Survival/RoomVillage.cs"
Copy-Item "$PSScriptRoot/RoomMorning.cs" "$assets/Scripts/Survival/RoomMorning.cs"
Copy-Item "$PSScriptRoot/RoomCan.cs" "$assets/Scripts/Survival/RoomCan.cs"
Copy-Item "$PSScriptRoot/RoomMeals.cs" "$assets/Scripts/Survival/RoomMeals.cs"
$room=$room.Replace('if (Button(new Rect(305,40,245,66),skies[sky]+"  〉"))','if (OccurrenceMode != 0) Label(new Rect(305,40,245,66),ReviewDay,28,true);
            else if (Button(new Rect(305,40,245,66),skies[sky]+"  〉"))')
if (!$room.Contains('OccurrenceMode != 0')) { throw 'Day preview mismatch' }
$room | Set-Content "$assets/Scripts/Survival/RoomReview.cs" -Encoding utf8
$path="$assets/Scripts/Survival/DayOneSurvivalView.cs"
$view=Get-Content $path -Raw
$hook=@'
            var phase = host.Cycle.CurrentPhase;
            if (threeTimingEnabled &&
                (phase != DayPhase.Morning || threeTimingDemo != null))
            {
                if (roomView == null) roomView = gameObject.AddComponent<RoomReview>();
                roomView.enabled = false;
                // Cover the camera clear color behind the fitted room without changing input coordinates.
                if (Event.current.type == EventType.Repaint && Screen.width * 9 != Screen.height * 16)
                {
                    var tint = GUI.color;
                    GUI.color = Color.black;
                    GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                    GUI.color = tint;
                }
                roomView.DisplayStep = phase == DayPhase.Morning ? threeTimingDemo.Current : (MorningThreeTimingDemo<string>.Step?)null;
                var day = host.Cycle.CurrentDay;
                if (host.Cycle.IsCampaignTimeEnded)
                {
                    if (roomView.MorningCard(day, "시연 종료", $"{day}일차 밤까지 진행했습니다.",
                        "이번 시연에서는 승패와 엔딩을 판정하지 않습니다.", "게임 닫기"))
                        Application.Quit();
                    return;
                }
                if (phase == DayPhase.Noon || phase == DayPhase.Evening || phase == DayPhase.Night)
                {
                    if (roomView.DrawLaterPhase(survival, phase, day)) host.CompletePhase();
                    return;
                }
                if (phase == DayPhase.Dawn)
                {
                    threeTimingOccurrenceMode = roomView.OccurrenceMode;
                    if (roomView.MorningCard(day, "새벽", "생존자별 아침 사건 설정", "",
                        "아침 시작  〉", false, value => threeTimingOverride = value, threeTimingOverride)
                        && !dawnTransition.CompletePhase())
                        throw new System.InvalidOperationException("Morning transition failed.");
                    return;
                }
                if (showThreeTimingEvent && threeTimingDemo.PendingEvent != UnifiedCan)
                {
                    var person = threeTimingDemo.PendingSurvivor == ThreeTimingSurvivors[0] ? "생존자 A" : "생존자 B";
                    bool meal = threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.AfterMealsEvents;
                    if (roomView.MorningCard(day, meal ? "배급 후 사건" : "아침행동 후 사건", person,
                        "발생 순서를 확인하는 시험 사건입니다.", "사건 마치기  〉", meal))
                    {
                        threeTimingDemo.FinishEvent();
                        AdvanceThreeTimingEvents();
                    }
                    return;
                }
                var stock = $"아지트 식량   {survival.SharedFood}개";
                switch (threeTimingDemo.Current)
                {
                    case MorningThreeTimingDemo<string>.Step.DawnBriefing:
                        if (roomView.MorningCard(day, "새벽 보고", roomView.ReviewDay + "   /   " + stock,
                            RoomReview.PreviousMeals(survival), "아지트 살펴보기  〉", village: true))
                            threeTimingDemo.FinishBriefing();
                        return;
                    case MorningThreeTimingDemo<string>.Step.ActionDecision:
                        if (roomView.MorningCard(day, "아침행동", "식사 배급 완료", "시험 행동은 생존자와 자원에 영향을 주지 않습니다.", "시험 행동 선택  〉", supplies: survival))
                        {
                            threeTimingDemo.ChooseAction();
                            AdvanceThreeTimingEvents();
                        }
                        return;
                    case MorningThreeTimingDemo<string>.Step.ActionSettlement:
                        if (roomView.MorningCard(day, "아침행동 결산", stock, "시험 행동의 추가 효과가 없습니다.", "결산 확인  〉"))
                            threeTimingDemo.SettleAction();
                        return;
                    case MorningThreeTimingDemo<string>.Step.Complete:
                        if (roomView.MorningCard(day, "아침 종료", stock, "식사와 아침행동을 모두 마쳤습니다.", "점심으로  〉"))
                            RequestThreeTimingEnd();
                        return;
                }
            }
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

# Only modify the exported project. No development player, remote profiler or debugger.
$builder="$assets/Editor/DownfallDevelopmentBuild.cs"
$code=Get-Content $builder -Raw
if (!$code.Contains('options = BuildOptions.Development')) { throw 'Review build options changed' }
$code.Replace('options = BuildOptions.Development','options = BuildOptions.None').Replace('Windows development build succeeded','Windows review build succeeded') | Set-Content $builder
