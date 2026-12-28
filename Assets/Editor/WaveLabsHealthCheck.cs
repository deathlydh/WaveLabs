using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WaveLabsHealthCheck
{
    private const string DefaultReportRelativePath = "_recovery_ref/t02_health_report.json";

    [Serializable]
    private class MissingEntry
    {
        public string hierarchyPath;
        public int missingCount;
    }

    [Serializable]
    private class SceneReport
    {
        public string scenePath;
        public bool enabled;
        public int totalGameObjects;
        public int missingScriptCount;
        public List<MissingEntry> entries = new List<MissingEntry>();
    }

    [Serializable]
    private class PrefabReport
    {
        public string assetPath;
        public int totalGameObjects;
        public int missingScriptCount;
        public List<MissingEntry> entries = new List<MissingEntry>();
    }

    [Serializable]
    private class HealthReport
    {
        public string unityVersion;
        public string timestampUtc;
        public int scenesAudited;
        public int totalSceneMissingScripts;
        public int prefabsAudited;
        public int totalPrefabMissingScripts;
        public int brokenScriptableAssetsCount;
        public List<SceneReport> scenes = new List<SceneReport>();
        public List<PrefabReport> prefabsWithMissingScripts = new List<PrefabReport>();
        public List<string> allPrefabsAudited = new List<string>();
        public List<string> brokenScriptableAssets = new List<string>();
    }

    [MenuItem("Tools/WaveLabs/Run Health Check Audit")]
    public static void RunAudit()
    {
        var report = new HealthReport
        {
            unityVersion = Application.unityVersion,
            timestampUtc = DateTime.UtcNow.ToString("o")
        };

        // 1. Audit all scenes in EditorBuildSettings
        var buildScenes = EditorBuildSettings.scenes;
        foreach (var buildScene in buildScenes)
        {
            var sceneRep = new SceneReport
            {
                scenePath = buildScene.path,
                enabled = buildScene.enabled
            };

            if (!File.Exists(buildScene.path))
            {
                Debug.LogError($"[WaveLabsHealthCheck] Scene file missing: {buildScene.path}");
                report.scenes.Add(sceneRep);
                continue;
            }

            var scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
            {
                ScanGameObjectRecursive(root, root.name, ref sceneRep.totalGameObjects, ref sceneRep.missingScriptCount, sceneRep.entries);
            }

            report.scenes.Add(sceneRep);
            report.totalSceneMissingScripts += sceneRep.missingScriptCount;
        }
        report.scenesAudited = report.scenes.Count;

        // 2. Audit all prefabs in Assets/GameObject and Assets/Resources
        var prefabDirs = new[] { "Assets/GameObject", "Assets/Resources" };
        var prefabPaths = new List<string>();
        foreach (var dir in prefabDirs)
        {
            if (!Directory.Exists(dir)) continue;
            var files = Directory.GetFiles(dir, "*.prefab", SearchOption.AllDirectories);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            foreach (var f in files)
            {
                prefabPaths.Add(f.Replace('\\', '/'));
            }
        }

        foreach (var prefabPath in prefabPaths)
        {
            report.allPrefabsAudited.Add(prefabPath);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var prefabRep = new PrefabReport { assetPath = prefabPath };
            if (prefab == null)
            {
                prefabRep.missingScriptCount = 1;
                prefabRep.entries.Add(new MissingEntry
                {
                    hierarchyPath = "<FailedToLoadPrefab>",
                    missingCount = 1
                });
                report.prefabsWithMissingScripts.Add(prefabRep);
                report.totalPrefabMissingScripts += 1;
                continue;
            }

            ScanGameObjectRecursive(prefab, prefab.name, ref prefabRep.totalGameObjects, ref prefabRep.missingScriptCount, prefabRep.entries);
            if (prefabRep.missingScriptCount > 0)
            {
                report.prefabsWithMissingScripts.Add(prefabRep);
                report.totalPrefabMissingScripts += prefabRep.missingScriptCount;
            }
        }
        report.prefabsAudited = prefabPaths.Count;

        // 3. Audit .asset ScriptableObjects in Assets/Resources and Assets/MonoBehaviour
        var assetDirs = new[] { "Assets/Resources", "Assets/MonoBehaviour" };
        foreach (var dir in assetDirs)
        {
            if (!Directory.Exists(dir)) continue;
            var assetFiles = Directory.GetFiles(dir, "*.asset", SearchOption.AllDirectories);
            Array.Sort(assetFiles, StringComparer.OrdinalIgnoreCase);
            foreach (var f in assetFiles)
            {
                var relPath = f.Replace('\\', '/');
                var obj = AssetDatabase.LoadMainAssetAtPath(relPath);
                if (obj == null)
                {
                    report.brokenScriptableAssets.Add(relPath);
                }
            }
        }
        report.brokenScriptableAssetsCount = report.brokenScriptableAssets.Count;

        // 4. Write report JSON
        var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        var reportFullPath = Path.Combine(projectRoot, DefaultReportRelativePath);
        var reportDir = Path.GetDirectoryName(reportFullPath);
        if (!string.IsNullOrEmpty(reportDir) && !Directory.Exists(reportDir))
        {
            Directory.CreateDirectory(reportDir);
        }

        File.WriteAllText(reportFullPath, JsonUtility.ToJson(report, true));
        Debug.Log(
            $"[WaveLabsHealthCheck] Audit complete. Scenes={report.scenesAudited} (MissingScripts={report.totalSceneMissingScripts}), " +
            $"Prefabs={report.prefabsAudited} (MissingScripts={report.totalPrefabMissingScripts}), " +
            $"BrokenAssets={report.brokenScriptableAssetsCount}. Report: {DefaultReportRelativePath}"
        );
    }

    private static void ScanGameObjectRecursive(
        GameObject go,
        string path,
        ref int totalObjects,
        ref int totalMissing,
        List<MissingEntry> entries)
    {
        totalObjects++;
        int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (missing > 0)
        {
            totalMissing += missing;
            entries.Add(new MissingEntry
            {
                hierarchyPath = path,
                missingCount = missing
            });
        }

        var t = go.transform;
        for (int i = 0; i < t.childCount; i++)
        {
            var child = t.GetChild(i).gameObject;
            ScanGameObjectRecursive(child, path + "/" + child.name, ref totalObjects, ref totalMissing, entries);
        }
    }
}
