using System.Numerics;
using Il2CppDummyDll;

namespace WaveProject.Station.PlateLogic.Plates
{
	[Token(Token = "0x2000056")]
	internal class MetalPhaseShiftPlate : PhaseShiftPlate
	{
		[Token(Token = "0x600023B")]
		[Address(RVA = "0xAFD5", Offset = "0xAFD5", VA = "0xAFD5")]
		public MetalPhaseShiftPlate(float plateLength, float plateThickness)
		{
		}

		[Token(Token = "0x600023C")]
		[Address(RVA = "0xB1AF", Offset = "0xB1AF", VA = "0xB1AF", Slot = "4")]
		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x600023D")]
		[Address(RVA = "0xAF4E", Offset = "0xAF4E", VA = "0xAF4E")]
		private double GetWavelength10(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x600023E")]
		[Address(RVA = "0xAF49", Offset = "0xAF49", VA = "0xAF49")]
		private double GetPolarizationCharacteristicInclinationAngle(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x600023F")]
		[Address(RVA = "0xAF4A", Offset = "0xAF4A", VA = "0xAF4A")]
		private double GetEllipticityCoefficient(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000240")]
		[Address(RVA = "0xAF4C", Offset = "0xAF4C", VA = "0xAF4C")]
		private double GetPhaseShift(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000241")]
		[Address(RVA = "0xAF4B", Offset = "0xAF4B", VA = "0xAF4B")]
		private double GetA(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000242")]
		[Address(RVA = "0xAF4F", Offset = "0xAF4F", VA = "0xAF4F")]
		private double GetWavelength01(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000243")]
		[Address(RVA = "0xAF4D", Offset = "0xAF4D", VA = "0xAF4D")]
		private Complex GetG(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000244")]
		[Address(RVA = "0xAF51", Offset = "0xAF51", VA = "0xAF51")]
		private Complex GetZIn(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000245")]
		[Address(RVA = "0xAF50", Offset = "0xAF50", VA = "0xAF50")]
		private double GetZ10(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000246")]
		[Address(RVA = "0xAF52", Offset = "0xAF52", VA = "0xAF52")]
		private double GetZ01(double variantWavelength)
		{
			return default;
		}
	}
}
