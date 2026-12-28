using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject
{
	[Token(Token = "0x2000014")]
	public class Lab1Calculation : Calculator
	{
		[Token(Token = "0x4000087")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private CarriageStation _carriageStation;

		[Token(Token = "0x4000088")]
		[FieldOffset(Offset = "0x14")]
		[Space]
		[SerializeField]
		private float waveSpeed;

		[Token(Token = "0x4000089")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		public float waveLength;

		[Token(Token = "0x400008A")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		public float closedWaveLength;

		[Token(Token = "0x400008B")]
		[FieldOffset(Offset = "0x20")]
		private float xDistance;

		[Token(Token = "0x400008C")]
		[FieldOffset(Offset = "0x24")]
		private float zDistance;

		[Token(Token = "0x600008F")]
		[Address(RVA = "0xB07B", Offset = "0xB07B", VA = "0xB07B", Slot = "4")]
		public override void Init()
		{
		}

		[Token(Token = "0x6000090")]
		[Address(RVA = "0xB07C", Offset = "0xB07C", VA = "0xB07C", Slot = "5")]
		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		[Token(Token = "0x6000091")]
		[Address(RVA = "0xB07D", Offset = "0xB07D", VA = "0xB07D")]
		public void SendX(float x)
		{
		}

		[Token(Token = "0x6000092")]
		[Address(RVA = "0xB07E", Offset = "0xB07E", VA = "0xB07E")]
		public void SendZ(float z)
		{
		}

		[Token(Token = "0x6000093")]
		[Address(RVA = "0xB07F", Offset = "0xB07F", VA = "0xB07F")]
		public Lab1Calculation()
		{
		}
	}
}
