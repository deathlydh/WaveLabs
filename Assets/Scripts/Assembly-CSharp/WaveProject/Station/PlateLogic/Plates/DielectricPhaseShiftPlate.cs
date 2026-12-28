using System.Numerics;
using Il2CppDummyDll;

namespace WaveProject.Station.PlateLogic.Plates
{
	[Token(Token = "0x2000054")]
	internal class DielectricPhaseShiftPlate : PhaseShiftPlate
	{
		[Token(Token = "0x40001F0")]
		[FieldOffset(Offset = "0x10")]
		private readonly double _resistance;

		[Token(Token = "0x600022D")]
		[Address(RVA = "0xAFD6", Offset = "0xAFD6", VA = "0xAFD6")]
		public DielectricPhaseShiftPlate(float plateLength, float plateThickness, double resistance)
		{
		}

		[Token(Token = "0x600022E")]
		[Address(RVA = "0xB1AC", Offset = "0xB1AC", VA = "0xB1AC", Slot = "4")]
		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x600022F")]
		[Address(RVA = "0xAF3D", Offset = "0xAF3D", VA = "0xAF3D")]
		private double GetWavelength01(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000230")]
		[Address(RVA = "0xAF3C", Offset = "0xAF3C", VA = "0xAF3C")]
		private double GetWavelength10(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000231")]
		[Address(RVA = "0xAF39", Offset = "0xAF39", VA = "0xAF39")]
		private double GetPolarizationCharacteristicInclinationAngle(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000232")]
		[Address(RVA = "0xAF3A", Offset = "0xAF3A", VA = "0xAF3A")]
		private double GetEllipticityCoefficient(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000233")]
		[Address(RVA = "0xB1AD", Offset = "0xB1AD", VA = "0xB1AD")]
		private double GetPhaseShift(double plateLength, double wavelength10, double wavelength01)
		{
			return default;
		}

		[Token(Token = "0x6000234")]
		[Address(RVA = "0xAF3B", Offset = "0xAF3B", VA = "0xAF3B")]
		private double GetA(double variantWavelength, double plateLength, double plateThickness)
		{
			return default;
		}

		[Token(Token = "0x6000235")]
		[Address(RVA = "0xAF3E", Offset = "0xAF3E", VA = "0xAF3E")]
		private Complex GetG(double variantWavelength, double plateLength, double plateThickness)
		{
			return default;
		}

		[Token(Token = "0x6000236")]
		[Address(RVA = "0xAF41", Offset = "0xAF41", VA = "0xAF41")]
		private Complex GetZIn(double variantWavelength, double plateLength, double plateThickness)
		{
			return default;
		}

		[Token(Token = "0x6000237")]
		[Address(RVA = "0xAF46", Offset = "0xAF46", VA = "0xAF46")]
		private double GetZ10(double variantWavelength)
		{
			return default;
		}

		[Token(Token = "0x6000238")]
		[Address(RVA = "0xAF40", Offset = "0xAF40", VA = "0xAF40")]
		private double GetZ01(double variantWavelength)
		{
			return default;
		}
	}
}
