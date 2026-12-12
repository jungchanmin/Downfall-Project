using UnityEngine;

public sealed partial class RoomReview
{
    static readonly string[] timings = { "무작위", "배급 전", "배급 후", "아침행동 후" };

    public int OccurrenceMode { get; private set; }
    public string ReviewDay => skies[sky];

    string OccurrenceTitle => OccurrenceMode == 0
        ? "사건 발생   /   강제 시험   〉"
        : $"사건 발생   /   {ReviewDay}   {20 + OccurrenceMode * 10}%   〉";

    static string MealStatus(bool? received) =>
        received.HasValue ? (received.Value ? "지급" : "미지급") : "기록 없음";

    internal static string PreviousMeals(Downfall.Survival.DayOneSurvival game)
    {
        var roster = game.Survivors;
        return $"전날 배급    A  {MealStatus(roster[0].ReceivedMealPreviousDay)}     ·     B  {MealStatus(roster[1].ReceivedMealPreviousDay)}";
    }

    public bool MorningCard(int day, string title, string lead, string detail, string next,
        bool kitchen = false, System.Action<int> select = null, int timing = 0, bool village = false)
    {
        var old = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1920 * scale) / 2,
            (Screen.height - 1080 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
        try
        {
            GUI.DrawTexture(new Rect(0, 0, 1920, 1080), kitchen ? kitchens[sky] : rooms[sky]);
            Panel(new Rect(0, 0, 1920, 1080), .18f);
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
                    Label(new Rect(835, 655, 930, 54), "아지트    ·    " + (kitchen ? "주방" : "거실"), 27);
                }
            }
            if (!Button(new Rect(945, 774, 710, 98), next)) return false;
            selectedSite = -1;
            return true;
        }
        finally { GUI.matrix = old; }
    }
}
