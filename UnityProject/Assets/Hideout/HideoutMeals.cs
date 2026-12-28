using UnityEngine;
using UnityEngine.UI;
using Downfall.Survival;
using Cmd = Downfall.Survival.HideoutCommand;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

public sealed partial class HideoutView
{
    string feedback;

    void DrawReport()
    {
        if (session.Day == 1)
        {
            Card("새벽 보고", $"생존자 {session.Roster.Count}명   /   공용 식량 {session.Food}개");
            return;
        }
        Card("새벽 보고    /    어제의 배급"," ");
        int i = 0;
        foreach (var person in session.Roster)
        {
            string state = person.ReceivedMealPreviousDay == true ? "수령" : "미수령";
            Label(person.Name + "   " + state, (i++-1)*370,12,26,Color.white,365);
            Debug.Log($"[Yesterday] Day {session.Day} {person.Id} received={person.ReceivedMealPreviousDay}");
        }
        Label("새벽에 생존자 전원의 허기가 감소했습니다.",0,-264,27,Color.white);
    }

    void DrawMeals()
    {
        Panel("Meals",0,0,1440,792,Ink);
        Panel("Rule",0,394,1440,4,Gold);
        Label("아침 배급",-445,310,46,Gold,440);
        Label($"공용 식량    {session.Food} 개",451,310,33,Gold,460);
        int i = 0;
        foreach (var person in session.Roster)
        {
            int y = 166-i++*142;
            Panel("Row",0,y,1320,130,new Color32(40,51,57,255));
            var art = Art(person.Id);
            Picture(art.figure,art.figureUv,-586,y,112,118);
            Label(person.Name,-363,y,31,Color.white,320);
            Label(person.IsAway ? "부재 중" : $"배급   {person.MealsToday} 개",-35,y,30,Gold,248);
            if (person.IsAway) continue;
            int revision = session.Revision;
            if (person.MealsToday > 0)
                Control("Undo_"+person.Id,"되돌리기",253,y,220,() => EditMeal(person,Cmd.UndoMeal,revision));
            Control("Serve_"+person.Id,"1개 지급",506,y,220,() => EditMeal(person,Cmd.Serve,revision));
        }
        Label(feedback ?? "마감 전에는 지급한 식량을 한 개씩 되돌릴 수 있습니다.",-196,-298,26,Color.white,902);
        Button(Cmd.CloseMeals,"배급 마감",465,-298);
    }

    void EditMeal(DayOneSurvival.Survivor person, Cmd command, int revision)
    {
        bool accepted = session.Try(command,revision,person.Id);
        string message = accepted ? (command == Cmd.Serve ? "식량 1개 지급" : "식량 1개 회수") :
            session.MealResult == Outcome.InsufficientFood ? "공용 식량이 부족합니다." :
            session.MealResult == Outcome.MealLimitReached ? "오늘 받을 수 있는 양을 모두 받았습니다." :
            "지금은 배급을 변경할 수 없습니다.";
        feedback = person.Name + "   /   " + message;
        Debug.Log($"[Meals] {command} {person.Id} {session.MealResult} count={person.MealsToday} food={session.Food}");
    }

    void DrawMealSummary()
    {
        feedback = null;
        Panel("Summary",0,22,1320,726,Ink);
        Panel("Rule",0,383,1320,4,Gold);
        Label("배급 마감    /    공용 식량 " + session.Food + "개",0,302,36,Gold);
        int i = 0;
        foreach (var person in session.Roster)
        {
            int x = (i++-1)*406;
            Label(person.Name+"   "+person.MealsToday+"개",x,202,27,Color.white,397);
            var cue = session.Reaction(person.Id);
            if (cue == null) continue;
            int revision = session.Revision;
            Control("Reaction_"+person.Id,"반응 보기",x,117,265,() =>
            {
                if (!session.Try(Cmd.MealReaction,revision,person.Id)) return;
                preview = -1;
                Show(book.Find(person.Id,cue));
            });
        }
        Label("아침행동 선택",0,9,32,Gold);
        Label("행동에 따른 수치 변화는 아직 적용되지 않습니다.",0,-296,25,Color.white);
    }

    void DrawCan()
    {
        Panel("Incident",0,0,1540,814,Ink);
        Label("품속의 통조림",0,343,43,Gold);
        bool? success = session.CanSuccessToday;
        var text = Box("Story",0,35,1390,519).gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = 29;
        text.alignment = TextAnchor.MiddleLeft;
        text.supportRichText = false;
        text.text = success == null ? CanStory.Intro : success.Value ? CanStory.Success : CanStory.Failure;
        if (success.HasValue)
            Label(success.Value ? "판정 성공   /   정신력과 멘탈 감소" : "판정 실패   /   정신력과 멘탈 감소",0,-252,25,Gold);
        Button(success.HasValue ? Cmd.FinishEvent : Cmd.ResolveCan,success.HasValue ? "배급으로" : "계속",0,-337);
    }
}
