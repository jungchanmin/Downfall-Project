#if UNITY_EDITOR
using System.Collections;
using Downfall.Survival;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class DialoguePlayTests
{
    [UnityTest]
    public IEnumerator RenderEveryLineAndBothRepliesWithoutLeakingTheLastSpeaker()
    {
        const string path = "Assets/Scenes/HideoutMorning.unity";
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
        yield return null;
        var scene = SceneManager.GetSceneByPath(path);
        try
        {
            var root = scene.GetRootGameObjects()[0].transform;
            Transform Widget(string key) => root.Find("Page/" + key);
            void Click(string key)
            {
                var target = Widget(key);
                Assert.IsNotNull(target,key);
                target.GetComponent<Button>().onClick.Invoke();
            }
            void Check(string body)
            {
                var text = Widget("SpeechText").GetComponent<Text>();
                Assert.AreEqual(body,text.text);
                Assert.LessOrEqual(text.preferredHeight,text.rectTransform.rect.height,body);
                Assert.IsNull(Widget("OpenMap"));
                Assert.IsNull(Widget("BeginMeals"));
            }
            using var s = new HideoutSession();
            var book = DialogueBook.Load(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Hideout/Dialogue.json").text,s.Roster);
            Click("ReadReport");
            yield return null;
            foreach (var person in s.Roster)
            {
                Click(person.Id.Value);
                yield return null;
                Check(book.Find(person.Id,"Greeting")?.body ?? "지금은 나눌 이야기가 없습니다.");
                Click("Review");
                yield return null;
                foreach (var line in book.For(person.Id))
                {
                    Check(line.body);
                    for (int i = 0; i < line.options.Length; i++)
                    {
                        Click("Choice"+i);
                        yield return null;
                        Check(line.options[i].reply);
                        Assert.IsNull(Widget("Choice0"));
                        Click("Previous");
                        yield return null;
                        Click("Next");
                        yield return null;
                        Check(line.body);
                    }
                    Click("Next");
                    yield return null;
                }
                Click("Close");
                yield return null;
                Assert.IsNull(Widget("SpeechText"));
            }
            Click("OpenMap");
            yield return null;
            Click("Kitchen");
            yield return null;
            foreach (var person in s.Roster)
            {
                Click(person.Id.Value);
                yield return null;
                Check(book.Find(person.Id,"Kitchen")?.body ?? "지금은 나눌 이야기가 없습니다.");
                Click("Close");
                yield return null;
                Assert.IsNotNull(Widget("BeginMeals"));
            }
        }
        finally { SceneManager.UnloadSceneAsync(scene); }
    }
}
#endif
