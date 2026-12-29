using System;
using Cinemachine;
using UnityEngine;
using WaveProject.Configs;
using WaveProject.Services;

namespace WaveProject.UserInput
{
	public class CameraDirectionSetter : MonoBehaviour, IInputSubscriber
	{
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		private Vector3? _moveTargetPosition;

		private float _moveSpeed;

		private CinemachinePOV _povCamera;

		private InputController _inputController;

		public event Action ChangingFinished;

		private void Start()
		{
			LoadData();
			EnsureInitialized();
			ServiceManager.TryGetService(out _inputController);
		}

		private void EnsureInitialized()
		{
			if (_povCamera == null && _camera != null)
			{
				_povCamera = _camera.GetCinemachineComponent<CinemachinePOV>();
			}
		}

		private void LoadData()
		{
			_moveSpeed = InteractionSettings.Data.CameraMoveSpeed;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public void CustomUpdate(Vector2 delta)
		{
			if (!Input.GetMouseButton(1))
				return;

			if (_inputController == null)
			{
				ServiceManager.TryGetService(out _inputController);
			}

			if (_inputController != null && (_inputController.IsUserInputBlocked || _inputController.IsPointerOverUI))
				return;

			EnsureInitialized();
			if (_povCamera == null)
				return;

			_povCamera.m_HorizontalAxis.Value += delta.x * _moveSpeed;
			_povCamera.m_VerticalAxis.Value -= delta.y * _moveSpeed;
		}
	}
}
