using System;
using Cinemachine;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject
{
	public class RotatableStation : MonoBehaviour
	{
		[SerializeField]
		private MoveBetweenPointsInteractable _piston;

		[SerializeField]
		private TMP_Text _pistonText;

		[SerializeField]
		private InfiniteRotateInteractable _rotatablePart;

		[SerializeField]
		private TMP_Text _rotationText;

		[SerializeField]
		private Lab2Calculation _calculator;

		[Space]
		[SerializeField]
		private ConnectorChoiceUIVIew _connectorUiView;

		[SerializeField]
		private InsertInteractable _smoothConnectorButton;

		[SerializeField]
		private InsertInteractable _steppedConnectorButton;

		[SerializeField]
		private CinemachineVirtualCamera _virtualCamera;

		private InputController _inputController;

		public InsertInteractable _currentInsert;

		private float _moveDuration = 1f;

		private bool _inProcess;

#pragma warning disable CS0414
		private RoutineService _routines;

		private const float _UI_SHOW_WAIT_TIME = 1f;
#pragma warning restore CS0414

		public void Init()
		{
			if (_piston != null)
			{
				_piston.Init();
				if (_piston._leftPoint != null && _piston._rightPoint != null)
				{
					_piston.SetDefaultPosition(0.5f);
					_piston.SetDefaultValue();
				}
			}

			if (_rotatablePart != null)
			{
				_rotatablePart.Init();
			}

			if (_connectorUiView != null)
			{
				_connectorUiView.Init(ChooseSmoothConnector, ChooseSteppedConnector, Back);
			}

			if (_smoothConnectorButton != null)
			{
				_smoothConnectorButton.Init();
				if (_smoothConnectorButton._leftPoint != null && _smoothConnectorButton._rightPoint != null)
				{
					_smoothConnectorButton.SetDefaultValue();
				}

				if (_smoothConnectorButton.Clicked != null)
				{
					_smoothConnectorButton.Clicked.AddListener(SelectConnector);
				}
			}

			if (_steppedConnectorButton != null)
			{
				_steppedConnectorButton.Init();
				if (_steppedConnectorButton._leftPoint != null && _steppedConnectorButton._rightPoint != null)
				{
					_steppedConnectorButton.SetDefaultValue();
				}

				if (_steppedConnectorButton.Clicked != null)
				{
					_steppedConnectorButton.Clicked.AddListener(SelectConnector);
				}
			}

			_currentInsert = _smoothConnectorButton;

			if (ServiceManager.TryGetService(out RoutineService routines))
			{
				_routines = routines;
			}

			if (ServiceManager.TryGetService(out InputController inputController))
			{
				_inputController = inputController;
			}
		}

		private void Update()
		{
			if (_rotationText != null)
			{
				float rounded = MathF.Round(GetRotation());
				if (rounded == 0f)
				{
					rounded = 0f;
				}

				_rotationText.text = $"{rounded}";
			}

			if (_pistonText != null)
			{
				_pistonText.text = (GetPistonOffset() * 1000f).ToString("0.00");
			}
		}

		public float GetRotation()
		{
			if (_rotatablePart == null)
			{
				return 0f;
			}

			float angle = _rotatablePart.GetRotation();
			return float.IsNaN(angle) || float.IsInfinity(angle) ? 0f : angle;
		}

		public float GetPistonOffset()
		{
			if (_piston == null || _piston._leftPoint == null)
			{
				return 0f;
			}

			float distance = Vector3.Distance(_piston.transform.position, _piston._leftPoint.position);
			return float.IsNaN(distance) || float.IsInfinity(distance) ? 0f : distance;
		}

		private void SelectConnector()
		{
			if (_inProcess)
			{
				return;
			}

			if (_currentInsert != null && _currentInsert._buttonMode)
			{
				_inProcess = true;
				if (_inputController != null)
				{
					_inputController.BlockUserInput(true);
				}

				if (_virtualCamera != null)
				{
					_virtualCamera.gameObject.SetActive(true);
				}

				_currentInsert._removing = true;
				_currentInsert._correctPoint = _currentInsert._leftPoint;
				_currentInsert.MoveUp(_moveDuration, OnInsertMoved);
			}
		}

		private void Back()
		{
			if (_connectorUiView != null)
			{
				_connectorUiView.gameObject.SetActive(false);
			}

			if (_virtualCamera != null)
			{
				_virtualCamera.gameObject.SetActive(false);
			}

			if (_currentInsert != null)
			{
				_currentInsert.ChangingFinished -= FinishConnectorRemoving;
				_currentInsert.ChangingFinished -= FinishConnectorInserting;
				_currentInsert._removing = false;
				_currentInsert._buttonMode = true;

				InsertInteractable returningInsert = _currentInsert;
				if (Application.isPlaying)
				{
					_inProcess = true;
					returningInsert.MoveDown(_moveDuration, () =>
					{
						if (returningInsert != null)
						{
							returningInsert.SetDefaultValue();
							returningInsert.Deselect();
						}
						_inProcess = false;
					});
				}
				else
				{
					if (returningInsert._basePoint != null)
					{
						returningInsert.transform.position = returningInsert._basePoint.position;
					}
					returningInsert.SetDefaultValue();
					returningInsert.Deselect();
					_inProcess = false;
				}
			}
			else
			{
				_inProcess = false;
			}

			if (_inputController != null)
			{
				_inputController.BlockUserInput(false);
			}
		}

		private void ChooseSmoothConnector()
		{
			if (_smoothConnectorButton != null && _smoothConnectorButton.transform.parent != null)
			{
				_smoothConnectorButton.transform.parent.gameObject.SetActive(true);
			}

			if (_steppedConnectorButton != null && _steppedConnectorButton.transform.parent != null)
			{
				_steppedConnectorButton.transform.parent.gameObject.SetActive(false);
			}

			if (_connectorUiView != null)
			{
				_connectorUiView.gameObject.SetActive(false);
			}

			if (_calculator != null)
			{
				_calculator._isConnectionSmooth = true;
			}

			_currentInsert = _smoothConnectorButton;
			InsertingConnectorSetup(_smoothConnectorButton);
		}

		private void ChooseSteppedConnector()
		{
			if (_steppedConnectorButton != null && _steppedConnectorButton.transform.parent != null)
			{
				_steppedConnectorButton.transform.parent.gameObject.SetActive(true);
			}

			if (_smoothConnectorButton != null && _smoothConnectorButton.transform.parent != null)
			{
				_smoothConnectorButton.transform.parent.gameObject.SetActive(false);
			}

			if (_connectorUiView != null)
			{
				_connectorUiView.gameObject.SetActive(false);
			}

			if (_calculator != null)
			{
				_calculator._isConnectionSmooth = false;
			}

			_currentInsert = _steppedConnectorButton;
			InsertingConnectorSetup(_steppedConnectorButton);
		}

		private void InsertingConnectorSetup(InsertInteractable connector)
		{
			if (connector == null)
			{
				return;
			}

			connector._buttonMode = false;
			connector._removing = false;

			if (connector._leftPoint != null)
			{
				connector.transform.position = connector._leftPoint.position;
			}

			connector.ResetToDefault();

			if (_currentInsert != null)
			{
				connector._correctPoint = _currentInsert._rightPoint;
				if (_inputController != null)
				{
					_inputController.ExternSubscribe(_currentInsert);
				}
			}

			connector.ChangingFinished -= FinishConnectorInserting;
			connector.ChangingFinished += FinishConnectorInserting;
		}

		private void OnInsertMoved()
		{
			_inProcess = false;
			if (_currentInsert == null)
			{
				return;
			}

			if (_inputController != null)
			{
				_inputController.ExternSubscribe(_currentInsert);
			}

			_currentInsert.ChangingFinished -= FinishConnectorRemoving;
			_currentInsert.ChangingFinished += FinishConnectorRemoving;
		}

		private void FinishConnectorInserting()
		{
			if (_currentInsert != null)
			{
				_currentInsert.ChangingFinished -= FinishConnectorInserting;
			}

			Debug.Log("Connector inserted");

			if (_currentInsert != null)
			{
				InsertInteractable dockedInsert = _currentInsert;
				dockedInsert._buttonMode = true;
				_inProcess = Application.isPlaying;
				dockedInsert.MoveDown(_moveDuration, () =>
				{
					if (dockedInsert != null)
					{
						dockedInsert.SetDefaultValue();
						dockedInsert.Deselect();
					}
					_inProcess = false;
				});
			}

			if (_virtualCamera != null)
			{
				_virtualCamera.gameObject.SetActive(false);
			}

			if (_inputController != null)
			{
				_inputController.BlockUserInput(false);
			}
		}

		private void FinishConnectorRemoving()
		{
			if (_currentInsert != null)
			{
				_currentInsert.ChangingFinished -= FinishConnectorRemoving;
			}

			Debug.Log("Connector removed");

			if (_currentInsert != null)
			{
				_currentInsert._removing = false;
			}

			if (_connectorUiView != null)
			{
				_connectorUiView.gameObject.SetActive(true);
			}
		}

		public RotatableStation()
		{
		}
	}
}
