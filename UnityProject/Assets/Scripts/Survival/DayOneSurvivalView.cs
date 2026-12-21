using Downfall.Time;
using Downfall.Check;
using UnityEngine;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

namespace Downfall.Survival
{
    [RequireComponent(typeof(DayCycleHost))]
    public sealed class DayOneSurvivalView : MonoBehaviour
    {
        private DayCycleHost host;
        private DayOneSurvival survival;
        private MorningTransitionPrototype dawnTransition;
        private int selectedSurvivor;
        private string result = "Select a survivor during Morning to assign food.";
        private string eventResult;
        private Font koreanFont;
        private TextAsset sourceIntro, sourceSuccess, sourceFailure;
        private bool showSourceText;
        private bool returnToBeforeMealTest;
        private bool showPoolDemo;
        private bool showAfterMealTest;
        private bool unifiedTestEnabled;
        private bool unifiedTestRunning;
        private bool showBeforeMealTest;
        private bool threeTimingEnabled;
        private int threeTimingOverride;
        private int threeTimingOccurrenceMode;
        private bool showThreeTimingEvent;
        private MorningThreeTimingDemo<string> threeTimingDemo;
        private static readonly SurvivorId DemoParticipant = new SurvivorId("demo-survivor-a");
        private DayOneSurvival.Survivor canParticipant;
        private string[] ThreeTimingSurvivors;
        private readonly EventOutcomeHistoryPrototype unifiedHistory = new EventOutcomeHistoryPrototype();
        private CanInPocketPrototype unifiedCan = new CanInPocketPrototype();
        private MorningMealMilestonesPrototype<string> unifiedMilestones;
        private const string UnifiedCan = "test-can-before-meals";
        private MorningExitPrototype<string> afterMealTest;
        private static readonly string[] AfterMealTestPool = { "test-only-after-meal" };
        private bool? sourceOutcome;
        private bool poolNarrationAvailable;
        private CanMorningPoolDemo poolDemo;
        private string poolResult = "Advance Dawn, then trigger the test event here.";
        private Vector2 sourceScroll;
        private CanInPocketPrototype canEvent = new CanInPocketPrototype();
        private readonly SystemRandomDiceProvider eventDice = new SystemRandomDiceProvider();
        private readonly System.Random candidateTestRandom = new System.Random();
        private sealed class TestDice : IDiceProvider
        {
            private readonly int roll;
            public TestDice(int roll) { this.roll = roll; }
            public int RollD12() => roll;
            public int RollD100() => 50;
        }
        private sealed class AfterMealTestTiming : System.Random
        {
            public override int Next(int maxValue) => 1;
        }
        private sealed class FixedTestTiming : System.Random
        {
            private readonly int timing;
            public FixedTestTiming(int timing) { this.timing = timing; }
            public override int Next(int maxValue) => timing;
        }

        private void Awake()
        {
            host = GetComponent<DayCycleHost>();
            // Survivor A is only a test stand-in for the pre-campaign meal history.
            survival = new DayOneSurvival(host.Cycle, sharedFood: 5, firstHunger: 2, secondHunger: 0, firstPreviousDayMeal: true);
            if (!survival.TryGetSurvivor(DemoParticipant, out canParticipant))
                throw new System.InvalidOperationException("Missing can demo participant.");
            ThreeTimingSurvivors = new string[survival.Survivors.Count];
            for (int i = 0; i < ThreeTimingSurvivors.Length; i++)
                ThreeTimingSurvivors[i] = survival.Survivors[i].Id.Value;
            poolDemo = new CanMorningPoolDemo(survival, DemoParticipant);
            dawnTransition = new MorningTransitionPrototype(host.Cycle, PrepareMorningTest, advancePhase: () =>
            {
                var day = host.Cycle.CurrentDay;
                host.CompletePhase();
                return host.Cycle.CurrentDay == day && host.Cycle.CurrentPhase == DayPhase.Morning;
            });
            koreanFont = Font.CreateDynamicFontFromOSFont("Malgun Gothic", 16);
            // Test-only copies of EVT_A005_CanInPocket narration; the wiki remains the source.
            sourceIntro = Resources.Load<TextAsset>("CanInPocketTest/Intro");
            sourceSuccess = Resources.Load<TextAsset>("CanInPocketTest/Success");
            sourceFailure = Resources.Load<TextAsset>("CanInPocketTest/Failure");
            if (sourceIntro == null || sourceSuccess == null || sourceFailure == null)
                Debug.LogError("Can in Pocket test narration is missing from Resources.");
            LogState();
        }

        private void OnDestroy() => survival?.Dispose();

        private void OnGUI()
        {
            var previousMatrix = GUI.matrix;
            var scale = Mathf.Min(Screen.width / 720f, Screen.height / 550f);
            var position = new Vector3((Screen.width - 720f * scale) / 2f, 0f, 0f);
            GUI.matrix = Matrix4x4.TRS(position, Quaternion.identity, new Vector3(scale, scale, 1f));

            GUI.enabled = !showSourceText && !showPoolDemo && !showAfterMealTest && !showBeforeMealTest && !showThreeTimingEvent;
            GUILayout.BeginArea(new Rect(24, 24, 672, 502), GUI.skin.box);
            var cycle = host.Cycle;
            GUILayout.Label(cycle.IsCampaignTimeEnded ? "Campaign time ended" : $"Day {cycle.CurrentDay} / {cycle.CurrentPhase}");
            GUILayout.Label($"Hideout food: {survival.SharedFood}");
            var eventStyle = new GUIStyle(GUI.skin.box) { wordWrap = true };
            GUILayout.Label(
                "CAN IN POCKET — TEST\nRachel remembers eating a can yesterday. " +
                "Now she finds the same can sealed inside her pocket.", eventStyle);
            GUILayout.Label("Test sanity 5 / requirement 11. The anomalous can does not affect inventory.");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Read Korean source text"))
            {
                sourceOutcome = canEvent.Result?.Success;
                showSourceText = true;
            }
            if (GUILayout.Button("Open morning pool test")) showPoolDemo = true;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Event: random")) ResolveCanEvent(eventDice);
            if (GUILayout.Button("Test success (6)")) ResolveCanEvent(new TestDice(6));
            if (GUILayout.Button("Test failure (5)")) ResolveCanEvent(new TestDice(5));
            if (GUILayout.Button("Reset event test"))
            {
                canEvent = new CanInPocketPrototype();
                eventResult = null;
                sourceScroll = Vector2.zero;
                result = "Event test reset.";
            }
            GUILayout.EndHorizontal();
            if (eventResult != null)
            {
                GUILayout.Label(eventResult, eventStyle);
            }
            GUILayout.Space(12);

            for (var index = 0; index < survival.Survivors.Count; index++)
            {
                var survivor = survival.Survivors[index];
                var location = survivor.IsAway ? "Away on expedition" : "At the hideout";
                var label = $"{survivor.Name}  |  {location}  |  Personal food: {survivor.PersonalFood}";
                if (GUILayout.Toggle(selectedSurvivor == index, label, GUI.skin.button, GUILayout.Height(36)))
                    selectedSurvivor = index;
            }

            GUILayout.Space(12);
            if (!cycle.IsCampaignTimeEnded)
            {
                DrawActions(cycle.CurrentPhase);
                GUILayout.Space(12);
                if (ActionButton("Complete phase"))
                {
                    if (cycle.CurrentPhase == DayPhase.Dawn)
                    {
                        if (dawnTransition.CompletePhase())
                        {
                            if (threeTimingDemo != null) result = "TEST: review the Dawn briefing before exploring the hideout.";
                            else if (unifiedTestRunning) BeginUnifiedMorningTest();
                        }
                    }
                    else if (cycle.CurrentPhase == DayPhase.Morning && threeTimingDemo != null)
                    {
                        RequestThreeTimingEnd();
                    }
                    else if (cycle.CurrentPhase == DayPhase.Morning && afterMealTest != null)
                    {
                        var testOutcome = afterMealTest.RequestMorningEnd(AfterMealTestPool, item => true, ChooseTestCandidate);
                        if (testOutcome == MorningExitPrototype<string>.Outcome.EventPending)
                            showAfterMealTest = true;
                    }
                    else
                    {
                        if (cycle.CurrentPhase == DayPhase.Morning && !survival.MealsCompletedToday)
                            survival.CompleteMeals();
                        host.CompletePhase();
                    }
                    if (cycle.IsCampaignTimeEnded)
                        result = "Campaign time ended.";
                    else if (cycle.CurrentPhase == DayPhase.Dawn)
                        result = "A new day began. Daily hunger decrease applied.";
                    else if (showAfterMealTest)
                        result = "Test event pending; Morning remains active.";
                    else if (cycle.CurrentPhase != DayPhase.Morning || threeTimingDemo == null)
                        result = "Phase completed.";
                    LogState();
                }
            }
            GUILayout.Space(12);
            GUILayout.Label(result, GUI.skin.box);
            GUILayout.EndArea();
            GUI.enabled = true;
            if (showSourceText)
                GUILayout.Window(121, new Rect(40, 35, 640, 470), DrawSourceWindow, "Can in Pocket — source text");
            if (showPoolDemo)
                GUILayout.Window(122, new Rect(40, 35, 640, 390), DrawPoolDemoWindow, "Morning pool — separate test");
            if (showAfterMealTest)
                GUILayout.Window(123, new Rect(40, 35, 640, 220), DrawAfterMealTestWindow, "After-meal event — test only");
            if (showBeforeMealTest)
                GUILayout.Window(124, new Rect(40, 35, 640, 220), DrawBeforeMealTestWindow, "Before-meal can — test only");
            if (showThreeTimingEvent)
                GUILayout.Window(125, new Rect(40, 35, 640, 220), DrawThreeTimingEventWindow, "Three-timing incident — test only");
            GUI.matrix = previousMatrix;
        }

        private void PrepareMorningTest(int day)
        {
            afterMealTest = null;
            threeTimingDemo = null;
            showThreeTimingEvent = false;
            unifiedTestRunning = unifiedTestEnabled && !threeTimingEnabled;
            if (threeTimingEnabled)
            {
                var occurrenceRandom = new System.Random();
                System.Random timingRandom = threeTimingOverride == 0 ? occurrenceRandom : new FixedTestTiming(threeTimingOverride - 1);
                var round = MorningRoundPrototype<string>.PlanRoster(ThreeTimingSurvivors,
                    _ => MorningTimingPrototype.ChooseDemoOccurrence(threeTimingOccurrenceMode, occurrenceRandom),
                    3, timingRandom);
                threeTimingDemo = new MorningThreeTimingDemo<string>(round, ThreeTimingSurvivors, includePrelude: true);
            }
            if (unifiedTestRunning)
                unifiedMilestones = new MorningMealMilestonesPrototype<string>(DemoParticipant.Value, true, new System.Random());
            poolDemo.Prepare(day);
            poolNarrationAvailable = false;
            poolResult = "Test occurrence reserved. Open this window in Morning.";
        }

        private void DrawPoolDemoWindow(int windowId)
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0.07f, 0.10f, 0.16f, 1f);
            GUI.DrawTexture(new Rect(0, 0, 640, 390), Texture2D.whiteTexture);
            GUI.color = previousColor;
            var style = new GUIStyle(GUI.skin.label) { wordWrap = true };
            GUILayout.Label("Separate pool test: survivor A stands in for Rachel. Day 1 previous-day meal is received; that separate test forces occurrence and uses one timing.", style);
            var previousMeal = canParticipant.ReceivedMealPreviousDay;
            GUILayout.Label($"Previous-day meal: {(previousMeal.HasValue ? (previousMeal.Value ? "received" : "not received") : "unknown")}", style);
            GUILayout.Label(unifiedHistory.TryGetOutcome(UnifiedCan, out var unifiedSuccess)
                ? $"Unified can test history: completed / {(unifiedSuccess ? "success" : "failure")} (session only)"
                : "Unified can test history: not completed (session only)", style);
            GUILayout.Label("Use in Morning before serving or completing meals. Restart the demo to compare another branch.", style);
            if (host.Cycle.CurrentPhase == DayPhase.Dawn)
            {
                unifiedTestEnabled = GUILayout.Toggle(unifiedTestEnabled, "Enable unified two-timing test for next Morning (occurrence forced)");
                threeTimingEnabled = GUILayout.Toggle(threeTimingEnabled, "Enable three-timing action test for next Morning");
                if (threeTimingEnabled)
                {
                    GUILayout.Label("TEST ONLY: occurrence chance per survivor (not connected to Day Type)", style);
                    threeTimingOccurrenceMode = GUILayout.Toolbar(threeTimingOccurrenceMode, new[] { "Forced", "30%", "40%", "50%" });
                    GUILayout.Label("TEST ONLY: timing override for both survivors", style);
                    threeTimingOverride = GUILayout.Toolbar(threeTimingOverride, new[] { "Random", "Before meals", "After meals", "After action" });
                }
            }
            if (GUILayout.Button("Enable separate after-meal pause test"))
                EnableAfterMealTest();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Random")) TriggerPoolDemo(eventDice);
            if (GUILayout.Button("Test success (6)")) TriggerPoolDemo(new TestDice(6));
            if (GUILayout.Button("Test failure (5)")) TriggerPoolDemo(new TestDice(5));
            GUILayout.EndHorizontal();
            GUILayout.Label(poolResult, style);
            if (poolNarrationAvailable && GUILayout.Button("Read this result in Korean"))
            {
                sourceOutcome = poolDemo.CompletedSuccess;
                sourceScroll = Vector2.zero;
                showPoolDemo = false;
                showSourceText = true;
            }
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Close")) showPoolDemo = false;
        }

        private void BeginUnifiedMorningTest()
        {
            afterMealTest = new MorningExitPrototype<string>(host.Cycle, survival, unifiedMilestones, () =>
            {
                host.CompletePhase();
                return host.Cycle.CurrentPhase == DayPhase.Noon;
            });
            var selection = afterMealTest.ReachBeforeMeals(new[] { UnifiedCan },
                item => canParticipant.ReceivedMealPreviousDay == true && !unifiedHistory.HasCompleted(item),
                ChooseTestCandidate);
            showBeforeMealTest = selection == MorningRoundPrototype<string>.Resolution.Selected;
            if (showBeforeMealTest) unifiedCan = new CanInPocketPrototype();
            result = showBeforeMealTest ? "Before-meal test event pending." : "Unified morning test: no before-meal event.";
        }

        private void AdvanceThreeTimingEvents()
        {
            var step = threeTimingDemo.Current;
            showThreeTimingEvent = threeTimingDemo.AdvanceEvents(survivor =>
            {
                if (step == MorningThreeTimingDemo<string>.Step.BeforeMealsEvents)
                    return survivor == DemoParticipant.Value ? new[] { UnifiedCan } : System.Array.Empty<string>();
                return new[] { step == MorningThreeTimingDemo<string>.Step.AfterMealsEvents ? "test-after-meal" : "test-after-action" };
            }, (survivor, item) => item != UnifiedCan ||
                (canParticipant.ReceivedMealPreviousDay == true && !unifiedHistory.HasCompleted(item)), ChooseTestCandidate);
            if (showThreeTimingEvent && threeTimingDemo.PendingEvent == UnifiedCan) unifiedCan = new CanInPocketPrototype();
            result = showThreeTimingEvent ? "Test incident pending; Morning remains active." : $"Test step: {threeTimingDemo.Current}.";
        }

        private void RequestThreeTimingEnd()
        {
            if (threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.DawnBriefing ||
                threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.FreeInteraction)
                result = "Complete the test briefing and select meals first.";
            else if (threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.Meals)
            {
                if (!survival.MealsCompletedToday && survival.CompleteMeals() != Outcome.Success)
                    throw new System.InvalidOperationException("Could not complete test meal distribution.");
                threeTimingDemo.CompleteMeals();
                AdvanceThreeTimingEvents();
            }
            else if (threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.ActionDecision)
                result = "Choose the test morning action before ending Morning.";
            else if (threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.ActionSettlement)
                result = "Complete the test action settlement before ending Morning.";
            else if (threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.Complete)
            {
                host.CompletePhase();
                result = "Morning completed after test action settlement.";
            }
        }

        private void DrawThreeTimingEventWindow(int windowId)
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0.07f, 0.10f, 0.16f, 1f);
            GUI.DrawTexture(new Rect(0, 0, 640, 220), Texture2D.whiteTexture);
            GUI.color = previousColor;
            GUILayout.Label($"TEST ONLY: {threeTimingDemo.PendingSurvivor} / {threeTimingDemo.PendingEvent}");
            if (threeTimingDemo.PendingEvent == UnifiedCan && unifiedCan.Result == null)
            {
                if (GUILayout.Button("Resolve can: random test check")) unifiedCan.Resolve(eventDice);
                if (GUILayout.Button("Resolve can: test success (6)")) unifiedCan.Resolve(new TestDice(6));
                if (GUILayout.Button("Resolve can: test failure (5)")) unifiedCan.Resolve(new TestDice(5));
            }
            else
            {
                if (threeTimingDemo.PendingEvent == UnifiedCan)
                {
                    GUILayout.Label(unifiedCan.Result.Success ? "TEST CHECK: Success" : "TEST CHECK: Failure");
                    GUILayout.Label($"TEST VALUES — Sanity {CanInPocketPrototype.TestSanity} → {unifiedCan.Sanity}; " +
                        $"Mental {CanInPocketPrototype.TestMental} → {unifiedCan.Mental}.");
                }
                if (GUILayout.Button("Finish test incident"))
                {
                    if (threeTimingDemo.PendingEvent == UnifiedCan && !unifiedHistory.TryRecord(UnifiedCan, unifiedCan.Result.Success))
                        throw new System.InvalidOperationException("Unified test event was already recorded.");
                    threeTimingDemo.FinishEvent();
                    AdvanceThreeTimingEvents();
                }
            }
        }

        private void DrawBeforeMealTestWindow(int windowId)
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0.07f, 0.10f, 0.16f, 1f);
            GUI.DrawTexture(new Rect(0, 0, 640, 220), Texture2D.whiteTexture);
            GUI.color = previousColor;
            GUILayout.Label("TEST: Survivor A finds the anomalous can before meal distribution. Inventory and rations are unaffected.");
            if (GUILayout.Button("Read Korean source text"))
            {
                sourceOutcome = unifiedCan.Result?.Success;
                sourceScroll = Vector2.zero;
                returnToBeforeMealTest = true;
                showBeforeMealTest = false;
                showSourceText = true;
            }
            if (unifiedCan.Result == null)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Random")) unifiedCan.Resolve(eventDice);
                if (GUILayout.Button("Test success (6)")) unifiedCan.Resolve(new TestDice(6));
                if (GUILayout.Button("Test failure (5)")) unifiedCan.Resolve(new TestDice(5));
                GUILayout.EndHorizontal();
            }
            else
            {
                GUILayout.Label(unifiedCan.Result.Success ? "Test check: success" : "Test check: failure");
                GUILayout.Label($"TEST VALUES — Sanity {CanInPocketPrototype.TestSanity} → {unifiedCan.Sanity}; " +
                    $"Mental {CanInPocketPrototype.TestMental} → {unifiedCan.Mental}.");
                if (GUILayout.Button("Finish test event"))
                {
                    if (!unifiedHistory.TryRecord(UnifiedCan, unifiedCan.Result.Success))
                        throw new System.InvalidOperationException("Unified test event was already recorded.");
                    afterMealTest.FinishBeforeMealEvent();
                    showBeforeMealTest = false;
                    result = "Before-meal test event finished; meal distribution is available.";
                }
            }
        }

        private void EnableAfterMealTest()
        {
            var cycle = host.Cycle;
            if (cycle.CurrentPhase != DayPhase.Morning || survival.MealsCompletedToday || afterMealTest != null || unifiedTestRunning || threeTimingDemo != null)
            {
                poolResult = "Enable this test once in Morning before finishing meal distribution.";
                return;
            }
            var milestones = new MorningMealMilestonesPrototype<string>("test-after-survivor", true, new AfterMealTestTiming());
            milestones.ReachBeforeMeals(System.Array.Empty<string>(), item => true, items => 0, out _);
            afterMealTest = new MorningExitPrototype<string>(cycle, survival, milestones, () =>
            {
                host.CompletePhase();
                return cycle.CurrentPhase == DayPhase.Noon;
            });
            poolResult = "After-meal pause test enabled. Finish meals or request phase completion.";
        }

        private void DrawAfterMealTestWindow(int windowId)
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0.07f, 0.10f, 0.16f, 1f);
            GUI.DrawTexture(new Rect(0, 0, 640, 220), Texture2D.whiteTexture);
            GUI.color = previousColor;
            var style = new GUIStyle(GUI.skin.label) { wordWrap = true };
            GUILayout.Label("TEST PLACEHOLDER: A separate after-meal event is open. Morning must stay active until this test event is finished. This is not game narrative.", style);
            GUILayout.Label($"Current phase: {host.Cycle.CurrentPhase}", style);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Finish test event"))
            {
                var outcome = afterMealTest.FinishEvent();
                showAfterMealTest = false;
                result = outcome == MorningExitPrototype<string>.Outcome.MorningEnded
                    ? "Test event finished. Morning ended." : "Test event finished. Morning remains active.";
                LogState();
            }
        }

        private void TriggerPoolDemo(IDiceProvider dice)
        {
            try
            {
                var outcome = poolDemo.Trigger(host.Cycle.CurrentDay, host.Cycle.CurrentPhase, dice);
                if (outcome == CanMorningPoolDemo.Outcome.Success || outcome == CanMorningPoolDemo.Outcome.Failure)
                    poolNarrationAvailable = true;
                poolResult = $"Pool test result: {outcome}. Anomalous can and ration policy are unchanged.";
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception, this);
                poolResult = $"Pool test error: {exception.Message}";
            }
        }

        private void DrawSourceWindow(int windowId)
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0.07f, 0.10f, 0.16f, 1f);
            GUI.DrawTexture(new Rect(0, 0, 640, 470), Texture2D.whiteTexture);
            GUI.color = previousColor;
            if (koreanFont == null)
            {
                GUILayout.Label("Korean system font unavailable. Read the source in the project wiki.");
            }
            else
            {
                var style = new GUIStyle(GUI.skin.label)
                {
                    font = koreanFont,
                    fontSize = 16,
                    wordWrap = true
                };
                sourceScroll = GUILayout.BeginScrollView(sourceScroll, GUILayout.Height(385));
                GUILayout.Label("품속의 통조림 — 원안 / 테스트\n\n" +
                    (sourceIntro != null ? sourceIntro.text : "[오류: 도입부 원문을 불러올 수 없습니다.]"), style);
                if (sourceOutcome.HasValue)
                {
                    GUILayout.Space(14);
                    var branch = sourceOutcome.Value ? sourceSuccess : sourceFailure;
                    GUILayout.Label((sourceOutcome.Value ? "판정 성공" : "판정 실패") +
                        " — 원안의 배급 서술은 실제 배급 결과와 다를 수 있어 수정 검토가 필요합니다.\n\n" +
                        (branch != null ? branch.text : "[오류: 분기 원문을 불러올 수 없습니다.]"), style);
                }
                GUILayout.EndScrollView();
            }
            if (GUILayout.Button("Close"))
            {
                showSourceText = false;
                if (returnToBeforeMealTest)
                {
                    returnToBeforeMealTest = false;
                    showBeforeMealTest = true;
                }
            }
        }

        private void DrawActions(DayPhase phase)
        {
            switch (phase)
            {
                case DayPhase.Morning:
                    if (threeTimingDemo != null && threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.DawnBriefing)
                    {
                        GUILayout.Label("TEST: Dawn briefing placeholder; actual world messages and map are not connected.");
                        if (ActionButton("Finish test briefing"))
                        {
                            threeTimingDemo.FinishBriefing();
                            result = "TEST: free interaction placeholder; select meals to continue.";
                        }
                        break;
                    }
                    if (threeTimingDemo != null && threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.FreeInteraction)
                    {
                        GUILayout.Label("TEST: hideout free interaction placeholder; no dialogue or effects.");
                        if (ActionButton("Start meals (test)"))
                        {
                            threeTimingDemo.StartMeals();
                            AdvanceThreeTimingEvents();
                        }
                        break;
                    }
                    GUILayout.BeginHorizontal();
                    if (ActionButton("Serve 1 meal"))
                    {
                        if (threeTimingDemo != null && threeTimingDemo.Current != MorningThreeTimingDemo<string>.Step.Meals)
                            result = "Meal distribution is not available at this test step.";
                        else if (unifiedTestRunning && afterMealTest != null)
                        {
                            if (afterMealTest.TryServeMeal(selectedSurvivor, out var meal)) ShowResult(meal, "Meal served.");
                            else result = "Finish the before-meal test event first.";
                        }
                        else ShowResult(survival.ServeMeal(selectedSurvivor), "Meal served.");
                    }
                    if (ActionButton("Finish meal distribution"))
                    {
                        if (threeTimingDemo != null && threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.Meals)
                        {
                            if (!survival.MealsCompletedToday && survival.CompleteMeals() != Outcome.Success)
                                throw new System.InvalidOperationException("Could not complete test meal distribution.");
                            threeTimingDemo.CompleteMeals();
                            AdvanceThreeTimingEvents();
                        }
                        else if (threeTimingDemo != null)
                            result = "Meal distribution is not available at this test step.";
                        else if (afterMealTest != null)
                        {
                            var testOutcome = afterMealTest.CompleteMeals(AfterMealTestPool, item => true, ChooseTestCandidate);
                            showAfterMealTest = testOutcome == MorningExitPrototype<string>.Outcome.EventPending;
                            result = showAfterMealTest ? "Test event pending; Morning remains active." : "Meal distribution completed.";
                        }
                        else ShowResult(survival.CompleteMeals(), "Meal distribution completed.");
                    }
                    GUILayout.EndHorizontal();
                    if (threeTimingDemo != null && threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.ActionDecision &&
                        ActionButton("Choose test action (no effect)"))
                    {
                        threeTimingDemo.ChooseAction();
                        AdvanceThreeTimingEvents();
                    }
                    if (threeTimingDemo != null && threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.ActionSettlement &&
                        ActionButton("Settle test action (no effect)"))
                    {
                        threeTimingDemo.SettleAction();
                        result = "Test action settled; Morning may now end.";
                    }
                    DrawSupplyButton();
                    break;
                case DayPhase.Noon:
                    if (ActionButton("Depart (demo)"))
                        ShowResult(survival.Depart(selectedSurvivor), "Expedition started.");
                    DrawSupplyButton();
                    if (ActionButton("Find 1 food (demo)"))
                        ShowResult(survival.FindFood(selectedSurvivor, 1), "Food added to personal supplies.");
                    break;
                case DayPhase.Evening:
                    if (ActionButton("Confirm return (demo)"))
                        ShowResult(survival.ConfirmReturn(selectedSurvivor), "Return confirmed. Food moved to the hideout.");
                    break;
            }
        }

        private void ResolveCanEvent(IDiceProvider dice)
        {
            if (canEvent.Resolve(dice))
            {
                result = "Event test resolved.";
                var check = canEvent.Result;
                eventResult = check.Success
                    ? $"TEST: Rachel confirms the sealed can and puts it aside. Roll {check.Roll}, sanity {canEvent.Sanity}, mental {canEvent.Mental}."
                    : $"TEST: Rachel hides the can. Rations are unaffected. Roll {check.Roll}, sanity {canEvent.Sanity}, mental {canEvent.Mental}.";
                Debug.Log($"[Can in Pocket] {eventResult}", this);
            }
            else result = "TEST: Event already resolved. Reset to try again.";
            LogState();
        }

        private void DrawSupplyButton()
        {
            if (ActionButton("Pack 2 expedition food (demo)"))
                ShowResult(survival.SupplyExpedition(selectedSurvivor, 2), "Expedition food packed.");
        }

        private static bool ActionButton(string label) => GUILayout.Button(label, GUILayout.Height(36));

        private int ChooseTestCandidate(System.Collections.Generic.IReadOnlyList<string> candidates)
            => MorningCandidatePrototype.ChooseTestUniformIndex(candidates, candidateTestRandom);

        private void ShowResult(Outcome outcome, string success)
        {
            result = outcome switch
            {
                Outcome.Success => success,
                Outcome.WrongPhase => "This action is unavailable in the current phase.",
                Outcome.AwayFromHideout => "The survivor is away on an expedition.",
                Outcome.AlreadyAtHideout => "The survivor is already at the hideout.",
                Outcome.InsufficientFood => "There is insufficient food in the hideout.",
                Outcome.MealLimitReached => "The survivor has reached today's meal limit.",
                Outcome.MealDistributionClosed => "Meal distribution is completed for today.",
                Outcome.MealDistributionAlreadyCompleted => "Meal distribution is already completed.",
                Outcome.FullHungerOutsideDemoScope => "This survivor cannot receive a meal in this demo.",
                _ => "The food quantity could not be applied."
            };
            LogState();
        }

        private void LogState()
        {
            var cycle = host.Cycle;
            Debug.Log($"[Day One] Day {cycle.CurrentDay} / {cycle.CurrentPhase} | {result} " +
                $"Hideout food: {survival.SharedFood} | " +
                $"Personal food A/B: {survival.Survivors[0].PersonalFood}/{survival.Survivors[1].PersonalFood}", this);
        }
    }
}
