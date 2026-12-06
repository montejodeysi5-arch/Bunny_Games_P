using UnityEditor;
using UnityEngine;
using UnityEditor.Build.Reporting;

public class BuildScript
{
    public static void BuildWeb()
    {
        // Usamos la ruta real de tu escena de menú principal
        string[] scenes = { "Assets/_Project/Scenes/00_MainMenu.unity" }; 
        
        // Guardamos en "build/WebGL" tal como lo pide GitHub
        BuildReport report = BuildPipeline.BuildPlayer(scenes, "build/WebGL", BuildTarget.WebGL, BuildOptions.None);
        
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("¡Compilación WebGL exitosa!");
        }
        else
        {
            Debug.LogError("La compilación falló.");
            throw new System.Exception("Falló la compilación de Unity");
        }
    }
}