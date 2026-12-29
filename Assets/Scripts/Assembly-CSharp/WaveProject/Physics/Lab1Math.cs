using System;

namespace WaveProject.PhysicsModels
{
	public enum Lab1SlotType
	{
		None = 0,
		Longitudinal = 1,
		Transverse = 2
	}

	public enum Lab1ProbeType
	{
		Pin = 0,
		Loop = 1
	}

	/// <summary>
	/// Pure stateless physical model for Lab 1 (rectangular waveguide, H10 wave)
	/// strictly following docs/MATH_MODELS.md.
	/// </summary>
	public static class Lab1Math
	{
		/// <summary>Speed of light in vacuum c, m/s.</summary>
		public const double SpeedOfLight = 3.0e8;

		/// <summary>Wide wall width of the rectangular waveguide a, m.</summary>
		public const double WaveguideWidthMeters = 0.023;

		/// <summary>Distance from short-circuit piston origin to near edge of longitudinal slot z_0прщ, m.</summary>
		public const double LongitudinalSlotBaseOffsetMeters = 0.062;

		/// <summary>Distance from short-circuit piston origin to transverse slot z_0попщ, m.</summary>
		public const double TransverseSlotBaseOffsetMeters = 0.421;

		/// <summary>Short-circuit piston travel range z_кз in [0, 0.070], m.</summary>
		public const double MinPistonOffsetMeters = 0.0;
		public const double MaxPistonOffsetMeters = 0.070;

		/// <summary>Longitudinal slot carriage travel range z_прщ in [0, 0.172], m.</summary>
		public const double MinLongitudinalCarriageOffsetMeters = 0.0;
		public const double MaxLongitudinalCarriageOffsetMeters = 0.172;

		/// <summary>Transverse slot carriage travel range x in [0, 0.023], m.</summary>
		public const double MinTransverseCarriageOffsetMeters = 0.0;
		public const double MaxTransverseCarriageOffsetMeters = 0.023;

		/// <summary>Startup random range for receiver zero-offset regulator n_ун in [0.04, 0.15].</summary>
		public const double MinZeroOffset = 0.04;
		public const double MaxZeroOffset = 0.15;

		public const double MHzToHzFactor = 1.0e6;
		public const double MillimetersToMetersFactor = 1.0e-3;

		/// <summary>Converts frequency from MHz to Hz.</summary>
		public static double MHzToHz(double frequencyMHz)
		{
			return frequencyMHz * MHzToHzFactor;
		}

		/// <summary>Converts linear coordinate from millimeters to meters.</summary>
		public static double MillimetersToMeters(double millimeters)
		{
			return millimeters * MillimetersToMetersFactor;
		}

		/// <summary>
		/// Computes probe-to-piston distance z for the longitudinal slot:
		/// z = z_кз + z_прщ + z_0прщ (all in meters).
		/// </summary>
		public static double CalculateLongitudinalZ(
			double pistonOffsetMeters,
			double longitudinalOffsetMeters,
			double baseOffsetMeters = LongitudinalSlotBaseOffsetMeters)
		{
			if (!IsFinite(pistonOffsetMeters) || !IsFinite(longitudinalOffsetMeters) || !IsFinite(baseOffsetMeters))
			{
				return 0.0;
			}

			double z = pistonOffsetMeters + longitudinalOffsetMeters + baseOffsetMeters;
			return IsFinite(z) ? z : 0.0;
		}

		/// <summary>
		/// Computes probe-to-piston distance z for the transverse slot:
		/// z = z_кз + z_0попщ (all in meters).
		/// </summary>
		public static double CalculateTransverseZ(
			double pistonOffsetMeters,
			double baseOffsetMeters = TransverseSlotBaseOffsetMeters)
		{
			if (!IsFinite(pistonOffsetMeters) || !IsFinite(baseOffsetMeters))
			{
				return 0.0;
			}

			double z = pistonOffsetMeters + baseOffsetMeters;
			return IsFinite(z) ? z : 0.0;
		}

		/// <summary>
		/// Computes probe-to-piston distance z (in meters) according to slot type.
		/// </summary>
		public static double CalculateDistanceToPiston(
			Lab1SlotType slotType,
			double pistonOffsetMeters,
			double longitudinalOffsetMeters = 0.0)
		{
			switch (slotType)
			{
				case Lab1SlotType.Longitudinal:
					return CalculateLongitudinalZ(pistonOffsetMeters, longitudinalOffsetMeters);
				case Lab1SlotType.Transverse:
					return CalculateTransverseZ(pistonOffsetMeters);
				default:
					return 0.0;
			}
		}

		/// <summary>
		/// H10 cutoff frequency f_c = c / (2a), Hz (~6.52174 GHz for a = 0.023 m).
		/// </summary>
		public static double CalculateCutoffFrequencyHz(
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			if (!IsFinitePositive(waveguideWidthMeters) || !IsFinitePositive(speedOfLight))
			{
				return 0.0;
			}

			double cutoff = speedOfLight / (2.0 * waveguideWidthMeters);
			return IsFinitePositive(cutoff) ? cutoff : 0.0;
		}

		/// <summary>
		/// Free-space wavelength lambda = c / f, m. Returns 0 for invalid or non-positive inputs.
		/// </summary>
		public static double CalculateFreeSpaceWavelength(
			double frequencyHz,
			double speedOfLight = SpeedOfLight)
		{
			if (!IsFinitePositive(frequencyHz) || !IsFinitePositive(speedOfLight))
			{
				return 0.0;
			}

			double lambda = speedOfLight / frequencyHz;
			return IsFinitePositive(lambda) ? lambda : 0.0;
		}

		/// <summary>
		/// Computes free-space wavelength lambda and H10 waveguide wavelength
		/// lambda_в^10 = lambda / sqrt(1 - (lambda / (2a))^2).
		/// Returns false (with waveguideWavelengthMeters = 0) if inputs are invalid or f &lt;= f_c.
		/// </summary>
		public static bool TryCalculateWaveguideWavelength(
			double frequencyHz,
			out double freeSpaceWavelengthMeters,
			out double waveguideWavelengthMeters,
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			freeSpaceWavelengthMeters = 0.0;
			waveguideWavelengthMeters = 0.0;

			if (!IsFinitePositive(frequencyHz) || !IsFinitePositive(speedOfLight))
			{
				return false;
			}

			double lambda = speedOfLight / frequencyHz;
			if (!IsFinitePositive(lambda))
			{
				return false;
			}

			freeSpaceWavelengthMeters = lambda;

			if (!IsFinitePositive(waveguideWidthMeters))
			{
				return false;
			}

			double ratio = lambda / (2.0 * waveguideWidthMeters);
			double radicand = 1.0 - ratio * ratio;
			if (!(radicand > 0.0))
			{
				return false;
			}

			double lambdaGuide = lambda / Math.Sqrt(radicand);
			if (!IsFinitePositive(lambdaGuide))
			{
				return false;
			}

			waveguideWavelengthMeters = lambdaGuide;
			return true;
		}

		/// <summary>
		/// H10 waveguide wavelength lambda_в^10 (m) from frequency in Hz.
		/// Returns 0 for invalid frequencies or at/below cutoff.
		/// </summary>
		public static double CalculateWaveguideWavelength(
			double frequencyHz,
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			return TryCalculateWaveguideWavelength(
				frequencyHz,
				out _,
				out double waveguideWavelengthMeters,
				waveguideWidthMeters,
				speedOfLight)
				? waveguideWavelengthMeters
				: 0.0;
		}

		/// <summary>
		/// H10 waveguide wavelength lambda_в^10 (m) from frequency in MHz.
		/// Returns 0 for invalid frequencies or at/below cutoff.
		/// </summary>
		public static double CalculateWaveguideWavelengthFromMHz(
			double frequencyMHz,
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			return CalculateWaveguideWavelength(MHzToHz(frequencyMHz), waveguideWidthMeters, speedOfLight);
		}

		/// <summary>
		/// Transverse spatial factor f_x(x):
		/// - Transverse + Pin:  |sin(pi * x / a)|
		/// - Transverse + Loop: |cos(pi * x / a)|
		/// - Longitudinal:      1
		/// - None:              0
		/// </summary>
		public static double CalculateFx(
			Lab1SlotType slotType,
			Lab1ProbeType probeType,
			double xMeters,
			double waveguideWidthMeters = WaveguideWidthMeters)
		{
			switch (slotType)
			{
				case Lab1SlotType.Longitudinal:
					return 1.0;

				case Lab1SlotType.Transverse:
				{
					if (!IsFinite(xMeters) || !IsFinitePositive(waveguideWidthMeters))
					{
						return 0.0;
					}

					double argument = Math.PI * xMeters / waveguideWidthMeters;
					if (!IsFinite(argument))
					{
						return 0.0;
					}

					return probeType == Lab1ProbeType.Loop
						? Math.Abs(Math.Cos(argument))
						: Math.Abs(Math.Sin(argument));
				}

				default:
					return 0.0;
			}
		}

		/// <summary>
		/// Longitudinal spatial factor f_z(z):
		/// - Longitudinal + Loop: |cos(2 * pi * z / lambda_в^10)|
		/// - All other active sections (Longitudinal+Pin, Transverse+Pin, Transverse+Loop):
		///   |sin(2 * pi * z / lambda_в^10)|
		/// - None: 0
		/// </summary>
		public static double CalculateFz(
			Lab1SlotType slotType,
			Lab1ProbeType probeType,
			double zMeters,
			double waveguideWavelengthMeters)
		{
			if ((slotType != Lab1SlotType.Longitudinal && slotType != Lab1SlotType.Transverse) ||
				!IsFinite(zMeters) ||
				!IsFinitePositive(waveguideWavelengthMeters))
			{
				return 0.0;
			}

			double argument = 2.0 * Math.PI * zMeters / waveguideWavelengthMeters;
			if (!IsFinite(argument))
			{
				return 0.0;
			}

			bool useCosine = slotType == Lab1SlotType.Longitudinal && probeType == Lab1ProbeType.Loop;
			return useCosine
				? Math.Abs(Math.Cos(argument))
				: Math.Abs(Math.Sin(argument));
		}

		/// <summary>
		/// Computes the squared amplitude term (n_г * f_x * f_z)^2 returned by Lab1Calculation.CalculateValue,
		/// along with the intermediate free-space and waveguide wavelengths (in meters).
		/// Returns 0 for invalid/non-propagating inputs or when no probe is inserted.
		/// </summary>
		public static double CalculateSquaredSignalTerm(
			double powerFactor,
			double frequencyMHz,
			Lab1SlotType slotType,
			Lab1ProbeType probeType,
			double xMeters,
			double zMeters,
			out double freeSpaceWavelengthMeters,
			out double waveguideWavelengthMeters,
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			double frequencyHz = MHzToHz(frequencyMHz);
			bool propagates = TryCalculateWaveguideWavelength(
				frequencyHz,
				out freeSpaceWavelengthMeters,
				out waveguideWavelengthMeters,
				waveguideWidthMeters,
				speedOfLight);

			if (!propagates ||
				(slotType != Lab1SlotType.Longitudinal && slotType != Lab1SlotType.Transverse) ||
				!IsFinite(powerFactor))
			{
				return 0.0;
			}

			double fx = CalculateFx(slotType, probeType, xMeters, waveguideWidthMeters);
			double fz = CalculateFz(slotType, probeType, zMeters, waveguideWavelengthMeters);
			double amplitude = powerFactor * fx * fz;
			double squared = amplitude * amplitude;

			return IsFinite(squared) ? squared : 0.0;
		}

		/// <summary>
		/// Computes the squared amplitude term (n_г * f_x * f_z)^2.
		/// </summary>
		public static double CalculateSquaredSignalTerm(
			double powerFactor,
			double frequencyMHz,
			Lab1SlotType slotType,
			Lab1ProbeType probeType,
			double xMeters,
			double zMeters,
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			return CalculateSquaredSignalTerm(
				powerFactor,
				frequencyMHz,
				slotType,
				probeType,
				xMeters,
				zMeters,
				out _,
				out _,
				waveguideWidthMeters,
				speedOfLight);
		}

		/// <summary>
		/// Full end-to-end receiver reading formula from docs/MATH_MODELS.md:
		/// U_s = p_п * ((n_г * f_x * f_z * p_г)^2 * (1 - p_ун) * n_п + n_ун) * 100.
		/// </summary>
		public static double CalculateReceiverSignalUs(
			bool receiverOn,
			bool generatorOn,
			bool zeroOffsetOn,
			double generatorPowerFactor,
			double receiverGain,
			double zeroOffset,
			double frequencyMHz,
			Lab1SlotType slotType,
			Lab1ProbeType probeType,
			double xMeters,
			double zMeters,
			double waveguideWidthMeters = WaveguideWidthMeters,
			double speedOfLight = SpeedOfLight)
		{
			if (!receiverOn)
			{
				return 0.0;
			}

			if (!IsFinite(zeroOffset) || !IsFinite(receiverGain))
			{
				return 0.0;
			}

			double squaredSignal = generatorOn
				? CalculateSquaredSignalTerm(
					generatorPowerFactor,
					frequencyMHz,
					slotType,
					probeType,
					xMeters,
					zMeters,
					waveguideWidthMeters,
					speedOfLight)
				: 0.0;

			double zeroGate = zeroOffsetOn ? 0.0 : 1.0;
			double us = (squaredSignal * zeroGate * receiverGain + zeroOffset) * 100.0;
			return IsFinite(us) ? us : 0.0;
		}

		private static bool IsFinite(double value)
		{
			return !double.IsNaN(value) && !double.IsInfinity(value);
		}

		private static bool IsFinitePositive(double value)
		{
			return value > 0.0 && !double.IsNaN(value) && !double.IsInfinity(value);
		}
	}
}
