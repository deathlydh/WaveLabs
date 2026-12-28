using System;
using System.Runtime.CompilerServices;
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
		private float _maxAngle;

		private float _currentAngle;

		private CinemachinePOV _povCamera;

		private (float min, float max) _cameraValueRange;

		private (float min, float max) _defaultValueRange;

		[CompilerGenerated]
		private Action m_ChangingFinished;

		public event Action ChangingFinished
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Start()
		{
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
		}

		public CameraMover()
		{
		}
	}
}
