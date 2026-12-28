using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000003")]
[DisallowMultipleComponent]
public class Outline : MonoBehaviour
{
	[Token(Token = "0x2000004")]
	public enum Mode
	{
		[Token(Token = "0x400000D")]
		OutlineAll = 0,
		[Token(Token = "0x400000E")]
		OutlineVisible = 1,
		[Token(Token = "0x400000F")]
		OutlineHidden = 2,
		[Token(Token = "0x4000010")]
		OutlineAndSilhouette = 3,
		[Token(Token = "0x4000011")]
		SilhouetteOnly = 4
	}

	[Serializable]
	[Token(Token = "0x2000005")]
	private class ListVector3
	{
		[Token(Token = "0x4000012")]
		[FieldOffset(Offset = "0x8")]
		public List<Vector3> data;

		[Token(Token = "0x6000044")]
		[Address(RVA = "0xB046", Offset = "0xB046", VA = "0xB046")]
		public ListVector3()
		{
		}
	}

	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x0")]
	private static HashSet<Mesh> registeredMeshes;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private Mode outlineMode;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	private Color outlineColor;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x24")]
	[Range(0f, 10f)]
	[SerializeField]
	private float outlineWidth;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object. Precompute disabled: Per-vertex calculations are performed at runtime in Awake(). This may cause a pause for large meshes.")]
	[Header("Optional")]
	private bool precomputeOutline;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[HideInInspector]
	private List<Mesh> bakeKeys;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[HideInInspector]
	private List<ListVector3> bakeValues;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x34")]
	private Renderer[] renderers;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x38")]
	private Material outlineMaskMaterial;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x3C")]
	private Material outlineFillMaterial;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x40")]
	private bool needsUpdate;

	[Token(Token = "0x17000001")]
	public Mode OutlineMode
	{
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xB039", Offset = "0xB039", VA = "0xB039")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000032")]
		[Address(RVA = "0xB03A", Offset = "0xB03A", VA = "0xB03A")]
		set
		{
		}
	}

	[Token(Token = "0x17000002")]
	public Color OutlineColor
	{
		[Token(Token = "0x6000033")]
		[Address(RVA = "0xB03B", Offset = "0xB03B", VA = "0xB03B")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xAF5C", Offset = "0xAF5C", VA = "0xAF5C")]
		set
		{
		}
	}

	[Token(Token = "0x17000003")]
	public float OutlineWidth
	{
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xB03C", Offset = "0xB03C", VA = "0xB03C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xB03D", Offset = "0xB03D", VA = "0xB03D")]
		set
		{
		}
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0xB03E", Offset = "0xB03E", VA = "0xB03E")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0xB03F", Offset = "0xB03F", VA = "0xB03F")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0xB040", Offset = "0xB040", VA = "0xB040")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0xB041", Offset = "0xB041", VA = "0xB041")]
	private void Update()
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0xB042", Offset = "0xB042", VA = "0xB042")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0xB043", Offset = "0xB043", VA = "0xB043")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0xAF91", Offset = "0xAF91", VA = "0xAF91")]
	private void Bake()
	{
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0xAF7E", Offset = "0xAF7E", VA = "0xAF7E")]
	private void LoadSmoothNormals()
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0xAF7F", Offset = "0xAF7F", VA = "0xAF7F")]
	private List<Vector3> SmoothNormals(Mesh mesh)
	{
		return null;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0xAF81", Offset = "0xAF81", VA = "0xAF81")]
	private void CombineSubmeshes(Mesh mesh, Material[] materials)
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0xAF92", Offset = "0xAF92", VA = "0xAF92")]
	private void UpdateMaterialProperties()
	{
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0xB044", Offset = "0xB044", VA = "0xB044")]
	public Outline()
	{
	}
}
