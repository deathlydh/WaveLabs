using System;

namespace WaveProject.PhysicsModels
{
	/// <summary>
	/// Pure stateless physical model for Lab 4 (Faraday effect in ferrite),
	/// strictly following docs/MATH_MODELS.md (Section "ЛР №4").
	/// </summary>
	public static class Lab4Math
	{
		public const double MinInitialPolarizationAngleDeg = 110.0;
		public const double MaxInitialPolarizationAngleDeg = 130.0;
		public const double DefaultInitialPolarizationAngleDeg = 120.0;

		public const double MinFerriteAttenuationDiffDb = 10.0;
		public const double MaxFerriteAttenuationDiffDb = 20.0;

		public const double MinZeroOffset = 0.04;
		public const double MaxZeroOffset = 0.15;

		public const double MinGeneratorAttenuationDb = 20.0;
		public const double MaxGeneratorAttenuationDb = 80.0;
		public const double ReferenceAttenuationDb = 40.0;

		public const double MinCurrentAmp = 0.0;
		public const double MaxCurrentAmp = 1.0;

		public const double MaxFaradayRotationDeg = 100.0;
		public const double CurrentHalfScaleAmp = 0.15;
		public const double CurrentExponent = 1.25;

		public const double DegToRad = Math.PI / 180.0;

		public static bool IsFinite(double value)
		{
			return !double.IsNaN(value) && !double.IsInfinity(value);
		}

		public static bool IsFinite(float value)
		{
			return !float.IsNaN(value) && !float.IsInfinity(value);
		}

		/// <summary>
		/// Maps a normalized sample u in [0, 1] to theta_init in [110, 130] degrees.
		/// </summary>
		public static double SampleInitialPolarizationAngleDeg(double normalizedSample)
		{
			double u = Clamp01(normalizedSample);
			return MinInitialPolarizationAngleDeg + u * (MaxInitialPolarizationAngleDeg - MinInitialPolarizationAngleDeg);
		}

		/// <summary>
		/// Samples theta_init uniformly in [110, 130] degrees using the provided System.Random.
		/// </summary>
		public static double SampleInitialPolarizationAngleDeg(Random random)
		{
			if (random == null)
			{
				throw new ArgumentNullException(nameof(random));
			}

			return SampleInitialPolarizationAngleDeg(random.NextDouble());
		}

		/// <summary>
		/// Maps a normalized sample u in [0, 1] to ferrite attenuation difference gamma in [10, 20] dB.
		/// </summary>
		public static double SampleFerriteAttenuationDiffDb(double normalizedSample)
		{
			double u = Clamp01(normalizedSample);
			return MinFerriteAttenuationDiffDb + u * (MaxFerriteAttenuationDiffDb - MinFerriteAttenuationDiffDb);
		}

		/// <summary>
		/// Samples ferrite attenuation difference gamma uniformly in [10, 20] dB using the provided System.Random.
		/// </summary>
		public static double SampleFerriteAttenuationDiffDb(Random random)
		{
			if (random == null)
			{
				throw new ArgumentNullException(nameof(random));
			}

			return SampleFerriteAttenuationDiffDb(random.NextDouble());
		}

		/// <summary>
		/// Computes polarization tilt angle in degrees:
		/// beta(I) = theta_init + 100 * (I / (0.15 + I))^1.25, with I clamped to I >= 0.
		/// </summary>
		public static double CalculatePolarizationAngleDeg(double initialPolarizationAngleDeg, double currentAmp)
		{
			if (!IsFinite(initialPolarizationAngleDeg))
			{
				return 0.0;
			}

			if (double.IsPositiveInfinity(currentAmp))
			{
				return initialPolarizationAngleDeg + MaxFaradayRotationDeg;
			}

			if (double.IsNaN(currentAmp) || currentAmp <= 0.0)
			{
				return initialPolarizationAngleDeg;
			}

			double normalizedCurrent = currentAmp / (CurrentHalfScaleAmp + currentAmp);
			double rotationDeg = MaxFaradayRotationDeg * Math.Pow(normalizedCurrent, CurrentExponent);
			double result = initialPolarizationAngleDeg + rotationDeg;
			return IsFinite(result) ? result : initialPolarizationAngleDeg;
		}

		/// <summary>
		/// Computes generator output amplitude from attenuation n_g in dB:
		/// U_g = 10^((40 - n_g) / 20).
		/// </summary>
		public static double CalculateGeneratorAmplitude(double generatorAttenuationDb)
		{
			if (!IsFinite(generatorAttenuationDb))
			{
				return 0.0;
			}

			double amplitude = Math.Pow(10.0, (ReferenceAttenuationDb - generatorAttenuationDb) / 20.0);
			return IsFinite(amplitude) ? amplitude : 0.0;
		}

		/// <summary>
		/// Computes ferrite forward/reverse attenuation ratio factor from gamma in dB:
		/// L_phi = 10^(gamma / 20).
		/// </summary>
		public static double CalculateFerriteAttenuationFactor(double ferriteAttenuationDiffDb)
		{
			if (!IsFinite(ferriteAttenuationDiffDb))
			{
				return 0.0;
			}

			double factor = Math.Pow(10.0, ferriteAttenuationDiffDb / 20.0);
			return IsFinite(factor) ? factor : 0.0;
		}

		/// <summary>
		/// Computes |cos(theta - beta)| with both angles specified in degrees.
		/// </summary>
		public static double CalculatePolarizationFactor(double hornAngleDeg, double polarizationAngleDeg)
		{
			if (!IsFinite(hornAngleDeg) || !IsFinite(polarizationAngleDeg))
			{
				return 0.0;
			}

			double angleRad = (hornAngleDeg - polarizationAngleDeg) * DegToRad;
			double factor = Math.Abs(Math.Cos(angleRad));
			return IsFinite(factor) ? factor : 0.0;
		}

		/// <summary>
		/// Computes the squared amplitude term returned by Lab4Calculation.CalculateValue:
		/// Forward:  (U_g * |cos(theta - beta)|)^2
		/// Reversed: (L_phi * U_g * |cos(theta - beta)|)^2
		/// </summary>
		public static double CalculateSignalSquared(
			double generatorAttenuationDb,
			double hornAngleDeg,
			double polarizationAngleDeg,
			double ferriteAttenuationDiffDb,
			bool reversed)
		{
			if (!IsFinite(generatorAttenuationDb) || !IsFinite(hornAngleDeg) || !IsFinite(polarizationAngleDeg))
			{
				return 0.0;
			}

			if (reversed && !IsFinite(ferriteAttenuationDiffDb))
			{
				return 0.0;
			}

			double amplitude = CalculateGeneratorAmplitude(generatorAttenuationDb)
				* CalculatePolarizationFactor(hornAngleDeg, polarizationAngleDeg);

			if (reversed)
			{
				amplitude *= CalculateFerriteAttenuationFactor(ferriteAttenuationDiffDb);
			}

			double squared = amplitude * amplitude;
			return IsFinite(squared) ? squared : 0.0;
		}

		/// <summary>
		/// Computes the squared amplitude term directly from theta_init (deg) and magnetizing current I (A).
		/// </summary>
		public static double CalculateSignalSquaredFromCurrent(
			double generatorAttenuationDb,
			double hornAngleDeg,
			double initialPolarizationAngleDeg,
			double currentAmp,
			double ferriteAttenuationDiffDb,
			bool reversed)
		{
			double polarizationAngleDeg = CalculatePolarizationAngleDeg(initialPolarizationAngleDeg, currentAmp);
			return CalculateSignalSquared(
				generatorAttenuationDb,
				hornAngleDeg,
				polarizationAngleDeg,
				ferriteAttenuationDiffDb,
				reversed);
		}

		/// <summary>
		/// Computes the full unclamped receiver reading U_s per docs/MATH_MODELS.md:
		/// U_s = p_p * (signalSquared * p_g * (1 - p_un) * (n_p / n_x) + n_un) * 100.
		/// </summary>
		public static double CalculateReceiverReading(
			double generatorAttenuationDb,
			double hornAngleDeg,
			double polarizationAngleDeg,
			double ferriteAttenuationDiffDb,
			bool reversed,
			bool generatorPowerOn,
			bool receiverPowerOn,
			bool zeroSetOn,
			double receiverGain,
			double scaleMultiplier,
			double zeroOffset)
		{
			if (!receiverPowerOn)
			{
				return 0.0;
			}

			double safeZeroOffset = IsFinite(zeroOffset) ? zeroOffset : 0.0;
			double signalPart = 0.0;

			if (generatorPowerOn && !zeroSetOn &&
				IsFinite(receiverGain) && IsFinite(scaleMultiplier) && scaleMultiplier > 0.0)
			{
				double signalSquared = CalculateSignalSquared(
					generatorAttenuationDb,
					hornAngleDeg,
					polarizationAngleDeg,
					ferriteAttenuationDiffDb,
					reversed);

				signalPart = signalSquared * (receiverGain / scaleMultiplier);
			}

			double reading = (signalPart + safeZeroOffset) * 100.0;
			return IsFinite(reading) ? reading : 0.0;
		}

		/// <summary>
		/// Computes the full unclamped receiver reading U_s directly from theta_init (deg) and current I (A).
		/// </summary>
		public static double CalculateReceiverReadingFromCurrent(
			double generatorAttenuationDb,
			double hornAngleDeg,
			double initialPolarizationAngleDeg,
			double currentAmp,
			double ferriteAttenuationDiffDb,
			bool reversed,
			bool generatorPowerOn,
			bool receiverPowerOn,
			bool zeroSetOn,
			double receiverGain,
			double scaleMultiplier,
			double zeroOffset)
		{
			double polarizationAngleDeg = CalculatePolarizationAngleDeg(initialPolarizationAngleDeg, currentAmp);
			return CalculateReceiverReading(
				generatorAttenuationDb,
				hornAngleDeg,
				polarizationAngleDeg,
				ferriteAttenuationDiffDb,
				reversed,
				generatorPowerOn,
				receiverPowerOn,
				zeroSetOn,
				receiverGain,
				scaleMultiplier,
				zeroOffset);
		}

		private static double Clamp01(double value)
		{
			if (!IsFinite(value) || value <= 0.0)
			{
				return 0.0;
			}

			return value >= 1.0 ? 1.0 : value;
		}
	}
}
