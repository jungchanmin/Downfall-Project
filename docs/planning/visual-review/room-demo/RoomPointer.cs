using UnityEngine;
using System.Collections;
using Step = Downfall.Survival.MorningThreeTimingDemo<string>.Step;

public sealed partial class RoomReview
{
    internal string MapSelection => SiteSummary();
    internal float ScrollY => storyScroll.y;
    internal bool Kitchen => inKitchen;
    internal int Selected => selected;
    internal bool Answered => replied;
    internal float WalkTime => elapsed;
}

namespace Downfall.Survival
{
    public sealed partial class DayOneSurvivalView
    {
        internal static readonly bool PointerMode = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pointer") >= 0;
        Event pendingInput;
        internal static void MapPointer()
        {
            if (positionOverride.HasValue)
                Event.current.mousePosition = GUI.matrix.inverse.MultiplyPoint3x4(positionOverride.Value);
        }
        static Vector2? positionOverride;

        // Only in the disposable player. Keep GUI.Button and GUI.BeginScrollView intact.
        void OnGUI()
        {
            if (pendingInput == null || Event.current.type != EventType.Layout)
            {
                DrawPlayer();
                return;
            }
            var ev = Event.current;
            var position = ev.mousePosition;
            var delta = ev.delta;
            ev.type = pendingInput.type;
            ev.mousePosition = pendingInput.mousePosition;
            ev.delta = pendingInput.delta;
            ev.button = 0;
            ev.clickCount = 1;
            positionOverride = pendingInput.mousePosition;
            pendingInput = null;
            try { DrawPlayer(); }
            finally {
                positionOverride = null;
                ev.type = EventType.Layout;
                ev.mousePosition = position;
                ev.delta = delta;
            }
            // Preserve the layout pass required by the Noon GUILayout panel.
            if (host.Cycle.CurrentPhase == Downfall.Time.DayPhase.Noon) DrawPlayer();
        }

        void Check(bool ok, string step)
        {
            if (ok) return;
            Debug.LogError("POINTER FAIL " + step);
            Application.Quit(1);
            throw new System.InvalidOperationException(step);
        }

        IEnumerator Send(EventType type, float x, float y)
        {
            float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
            pendingInput = new Event {
                type = type, button = 0, clickCount = 1,
                mousePosition = new Vector2(Screen.width / 2f + (x - 960) * scale,
                    Screen.height / 2f + (y - 540) * scale),
                delta = Vector2.zero
            };
            yield return new WaitForEndOfFrame();
            yield return null;
            Check(pendingInput == null, "event dispatch");
        }

        IEnumerator Click(float x, float y)
        {
            yield return Send(EventType.MouseDown, x, y);
            yield return Send(EventType.MouseUp, x, y);
        }

        IEnumerator CaptureRoom(string name)
        {
            ScreenCapture.CaptureScreenshot(Application.dataPath + "/../" + name + ".png");
            yield return new WaitForEndOfFrame();
            yield return null;
        }

        IEnumerator RunPointer()
        {
            yield return new WaitForEndOfFrame();
            yield return null;
            var names = new[] { "고요의 날", "전조의 날", "멸망의 날", "고요의 날" };
            for (int i = 0; i < names.Length; i++)
            {
                yield return Click(1300, 578);
                Check(roomView.OccurrenceMode == (i + 1) % 4 && roomView.ReviewDay == names[i] &&
                    threeTimingOccurrenceMode == roomView.OccurrenceMode, "day mode " + i);
                if (i == 1) ScreenCapture.CaptureScreenshot(Application.dataPath + "/../omen.png");
            }
            yield return Click(1300, 680);
            Check(threeTimingOverride == 1, "timing");
            yield return Click(1300, 820);
            Check(threeTimingDemo?.Current == Step.DawnBriefing, "briefing");
            yield return Click(182, 755);
            Check(roomView.MapSelection.Contains("괴물 표식"), "monster");
            yield return Click(384, 635);
            Check(roomView.MapSelection.Contains("교류 표식") && survival.SharedFood == 5 &&
                threeTimingDemo.Current == Step.DawnBriefing, "contact");
            yield return Click(1200, 490);
            Check(roomView.MapSelection.Contains("공장"), "monster notice");
            yield return Click(1200, 590);
            Check(roomView.MapSelection.Contains("상점가") && survival.SharedFood == 5 &&
                threeTimingDemo.Current == Step.DawnBriefing, "contact notice");
            ScreenCapture.CaptureScreenshot(Application.dataPath + "/../village.png");
            yield return Click(1300, 820);
            Check(threeTimingDemo.Current == Step.FreeInteraction &&
                roomView.MapSelection.Contains("선택하세요"), "room and map reset");
            yield return CaptureRoom("lounge");
            for (int person = 0; person < 3; ++person)
            {
                string suffix = person == 0 ? "" : person == 1 ? "-scarf" : "-fire";
                float x = person == 0 ? 410 : 1450;
                if (person == 1)
                {
                    // Target the current walking position without freezing the animation.
                    float t = roomView.WalkTime;
                    x = Mathf.Lerp(835, 1170, t < 6 ? t / 2.4f : 1 - (t - 6) / 2.4f);
                }
                yield return Click(x, person == 0 ? 510 : 570);
                Check(roomView.Selected == person && !roomView.Answered, "portrait" + suffix);
                yield return CaptureRoom("portrait" + suffix);
                yield return Click(1100, 810);
                Check(roomView.Selected == person && roomView.Answered, "talk" + suffix);
                yield return CaptureRoom("reply" + suffix);
                yield return Click(1600, 810);
                Check(roomView.Selected == -1 && !roomView.Kitchen &&
                    threeTimingDemo.Current == Step.FreeInteraction, "return" + suffix);
            }
            yield return Click(1780, 105);
            Check(roomView.Kitchen, "map");
            yield return CaptureRoom("kitchen");
            yield return Click(220, 995);
            Check(threeTimingDemo.Current == Step.FreeInteraction && roomView.Kitchen, "action locked");
            yield return Click(220, 925);
            Check(showThreeTimingEvent && unifiedCan.Result == null, "intro");
            yield return Click(250, 500);
            Check(roomView.ScrollY == 0, "outside");
            yield return Click(1760, 748);
            Check(roomView.ScrollY > 0, "scrollbar");
            yield return Click(1760, 748);
            var bottom = roomView.ScrollY;
            yield return Click(1760, 748);
            Check(bottom > 0 && Mathf.Approximately(bottom, roomView.ScrollY), "end");
            ScreenCapture.CaptureScreenshot(Application.dataPath + $"/../bottom-{Screen.width}x{Screen.height}.png");
            yield return new WaitForEndOfFrame();
            yield return null;
            yield return Click(1190, 930);
            Check(unifiedCan.Result != null && roomView.ScrollY == 0, "result reset");
            yield return Click(1760, 748);
            Check(roomView.ScrollY > 0, "result scrollbar");
            yield return Click(1190, 930);
            Check(threeTimingDemo.Current == Step.Meals && survival.SharedFood == 5, "meals");
            yield return Click(1580, 350);
            Check(survival.SharedFood == 4, "serve");
            yield return Click(1320, 860);
            Check(threeTimingDemo.Current == Step.ActionDecision, "closed");
            yield return Click(280, 355);
            Check(survival.SharedFood == 2 && survival.Survivors[0].PersonalFood == 2, "pack");
            yield return Click(220, 995);
            Check(threeTimingDemo.Current == Step.ActionSettlement, "action");
            yield return Click(1300, 820);
            Check(threeTimingDemo.Current == Step.Complete, "settled");
            yield return Click(1300, 820);
            Check(host.Cycle.CurrentPhase == Downfall.Time.DayPhase.Noon, "noon");
            yield return Click(525, 355);
            Check(survival.Survivors[0].PersonalFood == 2, "no find before departure");
            yield return Click(200, 355);
            yield return Click(525, 355);
            Check(survival.Survivors[0].IsAway && survival.Survivors[0].PersonalFood == 3 && survival.SharedFood == 2, "find");
            ScreenCapture.CaptureScreenshot(Application.dataPath + "/../away.png");
            yield return Click(1300, 820);
            Check(survival.SharedFood == 2 && survival.Survivors[0].IsAway, "pending return");
            yield return Click(300, 355);
            yield return Click(300, 355);
            Check(!survival.Survivors[0].IsAway && survival.Survivors[0].PersonalFood == 0 && survival.SharedFood == 5, "return once");
            yield return Click(1300, 820);
            yield return Click(1300, 820);
            Check(host.Cycle.CurrentDay == 2 && host.Cycle.CurrentPhase == Downfall.Time.DayPhase.Dawn, "next dawn");
            Debug.Log($"POINTER PASS {Screen.width}x{Screen.height} bottom={bottom}");
            Application.Quit();
        }
    }
}
