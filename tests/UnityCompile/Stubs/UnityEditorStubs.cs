// See UnityStubs.cs. The same limits apply.
#pragma warning disable
using System;
using UnityEngine;

namespace UnityEditor
{
    [AttributeUsage(AttributeTargets.Method)] public class MenuItem : Attribute { public MenuItem(string itemName) { } }
    [Flags] public enum ImportAssetOptions { Default = 0, ForceUpdate = 1, ImportRecursive = 256 }
    public static class AssetDatabase
    {
        public static bool IsValidFolder(string path) => false;
        public static string CreateFolder(string parentFolder, string newFolderName) => null;
        public static string[] FindAssets(string filter, string[] searchInFolders) => null;
        public static string GUIDToAssetPath(string guid) => null;
        public static T LoadAssetAtPath<T>(string assetPath) where T : UnityEngine.Object => null;
        public static UnityEngine.Object[] LoadAllAssetsAtPath(string assetPath) => null;
        public static void CreateAsset(UnityEngine.Object asset, string path) { }
        public static void ImportAsset(string path, ImportAssetOptions options) { }
        public static void SaveAssets() { }
    }
    public static class EditorUtility { public static void SetDirty(UnityEngine.Object target) { } public static bool DisplayDialog(string title, string message, string ok, string cancel) => false; }
    public class SerializedObject { public SerializedObject(UnityEngine.Object obj) { } public SerializedProperty FindProperty(string p) => null; public bool ApplyModifiedPropertiesWithoutUndo() => false; }
    public class SerializedProperty { public int intValue { get; set; } public bool boolValue { get; set; } }
    public sealed class PlayerSettings : UnityEngine.Object
    {
        public static string companyName { get; set; } public static string productName { get; set; }
        public static ColorSpace colorSpace { get; set; }
        public static class WebGL { public static bool decompressionFallback { get; set; } }
    }
    public class EditorBuildSettingsScene { public EditorBuildSettingsScene(string path, bool enabled) { } public string path { get; set; } }
    public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes { get; set; } }
    public enum BuildTarget { StandaloneOSX = 2, WebGL = 20 }
    public struct BuildPlayerOptions { public string[] scenes { get; set; } public string locationPathName { get; set; } public BuildTarget target { get; set; } }
    public static class BuildPipeline { public static Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions o) => null; }
}
namespace UnityEditor.Build { public class BuildFailedException : Exception { public BuildFailedException(string message) { } } }
namespace UnityEditor.Build.Reporting
{
    public enum BuildResult { Unknown, Succeeded, Failed, Cancelled }
    public struct BuildSummary { public BuildResult result { get; } }
    public class BuildReport : UnityEngine.Object { public BuildSummary summary { get; } }
}
namespace UnityEditor.SceneManagement
{
    public enum NewSceneSetup { EmptyScene, DefaultGameObjects }
    public enum NewSceneMode { Single, Additive }
    public enum OpenSceneMode { Single, Additive, AdditiveWithoutLoading }
    public static class EditorSceneManager
    {
        public static bool SaveCurrentModifiedScenesIfUserWantsTo() => false;
        public static UnityEngine.SceneManagement.Scene OpenScene(string scenePath, OpenSceneMode mode) => default;
        public static UnityEngine.SceneManagement.Scene NewScene(NewSceneSetup setup, NewSceneMode mode) => default;
        public static bool SaveScene(UnityEngine.SceneManagement.Scene scene, string dstScenePath) => false;
    }
}
namespace UnityEngine.Rendering.Universal
{
    public class ScriptableRendererData : ScriptableObject { }
    public class PostProcessData : ScriptableObject { }
    public class UniversalRendererData : ScriptableRendererData { public PostProcessData postProcessData; public RenderingMode renderingMode { get; set; } }
    public enum RenderingMode { Forward = 0, ForwardPlus = 2, Deferred = 1, DeferredPlus = 3 }
    public class UniversalRenderPipelineAsset : RenderPipelineAsset
    {
        public int msaaSampleCount { get; set; }
        public static UniversalRenderPipelineAsset Create(ScriptableRendererData rendererData = null) => null;
        public override RenderPipeline CreatePipeline() => null;
    }
}
