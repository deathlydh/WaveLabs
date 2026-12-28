using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject
{
	[Token(Token = "0x2000016")]
	public class Lab2Calculation : Calculator
	{
		[Token(Token = "0x400008F")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private RotatableStation _rotatableStation;

		[Token(Token = "0x4000090")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		[Space]
		private float waveSpeed;

		[Token(Token = "0x4000091")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private float waveSupression;

		[Token(Token = "0x4000092")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private float waveguideRadius;

		[Token(Token = "0x4000093")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private float basePistonOffset;

		[Token(Token = "0x4000094")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		[Space]
		public float waveLength;

		[Token(Token = "0x4000095")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		public float secondaryWaveLength;

		[Token(Token = "0x4000096")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		public float closedWaveLength;

		[Token(Token = "0x4000097")]
		[FieldOffset(Offset = "0x30")]
		public bool _isConnectionSmooth;

		[Token(Token = "0x6000097")]
		[Address(RVA = "0xB083", Offset = "0xB083", VA = "0xB083", Slot = "4")]
		public override void Init()
		{
		}

		[Token(Token = "0x6000098")]
		[Address(RVA = "0xB084", Offset = "0xB084", VA = "0xB084", Slot = "5")]
		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		[Token(Token = "0x6000099")]
		[Address(RVA = "0xB085", Offset = "0xB085", VA = "0xB085")]
		public Lab2Calculation()
		{
		}
	}
}
