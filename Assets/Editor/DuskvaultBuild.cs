using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using UnityEditor.Build.Reporting;
public static class DuskvaultBuild {
 const string scene="Assets/Scenes/Duskvault.unity";
 [MenuItem("Duskvault/Build Windows")]
 public static void Build(){
    var sc=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
    var cam=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
    cam.tag="MainCamera";cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.orthographic=true;
    new GameObject("Duskvault",typeof(Game));
    EditorSceneManager.SaveScene(sc,scene);
    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
    PlayerSettings.productName="Duskvault";PlayerSettings.companyName="Duskvault";
    PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
    PlayerSettings.defaultScreenWidth=1152;PlayerSettings.defaultScreenHeight=720;
    AssetDatabase.SaveAssets();
    bool previews=System.Environment.GetEnvironmentVariable("DUSKVAULT_PREVIEW")=="1";
    var target=Path.GetFullPath(previews?"../../work/preview/Duskvault.exe":"Windows-v2/Duskvault.exe");
    var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{scene},locationPathName=target,target=BuildTarget.StandaloneWindows64,extraScriptingDefines=previews?new[]{"DUSKVAULT_PREVIEW"}:new string[0]});
    if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Windows build failed");
 }
}








