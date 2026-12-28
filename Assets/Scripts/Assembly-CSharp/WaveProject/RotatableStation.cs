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

		private float _moveDuration;

		private RoutineService _routines;

		private const float _UI_SHOW_WAIT_TIME = 1f;

		public void Init()
		{
		}

		private void Update()
		{
		}

		public float GetRotation()
		{
			return default;
		}

		public float GetPistonOffset()
		{
			return default;
		}

		private void SelectConnector()
		{
		}

		private void Back()
		{
		}

		private void ChooseSmoothConnector()
		{
		}

		private void ChooseSteppedConnector()
		{
		}

		private void InsertingConnectorSetup(InsertInteractable connector)
		{
		}

		private void OnInsertMoved()
		{
		}

		private void FinishConnectorInserting()
		{
		}

		private void FinishConnectorRemoving()
		{
		}

		public RotatableStation()
		{
		}
	}
}
