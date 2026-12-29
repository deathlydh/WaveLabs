using System.Collections;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.Station;
using WaveProject.UserInput;

namespace WaveProject
{
	public class InsertableWaveguidesController : MonoBehaviour
	{
#pragma warning disable CS0169
		[SerializeField]
		private Receiver _receiver;
#pragma warning restore CS0169

		[SerializeField]
		private CarriageStation _carriageStation;

		[SerializeField]
		private InsertUIView _insertUiView;

		[SerializeField]
		private RemoveInsertUIView _removeInsertUIView;

		[Space]
		[SerializeField]
		private Transform _insertPosition;

		[SerializeField]
		private GameObject _movingBody;

		[SerializeField]
		[Space]
		private InteractableButton _selectWaveguidesButton;

		[SerializeField]
		[Space]
		private float _moveDuration = 1f;

		[SerializeField]
		private float _rotateDuration = 1f;

		[Space]
		[SerializeField]
		private Transform _midpointA;

		[SerializeField]
		private Transform _midpointB;

#pragma warning disable CS0414, CS0169
		private RoutineService _routines;

		private const float _UI_SHOW_WAIT_TIME = 1f;
#pragma warning restore CS0414, CS0169

		private InputController _inputController;

		private Vector3 currentPosition;

#pragma warning disable CS0169
		private bool inserted;
#pragma warning restore CS0169

		public void Init()
		{
			if (_insertUiView != null)
			{
				_insertUiView.Init(InsertIntoLong, InsertIntoCross, Back);
			}

			if (_removeInsertUIView != null)
			{
				_removeInsertUIView.AddListener(RemoveInsert);
			}

			if (_selectWaveguidesButton != null)
			{
				_selectWaveguidesButton.Init();
				if (_selectWaveguidesButton.Clicked != null)
				{
					_selectWaveguidesButton.Clicked.AddListener(SelectInsert);
				}
			}

			if (ServiceManager.TryGetService(out RoutineService routines))
			{
				_routines = routines;
			}

			if (ServiceManager.TryGetService(out InputController inputController))
			{
				_inputController = inputController;
			}
		}

		private void RemoveInsert()
		{
			StartCoroutine(RotateInsert(-90f));
			StartCoroutine(CurvedMovementAnimation(
				currentPosition,
				_midpointB.position,
				_midpointA.position,
				_insertPosition.position,
				gameObject.transform,
				false,
				false));
		}

		private void SelectInsert()
		{
			if (_insertUiView != null)
			{
				_insertUiView.gameObject.SetActive(true);
			}
		}

		private void InsertIntoLong()
		{
			Vector3 targetPosition = _carriageStation._longCarriage.transform.position;
			currentPosition = new Vector3(targetPosition.x, targetPosition.y + 0.67f, targetPosition.z + 0.3f);

			StartCoroutine(RotateInsert(90f));
			StartCoroutine(CurvedMovementAnimation(
				_insertPosition.position,
				_midpointA.position,
				_midpointB.position,
				currentPosition,
				_carriageStation._longCarriage.transform,
				true,
				false));
		}

		private void InsertIntoCross()
		{
			Vector3 targetPosition = _carriageStation._crossCarriage.transform.position;
			currentPosition = new Vector3(targetPosition.x, targetPosition.y + 0.67f, targetPosition.z - 0.94f);

			StartCoroutine(RotateInsert(90f));
			StartCoroutine(CurvedMovementAnimation(
				_insertPosition.position,
				_midpointA.position,
				_midpointB.position,
				currentPosition,
				_carriageStation._crossCarriage.transform,
				true,
				true));
		}

		private void Back()
		{
			if (_insertUiView != null)
			{
				_insertUiView.gameObject.SetActive(false);
			}

			if (_inputController != null)
			{
				_inputController.BlockUserInput(false);
			}
		}

		protected virtual void SetPosition(Vector3 start, Vector3 end)
		{
			if (_movingBody != null)
			{
				_movingBody.transform.position = Vector3.Slerp(start, end, _moveDuration);
			}
		}

		private Vector3 QuadraticLerp(Vector3 start, Vector3 midpoint, Vector3 end, float interpolation)
		{
			Vector3 startToMid = Vector3.Lerp(start, midpoint, interpolation);
			Vector3 midToEnd = Vector3.Lerp(midpoint, end, interpolation);
			return Vector3.Lerp(startToMid, midToEnd, interpolation);
		}

		private Vector3 CubicLerp(Vector3 start, Vector3 midpointA, Vector3 midpointB, Vector3 end, float interpolation)
		{
			Vector3 startToMid = QuadraticLerp(start, midpointA, midpointB, interpolation);
			Vector3 midToEnd = QuadraticLerp(midpointA, midpointB, end, interpolation);
			return Vector3.Lerp(startToMid, midToEnd, interpolation);
		}

		private IEnumerator CurvedMovementAnimation(
			Vector3 Start,
			Vector3 midpointA,
			Vector3 midpointB,
			Vector3 End,
			Transform newParent,
			bool inserting,
			bool crossSection)
		{
			if (inserting)
			{
				if (_insertUiView != null)
				{
					_insertUiView.gameObject.SetActive(false);
				}
			}
			else
			{
				if (_removeInsertUIView != null)
				{
					_removeInsertUIView.gameObject.SetActive(false);
				}

				if (_carriageStation != null)
				{
					_carriageStation.crossInsert = false;
					_carriageStation.longInsert = false;
				}
			}

			float elapsedTime = 0f;
			float progress = 0f;

			while (progress <= 1f)
			{
				if (_movingBody != null)
				{
					_movingBody.transform.position = CubicLerp(Start, midpointA, midpointB, End, progress);
				}

				elapsedTime += Time.unscaledDeltaTime;
				progress = _moveDuration > 0f ? elapsedTime / _moveDuration : 2f;
				yield return null;
			}

			if (_movingBody != null)
			{
				_movingBody.transform.position = End;
			}

			if (_inputController != null)
			{
				_inputController.BlockUserInput(false);
			}

			if (_movingBody != null)
			{
				_movingBody.transform.parent = newParent;
			}

			if (inserting)
			{
				if (_selectWaveguidesButton != null && _selectWaveguidesButton.Clicked != null)
				{
					_selectWaveguidesButton.Clicked.RemoveAllListeners();
				}

				if (_removeInsertUIView != null)
				{
					_removeInsertUIView.gameObject.SetActive(true);
				}

				if (_carriageStation != null)
				{
					if (crossSection)
					{
						_carriageStation.crossInsert = true;
					}
					else
					{
						_carriageStation.longInsert = true;
					}
				}
			}
			else if (_selectWaveguidesButton != null && _selectWaveguidesButton.Clicked != null)
			{
				_selectWaveguidesButton.Clicked.AddListener(SelectInsert);
			}
		}

		private IEnumerator RotateInsert(float angle)
		{
			if (_movingBody == null)
			{
				yield break;
			}

			Quaternion startRotation = _movingBody.transform.rotation;
			float elapsedTime = 0f;
			float progress = 0f;

			yield return new WaitForSeconds(_moveDuration * 0.2f);

			while (progress <= 1f)
			{
				_movingBody.transform.rotation = Quaternion.Euler(Vector3.left * angle * progress) * startRotation;
				elapsedTime += Time.unscaledDeltaTime;
				progress = _rotateDuration > 0f ? elapsedTime / _rotateDuration : 2f;
				yield return null;
			}
		}
	}
}
