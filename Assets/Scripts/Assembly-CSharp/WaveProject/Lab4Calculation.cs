using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject
{
	[Token(Token = "0x2000019")]
	public class Lab4Calculation : Calculator
	{
		[Token(Token = "0x40000A9")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private PowerUnit powerUnit;

		[Token(Token = "0x40000AA")]
		[FieldOffset(Offset = "0x14")]
		public bool reversed;

		[Token(Token = "0x40000AB")]
		[FieldOffset(Offset = "0x18")]
		private float betta;

		[Token(Token = "0x40000AC")]
		[FieldOffset(Offset = "0x1C")]
		private float phi;

		[Token(Token = "0x40000AD")]
		[FieldOffset(Offset = "0x20")]
		private float ferriteDiff;

		[Token(Token = "0x60000AD")]
		[Address(RVA = "0xB094", Offset = "0xB094", VA = "0xB094", Slot = "4")]
		public override void Init()
		{
		}

		[Token(Token = "0x60000AE")]
		[Address(RVA = "0xB095", Offset = "0xB095", VA = "0xB095", Slot = "5")]
		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		[Token(Token = "0x60000AF")]
		[Address(RVA = "0xB096", Offset = "0xB096", VA = "0xB096")]
		public Lab4Calculation()
		{
		}
	}
}
