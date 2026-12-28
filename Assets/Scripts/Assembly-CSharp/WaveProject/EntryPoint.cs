using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Station;
using WaveProject.Station.PlateLogic;
using WaveProject.UserInput;

namespace WaveProject
{
	[Token(Token = "0x200000C")]
	public class EntryPoint : MonoBehaviour
	{
		[Token(Token = "0x4000044")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private CameraDirectionSetter _directionSetter;

		[Token(Token = "0x4000045")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private FovChanger _fovChanger;

		[Token(Token = "0x4000046")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private CameraMover _cameraMover;

		[Token(Token = "0x4000047")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private Generator _generator;

		[Token(Token = "0x4000048")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private Receiver _receiver;

		[Token(Token = "0x4000049")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private ReceivingAntenna _receivingAntenna;

		[Token(Token = "0x400004A")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private PlateGenerator _plateGenerator;

		[Token(Token = "0x400004B")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private CarriageStation _carriageStation;

		[Token(Token = "0x400004C")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private InsertableWaveguidesController _insertableWaveguidesController;

		[Token(Token = "0x400004D")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private RotatableStation _rotatableStation;

		[Token(Token = "0x400004E")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		private PowerUnit _powerUnit;

		[Token(Token = "0x400004F")]
		[FieldOffset(Offset = "0x3C")]
		private bool useExtraHandles;

		[Token(Token = "0x6000060")]
		[Address(RVA = "0xB05B", Offset = "0xB05B", VA = "0xB05B")]
		private void Awake()
		{
		}

		[Token(Token = "0x6000061")]
		[Address(RVA = "0xB05C", Offset = "0xB05C", VA = "0xB05C")]
		private void OnDestroy()
		{
		}

		[Token(Token = "0x6000062")]
		[Address(RVA = "0xB05D", Offset = "0xB05D", VA = "0xB05D")]
		public EntryPoint()
		{
		}
	}
}
