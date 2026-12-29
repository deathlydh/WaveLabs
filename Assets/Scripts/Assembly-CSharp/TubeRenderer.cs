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
	private bool _useWorldSpace = true;

	[SerializeField]
	private bool _useTwoRadii;

	private Vector3[] _vertices;

	private Mesh _mesh;

	private MeshFilter _meshFilter;

	private MeshRenderer _meshRenderer;

	public Vector3[] Positions => _positions;

	public bool UseWorldSpace => _useWorldSpace;

	public Material material
	{
		get
		{
			return _meshRenderer.material;
		}
		set
		{
			_meshRenderer.material = value;
		}
	}

	private void Awake()
	{
		_meshFilter = GetComponent<MeshFilter>();
		if (_meshFilter == null)
		{
			_meshFilter = gameObject.AddComponent<MeshFilter>();
		}

		_meshRenderer = GetComponent<MeshRenderer>();
		if (_meshRenderer == null)
		{
			_meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}

		if (_mesh == null)
		{
			_mesh = new Mesh();
			_mesh.hideFlags = HideFlags.DontSave;
			_vertices = null;
		}

		_meshFilter.mesh = _mesh;
	}

	private void OnEnable()
	{
		if (_meshRenderer == null)
		{
			_meshRenderer = GetComponent<MeshRenderer>();
		}
		if (_meshRenderer != null)
		{
			_meshRenderer.enabled = true;
		}
	}

	private void OnDisable()
	{
		if (_meshRenderer != null)
		{
			_meshRenderer.enabled = false;
		}
	}

	private void Update()
	{
		GenerateMesh();
	}

	private void OnValidate()
	{
		_sides = Mathf.Max(3, _sides);
	}

	public void SetPositions(Vector3[] positions)
	{
		_positions = positions;
		GenerateMesh();
	}

	private void OnDestroy()
	{
		if (_mesh != null)
		{
			if (Application.isPlaying)
			{
				Destroy(_mesh);
			}
			else
			{
				DestroyImmediate(_mesh);
			}

			_mesh = null;
		}
	}

	private void GenerateMesh()
	{
		if (_mesh == null)
		{
			_mesh = new Mesh();
			_mesh.hideFlags = HideFlags.DontSave;
		}

		if (_positions == null || _positions.Length <= 1)
		{
			return;
		}

		int verticesLength = _sides * _positions.Length;
		bool needsTopology = _vertices == null
			|| _vertices.Length != verticesLength
			|| _mesh.vertexCount != verticesLength
			|| _mesh.subMeshCount == 0
			|| _mesh.GetIndexCount(0) == 0;
		if (needsTopology)
		{
			_vertices = new Vector3[verticesLength];

			int[] indices = GenerateIndices();
			Vector2[] uvs = GenerateUVs();

			_mesh.Clear();
			_mesh.vertices = _vertices;
			_mesh.triangles = indices;
			_mesh.uv = uvs;
		}

		int currentVertIndex = 0;
		for (int i = 0; i < _positions.Length; i++)
		{
			Vector3[] circle = CalculateCircle(i);
			foreach (Vector3 vertex in circle)
			{
				_vertices[currentVertIndex++] = _useWorldSpace ? transform.InverseTransformPoint(vertex) : vertex;
			}
		}

		_mesh.vertices = _vertices;
		_mesh.RecalculateNormals();
		_mesh.RecalculateBounds();

		if (_meshFilter == null)
		{
			_meshFilter = GetComponent<MeshFilter>();
		}
		if (_meshFilter != null)
		{
			_meshFilter.mesh = _mesh;
		}
	}

	private Vector2[] GenerateUVs()
	{
		Vector2[] uvs = new Vector2[_positions.Length * _sides];

		for (int segment = 0; segment < _positions.Length; segment++)
		{
			for (int side = 0; side < _sides; side++)
			{
				int vertIndex = segment * _sides + side;
				float u = side / (_sides - 1f);
				float v = segment / (_positions.Length - 1f);

				uvs[vertIndex] = new Vector2(u, v);
			}
		}

		return uvs;
	}

	private int[] GenerateIndices()
	{
		int[] indices = new int[_positions.Length * _sides * 2 * 3];

		int currentIndicesIndex = 0;
		for (int segment = 1; segment < _positions.Length; segment++)
		{
			for (int side = 0; side < _sides; side++)
			{
				int vertIndex = segment * _sides + side;
				int prevVertIndex = vertIndex - _sides;

				indices[currentIndicesIndex++] = prevVertIndex;
				indices[currentIndicesIndex++] = (side == _sides - 1) ? (vertIndex - (_sides - 1)) : (vertIndex + 1);
				indices[currentIndicesIndex++] = vertIndex;

				indices[currentIndicesIndex++] = (side == _sides - 1) ? (prevVertIndex - (_sides - 1)) : (prevVertIndex + 1);
				indices[currentIndicesIndex++] = (side == _sides - 1) ? (vertIndex - (_sides - 1)) : (vertIndex + 1);
				indices[currentIndicesIndex++] = prevVertIndex;
			}
		}

		return indices;
	}

	private Vector3[] CalculateCircle(int index)
	{
		int dirCount = 0;
		Vector3 forward = Vector3.zero;

		if (index > 0)
		{
			forward += (_positions[index] - _positions[index - 1]).normalized;
			dirCount++;
		}

		if (index < _positions.Length - 1)
		{
			forward += (_positions[index + 1] - _positions[index]).normalized;
			dirCount++;
		}

		forward = (forward / dirCount).normalized;
		Vector3 side = Vector3.Cross(forward, forward + new Vector3(0.123564f, 0.34675f, 0.756892f)).normalized;
		Vector3 up = Vector3.Cross(forward, side).normalized;

		Vector3[] circle = new Vector3[_sides];
		float angle = 0f;
		float angleStep = (2f * Mathf.PI) / _sides;

		float t = index / (_positions.Length - 1f);
		float radius = _useTwoRadii ? Mathf.Lerp(_radiusOne, _radiusTwo, t) : _radiusOne;

		for (int i = 0; i < _sides; i++)
		{
			float x = Mathf.Cos(angle);
			float y = Mathf.Sin(angle);

			circle[i] = _positions[index] + side * x * radius + up * y * radius;

			angle += angleStep;
		}

		return circle;
	}
}
