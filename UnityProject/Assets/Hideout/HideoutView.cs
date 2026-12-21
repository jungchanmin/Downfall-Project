using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using Downfall.Time;
using Downfall.Survival;
using Cmd = Downfall.Survival.HideoutCommand;
using Step = Downfall.Survival.MorningThreeTimingDemo<string>.Step;

[RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
public sealed partial class HideoutView : MonoBehaviour
{
    [SerializeField] Texture2D livingRoom;
    [SerializeField] Texture2D kitchen;
    public bool HasRooms => livingRoom && kitchen;
    HideoutSession session;
    Font font;
    int lastClick = -1;
    static readonly Color Ink = new Color32(17, 24, 29, 244);
    static readonly Color Gold = new Color32(244, 198, 121, 255);

    void Start()
    {
        if (!HasRooms) throw new System.InvalidOperationException("Missing hideout background.");
        font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "맑은 고딕", "Arial" }, 32);
        session = new HideoutSession();
        ValidateCast(session);
        var events = new GameObject("Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
        events.transform.SetParent(transform, false);
        Render();
    }

    void OnDestroy()
    {
        session?.Dispose();
        if (font) Destroy(font);
    }

    RectTransform page;
    RectTransform Box(string title, float x, float y, float w, float h)
    {
        var r = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(page, false);
        r.anchorMin = r.anchorMax = new Vector2(.5f,.5f);
        r.sizeDelta = new Vector2(w,h);
        r.anchoredPosition = new Vector2(x,y);
        return r;
    }

    Image Panel(string title, float x, float y, float w, float h, Color color)
    {
        var image = Box(title,x,y,w,h).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    void Label(string title, float x, float y, int size, Color color, float width = 1150)
    {
        var label = Box(title,x,y,width,80).gameObject.AddComponent<Text>();
        label.supportRichText = false;
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.text = title;
        label.color = color;
        label.raycastTarget = false;
    }

    void Button(Cmd command, string title, float x = 0, float y = -105)
    {
        var face = Panel(command.ToString(), x,y,312,76,Gold);
        var button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        var colors = button.colors;
        colors.highlightedColor = new Color(1.3f,1.3f,1.3f);
        colors.pressedColor = Color.gray;
        button.colors = colors;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        int revision = session.Revision;
        button.onClick.AddListener(() =>
        {
            if (lastClick == Time.frameCount || !session.Try(command, revision)) return;
            lastClick = Time.frameCount;
            Render();
        });
        Label(title,x,y,27,Ink,306);
    }

    void Card(string heading, string detail)
    {
        Panel("Shade",0,0,4000,3000,new Color(0,0,0,.48f));
        Panel("Dialog",0,0,1160,400,Ink);
        Panel("Rule",0,198,1160,4,Gold);
        Label(heading,0,104,44,Gold);
        Label(detail,0,14,27,Color.white);
    }

    static string ActionName(Cmd? action) => action == Cmd.Rest ? "휴식" :
        action == Cmd.Guard ? "거점 정비·경계" : "대화·면담";

    void Render()
    {
        if (page) { page.gameObject.SetActive(false); Destroy(page.gameObject); }
        page = new GameObject("Page", typeof(RectTransform)).GetComponent<RectTransform>();
        page.SetParent(transform,false);
        page.anchorMin = Vector2.zero;
        page.anchorMax = Vector2.one;
        page.offsetMin = page.offsetMax = Vector2.zero;
        var room = session.InKitchen ? "주방" : "거실";
        var bg = Box("Interior",0,0,1920,1080).gameObject.AddComponent<RawImage>();
        bg.texture = session.InKitchen ? kitchen : livingRoom;
        var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = (float)bg.texture.width / bg.texture.height;
        Debug.Log($"[Hideout] {session.Revision} Day {session.Day} {session.Phase} {session.Stage} room={room} map={session.MapOpen} action={session.Action} food={session.Food}");
        Panel("Status",0,467,1800,90,Ink);
        Label($"DAY  {session.Day:00}     /     {room}",-690,467,29,Gold,400);
        Label($"생존자  {session.Roster.Count}      공용 식량  {session.Food}",665,467,26,Color.white,420);
        if (session.Ended) { Card("25일 종료","시연을 마쳤습니다."); return; }
        if (session.Phase == DayPhase.Dawn)
        {
            Card("새벽 보고", session.Day == 1 ? "생존자 3명   /   공용 식량 5개" : "새로운 하루가 시작되었습니다. 허기가 반영되었습니다.");
            Button(Cmd.ReadReport,"아침 시작");
        }
        else if (session.Phase != DayPhase.Morning)
        {
            var phase = session.Phase == DayPhase.Noon ? "점심" : session.Phase == DayPhase.Evening ? "저녁" : "밤";
            Card(phase,"아침 이후의 활동은 이번 시연에서 생략합니다.");
            Button(Cmd.Advance,"다음 시간으로");
        }
        else if (session.Pending)
        {
            Card("아침 사건",session.Incident);
            Button(Cmd.FinishEvent,"확인");
        }
        else if (session.Speaker != null) DrawConversation();
        else if (session.MapOpen)
        {
            Card("거점 지도","현재 위치   /   " + room);
            Button(Cmd.LivingRoom,"거실",-350);
            Button(Cmd.Kitchen,"주방");
            Button(Cmd.CloseMap,"닫기",350);
        }
        else if (session.Stage == Step.FreeInteraction)
        {
            DrawCast();
            Panel("Dock",0,-450,1800,130,Ink);
            Label(session.InKitchen ? "주방에서 배급을 시작할 수 있습니다." : "생존자를 선택해 말을 걸어 보세요.",-470,-450,27,Color.white,810);
            Button(Cmd.OpenMap,"거점 지도",300,-450);
            if (session.InKitchen) Button(Cmd.BeginMeals,"배급 시작",700,-450);
        }
        else if (session.Stage == Step.Meals)
        {
            Card("아침 배급","이번 시연에서는 식량을 나누지 않고 진행합니다.");
            Button(Cmd.CloseMeals,"무배급 마감",-260);
        }
        else if (session.Stage == Step.ActionDecision)
        {
            Card("아침행동 선택","행동에 따른 수치 변화는 아직 적용되지 않습니다.");
            Button(Cmd.Rest,ActionName(Cmd.Rest),-350);
            Button(Cmd.Guard,ActionName(Cmd.Guard));
            Button(Cmd.Talk,ActionName(Cmd.Talk),350);
        }
        else
        {
            Card("아침행동 결산",ActionName(session.Action));
            Button(Cmd.Settle,"점심으로",260);
        }
    }
}
