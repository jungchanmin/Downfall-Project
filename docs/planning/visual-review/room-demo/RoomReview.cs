using UnityEngine;
using System.IO;

public sealed class RoomReview : MonoBehaviour
{
    Texture2D room, people, avatars;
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
        room = Load("interior.png");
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

    void OnGUI()
    {
        var old = GUI.matrix;
        float scale = Mathf.Min(Screen.width/1920f,Screen.height/1080f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1920*scale)/2,(Screen.height-1080*scale)/2,0),
            Quaternion.identity,Vector3.one*scale);
        Rect screen = new Rect(0,0,1920,1080);
        GUI.DrawTexture(screen,room);
        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
        {
            selected = -1;
            Event.current.Use();
        }
        if (selected < 0)
        {
            Panel(new Rect(42,40,246,66),.8f);
            Label(new Rect(42,40,246,66),"아침   /   거실",30,true);
            for (int i=0;i<seats.Length;i++)
            {
                Rect area = seats[i];
                Rect crop = crops[i];
                GUI.DrawTextureWithTexCoords(area,avatars,new Rect(crop.x/avatars.width,
                    1-crop.yMax/avatars.height,crop.width/avatars.width,crop.height/avatars.height));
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
            Label(new Rect(400,960,1120,70),"생존자를 선택해 말을 걸어 보세요",31);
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
