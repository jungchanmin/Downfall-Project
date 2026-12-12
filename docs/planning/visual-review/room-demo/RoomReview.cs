using UnityEngine;
using System.IO;

public sealed class RoomReview : MonoBehaviour
{
    Texture2D people, avatars;
    Texture2D[] rooms, kitchens;
    readonly string[] skies = { "고요의 날", "전조의 날", "멸망의 날" };
    int sky;
    Font font;
    int selected = -1;
    bool replied;
    readonly Rect[] seats = {
        new Rect(290,373,236,287), new Rect(775,383,265,396), new Rect(1340,422,230,337)
    };
    // Bounds in the top-origin SD sheet, including padding around each pose.
    readonly Rect[] crops = {
        new Rect(158,172,440,535), new Rect(852,5,480,717), new Rect(1590,104,417,611)
    };
    readonly string[] names = { "책을 읽는 생존자", "붉은 목도리의 생존자", "벽난로 옆 생존자" };
    readonly string[] hello = { "잠깐 앉을래요? 이쪽 자리가 따뜻해요.", "좋은 아침. 커피 좀 마실래요?", "불이 좀 살아났어요. 이제 살 것 같네." };
    readonly string[] answer = { "같은 줄만 세 번 읽었어요. 창밖이 자꾸 신경 쓰여서요.", "잠은 좀 설쳤지만 괜찮아요. 여기 오니 좀 낫네요.", "손이 좀 녹으니 한결 나아요. 당신은요?" };

    static Texture2D Load(string file)
    {
        var tex = new Texture2D(2,2);
        if (!tex.LoadImage(File.ReadAllBytes(Path.Combine(Application.streamingAssetsPath,file)),true))
            throw new InvalidDataException(file);
        return tex;
    }

    void Awake()
    {
        avatars = Load("avatars.png");
        rooms = new[] { Load("quiet-room.png"), Load("omen-room.png"), Load("interior.png") };
        walk = Load("walk.png");
        kitchens = new[] { Load("quiet-kitchen.png"), Load("omen-kitchen.png"), Load("kitchen.png") };
        people = Load("people.png");
        font = Font.CreateDynamicFontFromOSFont("Malgun Gothic",32);
    }

    static void Panel(Rect rect, float opacity)
    {
        GUI.color = new Color(.045f,.06f,.075f,opacity);
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Label(Rect rect,string text,int size,bool gold=false)
    {
        var style = new GUIStyle(GUI.skin.label) { font=font, fontSize=size, alignment=TextAnchor.MiddleCenter };
        style.normal.textColor = gold ? new Color(1,.8f,.48f) : Color.white;
        GUI.Label(rect,text,style);
    }

    bool Button(Rect rect,string title)
    {
        bool hover = rect.Contains(Event.current.mousePosition);
        Panel(rect,hover ? .98f : .82f);
        Label(rect,title,28,hover);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }

    bool inKitchen;
    string observation;

    Texture2D walk;
    float elapsed;
    bool hovering;

    void Update()
    {
        if (!inKitchen && selected < 0 && !hovering)
            elapsed = (elapsed + UnityEngine.Time.deltaTime) % 12f;
    }

    Rect Walker()
    {
        bool left = elapsed >= 6;
        float phase = elapsed % 6f;
        float progress = Mathf.Clamp01(phase / 2.4f);
        float center = Mathf.Lerp(835,1170,left ? 1-progress : progress);
        int frame = phase < 2.4f ? (int)(phase * 5) % 4 : (phase > 3.3f && phase < 4.7f ? 5 : 4);
        float u = (frame % 3 + (left ? 1 : 0)) / 3f;
        GUI.DrawTextureWithTexCoords(new Rect(center-220,389,440,440),walk,
            new Rect(u,frame < 3 ? .5f : 0,left ? -1f/3 : 1f/3,.5f));
        return new Rect(center-124,393,248,385);
    }

    void Navigate()
    {
        Panel(new Rect(1510,32,370,150),.85f);
        for (int i=0;i<2;i++)
        {
            bool current = (i==1)==inKitchen;
            var tile = new Rect(1530+i*165,50,165,114);
            GUI.color = current ? new Color(1,.76f,.37f) : Color.gray;
            GUI.DrawTexture(tile,Texture2D.whiteTexture);
            GUI.color=Color.white;
            Panel(new Rect(tile.x+3,53,159,108),current ? .67f : .96f);
            Label(tile,i==0 ? "거실" : "주방",26,current);
            if (current) Label(new Rect(tile.x,121,165,36),"●",17,true);
            if (GUI.Button(tile,GUIContent.none,GUIStyle.none) && !current)
                ChangeRoom();
        }
        Panel(new Rect(1691,90,8,34),1f);
        var door=new Rect(inKitchen ? 0 : 1775,200,145,590);
        var caption=new Rect(door.x,365,145,60);
        Panel(caption,.82f);
        Label(caption,inKitchen ? "〈 거실" : "주방 〉",27,true);
        if (GUI.Button(door,GUIContent.none,GUIStyle.none)) ChangeRoom();
    }

    void ChangeRoom()
    {
        hovering=false;
        inKitchen=!inKitchen;
        observation=null;
    }

    void Inspect(Rect area,string title,string message)
    {
        if (area.Contains(Event.current.mousePosition)) ButtonLabel(area,title);
        if (GUI.Button(area,GUIContent.none,GUIStyle.none)) observation=message;
    }

    void OnGUI()
    {
        var old = GUI.matrix;
        float scale = Mathf.Min(Screen.width/1920f,Screen.height/1080f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1920*scale)/2,(Screen.height-1080*scale)/2,0),
            Quaternion.identity,Vector3.one*scale);
        Rect screen = new Rect(0,0,1920,1080);
        GUI.DrawTexture(screen,inKitchen ? kitchens[sky] : rooms[sky]);
        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
        {
            selected = -1;
            observation=null;
            Event.current.Use();
        }
        if (selected < 0)
        {
            Panel(new Rect(42,40,246,66),.8f);
            Label(new Rect(42,40,246,66),inKitchen ? "아침   /   주방" : "아침   /   거실",30,true);
            if (inKitchen)
            {
                Inspect(new Rect(260,245,170,560),"냉장고","냉장고 문에 작은 풍경 사진이 붙어 있다.");
                Inspect(new Rect(1400,715,365,230),"식탁","커피잔 위로 아직 김이 피어오른다.");
            }
            else
            {
                for (int i=0;i<seats.Length;i++)
                {
                    Rect area = seats[i];
                    if (i==1)
                    {
                        area=Walker();
                        hovering=area.Contains(Event.current.mousePosition);
                    }
                    else
                    {
                        Rect crop = crops[i];
                        GUI.DrawTextureWithTexCoords(area,avatars,new Rect(crop.x/avatars.width,
                            1-crop.yMax/avatars.height,crop.width/avatars.width,crop.height/avatars.height));
                    }
                    if (area.Contains(Event.current.mousePosition))
                    {
                        ButtonLabel(area,names[i]);
                    }
                    if (GUI.Button(area,GUIContent.none,GUIStyle.none))
                    {
                        selected=i;
                        replied=false;
                    }
                }
            }
            Panel(new Rect(420,957,1080,76),.70f);
            Label(new Rect(420,957,1080,76), inKitchen ? observation ?? "냉장고나 식탁을 살펴보세요" : "생존자를 선택해 말을 걸어 보세요",31);
            Navigate();
            if (Button(new Rect(305,40,245,66),skies[sky]+"  〉"))
                sky=(sky+1)%skies.Length;
            if (Button(new Rect(1660,965,210,65),"시연 종료")) Application.Quit();
        }
        else
        {
            Panel(screen,.48f);
            float width=people.width*820f/(3*people.height);
            GUI.DrawTextureWithTexCoords(new Rect(410-width/2,260,width,820),people,
                new Rect(selected/3f,0,1f/3,1));
            Panel(new Rect(835,420,1040,530),.94f);
            Label(new Rect(855,465,1000,70),names[selected],33,true);
            Label(new Rect(855,575,1000,110),replied ? answer[selected] : hello[selected],34);
            if (!replied && Button(new Rect(890,770,415,90),"오늘 기분은 어때요?")) replied=true;
            if (Button(new Rect(1390,770,415,90),"거실로 돌아가기")) selected=-1;
        }
        GUI.matrix=old;
    }

    void ButtonLabel(Rect area,string title)
    {
        var rect=new Rect(area.center.x-155,area.y-72,310,60);
        Panel(rect,.9f);
        Label(rect,title,26,true);
    }
}
