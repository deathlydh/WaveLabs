using System;
using System.Numerics;
using WaveProject.PhysicsModels;

namespace WaveProject.Station.PlateLogic.Plates
{
	internal class DielectricPhaseShiftPlate : PhaseShiftPlate
	{
		private readonly double _resistance;

		public DielectricPhaseShiftPlate(float plateLength, float plateThickness, double resistance)
			: base(plateLength, plateThickness)
		{
			_resistance = resistance;
		}

		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			if (float.IsNaN(PlateLength) || float.IsInfinity(PlateLength)
				|| float.IsNaN(PlateThickness) || float.IsInfinity(PlateThickness)
				|| double.IsNaN(_resistance) || double.IsInfinity(_resistance)
				|| PlateLength < 0f
				|| PlateThickness < 0f)
			{
				return 0.0;
			}

			double wavelength01 = GetWavelength01(variantWavelength);
			double wavelength10 = GetWavelength10(variantWavelength);
			if (wavelength01 <= 0.0 || wavelength10 <= 0.0)
			{
				return 0.0;
			}

			double beta = GetPolarizationCharacteristicInclinationAngle(variantWavelength);
			double r = GetEllipticityCoefficient(variantWavelength);
			return Lab3Math.ComputePolarizationSignalFactorSquared(angleInRadians, beta, r);
		}

		private double GetWavelength01(double variantWavelength)
		{
			return Lab3Math.ComputeDielectricWavelength01(variantWavelength, INTERNAL_WAVEGUIDE_WIDTH);
		}

		private double GetWavelength10(double variantWavelength)
		{
			return Lab3Math.ComputeDielectricWavelength10(
				variantWavelength, PlateThickness, _resistance, INTERNAL_WAVEGUIDE_WIDTH);
		}

		private double GetPolarizationCharacteristicInclinationAngle(double variantWavelength)
		{
			double a = GetA(variantWavelength, PlateLength, PlateThickness);
			double psi = GetPhaseShift(PlateLength, GetWavelength10(variantWavelength), GetWavelength01(variantWavelength));
			return Lab3Math.ComputeInclinationAngle(a, psi);
		}

		private double GetEllipticityCoefficient(double variantWavelength)
		{
			double a = GetA(variantWavelength, PlateLength, PlateThickness);
			double psi = GetPhaseShift(PlateLength, GetWavelength10(variantWavelength), GetWavelength01(variantWavelength));
			return Lab3Math.ComputeEllipticityCoefficient(a, psi);
		}

		private double GetPhaseShift(double plateLength, double wavelength10, double wavelength01)
		{
			return Lab3Math.ComputePhaseShift(plateLength, wavelength10, wavelength01);
		}

		private double GetA(double variantWavelength, double plateLength, double plateThickness)
		{
			return Lab3Math.ComputeTransmissionAmplitude(GetG(variantWavelength, plateLength, plateThickness));
		}

		private Complex GetG(double variantWavelength, double plateLength, double plateThickness)
		{
			double z01 = GetZ01(variantWavelength);
			Complex zIn = GetZIn(variantWavelength, plateLength, plateThickness);
			if (z01 <= 0.0 || zIn == Complex.Zero)
			{
				return Complex.One;
			}

			return Lab3Math.ComputeReflectionCoefficient(z01, zIn);
		}

		private Complex GetZIn(double variantWavelength, double plateLength, double plateThickness)
		{
			if (double.IsNaN(plateLength) || double.IsInfinity(plateLength) || plateLength < 0.0
				|| double.IsNaN(plateThickness) || double.IsInfinity(plateThickness) || plateThickness < 0.0)
			{
				return Complex.Zero;
			}

			double z01 = GetZ01(variantWavelength);
			double z10 = plateThickness == PlateThickness
				? GetZ10(variantWavelength)
				: Lab3Math.ComputeDielectricZ10(variantWavelength, plateThickness, _resistance, INTERNAL_WAVEGUIDE_WIDTH);
			double wavelength10 = plateThickness == PlateThickness
				? GetWavelength10(variantWavelength)
				: Lab3Math.ComputeDielectricWavelength10(variantWavelength, plateThickness, _resistance, INTERNAL_WAVEGUIDE_WIDTH);
			if (z01 <= 0.0 || z10 <= 0.0 || wavelength10 <= 0.0)
			{
				return Complex.Zero;
			}

			double phase = 2.0 * Math.PI * plateLength / wavelength10;
			return Lab3Math.ComputeInputImpedance(z10, z01, phase);
		}

		private double GetZ10(double variantWavelength)
		{
			return Lab3Math.ComputeDielectricZ10(
				variantWavelength, PlateThickness, _resistance, INTERNAL_WAVEGUIDE_WIDTH);
		}

		private double GetZ01(double variantWavelength)
		{
			return Lab3Math.ComputeDielectricZ01(variantWavelength, INTERNAL_WAVEGUIDE_WIDTH);
		}
	}
}
