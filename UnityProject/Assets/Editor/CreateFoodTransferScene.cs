using Downfall.FoodTransfer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CreateFoodTransferScene
{
    [MenuItem("Downfall/Create Food Transfer Prototype Scene")]
    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera");
        camera.AddComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camera.tag = "MainCamera";
        new GameObject("Food Transfer Prototype").AddComponent<FoodTransferDemo>();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/FoodTransferPrototype.unity");
    }

    public static void Preview()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/FoodTransferPrototype.unity");
        EditorApplication.isPlaying = true;
    }
}
