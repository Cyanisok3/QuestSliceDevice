using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SliceLab
{
    public static class QuestApk
    {
        [MenuItem("SliceLab/Build Scene Scan APK")]
        public static void BuildSceneScan() => Build(false);

        [MenuItem("SliceLab/Build And Run Scene Scan (Phone ID 0)")]
        public static void BuildAndRunSceneScan() => Build(true);

        static void Build(bool run)
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.FirstOrDefault() != "Assets/0 - CameraAccessTest.unity")
                throw new InvalidOperationException("CameraAccessTest must be the first enabled scene.");
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android ||
                EditorUserBuildSettings.buildAppBundle || EditorUserBuildSettings.exportAsGoogleAndroidProject)
                throw new InvalidOperationException("Select an Android APK build.");
            string output = run ? "Builds/SliceLabQuest-SceneScan-Phone.apk" : "Builds/SliceLabQuest-SceneScan.apk";
            Directory.CreateDirectory("Builds");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = run ? BuildOptions.AutoRunPlayer : BuildOptions.None,
                extraScriptingDefines = run ? new[] { "SCENE_SCAN_PHONE" } : Array.Empty<string>()
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Quest build {report.summary.result} with {report.summary.totalErrors} errors.");
            Debug.Log($"[SceneScan] Built {report.summary.outputPath} ({new FileInfo(output).Length} APK bytes)");
        }
    }
}
