using UnityEngine;

namespace WaveProject.Station
{
	public class MagnificationZone : MonoBehaviour
	{
		[SerializeField]
		private Transform _magnificationObject;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private float _magnificationFactor = 0.5f;

		private static readonly int ObjectScreenPosition = Shader.PropertyToID("_ObjectScreenPosition");

		private static readonly int ZoomFactor = Shader.PropertyToID("_ZoomFactor");

		private void OnValidate()
		{
			_camera ??= Camera.main;

			if (_magnificationObject == null)
				return;

			_material = _magnificationObject.GetComponent<MeshRenderer>().sharedMaterial;
			_material.SetFloat(ZoomFactor, _magnificationFactor);
		}

		private void Start()
		{
			_material.SetFloat(ZoomFactor, _magnificationFactor);
		}

		private void LateUpdate()
		{
			Vector3 screenPoint = _camera.WorldToScreenPoint(_magnificationObject.position);
			Vector4 normalizedPosition = new Vector4(screenPoint.x / Screen.width, screenPoint.y / Screen.height, 0f, 0f);
			_material.SetVector(ObjectScreenPosition, normalizedPosition);
		}
	}
}
