using UnityEngine;

namespace WaveProject.UI
{
	public class UIWorldFollower : MonoBehaviour
	{
		[SerializeField]
		private Transform _followPoint;

		[SerializeField]
		private Vector3 _offset;

		private Camera _camera;

		public void Start()
		{
			_camera = Camera.main;
		}

		private void Update()
		{
			if (_followPoint == null || _camera == null)
			{
				return;
			}

			Vector3 screenPosition = _camera.WorldToScreenPoint(_followPoint.position + _offset);
			transform.position = new Vector2(screenPosition.x, screenPosition.y);
		}
	}
}
