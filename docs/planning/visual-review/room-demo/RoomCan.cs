using UnityEngine;

public sealed partial class RoomReview
{
    Vector2 storyScroll;

    public void DrawCan(string story, string outcome, System.Action roll, System.Action finish)
    {
        var old = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1920 * scale) / 2,
            (Screen.height - 1080 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
        try
        {
            GUI.DrawTexture(new Rect(0, 0, 1920, 1080), kitchens[sky]);
            DrawChecklist();
            Panel(new Rect(555, 52, 1270, 975), .94f);
            Label(new Rect(615, 84, 1150, 70), "품속의 통조림", 45, true);
            Label(new Rect(615, 160, 1150, 60), outcome ?? "레이첼   /   배급 전", 30);
            var style = new GUIStyle(GUI.skin.label) {
                font = font, fontSize = 33, wordWrap = true, richText = false
            };
            style.normal.textColor = new Color(.95f, .91f, .84f);
            var body = new Rect(0, 0, 1090, style.CalcHeight(new GUIContent(story), 1090) + 15);
            storyScroll = GUI.BeginScrollView(new Rect(640, 245, 1130, 530), storyScroll, body);
            GUI.Label(body, story, style);
            GUI.EndScrollView();
            Label(new Rect(600, 797, 1180, 60), outcome == null
                ? "스크롤하여 원문을 읽을 수 있습니다."
                : "창고 식량은 그대로입니다. 레이첼에게도 배급할 수 있습니다.", 29, true);
            if (Button(new Rect(930, 883, 520, 95), outcome == null ? "정신 판정" : "배급으로  〉"))
            {
                storyScroll = Vector2.zero;
                if (outcome == null) roll();
                else finish();
            }
        }
        finally { GUI.matrix = old; }
    }
}
