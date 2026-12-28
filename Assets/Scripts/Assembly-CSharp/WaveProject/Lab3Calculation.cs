using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Station;
using WaveProject.Station.PlateLogic.Plates;

namespace WaveProject
{
	[Token(Token = "0x2000018")]
	public class Lab3Calculation : Calculator
	{
		[Token(Token = "0x40000A6")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private ReceivingAntenna _receivingAntenna;

		[Token(Token = "0x40000A7")]
		[FieldOffset(Offset = "0x14")]
		private PhaseShiftPlate _phaseShiftPlate;

		[Token(Token = "0x40000A8")]
		[FieldOffset(Offset = "0x18")]
		public double value;

		[Token(Token = "0x60000A7")]
		[Address(RVA = "0xB08F", Offset = "0xB08F", VA = "0xB08F", Slot = "4")]
		public override void Init()
		{
		}

		[Token(Token = "0x60000A8")]
		[Address(RVA = "0xB090", Offset = "0xB090", VA = "0xB090", Slot = "5")]
		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		[Token(Token = "0x60000A9")]
		[Address(RVA = "0xB091", Offset = "0xB091", VA = "0xB091")]
		public void SendFrequency(float frequency)
		{
		}

		[Token(Token = "0x60000AA")]
		[Address(RVA = "0xB092", Offset = "0xB092", VA = "0xB092")]
		public void SendPowerFactor(float power)
		{
		}

		[Token(Token = "0x60000AB")]
		[Address(RVA = "0xAF2B", Offset = "0xAF2B", VA = "0xAF2B")]
		public void SetPhaseShiftPlate(PlateType type, float plateLength = 0f, float plateThickness = 0f, float plateResistance = 0f)
		{
		}

		[Token(Token = "0x60000AC")]
		[Address(RVA = "0xB093", Offset = "0xB093", VA = "0xB093")]
		public Lab3Calculation()
		{
		}
	}
}
