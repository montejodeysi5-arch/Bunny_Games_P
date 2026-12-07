using UnityEditor;
using UnityEngine;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;
using System.Linq;

public class BuildScript
{
    public static void BuildWeb()
    {
        // 1. Obtener automáticamente TODAS las escenas que están en el Build Settings
        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        // 2. Ruta de salida
        string buildPath = "build/WebGL";

        // 3. Compilar
        BuildReport report = BuildPipeline.BuildPlayer(scenes, buildPath, BuildTarget.WebGL, BuildOptions.None);
        
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"¡Compilación WebGL exitosa con {scenes.Length} escenas incluidas!");
        }
        else
        {
            Debug.LogError("La compilación falló.");
            throw new System.Exception("Falló la compilación de Unity");
        }
    }
}