using UnityEngine;

// Review-only diagram. These are screen positions, never world IDs or travel routes.
public sealed partial class RoomReview
{
    enum Symbol { District, Home, Monster, Contact }
    readonly struct Site
    {
        public readonly string Name;
        public readonly Vector2 Point;
        public readonly Symbol Mark;
        public Site(string name, float x, float y, Symbol mark = Symbol.District)
        {
            Name = name;
            Point = new Vector2(x, y);
            Mark = mark;
        }
    }

    static readonly Site[] sites = {
        new Site("경찰서", 184, 305), new Site("병원", 389, 267), new Site("연구소", 628, 288),
        new Site("버려진 폐가", 175, 430), new Site("성당", 411, 390), new Site("공원", 647, 414),
        new Site("마을회관", 210, 542), new Site("아지트", 430, 512, Symbol.Home), new Site("주거단지", 650, 524),
        new Site("철물점", 171, 650), new Site("상점가", 384, 635, Symbol.Contact), new Site("유흥가", 600, 645),
        new Site("공장", 182, 755, Symbol.Monster), new Site("선착장", 409, 795), new Site("백화점", 637, 755)
    };
    int selectedSite = -1;

    static void Ink(Rect area, Color color)
    {
        var old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = old;
    }

    void DrawVillage()
    {
        Panel(new Rect(55,130,700,820), .96f);
        Label(new Rect(65,145,680,60), "오벵마을    /    임시 배치", 32, true);
        // Decorative city blocks only. No edges or adjacency are implied.
        Ink(new Rect(78,218,654,630), new Color(.12f,.16f,.17f));
        for (int row = 0; row < 13; row++)
        for (int col = 0; col < 8; col++)
        {
            float x = 86 + col * 81, y = 226 + row * 47;
            float split = 18 + (col * 19 + row * 7) % 32;
            Ink(new Rect(x,y,split,35), new Color(.18f,.22f,.23f));
            Ink(new Rect(x+split+4,y,67-split,35), new Color(.16f,.20f,.21f));
        }
        for (int i = 0; i < sites.Length; i++)
        {
            Site site = sites[i];
            var box = new Rect(site.Point.x-93,site.Point.y-36,186,72);
            bool chosen = selectedSite == i || box.Contains(Event.current.mousePosition);
            Color accent = site.Mark switch {
                Symbol.Monster => new Color(1,.39f,.31f),
                Symbol.Contact => new Color(.34f,.86f,.80f),
                Symbol.Home => new Color(1,.77f,.42f),
                _ => new Color(.58f,.63f,.63f)
            };
            Ink(box, chosen ? Color.white : accent);
            Panel(new Rect(box.x+3,box.y+3,180,66), chosen ? .68f : .97f);
            if (site.Mark != Symbol.District)
            {
                Ink(new Rect(box.x+6,box.y+6,10,60), accent);
                string tag = site.Mark == Symbol.Monster ? "괴물" : site.Mark == Symbol.Contact ? "교류" : "거점";
                Label(box, site.Name + " · " + tag, 25);
            }
            else Label(box,site.Name,28);
            if (GUI.Button(box,GUIContent.none,GUIStyle.none)) selectedSite = i;
        }
        Label(new Rect(62,861,686,70), "괴물과 교류 위치는 시험용입니다", 27, true);
    }

    string SiteSummary()
    {
        if (selectedSite < 0) return "지도에서 구역을 선택하세요";
        var site = sites[selectedSite];
        string note = site.Mark switch {
            Symbol.Monster => "괴물 표식 예시",
            Symbol.Contact => "교류 표식 예시",
            Symbol.Home => "생존자 거점",
            _ => "시험 표식 없음"
        };
        return site.Name + "    /    " + note;
    }
}
