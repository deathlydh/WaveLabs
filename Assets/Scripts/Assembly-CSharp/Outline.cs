using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
public class Outline : MonoBehaviour
{
	public enum Mode
	{
		OutlineAll,
		OutlineVisible,
		OutlineHidden,
		OutlineAndSilhouette,
		SilhouetteOnly
	}

	[Serializable]
	private class ListVector3
	{
		public List<Vector3> data;
	}

	private readonly struct MeshCacheKey : IEquatable<MeshCacheKey>
	{
		public readonly Mesh SourceMesh;
		public readonly bool CombineSubmeshes;
		public readonly bool IsSkinned;

		public MeshCacheKey(Mesh sourceMesh, bool combineSubmeshes, bool isSkinned)
		{
			SourceMesh = sourceMesh;
			CombineSubmeshes = combineSubmeshes;
			IsSkinned = isSkinned;
		}

		public bool Equals(MeshCacheKey other)
		{
			return ReferenceEquals(SourceMesh, other.SourceMesh)
				&& CombineSubmeshes == other.CombineSubmeshes
				&& IsSkinned == other.IsSkinned;
		}

		public override bool Equals(object obj)
		{
			return obj is MeshCacheKey other && Equals(other);
		}

		public override int GetHashCode()
		{
			unchecked
			{
				int hash = SourceMesh != null ? SourceMesh.GetInstanceID() : 0;
				hash = (hash * 397) ^ CombineSubmeshes.GetHashCode();
				hash = (hash * 397) ^ IsSkinned.GetHashCode();
				return hash;
			}
		}
	}

	private struct MeshBinding
	{
		public MeshFilter MeshFilter;
		public SkinnedMeshRenderer SkinnedRenderer;
		public Mesh OriginalMesh;
		public Mesh RuntimeMesh;
	}

	private static readonly Dictionary<MeshCacheKey, Mesh> s_runtimeMeshes = new Dictionary<MeshCacheKey, Mesh>();
	private static readonly Dictionary<Mesh, MeshCacheKey> s_runtimeToKey = new Dictionary<Mesh, MeshCacheKey>();
	private static readonly Dictionary<Mesh, int> s_runtimeRefCounts = new Dictionary<Mesh, int>();

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRuntimeMeshCache()
	{
		foreach (var kvp in s_runtimeMeshes)
		{
			if (kvp.Value != null)
			{
				DestroyMeshSafe(kvp.Value);
			}
		}

		s_runtimeMeshes.Clear();
		s_runtimeToKey.Clear();
		s_runtimeRefCounts.Clear();
	}

	private static void DestroyMeshSafe(Mesh mesh)
	{
		if (mesh == null)
		{
			return;
		}

		if (Application.isPlaying)
		{
			Destroy(mesh);
		}
		else
		{
			DestroyImmediate(mesh);
		}
	}

	[SerializeField]
	private Mode outlineMode;

	[SerializeField]
	private Color outlineColor = Color.white;

	[SerializeField, Range(0f, 10f)]
	private float outlineWidth = 2f;

	[Header("Optional")]
	[SerializeField, Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object. Precompute disabled: Per-vertex calculations are performed at runtime in Awake(). This may cause a pause for large meshes.")]
	private bool precomputeOutline;

	[SerializeField, HideInInspector]
	private List<Mesh> bakeKeys = new List<Mesh>();

	[SerializeField, HideInInspector]
	private List<ListVector3> bakeValues = new List<ListVector3>();

	private Renderer[] renderers;

	private readonly List<MeshBinding> meshBindings = new List<MeshBinding>();

	private Material outlineMaskMaterial;

	private Material outlineFillMaterial;

	private bool needsUpdate;

	public Mode OutlineMode
	{
		get { return outlineMode; }
		set
		{
			outlineMode = value;
			needsUpdate = true;
		}
	}

	public Color OutlineColor
	{
		get { return outlineColor; }
		set
		{
			outlineColor = value;
			needsUpdate = true;
		}
	}

	public float OutlineWidth
	{
		get { return outlineWidth; }
		set
		{
			outlineWidth = value;
			needsUpdate = true;
		}
	}

	private void Awake()
	{
		renderers = GetComponentsInChildren<Renderer>();

		outlineMaskMaterial = Instantiate(Resources.Load<Material>(@"Materials/OutlineMask"));
		outlineFillMaterial = Instantiate(Resources.Load<Material>(@"Materials/OutlineFill"));

		outlineMaskMaterial.name = "OutlineMask (Instance)";
		outlineFillMaterial.name = "OutlineFill (Instance)";

		LoadSmoothNormals();

		needsUpdate = true;
	}

	private void OnEnable()
	{
		if (renderers == null || outlineMaskMaterial == null || outlineFillMaterial == null)
		{
			return;
		}

		foreach (var renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}

			var materials = renderer.sharedMaterials.ToList();

			materials.Add(outlineMaskMaterial);
			materials.Add(outlineFillMaterial);

			renderer.materials = materials.ToArray();
		}
	}

	private void OnValidate()
	{
		needsUpdate = true;

		if (!precomputeOutline && bakeKeys.Count != 0 || bakeKeys.Count != bakeValues.Count)
		{
			bakeKeys.Clear();
			bakeValues.Clear();
		}

		if (precomputeOutline && bakeKeys.Count == 0)
		{
			Bake();
		}
	}

	private void Update()
	{
		if (needsUpdate)
		{
			needsUpdate = false;
			UpdateMaterialProperties();
		}
	}

	private void OnDisable()
	{
		if (renderers == null || outlineMaskMaterial == null || outlineFillMaterial == null)
		{
			return;
		}

		foreach (var renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}

			var materials = renderer.sharedMaterials.ToList();

			materials.Remove(outlineMaskMaterial);
			materials.Remove(outlineFillMaterial);

			renderer.materials = materials.ToArray();
		}
	}

	private void OnDestroy()
	{
		ReleaseRuntimeMeshes();

		if (outlineMaskMaterial != null)
		{
			if (Application.isPlaying)
			{
				Destroy(outlineMaskMaterial);
			}
			else
			{
				DestroyImmediate(outlineMaskMaterial);
			}
		}

		if (outlineFillMaterial != null)
		{
			if (Application.isPlaying)
			{
				Destroy(outlineFillMaterial);
			}
			else
			{
				DestroyImmediate(outlineFillMaterial);
			}
		}
	}

	private void Bake()
	{
		var bakedMeshes = new HashSet<Mesh>();

		foreach (var meshFilter in GetComponentsInChildren<MeshFilter>())
		{
			if (meshFilter == null || meshFilter.sharedMesh == null || !meshFilter.sharedMesh.isReadable)
			{
				continue;
			}

			if (!bakedMeshes.Add(meshFilter.sharedMesh))
			{
				continue;
			}

			var smoothNormals = SmoothNormals(meshFilter.sharedMesh);

			bakeKeys.Add(meshFilter.sharedMesh);
			bakeValues.Add(new ListVector3() { data = smoothNormals });
		}
	}

	private void LoadSmoothNormals()
	{
		foreach (var meshFilter in GetComponentsInChildren<MeshFilter>())
		{
			if (meshFilter == null || meshFilter.sharedMesh == null)
			{
				continue;
			}

			Mesh currentMesh = meshFilter.sharedMesh;
			if (s_runtimeToKey.TryGetValue(currentMesh, out MeshCacheKey existingKey))
			{
				IncrementRuntimeRefCount(currentMesh);
				meshBindings.Add(new MeshBinding
				{
					MeshFilter = meshFilter,
					OriginalMesh = existingKey.SourceMesh,
					RuntimeMesh = currentMesh
				});
				continue;
			}

			var renderer = meshFilter.GetComponent<Renderer>();
			bool shouldCombine = renderer != null && ShouldCombineSubmeshes(currentMesh, renderer.sharedMaterials);
			var key = new MeshCacheKey(currentMesh, shouldCombine, isSkinned: false);

			Mesh runtimeMesh = GetOrCreateRuntimeMesh(key, currentMesh, isSkinned: false, shouldCombine);
			if (runtimeMesh == null)
			{
				continue;
			}

			meshFilter.sharedMesh = runtimeMesh;
			meshBindings.Add(new MeshBinding
			{
				MeshFilter = meshFilter,
				OriginalMesh = currentMesh,
				RuntimeMesh = runtimeMesh
			});
		}

		foreach (var skinnedMeshRenderer in GetComponentsInChildren<SkinnedMeshRenderer>())
		{
			if (skinnedMeshRenderer == null || skinnedMeshRenderer.sharedMesh == null)
			{
				continue;
			}

			Mesh currentMesh = skinnedMeshRenderer.sharedMesh;
			if (s_runtimeToKey.TryGetValue(currentMesh, out MeshCacheKey existingKey))
			{
				IncrementRuntimeRefCount(currentMesh);
				meshBindings.Add(new MeshBinding
				{
					SkinnedRenderer = skinnedMeshRenderer,
					OriginalMesh = existingKey.SourceMesh,
					RuntimeMesh = currentMesh
				});
				continue;
			}

			bool shouldCombine = ShouldCombineSubmeshes(currentMesh, skinnedMeshRenderer.sharedMaterials);
			var key = new MeshCacheKey(currentMesh, shouldCombine, isSkinned: true);

			Mesh runtimeMesh = GetOrCreateRuntimeMesh(key, currentMesh, isSkinned: true, shouldCombine);
			if (runtimeMesh == null)
			{
				continue;
			}

			skinnedMeshRenderer.sharedMesh = runtimeMesh;
			meshBindings.Add(new MeshBinding
			{
				SkinnedRenderer = skinnedMeshRenderer,
				OriginalMesh = currentMesh,
				RuntimeMesh = runtimeMesh
			});
		}
	}

	private Mesh GetOrCreateRuntimeMesh(MeshCacheKey key, Mesh sourceMesh, bool isSkinned, bool shouldCombine)
	{
		if (s_runtimeMeshes.TryGetValue(key, out Mesh cachedMesh) && cachedMesh != null)
		{
			IncrementRuntimeRefCount(cachedMesh);
			return cachedMesh;
		}

		// Never mutate the project asset sharedMesh directly; operate strictly on a DontSave runtime clone.
		Mesh runtimeMesh = Instantiate(sourceMesh);
		runtimeMesh.name = $"{sourceMesh.name} (Outline Instance)";
		runtimeMesh.hideFlags = HideFlags.DontSave;

		if (isSkinned)
		{
			runtimeMesh.uv4 = new Vector2[runtimeMesh.vertexCount];
		}
		else
		{
			var index = bakeKeys.IndexOf(sourceMesh);
			if (index >= 0)
			{
				runtimeMesh.SetUVs(3, bakeValues[index].data);
			}
			else if (sourceMesh.isReadable)
			{
				runtimeMesh.SetUVs(3, SmoothNormals(sourceMesh));
			}
		}

		if (shouldCombine && sourceMesh.isReadable)
		{
			CombineSubmeshes(runtimeMesh);
		}

		s_runtimeMeshes[key] = runtimeMesh;
		s_runtimeToKey[runtimeMesh] = key;
		s_runtimeRefCounts[runtimeMesh] = 1;
		return runtimeMesh;
	}

	private static void IncrementRuntimeRefCount(Mesh runtimeMesh)
	{
		if (s_runtimeRefCounts.TryGetValue(runtimeMesh, out int count))
		{
			s_runtimeRefCounts[runtimeMesh] = count + 1;
		}
		else
		{
			s_runtimeRefCounts[runtimeMesh] = 1;
		}
	}

	private void ReleaseRuntimeMeshes()
	{
		for (int i = 0; i < meshBindings.Count; i++)
		{
			MeshBinding binding = meshBindings[i];

			if (binding.MeshFilter != null && binding.MeshFilter.sharedMesh == binding.RuntimeMesh && binding.OriginalMesh != null)
			{
				binding.MeshFilter.sharedMesh = binding.OriginalMesh;
			}

			if (binding.SkinnedRenderer != null && binding.SkinnedRenderer.sharedMesh == binding.RuntimeMesh && binding.OriginalMesh != null)
			{
				binding.SkinnedRenderer.sharedMesh = binding.OriginalMesh;
			}

			if (binding.RuntimeMesh != null && s_runtimeRefCounts.TryGetValue(binding.RuntimeMesh, out int count))
			{
				count--;
				if (count <= 0)
				{
					s_runtimeRefCounts.Remove(binding.RuntimeMesh);
					if (s_runtimeToKey.TryGetValue(binding.RuntimeMesh, out MeshCacheKey key))
					{
						s_runtimeToKey.Remove(binding.RuntimeMesh);
						if (s_runtimeMeshes.TryGetValue(key, out Mesh mapped) && ReferenceEquals(mapped, binding.RuntimeMesh))
						{
							s_runtimeMeshes.Remove(key);
						}
					}

					DestroyMeshSafe(binding.RuntimeMesh);
				}
				else
				{
					s_runtimeRefCounts[binding.RuntimeMesh] = count;
				}
			}
		}

		meshBindings.Clear();
	}

	private List<Vector3> SmoothNormals(Mesh mesh)
	{
		var groups = mesh.vertices.Select((vertex, index) => new KeyValuePair<Vector3, int>(vertex, index)).GroupBy(pair => pair.Key);

		var smoothNormals = new List<Vector3>(mesh.normals);

		foreach (var group in groups)
		{
			if (group.Count() == 1)
			{
				continue;
			}

			var smoothNormal = Vector3.zero;

			foreach (var pair in group)
			{
				smoothNormal += smoothNormals[pair.Value];
			}

			smoothNormal.Normalize();

			foreach (var pair in group)
			{
				smoothNormals[pair.Value] = smoothNormal;
			}
		}

		return smoothNormals;
	}

	private static bool ShouldCombineSubmeshes(Mesh mesh, Material[] materials)
	{
		if (mesh == null || materials == null)
		{
			return false;
		}

		if (mesh.subMeshCount == 1)
		{
			return false;
		}

		if (mesh.subMeshCount > materials.Length)
		{
			return false;
		}

		return true;
	}

	private void CombineSubmeshes(Mesh mesh)
	{
		mesh.subMeshCount++;
		mesh.SetTriangles(mesh.triangles, mesh.subMeshCount - 1);
	}

	private void UpdateMaterialProperties()
	{
		outlineFillMaterial.SetColor("_OutlineColor", outlineColor);

		switch (outlineMode)
		{
			case Mode.OutlineAll:
				outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
				outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
				outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
				break;

			case Mode.OutlineVisible:
				outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
				outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
				outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
				break;

			case Mode.OutlineHidden:
				outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
				outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Greater);
				outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
				break;

			case Mode.OutlineAndSilhouette:
				outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
				outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
				outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
				break;

			case Mode.SilhouetteOnly:
				outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
				outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Greater);
				outlineFillMaterial.SetFloat("_OutlineWidth", 0f);
				break;
		}
	}
}
