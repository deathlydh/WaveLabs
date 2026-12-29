using System;

namespace WaveProject.PhysicsModels
{
	/// <summary>
	/// Pure stateless mathematical model for Lab 2: circular waveguide (E01 and H11 modes).
	/// Implements the official equations from docs/MATH_MODELS.md (Section "ЛР №2").
	/// </summary>
	public static class Lab2Math
	{
		/// <summary>Speed of light in free space, c = 3 * 10^8 m/s.</summary>
		public const double SpeedOfLight = 3e8;

		/// <summary>Circular waveguide radius, a = 0.015 m.</summary>
		public const double DefaultWaveguideRadius = 0.015;

		/// <summary>Base distance from the short-circuit piston zero to the probe, z_ш = 0.12 m.</summary>
		public const double DefaultProbeOffset = 0.12;

		/// <summary>H11 suppression factor in the stepped transition, p_под = 0.5.</summary>
		public const double DefaultH11Suppression = 0.5;

		/// <summary>Cutoff wavelength multiplier for E01 mode in a circular waveguide: lambda_c^01 = 2.613 * a.</summary>
		public const double E01CutoffFactor = 2.613;

		/// <summary>Cutoff wavelength multiplier for H11 mode in a circular waveguide: lambda_c^11 = 3.413 * a.</summary>
		public const double H11CutoffFactor = 3.413;

		/// <summary>Minimum piston travel z_кз = 0.0 m.</summary>
		public const double MinPistonOffset = 0.0;

		/// <summary>Maximum piston travel z_кз = 0.070 m.</summary>
		public const double MaxPistonOffset = 0.070;

		/// <summary>Conversion factor from degrees to radians (pi / 180).</summary>
		public const double DegToRad = Math.PI / 180.0;

		/// <summary>Conversion factor from MHz to Hz (10^6).</summary>
		public const double MHzToHzFactor = 1e6;

		/// <summary>Converts frequency from MHz to Hz.</summary>
		public static double MHzToHz(double frequencyMHz)
		{
			return frequencyMHz * MHzToHzFactor;
		}

		/// <summary>Converts angle from degrees to radians.</summary>
		public static double DegreesToRadians(double degrees)
		{
			return degrees * DegToRad;
		}

		/// <summary>
		/// Computes free-space wavelength lambda = c / f in meters.
		/// Returns 0 for non-positive or non-finite inputs.
		/// </summary>
		public static double CalculateFreeSpaceWavelength(double frequencyHz, double waveSpeed = SpeedOfLight)
		{
			if (!IsPositiveFinite(frequencyHz) || !IsPositiveFinite(waveSpeed))
			{
				return 0.0;
			}

			double wavelength = waveSpeed / frequencyHz;
			return IsPositiveFinite(wavelength) ? wavelength : 0.0;
		}

		/// <summary>
		/// Computes total distance along the waveguide from probe to short-circuit piston: z = z_кз + z_ш (meters).
		/// </summary>
		public static double CalculateTotalDistanceZ(double pistonOffsetMeters, double probeOffsetMeters = DefaultProbeOffset)
		{
			if (!IsFinite(pistonOffsetMeters) || !IsFinite(probeOffsetMeters))
			{
				return 0.0;
			}

			double z = pistonOffsetMeters + probeOffsetMeters;
			return IsFinite(z) ? z : 0.0;
		}

		/// <summary>
		/// Computes E01 cutoff wavelength lambda_c^01 = 2.613 * a (meters).
		/// </summary>
		public static double CalculateE01CutoffWavelength(double waveguideRadiusMeters = DefaultWaveguideRadius)
		{
			return IsPositiveFinite(waveguideRadiusMeters) ? E01CutoffFactor * waveguideRadiusMeters : 0.0;
		}

		/// <summary>
		/// Computes H11 cutoff wavelength lambda_c^11 = 3.413 * a (meters).
		/// </summary>
		public static double CalculateH11CutoffWavelength(double waveguideRadiusMeters = DefaultWaveguideRadius)
		{
			return IsPositiveFinite(waveguideRadiusMeters) ? H11CutoffFactor * waveguideRadiusMeters : 0.0;
		}

		/// <summary>
		/// Computes E01 cutoff frequency f_c^01 = c / (2.613 * a) (Hz).
		/// </summary>
		public static double CalculateE01CutoffFrequencyHz(
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double waveSpeed = SpeedOfLight)
		{
			double cutoffWavelength = CalculateE01CutoffWavelength(waveguideRadiusMeters);
			if (!IsPositiveFinite(cutoffWavelength) || !IsPositiveFinite(waveSpeed))
			{
				return 0.0;
			}

			double cutoffFrequency = waveSpeed / cutoffWavelength;
			return IsPositiveFinite(cutoffFrequency) ? cutoffFrequency : 0.0;
		}

		/// <summary>
		/// Computes H11 cutoff frequency f_c^11 = c / (3.413 * a) (Hz).
		/// </summary>
		public static double CalculateH11CutoffFrequencyHz(
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double waveSpeed = SpeedOfLight)
		{
			double cutoffWavelength = CalculateH11CutoffWavelength(waveguideRadiusMeters);
			if (!IsPositiveFinite(cutoffWavelength) || !IsPositiveFinite(waveSpeed))
			{
				return 0.0;
			}

			double cutoffFrequency = waveSpeed / cutoffWavelength;
			return IsPositiveFinite(cutoffFrequency) ? cutoffFrequency : 0.0;
		}

		/// <summary>
		/// Computes the E01 waveguide wavelength:
		/// lambda_в^01 = lambda / sqrt(1 - (lambda / (2.613 * a))^2).
		/// Returns 0 when at or below cutoff (lambda >= 2.613 * a) or on invalid inputs (never NaN/Infinity).
		/// </summary>
		public static double CalculateWaveguideWavelengthE01(
			double frequencyHz,
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double waveSpeed = SpeedOfLight)
		{
			double freeSpaceWavelength = CalculateFreeSpaceWavelength(frequencyHz, waveSpeed);
			double cutoffWavelength = CalculateE01CutoffWavelength(waveguideRadiusMeters);
			return CalculateWaveguideWavelengthInternal(freeSpaceWavelength, cutoffWavelength);
		}

		/// <summary>
		/// Computes the H11 waveguide wavelength:
		/// lambda_в^11 = lambda / sqrt(1 - (lambda / (3.413 * a))^2).
		/// Returns 0 when at or below cutoff (lambda >= 3.413 * a) or on invalid inputs (never NaN/Infinity).
		/// </summary>
		public static double CalculateWaveguideWavelengthH11(
			double frequencyHz,
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double waveSpeed = SpeedOfLight)
		{
			double freeSpaceWavelength = CalculateFreeSpaceWavelength(frequencyHz, waveSpeed);
			double cutoffWavelength = CalculateH11CutoffWavelength(waveguideRadiusMeters);
			return CalculateWaveguideWavelengthInternal(freeSpaceWavelength, cutoffWavelength);
		}

		/// <summary>
		/// Computes the field factor f_field for smooth or stepped transition:
		/// - Smooth:  sin(|phi|) * sin(2 * pi * z / lambda_в^11)
		/// - Stepped: p_под * sin(|phi|) * sin(2 * pi * z / lambda_в^11) + 1 * sin(2 * pi * z / lambda_в^01)
		/// Any mode at or below its cutoff frequency contributes 0 (no NaN/Infinity).
		/// In the stepped transition, H11 still propagates when f_c^11 &lt; f &lt;= f_c^01 (e.g. 7500 MHz) while E01 contributes 0.
		/// </summary>
		public static double CalculateFieldFactor(
			double frequencyHz,
			double pistonOffsetMeters,
			double angleDegrees,
			bool isSmoothTransition,
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double probeOffsetMeters = DefaultProbeOffset,
			double h11Suppression = DefaultH11Suppression,
			double waveSpeed = SpeedOfLight)
		{
			if (!IsPositiveFinite(frequencyHz) ||
				!IsFinite(pistonOffsetMeters) ||
				!IsFinite(angleDegrees) ||
				!IsPositiveFinite(waveguideRadiusMeters) ||
				!IsFinite(probeOffsetMeters) ||
				!IsFinite(h11Suppression) ||
				!IsPositiveFinite(waveSpeed))
			{
				return 0.0;
			}

			double z = CalculateTotalDistanceZ(pistonOffsetMeters, probeOffsetMeters);
			double phiRad = DegreesToRadians(angleDegrees);
			if (!IsFinite(phiRad))
			{
				return 0.0;
			}

			double sinAbsPhi = Math.Sin(Math.Abs(phiRad));

			double lambdaH11 = CalculateWaveguideWavelengthH11(frequencyHz, waveguideRadiusMeters, waveSpeed);
			double h11Term = 0.0;
			if (lambdaH11 > 0.0)
			{
				double phaseH11 = 2.0 * Math.PI * z / lambdaH11;
				if (IsFinite(phaseH11))
				{
					h11Term = sinAbsPhi * Math.Sin(phaseH11);
				}
			}

			if (isSmoothTransition)
			{
				return IsFinite(h11Term) ? h11Term : 0.0;
			}

			double lambdaE01 = CalculateWaveguideWavelengthE01(frequencyHz, waveguideRadiusMeters, waveSpeed);
			double e01Term = 0.0;
			if (lambdaE01 > 0.0)
			{
				double phaseE01 = 2.0 * Math.PI * z / lambdaE01;
				if (IsFinite(phaseE01))
				{
					e01Term = Math.Sin(phaseE01);
				}
			}

			double result = h11Suppression * h11Term + e01Term;
			return IsFinite(result) ? result : 0.0;
		}

		/// <summary>
		/// Computes the squared amplitude term expected by Receiver from Calculator.CalculateValue:
		/// (n_г * |f_field|)^2.
		/// Accepts frequency in MHz (matching Generator/Receiver contract) and piston offset in meters.
		/// Never returns NaN or Infinity.
		/// </summary>
		public static double CalculateSquaredSignal(
			double powerFactor,
			double frequencyMHz,
			double pistonOffsetMeters,
			double angleDegrees,
			bool isSmoothTransition,
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double probeOffsetMeters = DefaultProbeOffset,
			double h11Suppression = DefaultH11Suppression,
			double waveSpeed = SpeedOfLight)
		{
			if (!IsFinite(powerFactor) || !IsPositiveFinite(frequencyMHz))
			{
				return 0.0;
			}

			double frequencyHz = MHzToHz(frequencyMHz);
			double fieldFactor = CalculateFieldFactor(
				frequencyHz,
				pistonOffsetMeters,
				angleDegrees,
				isSmoothTransition,
				waveguideRadiusMeters,
				probeOffsetMeters,
				h11Suppression,
				waveSpeed);

			double amplitude = powerFactor * Math.Abs(fieldFactor);
			double squared = amplitude * amplitude;
			return IsFinite(squared) ? squared : 0.0;
		}

		/// <summary>
		/// Computes the full end-to-end receiver signal level U_s per docs/MATH_MODELS.md:
		/// U_s = p_п * ((n_г * |f_field| * p_г)^2 * (1 - p_ун) * n_п + n_ун) * 100.
		/// </summary>
		/// <param name="frequencyHz">Generator frequency in Hz.</param>
		/// <param name="pistonOffsetMeters">Short-circuit piston offset z_кз in meters.</param>
		/// <param name="angleDegrees">Probe rotation angle phi in degrees.</param>
		/// <param name="isSmoothTransition">True for smooth transition, false for stepped transition.</param>
		/// <param name="generatorOn">Generator power switch p_г (false = 0, true = 1).</param>
		/// <param name="receiverOn">Receiver power switch p_п (false = 0, true = 1).</param>
		/// <param name="zeroSetOn">Zero-set switch p_ун (false = 0, true = 1).</param>
		/// <param name="generatorPowerFactor">Generator power factor n_г in [0, 2].</param>
		/// <param name="receiverGain">Receiver gain n_п in [0, 2].</param>
		/// <param name="zeroOffsetFraction">Zero-set control n_ун in [0, 1] (initial random range [0.04, 0.15]).</param>
		/// <param name="waveguideRadiusMeters">Waveguide radius a in meters.</param>
		/// <param name="probeOffsetMeters">Base probe offset z_ш in meters.</param>
		/// <param name="h11Suppression">H11 suppression factor p_под.</param>
		/// <param name="waveSpeed">Speed of light c in m/s.</param>
		public static double CalculateSignalLevel(
			double frequencyHz,
			double pistonOffsetMeters,
			double angleDegrees,
			bool isSmoothTransition,
			bool generatorOn,
			bool receiverOn,
			bool zeroSetOn,
			double generatorPowerFactor,
			double receiverGain,
			double zeroOffsetFraction,
			double waveguideRadiusMeters = DefaultWaveguideRadius,
			double probeOffsetMeters = DefaultProbeOffset,
			double h11Suppression = DefaultH11Suppression,
			double waveSpeed = SpeedOfLight)
		{
			if (!receiverOn ||
				!IsFinite(generatorPowerFactor) ||
				!IsFinite(receiverGain) ||
				!IsFinite(zeroOffsetFraction))
			{
				return 0.0;
			}

			double pG = generatorOn ? 1.0 : 0.0;
			double pUn = zeroSetOn ? 1.0 : 0.0;

			double fieldFactor = generatorOn
				? CalculateFieldFactor(
					frequencyHz,
					pistonOffsetMeters,
					angleDegrees,
					isSmoothTransition,
					waveguideRadiusMeters,
					probeOffsetMeters,
					h11Suppression,
					waveSpeed)
				: 0.0;

			double amplitude = generatorPowerFactor * Math.Abs(fieldFactor) * pG;
			double signalLevel = (amplitude * amplitude * (1.0 - pUn) * receiverGain + zeroOffsetFraction) * 100.0;
			return IsFinite(signalLevel) ? signalLevel : 0.0;
		}

		private static double CalculateWaveguideWavelengthInternal(double freeSpaceWavelength, double cutoffWavelength)
		{
			if (!IsPositiveFinite(freeSpaceWavelength) || !IsPositiveFinite(cutoffWavelength))
			{
				return 0.0;
			}

			double ratio = freeSpaceWavelength / cutoffWavelength;
			double radicand = 1.0 - ratio * ratio;
			if (!(radicand > 0.0))
			{
				return 0.0;
			}

			double waveguideWavelength = freeSpaceWavelength / Math.Sqrt(radicand);
			return IsPositiveFinite(waveguideWavelength) ? waveguideWavelength : 0.0;
		}

		private static bool IsFinite(double value)
		{
			return !double.IsNaN(value) && !double.IsInfinity(value);
		}

		private static bool IsPositiveFinite(double value)
		{
			return value > 0.0 && !double.IsInfinity(value);
		}
	}
}
