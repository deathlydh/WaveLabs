using System;
using Cinemachine;
using UnityEngine;

namespace WaveProject.UserInput
{
	public class CameraMover : MonoBehaviour, IInputSubscriber
	{
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		[SerializeField]
		private Transform _rotatePoint;

		[SerializeField]
		private float _moveSpeed;

		[SerializeField]
		private float _maxAngle = 160f;

		private float _currentAngle;

		private CinemachinePOV _povCamera;

		private (float min, float max) _cameraValueRange;

		private (float min, float max) _defaultValueRange;

		public event Action ChangingFinished;

		private void Start()
		{
			LoadData();
			EnsureInitialized();
		}

		private void EnsureInitialized()
		{
			if (_povCamera != null || _camera == null)
			{
				return;
			}

			_povCamera = _camera.GetCinemachineComponent<CinemachinePOV>();
			if (_povCamera != null)
			{
				_cameraValueRange = _defaultValueRange = (_povCamera.m_HorizontalAxis.m_MinValue, _povCamera.m_HorizontalAxis.m_MaxValue);
			}
		}

		private void LoadData()
		{
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public void CustomUpdate(Vector2 _)
		{
			EnsureInitialized();
			if (_camera == null || _rotatePoint == null || _povCamera == null)
			{
				return;
			}

			float direction = 0f;

			if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
				direction = -1f;

			if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
				direction = 1f;

			float angleDelta = direction * _moveSpeed * Time.deltaTime;
			float nextAngle = _currentAngle + angleDelta;

			if (Mathf.Abs(nextAngle) <= _maxAngle)
			{
				_camera.transform.RotateAround(_rotatePoint.position, Vector3.up, angleDelta);
				_currentAngle = nextAngle;

				float offset = Mathf.Lerp(-_maxAngle, _maxAngle, (_currentAngle / _maxAngle + 1f) / 2f);
				_cameraValueRange = (_defaultValueRange.min + offset, _defaultValueRange.max + offset);
				_povCamera.m_HorizontalAxis.m_MinValue = _cameraValueRange.min;
				_povCamera.m_HorizontalAxis.m_MaxValue = _cameraValueRange.max;
			}
		}
	}
}
