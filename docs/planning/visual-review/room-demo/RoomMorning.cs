using Step = Downfall.Survival.MorningThreeTimingDemo<string>.Step;
using UnityEngine;

public sealed partial class RoomReview
{
    static readonly string[] timings = { "무작위", "배급 전", "배급 후", "아침행동 후" };

    public int OccurrenceMode { get; private set; }
    public string ReviewDay => skies[sky];

    string OccurrenceTitle => OccurrenceMode == 0
        ? "사건 발생   /   강제 시험   〉"
        : $"사건 발생   /   {ReviewDay}   {20 + OccurrenceMode * 10}%   〉";

    // Snapshot of the host step for this GUI pass. Never advances the simulation.
    internal Step? DisplayStep { private get; set; }

    bool DrawChecklist()
    {
        if (!DisplayStep.HasValue || DisplayStep == Step.DawnBriefing) return false;
        var step = DisplayStep.Value;
        string meal = step switch {
            Step.FreeInteraction => "시작",
            Step.BeforeMealsEvents => "사건 확인",
            Step.Meals => "배급 중",
            _ => "완료"
        };
        string action = step switch {
            Step.ActionDecision => "선택",
            Step.AfterActionEvents => "사건 확인",
            Step.ActionSettlement => "결산",
            Step.Complete => "완료",
            _ => "대기"
        };
        Panel(new Rect(38, 834, 360, 206), .91f);
        Label(new Rect(53, 842, 330, 44), "아침 할 일", 25, true);
        var first = new Rect(52, 892, 332, 65);
        var second = new Rect(52, 963, 332, 65);
        bool clicked = false;
        if (step == Step.FreeInteraction) clicked = Button(first, "식사 시작 〉");
        else Label(first, "식사    ·    " + meal, 29, meal != "완료");
        if (step == Step.ActionDecision) clicked = Button(second, "아침행동 선택 〉");
        else Label(second, "아침행동    ·    " + action, 29, action != "대기" && action != "완료");
        return clicked;
    }

    static string MealStatus(bool? received) =>
        received.HasValue ? (received.Value ? "지급" : "미지급") : "기록 없음";

    internal static string PreviousMeals(Downfall.Survival.DayOneSurvival game)
    {
        var roster = game.Survivors;
        return $"전날 배급    A  {MealStatus(roster[0].ReceivedMealPreviousDay)}     ·     B  {MealStatus(roster[1].ReceivedMealPreviousDay)}";
    }

    public bool MorningCard(int day, string title, string lead, string detail, string next,
        bool kitchen = false, System.Action<int> select = null, int timing = 0, bool village = false,
        Downfall.Survival.DayOneSurvival supplies = null, Downfall.Time.DayPhase supplyPhase = Downfall.Time.DayPhase.Morning)
    {
        var old = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1920 * scale) / 2,
            (Screen.height - 1080 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
        try
        {
            GUI.DrawTexture(new Rect(0, 0, 1920, 1080), kitchen ? kitchens[sky] : rooms[sky]);
            Panel(new Rect(0, 0, 1920, 1080), .18f);
            if (supplies != null) DrawSupplies(supplies, supplyPhase);
            bool checklistClick = !village && DrawChecklist();
            if (village) DrawVillage();
            Panel(new Rect(785, 130, 1030, 820), .91f);
            if (village) DrawBriefing(day, lead, detail);
            else
            {
                Label(new Rect(835, 189, 930, 52), $"오벵마을     /     {day}일차", 30, true);
                Label(new Rect(835, 268, 930, 98), title, 54);
                Panel(new Rect(890, 399, 820, 3), 1f);
                Label(new Rect(835, 442, 930, 82), lead, 36, true);
                if (select != null)
                {
                    if (Button(new Rect(945, 540, 710, 82), OccurrenceTitle))
                    {
                        OccurrenceMode = (OccurrenceMode + 1) % 4;
                        sky = Mathf.Max(0, OccurrenceMode - 1);
                    }
                    if (Button(new Rect(945, 648, 710, 71), "사건 시점   /   " + timings[timing] + "   〉"))
                        select((timing + 1) % timings.Length);
                }
                else
                {
                    Label(new Rect(835, 542, 930, 84), detail, 30);
                    Label(new Rect(835, 655, 930, 54), supplies != null ? "식량 이동 시연" : "아지트    ·    " + (kitchen ? "주방" : "거실"), 27);
                }
            }
            if (!Button(new Rect(945, 774, 710, 98), next) && !checklistClick) return false;
            selectedSite = -1;
            return true;
        }
        finally { GUI.matrix = old; }
    }
}
