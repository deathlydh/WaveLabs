using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using WaveProject.PhysicsModels;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class Lab1MathTests
	{
		private const double DoubleTol = 1e-12;
		private const float FloatTol = 1e-5f;

		private readonly List<UnityEngine.Object> _createdObjects = new List<UnityEngine.Object>();

		[SetUp]
		public void SetUp()
		{
			_createdObjects.Clear();
		}

		[TearDown]
		public void TearDown()
		{
			for (int i = _createdObjects.Count - 1; i >= 0; i--)
			{
				if (_createdObjects[i] != null)
				{
					UnityEngine.Object.DestroyImmediate(_createdObjects[i]);
				}
			}

			_createdObjects.Clear();
		}

		#region Helpers

		private GameObject CreateTrackedGameObject(string name)
		{
			var go = new GameObject(name);
			_createdObjects.Add(go);
			return go;
		}

		private static void SetPrivateField(object target, string fieldName, object value)
		{
			Type current = target.GetType();
			while (current != null)
			{
				FieldInfo fi = current.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
				if (fi != null)
				{
					fi.SetValue(target, value);
					return;
				}

				current = current.BaseType;
			}

			Assert.Fail($"Field '{fieldName}' not found on type '{target.GetType().FullName}'.");
		}

		private void CreateLab1CalculationRig(out Lab1Calculation calculation, out CarriageStation carriageStation)
		{
			GameObject root = CreateTrackedGameObject("Lab1Rig");
			carriageStation = root.AddComponent<CarriageStation>();
			calculation = root.AddComponent<Lab1Calculation>();

			carriageStation.ConstStandWidth = (float)Lab1Math.WaveguideWidthMeters;
			carriageStation.crossInsert = false;
			carriageStation.longInsert = false;
			carriageStation.loopInsert = false;

			SetPrivateField(calculation, "_carriageStation", carriageStation);
			SetPrivateField(calculation, "waveSpeed", (float)Lab1Math.SpeedOfLight);
			calculation.Init();
		}

		#endregion

		#region Constants, Units & Coordinates

		[Test]
		public void Constants_MatchMathModelsSpecification()
		{
			Assert.AreEqual(3.0e8, Lab1Math.SpeedOfLight, 0.0);
			Assert.AreEqual(0.023, Lab1Math.WaveguideWidthMeters, DoubleTol);
			Assert.AreEqual(0.062, Lab1Math.LongitudinalSlotBaseOffsetMeters, DoubleTol);
			Assert.AreEqual(0.421, Lab1Math.TransverseSlotBaseOffsetMeters, DoubleTol);
			Assert.AreEqual(0.070, Lab1Math.MaxPistonOffsetMeters, DoubleTol);
			Assert.AreEqual(0.172, Lab1Math.MaxLongitudinalCarriageOffsetMeters, DoubleTol);
			Assert.AreEqual(0.023, Lab1Math.MaxTransverseCarriageOffsetMeters, DoubleTol);
			Assert.AreEqual(0.04, Lab1Math.MinZeroOffset, DoubleTol);
			Assert.AreEqual(0.15, Lab1Math.MaxZeroOffset, DoubleTol);

			double expectedCutoffHz = 3.0e8 / (2.0 * 0.023);
			Assert.AreEqual(expectedCutoffHz, Lab1Math.CalculateCutoffFrequencyHz(), 1e-6);
		}

		[Test]
		public void UnitConversions_MHzToHz_And_MillimetersToMeters_AreExact()
		{
			Assert.AreEqual(0.0, Lab1Math.MHzToHz(0.0), DoubleTol);
			Assert.AreEqual(7.5e9, Lab1Math.MHzToHz(7500.0), 1e-3);
			Assert.AreEqual(9.0e9, Lab1Math.MHzToHz(9000.0), 1e-3);
			Assert.AreEqual(10.5e9, Lab1Math.MHzToHz(10500.0), 1e-3);

			Assert.AreEqual(0.0, Lab1Math.MillimetersToMeters(0.0), DoubleTol);
			Assert.AreEqual(0.023, Lab1Math.MillimetersToMeters(23.0), DoubleTol);
			Assert.AreEqual(0.062, Lab1Math.MillimetersToMeters(62.0), DoubleTol);
			Assert.AreEqual(0.421, Lab1Math.MillimetersToMeters(421.0), DoubleTol);
			Assert.AreEqual(0.070, Lab1Math.MillimetersToMeters(70.0), DoubleTol);
			Assert.AreEqual(0.172, Lab1Math.MillimetersToMeters(172.0), DoubleTol);
		}

		[Test]
		public void DistanceToPiston_LongitudinalAndTransverse_MatchFormula()
		{
			// Longitudinal: z = z_кз + z_прщ + 0.062
			Assert.AreEqual(0.062, Lab1Math.CalculateLongitudinalZ(0.0, 0.0), DoubleTol);
			Assert.AreEqual(0.162, Lab1Math.CalculateLongitudinalZ(0.025, 0.075), DoubleTol);
			Assert.AreEqual(0.304, Lab1Math.CalculateLongitudinalZ(0.070, 0.172), DoubleTol);
			Assert.AreEqual(0.162, Lab1Math.CalculateDistanceToPiston(Lab1SlotType.Longitudinal, 0.025, 0.075), DoubleTol);

			// Transverse: z = z_кз + 0.421 (ignores longitudinal offset)
			Assert.AreEqual(0.421, Lab1Math.CalculateTransverseZ(0.0), DoubleTol);
			Assert.AreEqual(0.456, Lab1Math.CalculateTransverseZ(0.035), DoubleTol);
			Assert.AreEqual(0.491, Lab1Math.CalculateTransverseZ(0.070), DoubleTol);
			Assert.AreEqual(0.456, Lab1Math.CalculateDistanceToPiston(Lab1SlotType.Transverse, 0.035, 0.123), DoubleTol);

			// None
			Assert.AreEqual(0.0, Lab1Math.CalculateDistanceToPiston(Lab1SlotType.None, 0.035, 0.050), DoubleTol);
		}

		#endregion

		#region Wavelength & Cutoff

		[Test]
		public void WaveguideWavelength_NumericalAccuracyAcrossOperatingBand()
		{
			// Exact analytical value at f = 7500 MHz: lambda = 0.04 m, lambda / (2a) = 20 / 23
			// lambda_g = 0.04 / sqrt(1 - 400 / 529) = 0.92 / sqrt(129)
			double expected7500 = 0.92 / Math.Sqrt(129.0);
			Assert.IsTrue(Lab1Math.TryCalculateWaveguideWavelength(Lab1Math.MHzToHz(7500.0), out double lambda7500, out double lambdaG7500));
			Assert.AreEqual(0.04, lambda7500, DoubleTol);
			Assert.AreEqual(expected7500, lambdaG7500, DoubleTol);

			// Check across 7500..10500 MHz: exact formula + monotonic decrease + lambda_g > lambda
			double[] frequenciesMHz = { 7500.0, 8000.0, 8500.0, 9000.0, 9500.0, 10000.0, 10500.0 };
			double prevLambdaG = double.PositiveInfinity;

			foreach (double fMHz in frequenciesMHz)
			{
				double fHz = fMHz * 1.0e6;
				double expectedLambda = 3.0e8 / fHz;
				double ratio = expectedLambda / (2.0 * 0.023);
				double expectedLambdaG = expectedLambda / Math.Sqrt(1.0 - ratio * ratio);

				double actualLambda = Lab1Math.CalculateFreeSpaceWavelength(fHz);
				double actualLambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(fMHz);

				Assert.AreEqual(expectedLambda, actualLambda, DoubleTol, $"Free-space wavelength at {fMHz} MHz");
				Assert.AreEqual(expectedLambdaG, actualLambdaG, DoubleTol, $"Waveguide wavelength at {fMHz} MHz");
				Assert.Greater(actualLambdaG, actualLambda, $"lambda_g must exceed lambda at {fMHz} MHz");
				Assert.Less(actualLambdaG, prevLambdaG, $"lambda_g must decrease with frequency at {fMHz} MHz");

				prevLambdaG = actualLambdaG;
			}
		}

		[Test]
		public void CutoffAndInvalidFrequencies_ReturnZeroWithoutNaNOrInfinity()
		{
			double exactCutoffMHz = Lab1Math.CalculateCutoffFrequencyHz() / 1.0e6;
			double[] invalidFrequenciesMHz =
			{
				0.0,
				-100.0,
				-1.0e6,
				1000.0,
				6500.0,
				exactCutoffMHz - 1e-6,
				exactCutoffMHz,
				double.NaN,
				double.PositiveInfinity,
				double.NegativeInfinity
			};

			foreach (double fMHz in invalidFrequenciesMHz)
			{
				bool propagates = Lab1Math.TryCalculateWaveguideWavelength(
					Lab1Math.MHzToHz(fMHz),
					out double freeSpaceWavelength,
					out double waveguideWavelength);

				Assert.IsFalse(propagates, $"Expected non-propagation at f = {fMHz} MHz");
				Assert.AreEqual(0.0, waveguideWavelength, 0.0, $"Expected lambda_g = 0 at f = {fMHz} MHz");
				Assert.IsFalse(double.IsNaN(freeSpaceWavelength) || double.IsInfinity(freeSpaceWavelength),
					$"Free-space wavelength must be finite at f = {fMHz} MHz");

				Assert.AreEqual(0.0, Lab1Math.CalculateWaveguideWavelengthFromMHz(fMHz), 0.0);

				double squared = Lab1Math.CalculateSquaredSignalTerm(
					powerFactor: 1.5,
					frequencyMHz: fMHz,
					slotType: Lab1SlotType.Transverse,
					probeType: Lab1ProbeType.Pin,
					xMeters: 0.0115,
					zMeters: 0.43);

				Assert.AreEqual(0.0, squared, 0.0, $"Expected 0 signal term at f = {fMHz} MHz");
				Assert.IsFalse(double.IsNaN(squared) || double.IsInfinity(squared));
			}

			// Slightly above cutoff MUST propagate cleanly
			double aboveCutoffMHz = exactCutoffMHz + 1.0;
			double lambdaGAbove = Lab1Math.CalculateWaveguideWavelengthFromMHz(aboveCutoffMHz);
			Assert.Greater(lambdaGAbove, 0.0);
			Assert.IsFalse(double.IsNaN(lambdaGAbove) || double.IsInfinity(lambdaGAbove));
		}

		[Test]
		public void InvalidGeometryAndPowerInputs_ReturnZeroSafely()
		{
			Assert.AreEqual(0.0, Lab1Math.CalculateWaveguideWavelengthFromMHz(9000.0, waveguideWidthMeters: 0.0), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateWaveguideWavelengthFromMHz(9000.0, waveguideWidthMeters: -0.023), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateWaveguideWavelengthFromMHz(9000.0, speedOfLight: 0.0), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateWaveguideWavelengthFromMHz(9000.0, speedOfLight: -3.0e8), 0.0);

			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, double.NaN), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.01, waveguideWidthMeters: 0.0), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.1, waveguideWavelengthMeters: 0.0), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, double.PositiveInfinity, 0.05), 0.0);

			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(double.NaN, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, 0.1), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(double.PositiveInfinity, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, 0.1), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(1.5, 9000.0, Lab1SlotType.None, Lab1ProbeType.Pin, 0.0115, 0.1), 0.0);
		}

		#endregion

		#region All 4 Probe & Slot Combinations

		[Test]
		public void LongitudinalSlot_PinProbe_NodesAntinodesAndFxUnity()
		{
			const double freqMHz = 9000.0;
			const double powerFactor = 1.5;
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);

			// f_x is identically 1 for longitudinal slot regardless of x
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, Lab1Math.WaveguideWidthMeters * 0.5), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, Lab1Math.WaveguideWidthMeters), DoubleTol);

			// f_z = |sin(2 * pi * z / lambda_g)|: nodes at 0, lambda_g/2, lambda_g; antinodes at lambda_g/4, 3*lambda_g/4
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, lambdaG), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, lambdaG * 0.25, lambdaG), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, lambdaG * 0.5, lambdaG), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, lambdaG * 0.75, lambdaG), DoubleTol);
			Assert.AreEqual(Math.Sqrt(0.5), Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, lambdaG * 0.125, lambdaG), DoubleTol);

			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, 0.0), DoubleTol);
			Assert.AreEqual(powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, lambdaG * 0.25), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, lambdaG * 0.5), DoubleTol);
			Assert.AreEqual(0.5 * powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, lambdaG * 0.125), DoubleTol);
		}

		[Test]
		public void LongitudinalSlot_LoopProbe_NodesAntinodesAndQuadratureWithPin()
		{
			const double freqMHz = 9000.0;
			const double powerFactor = 1.2;
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);

			// f_x is identically 1 for longitudinal slot
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, Lab1Math.WaveguideWidthMeters * 0.5), DoubleTol);

			// f_z = |cos(2 * pi * z / lambda_g)|: antinodes at 0, lambda_g/2, lambda_g; nodes at lambda_g/4, 3*lambda_g/4
			Assert.AreEqual(1.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0, lambdaG), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, lambdaG * 0.25, lambdaG), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, lambdaG * 0.5, lambdaG), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, lambdaG * 0.75, lambdaG), DoubleTol);

			Assert.AreEqual(powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0, 0.0), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0, lambdaG * 0.25), DoubleTol);
			Assert.AreEqual(powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0, lambdaG * 0.5), DoubleTol);

			// Standing-wave quadrature identity: f_z(pin)^2 + f_z(loop)^2 = 1 for arbitrary z
			double[] sampleZ = { 0.062, 0.115, 0.183, 0.277 };
			foreach (double z in sampleZ)
			{
				double fzPin = Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, z, lambdaG);
				double fzLoop = Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, z, lambdaG);
				Assert.AreEqual(1.0, fzPin * fzPin + fzLoop * fzLoop, DoubleTol, $"Quadrature check at z = {z}");
			}
		}

		[Test]
		public void TransverseSlot_PinProbe_NodesAntinodesInXAndZ()
		{
			const double freqMHz = 8000.0;
			const double powerFactor = 2.0;
			double a = Lab1Math.WaveguideWidthMeters;
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);

			// f_x = |sin(pi * x / a)|: nodes at walls (x = 0, x = a), antinode at center (x = a/2)
			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0), DoubleTol);
			Assert.AreEqual(Math.Sqrt(0.5), Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, a * 0.25), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, a * 0.5), DoubleTol);
			Assert.AreEqual(Math.Sqrt(0.5), Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, a * 0.75), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, a), DoubleTol);

			// f_z = |sin(2 * pi * z / lambda_g)|
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0, lambdaG), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFz(Lab1SlotType.Transverse, Lab1ProbeType.Pin, lambdaG * 0.25, lambdaG), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Transverse, Lab1ProbeType.Pin, lambdaG * 0.5, lambdaG), DoubleTol);

			// Combined squared signal at antinode (x = a/2, z = lambda_g/4)
			Assert.AreEqual(powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, a * 0.5, lambdaG * 0.25), DoubleTol);
			// Node at wall x = 0 even at z antinode
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0, lambdaG * 0.25), DoubleTol);
			// Node at wall x = a
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, a, lambdaG * 0.25), DoubleTol);
			// Node at z = lambda_g/2 even at x antinode
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, a * 0.5, lambdaG * 0.5), DoubleTol);
			// Intermediate (x = a/4 -> sqrt(2)/2, z = lambda_g/8 -> sqrt(2)/2) => (n_g * 0.5)^2 = 0.25 * n_g^2
			Assert.AreEqual(0.25 * powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, a * 0.25, lambdaG * 0.125), DoubleTol);
		}

		[Test]
		public void TransverseSlot_LoopProbe_NodesAntinodesAndSinInZ()
		{
			const double freqMHz = 10000.0;
			const double powerFactor = 1.4;
			double a = Lab1Math.WaveguideWidthMeters;
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);

			// f_x = |cos(pi * x / a)|: antinodes at walls (x = 0, x = a), node at center (x = a/2)
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, 0.0), DoubleTol);
			Assert.AreEqual(Math.Sqrt(0.5), Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, a * 0.25), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, a * 0.5), DoubleTol);
			Assert.AreEqual(Math.Sqrt(0.5), Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, a * 0.75), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, a), DoubleTol);

			// Per docs/MATH_MODELS.md, Transverse + Loop STILL uses |sin(2*pi*z/lambda_g)| for f_z (not cos)
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Transverse, Lab1ProbeType.Loop, 0.0, lambdaG), DoubleTol);
			Assert.AreEqual(1.0, Lab1Math.CalculateFz(Lab1SlotType.Transverse, Lab1ProbeType.Loop, lambdaG * 0.25, lambdaG), DoubleTol);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Transverse, Lab1ProbeType.Loop, lambdaG * 0.5, lambdaG), DoubleTol);

			// Combined squared signal at wall antinode (x = 0, z = lambda_g/4) and opposite wall (x = a, z = lambda_g/4)
			Assert.AreEqual(powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, 0.0, lambdaG * 0.25), DoubleTol);
			Assert.AreEqual(powerFactor * powerFactor, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, a, lambdaG * 0.25), DoubleTol);
			// Node at center x = a/2
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, a * 0.5, lambdaG * 0.25), DoubleTol);
			// Node at z = lambda_g/2
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, 0.0, lambdaG * 0.5), DoubleTol);

			// Transverse quadrature identity: f_x(pin)^2 + f_x(loop)^2 = 1 for arbitrary x
			double[] sampleX = { 0.0, 0.004, 0.0115, 0.019, 0.023 };
			foreach (double x in sampleX)
			{
				double fxPin = Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, x);
				double fxLoop = Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, x);
				Assert.AreEqual(1.0, fxPin * fxPin + fxLoop * fxLoop, DoubleTol, $"Transverse quadrature at x = {x}");
			}
		}

		#endregion

		#region End-to-End Us Formula

		[Test]
		public void EndToEndUs_SwitchesBehavior_ReceiverGeneratorZeroOffset()
		{
			const double freqMHz = 9000.0;
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);
			double xAntinode = Lab1Math.WaveguideWidthMeters * 0.5;
			double zAntinode = lambdaG * 0.25;
			const double ng = 0.8;
			const double np = 1.25;
			const double nun = 0.09;

			// 1. Receiver OFF (p_п = 0) -> U_s = 0 regardless of other controls
			Assert.AreEqual(0.0, Lab1Math.CalculateReceiverSignalUs(
				receiverOn: false, generatorOn: true, zeroOffsetOn: false,
				ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, xAntinode, zAntinode), DoubleTol);

			Assert.AreEqual(0.0, Lab1Math.CalculateReceiverSignalUs(
				receiverOn: false, generatorOn: true, zeroOffsetOn: true,
				ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, xAntinode, zAntinode), DoubleTol);

			// 2. Receiver ON, Generator OFF (p_г = 0), Zero-offset switch OFF -> U_s = n_ун * 100
			Assert.AreEqual(nun * 100.0, Lab1Math.CalculateReceiverSignalUs(
				receiverOn: true, generatorOn: false, zeroOffsetOn: false,
				ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, xAntinode, zAntinode), DoubleTol);

			// 3. Receiver ON, Generator ON, Zero-offset switch ON (p_ун = 1) -> signal gated off -> U_s = n_ун * 100
			Assert.AreEqual(nun * 100.0, Lab1Math.CalculateReceiverSignalUs(
				receiverOn: true, generatorOn: true, zeroOffsetOn: true,
				ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, xAntinode, zAntinode), DoubleTol);

			// 4. Receiver ON, Generator ON, Zero-offset switch OFF -> U_s = ((n_г * 1 * 1)^2 * n_п + n_ун) * 100
			double expectedFull = (ng * ng * np + nun) * 100.0; // (0.64 * 1.25 + 0.09) * 100 = 89.0
			Assert.AreEqual(89.0, expectedFull, DoubleTol);
			Assert.AreEqual(expectedFull, Lab1Math.CalculateReceiverSignalUs(
				receiverOn: true, generatorOn: true, zeroOffsetOn: false,
				ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, xAntinode, zAntinode), DoubleTol);
		}

		[Test]
		public void EndToEndUs_MatchesFormulaForRealisticCarriagePositionsAndScaling()
		{
			const double freqMHz = 8500.0;
			const double pistonMeters = 0.032; // 32 mm in [0, 70] mm
			const double longCarriageMeters = 0.085; // 85 mm in [0, 172] mm
			const double crossCarriageMeters = 0.008; // 8 mm in [0, 23] mm
			const double ng = 0.7;
			const double np = 1.5;
			const double nun = 0.11;

			double lambda = 3.0e8 / (freqMHz * 1.0e6);
			double lambdaG = lambda / Math.Sqrt(1.0 - Math.Pow(lambda / (2.0 * 0.023), 2.0));

			double zLong = Lab1Math.CalculateLongitudinalZ(pistonMeters, longCarriageMeters);
			double zCross = Lab1Math.CalculateTransverseZ(pistonMeters);

			// Verify all 4 combinations against independently written formula
			double fzSinLong = Math.Abs(Math.Sin(2.0 * Math.PI * zLong / lambdaG));
			double fzCosLong = Math.Abs(Math.Cos(2.0 * Math.PI * zLong / lambdaG));
			double fxSinCross = Math.Abs(Math.Sin(Math.PI * crossCarriageMeters / 0.023));
			double fxCosCross = Math.Abs(Math.Cos(Math.PI * crossCarriageMeters / 0.023));
			double fzSinCross = Math.Abs(Math.Sin(2.0 * Math.PI * zCross / lambdaG));

			double expectedLongPin = (Math.Pow(ng * 1.0 * fzSinLong, 2.0) * np + nun) * 100.0;
			double expectedLongLoop = (Math.Pow(ng * 1.0 * fzCosLong, 2.0) * np + nun) * 100.0;
			double expectedCrossPin = (Math.Pow(ng * fxSinCross * fzSinCross, 2.0) * np + nun) * 100.0;
			double expectedCrossLoop = (Math.Pow(ng * fxCosCross * fzSinCross, 2.0) * np + nun) * 100.0;

			Assert.AreEqual(expectedLongPin, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, ng, np, nun, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, zLong), DoubleTol);
			Assert.AreEqual(expectedLongLoop, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, ng, np, nun, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0, zLong), DoubleTol);
			Assert.AreEqual(expectedCrossPin, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, crossCarriageMeters, zCross), DoubleTol);
			Assert.AreEqual(expectedCrossLoop, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, ng, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, crossCarriageMeters, zCross), DoubleTol);

			// Verify quadratic scaling in n_г and linear scaling in n_п
			double baseSignal = expectedCrossPin - nun * 100.0;
			double doubledNgUs = Lab1Math.CalculateReceiverSignalUs(
				true, true, false, ng * 2.0, np, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, crossCarriageMeters, zCross);
			Assert.AreEqual(baseSignal * 4.0, doubledNgUs - nun * 100.0, 1e-10);

			double halfNpUs = Lab1Math.CalculateReceiverSignalUs(
				true, true, false, ng, np * 0.5, nun, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, crossCarriageMeters, zCross);
			Assert.AreEqual(baseSignal * 0.5, halfNpUs - nun * 100.0, 1e-10);
		}

		#endregion

		#region Lab1Calculation Component Integration

		[Test]
		public void Lab1Calculation_AllFourCombinationsAndNone_MatchLab1Math()
		{
			CreateLab1CalculationRig(out Lab1Calculation calc, out CarriageStation station);

			const float freqMHz = 9000f;
			const float powerFactor = 1.3f;
			const float xMeters = 0.007f;
			float zLongMeters = (float)Lab1Math.CalculateLongitudinalZ(0.020, 0.055);
			float zCrossMeters = (float)Lab1Math.CalculateTransverseZ(0.020);

			double expectedLambda = Lab1Math.CalculateFreeSpaceWavelength(Lab1Math.MHzToHz(freqMHz));
			double expectedLambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);

			// 1. No probe inserted
			station.crossInsert = false;
			station.longInsert = false;
			station.loopInsert = false;
			calc.SendX(0f);
			calc.SendZ(0f);
			Assert.AreEqual(0f, calc.CalculateValue(powerFactor, freqMHz), FloatTol);
			Assert.AreEqual((float)expectedLambda, calc.waveLength, FloatTol);
			Assert.AreEqual((float)expectedLambdaG, calc.closedWaveLength, FloatTol);

			// 2. Longitudinal + Pin
			station.crossInsert = false;
			station.longInsert = true;
			station.loopInsert = false;
			calc.SendX(1f); // Mirrors CarriageStation.Update sending x = 1f for longInsert
			calc.SendZ(zLongMeters);
			double expectedLongPin = Lab1Math.CalculateSquaredSignalTerm(
				powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 1f, zLongMeters);
			Assert.AreEqual((float)expectedLongPin, calc.CalculateValue(powerFactor, freqMHz), FloatTol);

			// 3. Longitudinal + Loop
			station.loopInsert = true;
			double expectedLongLoop = Lab1Math.CalculateSquaredSignalTerm(
				powerFactor, freqMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 1f, zLongMeters);
			Assert.AreEqual((float)expectedLongLoop, calc.CalculateValue(powerFactor, freqMHz), FloatTol);

			// 4. Transverse + Pin
			station.crossInsert = true;
			station.longInsert = false;
			station.loopInsert = false;
			calc.SendX(xMeters);
			calc.SendZ(zCrossMeters);
			double expectedCrossPin = Lab1Math.CalculateSquaredSignalTerm(
				powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, xMeters, zCrossMeters);
			Assert.AreEqual((float)expectedCrossPin, calc.CalculateValue(powerFactor, freqMHz), FloatTol);

			// 5. Transverse + Loop
			station.loopInsert = true;
			double expectedCrossLoop = Lab1Math.CalculateSquaredSignalTerm(
				powerFactor, freqMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, xMeters, zCrossMeters);
			Assert.AreEqual((float)expectedCrossLoop, calc.CalculateValue(powerFactor, freqMHz), FloatTol);

			// 5b. Precedence check: when both crossInsert and longInsert are true, crossInsert wins (matches game.wasm)
			station.longInsert = true;
			Assert.AreEqual((float)expectedCrossLoop, calc.CalculateValue(powerFactor, freqMHz), FloatTol);
			station.longInsert = false;

			// 6. Receiver contract verification: calcValue * n_п * 100 + n_ун * 100 == U_s
			float calcValue = calc.CalculateValue(powerFactor, freqMHz);
			const float receiverGain = 0.8f;
			const float zeroOffset = 0.07f;
			float receiverUs = calcValue * receiverGain * 100f + zeroOffset * 100f;
			double expectedUs = Lab1Math.CalculateReceiverSignalUs(
				receiverOn: true,
				generatorOn: true,
				zeroOffsetOn: false,
				generatorPowerFactor: powerFactor,
				receiverGain: receiverGain,
				zeroOffset: zeroOffset,
				frequencyMHz: freqMHz,
				slotType: Lab1SlotType.Transverse,
				probeType: Lab1ProbeType.Loop,
				xMeters: xMeters,
				zMeters: zCrossMeters);
			Assert.AreEqual((float)expectedUs, receiverUs, 1e-3f);
		}

		[Test]
		public void Lab1Calculation_CutoffInvalidFrequencyAndNullStation_AreSafe()
		{
			CreateLab1CalculationRig(out Lab1Calculation calc, out CarriageStation station);

			station.crossInsert = true;
			station.loopInsert = false;
			calc.SendX(0.0115f);
			calc.SendZ(0.43f);

			// For float a = 0.023f, cutoff is ~6521.7391 MHz; test invalid & sub-cutoff frequencies
			float[] badFrequencies = { 0f, -100f, 6500f, 6521.738f, float.NaN, float.PositiveInfinity };

			foreach (float fMHz in badFrequencies)
			{
				float val = calc.CalculateValue(1.5f, fMHz);
				Assert.AreEqual(0f, val, 0f, $"Expected 0 at f = {fMHz} MHz");
				Assert.IsFalse(float.IsNaN(val) || float.IsInfinity(val));
				Assert.AreEqual(0f, calc.closedWaveLength, 0f, $"Expected closedWaveLength = 0 at f = {fMHz} MHz");
				Assert.IsFalse(float.IsNaN(calc.waveLength) || float.IsInfinity(calc.waveLength));
			}

			// Exact mathematical cutoff (radicand == 0.0) in exact float32 representation:
			// a = 0.03125f (1/32 m) => f_c = 3e8 / (2 * 0.03125) = 4800 MHz exact
			station.ConstStandWidth = 0.03125f;
			float exactCutoffVal = calc.CalculateValue(1.5f, 4800f);
			Assert.AreEqual(0f, exactCutoffVal, 0f);
			Assert.AreEqual(0f, calc.closedWaveLength, 0f);
			Assert.AreEqual(0.0625f, calc.waveLength, FloatTol);
			station.ConstStandWidth = (float)Lab1Math.WaveguideWidthMeters;

			// Invalid PowerFactor / overflow / non-positive width guards
			Assert.AreEqual(0f, calc.CalculateValue(float.NaN, 9000f), 0f);
			Assert.AreEqual(0f, calc.CalculateValue(float.PositiveInfinity, 9000f), 0f);
			Assert.AreEqual(0f, calc.CalculateValue(1e30f, 9000f), 0f);

			station.ConstStandWidth = 0f;
			Assert.AreEqual(0f, calc.CalculateValue(1.0f, 9000f), 0f);
			Assert.AreEqual(0f, calc.closedWaveLength, 0f);
			station.ConstStandWidth = (float)Lab1Math.WaveguideWidthMeters;

			// Uninitialized waveSpeed <= 0 falls back safely to c = 3e8 m/s
			SetPrivateField(calc, "waveSpeed", 0f);
			float fallbackVal = calc.CalculateValue(1.0f, 9000f);
			double expectedVal = Lab1Math.CalculateSquaredSignalTerm(
				1.0, 9000.0, Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0115, 0.43);
			Assert.AreEqual((float)expectedVal, fallbackVal, FloatTol);

			// Null _carriageStation returns 0 without throwing NullReferenceException
			SetPrivateField(calc, "_carriageStation", null);
			Assert.DoesNotThrow(() =>
			{
				float nullVal = calc.CalculateValue(1.0f, 9000f);
				Assert.AreEqual(0f, nullVal, 0f);
				Assert.AreEqual(0f, calc.closedWaveLength, 0f);
			});
		}

		[Test]
		public void DistanceHelpers_NonFiniteAndOverflowInputs_ReturnZeroSafely()
		{
			Assert.AreEqual(0.0, Lab1Math.CalculateLongitudinalZ(double.NaN, 0.05), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateLongitudinalZ(0.02, double.PositiveInfinity), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateLongitudinalZ(0.02, 0.05, double.NegativeInfinity), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateLongitudinalZ(double.MaxValue, double.MaxValue), 0.0);

			Assert.AreEqual(0.0, Lab1Math.CalculateTransverseZ(double.NaN), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateTransverseZ(double.PositiveInfinity), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateTransverseZ(0.02, double.NaN), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateTransverseZ(double.MaxValue, double.MaxValue), 0.0);

			Assert.AreEqual(0.0, Lab1Math.CalculateDistanceToPiston((Lab1SlotType)99, 0.03, 0.05), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateDistanceToPiston(Lab1SlotType.Longitudinal, double.NaN, 0.05), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateDistanceToPiston(Lab1SlotType.Transverse, double.PositiveInfinity), 0.0);
		}

		[Test]
		public void OutOfRangeEnumPhaseOverflowAndInvalidReceiverInputs_NeverReturnNaNOrInfinity()
		{
			const Lab1SlotType invalidSlot = (Lab1SlotType)99;
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(9000.0);

			Assert.AreEqual(0.0, Lab1Math.CalculateFx(invalidSlot, Lab1ProbeType.Pin, 0.0115), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(invalidSlot, Lab1ProbeType.Pin, 0.1, lambdaG), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateSquaredSignalTerm(1.5, 9000.0, invalidSlot, Lab1ProbeType.Pin, 0.0115, 0.1), 0.0);

			// Huge coordinate causing pi*x/a or 2*pi*z/lambda_g overflow to Infinity must return 0 (never NaN)
			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Pin, 1e308), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFx(Lab1SlotType.Transverse, Lab1ProbeType.Loop, 1e308), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 1e308, lambdaG), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateFz(Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 1e308, lambdaG), 0.0);

			// End-to-end U_s guards: zero-set mode with invalid frequency still returns n_ун * 100
			Assert.AreEqual(8.0, Lab1Math.CalculateReceiverSignalUs(
				receiverOn: true, generatorOn: true, zeroOffsetOn: true,
				generatorPowerFactor: double.NaN, receiverGain: 1.0, zeroOffset: 0.08,
				frequencyMHz: 0.0, Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0115, 0.43), DoubleTol);

			// Non-finite zeroOffset / receiverGain or overflow -> 0 without NaN/Infinity
			Assert.AreEqual(0.0, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, 1.0, 1.0, double.NaN, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, 0.1), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, 1.0, double.PositiveInfinity, 0.05, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, 0.1), 0.0);
			Assert.AreEqual(0.0, Lab1Math.CalculateReceiverSignalUs(
				true, true, false, 2.0, 1e308, 0.05, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, lambdaG * 0.25), 0.0);
		}

		[Test]
		public void OperatingBandBoundaries_7500And10500MHz_AllFourCombinationsMatchAnalyticFormula()
		{
			double[] boundaryFreqsMHz = { 7500.0, 10500.0 };
			double[] pistonOffsets = { Lab1Math.MinPistonOffsetMeters, 0.035, Lab1Math.MaxPistonOffsetMeters };
			double[] longOffsets = { Lab1Math.MinLongitudinalCarriageOffsetMeters, 0.086, Lab1Math.MaxLongitudinalCarriageOffsetMeters };
			double[] crossOffsets = { Lab1Math.MinTransverseCarriageOffsetMeters, 0.0115, Lab1Math.MaxTransverseCarriageOffsetMeters };
			const double ng = 1.25;

			foreach (double fMHz in boundaryFreqsMHz)
			{
				double lambda = 3.0e8 / (fMHz * 1.0e6);
				double lambdaG = lambda / Math.Sqrt(1.0 - Math.Pow(lambda / (2.0 * 0.023), 2.0));

				foreach (double zKz in pistonOffsets)
				{
					foreach (double zPrsh in longOffsets)
					{
						double zLong = zKz + zPrsh + 0.062;
						double expectedPin = Math.Pow(ng * Math.Abs(Math.Sin(2.0 * Math.PI * zLong / lambdaG)), 2.0);
						double expectedLoop = Math.Pow(ng * Math.Abs(Math.Cos(2.0 * Math.PI * zLong / lambdaG)), 2.0);

						Assert.AreEqual(expectedPin, Lab1Math.CalculateSquaredSignalTerm(
							ng, fMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 0.0, zLong), DoubleTol);
						Assert.AreEqual(expectedLoop, Lab1Math.CalculateSquaredSignalTerm(
							ng, fMHz, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 0.0, zLong), DoubleTol);
					}

					double zCross = zKz + 0.421;
					double fzCross = Math.Abs(Math.Sin(2.0 * Math.PI * zCross / lambdaG));
					foreach (double x in crossOffsets)
					{
						double expectedPin = Math.Pow(ng * Math.Abs(Math.Sin(Math.PI * x / 0.023)) * fzCross, 2.0);
						double expectedLoop = Math.Pow(ng * Math.Abs(Math.Cos(Math.PI * x / 0.023)) * fzCross, 2.0);

						Assert.AreEqual(expectedPin, Lab1Math.CalculateSquaredSignalTerm(
							ng, fMHz, Lab1SlotType.Transverse, Lab1ProbeType.Pin, x, zCross), DoubleTol);
						Assert.AreEqual(expectedLoop, Lab1Math.CalculateSquaredSignalTerm(
							ng, fMHz, Lab1SlotType.Transverse, Lab1ProbeType.Loop, x, zCross), DoubleTol);
					}
				}
			}
		}

		[Test]
		public void Lab1Calculation_SendXAndSendZ_SanitizeNonFiniteInputs()
		{
			CreateLab1CalculationRig(out Lab1Calculation calc, out CarriageStation station);
			station.crossInsert = true;
			station.loopInsert = false;

			calc.SendX(float.NaN);
			calc.SendZ(float.PositiveInfinity);
			float val = calc.CalculateValue(1.5f, 9000f);
			Assert.AreEqual(0f, val, 0f);
			Assert.IsFalse(float.IsNaN(val) || float.IsInfinity(val));

			calc.SendX(float.NegativeInfinity);
			calc.SendZ(float.NaN);
			val = calc.CalculateValue(1.5f, 9000f);
			Assert.AreEqual(0f, val, 0f);
			Assert.IsFalse(float.IsNaN(val) || float.IsInfinity(val));
		}

		#endregion
	}
}
