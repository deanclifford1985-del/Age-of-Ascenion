using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Ascension.Settlers
{
    public static class SettlementBuild
    {
        [MenuItem("Ascension/Build Windows settlement")]
        static void BuildMenu() => Debug.Log(Windows());

        static int Instancing(int value = -1)
        {
            using var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
            var field = settings.FindProperty("m_InstancingStripping");
            int previous = field.intValue;
            if (value >= 0 && previous != value)
            {
                field.intValue = value;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }
            return previous;
        }

        static URPShaderStrippingSetting Stripping => GraphicsSettings.GetRenderPipelineSettings<URPShaderStrippingSetting>();

        public static string Windows()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
                throw new InvalidOperationException("Wait for Edit mode and script compilation");
            for (int i = 0; i < SceneManager.sceneCount; i++)
                if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Unsaved scene");
            if (!File.Exists(SettlementScene.Path) || !File.Exists(Workshop.WorkshopReview.Hall) || Directory.Exists("Assets/AscensionRoster"))
                throw new InvalidOperationException("Check the M1B scenes and remove any local copy of the retired preview pack from the build inputs");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))
                throw new InvalidOperationException("Windows Build Support required");
            string folder = "Builds/M1B/Crownmere-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            if (Directory.Exists(folder)) throw new IOException("Output folder already exists");
            Directory.CreateDirectory(folder);
            string path = folder + "/Age of Ascension.exe";
            var options = new BuildPlayerOptions
            {
                scenes = new[] { SettlementScene.Path, Workshop.WorkshopReview.Hall },
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                extraScriptingDefines = new[] { "CROWNMERE_ACCEPTANCE" },
                options = BuildOptions.StrictMode
            };
            // Survey creates its instanced material at runtime. Static scene analysis
            // otherwise removes the variants required for every tree and hillside.
            // Keep the existing URP camera's passes in this player only.
            int original = Instancing();
            bool post = Stripping.stripUnusedPostProcessingVariants;
            BuildReport report;
            try
            {
                Instancing(2); // Graphics Settings > Instancing Variants > Keep All
                Stripping.stripUnusedPostProcessingVariants = false;
                report = BuildPipeline.BuildPlayer(options);
            }
            finally
            {
                Instancing(original);
                Stripping.stripUnusedPostProcessingVariants = post;
            }
            var r = report.summary;
            string summary = $"Unity {Application.unityVersion}    {r.platform}    {r.result}\n" +
                $"Scenes    {SettlementScene.Path}    {Workshop.WorkshopReview.Hall}\nWarnings    {r.totalWarnings}\nErrors    {r.totalErrors}\n" +
                $"Bytes    {r.totalSize}\nElapsed    {r.totalTime}\nPlayer    {path}\n";
            File.WriteAllText(folder + "/BuildSummary.txt",summary);
            if (r.result != BuildResult.Succeeded) throw new InvalidOperationException(summary);
            return summary;
        }
    }
}
