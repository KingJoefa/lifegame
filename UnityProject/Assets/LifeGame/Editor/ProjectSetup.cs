using System;
using System.IO;
using System.Linq;
using LifeGame.Unity;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LifeGame.Editor
{
    /// <summary>
    /// Makes everything that would otherwise be hand-written Unity files. Safe to run again.
    /// Batchmode: Unity -batchmode -quit -projectPath UnityProject -executeMethod LifeGame.Editor.ProjectSetup.CreateHomeScene
    /// Run it once on its own before the first build, because the input setting needs an editor restart.
    /// </summary>
    public static class ProjectSetup
    {
        private const string Generated = "Assets/LifeGame/Generated";
        private const string ScenePath = Generated + "/Home.unity";
        private const string PipelinePath = Generated + "/UniversalPipeline.asset";
        private const string RendererPath = Generated + "/UniversalRenderer.asset";
        private const string MaterialPath = Generated + "/Greybox.mat";

        [MenuItem("LifeGame/Create Home Scene")]
        public static void CreateHomeScene()
        {
            if (!AssetDatabase.IsValidFolder(Generated)) AssetDatabase.CreateFolder("Assets/LifeGame", "Generated");
            PlayerSettings.companyName = "LifeGame";
            PlayerSettings.productName = "Life Journey";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            SetUpPipeline();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var game = new GameObject("Game").AddComponent<GameBootstrap>();
            game.Art.Greybox = GreyboxMaterial();
            game.Art.FindInProject();
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("could not save " + ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();

            Debug.Log("[LifeGame] Created " + ScenePath);

            // Last, so that a problem here cannot stop the scene from being made.
            TurnOnInputSystem();
        }

        [MenuItem("LifeGame/Build Web")]
        public static void BuildWeb()
        {
            // Lets any static host serve the compressed files without special headers.
            PlayerSettings.WebGL.decompressionFallback = true;
            Build(BuildTarget.WebGL, "Builds/Web");
        }

        [MenuItem("LifeGame/Build Mac")]
        public static void BuildMac() => Build(BuildTarget.StandaloneOSX, "Builds/Mac/LifeJourney.app");

        private static void Build(BuildTarget target, string path)
        {
            CreateHomeScene(); // picks up the current models
            if (!InputSystemWasOnAtStart)
                throw new BuildFailedException("The Input System was off when the editor started. Restart it and build again.");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = target,
            });
            // Throwing makes batchmode exit with an error code.
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException(target + " build: " + report.summary.result);
            Debug.Log("[LifeGame] Built " + path);
        }

        private static void SetUpPipeline()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }
            // Plain Forward allows four lights per mesh; the packing room has nine over one mesh.
            renderer.renderingMode = RenderingMode.ForwardPlus;
            EditorUtility.SetDirty(renderer);

            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }
            pipeline.msaaSampleCount = 4;
            EditorUtility.SetDirty(pipeline);
            // The public property for soft shadows is read-only.
            var settings = new SerializedObject(pipeline);
            var softShadows = settings.FindProperty("m_SoftShadowsSupported");
            if (softShadows == null) Debug.LogError("[LifeGame] Tick Soft Shadows by hand on " + PipelinePath);
            else
            {
                softShadows.boolValue = true;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }

            if (GraphicsSettings.defaultRenderPipeline == pipeline) return;
            GraphicsSettings.defaultRenderPipeline = pipeline;
            // Models imported before URP was active have materials it cannot draw.
            if (AssetDatabase.IsValidFolder(ArtSet.Folder))
                AssetDatabase.ImportAsset(ArtSet.Folder, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }

        private static Material GreyboxMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, MaterialPath);
            return material;
        }

        /// <summary>The define follows the setting only after a restart, which is when input really works.</summary>
        private static bool InputSystemWasOnAtStart =>
#if ENABLE_INPUT_SYSTEM
            true;
#else
            false;
#endif

        /// <summary>There is no public API for this setting, so failure is reported rather than thrown.</summary>
        private static void TurnOnInputSystem()
        {
            const int inputSystemOnly = 1;
            const string byHand = "[LifeGame] Could not switch on the Input System. Set Project Settings > Player > "
                + "Other Settings > Active Input Handling to 'Input System Package (New)', then restart the editor.";
            try
            {
                // A fresh clone has no ProjectSettings.asset until something is saved.
                AssetDatabase.SaveAssets();
                var player = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault(a => a != null)
                    ?? Resources.FindObjectsOfTypeAll<PlayerSettings>().FirstOrDefault();
                var settings = player == null ? null : new SerializedObject(player);
                var handler = settings?.FindProperty("activeInputHandler");
                if (handler == null)
                {
                    Debug.LogError(byHand);
                    return;
                }
                if (handler.intValue == inputSystemOnly) return;
                handler.intValue = inputSystemOnly;
                settings.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
                Debug.LogWarning("[LifeGame] Input System switched on. Restart the editor before pressing Play or building.");
            }
            catch (Exception e)
            {
                Debug.LogError(byHand + "\n" + e);
            }
        }
    }
}
