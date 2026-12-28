using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;

namespace WaveProject.UserInput
{
	public class CameraDirectionSetter : MonoBehaviour, IInputSubscriber
	{
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		private Vector3? _moveTargetPosition;

		private float _moveSpeed;

		private CinemachinePOV _povCamera;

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

		public void CustomUpdate(Vector2 delta)
		{
		}

		public CameraDirectionSetter()
		{
		}
	}
}
