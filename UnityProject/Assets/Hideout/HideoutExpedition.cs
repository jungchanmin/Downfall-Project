using UnityEngine;
using Downfall.Time;
using Downfall.Survival;
using Cmd = Downfall.Survival.HideoutCommand;

public sealed partial class HideoutView
{
    bool editingParty;
    string partyFeedback;

    void OpenParty(float x, float y)
    {
        Control("PrepareParty", $"외출 준비   {session.Party.Count}명", x, y, 312,
            () => { editingParty = true; partyFeedback = null; });
    }

    void PartyButton(Cmd cmd, SurvivorId id, string text, int x, int y)
    {
        int revision = session.Revision;
        Control(cmd + "_" + id, text, x, y, 196, () =>
        {
            partyFeedback = session.Try(cmd, revision, id) ? null :
                "변경할 수 없습니다. 편성과 남은 식량을 확인하세요.";
        });
    }

    void DrawParty()
    {
        Panel("Preparation", 0, 0, 1560, 788, Ink);
        Label("외출 준비", -520, 316, 44, Gold, 360);
        Label($"공용 식량   {session.Food}개", 490, 316, 32, Gold, 400);
        Label("보급 없이 출발할 수 있습니다. 편성에서 빼면 이번 보급분이 즉시 반환됩니다.", 0, 230, 26, Color.white, 1450);
        int y = 124;
        foreach (var p in session.Roster)
        {
            int order = 0;
            for (int i = 0; i < session.Party.Count; i++)
                if (session.Party[i] == p) order = i + 1;
            bool joined = order != 0;
            Panel("SupplyRow", 0, y, 1440, 110, new Color32(40,51,57,255));
            Label((joined ? order + "   " : "") + p.Name, -518, y, 29, Color.white, 370);
            Label(joined ? $"보급  {p.Packed}개" : "거점 잔류", -196, y, 27, Gold, 245);
            PartyButton(joined ? Cmd.Remove : Cmd.Join, p.Id, joined ? "편성 취소" : "편성 추가", 92, y);
            if (joined && p.Packed > 0) PartyButton(Cmd.Unpack, p.Id, "1개 회수", 300, y);
            if (joined && session.Food > 0) PartyButton(Cmd.Pack, p.Id, "1개 보급", 508, y);
            y -= 126;
        }
        Label(partyFeedback ?? (session.Party.Count == 0 ? "전원 거점에 남습니다." :
            $"외출 예정   {session.Party.Count}명   ·   점심에 출발합니다."), -206, -290, 26, Color.white, 950);
        Control("CloseParty", "준비 마치기", 480, -290, 310, () => editingParty = false);
    }

    void DrawLaterPhase()
    {
        if (session.Phase == DayPhase.Noon && session.Finder != null)
        {
            var p = session.Finder;
            Card("점심   /   탐험", session.Discovered
                ? $"{p.Name}   ·   식량 1개 발견   ·   개인 소지 {p.PersonalFood}개"
                : $"외출 {session.Party.Count}명   ·   {p.Name}의 발견품을 확인하세요.");
            if (session.Discovered) Button(Cmd.Advance, "귀환하기", 225);
            else Button(Cmd.Discover, "발견품 확인", -225);
            return;
        }
        if (session.Phase == DayPhase.Evening && session.Receipt != null)
        {
            var report = session.Receipt;
            Panel("ReturnReport", 0, 0, 1360, 726, Ink);
            Label("저녁   /   귀환 보고", 0, 277, 42, Gold);
            Label($"공용 식량   {report.Before}개 → {report.After}개", 0, 182, 32, Color.white);
            int y = 85;
            foreach (var entry in report.Entries)
            {
                Label($"{entry.Name}      보급 {entry.Packed}개      발견 {entry.Found}개      반환 {entry.Returned}개",
                    0, y, 29, Color.white);
                y -= 87;
            }
            Button(Cmd.Advance, "밤으로", 0, -250);
            return;
        }
        bool night = session.Phase == DayPhase.Night;
        Card(night ? "밤" : session.Phase == DayPhase.Noon ? "점심" : "저녁",
            night ? "하루를 마칩니다." : "오늘은 전원이 거점에 남았습니다.");
        Button(Cmd.Advance, "다음 시간으로");
    }
}
