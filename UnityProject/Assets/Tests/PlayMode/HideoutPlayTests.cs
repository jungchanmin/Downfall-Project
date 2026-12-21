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
                foreach (var command in new[] { "ReadReport","OpenMap","Kitchen","OpenMap","CloseMap",
                    "BeginMeals","CloseMeals","Rest","Settle","Advance","Advance","Advance" })
                {
                    var widget = root.transform.Find("Page/" + command);
                    Assert.IsNotNull(widget,command);
                    var button = widget.GetComponent<Button>();
                    Assert.AreEqual(0,button.onClick.GetPersistentEventCount());
                    button.onClick.Invoke();
                    button.onClick.Invoke();
                    yield return null;
                    if (command == "Kitchen")
                    {
                        var second = root.GetComponentInChildren<RawImage>().texture;
                        Assert.IsNotNull(second);
                        Assert.AreNotSame(first,second);
                    }
                }
                Assert.IsNotNull(root.transform.Find("Page/ReadReport"));
                Assert.AreSame(first,root.GetComponentInChildren<RawImage>().texture);
            }
            finally { SceneManager.UnloadSceneAsync(scene); }
            yield return null;
            yield return null;
        }
    }
}
#endif
