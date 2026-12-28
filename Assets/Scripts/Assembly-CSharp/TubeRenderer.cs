using UnityEngine;

[ExecuteInEditMode]
public class TubeRenderer : MonoBehaviour
{
	[SerializeField]
	private Vector3[] _positions;

	[SerializeField]
	private int _sides;

	[SerializeField]
	private float _radiusOne;

	[SerializeField]
	private float _radiusTwo;

	[SerializeField]
	private bool _useWorldSpace;

	[SerializeField]
	private bool _useTwoRadii;

	private Vector3[] _vertices;

	private Mesh _mesh;

	private MeshFilter _meshFilter;

	private MeshRenderer _meshRenderer;

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void OnValidate()
	{
	}

	public void SetPositions(Vector3[] positions)
	{
	}

	private void GenerateMesh()
	{
	}

	private Vector2[] GenerateUVs()
	{
		return null;
	}

	private int[] GenerateIndices()
	{
		return null;
	}

	private Vector3[] CalculateCircle(int index)
	{
		return null;
	}

	public TubeRenderer()
	{
	}
}
