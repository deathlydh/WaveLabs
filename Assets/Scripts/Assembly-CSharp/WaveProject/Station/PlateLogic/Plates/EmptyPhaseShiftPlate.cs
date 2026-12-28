using Il2CppDummyDll;

namespace WaveProject.Station.PlateLogic.Plates
{
	[Token(Token = "0x2000055")]
	internal class EmptyPhaseShiftPlate : PhaseShiftPlate
	{
		[Token(Token = "0x6000239")]
		[Address(RVA = "0xAFD0", Offset = "0xAFD0", VA = "0xAFD0")]
		public EmptyPhaseShiftPlate(float plateLength, float plateThickness)
		{
		}

		[Token(Token = "0x600023A")]
		[Address(RVA = "0xB1AE", Offset = "0xB1AE", VA = "0xB1AE", Slot = "4")]
		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			return default;
		}
	}
}
