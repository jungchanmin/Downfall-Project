using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using Downfall.Time;

public static class HideoutBuild
{
    public const string ScenePath = "Assets/Scenes/HideoutMorning.unity";

    [MenuItem("Downfall/Validate Hideout")]
    public static void Validate()
    {
        var preview = EditorSceneManager.OpenPreviewScene(ScenePath);
        try
        {
            var roots = preview.GetRootGameObjects();
            if (roots.Length != 1 || !roots[0].TryGetComponent<HideoutView>(out var view) ||
                !view.isActiveAndEnabled || !view.HasRooms ||
                roots[0].GetComponentInChildren<DayCycleHost>(true) != null)
                throw new BuildFailedException("Expected one active HideoutView with two backgrounds and no legacy phase host.");
            using var session = new Downfall.Survival.HideoutSession();
            view.ValidateCast(session);
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
    }

    public static void BuildWindows()
    {
        Validate();
        DownfallDevelopmentBuild.BuildWindows(ScenePath, "Hideout");
    }
}
