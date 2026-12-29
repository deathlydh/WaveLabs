using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WaveLabsBuilder
{
    private const string WebGLOutputRelativePath = "Builds/WebGL";
    private const string WindowsOutputRelativePath = "Builds/Windows/WaveLabs.exe";
    private const string WebGLReportRelativePath = "_recovery_ref/t52_webgl_build_report.json";
    private const string WindowsReportRelativePath = "_recovery_ref/windows_build_report.json";
    private const string LinkXmlAssetPath = "Assets/link.xml";

    [Serializable]
    private class FileSizeEntry
    {
        public string relativePath;
        public string fileName;
        public long sizeBytes;
        public string sizeFormatted;
    }

    [Serializable]
    private class WebGLSettingsSnapshot
    {
        public string compressionFormat;
        public bool decompressionFallback;
        public string exceptionSupport;
        public string managedStrippingLevel;
        public string template;
        public int initialMemorySizeMb;
        public int maximumMemorySizeMb;
        public string memoryGrowthMode;
        public float geometricMemoryGrowthStep;
        public int memoryGeometricGrowthCapMb;
        public int linearMemoryGrowthStepMb;
        public bool linkXmlPresent;
    }

    [Serializable]
    private class BuildSummaryReport
    {
        public string unityVersion;
        public string timestampUtc;
        public string buildTarget;
        public string outputPath;
        public string result;
        public double totalTimeSeconds;
        public ulong totalSizeBytes;
        public string totalSizeFormatted;
        public int totalErrors;
        public int totalWarnings;
        public List<string> scenesIncluded = new List<string>();
        public WebGLSettingsSnapshot webGLSettings;
        public List<FileSizeEntry> buildDirectoryFiles = new List<FileSizeEntry>();
        public long buildDirectoryTotalBytes;
        public string buildDirectoryTotalFormatted;
        public int totalOutputFilesCount;
        public long totalOutputBytes;
        public string totalOutputFormatted;
        public List<string> errors = new List<string>();
        public List<string> warnings = new List<string>();
    }

    [MenuItem("Tools/WaveLabs/Configure WebGL Settings")]
    public static void ConfigureWebGLSettings()
    {
        ApplyRecommendedWebGLSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("[WaveLabsBuilder] Recommended WebGL settings applied and saved to ProjectSettings.");
    }

    [MenuItem("Tools/WaveLabs/Build WebGL")]
    public static void BuildWebGL()
    {
        ApplyRecommendedWebGLSettings();
        AssetDatabase.SaveAssets();

        string[] scenes = GetEnabledBuildScenes();
        if (scenes.Length == 0)
        {
            FailBuild("No enabled scenes found in EditorBuildSettings.");
            return;
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            if (!switched)
            {
                FailBuild("Failed to switch active build target to WebGL.");
                return;
            }
        }

        string projectRoot = GetProjectRoot();
        string outputFullPath = Path.Combine(projectRoot, WebGLOutputRelativePath);
        EnsureParentDirectoryExists(outputFullPath);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = WebGLOutputRelativePath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        Debug.Log($"[WaveLabsBuilder] Starting WebGL build ({scenes.Length} scenes) -> '{WebGLOutputRelativePath}'");
        BuildReport buildReport = BuildPipeline.BuildPlayer(options);
        BuildSummaryReport summary = CreateSummaryReport(
            buildReport,
            BuildTarget.WebGL,
            WebGLOutputRelativePath,
            scenes,
            includeWebGLSettings: true);

        CollectOutputFileStats(outputFullPath, Path.Combine(outputFullPath, "Build"), summary);
        WriteReportJson(WebGLReportRelativePath, summary);

        Debug.Log(
            $"[WaveLabsBuilder] WebGL build finished: Result={summary.result}, " +
            $"Time={summary.totalTimeSeconds:F1}s, Errors={summary.totalErrors}, Warnings={summary.totalWarnings}, " +
            $"BuildDirSize={summary.buildDirectoryTotalFormatted}, TotalOutputSize={summary.totalOutputFormatted}. " +
            $"Report: {WebGLReportRelativePath}");

        if (buildReport.summary.result != BuildResult.Succeeded)
        {
            FailBuild($"WebGL build failed with result '{buildReport.summary.result}' ({buildReport.summary.totalErrors} errors). See {WebGLReportRelativePath}");
        }
    }

    [MenuItem("Tools/WaveLabs/Build Windows (x64)")]
    public static void BuildWindows()
    {
        string[] scenes = GetEnabledBuildScenes();
        if (scenes.Length == 0)
        {
            FailBuild("No enabled scenes found in EditorBuildSettings.");
            return;
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
        {
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
            if (!switched)
            {
                FailBuild("Failed to switch active build target to StandaloneWindows64.");
                return;
            }
        }

        string projectRoot = GetProjectRoot();
        string outputExeFullPath = Path.Combine(projectRoot, WindowsOutputRelativePath);
        string outputDirFullPath = Path.GetDirectoryName(outputExeFullPath);
        if (!string.IsNullOrEmpty(outputDirFullPath) && !Directory.Exists(outputDirFullPath))
        {
            Directory.CreateDirectory(outputDirFullPath);
        }

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = WindowsOutputRelativePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        Debug.Log($"[WaveLabsBuilder] Starting Windows x64 build ({scenes.Length} scenes) -> '{WindowsOutputRelativePath}'");
        BuildReport buildReport = BuildPipeline.BuildPlayer(options);
        BuildSummaryReport summary = CreateSummaryReport(
            buildReport,
            BuildTarget.StandaloneWindows64,
            WindowsOutputRelativePath,
            scenes,
            includeWebGLSettings: false);

        CollectOutputFileStats(outputDirFullPath, outputDirFullPath, summary);
        WriteReportJson(WindowsReportRelativePath, summary);

        Debug.Log(
            $"[WaveLabsBuilder] Windows build finished: Result={summary.result}, " +
            $"Time={summary.totalTimeSeconds:F1}s, Errors={summary.totalErrors}, Warnings={summary.totalWarnings}, " +
            $"TotalOutputSize={summary.totalOutputFormatted}. Report: {WindowsReportRelativePath}");

        if (buildReport.summary.result != BuildResult.Succeeded)
        {
            FailBuild($"Windows build failed with result '{buildReport.summary.result}' ({buildReport.summary.totalErrors} errors). See {WindowsReportRelativePath}");
        }
    }

    private static void ApplyRecommendedWebGLSettings()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Minimal);

        if (string.IsNullOrEmpty(PlayerSettings.WebGL.template))
        {
            PlayerSettings.WebGL.template = "APPLICATION:Default";
        }

        // Guard against legacy/zeroed Unity 6 WebGL heap fields that would prevent runtime heap growth in browsers.
        if (PlayerSettings.WebGL.initialMemorySize < 32)
        {
            PlayerSettings.WebGL.initialMemorySize = 32;
        }

        if (PlayerSettings.WebGL.maximumMemorySize < 512)
        {
            PlayerSettings.WebGL.maximumMemorySize = 2048;
        }

        if (PlayerSettings.WebGL.memoryGrowthMode == WebGLMemoryGrowthMode.None)
        {
            PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
        }

        if (PlayerSettings.WebGL.geometricMemoryGrowthStep <= 0f)
        {
            PlayerSettings.WebGL.geometricMemoryGrowthStep = 0.2f;
        }

        if (PlayerSettings.WebGL.memoryGeometricGrowthCap <= 0)
        {
            PlayerSettings.WebGL.memoryGeometricGrowthCap = 96;
        }

        if (PlayerSettings.WebGL.linearMemoryGrowthStep <= 0)
        {
            PlayerSettings.WebGL.linearMemoryGrowthStep = 16;
        }

        Debug.Log(
            $"[WaveLabsBuilder] WebGL settings: Compression={PlayerSettings.WebGL.compressionFormat}, " +
            $"DecompressionFallback={PlayerSettings.WebGL.decompressionFallback}, " +
            $"ExceptionSupport={PlayerSettings.WebGL.exceptionSupport}, " +
            $"ManagedStrippingLevel={PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.WebGL)}, " +
            $"Template={PlayerSettings.WebGL.template}, " +
            $"Heap={PlayerSettings.WebGL.initialMemorySize}MB..{PlayerSettings.WebGL.maximumMemorySize}MB ({PlayerSettings.WebGL.memoryGrowthMode})");
    }

    private static string[] GetEnabledBuildScenes()
    {
        var enabledScenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled)
            {
                continue;
            }

            if (!File.Exists(scene.path))
            {
                Debug.LogError($"[WaveLabsBuilder] Enabled scene in EditorBuildSettings does not exist: {scene.path}");
                continue;
            }

            enabledScenes.Add(scene.path);
        }

        return enabledScenes.ToArray();
    }

    private static BuildSummaryReport CreateSummaryReport(
        BuildReport report,
        BuildTarget target,
        string outputRelativePath,
        string[] scenes,
        bool includeWebGLSettings)
    {
        var summary = new BuildSummaryReport
        {
            unityVersion = Application.unityVersion,
            timestampUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
            buildTarget = target.ToString(),
            outputPath = outputRelativePath,
            result = report.summary.result.ToString(),
            totalTimeSeconds = Math.Round(report.summary.totalTime.TotalSeconds, 2),
            totalSizeBytes = report.summary.totalSize,
            totalSizeFormatted = FormatBytes((long)report.summary.totalSize),
            totalErrors = report.summary.totalErrors,
            totalWarnings = report.summary.totalWarnings,
            scenesIncluded = new List<string>(scenes)
        };

        if (includeWebGLSettings)
        {
            summary.webGLSettings = new WebGLSettingsSnapshot
            {
                compressionFormat = PlayerSettings.WebGL.compressionFormat.ToString(),
                decompressionFallback = PlayerSettings.WebGL.decompressionFallback,
                exceptionSupport = PlayerSettings.WebGL.exceptionSupport.ToString(),
                managedStrippingLevel = PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.WebGL).ToString(),
                template = PlayerSettings.WebGL.template,
                initialMemorySizeMb = PlayerSettings.WebGL.initialMemorySize,
                maximumMemorySizeMb = PlayerSettings.WebGL.maximumMemorySize,
                memoryGrowthMode = PlayerSettings.WebGL.memoryGrowthMode.ToString(),
                geometricMemoryGrowthStep = PlayerSettings.WebGL.geometricMemoryGrowthStep,
                memoryGeometricGrowthCapMb = PlayerSettings.WebGL.memoryGeometricGrowthCap,
                linearMemoryGrowthStepMb = PlayerSettings.WebGL.linearMemoryGrowthStep,
                linkXmlPresent = File.Exists(Path.Combine(GetProjectRoot(), LinkXmlAssetPath))
            };
        }

        foreach (BuildStep step in report.steps)
        {
            foreach (BuildStepMessage msg in step.messages)
            {
                if (msg.type == LogType.Error || msg.type == LogType.Exception || msg.type == LogType.Assert)
                {
                    summary.errors.Add($"[{step.name}] {msg.content}");
                }
                else if (msg.type == LogType.Warning)
                {
                    summary.warnings.Add($"[{step.name}] {msg.content}");
                }
            }
        }

        return summary;
    }

    private static void CollectOutputFileStats(string outputRootDir, string primaryArtifactsDir, BuildSummaryReport summary)
    {
        if (string.IsNullOrEmpty(outputRootDir) || !Directory.Exists(outputRootDir))
        {
            return;
        }

        string[] allFiles = Directory.GetFiles(outputRootDir, "*", SearchOption.AllDirectories);
        summary.totalOutputFilesCount = allFiles.Length;
        long totalBytes = 0;
        foreach (string file in allFiles)
        {
            totalBytes += new FileInfo(file).Length;
        }
        summary.totalOutputBytes = totalBytes;
        summary.totalOutputFormatted = FormatBytes(totalBytes);

        if (string.IsNullOrEmpty(primaryArtifactsDir) || !Directory.Exists(primaryArtifactsDir))
        {
            return;
        }

        string[] primaryFiles = Directory.GetFiles(primaryArtifactsDir, "*", SearchOption.AllDirectories);
        Array.Sort(primaryFiles, StringComparer.OrdinalIgnoreCase);

        long buildDirBytes = 0;
        foreach (string file in primaryFiles)
        {
            var info = new FileInfo(file);
            buildDirBytes += info.Length;
            string relPath = MakeRelativePath(outputRootDir, file);
            summary.buildDirectoryFiles.Add(new FileSizeEntry
            {
                relativePath = relPath,
                fileName = info.Name,
                sizeBytes = info.Length,
                sizeFormatted = FormatBytes(info.Length)
            });
        }

        summary.buildDirectoryTotalBytes = buildDirBytes;
        summary.buildDirectoryTotalFormatted = FormatBytes(buildDirBytes);
    }

    private static string MakeRelativePath(string rootDir, string fullPath)
    {
        string normalizedRoot = Path.GetFullPath(rootDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string normalizedFull = Path.GetFullPath(fullPath);
        if (normalizedFull.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase))
        {
            return normalizedFull.Substring(normalizedRoot.Length)
                .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Replace('\\', '/');
        }

        return Path.GetFileName(fullPath);
    }

    private static string FormatBytes(long bytes)
    {
        if (bytes < 1024)
        {
            return $"{bytes} B";
        }

        double kb = bytes / 1024.0;
        if (kb < 1024.0)
        {
            return $"{kb.ToString("F2", CultureInfo.InvariantCulture)} KB";
        }

        double mb = kb / 1024.0;
        return $"{mb.ToString("F2", CultureInfo.InvariantCulture)} MB";
    }

    private static string GetProjectRoot()
    {
        return Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
    }

    private static void EnsureParentDirectoryExists(string fullPath)
    {
        string parent = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(parent) && !Directory.Exists(parent))
        {
            Directory.CreateDirectory(parent);
        }
    }

    private static void WriteReportJson(string relativePath, object report)
    {
        string fullPath = Path.Combine(GetProjectRoot(), relativePath);
        EnsureParentDirectoryExists(fullPath);
        File.WriteAllText(fullPath, JsonUtility.ToJson(report, true));
    }

    private static void FailBuild(string message)
    {
        Debug.LogError($"[WaveLabsBuilder] {message}");
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(1);
        }
    }
}
