using UnityEditor;
using UnityEngine;
using System.IO;

public class BuildScript
{
    [MenuItem("Build/BuildAndroidAPK")]
    public static void Build()
    {
        string path = "Builds/Android";
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        string apkPath = Path.Combine(path, "VR-Game.apk");
        BuildPipeline.BuildPlayer(
            new[] { "Assets/Scenes/Main.unity" },
            apkPath,
            BuildTarget.Android,
            BuildOptions.None
        );
        Debug.Log("Build complete -> " + apkPath);
    }
}
