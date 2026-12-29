using System;
using System.Numerics;
using WaveProject.PhysicsModels;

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
			if (float.IsNaN(PlateLength) || float.IsInfinity(PlateLength)
				|| float.IsNaN(PlateThickness) || float.IsInfinity(PlateThickness)
				|| GetWavelength10(variantWavelength) <= 0.0
				|| PlateLength < 0f
				|| PlateThickness < 0f
				|| PlateThickness >= INTERNAL_WAVEGUIDE_WIDTH)
			{
				return 0.0;
			}

			double beta = GetPolarizationCharacteristicInclinationAngle(variantWavelength);
			double r = GetEllipticityCoefficient(variantWavelength);
			return Lab3Math.ComputePolarizationSignalFactorSquared(angleInRadians, beta, r);
		}

		private double GetWavelength10(double variantWavelength)
		{
			return Lab3Math.ComputeMetalWavelength10(variantWavelength, INTERNAL_WAVEGUIDE_WIDTH);
		}

		private double GetPolarizationCharacteristicInclinationAngle(double variantWavelength)
		{
			double a = GetA(variantWavelength);
			double psi = GetPhaseShift(variantWavelength);
			return Lab3Math.ComputeInclinationAngle(a, psi);
		}

		private double GetEllipticityCoefficient(double variantWavelength)
		{
			double a = GetA(variantWavelength);
			double psi = GetPhaseShift(variantWavelength);
			return Lab3Math.ComputeEllipticityCoefficient(a, psi);
		}

		private double GetPhaseShift(double variantWavelength)
		{
			double wavelength10 = GetWavelength10(variantWavelength);
			double wavelength01 = GetWavelength01(variantWavelength);
			return Lab3Math.ComputePhaseShift(PlateLength, wavelength10, wavelength01);
		}

		private double GetA(double variantWavelength)
		{
			return Lab3Math.ComputeTransmissionAmplitude(GetG(variantWavelength));
		}

		private double GetWavelength01(double variantWavelength)
		{
			return Lab3Math.ComputeMetalWavelength01(variantWavelength, PlateThickness, INTERNAL_WAVEGUIDE_WIDTH);
		}

		private Complex GetG(double variantWavelength)
		{
			double z10 = GetZ10(variantWavelength);
			Complex zIn = GetZIn(variantWavelength);
			if (z10 <= 0.0 || zIn == Complex.Zero)
			{
				return Complex.One;
			}

			return Lab3Math.ComputeReflectionCoefficient(z10, zIn);
		}

		private Complex GetZIn(double variantWavelength)
		{
			if (float.IsNaN(PlateLength) || float.IsInfinity(PlateLength) || PlateLength < 0f)
			{
				return Complex.Zero;
			}

			double z10 = GetZ10(variantWavelength);
			double z01 = GetZ01(variantWavelength);
			double wavelength01 = GetWavelength01(variantWavelength);
			if (z10 <= 0.0 || z01 <= 0.0 || wavelength01 <= 0.0)
			{
				return Complex.Zero;
			}

			double phase = 2.0 * Math.PI * PlateLength / wavelength01;
			return Lab3Math.ComputeInputImpedance(z01, z10, phase);
		}

		private double GetZ10(double variantWavelength)
		{
			return Lab3Math.ComputeMetalZ10(variantWavelength, INTERNAL_WAVEGUIDE_WIDTH);
		}

		private double GetZ01(double variantWavelength)
		{
			return Lab3Math.ComputeMetalZ01(variantWavelength, PlateThickness, INTERNAL_WAVEGUIDE_WIDTH);
		}
	}
}
