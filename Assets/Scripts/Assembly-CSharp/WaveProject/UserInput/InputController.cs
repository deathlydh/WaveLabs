using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;

namespace WaveProject.UserInput
{
	public class InputController : MonoBehaviour, IService
	{
		private readonly List<IInputSubscriber> _infiniteSubscribers;

		private CameraDirectionSetter _cameraDirectionSetter;

		private IInputSubscriber _currentSubscriber;

		private ISelectable _currentPotentialSubscriber;

		private Vector2 _previousMousePosition;

		private Camera _camera;

		private const float _RAYCAST_DISTANCE = 1000f;

		private static Vector2 CurrentMousePosition
		{
			get
			{
				return default;
			}
		}

		private static Vector2 Delta
		{
			get
			{
				return default;
			}
		}

		public bool IsUserInputBlocked
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public bool IsMovementBlocked
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		private void Update()
		{
		}

		public void SetCamera(Camera cam)
		{
		}

		public void SetCameraDirectionMover(CameraDirectionSetter cameraDirectionSetter)
		{
		}

		public void SetFovChanger(FovChanger fovChanger)
		{
		}

		public void SetCameraMover(CameraMover cameraMover)
		{
		}

		public void ExternSubscribe(IInputSubscriber externSubscriber)
		{
		}

		public void BlockUserInput(bool value)
		{
		}

		public void BlockMovement(bool value)
		{
		}

		private void CustomUpdate()
		{
		}

		private void FindOutliner()
		{
		}

		private void ClearOutline()
		{
		}

		private void SetOutline(ISelectable selectable)
		{
		}

		private void TrySubscribe()
		{
		}

		private void Subscribe(IInputSubscriber subscriber)
		{
		}

		private void ReturnToCameraHandler()
		{
		}

		public InputController()
		{
		}
	}
}
