using Il2CppDummyDll;

namespace WaveProject.Station.PlateLogic.Plates
{
	[Token(Token = "0x2000057")]
	public abstract class PhaseShiftPlate
	{
		[Token(Token = "0x40001F1")]
		[FieldOffset(Offset = "0x8")]
		protected readonly float PlateLength;

		[Token(Token = "0x40001F2")]
		[FieldOffset(Offset = "0xC")]
		protected readonly float PlateThickness;

		[Token(Token = "0x40001F3")]
		protected const double INTERNAL_WAVEGUIDE_WIDTH = 0.023000000044703484;

		[Token(Token = "0x40001F4")]
		private const double _SPEED_OF_LIGHT = 300000000.0;

		[Token(Token = "0x6000247")]
		[Address(RVA = "0xB1B0", Offset = "0xB1B0", VA = "0xB1B0")]
		protected PhaseShiftPlate(float plateLength, float plateThickness)
		{
		}

		[Token(Token = "0x6000248")]
		[Address(RVA = "0xAFD2", Offset = "0xAFD2", VA = "0xAFD2")]
		public double GetVariantWavelength(double frequency)
		{
			return default;
		}

		[Token(Token = "0x6000249")]
		public abstract double GetReceiverSignalLevel(float angleInRadians, double variantWavelength);
	}
}
