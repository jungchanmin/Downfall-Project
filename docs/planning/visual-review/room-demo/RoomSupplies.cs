using UnityEngine;
using Downfall.Survival;
using Downfall.Time;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

public sealed partial class RoomReview
{
    string transferNotice;
    DayPhase? noticePhase;

    void DrawSupplies(DayOneSurvival game, DayPhase phase)
    {
        if (noticePhase != phase)
        {
            noticePhase = phase;
            transferNotice = null;
        }
        Panel(new Rect(55, 130, 680, 680), .94f);
        Label(new Rect(75, 160, 640, 64), $"아지트 식량   {game.SharedFood}개", 35, true);
        for (int i = 0; i < game.Survivors.Count; i++)
        {
            var person = game.Survivors[i];
            int y = 250 + 190 * i;
            string name = person.Name.Replace("Survivor ", "생존자 ");
            string location = person.IsAway ? "외출 중" : "아지트";
            Label(new Rect(70, y, 650, 60), $"{name}   /   {location}   /   소지 식량 {person.PersonalFood}개", 28);
            var left = new Rect(90, y + 69, 295, 78);
            var right = new Rect(403, y + 69, 295, 78);
            var full = new Rect(90, y + 69, 608, 78);
            if (phase == DayPhase.Morning && Button(full, "외출용 식량 2개 지급"))
                TransferResult(game.SupplyExpedition(i, 2), name + "에게 식량 2개를 지급했습니다.");
            if (phase == DayPhase.Noon)
            {
                if (Button(left, "외출하기")) TransferResult(game.Depart(i), name + " 외출 완료");
                if (Button(right, "식량 1개 발견")) TransferResult(game.FindFood(i, 1), "개인 소지 식량이 1개 늘었습니다.");
            }
            if (phase == DayPhase.Evening && Button(full, "복귀 확인"))
            {
                int amount = person.PersonalFood;
                TransferResult(game.ConfirmReturn(i), $"복귀 완료  ·  창고에 식량 {amount}개를 넣었습니다.");
            }
        }
        Label(new Rect(75, 638, 640, 128), transferNotice ?? "식량 이동 시연", 27, true);
    }

    void TransferResult(Outcome result, string success)
    {
        transferNotice = result switch {
            Outcome.Success => success,
            Outcome.AwayFromHideout => "이미 외출한 생존자입니다.",
            Outcome.AlreadyAtHideout => "아지트에 있는 생존자입니다.",
            Outcome.InsufficientFood => "아지트의 식량이 부족합니다.",
            Outcome.InvalidQuantity => "처리할 수 없는 수량입니다.",
            _ => $"처리 실패 ({result})"
        };
    }

    public bool DrawLaterPhase(DayOneSurvival game, DayPhase phase, int day)
    {
        bool night = phase == DayPhase.Night;
        int away = 0;
        foreach (var person in game.Survivors) if (person.IsAway) away++;
        string title = phase == DayPhase.Noon ? "점심" : night ? "밤" : "저녁";
        string detail = phase == DayPhase.Noon ? "외출 중 발견한 식량은 개인이 소지합니다." :
            night ? (day == DayCycle.CampaignDays ? "마지막 날입니다." : "하루를 마치면 새벽으로 넘어갑니다.") :
            "복귀를 확인하면 개인 식량이 창고로 돌아옵니다.";
        string next = phase == DayPhase.Noon ? "저녁으로  〉" : night ? "하루 마치기  〉" : "밤으로  〉";
        return MorningCard(day, title, $"아지트 식량 {game.SharedFood}개    ·    외출 중 {away}명",
            detail, next, supplies: game, supplyPhase: phase);
    }
}
