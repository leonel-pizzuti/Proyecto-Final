using System;
using System.IO;

using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IncrementalExplosions.Editor
{
    public static class BuildWebGL
    {
        private const string EscenaPrincipal = "Assets/Scenes/SampleScene.unity";

        public static void Build()
        {
            string salida = Environment.GetEnvironmentVariable("WEBGL_BUILD_PATH");

            if (string.IsNullOrWhiteSpace(salida))
            {
                salida = Path.Combine(Directory.GetCurrentDirectory(), "docs");
            }

            Directory.CreateDirectory(salida);

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                throw new Exception("El módulo WebGL no está cargado por el editor actual. Reiniciar Unity.");
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                {
                    throw new Exception("No se pudo cambiar el target activo a WebGL.");
                }
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(EscenaPrincipal, true)
            };

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.template = "APPLICATION:Default";

            BuildPlayerOptions opciones = new BuildPlayerOptions
            {
                scenes = new[] { EscenaPrincipal },
                locationPathName = salida,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport reporte = BuildPipeline.BuildPlayer(opciones);

            if (reporte.summary.result != BuildResult.Succeeded)
            {
                throw new Exception("Build WebGL falló: " + reporte.summary.result);
            }

            File.WriteAllText(Path.Combine(salida, ".nojekyll"), string.Empty);
            Debug.Log("Build WebGL generado en: " + salida);
        }
    }
}
