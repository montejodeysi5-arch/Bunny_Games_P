using UnityEditor;
using UnityEngine;

public class BuildScript
{
    public static void BuildWeb()
    {
        string[] scenes = { "Assets/Scenes/Scene.unity" }; // Asegúrate de que esta sea la ruta de tu escena principal
        BuildPipeline.BuildPlayer(scenes, "build/WebGL", BuildTarget.WebGL, BuildOptions.None);
    }
}