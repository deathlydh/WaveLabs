using Cinemachine;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.Station.PlateLogic.Plates;
using WaveProject.UI;
using WaveProject.UserInput;

namespace WaveProject.Station.PlateLogic
{
	public class PlateGenerator : MonoBehaviour
	{
		[SerializeField]
		private Lab3Calculation _calculator;

		[SerializeField]
		private PlateUiView _plateUiView;

		[SerializeField]
		private RemovePlateUIView _removePlateUIView;

		[SerializeField]
		private Transform _moveAntenn;

		[Space]
		[SerializeField]
		private InteractableButton _selectMetalButton;

		[SerializeField]
		private InteractableButton _selectDielectricButton;

		[Space]
		[SerializeField]
		private float _lengthMinValue;

		[SerializeField]
		private float _lengthMaxValue;

		[SerializeField]
		private float _thicknessMinValue;

		[SerializeField]
		private float _thicknessMaxValue;

		[SerializeField]
		private float _resistanceMinValue;

		[SerializeField]
		private float _resistanceMaxValue;

		[Space]
		[SerializeField]
		private Plate _metalPlate;

		[SerializeField]
		private Plate _dielectricPlate;

		[SerializeField]
		private float _moveDuration;

		[SerializeField]
		private CinemachineVirtualCamera _virtualCamera;

		private float _length;

		private float _thickness;

		private float _resistance;

		private PlateType _plateType;

		private Plate _currentPlate;

		private RoutineService _routines;

		private const float _UI_SHOW_WAIT_TIME = 1f;

		private InputController _inputController;

		public void Init()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLengthChanged(float value)
		{
		}

		private void OnThicknessChanged(float value)
		{
		}

		private void OnResistanceChanged(float value)
		{
		}

		private void RemovePlate()
		{
		}

		private void SelectMetalPlate()
		{
		}

		private void SelectDielectricPlate()
		{
		}

		private void Show()
		{
		}

		private void OnPlateMoved()
		{
		}

		private void Back()
		{
		}

		private void FinishPlateInserting()
		{
		}

		public PlateGenerator()
		{
		}
	}
}
