using System;
using System.IO;
using Downfall.Survival;
using UnityEngine;
using UnityEngine.UI;
using Cmd = Downfall.Survival.HideoutCommand;

public sealed partial class HideoutView
{
    [Serializable]
    sealed class CharacterArt
    {
        public string id;
        public Texture2D figure, portrait;
        public Rect figureUv, portraitUv;
        public Vector2 seat;
        public float height;
    }

    [SerializeField] CharacterArt[] cast;
    [SerializeField] TextAsset dialogue;
    DialogueBook book;
    DialogueBook.Line line;
    DialogueBook.Choice response;
    int preview = -1;

    public void ValidateCast(HideoutSession source)
    {
        if (!dialogue || cast == null || cast.Length != source.Roster.Count)
            throw new InvalidDataException("Missing dialogue or art bindings");
        book = DialogueBook.Load(dialogue.text, source.Roster);
        foreach (var person in source.Roster)
        {
            var art = Art(person.Id);
            if (art == null || !art.figure || !art.portrait ||
                art.figure.format == TextureFormat.Alpha8 || art.portrait.format == TextureFormat.Alpha8 || art.height <= 0 ||
                !Valid(art.figureUv) || !Valid(art.portraitUv))
                throw new InvalidDataException("Missing art, alpha-only texture or invalid crop: " + person.Id);
        }
    }

    static bool Valid(Rect r) => r.width > 0 && r.height > 0 && r.x >= 0 && r.y >= 0 &&
        r.xMax <= 1.00001f && r.yMax <= 1.00001f;

    CharacterArt Art(SurvivorId id) => Array.Find(cast, a => a != null && a.id == id.Value);

    void Picture(Texture2D image, Rect uv, float x, float y, float maxWidth, float height)
    {
        float ratio = image.width * uv.width / (image.height * uv.height);
        height = Mathf.Min(height, maxWidth / ratio);
        var picture = Box("Art",x,y,height * ratio,height).gameObject.AddComponent<RawImage>();
        picture.texture = image;
        picture.uvRect = uv;
        picture.raycastTarget = false;
    }

    void Control(string key, string caption, float x, float y, float width, Action click, float height = 76)
    {
        var face = Panel(key,x,y,width,height,caption == null ? Color.clear : Gold);
        var button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var origin = page;
        button.onClick.AddListener(() =>
        {
            if (page != origin || lastClick == Time.frameCount) return;
            lastClick = Time.frameCount;
            click();
            Render();
        });
        if (caption != null) Label(caption,x,y,27,Ink,width - 12);
    }

    void DrawCast()
    {
        foreach (var person in session.Roster)
        {
            if (person.IsAway) continue;
            var art = Art(person.Id);
            var x = art.seat.x;
            var y = session.InKitchen ? -99 : art.seat.y;
            float bottom = y - art.height / 2 - 32;
            Picture(art.figure,art.figureUv,x,y,340,art.height);
            Panel("Nameplate",x,bottom,286,60,Ink);
            Label(person.Name,x,bottom,26,Gold,282);
            int revision = session.Revision;
            Control(person.Id.Value,null,x,y-32,305,() =>
            {
                if (!session.Try(Cmd.Speak,revision,person.Id)) return;
                preview = -1;
                response = null;
                line = book.Find(person.Id,session.InKitchen ? "Kitchen" : "Greeting");
            },art.height + 64);
        }
    }

    void DrawConversation()
    {
        var speaker = session.Speaker;
        var art = Art(speaker.Id);
        var entries = book.For(speaker.Id);
        Panel("Shade",0,0,5000,4000,new Color(0,0,0,.58f));
        Picture(art.portrait,art.portraitUv,-555,-75,790,870);
        Panel("Speech",350,-20,1100,746,Ink);
        Panel("Rule",350,351,1100,4,Gold);
        Label(speaker.Name,350,271,41,Gold);
        bool reviewing = preview >= 0;
        string heading = reviewing ? $"대사 검수   {preview+1} / {entries.Count}     {line.context}" :
            session.Reaction(speaker.Id) != null ? "주방    /    배급 후 반응" :
            (session.InKitchen ? "주방" : "거실") + "    /    자유 대화";
        Label(heading,350,201,24,Color.white,1070);
        string body = response?.reply ?? line?.body ?? "지금은 나눌 이야기가 없습니다.";
        var text = Box("SpeechText",350,75,970,172).gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = 34;
        text.alignment = TextAnchor.MiddleCenter;
        text.supportRichText = false;
        text.text = body;
        if (!string.IsNullOrEmpty(response?.stage)) Label(response.stage,350,-49,23,Gold,980);
        if (line != null && response == null)
        {
            for (int i = 0; i < line.options.Length; i++)
            {
                var choice = line.options[i];
                Control("Choice"+i,choice.prompt,350,-69-i*92,967,() => response = choice);
            }
        }
        else if (response != null && !reviewing && line.cue == "Greeting")
            Control("Continue","이야기 이어가기",350,-124,420,() => Show(book.Find(speaker.Id,"Living")));

        Control("Close","돌아가기",685,-305,280,() =>
        {
            session.Try(Cmd.LeaveConversation,session.Revision);
            Show(null);
            preview = -1;
        });
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (!reviewing)
            Control("Review","대사 검수",16,-305,280,() => Review(0));
        else
        {
            Control("Previous","이전",0,-305,204,() => Review(preview-1));
            Control("Next","다음",251,-305,204,() => Review(preview+1));
        }
#endif
        Debug.Log($"[Dialogue] {speaker.Id} {line?.id ?? "idle"} review={reviewing} reply={response != null}");
    }

    void Review(int index)
    {
        var entries = book.For(session.Speaker.Id);
        preview = (index + entries.Count) % entries.Count;
        Show(entries[preview]);
    }

    void Show(DialogueBook.Line selected)
    {
        line = selected;
        response = null;
    }
}
