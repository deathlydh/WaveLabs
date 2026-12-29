
using WaveProject.PhysicsModels;

namespace WaveProject.Station.PlateLogic.Plates
{
	public abstract class PhaseShiftPlate
	{
		protected readonly float PlateLength;

		protected readonly float PlateThickness;

		protected const double INTERNAL_WAVEGUIDE_WIDTH = Lab3Math.WaveguideWidth;

		private const double _SPEED_OF_LIGHT = Lab3Math.SpeedOfLight;

		protected PhaseShiftPlate(float plateLength, float plateThickness)
		{
			PlateLength = plateLength;
			PlateThickness = plateThickness;
		}

		public double GetVariantWavelength(double frequency)
		{
			if (double.IsNaN(frequency) || double.IsInfinity(frequency) || frequency <= 0.0)
			{
				return 0.0;
			}

			return _SPEED_OF_LIGHT / frequency;
		}

		public abstract double GetReceiverSignalLevel(float angleInRadians, double variantWavelength);
	}
}
