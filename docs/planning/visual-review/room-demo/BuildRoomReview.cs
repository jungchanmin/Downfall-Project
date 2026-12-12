using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildRoomReview
{
    public static void Build()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var cam=new GameObject("Camera").AddComponent<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=Color.black;
        cam.gameObject.AddComponent<RoomReview>();
        const string path="Assets/RoomReview.unity";
        if (!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Scene save failed");
        PlayerSettings.productName="Downfall Room Review";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        var report=BuildPipeline.BuildPlayer(new[]{path},"../Player/DownfallRoom.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if (report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Room build failed");
    }
}
