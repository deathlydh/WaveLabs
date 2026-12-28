using Cinemachine;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject
{
	[Token(Token = "0x2000017")]
	public class RotatableStation : MonoBehaviour
	{
		[Token(Token = "0x4000098")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private MoveBetweenPointsInteractable _piston;

		[Token(Token = "0x4000099")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private TMP_Text _pistonText;

		[Token(Token = "0x400009A")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private InfiniteRotateInteractable _rotatablePart;

		[Token(Token = "0x400009B")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private TMP_Text _rotationText;

		[Token(Token = "0x400009C")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private Lab2Calculation _calculator;

		[Token(Token = "0x400009D")]
		[FieldOffset(Offset = "0x24")]
		[Space]
		[SerializeField]
		private ConnectorChoiceUIVIew _connectorUiView;

		[Token(Token = "0x400009E")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private InsertInteractable _smoothConnectorButton;

		[Token(Token = "0x400009F")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private InsertInteractable _steppedConnectorButton;

		[Token(Token = "0x40000A0")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private CinemachineVirtualCamera _virtualCamera;

		[Token(Token = "0x40000A1")]
		[FieldOffset(Offset = "0x34")]
		private InputController _inputController;

		[Token(Token = "0x40000A2")]
		[FieldOffset(Offset = "0x38")]
		public InsertInteractable _currentInsert;

		[Token(Token = "0x40000A3")]
		[FieldOffset(Offset = "0x3C")]
		private float _moveDuration;

		[Token(Token = "0x40000A4")]
		[FieldOffset(Offset = "0x40")]
		private RoutineService _routines;

		[Token(Token = "0x40000A5")]
		private const float _UI_SHOW_WAIT_TIME = 1f;

		[Token(Token = "0x600009A")]
		[Address(RVA = "0xAFAC", Offset = "0xAFAC", VA = "0xAFAC")]
		public void Init()
		{
		}

		[Token(Token = "0x600009B")]
		[Address(RVA = "0xB086", Offset = "0xB086", VA = "0xB086")]
		private void Update()
		{
		}

		[Token(Token = "0x600009C")]
		[Address(RVA = "0xAFCB", Offset = "0xAFCB", VA = "0xAFCB")]
		public float GetRotation()
		{
			return default;
		}

		[Token(Token = "0x600009D")]
		[Address(RVA = "0xAFCA", Offset = "0xAFCA", VA = "0xAFCA")]
		public float GetPistonOffset()
		{
			return default;
		}

		[Token(Token = "0x600009E")]
		[Address(RVA = "0xB087", Offset = "0xB087", VA = "0xB087")]
		private void SelectConnector()
		{
		}

		[Token(Token = "0x600009F")]
		[Address(RVA = "0xB088", Offset = "0xB088", VA = "0xB088")]
		private void Back()
		{
		}

		[Token(Token = "0x60000A0")]
		[Address(RVA = "0xB089", Offset = "0xB089", VA = "0xB089")]
		private void ChooseSmoothConnector()
		{
		}

		[Token(Token = "0x60000A1")]
		[Address(RVA = "0xB08A", Offset = "0xB08A", VA = "0xB08A")]
		private void ChooseSteppedConnector()
		{
		}

		[Token(Token = "0x60000A2")]
		[Address(RVA = "0xAFCD", Offset = "0xAFCD", VA = "0xAFCD")]
		private void InsertingConnectorSetup(InsertInteractable connector)
		{
		}

		[Token(Token = "0x60000A3")]
		[Address(RVA = "0xB08B", Offset = "0xB08B", VA = "0xB08B")]
		private void OnInsertMoved()
		{
		}

		[Token(Token = "0x60000A4")]
		[Address(RVA = "0xB08C", Offset = "0xB08C", VA = "0xB08C")]
		private void FinishConnectorInserting()
		{
		}

		[Token(Token = "0x60000A5")]
		[Address(RVA = "0xB08D", Offset = "0xB08D", VA = "0xB08D")]
		private void FinishConnectorRemoving()
		{
		}

		[Token(Token = "0x60000A6")]
		[Address(RVA = "0xB08E", Offset = "0xB08E", VA = "0xB08E")]
		public RotatableStation()
		{
		}
	}
}
