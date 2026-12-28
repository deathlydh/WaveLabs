using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000008")]
[ExecuteInEditMode]
public class TubeRenderer : MonoBehaviour
{
	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private Vector3[] _positions;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	private int _sides;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _radiusOne;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private float _radiusTwo;

	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private bool _useWorldSpace;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x21")]
	[SerializeField]
	private bool _useTwoRadii;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0x24")]
	private Vector3[] _vertices;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x28")]
	private Mesh _mesh;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x2C")]
	private MeshFilter _meshFilter;

	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0x30")]
	private MeshRenderer _meshRenderer;

	[Token(Token = "0x17000004")]
	public Material material
	{
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xB04E", Offset = "0xB04E", VA = "0xB04E")]
		get
		{
			return null;
		}
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xB04F", Offset = "0xB04F", VA = "0xB04F")]
		set
		{
		}
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0xB050", Offset = "0xB050", VA = "0xB050")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0xB051", Offset = "0xB051", VA = "0xB051")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0xB052", Offset = "0xB052", VA = "0xB052")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0xB053", Offset = "0xB053", VA = "0xB053")]
	private void Update()
	{
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0xB054", Offset = "0xB054", VA = "0xB054")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0xB055", Offset = "0xB055", VA = "0xB055")]
	public void SetPositions(Vector3[] positions)
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0xAF97", Offset = "0xAF97", VA = "0xAF97")]
	private void GenerateMesh()
	{
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0xAF99", Offset = "0xAF99", VA = "0xAF99")]
	private Vector2[] GenerateUVs()
	{
		return null;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0xAF98", Offset = "0xAF98", VA = "0xAF98")]
	private int[] GenerateIndices()
	{
		return null;
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0xAF9A", Offset = "0xAF9A", VA = "0xAF9A")]
	private Vector3[] CalculateCircle(int index)
	{
		return null;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0xB056", Offset = "0xB056", VA = "0xB056")]
	public TubeRenderer()
	{
	}
}
