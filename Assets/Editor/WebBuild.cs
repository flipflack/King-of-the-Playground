using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu: KoP > Build for Web (itch.io)
// Builds every scene ticked in File > Build Profiles, with the settings itch.io needs.
// It asks for a folder: pick an empty one OUTSIDE the git project. Then zip what's INSIDE it.
public static class WebBuild
{
    [MenuItem("KoP/Build for Web (itch.io)")]
    public static void Build()
    {
        string folder = EditorUtility.SaveFolderPanel("Pick an empty folder outside the project", "", "KoP Web");
        if (string.IsNullOrEmpty(folder)) return;   // cancelled

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;   // without this itch.io can show a black screen
        PlayerSettings.defaultWebScreenWidth = 1920;
        PlayerSettings.defaultWebScreenHeight = 1080;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
            locationPathName = folder,
            target = BuildTarget.WebGL,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Web build done: " + folder + ". Zip what's inside it and upload to itch.io as HTML.");
            EditorUtility.RevealInFinder(folder + "/index.html");
        }
        else
        {
            Debug.LogError("Web build failed: " + report.summary.result + ". Check the Console for errors.");
        }
    }
}
