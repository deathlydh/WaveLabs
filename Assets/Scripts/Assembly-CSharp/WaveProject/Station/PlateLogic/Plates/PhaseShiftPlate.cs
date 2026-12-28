
namespace WaveProject.Station.PlateLogic.Plates
{
	public abstract class PhaseShiftPlate
	{
		protected readonly float PlateLength;

		protected readonly float PlateThickness;

		protected const double INTERNAL_WAVEGUIDE_WIDTH = 0.023000000044703484;

		private const double _SPEED_OF_LIGHT = 300000000.0;

		protected PhaseShiftPlate(float plateLength, float plateThickness)
		{
		}

		public double GetVariantWavelength(double frequency)
		{
			return default;
		}

		public abstract double GetReceiverSignalLevel(float angleInRadians, double variantWavelength);
	}
}
