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

        System.Collections.IEnumerator Start()
        {
            yield return null;
            threeTimingOverride = 1;
            Verify(dawnTransition.CompletePhase(), "Dawn");
            threeTimingDemo.FinishBriefing();
            string[] buttons = { "식사 시작 〉", "정신 판정", "배급으로  〉", "식량 1 지급",
                "식량 1 지급", "식량 1 지급", "배급 완료  〉" };
            int[] stock = { 5, 5, 5, 4, 4, 3, 3 };
            for (int i = 0; i < buttons.Length; i++)
            {
                yield return new WaitForEndOfFrame();
                if (i >= 1 && i <= 5)
                    ScreenCapture.CaptureScreenshot(Application.dataPath + "/../step" + i + ".png");
                yield return null;
                secondRow = i == 5;
                press = buttons[i];
                yield return new WaitForEndOfFrame();
                Verify(press == null && survival.SharedFood == stock[i], buttons[i] + " step " + i);
                if (i == 1) Verify(unifiedCan.Result?.Success == successCase, "check");
                if (i == 2) Verify(unifiedHistory.TryGetOutcome(UnifiedCan, out var value) && value == successCase, "history");
            }
            Verify(threeTimingDemo.Current == MorningThreeTimingDemo<string>.Step.ActionDecision &&
                survival.MealsCompletedToday && survival.Survivors[0].Hunger == 4 &&
                survival.Survivors[1].Hunger == 2, "settlement");
            Debug.Log("SMOKE PASS success=" + successCase + " food=" + survival.SharedFood);
            Application.Quit();
        }
        internal static bool secondRow;
    }
}
