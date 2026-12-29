using System;
using System.Numerics;

namespace WaveProject.PhysicsModels
{
	/// <summary>
	/// Pure stateless physical calculations for Lab 3:
	/// wave polarization in a square waveguide with phase-shift plates
	/// (metal, dielectric, and empty section), strictly following docs/MATH_MODELS.md.
	/// </summary>
	public static class Lab3Math
	{
		/// <summary>Speed of light in vacuum, m/s (c = 3 * 10^8 m/s).</summary>
		public const double SpeedOfLight = 300000000.0;

		/// <summary>Square waveguide inner side length, m (a = 0.023 m).</summary>
		public const double WaveguideWidth = 0.023;

		/// <summary>Intrinsic impedance of free space, Ohm (120 * pi).</summary>
		public const double FreeSpaceImpedance = 120.0 * Math.PI;

		/// <summary>
		/// Polarization inclination angle beta (in radians) for an empty waveguide section.
		/// Verified against EmptyPhaseShiftPlate in game.wasm (Utils.DegreeToRadians(0f) = 0 rad)
		/// and Lab3.unity horn geometry (narrow wall / E-field vertical upward at theta = 0 deg).
		/// Matches the l -&gt; 0 (A = 1, psi = 0) limit of ComputeInclinationAngle(1, 0) = 0 rad.
		/// </summary>
		public const double EmptyPlateInclinationAngleRadians = 0.0;

		/// <summary>
		/// Full intermediate and polarization parameters for a phase-shift plate calculation.
		/// </summary>
		public readonly struct PolarizationResult
		{
			public readonly bool IsPropagating;
			public readonly double Wavelength10;
			public readonly double Wavelength01;
			public readonly double Z10;
			public readonly double Z01;
			public readonly Complex ZIn;
			public readonly Complex ReflectionG;
			public readonly double AmplitudeA;
			public readonly double PhaseShiftPsi;
			public readonly double InclinationAngleBeta;
			public readonly double EllipticityR;

			public PolarizationResult(
				bool isPropagating,
				double wavelength10,
				double wavelength01,
				double z10,
				double z01,
				Complex zIn,
				Complex reflectionG,
				double amplitudeA,
				double phaseShiftPsi,
				double inclinationAngleBeta,
				double ellipticityR)
			{
				IsPropagating = isPropagating;
				Wavelength10 = wavelength10;
				Wavelength01 = wavelength01;
				Z10 = z10;
				Z01 = z01;
				ZIn = zIn;
				ReflectionG = reflectionG;
				AmplitudeA = amplitudeA;
				PhaseShiftPsi = phaseShiftPsi;
				InclinationAngleBeta = inclinationAngleBeta;
				EllipticityR = ellipticityR;
			}
		}

		public static double MHzToHz(double frequencyMHz)
		{
			return frequencyMHz * 1000000.0;
		}

		public static double MillimetersToMeters(double millimeters)
		{
			return millimeters * 0.001;
		}

		public static double DegreesToRadians(double degrees)
		{
			return degrees * (Math.PI / 180.0);
		}

		public static double RadiansToDegrees(double radians)
		{
			return radians * (180.0 / Math.PI);
		}

		/// <summary>
		/// Free-space wavelength lambda = c / f (f in Hz). Returns 0 for non-positive or non-finite f.
		/// </summary>
		public static double ComputeFreeSpaceWavelength(double frequencyHz)
		{
			if (!IsFinite(frequencyHz) || frequencyHz <= 0.0)
			{
				return 0.0;
			}

			return SpeedOfLight / frequencyHz;
		}

		/// <summary>
		/// Free-space wavelength lambda = c / f where frequency is given in MHz.
		/// </summary>
		public static double ComputeFreeSpaceWavelengthFromMHz(double frequencyMHz)
		{
			return ComputeFreeSpaceWavelength(MHzToHz(frequencyMHz));
		}

		/// <summary>
		/// Waveguide wavelength lambda_g = lambda / sqrt(1 - (lambda / (2 * w))^2).
		/// Returns 0 when below cutoff (radicand &lt;= 0) or for invalid inputs.
		/// </summary>
		public static double ComputeWaveguideWavelength(double wavelengthMeters, double widthMeters)
		{
			if (!TryComputePropagationRadical(wavelengthMeters, widthMeters, out double radical))
			{
				return 0.0;
			}

			return wavelengthMeters / radical;
		}

		/// <summary>
		/// TE mode wave impedance Z_H = 120 * pi / sqrt(1 - (lambda / (2 * w))^2).
		/// Returns 0 when below cutoff (radicand &lt;= 0) or for invalid inputs.
		/// </summary>
		public static double ComputeWaveImpedance(double wavelengthMeters, double widthMeters)
		{
			if (!TryComputePropagationRadical(wavelengthMeters, widthMeters, out double radical))
			{
				return 0.0;
			}

			return FreeSpaceImpedance / radical;
		}

		/// <summary>
		/// Complex input impedance of a lossless transmission-line section of characteristic
		/// impedance Z_line, electrical length phi (rad), terminated by Z_load:
		/// Z_in = Z_line * (Z_load * cos(phi) + j * Z_line * sin(phi)) / (Z_line * cos(phi) + j * Z_load * sin(phi)).
		/// Algebraically identical to the tan(phi) form, without singularity at phi = pi/2 + k*pi.
		/// </summary>
		public static Complex ComputeInputImpedance(double lineImpedance, double loadImpedance, double phaseRadians)
		{
			if (!IsFinite(lineImpedance) || !IsFinite(loadImpedance) || !IsFinite(phaseRadians)
				|| lineImpedance <= 0.0 || loadImpedance <= 0.0)
			{
				return Complex.Zero;
			}

			double cosPhi = Math.Cos(phaseRadians);
			double sinPhi = Math.Sin(phaseRadians);
			Complex numerator = new Complex(loadImpedance * cosPhi, lineImpedance * sinPhi);
			Complex denominator = new Complex(lineImpedance * cosPhi, loadImpedance * sinPhi);
			return lineImpedance * (numerator / denominator);
		}

		/// <summary>
		/// Complex reflection coefficient G = (Z_ref - Z_in) / (Z_ref + Z_in).
		/// </summary>
		public static Complex ComputeReflectionCoefficient(double referenceImpedance, Complex inputImpedance)
		{
			if (!IsFinite(referenceImpedance) || !IsFinite(inputImpedance) || referenceImpedance <= 0.0)
			{
				return Complex.One;
			}

			Complex denominator = referenceImpedance + inputImpedance;
			if (denominator == Complex.Zero)
			{
				return Complex.One;
			}

			return (referenceImpedance - inputImpedance) / denominator;
		}

		/// <summary>
		/// Transmission amplitude factor A = sqrt(max(0, 1 - |G|^2)) in [0, 1].
		/// </summary>
		public static double ComputeTransmissionAmplitude(Complex reflectionCoefficient)
		{
			if (!IsFinite(reflectionCoefficient))
			{
				return 0.0;
			}

			double absG = Complex.Abs(reflectionCoefficient);
			double radicand = 1.0 - absG * absG;
			return radicand > 0.0 ? Math.Sqrt(radicand) : 0.0;
		}

		/// <summary>
		/// Phase difference psi = (2*pi / lambda_10) * l - (2*pi / lambda_01) * l.
		/// </summary>
		public static double ComputePhaseShift(double plateLengthMeters, double wavelength10, double wavelength01)
		{
			if (!IsFinite(plateLengthMeters) || !IsFinite(wavelength10) || !IsFinite(wavelength01)
				|| plateLengthMeters <= 0.0 || wavelength10 <= 0.0 || wavelength01 <= 0.0)
			{
				return 0.0;
			}

			return (2.0 * Math.PI / wavelength10 - 2.0 * Math.PI / wavelength01) * plateLengthMeters;
		}

		#region Metal Plate

		public static double ComputeMetalWavelength10(double wavelengthMeters, double waveguideWidthMeters = WaveguideWidth)
		{
			return ComputeWaveguideWavelength(wavelengthMeters, waveguideWidthMeters);
		}

		public static double ComputeMetalWavelength01(
			double wavelengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			if (!IsFinite(plateThicknessMeters) || !IsFinite(waveguideWidthMeters)
				|| plateThicknessMeters < 0.0 || plateThicknessMeters >= waveguideWidthMeters)
			{
				return 0.0;
			}

			return ComputeWaveguideWavelength(wavelengthMeters, waveguideWidthMeters - plateThicknessMeters);
		}

		public static double ComputeMetalZ10(double wavelengthMeters, double waveguideWidthMeters = WaveguideWidth)
		{
			return ComputeWaveImpedance(wavelengthMeters, waveguideWidthMeters);
		}

		public static double ComputeMetalZ01(
			double wavelengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			if (!IsFinite(plateThicknessMeters) || !IsFinite(waveguideWidthMeters)
				|| plateThicknessMeters < 0.0 || plateThicknessMeters >= waveguideWidthMeters)
			{
				return 0.0;
			}

			return ComputeWaveImpedance(wavelengthMeters, waveguideWidthMeters - plateThicknessMeters);
		}

		public static Complex ComputeMetalZIn(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			if (!IsFinite(plateLengthMeters) || plateLengthMeters < 0.0)
			{
				return Complex.Zero;
			}

			double z10 = ComputeMetalZ10(wavelengthMeters, waveguideWidthMeters);
			double z01 = ComputeMetalZ01(wavelengthMeters, plateThicknessMeters, waveguideWidthMeters);
			double lambda01 = ComputeMetalWavelength01(wavelengthMeters, plateThicknessMeters, waveguideWidthMeters);
			if (z10 <= 0.0 || z01 <= 0.0 || lambda01 <= 0.0)
			{
				return Complex.Zero;
			}

			double phase = 2.0 * Math.PI * plateLengthMeters / lambda01;
			return ComputeInputImpedance(z01, z10, phase);
		}

		public static Complex ComputeMetalG(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			double z10 = ComputeMetalZ10(wavelengthMeters, waveguideWidthMeters);
			Complex zIn = ComputeMetalZIn(wavelengthMeters, plateLengthMeters, plateThicknessMeters, waveguideWidthMeters);
			if (z10 <= 0.0 || zIn == Complex.Zero)
			{
				return Complex.One;
			}

			return ComputeReflectionCoefficient(z10, zIn);
		}

		public static double ComputeMetalA(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			Complex g = ComputeMetalG(wavelengthMeters, plateLengthMeters, plateThicknessMeters, waveguideWidthMeters);
			return ComputeTransmissionAmplitude(g);
		}

		public static PolarizationResult ComputeMetalParameters(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			double lambda10 = ComputeMetalWavelength10(wavelengthMeters, waveguideWidthMeters);
			if (lambda10 <= 0.0 || !IsFinite(plateLengthMeters) || !IsFinite(plateThicknessMeters)
				|| plateLengthMeters < 0.0 || plateThicknessMeters < 0.0 || plateThicknessMeters >= waveguideWidthMeters)
			{
				return new PolarizationResult(false, 0.0, 0.0, 0.0, 0.0, Complex.Zero, Complex.One, 0.0, 0.0, 0.0, 0.0);
			}

			double z10 = ComputeMetalZ10(wavelengthMeters, waveguideWidthMeters);
			double lambda01 = ComputeMetalWavelength01(wavelengthMeters, plateThicknessMeters, waveguideWidthMeters);
			if (lambda01 <= 0.0)
			{
				// H10 propagates, H01 is below cutoff in the narrowed gap (a - t) -> total reflection of H01 (|G| = 1, A = 0).
				double cutoffBeta = ComputeInclinationAngle(0.0, 0.0);
				return new PolarizationResult(true, lambda10, 0.0, z10, 0.0, Complex.Zero, Complex.One, 0.0, 0.0, cutoffBeta, 0.0);
			}

			double z01 = ComputeMetalZ01(wavelengthMeters, plateThicknessMeters, waveguideWidthMeters);
			double phase = 2.0 * Math.PI * plateLengthMeters / lambda01;
			Complex zIn = ComputeInputImpedance(z01, z10, phase);
			Complex g = ComputeReflectionCoefficient(z10, zIn);
			double a = ComputeTransmissionAmplitude(g);
			double psi = ComputePhaseShift(plateLengthMeters, lambda10, lambda01);
			double beta = ComputeInclinationAngle(a, psi);
			double r = ComputeEllipticityCoefficient(a, psi);

			return new PolarizationResult(true, lambda10, lambda01, z10, z01, zIn, g, a, psi, beta, r);
		}

		public static double ComputeMetalSignalLevel(
			double angleRadians,
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double waveguideWidthMeters = WaveguideWidth)
		{
			PolarizationResult parameters = ComputeMetalParameters(
				wavelengthMeters, plateLengthMeters, plateThicknessMeters, waveguideWidthMeters);
			if (!parameters.IsPropagating)
			{
				return 0.0;
			}

			return ComputePolarizationSignalFactorSquared(
				angleRadians, parameters.InclinationAngleBeta, parameters.EllipticityR);
		}

		#endregion

		#region Dielectric Plate

		public static double ComputeDielectricWavelength01(double wavelengthMeters, double waveguideWidthMeters = WaveguideWidth)
		{
			return ComputeWaveguideWavelength(wavelengthMeters, waveguideWidthMeters);
		}

		public static double ComputeDielectricWavelength10(
			double wavelengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			if (!IsFinite(plateThicknessMeters) || !IsFinite(permittivity) || !IsFinite(waveguideWidthMeters)
				|| plateThicknessMeters < 0.0 || permittivity <= 0.0 || waveguideWidthMeters <= 0.0)
			{
				return 0.0;
			}

			double lambda01 = ComputeDielectricWavelength01(wavelengthMeters, waveguideWidthMeters);
			if (lambda01 <= 0.0)
			{
				return 0.0;
			}

			double invLambda10 =
				(permittivity - 1.0) * (plateThicknessMeters / waveguideWidthMeters)
				* (lambda01 / (wavelengthMeters * wavelengthMeters))
				+ 1.0 / lambda01;

			if (!IsFinite(invLambda10) || invLambda10 <= 0.0)
			{
				return 0.0;
			}

			return 1.0 / invLambda10;
		}

		public static double ComputeDielectricZ01(double wavelengthMeters, double waveguideWidthMeters = WaveguideWidth)
		{
			return ComputeWaveImpedance(wavelengthMeters, waveguideWidthMeters);
		}

		public static double ComputeDielectricZ10(
			double wavelengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			double lambda01 = ComputeDielectricWavelength01(wavelengthMeters, waveguideWidthMeters);
			double lambda10 = ComputeDielectricWavelength10(wavelengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			double z01 = ComputeDielectricZ01(wavelengthMeters, waveguideWidthMeters);
			if (lambda01 <= 0.0 || lambda10 <= 0.0 || z01 <= 0.0)
			{
				return 0.0;
			}

			return (lambda10 / lambda01) * z01;
		}

		public static Complex ComputeDielectricZIn(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			if (!IsFinite(plateLengthMeters) || plateLengthMeters < 0.0)
			{
				return Complex.Zero;
			}

			double z01 = ComputeDielectricZ01(wavelengthMeters, waveguideWidthMeters);
			double z10 = ComputeDielectricZ10(wavelengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			double lambda10 = ComputeDielectricWavelength10(wavelengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			if (z01 <= 0.0 || z10 <= 0.0 || lambda10 <= 0.0)
			{
				return Complex.Zero;
			}

			double phase = 2.0 * Math.PI * plateLengthMeters / lambda10;
			return ComputeInputImpedance(z10, z01, phase);
		}

		public static Complex ComputeDielectricG(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			double z01 = ComputeDielectricZ01(wavelengthMeters, waveguideWidthMeters);
			Complex zIn = ComputeDielectricZIn(
				wavelengthMeters, plateLengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			if (z01 <= 0.0 || zIn == Complex.Zero)
			{
				return Complex.One;
			}

			return ComputeReflectionCoefficient(z01, zIn);
		}

		public static double ComputeDielectricA(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			Complex g = ComputeDielectricG(
				wavelengthMeters, plateLengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			return ComputeTransmissionAmplitude(g);
		}

		public static PolarizationResult ComputeDielectricParameters(
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			double lambda01 = ComputeDielectricWavelength01(wavelengthMeters, waveguideWidthMeters);
			double lambda10 = ComputeDielectricWavelength10(
				wavelengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			if (lambda01 <= 0.0 || lambda10 <= 0.0 || !IsFinite(plateLengthMeters) || plateLengthMeters < 0.0)
			{
				return new PolarizationResult(false, 0.0, 0.0, 0.0, 0.0, Complex.Zero, Complex.One, 0.0, 0.0, 0.0, 0.0);
			}

			double z01 = ComputeDielectricZ01(wavelengthMeters, waveguideWidthMeters);
			double z10 = (lambda10 / lambda01) * z01;
			double phase = 2.0 * Math.PI * plateLengthMeters / lambda10;
			Complex zIn = ComputeInputImpedance(z10, z01, phase);
			Complex g = ComputeReflectionCoefficient(z01, zIn);
			double a = ComputeTransmissionAmplitude(g);
			double psi = ComputePhaseShift(plateLengthMeters, lambda10, lambda01);
			double beta = ComputeInclinationAngle(a, psi);
			double r = ComputeEllipticityCoefficient(a, psi);

			return new PolarizationResult(true, lambda10, lambda01, z10, z01, zIn, g, a, psi, beta, r);
		}

		public static double ComputeDielectricSignalLevel(
			double angleRadians,
			double wavelengthMeters,
			double plateLengthMeters,
			double plateThicknessMeters,
			double permittivity,
			double waveguideWidthMeters = WaveguideWidth)
		{
			PolarizationResult parameters = ComputeDielectricParameters(
				wavelengthMeters, plateLengthMeters, plateThicknessMeters, permittivity, waveguideWidthMeters);
			if (!parameters.IsPropagating)
			{
				return 0.0;
			}

			return ComputePolarizationSignalFactorSquared(
				angleRadians, parameters.InclinationAngleBeta, parameters.EllipticityR);
		}

		#endregion

		#region Empty Plate & Common Polarization

		/// <summary>
		/// Squared polarization signal term for an empty waveguide section:
		/// psi = 0, A = 1, r = 0, beta = EmptyPlateInclinationAngleRadians (0 rad).
		/// </summary>
		public static double ComputeEmptySignalLevel(double angleRadians)
		{
			return ComputePolarizationSignalFactorSquared(angleRadians, EmptyPlateInclinationAngleRadians, 0.0);
		}

		/// <summary>
		/// Major-axis inclination angle beta_plate (radians) of the polarization ellipse in the
		/// 45-degree-tilted square-waveguide / plate eigen-frame (x, y), where E_x has amplitude A
		/// (perturbed mode) and E_y has amplitude 1 (unperturbed mode), with phase shift psi = phi_x - phi_y:
		/// beta_plate = 0.5 * atan2(2 * A * cos(psi), A^2 - 1).
		/// Unlike 1-argument Math.Atan((2*A*cos(psi)) / (A^2 - 1)), atan2 avoids division by zero at A = 1
		/// and selects the true major-axis quadrant when A &lt; 1 (A^2 - 1 &lt; 0) instead of the orthogonal minor axis.
		/// In this frame the incident vertical wave (A = 1, psi = 0) lies at +pi/4 (+45 deg).
		/// </summary>
		public static double ComputeInclinationAnglePlateFrame(double amplitudeA, double phaseShiftRadians)
		{
			if (!IsFinite(amplitudeA) || !IsFinite(phaseShiftRadians))
			{
				return 0.0;
			}

			double y = 2.0 * amplitudeA * Math.Cos(phaseShiftRadians);
			double x = amplitudeA * amplitudeA - 1.0;
			if (x == 0.0 && y == 0.0)
			{
				return 0.0;
			}

			return 0.5 * Math.Atan2(y, x);
		}

		/// <summary>
		/// Major-axis inclination angle beta (radians) of the polarization ellipse in the lab / receiving-horn
		/// frame, where horn angle theta is measured from vertical upward (matching Lab3.unity and
		/// EmptyPhaseShiftPlate beta = 0 rad).
		/// Because the square waveguide and phase-shift plate eigen-axes (x, y) are rotated 45 deg relative
		/// to vertical (incident vertical E = (x_hat + y_hat) / sqrt(2) lies at +45 deg in the plate frame),
		/// converting beta_plate to the vertical frame subtracts pi/4:
		///   beta = beta_plate - pi/4 = 0.5 * atan2(2*A*cos(psi), A^2 - 1) - pi/4
		///        = 0.5 * atan2(1 - A^2, 2 * A * cos(psi))   (mod pi).
		/// Physical limits (all smooth, zero branch-cut jumps for A in [0, 1]):
		/// - l -&gt; 0 / empty (A = 1, psi = 0): beta = 0 rad (0 deg, vertical, continuous with EmptyPhaseShiftPlate)
		/// - Half-wave plate (A = 1, psi = pi): beta = +pi/2 (+90 deg, horizontal, 90-deg rotation)
		/// - Quarter-wave with reflection (0 &lt; A &lt; 1, psi = pi/2): beta = +pi/4 (+45 deg, along unperturbed eigen-axis)
		/// - Cutoff / total reflection of perturbed mode (A = 0): beta = +pi/4 (+45 deg, along unperturbed eigen-axis)
		/// </summary>
		public static double ComputeInclinationAngle(double amplitudeA, double phaseShiftRadians)
		{
			if (!IsFinite(amplitudeA) || !IsFinite(phaseShiftRadians))
			{
				return 0.0;
			}

			double y = 1.0 - amplitudeA * amplitudeA;
			double x = 2.0 * amplitudeA * Math.Cos(phaseShiftRadians);
			if (x == 0.0 && y == 0.0)
			{
				return 0.0;
			}

			return 0.5 * Math.Atan2(y, x);
		}

		/// <summary>
		/// Ellipticity coefficient r = b / a in [0, 1]:
		/// r = 2 * A * |sin(psi)| / (A^2 + 1 + sqrt(A^4 - 2*A^2 + 1 + 4*A^2*cos^2(psi))).
		/// </summary>
		public static double ComputeEllipticityCoefficient(double amplitudeA, double phaseShiftRadians)
		{
			if (!IsFinite(amplitudeA) || !IsFinite(phaseShiftRadians) || amplitudeA <= 0.0)
			{
				return 0.0;
			}

			double a2 = amplitudeA * amplitudeA;
			double cosPsi = Math.Cos(phaseShiftRadians);
			double diff = a2 - 1.0;
			double radicand = diff * diff + 4.0 * a2 * cosPsi * cosPsi;
			double denominator = a2 + 1.0 + Math.Sqrt(radicand > 0.0 ? radicand : 0.0);
			if (denominator <= 0.0)
			{
				return 0.0;
			}

			double r = 2.0 * amplitudeA * Math.Abs(Math.Sin(phaseShiftRadians)) / denominator;
			return Math.Clamp(r, 0.0, 1.0);
		}

		/// <summary>
		/// Normalized squared polarization term: (|cos(theta - beta)| * (1 - r) + r)^2 in [0, 1].
		/// </summary>
		public static double ComputePolarizationSignalFactorSquared(
			double angleRadians,
			double inclinationAngleRadians,
			double ellipticityCoefficient)
		{
			if (!IsFinite(angleRadians) || !IsFinite(inclinationAngleRadians) || !IsFinite(ellipticityCoefficient))
			{
				return 0.0;
			}

			double r = Math.Clamp(ellipticityCoefficient, 0.0, 1.0);
			double amplitude = Math.Abs(Math.Cos(angleRadians - inclinationAngleRadians)) * (1.0 - r) + r;
			return amplitude * amplitude;
		}

		/// <summary>
		/// Squared amplitude term returned by Lab3Calculation.CalculateValue:
		/// (n_g * (|cos(theta - beta)| * (1 - r) + r))^2 = n_g^2 * polarizationTermSquared.
		/// </summary>
		public static double ComputeCalculatorValue(double powerFactor, double polarizationSignalFactorSquared)
		{
			if (!IsFinite(powerFactor) || !IsFinite(polarizationSignalFactorSquared) || polarizationSignalFactorSquared <= 0.0)
			{
				return 0.0;
			}

			return powerFactor * powerFactor * polarizationSignalFactorSquared;
		}

		/// <summary>
		/// Full end-to-end receiver reading U_s per docs/MATH_MODELS.md (Section "ЛР №3"):
		/// U_s = p_r * ((n_g * (|cos(theta - beta)| * (1 - r) + r) * p_g)^2 * (1 - p_zero) * n_r + n_zero) * 100.
		/// </summary>
		public static double ComputeReceiverSignalUs(
			double generatorPowerSwitch,
			double receiverPowerSwitch,
			double zeroSetSwitch,
			double zeroOffsetNormalized,
			double receiverGain,
			double generatorPowerFactor,
			double angleDegrees,
			double inclinationAngleRadians,
			double ellipticityCoefficient)
		{
			if (!IsFinite(generatorPowerSwitch) || !IsFinite(receiverPowerSwitch) || !IsFinite(zeroSetSwitch)
				|| !IsFinite(zeroOffsetNormalized) || !IsFinite(receiverGain) || !IsFinite(generatorPowerFactor)
				|| !IsFinite(angleDegrees) || !IsFinite(inclinationAngleRadians) || !IsFinite(ellipticityCoefficient))
			{
				return 0.0;
			}

			double angleRadians = DegreesToRadians(angleDegrees);
			double r = Math.Clamp(ellipticityCoefficient, 0.0, 1.0);
			double linearTerm = generatorPowerFactor
				* (Math.Abs(Math.Cos(angleRadians - inclinationAngleRadians)) * (1.0 - r) + r)
				* generatorPowerSwitch;
			double signalTerm = linearTerm * linearTerm * (1.0 - zeroSetSwitch) * receiverGain;
			return receiverPowerSwitch * (signalTerm + zeroOffsetNormalized) * 100.0;
		}

		#endregion

		private static bool TryComputePropagationRadical(double wavelengthMeters, double widthMeters, out double radical)
		{
			radical = 0.0;
			if (!IsFinite(wavelengthMeters) || !IsFinite(widthMeters)
				|| wavelengthMeters <= 0.0 || widthMeters <= 0.0)
			{
				return false;
			}

			double ratio = wavelengthMeters / (2.0 * widthMeters);
			double radicand = 1.0 - ratio * ratio;
			if (radicand <= 0.0)
			{
				return false;
			}

			radical = Math.Sqrt(radicand);
			return true;
		}

		private static bool IsFinite(double value)
		{
			return !double.IsNaN(value) && !double.IsInfinity(value);
		}

		private static bool IsFinite(Complex value)
		{
			return IsFinite(value.Real) && IsFinite(value.Imaginary);
		}
	}
}
