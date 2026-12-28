using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;

namespace WaveProject.UserInput
{
	public class FovChanger : MonoBehaviour, IInputSubscriber
	{
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		private float _defaultFov;

		private float _fovChangingSpeed;

		private float _fovMinValue;

		private float _fovTarget;

		private float _fovSensitivity;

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

		private IEnumerator ChangeFovRoutine()
		{
			return null;
		}

		public FovChanger()
		{
		}
	}
}
