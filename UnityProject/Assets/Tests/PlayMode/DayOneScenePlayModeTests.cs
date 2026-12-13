#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class DayOneScenePlayModeTests
{
    [UnityTest]
    public IEnumerator PrototypeSceneInitializesAndHostAdvancesToMorning()
    {
        const string path = "Assets/Scenes/DayOneSurvivalPrototype.unity";
        var load = EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
        Assert.That(load, Is.Not.Null);
        yield return load;

        var scene = SceneManager.GetSceneByPath(path);
        Assert.That(scene.IsValid() && scene.isLoaded, Is.True);
        try
        {
            var views = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<DayOneSurvivalView>())
                .ToArray();
            Assert.That(views.Length, Is.EqualTo(1));
            var host = views[0].GetComponent<DayCycleHost>();
            Assert.That(host, Is.Not.Null);
            Assert.That(host.Cycle, Is.Not.Null);
            Assert.That(host.Cycle.CurrentDay, Is.EqualTo(1));
            Assert.That(host.Cycle.CurrentPhase, Is.EqualTo(DayPhase.Dawn));

            // This checks Host lifecycle only; it does not exercise the view's incident coordinator.
            host.CompletePhase();
            Assert.That(host.Cycle.CurrentDay, Is.EqualTo(1));
            Assert.That(host.Cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        }
        finally
        {
            SceneManager.UnloadSceneAsync(scene);
        }
    }
}
#endif
