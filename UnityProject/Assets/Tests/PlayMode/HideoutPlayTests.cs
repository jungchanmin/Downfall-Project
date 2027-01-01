#if UNITY_EDITOR
using System.Collections;
using Downfall.Time;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class HideoutPlayTests
{
    [UnityTest]
    public IEnumerator PlayThroughActualSceneButtonsTwice()
    {
        const string path = "Assets/Scenes/HideoutMorning.unity";
        for (int pass = 0; pass < 2; pass++)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            var scene = SceneManager.GetSceneByPath(path);
            var root = scene.GetRootGameObjects()[0];
            try
            {
                Assert.IsNull(root.GetComponentInChildren<DayCycleHost>(true));
                var first = root.GetComponentInChildren<RawImage>().texture;
                Assert.IsNotNull(first);
                bool sawReturn = false;
                foreach (var command in new[] { "ReadReport","OpenMap","Kitchen","OpenMap","CloseMap",
                    "BeginMeals","CloseMeals","Rest","Settle","Advance","Advance","Advance" })
                {
                    if (command == "CloseMeals")
                    {
                        Transform Find(string name) => root.transform.Find("Page/" + name);
                        if (Find("ResolveCan") != null)
                        {
                            Find("ResolveCan").GetComponent<Button>().onClick.Invoke();
                            yield return null;
                            Find("FinishEvent").GetComponent<Button>().onClick.Invoke();
                            yield return null;
                        }
                        if (pass == 1)
                        {
                            foreach (string edit in new[]{"Serve_SURV_GAVIN_JACKSON","Undo_SURV_GAVIN_JACKSON","Serve_SURV_RACHEL_LOPEZ"})
                            {
                                Find(edit).GetComponent<Button>().onClick.Invoke();
                                yield return null;
                            }
                        }
                    }
                    var widget = root.transform.Find("Page/" + command);
                    Assert.IsNotNull(widget,command);
                    var button = widget.GetComponent<Button>();
                    Assert.AreEqual(0,button.onClick.GetPersistentEventCount());
                    button.onClick.Invoke();
                    button.onClick.Invoke();
                    yield return null;
                    if (command == "CloseMeals" && pass == 1)
                    {
                        Assert.IsNull(root.transform.Find("Page/Undo_SURV_RACHEL_LOPEZ"));
                        Assert.IsNull(root.transform.Find("Page/Reaction_SURV_GAVIN_JACKSON"));
                        root.transform.Find("Page/Reaction_SURV_RACHEL_LOPEZ").GetComponent<Button>().onClick.Invoke();
                        yield return null;
                        Assert.IsNotEmpty(root.transform.Find("Page/SpeechText").GetComponent<Text>().text);
                        root.transform.Find("Page/Close").GetComponent<Button>().onClick.Invoke();
                        yield return null;
                    }
                    if (command == "Rest" && pass == 1)
                    {
                        foreach (string edit in new[] { "PrepareParty", "Join_SURV_GAVIN_JACKSON",
                            "Pack_SURV_GAVIN_JACKSON", "Remove_SURV_GAVIN_JACKSON",
                            "Join_SURV_GAVIN_JACKSON", "Pack_SURV_GAVIN_JACKSON",
                            "Pack_SURV_GAVIN_JACKSON", "CloseParty" })
                        {
                            var control = root.transform.Find("Page/" + edit);
                            Assert.IsNotNull(control, edit);
                            control.GetComponent<Button>().onClick.Invoke();
                            yield return null;
                        }
                    }
                    if (command == "Settle" && pass == 1)
                    {
                        Assert.IsNull(root.transform.Find("Page/Advance"));
                        var discover = root.transform.Find("Page/Discover").GetComponent<Button>();
                        discover.onClick.Invoke();
                        yield return null;
                        Assert.IsNull(root.transform.Find("Page/Discover"));
                        Assert.IsNotNull(root.transform.Find("Page/Advance"));
                    }
                    if (command == "Advance" && root.transform.Find("Page/ReturnReport"))
                    {
                        Assert.IsFalse(sawReturn);
                        sawReturn = true;
                        Assert.IsNotNull(root.transform.Find("Page/공용 식량   2개 → 5개"));
                    }
                    if (command == "Kitchen")
                    {
                        var second = root.GetComponentInChildren<RawImage>().texture;
                        Assert.IsNotNull(second);
                        Assert.AreNotSame(first,second);
                    }
                }
                Assert.AreEqual(pass == 1, sawReturn);
                Assert.IsNotNull(root.transform.Find("Page/ReadReport"));
                string state = pass == 1 ? "수령" : "미수령";
                Assert.IsNotNull(root.transform.Find("Page/레이첼 로페즈   " + state));
                Assert.IsNotNull(root.transform.Find("Page/가빈 잭슨   미수령"));
                Assert.AreSame(first,root.GetComponentInChildren<RawImage>().texture);
            }
            finally { SceneManager.UnloadSceneAsync(scene); }
            yield return null;
            yield return null;
        }
    }
}
#endif
