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
		private float _magnificationFactor;

		private static readonly int ObjectScreenPosition;

		private static readonly int ZoomFactor;

		private void OnValidate()
		{
		}

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}

		public MagnificationZone()
		{
		}
	}
}
