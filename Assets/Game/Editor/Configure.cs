using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;

namespace Foundation.Editor
{
    public static class Configure
    {
        [MenuItem("Foundation/Prepare content")]
        public static void Run()
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            var id = AssetDatabase.AssetPathToGUID("Assets/Game/Rendering/Example.txt");
            settings.CreateOrMoveEntry(id, settings.DefaultGroup).address = "sample/palette";
            AssetDatabase.SaveAssets();
        }

        public static void Build()
        {
            Run();
            AddressableAssetSettings.BuildPlayerContent(out var content);
            if (!string.IsNullOrEmpty(content.Error)) throw new System.Exception(content.Error);
            var result = BuildPipeline.BuildPlayer(new[] {"Assets/Scenes/Bootstrap.unity","Assets/Scenes/Gameplay.unity"},
                "Build/Foundation.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (result.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception(result.summary.result.ToString());
        }
    }
}
