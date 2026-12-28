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
		}

		private void Update()
		{
		}

		public UIWorldFollower()
		{
		}
	}
}
