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
using UnityEngine.SceneManagement;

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
        private const string InputByHand = "Set Edit > Project Settings > Player > Other Settings > Active Input Handling "
            + "to 'Input System Package (New)', then restart the editor.";

        [MenuItem("LifeGame/Create Home Scene")]
        public static void CreateHomeScene()
        {
            if (Application.isBatchMode) RequireNoUnsavedScenes();
            else if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var replace = !File.Exists(ScenePath) || !Application.isBatchMode && EditorUtility.DisplayDialog(
                "Replace the Home scene?", ScenePath + " already exists. Replacing it discards any changes made to it by hand.",
                "Replace", "Keep it and refresh models");
            Prepare(replace);
        }

        /// <summary>Only a missing or deliberately replaced scene is made anew. Otherwise hand edits stay.</summary>
        private static void Prepare(bool newScene)
        {
            if (!AssetDatabase.IsValidFolder(Generated)) AssetDatabase.CreateFolder("Assets/LifeGame", "Generated");
            SetUpPipeline();

            if (newScene)
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                RefreshAndSave(scene, new GameObject("Game").AddComponent<GameBootstrap>());
                Debug.Log("[LifeGame] Created " + ScenePath);
            }
            else
            {
                var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var game = scene.GetRootGameObjects().Select(r => r.GetComponentInChildren<GameBootstrap>(true))
                    .FirstOrDefault(g => g != null);
                if (game == null)
                    throw new InvalidOperationException(ScenePath + " has no GameBootstrap. Add one to an object in it, or delete the scene to have it made again.");
                RefreshAndSave(scene, game);
                Debug.Log("[LifeGame] Kept the existing " + ScenePath + " and refreshed its model references.");
            }

            if (EditorBuildSettings.scenes.All(s => s.path != ScenePath))
                EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();
            AssetDatabase.SaveAssets();

            // Last, so that a problem here cannot stop the scene from being made.
            TurnOnInputSystem();
        }

        private static void RefreshAndSave(Scene scene, GameBootstrap game)
        {
            if (game.Art.Greybox == null) game.Art.Greybox = GreyboxMaterial();
            game.Art.FindInProject();
            EditorUtility.SetDirty(game);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("could not save " + ScenePath);
        }

        private static void RequireNoUnsavedScenes()
        {
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isDirty)
                    throw new BuildFailedException("Stopped: scene '" + scene.name + "' has unsaved changes. Save or discard them, then try again.");
            }
        }

        [MenuItem("LifeGame/Build Web")]
        public static void BuildWeb() => Build(BuildTarget.WebGL, "Builds/Web");

        [MenuItem("LifeGame/Build Mac")]
        public static void BuildMac() => Build(BuildTarget.StandaloneOSX, "Builds/Mac/LifeJourney.app");

        private static void Build(BuildTarget target, string path)
        {
            RequireNoUnsavedScenes();
            Prepare(newScene: !File.Exists(ScenePath));
            if (!InputSystemWasOnAtStart)
                throw new BuildFailedException("The Input System was off when the editor started. Restart the editor and build again. "
                    + "If that does not help: " + InputByHand);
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

        /// <summary>Settings are applied only when each asset is first made, so later tuning survives.</summary>
        private static void SetUpPipeline()
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
                // Plain Forward allows four lights per mesh; the packing room has nine over one mesh.
                renderer.renderingMode = RenderingMode.ForwardPlus;
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath) != null) return;
            var pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.msaaSampleCount = 4;
            AssetDatabase.CreateAsset(pipeline, PipelinePath);
            // The public property for soft shadows is read-only.
            var settings = new SerializedObject(pipeline);
            var softShadows = settings.FindProperty("m_SoftShadowsSupported");
            if (softShadows == null) Debug.LogError("[LifeGame] Tick Soft Shadows by hand on " + PipelinePath);
            else
            {
                softShadows.boolValue = true;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }

            // The rest of the first-time project settings.
            GraphicsSettings.defaultRenderPipeline = pipeline;
            PlayerSettings.companyName = "LifeGame";
            PlayerSettings.productName = "Life Journey";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            // Lets any static host serve the compressed web files without special headers.
            PlayerSettings.WebGL.decompressionFallback = true;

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
            const string byHand = "[LifeGame] Could not switch on the Input System. " + InputByHand;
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
