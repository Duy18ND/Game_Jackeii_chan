using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M0-12: one-click playtest builds (menu HacHo/Build). Also callable headless:
    /// Unity -batchmode -quit -projectPath . -executeMethod HacHo.Editor.M0BuildMenu.BuildAllHeadless
    /// Output: Builds/PC/HauDueHacHo.exe and Builds/WebGL/ (project root, outside Assets/).
    /// </summary>
    public static class M0BuildMenu
    {
        private const string ScenePath = "Assets/_Project/Scenes/Man1_HaDe.unity";
        private const string PcExePath = "Builds/PC/HauDueHacHo.exe";
        private const string WebGlDir = "Builds/WebGL";

        [MenuItem("HacHo/Build/PC (Windows)", priority = 1)]
        public static void BuildPc() => Build(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, PcExePath, showFolder: true);

        [MenuItem("HacHo/Build/WebGL (thử)", priority = 2)]
        public static void BuildWebGl() => Build(BuildTarget.WebGL, BuildTargetGroup.WebGL, WebGlDir, showFolder: true);

        /// <summary>Headless entry: builds PC then WebGL, exits non-zero if either fails.</summary>
        public static void BuildAllHeadless()
        {
            bool pcOk = Build(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, PcExePath, showFolder: false);
            bool webOk = Build(BuildTarget.WebGL, BuildTargetGroup.WebGL, WebGlDir, showFolder: false);
            if (Application.isBatchMode) EditorApplication.Exit(pcOk && webOk ? 0 : 1);
        }

        private static bool Build(BuildTarget target, BuildTargetGroup group, string location, bool showFolder)
        {
            if (!BuildPipeline.IsBuildTargetSupported(group, target))
            {
                Debug.LogError($"[HacHo Build] Chưa cài module build cho {target}.");
                return false;
            }

            if (!File.Exists(ScenePath))
            {
                Debug.LogError($"[HacHo Build] Không thấy scene {ScenePath}.");
                return false;
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = location,
                target = target,
                targetGroup = group,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            bool ok = summary.result == BuildResult.Succeeded;

            string sizeMb = (summary.totalSize / (1024f * 1024f)).ToString("F1");
            if (ok)
            {
                Debug.Log($"[HacHo Build] {target} XONG: {location} ({sizeMb} MB, {summary.totalTime.TotalSeconds:F0}s, cảnh báo {summary.totalWarnings}).");
                if (showFolder && !Application.isBatchMode)
                {
                    EditorUtility.RevealInFinder(target == BuildTarget.WebGL ? Path.Combine(location, "index.html") : location);
                }
            }
            else
            {
                Debug.LogError($"[HacHo Build] {target} LỖI: {summary.result}, {summary.totalErrors} lỗi. Xem Console.");
            }

            return ok;
        }
    }
}
