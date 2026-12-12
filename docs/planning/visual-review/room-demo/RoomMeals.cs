using Downfall.Survival;
using UnityEngine;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

public sealed partial class RoomReview
{
    string mealNotice;

    public void DrawMeals(DayOneSurvival game, System.Action finish)
    {
        var old = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1920 * scale) / 2,
            (Screen.height - 1080 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
        try
        {
            GUI.DrawTexture(new Rect(0, 0, 1920, 1080), kitchens[sky]);
            DrawChecklist();
            Panel(new Rect(820, 110, 1000, 860), .91f);
            Label(new Rect(880, 160, 330, 70), "아침  /  식사 배급", 38, true);
            Label(new Rect(1380, 160, 370, 70), $"보유 식량   {game.SharedFood}", 34);
            for (int i = 0; i < game.Survivors.Count; i++)
            {
                var person = game.Survivors[i];
                string name = person.Name.Replace("Survivor ", "생존자 ");
                int y = 280 + i * 158;
                Panel(new Rect(880, y, 880, 136), .78f);
                Label(new Rect(890, y, 240, 136), name, 34);
                Label(new Rect(1130, y, 280, 136), $"포만도   {person.Hunger}", 31);
                if (Button(new Rect(1440, y + 22, 280, 92), "식량 1 지급"))
                {
                    mealNotice = game.ServeMeal(i) switch
                    {
                        Outcome.Success => $"{name}에게 식량 1개를 지급했습니다.",
                        Outcome.MealLimitReached => "오늘 받을 수 있는 식량을 모두 받았습니다.",
                        Outcome.FullHungerOutsideDemoScope => "이미 배가 부릅니다.",
                        Outcome.AwayFromHideout => "아지트에 없는 생존자입니다.",
                        Outcome.InsufficientFood => "남은 식량이 없습니다.",
                        var error => $"지급 불가  ({error})"
                    };
                }
            }
            Label(new Rect(870, 620, 900, 70), mealNotice ?? "식량을 지급할 생존자를 선택하세요.", 32, true);
            Label(new Rect(870, 728, 900, 60), "배급을 마치면 오늘은 추가 지급할 수 없습니다.", 29);
            if (Button(new Rect(1070, 814, 500, 96), "배급 완료  〉"))
            {
                mealNotice = null;
                finish();
            }
        }
        finally { GUI.matrix = old; }
    }
}
