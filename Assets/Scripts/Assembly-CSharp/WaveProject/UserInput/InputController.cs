using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using WaveProject.Interaction;
using WaveProject.Services;

namespace WaveProject.UserInput
{
	public class InputController : MonoBehaviour, IService
	{
		private readonly List<IInputSubscriber> _infiniteSubscribers = new List<IInputSubscriber>();

		private readonly HashSet<object> _blockingOverlays = new HashSet<object>();

		private CameraDirectionSetter _cameraDirectionSetter;

		private IInputSubscriber _currentSubscriber;

		private ISelectable _currentPotentialSubscriber;

		private Vector2 _previousMousePosition;

		private Camera _camera;

		private bool _explicitUserInputBlocked;

		private const float _RAYCAST_DISTANCE = 1000f;

		private static Vector2 CurrentMousePosition => Input.mousePosition;

		private static Vector2 Delta => new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

		public bool IsUserInputBlocked => _explicitUserInputBlocked || _blockingOverlays.Count > 0;

		public bool HasBlockingOverlays => _blockingOverlays.Count > 0;

		public ISelectable CurrentHoveredSelectable => _currentPotentialSubscriber;

		public IInputSubscriber CurrentActiveSubscriber => _currentSubscriber;

		public event Action<ISelectable> HoveredSelectableChanged;

		public bool IsMovementBlocked { get; private set; }

		public bool IsPointerOverUI => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

		public static bool IsTypingInInputField
		{
			get
			{
				if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
				{
					return false;
				}

				return EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null;
			}
		}

		private void Update()
		{
			CustomUpdate();

			if (IsUserInputBlocked)
			{
				ClearOutline();
				return;
			}

			FindOutliner();
			TrySubscribe();
		}

		public void SetCamera(Camera cam)
		{
			_camera = cam;
			Debug.Log("Camera was set");
		}

		public void SetCameraDirectionMover(CameraDirectionSetter cameraDirectionSetter)
		{
			_cameraDirectionSetter = cameraDirectionSetter;
			Subscribe(cameraDirectionSetter);
		}

		public void SetFovChanger(FovChanger fovChanger)
		{
			_infiniteSubscribers.Add(fovChanger);
		}

		public void SetCameraMover(CameraMover cameraMover)
		{
			_infiniteSubscribers.Add(cameraMover);
		}

		public void ExternSubscribe(IInputSubscriber externSubscriber)
		{
			if (externSubscriber is ISelectable selectable)
				SetOutline(selectable);
			else
				ClearOutline();

			Debug.Log("Extern Subscribed");
			Subscribe(externSubscriber);
		}

		public void BlockUserInput(bool value)
		{
			_explicitUserInputBlocked = value;
			Debug.Log("User Input mode changed");
			ReturnToCameraHandler();
			ClearOutline();
		}

		public void SetOverlayInputBlocked(object owner, bool blocked)
		{
			if (owner == null)
			{
				return;
			}

			bool wasBlocked = IsUserInputBlocked;
			if (blocked)
			{
				_blockingOverlays.Add(owner);
			}
			else
			{
				_blockingOverlays.Remove(owner);
			}

			if (!wasBlocked && IsUserInputBlocked)
			{
				ReturnToCameraHandler();
				ClearOutline();
			}
		}

		public void BlockMovement(bool value)
		{
			IsMovementBlocked = value;
		}

		private void CustomUpdate()
		{
			_currentSubscriber?.CustomUpdate(Delta);

			if (IsMovementBlocked || IsUserInputBlocked || IsPointerOverUI || IsTypingInInputField)
				return;

			_infiniteSubscribers.ForEach(s => s.CustomUpdate(Delta));
		}

		private void FindOutliner()
		{
			if (!(_currentSubscriber is CameraDirectionSetter))
				return;

			if (_camera == null || IsPointerOverUI)
			{
				ClearOutline();
				return;
			}

			Ray ray = _camera.ScreenPointToRay(CurrentMousePosition);
			if (Physics.Raycast(ray, out RaycastHit hit, _RAYCAST_DISTANCE, IInputSubscriber.LayerMask))
			{
				if (hit.collider.TryGetComponent(out ISelectable selectable))
				{
					SetOutline(selectable);
					return;
				}

				ClearOutline();
				return;
			}

			ClearOutline();
		}

		private void ClearOutline()
		{
			if (_currentPotentialSubscriber == null)
			{
				return;
			}

			_currentPotentialSubscriber.Deselect();
			_currentPotentialSubscriber = null;
			HoveredSelectableChanged?.Invoke(null);
		}

		private void SetOutline(ISelectable selectable)
		{
			if (ReferenceEquals(_currentPotentialSubscriber, selectable))
			{
				return;
			}

			_currentPotentialSubscriber?.Deselect();
			_currentPotentialSubscriber = selectable;
			_currentPotentialSubscriber.Select();
			HoveredSelectableChanged?.Invoke(_currentPotentialSubscriber);
		}

		private void TrySubscribe()
		{
			if (IsPointerOverUI)
			{
				return;
			}

			if (Input.GetMouseButtonDown(0) && _currentPotentialSubscriber is IInputSubscriber subscriber)
			{
				Subscribe(subscriber);
			}
		}

		private void Subscribe(IInputSubscriber subscriber)
		{
			if (_currentSubscriber != null)
			{
				_currentSubscriber.ChangingFinished -= ReturnToCameraHandler;
				_currentSubscriber.Disable();
			}

			_currentSubscriber = subscriber;
			if (_currentSubscriber != null)
			{
				_currentSubscriber.Enable();
				_currentSubscriber.ChangingFinished += ReturnToCameraHandler;
			}
		}

		private void ReturnToCameraHandler()
		{
			if (_currentSubscriber != null)
			{
				_currentSubscriber.ChangingFinished -= ReturnToCameraHandler;
			}

			if (_cameraDirectionSetter != null)
			{
				Subscribe(_cameraDirectionSetter);
			}
			else
			{
				_currentSubscriber = null;
			}
		}
	}
}
