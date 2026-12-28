using Cinemachine;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.Station.PlateLogic.Plates;
using WaveProject.UI;
using WaveProject.UserInput;

namespace WaveProject.Station.PlateLogic
{
	[Token(Token = "0x2000053")]
	public class PlateGenerator : MonoBehaviour
	{
		[Token(Token = "0x40001D8")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Lab3Calculation _calculator;

		[Token(Token = "0x40001D9")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private PlateUiView _plateUiView;

		[Token(Token = "0x40001DA")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private RemovePlateUIView _removePlateUIView;

		[Token(Token = "0x40001DB")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private Transform _moveAntenn;

		[Token(Token = "0x40001DC")]
		[FieldOffset(Offset = "0x20")]
		[Space]
		[SerializeField]
		private InteractableButton _selectMetalButton;

		[Token(Token = "0x40001DD")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private InteractableButton _selectDielectricButton;

		[Token(Token = "0x40001DE")]
		[FieldOffset(Offset = "0x28")]
		[Space]
		[SerializeField]
		private float _lengthMinValue;

		[Token(Token = "0x40001DF")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private float _lengthMaxValue;

		[Token(Token = "0x40001E0")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private float _thicknessMinValue;

		[Token(Token = "0x40001E1")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private float _thicknessMaxValue;

		[Token(Token = "0x40001E2")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		private float _resistanceMinValue;

		[Token(Token = "0x40001E3")]
		[FieldOffset(Offset = "0x3C")]
		[SerializeField]
		private float _resistanceMaxValue;

		[Token(Token = "0x40001E4")]
		[FieldOffset(Offset = "0x40")]
		[Space]
		[SerializeField]
		private Plate _metalPlate;

		[Token(Token = "0x40001E5")]
		[FieldOffset(Offset = "0x44")]
		[SerializeField]
		private Plate _dielectricPlate;

		[Token(Token = "0x40001E6")]
		[FieldOffset(Offset = "0x48")]
		[SerializeField]
		private float _moveDuration;

		[Token(Token = "0x40001E7")]
		[FieldOffset(Offset = "0x4C")]
		[SerializeField]
		private CinemachineVirtualCamera _virtualCamera;

		[Token(Token = "0x40001E8")]
		[FieldOffset(Offset = "0x50")]
		private float _length;

		[Token(Token = "0x40001E9")]
		[FieldOffset(Offset = "0x54")]
		private float _thickness;

		[Token(Token = "0x40001EA")]
		[FieldOffset(Offset = "0x58")]
		private float _resistance;

		[Token(Token = "0x40001EB")]
		[FieldOffset(Offset = "0x5C")]
		private PlateType _plateType;

		[Token(Token = "0x40001EC")]
		[FieldOffset(Offset = "0x60")]
		private Plate _currentPlate;

		[Token(Token = "0x40001ED")]
		[FieldOffset(Offset = "0x64")]
		private RoutineService _routines;

		[Token(Token = "0x40001EE")]
		private const float _UI_SHOW_WAIT_TIME = 1f;

		[Token(Token = "0x40001EF")]
		[FieldOffset(Offset = "0x68")]
		private InputController _inputController;

		[Token(Token = "0x600021E")]
		[Address(RVA = "0xAFA9", Offset = "0xAFA9", VA = "0xAFA9")]
		public void Init()
		{
		}

		[Token(Token = "0x600021F")]
		[Address(RVA = "0xB19F", Offset = "0xB19F", VA = "0xB19F")]
		private void OnDestroy()
		{
		}

		[Token(Token = "0x6000220")]
		[Address(RVA = "0xB1A0", Offset = "0xB1A0", VA = "0xB1A0")]
		private void OnLengthChanged(float value)
		{
		}

		[Token(Token = "0x6000221")]
		[Address(RVA = "0xB1A1", Offset = "0xB1A1", VA = "0xB1A1")]
		private void OnThicknessChanged(float value)
		{
		}

		[Token(Token = "0x6000222")]
		[Address(RVA = "0xB1A2", Offset = "0xB1A2", VA = "0xB1A2")]
		private void OnResistanceChanged(float value)
		{
		}

		[Token(Token = "0x6000223")]
		[Address(RVA = "0xAF25", Offset = "0xAF25", VA = "0xAF25")]
		private void RemovePlate()
		{
		}

		[Token(Token = "0x6000224")]
		[Address(RVA = "0xB1A3", Offset = "0xB1A3", VA = "0xB1A3")]
		private void SelectMetalPlate()
		{
		}

		[Token(Token = "0x6000225")]
		[Address(RVA = "0xB1A4", Offset = "0xB1A4", VA = "0xB1A4")]
		private void SelectDielectricPlate()
		{
		}

		[Token(Token = "0x6000226")]
		[Address(RVA = "0xB1A5", Offset = "0xB1A5", VA = "0xB1A5")]
		private void Show()
		{
		}

		[Token(Token = "0x6000227")]
		[Address(RVA = "0xB1A6", Offset = "0xB1A6", VA = "0xB1A6")]
		private void OnPlateMoved()
		{
		}

		[Token(Token = "0x6000228")]
		[Address(RVA = "0xB1A7", Offset = "0xB1A7", VA = "0xB1A7")]
		private void Back()
		{
		}

		[Token(Token = "0x6000229")]
		[Address(RVA = "0xB1A8", Offset = "0xB1A8", VA = "0xB1A8")]
		private void FinishPlateInserting()
		{
		}

		[Token(Token = "0x600022A")]
		[Address(RVA = "0xB1A9", Offset = "0xB1A9", VA = "0xB1A9")]
		public PlateGenerator()
		{
		}
	}
}
