using System.Numerics;

namespace WaveProject.Station.PlateLogic.Plates
{
	internal class MetalPhaseShiftPlate : PhaseShiftPlate
	{
		public MetalPhaseShiftPlate(float plateLength, float plateThickness)
			: base(plateLength, plateThickness)
		{
		}

		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			return default;
		}

		private double GetWavelength10(double variantWavelength)
		{
			return default;
		}

		private double GetPolarizationCharacteristicInclinationAngle(double variantWavelength)
		{
			return default;
		}

		private double GetEllipticityCoefficient(double variantWavelength)
		{
			return default;
		}

		private double GetPhaseShift(double variantWavelength)
		{
			return default;
		}

		private double GetA(double variantWavelength)
		{
			return default;
		}

		private double GetWavelength01(double variantWavelength)
		{
			return default;
		}

		private Complex GetG(double variantWavelength)
		{
			return default;
		}

		private Complex GetZIn(double variantWavelength)
		{
			return default;
		}

		private double GetZ10(double variantWavelength)
		{
			return default;
		}

		private double GetZ01(double variantWavelength)
		{
			return default;
		}
	}
}
