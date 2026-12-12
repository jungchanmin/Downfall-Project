using UnityEngine;
using Downfall.Survival;

// Only copied into the disposable smoke build. Exercise actual OnGUI callbacks.
namespace Downfall.Survival
{
    public sealed partial class DayOneSurvivalView
    {
        static bool successCase => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-successCase") >= 0;
        internal static string press;
        internal static bool Consume(string label)
        {
            if (Event.current.type != EventType.Repaint || press != label) return false;
            press = null;
            return true;
        }

        static void Verify(bool ok, string stage)
        {
            if (ok) return;
            Debug.LogError("SMOKE FAIL " + stage);
            Application.Quit(1);
            throw new System.InvalidOperationException(stage);
        }

        System.Collections.IEnumerator Click(string label, string image = null, bool rowB = false)
        {
            yield return new WaitForEndOfFrame();
            if (image != null) ScreenCapture.CaptureScreenshot(Application.dataPath + "/../" + image + ".png");
            yield return null;
            secondRow = rowB;
            press = label;
            yield return new WaitForEndOfFrame();
            Verify(press == null, label);
        }

        System.Collections.IEnumerator Incidents()
        {
            foreach (var person in ThreeTimingSurvivors)
            {
                Verify(showThreeTimingEvent && threeTimingDemo.PendingSurvivor == person, "roster " + person);
                yield return Click("사건 마치기  〉", person);
            }
        }

        sealed class BoundaryRoll : System.Random
        {
            public int Value;
            public int Draws;
            public override int Next(int maxValue)
            {
                Verify(maxValue == 100, "occurrence range");
                Draws++;
                return Value;
            }
        }

        static void VerifyOccurrenceModes()
        {
            int[] thresholds = { 100, 30, 40, 50 };
            var random = new BoundaryRoll();
            for (int mode = 0; mode < thresholds.Length; mode++)
            {
                for (int roll = 0; roll < 100; roll++)
                {
                    random.Value = roll;
                    random.Draws = 0;
                    bool occurs = MorningTimingPrototype.ChooseDemoOccurrence(mode, random);
                    Verify(occurs == (roll < thresholds[mode]), $"mode {mode} roll {roll}");
                    Verify(random.Draws == (mode == 0 ? 0 : 1), "occurrence draw count");
                }
            }
            Debug.Log("OCCURRENCE PASS 400 cases");
        }

        System.Collections.IEnumerator RunCampaign()
        {
            var cycle = host.Cycle;
            int endings = 0, starts = 0, nights = 0;
            cycle.CampaignTimeEnded += () => endings++;
            cycle.DayStarted += _ => starts++;
            cycle.DayEnded += _ => nights++;
            yield return Click("사건 시점   /   무작위   〉");
            yield return Click("사건 시점   /   배급 전   〉");
            for (int day = 1; day <= 25; day++)
            {
                Verify(cycle.CurrentDay == day && cycle.CurrentPhase == Downfall.Time.DayPhase.Dawn &&
                    !cycle.IsCampaignTimeEnded && !survival.MealsCompletedToday, $"Dawn {day}");
                yield return Click("아침 시작  〉");
                yield return Click("아지트 살펴보기  〉");
                yield return Click("식사 시작 〉");
                yield return Click("배급 완료  〉");
                foreach (var person in ThreeTimingSurvivors)
                {
                    Verify(showThreeTimingEvent && threeTimingDemo.PendingSurvivor == person, "incident order");
                    yield return Click("사건 마치기  〉");
                }
                yield return Click("시험 행동 선택  〉");
                yield return Click("결산 확인  〉");
                yield return Click("점심으로  〉");
                yield return Click("저녁으로  〉");
                yield return Click("밤으로  〉");
                Verify(cycle.CurrentPhase == Downfall.Time.DayPhase.Night && endings == 0, $"Night {day}");
                yield return Click("하루 마치기  〉");
                Verify(nights == day && survival.SharedFood == 5, $"end of day {day}");
            }
            host.CompletePhase();
            Verify(cycle.IsCampaignTimeEnded && cycle.CurrentDay == 25 && starts == 24 &&
                nights == 25 && endings == 1, "campaign boundary");
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Application.dataPath + "/../campaign-end.png");
            yield return null;
            yield return new WaitForEndOfFrame();
            Debug.Log("CAMPAIGN PASS days=25 endings=1 incidents=50");
            Application.Quit();
        }

        System.Collections.IEnumerator Start()
        {
            Application.runInBackground = true;
            yield return null;
            VerifyOccurrenceModes();
            Verify(RoomReview.PreviousMeals(survival).Contains("A  지급") &&
                RoomReview.PreviousMeals(survival).Contains("B  기록 없음"), "initial meal history");
            if (PointerMode)
            {
                yield return RunPointer();
                yield break;
            }
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-campaign") >= 0)
            {
                yield return RunCampaign();
                yield break;
            }
            int timing = System.Array.IndexOf(args, "-postAction") >= 0 ? 3 :
                System.Array.IndexOf(args, "-postMeals") >= 0 ? 2 : 1;
            bool onlyA = timing == 3 && System.Array.IndexOf(args, "-onlyA") >= 0;
            var labels = new[] { "무작위", "배급 전", "배급 후" };
            for (int i = 0; i < timing; ++i)
                yield return Click("사건 시점   /   " + labels[i] + "   〉");
            Verify(threeTimingOverride == timing, "timing");
            yield return Click("아침 시작  〉", "dawn");
            yield return Click("아지트 살펴보기  〉", "briefing");
            yield return Click("식사 시작 〉", "room");
            if (timing == 1)
            {
                yield return Click("정신 판정", "intro");
                Verify(unifiedCan.Result?.Success == successCase, "check");
                yield return Click("배급으로  〉", "result");
                Verify(unifiedHistory.TryGetOutcome(UnifiedCan, out var value) && value == successCase, "history");
            }
            Verify(survival.SharedFood == 5, "initial");
            if (timing != 2)
            {
                yield return Click("식량 1 지급", "meals");
                Verify(survival.SharedFood == 4, "A");
                yield return Click("식량 1 지급");
                Verify(survival.SharedFood == 4, "duplicate");
                if (!onlyA) yield return Click("식량 1 지급", "limit", true);
                Verify(survival.SharedFood == (onlyA ? 4 : 3) && survival.Survivors[0].Hunger == 4 &&
                    survival.Survivors[1].Hunger == (onlyA ? 0 : 2), "B");
            }
            yield return Click("배급 완료  〉");
            if (timing == 2) yield return Incidents();
            Verify(threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.ActionDecision &&
                survival.MealsCompletedToday, "meals closed");
            yield return Click("시험 행동 선택  〉", "action");
            if (timing == 3) yield return Incidents();
            yield return Click("결산 확인  〉", "settlement");
            Verify(host.Cycle.CurrentPhase == Downfall.Time.DayPhase.Morning, "still Morning");
            yield return Click("점심으로  〉", "summary");
            Verify(host.Cycle.CurrentPhase == Downfall.Time.DayPhase.Noon &&
                survival.SharedFood == (timing == 2 ? 5 : onlyA ? 4 : 3), "Noon");
            yield return null;
            yield return Click("저녁으로  〉", "noon");
            yield return Click("밤으로  〉", "evening");
            yield return Click("하루 마치기  〉", "night");
            Verify(host.Cycle.CurrentDay == 2 && host.Cycle.CurrentPhase == Downfall.Time.DayPhase.Dawn, "Day 2");
            yield return Click("아침 시작  〉");
            var history = RoomReview.PreviousMeals(survival);
            string expected = timing == 2 ? "미지급" : "지급";
            Verify(threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.DawnBriefing &&
                history.Contains("A  " + expected) && history.Contains("B  " + (onlyA ? "미지급" : expected)), "Day 2 meals");
            Debug.Log("DAY 2 " + history);
            yield return Click("아지트 살펴보기  〉", "briefing-day2-" + (onlyA ? "onlyA" : timing.ToString()));
            Debug.Log("SMOKE PASS timing=" + timing + " successCase=" + successCase + " food=" + survival.SharedFood);
            Application.Quit();
        }
        internal static bool secondRow;
    }
}
