using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class WaveLabsHealthCheck
{
    private const string HealthReportRelativePath = "_recovery_ref/t02_health_report.json";
    private const string VisualReportRelativePath = "_recovery_ref/t11_visual_report.json";

    private const string PrepopulateCharset =
        " !\"#$%&'()*+,-./0123456789:;<=>?@" +
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`" +
        "abcdefghijklmnopqrstuvwxyz{|}~" +
        "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
        "абвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
        "№«»—–°±×÷µΩλπ²³·…";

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

    [Serializable]
    private class MaterialAuditEntry
    {
        public string assetPath;
        public string shaderName;
        public string shaderPath;
        public bool hasShaderError;
        public bool isDummyShader;
        public bool isErrorShader;
        public bool ok;
        public string note;
    }

    [Serializable]
    private class TmpFontAuditEntry
    {
        public string assetPath;
        public string fontName;
        public string materialPath;
        public string shaderName;
        public bool shaderHasError;
        public string sourceFontPath;
        public string sourceFontGuid;
        public string serializedSourceFontGuid;
        public bool sourceFontGuidMatches;
        public string atlasPopulationMode;
        public bool atlasTextureValid;
        public string atlasFormat;
        public int atlasWidth;
        public int atlasHeight;
        public int atlasNonZeroPixels;
        public bool materialMainTexMatchesAtlas;
        public int glyphCount;
        public int characterCount;
        public bool hasLatin;
        public bool hasCyrillic;
        public bool ok;
        public string note;
    }

    [Serializable]
    private class SceneVisualEntry
    {
        public string scenePath;
        public int totalGameObjects;
        public int missingScriptCount;
        public int rendererMaterialSlotsChecked;
        public int errorShaderMaterialCount;
        public List<string> errorMaterialDetails = new List<string>();
    }

    [Serializable]
    private class VisualAuditReport
    {
        public string unityVersion;
        public string timestampUtc;
        public bool defaultRenderPipelineValid;
        public string defaultRenderPipelineName;
        public string defaultRenderPipelineType;
        public int qualityLevelsWithValidPipeline;
        public int qualityLevelsTotal;
        public int materialsAudited;
        public int brokenMaterialsCount;
        public int tmpFontsAudited;
        public int brokenTmpFontsCount;
        public int scenesAudited;
        public int totalSceneMissingScripts;
        public int totalSceneErrorMaterials;
        public List<MaterialAuditEntry> materials = new List<MaterialAuditEntry>();
        public List<TmpFontAuditEntry> tmpFonts = new List<TmpFontAuditEntry>();
        public List<SceneVisualEntry> scenes = new List<SceneVisualEntry>();
    }

    [MenuItem("Tools/WaveLabs/Repair TMP SDF Fonts")]
    public static void RepairTmpFonts()
    {
        var sdfPaths = Directory.GetFiles("Assets/MonoBehaviour", "*SDF.asset", SearchOption.TopDirectoryOnly);
        Array.Sort(sdfPaths, StringComparer.OrdinalIgnoreCase);

        // Find any extra TMP preset materials (e.g. UnderlayTransparent) referencing old font atlases
        var allMatPaths = Directory.GetFiles("Assets/Material", "*.mat", SearchOption.AllDirectories);
        var extraPresetMats = new Dictionary<string, List<Material>>();

        foreach (var rawPath in sdfPaths)
        {
            var sdfPath = rawPath.Replace('\\', '/');
            var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            if (fontAsset == null)
            {
                Debug.LogError($"[WaveLabsHealthCheck] Failed to load TMP_FontAsset: {sdfPath}");
                continue;
            }

            // Record any extra material presets sharing this font's base name (like UnderlayTransparent)
            var baseName = fontAsset.name.Replace(" SDF", "");
            var linkedMats = new List<Material>();
            foreach (var mp in allMatPaths)
            {
                var matPath = mp.Replace('\\', '/');
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat != null && mat != fontAsset.material && mat.name.StartsWith(baseName + " Atlas Material", StringComparison.OrdinalIgnoreCase))
                {
                    linkedMats.Add(mat);
                }
            }
            extraPresetMats[sdfPath] = linkedMats;

            if (fontAsset.sourceFontFile == null)
            {
                Debug.LogError($"[WaveLabsHealthCheck] Missing sourceFontFile on {sdfPath}");
                continue;
            }

            var ttfPath = AssetDatabase.GetAssetPath(fontAsset.sourceFontFile);
            var ttfGuid = AssetDatabase.AssetPathToGUID(ttfPath);

            int atlasW = fontAsset.atlasWidth > 0 ? fontAsset.atlasWidth : 1024;
            int atlasH = fontAsset.atlasHeight > 0 ? fontAsset.atlasHeight : 1024;
            int padding = fontAsset.atlasPadding > 0 ? fontAsset.atlasPadding : 9;

            // Remove any existing embedded Texture2D sub-assets on this SDF asset before adding a clean Alpha8 atlas
            var subAssets = AssetDatabase.LoadAllAssetsAtPath(sdfPath);
            foreach (var sub in subAssets)
            {
                if (sub != null && sub != fontAsset && sub is Texture2D)
                {
                    UnityEngine.Object.DestroyImmediate(sub, true);
                }
            }

            var atlasTex = new Texture2D(atlasW, atlasH, TextureFormat.Alpha8, false, true)
            {
                name = fontAsset.name + " Atlas"
            };
            var clearPixels = new Color32[atlasW * atlasH];
            atlasTex.SetPixels32(clearPixels);
            atlasTex.Apply(false, false);

            AssetDatabase.AddObjectToAsset(atlasTex, fontAsset);

            // Reset glyph/character tables and point atlasTextures to the new embedded Alpha8 atlas
            var so = new SerializedObject(fontAsset);
            so.FindProperty("m_SourceFontFileGUID").stringValue = ttfGuid;
            var csGuidProp = so.FindProperty("m_CreationSettings.sourceFontFileGUID");
            if (csGuidProp != null) csGuidProp.stringValue = ttfGuid;

            so.FindProperty("m_AtlasPopulationMode").intValue = (int)AtlasPopulationMode.Dynamic;
            so.FindProperty("m_AtlasWidth").intValue = atlasW;
            so.FindProperty("m_AtlasHeight").intValue = atlasH;
            so.FindProperty("m_AtlasPadding").intValue = padding;
            so.FindProperty("m_AtlasRenderMode").intValue = (int)GlyphRenderMode.SDFAA;
            so.FindProperty("m_IsMultiAtlasTexturesEnabled").boolValue = true;
            so.FindProperty("m_ClearDynamicDataOnBuild").boolValue = false;
            so.FindProperty("m_AtlasTextureIndex").intValue = 0;

            var atlasTexturesProp = so.FindProperty("m_AtlasTextures");
            atlasTexturesProp.arraySize = 1;
            atlasTexturesProp.GetArrayElementAtIndex(0).objectReferenceValue = atlasTex;

            var legacyAtlasProp = so.FindProperty("atlas");
            if (legacyAtlasProp != null) legacyAtlasProp.objectReferenceValue = atlasTex;

            so.FindProperty("m_GlyphTable").ClearArray();
            so.FindProperty("m_CharacterTable").ClearArray();
            so.FindProperty("m_UsedGlyphRects").ClearArray();
            var freeRectsProp = so.FindProperty("m_FreeGlyphRects");
            freeRectsProp.arraySize = 1;
            var r0 = freeRectsProp.GetArrayElementAtIndex(0);
            r0.FindPropertyRelative("m_X").intValue = 0;
            r0.FindPropertyRelative("m_Y").intValue = 0;
            r0.FindPropertyRelative("m_Width").intValue = atlasW - 1;
            r0.FindPropertyRelative("m_Height").intValue = atlasH - 1;

            so.ApplyModifiedPropertiesWithoutUndo();

            // Wire material and any preset materials to the new embedded atlas texture
            if (fontAsset.material != null)
            {
                fontAsset.material.SetTexture(ShaderUtilities.ID_MainTex, atlasTex);
                fontAsset.material.SetFloat(ShaderUtilities.ID_TextureWidth, atlasW);
                fontAsset.material.SetFloat(ShaderUtilities.ID_TextureHeight, atlasH);
                fontAsset.material.SetFloat(ShaderUtilities.ID_GradientScale, padding + 1);
                EditorUtility.SetDirty(fontAsset.material);
            }

            foreach (var presetMat in linkedMats)
            {
                presetMat.SetTexture(ShaderUtilities.ID_MainTex, atlasTex);
                presetMat.SetFloat(ShaderUtilities.ID_TextureWidth, atlasW);
                presetMat.SetFloat(ShaderUtilities.ID_TextureHeight, atlasH);
                presetMat.SetFloat(ShaderUtilities.ID_GradientScale, padding + 1);
                EditorUtility.SetDirty(presetMat);
            }

            // Force lookup tables to rebuild before TryAddCharacters
            fontAsset.ReadFontAssetDefinition();
            bool allAdded = fontAsset.TryAddCharacters(PrepopulateCharset, out string missingChars);

            // Sync faceInfo/atlas back to disk
            EditorUtility.SetDirty(atlasTex);
            EditorUtility.SetDirty(fontAsset);

            int nonZero = CountNonZeroAlphaPixels(atlasTex);
            Debug.Log(
                $"[WaveLabsHealthCheck] Repaired TMP font '{fontAsset.name}': " +
                $"ttf='{ttfPath}', glyphs={fontAsset.glyphTable.Count}, chars={fontAsset.characterTable.Count}, " +
                $"nonZeroAlphaPixels={nonZero}, allRequestedAdded={allAdded}, missingLen={(missingChars ?? "").Length}"
            );
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[WaveLabsHealthCheck] RepairTmpFonts completed.");
    }

    [MenuItem("Tools/WaveLabs/Run Health Check Audit")]
    public static void RunAudit()
    {
        RunMissingScriptsAudit();
        RunVisualAudit();
    }

    private static void RunMissingScriptsAudit()
    {
        var report = new HealthReport
        {
            unityVersion = Application.unityVersion,
            timestampUtc = DateTime.UtcNow.ToString("o")
        };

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

        WriteReportJson(HealthReportRelativePath, report);
        Debug.Log(
            $"[WaveLabsHealthCheck] MissingScripts audit complete. Scenes={report.scenesAudited} (MissingScripts={report.totalSceneMissingScripts}), " +
            $"Prefabs={report.prefabsAudited} (MissingScripts={report.totalPrefabMissingScripts}), " +
            $"BrokenAssets={report.brokenScriptableAssetsCount}. Report: {HealthReportRelativePath}"
        );
    }

    [MenuItem("Tools/WaveLabs/Run Visual Audit")]
    public static void RunVisualAudit()
    {
        var report = new VisualAuditReport
        {
            unityVersion = Application.unityVersion,
            timestampUtc = DateTime.UtcNow.ToString("o")
        };

        // 1. Check URP RenderPipeline in GraphicsSettings and QualitySettings
        var defaultRp = GraphicsSettings.defaultRenderPipeline;
        report.defaultRenderPipelineValid = defaultRp != null;
        report.defaultRenderPipelineName = defaultRp != null ? defaultRp.name : "<null>";
        report.defaultRenderPipelineType = defaultRp != null ? defaultRp.GetType().FullName : "<null>";

        int qCount = QualitySettings.names.Length;
        report.qualityLevelsTotal = qCount;
        int validQuality = 0;
        for (int i = 0; i < qCount; i++)
        {
            var qRp = QualitySettings.GetRenderPipelineAssetAt(i);
            if (qRp != null || defaultRp != null)
            {
                validQuality++;
            }
        }
        report.qualityLevelsWithValidPipeline = validQuality;

        // 2. Audit all materials in Assets/Material and Assets/Resources/materials
        var matDirs = new[] { "Assets/Material", "Assets/Resources/materials" };
        var matPaths = new List<string>();
        foreach (var dir in matDirs)
        {
            if (!Directory.Exists(dir)) continue;
            var files = Directory.GetFiles(dir, "*.mat", SearchOption.AllDirectories);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            foreach (var f in files) matPaths.Add(f.Replace('\\', '/'));
        }

        foreach (var matPath in matPaths)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            var entry = new MaterialAuditEntry { assetPath = matPath };
            if (mat == null)
            {
                entry.ok = false;
                entry.note = "Failed to load Material asset";
                report.brokenMaterialsCount++;
                report.materials.Add(entry);
                continue;
            }

            var shader = mat.shader;
            if (shader == null)
            {
                entry.shaderName = "<null>";
                entry.isErrorShader = true;
                entry.ok = false;
                entry.note = "Material shader is null";
                report.brokenMaterialsCount++;
                report.materials.Add(entry);
                continue;
            }

            entry.shaderName = shader.name;
            entry.shaderPath = AssetDatabase.GetAssetPath(shader);
            entry.hasShaderError = ShaderUtil.ShaderHasError(shader);
            entry.isErrorShader = shader.name == "Hidden/InternalErrorShader" || shader.name.Contains("FallbackError");
            entry.isDummyShader = IsDummyShaderFile(entry.shaderPath);

            entry.ok = !entry.hasShaderError && !entry.isErrorShader && !entry.isDummyShader;
            if (!entry.ok)
            {
                entry.note = $"hasError={entry.hasShaderError}, isErrorShader={entry.isErrorShader}, isDummy={entry.isDummyShader}";
                report.brokenMaterialsCount++;
            }
            report.materials.Add(entry);
        }
        report.materialsAudited = report.materials.Count;

        // 3. Audit all 8 TMP SDF fonts in Assets/MonoBehaviour/*SDF.asset
        var sdfPaths = Directory.Exists("Assets/MonoBehaviour")
            ? Directory.GetFiles("Assets/MonoBehaviour", "*SDF.asset", SearchOption.TopDirectoryOnly)
            : Array.Empty<string>();
        Array.Sort(sdfPaths, StringComparer.OrdinalIgnoreCase);

        foreach (var rawPath in sdfPaths)
        {
            var sdfPath = rawPath.Replace('\\', '/');
            var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            var entry = new TmpFontAuditEntry { assetPath = sdfPath };
            if (fontAsset == null)
            {
                entry.ok = false;
                entry.note = "Failed to load TMP_FontAsset";
                report.brokenTmpFontsCount++;
                report.tmpFonts.Add(entry);
                continue;
            }

            fontAsset.ReadFontAssetDefinition();

            entry.fontName = fontAsset.name;
            entry.materialPath = fontAsset.material != null ? AssetDatabase.GetAssetPath(fontAsset.material) : "<null>";
            var shader = fontAsset.material != null ? fontAsset.material.shader : null;
            entry.shaderName = shader != null ? shader.name : "<null>";
            entry.shaderHasError = shader == null || ShaderUtil.ShaderHasError(shader);

            entry.sourceFontPath = fontAsset.sourceFontFile != null ? AssetDatabase.GetAssetPath(fontAsset.sourceFontFile) : "<null>";
            entry.sourceFontGuid = fontAsset.sourceFontFile != null ? AssetDatabase.AssetPathToGUID(entry.sourceFontPath) : "";
            var so = new SerializedObject(fontAsset);
            entry.serializedSourceFontGuid = so.FindProperty("m_SourceFontFileGUID")?.stringValue ?? "";
            entry.sourceFontGuidMatches = !string.IsNullOrEmpty(entry.sourceFontGuid) && entry.sourceFontGuid == entry.serializedSourceFontGuid;

            entry.atlasPopulationMode = fontAsset.atlasPopulationMode.ToString();
            var atlasTex = fontAsset.atlasTexture;
            entry.atlasTextureValid = atlasTex != null && atlasTex.width > 0 && atlasTex.height > 0;
            if (atlasTex != null)
            {
                entry.atlasFormat = atlasTex.format.ToString();
                entry.atlasWidth = atlasTex.width;
                entry.atlasHeight = atlasTex.height;
                entry.atlasNonZeroPixels = CountNonZeroAlphaPixels(atlasTex);
            }

            var matMainTex = fontAsset.material != null ? fontAsset.material.GetTexture(ShaderUtilities.ID_MainTex) : null;
            entry.materialMainTexMatchesAtlas = atlasTex != null && matMainTex == atlasTex;

            entry.glyphCount = fontAsset.glyphTable != null ? fontAsset.glyphTable.Count : 0;
            entry.characterCount = fontAsset.characterTable != null ? fontAsset.characterTable.Count : 0;
            entry.hasLatin = fontAsset.HasCharacter('A') && fontAsset.HasCharacter('0') && fontAsset.HasCharacter('9');
            entry.hasCyrillic = fontAsset.HasCharacter('А') && fontAsset.HasCharacter('я') && fontAsset.HasCharacter('ё');

            bool isRealTmpShader = shader != null && shader.name.StartsWith("TextMeshPro/", StringComparison.Ordinal) && !IsDummyShaderFile(AssetDatabase.GetAssetPath(shader));
            bool expectsCyrillic = !fontAsset.name.StartsWith("RADIOLAND", StringComparison.OrdinalIgnoreCase);

            entry.ok = fontAsset.material != null
                && isRealTmpShader
                && !entry.shaderHasError
                && fontAsset.sourceFontFile != null
                && entry.sourceFontGuidMatches
                && entry.atlasTextureValid
                && entry.atlasNonZeroPixels > 0
                && entry.materialMainTexMatchesAtlas
                && entry.glyphCount > 0
                && entry.hasLatin
                && (!expectsCyrillic || entry.hasCyrillic);

            if (!entry.ok)
            {
                entry.note = $"tmpShader={isRealTmpShader}, shaderErr={entry.shaderHasError}, guidMatch={entry.sourceFontGuidMatches}, atlasValid={entry.atlasTextureValid}, nonZero={entry.atlasNonZeroPixels}, matMatch={entry.materialMainTexMatchesAtlas}, latin={entry.hasLatin}, cyr={entry.hasCyrillic}";
                report.brokenTmpFontsCount++;
            }
            report.tmpFonts.Add(entry);
        }
        report.tmpFontsAudited = report.tmpFonts.Count;

        // 4. Audit all 5 scenes for Missing Scripts and ErrorShader materials
        foreach (var buildScene in EditorBuildSettings.scenes)
        {
            var sv = new SceneVisualEntry { scenePath = buildScene.path };
            if (!File.Exists(buildScene.path)) continue;

            var scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
            var dummyEntries = new List<MissingEntry>();
            foreach (var root in scene.GetRootGameObjects())
            {
                ScanGameObjectRecursive(root, root.name, ref sv.totalGameObjects, ref sv.missingScriptCount, dummyEntries);
                ScanSceneMaterialsRecursive(root, root.name, sv);
            }

            report.scenes.Add(sv);
            report.totalSceneMissingScripts += sv.missingScriptCount;
            report.totalSceneErrorMaterials += sv.errorShaderMaterialCount;
        }
        report.scenesAudited = report.scenes.Count;

        WriteReportJson(VisualReportRelativePath, report);
        Debug.Log(
            $"[WaveLabsHealthCheck] Visual audit complete. DefaultRP={report.defaultRenderPipelineName} (valid={report.defaultRenderPipelineValid}), " +
            $"Materials={report.materialsAudited} (broken={report.brokenMaterialsCount}), " +
            $"TMPFonts={report.tmpFontsAudited} (broken={report.brokenTmpFontsCount}), " +
            $"Scenes={report.scenesAudited} (MissingScripts={report.totalSceneMissingScripts}, ErrorMaterials={report.totalSceneErrorMaterials}). " +
            $"Report: {VisualReportRelativePath}"
        );
    }

    private static bool IsDummyShaderFile(string shaderAssetPath)
    {
        if (string.IsNullOrEmpty(shaderAssetPath) || !shaderAssetPath.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            return false;
        if (!File.Exists(shaderAssetPath))
            return false;
        var content = File.ReadAllText(shaderAssetPath);
        return content.Contains("DummyShaderTextExporter");
    }

    private static int CountNonZeroAlphaPixels(Texture2D tex)
    {
        if (tex == null || !tex.isReadable) return -1;
        try
        {
            var pixels = tex.GetPixels32();
            int count = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a > 0) count++;
            }
            return count;
        }
        catch
        {
            return -1;
        }
    }

    private static void ScanSceneMaterialsRecursive(GameObject go, string path, SceneVisualEntry sv)
    {
        var renderers = go.GetComponents<Renderer>();
        foreach (var r in renderers)
        {
            if (r == null) continue;
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                sv.rendererMaterialSlotsChecked++;
                CheckSceneMaterial(mats[i], $"{path} [Renderer:{r.GetType().Name} slot {i}]", sv);
            }
        }

        var graphics = go.GetComponents<Graphic>();
        foreach (var g in graphics)
        {
            if (g == null) continue;
            var mat = g.materialForRendering;
            if (mat != null)
            {
                sv.rendererMaterialSlotsChecked++;
                CheckSceneMaterial(mat, $"{path} [Graphic:{g.GetType().Name}]", sv);
            }
        }

        var decals = go.GetComponents<DecalProjector>();
        foreach (var d in decals)
        {
            if (d == null) continue;
            sv.rendererMaterialSlotsChecked++;
            CheckSceneMaterial(d.material, $"{path} [DecalProjector]", sv);
        }

        var t = go.transform;
        for (int i = 0; i < t.childCount; i++)
        {
            var child = t.GetChild(i).gameObject;
            ScanSceneMaterialsRecursive(child, path + "/" + child.name, sv);
        }
    }

    private static void CheckSceneMaterial(Material mat, string context, SceneVisualEntry sv)
    {
        if (mat == null)
        {
            sv.errorShaderMaterialCount++;
            sv.errorMaterialDetails.Add($"{context}: Material is null");
            return;
        }

        var shader = mat.shader;
        if (shader == null || shader.name == "Hidden/InternalErrorShader" || shader.name.Contains("FallbackError") || ShaderUtil.ShaderHasError(shader))
        {
            sv.errorShaderMaterialCount++;
            sv.errorMaterialDetails.Add($"{context}: Material '{mat.name}' has invalid/error shader '{(shader != null ? shader.name : "<null>")}'");
        }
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

    private static void WriteReportJson(string relativePath, object report)
    {
        var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        var fullPath = Path.Combine(projectRoot, relativePath);
        var dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.WriteAllText(fullPath, JsonUtility.ToJson(report, true));
    }
}
