using System.Numerics;

namespace WaveProject.Station.PlateLogic.Plates
{
	internal class DielectricPhaseShiftPlate : PhaseShiftPlate
	{
		private readonly double _resistance;

		public DielectricPhaseShiftPlate(float plateLength, float plateThickness, double resistance)
			: base(plateLength, plateThickness)
		{
		}

		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			return default;
		}

		private double GetWavelength01(double variantWavelength)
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

		private double GetPhaseShift(double plateLength, double wavelength10, double wavelength01)
		{
			return default;
		}

		private double GetA(double variantWavelength, double plateLength, double plateThickness)
		{
			return default;
		}

		private Complex GetG(double variantWavelength, double plateLength, double plateThickness)
		{
			return default;
		}

		private Complex GetZIn(double variantWavelength, double plateLength, double plateThickness)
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
