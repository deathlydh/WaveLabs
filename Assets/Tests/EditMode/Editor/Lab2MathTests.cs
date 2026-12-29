using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.PhysicsModels;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class Lab2MathTests
	{
		private const double Tol = 1e-9;

		private readonly List<UnityEngine.Object> _createdObjects = new List<UnityEngine.Object>();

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

		private GameObject CreateTrackedGameObject(string name)
		{
			var go = new GameObject(name);
			_createdObjects.Add(go);
			return go;
		}

		private static void SetField(object target, string fieldName, object value)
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

		#region Constants & Wavelengths

		[Test]
		public void Constants_MatchMathModelsSpecification()
		{
			Assert.AreEqual(3e8, Lab2Math.SpeedOfLight, Tol);
			Assert.AreEqual(0.015, Lab2Math.DefaultWaveguideRadius, Tol);
			Assert.AreEqual(0.12, Lab2Math.DefaultProbeOffset, Tol);
			Assert.AreEqual(0.5, Lab2Math.DefaultH11Suppression, Tol);
			Assert.AreEqual(2.613, Lab2Math.E01CutoffFactor, Tol);
			Assert.AreEqual(3.413, Lab2Math.H11CutoffFactor, Tol);
			Assert.AreEqual(0.0, Lab2Math.MinPistonOffset, Tol);
			Assert.AreEqual(0.070, Lab2Math.MaxPistonOffset, Tol);

			// Cutoff wavelengths & frequencies from docs/MATH_MODELS.md
			Assert.AreEqual(0.039195, Lab2Math.CalculateE01CutoffWavelength(), Tol);
			Assert.AreEqual(0.051195, Lab2Math.CalculateH11CutoffWavelength(), Tol);
			Assert.AreEqual(3e8 / 0.039195, Lab2Math.CalculateE01CutoffFrequencyHz(), 1e-3);
			Assert.AreEqual(3e8 / 0.051195, Lab2Math.CalculateH11CutoffFrequencyHz(), 1e-3);
		}

		[Test]
		public void UnitConversions_MHzToHz_And_DegreesToRadians()
		{
			Assert.AreEqual(9e9, Lab2Math.MHzToHz(9000.0), Tol);
			Assert.AreEqual(0.0, Lab2Math.DegreesToRadians(0.0), Tol);
			Assert.AreEqual(Math.PI * 0.5, Lab2Math.DegreesToRadians(90.0), Tol);
			Assert.AreEqual(Math.PI, Lab2Math.DegreesToRadians(180.0), Tol);
			Assert.AreEqual(Math.PI * 1.5, Lab2Math.DegreesToRadians(270.0), Tol);
			Assert.AreEqual(Math.PI * 2.0, Lab2Math.DegreesToRadians(360.0), Tol);
			Assert.AreEqual(-Math.PI * 0.5, Lab2Math.DegreesToRadians(-90.0), Tol);
		}

		[Test]
		public void WaveguideWavelengths_At9000MHzAnd10000MHz_MatchAnalyticFormulas()
		{
			// f = 9000 MHz -> lambda = 1/30 m = 0.0333333333... m
			double f9000 = Lab2Math.MHzToHz(9000.0);
			double lambda9000 = 3e8 / f9000;
			double expectedE01_9000 = lambda9000 / Math.Sqrt(1.0 - Math.Pow(lambda9000 / (2.613 * 0.015), 2.0));
			double expectedH11_9000 = lambda9000 / Math.Sqrt(1.0 - Math.Pow(lambda9000 / (3.413 * 0.015), 2.0));

			Assert.AreEqual(lambda9000, Lab2Math.CalculateFreeSpaceWavelength(f9000), Tol);
			Assert.AreEqual(expectedE01_9000, Lab2Math.CalculateWaveguideWavelengthE01(f9000), Tol);
			Assert.AreEqual(expectedH11_9000, Lab2Math.CalculateWaveguideWavelengthH11(f9000), Tol);
			Assert.AreEqual(0.063364353, Lab2Math.CalculateWaveguideWavelengthE01(f9000), 1e-8);
			Assert.AreEqual(0.043918161, Lab2Math.CalculateWaveguideWavelengthH11(f9000), 1e-8);

			// f = 10000 MHz -> lambda = 0.03 m
			double f10000 = Lab2Math.MHzToHz(10000.0);
			double lambda10000 = 0.03;
			double expectedE01_10000 = lambda10000 / Math.Sqrt(1.0 - Math.Pow(lambda10000 / (2.613 * 0.015), 2.0));
			double expectedH11_10000 = lambda10000 / Math.Sqrt(1.0 - Math.Pow(lambda10000 / (3.413 * 0.015), 2.0));

			Assert.AreEqual(lambda10000, Lab2Math.CalculateFreeSpaceWavelength(f10000), Tol);
			Assert.AreEqual(expectedE01_10000, Lab2Math.CalculateWaveguideWavelengthE01(f10000), Tol);
			Assert.AreEqual(expectedH11_10000, Lab2Math.CalculateWaveguideWavelengthH11(f10000), Tol);
			Assert.AreEqual(0.046616397, Lab2Math.CalculateWaveguideWavelengthE01(f10000), 1e-8);
			Assert.AreEqual(0.037022645, Lab2Math.CalculateWaveguideWavelengthH11(f10000), 1e-8);

			// Physical dispersion relation: lambda_в^01 > lambda_в^11 > lambda > 0
			Assert.Greater(expectedE01_9000, expectedH11_9000);
			Assert.Greater(expectedH11_9000, lambda9000);
			Assert.Greater(expectedE01_10000, expectedH11_10000);
			Assert.Greater(expectedH11_10000, lambda10000);
		}

		#endregion

		#region Smooth vs Stepped Transition & Angle Dependence

		[Test]
		public void FieldFactor_SmoothTransition_AcrossFullRotationAndNegativeAngles()
		{
			double fHz = Lab2Math.MHzToHz(9000.0);
			double pistonOffset = 0.035;
			double z = pistonOffset + 0.12;
			double lambdaH11 = Lab2Math.CalculateWaveguideWavelengthH11(fHz);
			double sinKzH11 = Math.Sin(2.0 * Math.PI * z / lambdaH11);

			// 0°, 180°, 360° -> sin|phi| = 0
			Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 0.0, isSmoothTransition: true), Tol);
			Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 180.0, isSmoothTransition: true), 1e-12);
			Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 360.0, isSmoothTransition: true), 1e-12);

			// 90° -> sin(|pi/2|) = +1; 270° -> sin(|3pi/2|) = -1
			Assert.AreEqual(sinKzH11, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 90.0, isSmoothTransition: true), Tol);
			Assert.AreEqual(-sinKzH11, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 270.0, isSmoothTransition: true), Tol);

			// Negative angles must use sin(|phi|) per docs/MATH_MODELS.md: f(-phi) == f(+phi)
			double[] testAngles = { 15.0, 30.0, 45.0, 90.0, 135.0, 210.0, 270.0, 330.0 };
			foreach (double deg in testAngles)
			{
				double pos = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, deg, isSmoothTransition: true);
				double neg = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, -deg, isSmoothTransition: true);
				double expected = Math.Sin(Math.Abs(deg * Math.PI / 180.0)) * sinKzH11;

				Assert.AreEqual(expected, pos, Tol, $"Smooth positive angle {deg} deg");
				Assert.AreEqual(pos, neg, Tol, $"Smooth negative angle -{deg} deg should match +{deg} deg via sin(|phi|)");
			}
		}

		[Test]
		public void FieldFactor_SteppedTransition_CombinesSuppressedH11AndE01AcrossAngles()
		{
			double fHz = Lab2Math.MHzToHz(9000.0);
			double pistonOffset = 0.035;
			double z = pistonOffset + 0.12;
			double lambdaH11 = Lab2Math.CalculateWaveguideWavelengthH11(fHz);
			double lambdaE01 = Lab2Math.CalculateWaveguideWavelengthE01(fHz);
			double sinKzH11 = Math.Sin(2.0 * Math.PI * z / lambdaH11);
			double sinKzE01 = Math.Sin(2.0 * Math.PI * z / lambdaE01);

			// At phi = 0°, 180°, 360°: H11 term vanishes, leaving pure E01 contribution
			Assert.AreEqual(sinKzE01, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 0.0, isSmoothTransition: false), Tol);
			Assert.AreEqual(sinKzE01, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 180.0, isSmoothTransition: false), 1e-12);
			Assert.AreEqual(sinKzE01, Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 360.0, isSmoothTransition: false), 1e-12);

			// At phi = 90°: +0.5 * sin(k11 * z) + sin(k01 * z)
			// At phi = 270°: -0.5 * sin(k11 * z) + sin(k01 * z) (asymmetric interference with E01!)
			double at90 = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 90.0, isSmoothTransition: false);
			double at270 = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, 270.0, isSmoothTransition: false);
			Assert.AreEqual(0.5 * sinKzH11 + sinKzE01, at90, Tol);
			Assert.AreEqual(-0.5 * sinKzH11 + sinKzE01, at270, Tol);
			Assert.AreNotEqual(Math.Abs(at90), Math.Abs(at270), "Stepped transition should exhibit asymmetric H11+E01 interference between 90° and 270°.");

			// Negative angle: sin(|-90°|) == sin(+90°) == +1, so stepped(-90°) == stepped(+90°) (not stepped(270°))
			double atNeg90 = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, -90.0, isSmoothTransition: false);
			Assert.AreEqual(at90, atNeg90, Tol);
			Assert.AreNotEqual(at270, atNeg90);

			// Verify full sweep 0..360° including deg->rad conversion
			for (int deg = 0; deg <= 360; deg += 15)
			{
				double rad = deg * Math.PI / 180.0;
				double expected = 0.5 * Math.Sin(Math.Abs(rad)) * sinKzH11 + sinKzE01;
				double actual = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, deg, isSmoothTransition: false);
				Assert.AreEqual(expected, actual, Tol, $"Stepped transition mismatch at {deg} deg");
			}
		}

		#endregion

		#region Standing-Wave Z Dependence

		[Test]
		public void FieldFactor_TotalDistanceZ_IncludesBaseProbeOffset012Meters()
		{
			Assert.AreEqual(0.12, Lab2Math.CalculateTotalDistanceZ(0.0), Tol);
			Assert.AreEqual(0.155, Lab2Math.CalculateTotalDistanceZ(0.035), Tol);
			Assert.AreEqual(0.190, Lab2Math.CalculateTotalDistanceZ(0.070), Tol);

			// At z_кз = 0, z = 0.12 m (NOT 0), so standing-wave field is generally non-zero
			double fHz = Lab2Math.MHzToHz(9000.0);
			double lambdaH11 = Lab2Math.CalculateWaveguideWavelengthH11(fHz);
			double expectedSmoothAtZeroPiston = Math.Sin(2.0 * Math.PI * 0.12 / lambdaH11);
			double actualSmoothAtZeroPiston = Lab2Math.CalculateFieldFactor(fHz, 0.0, 90.0, isSmoothTransition: true);

			Assert.AreEqual(expectedSmoothAtZeroPiston, actualSmoothAtZeroPiston, Tol);
			Assert.Greater(Math.Abs(actualSmoothAtZeroPiston), 0.1);
		}

		[Test]
		public void FieldFactor_StandingWaveExtrema_NodesAndAntinodesSpacedByHalfGuideWavelength()
		{
			double fHz = Lab2Math.MHzToHz(9000.0);
			double lambdaH11 = Lab2Math.CalculateWaveguideWavelengthH11(fHz);
			double halfH11 = lambdaH11 * 0.5;

			// Smooth transition at phi = 90°: pure H11 standing wave sin(2*pi*z / lambda_в^11)
			// k = 6 -> z = 6 * halfH11 (~0.13175 m -> z_кз ~ 0.01175 m in [0, 0.070])
			double zNode1 = 6.0 * halfH11;
			double zAntinode = 6.5 * halfH11;
			double zNode2 = 7.0 * halfH11;

			double pistonNode1 = zNode1 - Lab2Math.DefaultProbeOffset;
			double pistonAntinode = zAntinode - Lab2Math.DefaultProbeOffset;
			double pistonNode2 = zNode2 - Lab2Math.DefaultProbeOffset;

			Assert.GreaterOrEqual(pistonNode1, Lab2Math.MinPistonOffset);
			Assert.LessOrEqual(pistonNode2, Lab2Math.MaxPistonOffset);

			Assert.AreEqual(0.0, Math.Abs(Lab2Math.CalculateFieldFactor(fHz, pistonNode1, 90.0, isSmoothTransition: true)), 1e-12);
			Assert.AreEqual(1.0, Math.Abs(Lab2Math.CalculateFieldFactor(fHz, pistonAntinode, 90.0, isSmoothTransition: true)), 1e-12);
			Assert.AreEqual(0.0, Math.Abs(Lab2Math.CalculateFieldFactor(fHz, pistonNode2, 90.0, isSmoothTransition: true)), 1e-12);
			Assert.AreEqual(halfH11, pistonNode2 - pistonNode1, Tol);

			// Stepped transition at phi = 0°: pure E01 standing wave sin(2*pi*z / lambda_в^01)
			double lambdaE01 = Lab2Math.CalculateWaveguideWavelengthE01(fHz);
			double halfE01 = lambdaE01 * 0.5;
			double e01Node1 = 4.0 * halfE01 - Lab2Math.DefaultProbeOffset;
			double e01Antinode = 4.5 * halfE01 - Lab2Math.DefaultProbeOffset;
			double e01Node2 = 5.0 * halfE01 - Lab2Math.DefaultProbeOffset;

			Assert.GreaterOrEqual(e01Node1, Lab2Math.MinPistonOffset);
			Assert.LessOrEqual(e01Node2, Lab2Math.MaxPistonOffset);

			Assert.AreEqual(0.0, Math.Abs(Lab2Math.CalculateFieldFactor(fHz, e01Node1, 0.0, isSmoothTransition: false)), 1e-12);
			Assert.AreEqual(1.0, Math.Abs(Lab2Math.CalculateFieldFactor(fHz, e01Antinode, 0.0, isSmoothTransition: false)), 1e-12);
			Assert.AreEqual(0.0, Math.Abs(Lab2Math.CalculateFieldFactor(fHz, e01Node2, 0.0, isSmoothTransition: false)), 1e-12);
			Assert.AreEqual(halfE01, e01Node2 - e01Node1, Tol);
		}

		#endregion

		#region Cutoff Frequency & Edge Cases

		[Test]
		public void CutoffAndInvalidFrequencies_NeverProduceNaNOrInfinity()
		{
			double fcH11 = Lab2Math.CalculateH11CutoffFrequencyHz(); // ~5859.947 MHz
			double fcE01 = Lab2Math.CalculateE01CutoffFrequencyHz(); // ~7654.038 MHz

			// 1. Non-positive and non-finite frequencies -> everything returns 0
			double[] invalidFreqsMHz = { double.NaN, double.NegativeInfinity, double.PositiveInfinity, -9000.0, -1.0, 0.0 };
			foreach (double fMHz in invalidFreqsMHz)
			{
				double fHz = Lab2Math.MHzToHz(fMHz);
				Assert.AreEqual(0.0, Lab2Math.CalculateFreeSpaceWavelength(fHz));
				Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthH11(fHz));
				Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(fHz));
				Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, 0.035, 90.0, isSmoothTransition: true));
				Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, 0.035, 90.0, isSmoothTransition: false));
				Assert.AreEqual(0.0, Lab2Math.CalculateSquaredSignal(1.5, fMHz, 0.035, 90.0, isSmoothTransition: true));
				Assert.AreEqual(0.0, Lab2Math.CalculateSquaredSignal(1.5, fMHz, 0.035, 90.0, isSmoothTransition: false));
			}

			// 2. Below and exactly at H11 cutoff (f <= ~5859.947 MHz): both modes cutoff -> 0
			double[] belowOrAtH11Hz = { 1e9, 5000e6, 5859e6, fcH11 };
			foreach (double fHz in belowOrAtH11Hz)
			{
				Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthH11(fHz), $"H11 should be cutoff at {fHz / 1e6:F4} MHz");
				Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(fHz), $"E01 should be cutoff at {fHz / 1e6:F4} MHz");
				Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, 0.035, 90.0, isSmoothTransition: true));
				Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(fHz, 0.035, 90.0, isSmoothTransition: false));
			}

			// 3. Just above H11 cutoff (5860 MHz > 5859.947 MHz): H11 propagates finitely, E01 still cutoff
			double f5860Hz = Lab2Math.MHzToHz(5860.0);
			double lH11At5860 = Lab2Math.CalculateWaveguideWavelengthH11(f5860Hz);
			Assert.IsFalse(double.IsNaN(lH11At5860) || double.IsInfinity(lH11At5860));
			Assert.Greater(lH11At5860, 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(f5860Hz));

			// 4. Critical real generator range test: f = 7500 MHz (inside [7500, 10500] MHz!)
			//    H11 propagates; E01 is below cutoff (~7654.04 MHz) -> E01 contributes 0, NO NaN!
			double f7500Hz = Lab2Math.MHzToHz(7500.0);
			double lambdaH11_7500 = Lab2Math.CalculateWaveguideWavelengthH11(f7500Hz);
			Assert.AreEqual(0.064089956, lambdaH11_7500, 1e-8);
			Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(f7500Hz));

			double expectedH11At7500 = Math.Sin(Math.PI * 0.5) * Math.Sin(2.0 * Math.PI * (0.035 + 0.12) / lambdaH11_7500);
			double smoothAt7500 = Lab2Math.CalculateFieldFactor(f7500Hz, 0.035, 90.0, isSmoothTransition: true);
			double steppedAt7500 = Lab2Math.CalculateFieldFactor(f7500Hz, 0.035, 90.0, isSmoothTransition: false);

			Assert.AreEqual(expectedH11At7500, smoothAt7500, Tol);
			Assert.AreEqual(0.5 * expectedH11At7500, steppedAt7500, Tol,
				"In stepped transition at 7500 MHz, E01 is cutoff (0) while suppressed H11 still propagates.");
			Assert.Greater(Math.Abs(steppedAt7500), 0.1);

			// At phi = 0° and 7500 MHz: H11 sin|0|=0 and E01 is cutoff -> stepped field = 0 cleanly
			Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(f7500Hz, 0.035, 0.0, isSmoothTransition: false), Tol);

			// 5. E01 cutoff boundary: 7654 MHz (below fcE01 ~ 7654.0375 MHz), exact fcE01, and 7655 MHz (above fcE01)
			double f7654Hz = Lab2Math.MHzToHz(7654.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(f7654Hz));
			Assert.Greater(Lab2Math.CalculateWaveguideWavelengthH11(f7654Hz), 0.0);
			double steppedAt7654 = Lab2Math.CalculateFieldFactor(f7654Hz, 0.035, 90.0, isSmoothTransition: false);
			Assert.IsFalse(double.IsNaN(steppedAt7654) || double.IsInfinity(steppedAt7654));
			Assert.AreEqual(0.5 * Lab2Math.CalculateFieldFactor(f7654Hz, 0.035, 90.0, isSmoothTransition: true), steppedAt7654, Tol);

			Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(fcE01));
			double steppedAtExactFcE01 = Lab2Math.CalculateFieldFactor(fcE01, 0.035, 90.0, isSmoothTransition: false);
			Assert.IsFalse(double.IsNaN(steppedAtExactFcE01) || double.IsInfinity(steppedAtExactFcE01));

			double f7655Hz = Lab2Math.MHzToHz(7655.0);
			double lambdaE01_7655 = Lab2Math.CalculateWaveguideWavelengthE01(f7655Hz);
			Assert.IsFalse(double.IsNaN(lambdaE01_7655) || double.IsInfinity(lambdaE01_7655));
			Assert.AreEqual(2.471428334, lambdaE01_7655, 1e-7);

			// 6. Invalid geometric parameters -> guarded to 0
			Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthH11(9e9, waveguideRadiusMeters: 0.0));
			Assert.AreEqual(0.0, Lab2Math.CalculateWaveguideWavelengthE01(9e9, waveguideRadiusMeters: -0.015));
			Assert.AreEqual(0.0, Lab2Math.CalculateFieldFactor(9e9, double.NaN, 90.0, isSmoothTransition: true));
		}

		#endregion

		#region End-to-End Signal Level U_s & Lab2Calculation Component

		[Test]
		public void CalculateSignalLevel_EndToEndFormula_MatchesMathModelsAllModes()
		{
			double fHz = Lab2Math.MHzToHz(9000.0);
			double pistonOffset = 0.035;
			double angleDeg = 90.0;
			double nG = 1.4;
			double nP = 1.25;
			double nUn = 0.08;

			double fSmooth = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, angleDeg, isSmoothTransition: true);
			double fStepped = Lab2Math.CalculateFieldFactor(fHz, pistonOffset, angleDeg, isSmoothTransition: false);

			// Receiver OFF (p_п = 0) -> U_s = 0 regardless of other controls
			Assert.AreEqual(0.0, Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, true, true, false, false, nG, nP, nUn), Tol);
			Assert.AreEqual(0.0, Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, false, true, false, true, nG, nP, nUn), Tol);

			// Zero-set ON (p_п = 1, p_ун = 1) -> U_s = n_ун * 100
			Assert.AreEqual(nUn * 100.0, Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, true, true, true, true, nG, nP, nUn), Tol);
			Assert.AreEqual(nUn * 100.0, Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, false, true, true, true, nG, nP, nUn), Tol);

			// Generator OFF (p_п = 1, p_г = 0, p_ун = 0) -> U_s = n_ун * 100
			Assert.AreEqual(nUn * 100.0, Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, true, false, true, false, nG, nP, nUn), Tol);

			// Normal operation smooth (p_п = 1, p_г = 1, p_ун = 0)
			double expectedUsSmooth = (Math.Pow(nG * Math.Abs(fSmooth), 2.0) * nP + nUn) * 100.0;
			double actualUsSmooth = Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, true, true, true, false, nG, nP, nUn);
			Assert.AreEqual(expectedUsSmooth, actualUsSmooth, Tol);

			// Normal operation stepped (p_п = 1, p_г = 1, p_ун = 0)
			double expectedUsStepped = (Math.Pow(nG * Math.Abs(fStepped), 2.0) * nP + nUn) * 100.0;
			double actualUsStepped = Lab2Math.CalculateSignalLevel(fHz, pistonOffset, angleDeg, false, true, true, false, nG, nP, nUn);
			Assert.AreEqual(expectedUsStepped, actualUsStepped, Tol);

			// Verify Receiver contract equivalence: U_s = (CalculateSquaredSignal * n_п + n_ун) * 100
			double squaredStepped = Lab2Math.CalculateSquaredSignal(nG, 9000.0, pistonOffset, angleDeg, isSmoothTransition: false);
			Assert.AreEqual((squaredStepped * nP + nUn) * 100.0, actualUsStepped, Tol);
		}

		[Test]
		public void Lab2Calculation_Component_Init_NullSafety_AndMatchesLab2Math()
		{
			GameObject calcGo = CreateTrackedGameObject("Lab2CalculationHost");
			Lab2Calculation calc = calcGo.AddComponent<Lab2Calculation>();

			// Init() sets _isConnectionSmooth = true (matching original build)
			calc._isConnectionSmooth = false;
			calc.Init();
			Assert.IsTrue(calc._isConnectionSmooth);

			// Without _rotatableStation assigned: returns 0 cleanly (no NRE, no NaN) and updates wavelengths
			float withoutStation = calc.CalculateValue(1.5f, 9000f);
			Assert.AreEqual(0f, withoutStation, 1e-6f);
			Assert.AreEqual((float)Lab2Math.CalculateFreeSpaceWavelength(9e9), calc.waveLength, 1e-6f);
			Assert.AreEqual((float)Lab2Math.CalculateWaveguideWavelengthE01(9e9), calc.secondaryWaveLength, 1e-6f);
			Assert.AreEqual((float)Lab2Math.CalculateWaveguideWavelengthH11(9e9), calc.closedWaveLength, 1e-6f);

			// Wire up a RotatableStation with piston at leftPoint (0 m) and rotatablePart at identity (0 deg)
			GameObject stationGo = CreateTrackedGameObject("RotatableStationHost");
			RotatableStation station = stationGo.AddComponent<RotatableStation>();

			GameObject pistonGo = CreateTrackedGameObject("Piston");
			pistonGo.AddComponent<BoxCollider>();
			Outline pistonOutline = pistonGo.AddComponent<Outline>();
			MoveBetweenPointsInteractable piston = pistonGo.AddComponent<MoveBetweenPointsInteractable>();
			SetField(piston, "<Outline>k__BackingField", pistonOutline);
			GameObject leftPointGo = CreateTrackedGameObject("LeftPoint");
			GameObject rightPointGo = CreateTrackedGameObject("RightPoint");
			pistonGo.transform.position = Vector3.zero;
			leftPointGo.transform.position = Vector3.zero;
			rightPointGo.transform.position = new Vector3(0f, 0f, 0.070f);
			piston._leftPoint = leftPointGo.transform;
			piston._rightPoint = rightPointGo.transform;

			GameObject rotGo = CreateTrackedGameObject("RotatablePart");
			rotGo.AddComponent<BoxCollider>();
			Outline rotOutline = rotGo.AddComponent<Outline>();
			Type rotType = typeof(MoveBetweenPointsInteractable).Assembly.GetType(
				"WaveProject.Interaction.InfiniteRotateInteractable",
				throwOnError: true);
			Component rotPart = rotGo.AddComponent(rotType);
			SetField(rotPart, "<Outline>k__BackingField", rotOutline);
			rotGo.transform.rotation = Quaternion.identity;
			SetField(rotPart, "<ExitAxis>k__BackingField", Vector3.forward);

			SetField(station, "_piston", piston);
			SetField(station, "_rotatablePart", rotPart);
			SetField(calc, "_rotatableStation", station);

			float pistonOffset = station.GetPistonOffset();
			float rotationDeg = station.GetRotation();

			// Smooth transition at 9000 MHz
			calc._isConnectionSmooth = true;
			float smoothVal = calc.CalculateValue(1.5f, 9000f);
			double expectedSmooth = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, pistonOffset, rotationDeg, isSmoothTransition: true);
			Assert.AreEqual((float)expectedSmooth, smoothVal, 1e-5f);

			// Stepped transition at 9000 MHz and 10000 MHz (non-zero E01 signal even at phi = 0°, z = 0.12 m)
			calc._isConnectionSmooth = false;
			float stepped9000 = calc.CalculateValue(1.5f, 9000f);
			double expectedStepped9000 = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, pistonOffset, rotationDeg, isSmoothTransition: false);
			Assert.AreEqual((float)expectedStepped9000, stepped9000, 1e-5f);
			Assert.Greater(stepped9000, 0.1f);

			float stepped10000 = calc.CalculateValue(1.2f, 10000f);
			double expectedStepped10000 = Lab2Math.CalculateSquaredSignal(1.2, 10000.0, pistonOffset, rotationDeg, isSmoothTransition: false);
			Assert.AreEqual((float)expectedStepped10000, stepped10000, 1e-5f);

			// Verify serialized physics fields are forwarded (changing basePistonOffset changes E01 standing-wave value)
			SetField(calc, "basePistonOffset", 0.135f);
			float steppedCustomOffset = calc.CalculateValue(1.5f, 9000f);
			double expectedCustomOffset = Lab2Math.CalculateSquaredSignal(
				1.5,
				9000.0,
				pistonOffset,
				rotationDeg,
				isSmoothTransition: false,
				probeOffsetMeters: 0.135);
			Assert.AreEqual((float)expectedCustomOffset, steppedCustomOffset, 1e-5f);
			Assert.AreNotEqual(stepped9000, steppedCustomOffset);
			SetField(calc, "basePistonOffset", (float)Lab2Math.DefaultProbeOffset);

			// Cutoff & invalid frequencies on component -> never NaN/Infinity
			float at7500Stepped = calc.CalculateValue(1.5f, 7500f);
			Assert.IsFalse(float.IsNaN(at7500Stepped) || float.IsInfinity(at7500Stepped));
			Assert.AreEqual(0f, calc.secondaryWaveLength, 1e-6f);
			Assert.Greater(calc.closedWaveLength, 0f);

			float atZeroFreq = calc.CalculateValue(1.5f, 0f);
			Assert.AreEqual(0f, atZeroFreq, 1e-6f);
			Assert.AreEqual(0f, calc.waveLength, 1e-6f);
			Assert.AreEqual(0f, calc.secondaryWaveLength, 1e-6f);
			Assert.AreEqual(0f, calc.closedWaveLength, 1e-6f);

			// Huge power factor overflow -> guarded to finite float (0f rather than Infinity)
			float overflowVal = calc.CalculateValue(1e25f, 9000f);
			Assert.IsFalse(float.IsNaN(overflowVal) || float.IsInfinity(overflowVal));
		}

		[Test]
		public void TotalDistanceCutoffFrequenciesAndPhaseOverflow_NeverReturnNaNOrInfinity()
		{
			// CalculateTotalDistanceZ guards
			Assert.AreEqual(0.0, Lab2Math.CalculateTotalDistanceZ(double.NaN, 0.12), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateTotalDistanceZ(0.035, double.PositiveInfinity), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateTotalDistanceZ(double.MaxValue, double.MaxValue), 0.0);

			// Cutoff frequency guards for invalid and tiny subnormal radius (division overflow)
			Assert.AreEqual(0.0, Lab2Math.CalculateE01CutoffFrequencyHz(0.0), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateE01CutoffFrequencyHz(-0.015), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateE01CutoffFrequencyHz(double.NaN), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateE01CutoffFrequencyHz(1e-320), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateH11CutoffFrequencyHz(0.0), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateH11CutoffFrequencyHz(-0.015), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateH11CutoffFrequencyHz(double.NaN), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateH11CutoffFrequencyHz(1e-320), 0.0);

			// Phase overflow (2*pi*z/lambda -> Infinity) must not produce NaN in either smooth or stepped mode
			double fHz = Lab2Math.MHzToHz(9000.0);
			double smoothOverflow = Lab2Math.CalculateFieldFactor(fHz, 1e308, 90.0, isSmoothTransition: true);
			double steppedOverflow = Lab2Math.CalculateFieldFactor(fHz, 1e308, 90.0, isSmoothTransition: false);
			Assert.AreEqual(0.0, smoothOverflow, 0.0);
			Assert.AreEqual(0.0, steppedOverflow, 0.0);

			// Non-finite inputs to CalculateSignalLevel -> 0 without NaN/Infinity
			Assert.AreEqual(0.0, Lab2Math.CalculateSignalLevel(fHz, 0.035, 90.0, true, true, true, false, double.NaN, 1.0, 0.05), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateSignalLevel(fHz, 0.035, 90.0, false, true, true, false, 1.0, double.PositiveInfinity, 0.05), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateSignalLevel(fHz, 0.035, 90.0, false, true, true, false, 1.0, 1.0, double.NaN), 0.0);
			Assert.AreEqual(0.0, Lab2Math.CalculateSignalLevel(fHz, 0.035, 90.0, true, true, true, false, 2.0, 1e308, 0.05), 0.0);
		}

		[Test]
		public void OperatingBandSweep_7500To10500MHz_HandlesE01CutoffAndDispersionMonotonicity()
		{
			double fcE01MHz = Lab2Math.CalculateE01CutoffFrequencyHz() / 1e6;
			double[] frequenciesMHz =
			{
				7500.0, 7600.0, 7650.0, 7654.0, fcE01MHz, 7655.0, 7700.0, 8000.0, 9000.0, 10000.0, 10500.0
			};
			double[] pistons = { Lab2Math.MinPistonOffset, 0.035, Lab2Math.MaxPistonOffset };
			double[] angles = { 0.0, 90.0, 180.0, 270.0 };

			double prevLambdaH11 = double.PositiveInfinity;
			double prevLambdaE01 = double.PositiveInfinity;

			foreach (double fMHz in frequenciesMHz)
			{
				double fHz = Lab2Math.MHzToHz(fMHz);
				double lambda = Lab2Math.CalculateFreeSpaceWavelength(fHz);
				double lambdaH11 = Lab2Math.CalculateWaveguideWavelengthH11(fHz);
				double lambdaE01 = Lab2Math.CalculateWaveguideWavelengthE01(fHz);

				// H11 propagates across the entire 7500..10500 MHz operating band (fc_H11 ~ 5860 MHz)
				Assert.Greater(lambdaH11, lambda, $"H11 must propagate with lambda_g > lambda at {fMHz} MHz");
				Assert.Less(lambdaH11, prevLambdaH11, $"lambda_H11 must strictly decrease with f at {fMHz} MHz");
				prevLambdaH11 = lambdaH11;

				if (fMHz <= fcE01MHz)
				{
					Assert.AreEqual(0.0, lambdaE01, 0.0, $"E01 must be cutoff (0) at {fMHz} MHz");
				}
				else
				{
					Assert.Greater(lambdaE01, lambdaH11, $"Above E01 cutoff, lambda_E01 > lambda_H11 at {fMHz} MHz");
					Assert.Less(lambdaE01, prevLambdaE01, $"lambda_E01 must strictly decrease with f at {fMHz} MHz");
					prevLambdaE01 = lambdaE01;
				}

				foreach (double zKz in pistons)
				{
					foreach (double phi in angles)
					{
						double sqSmooth = Lab2Math.CalculateSquaredSignal(1.5, fMHz, zKz, phi, isSmoothTransition: true);
						double sqStepped = Lab2Math.CalculateSquaredSignal(1.5, fMHz, zKz, phi, isSmoothTransition: false);

						Assert.IsFalse(double.IsNaN(sqSmooth) || double.IsInfinity(sqSmooth));
						Assert.IsFalse(double.IsNaN(sqStepped) || double.IsInfinity(sqStepped));

						// Below or at E01 cutoff: E01 = 0 so stepped = (p_под)^2 * smooth = 0.25 * smooth
						if (fMHz <= fcE01MHz)
						{
							Assert.AreEqual(0.25 * sqSmooth, sqStepped, 1e-12,
								$"Below E01 cutoff ({fMHz} MHz), stepped squared signal must equal 0.25 * smooth.");
						}
					}
				}
			}
		}

		[Test]
		public void Lab2Calculation_Component_InvalidWaveSpeedRadiusAndCutoffs_AreSafe()
		{
			GameObject calcGo = CreateTrackedGameObject("Lab2CalcSafetyHost");
			Lab2Calculation calc = calcGo.AddComponent<Lab2Calculation>();
			GameObject stationGo = CreateTrackedGameObject("Lab2StationSafetyHost");
			RotatableStation station = stationGo.AddComponent<RotatableStation>();

			GameObject pistonGo = CreateTrackedGameObject("SafetyPiston");
			pistonGo.AddComponent<BoxCollider>();
			Outline pistonOutline = pistonGo.AddComponent<Outline>();
			MoveBetweenPointsInteractable piston = pistonGo.AddComponent<MoveBetweenPointsInteractable>();
			SetField(piston, "<Outline>k__BackingField", pistonOutline);
			GameObject leftGo = CreateTrackedGameObject("SafetyLeft");
			GameObject rightGo = CreateTrackedGameObject("SafetyRight");
			leftGo.transform.position = Vector3.zero;
			rightGo.transform.position = new Vector3(0f, 0f, 0.070f);
			pistonGo.transform.position = new Vector3(0f, 0f, 0.035f);
			piston._leftPoint = leftGo.transform;
			piston._rightPoint = rightGo.transform;

			GameObject rotGo = CreateTrackedGameObject("SafetyRot");
			rotGo.AddComponent<BoxCollider>();
			Outline rotOutline = rotGo.AddComponent<Outline>();
			Type rotType = typeof(MoveBetweenPointsInteractable).Assembly.GetType(
				"WaveProject.Interaction.InfiniteRotateInteractable",
				throwOnError: true);
			Component rotPart = rotGo.AddComponent(rotType);
			SetField(rotPart, "<Outline>k__BackingField", rotOutline);
			SetField(rotPart, "<ExitAxis>k__BackingField", Vector3.forward);
			rotGo.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

			SetField(station, "_piston", piston);
			SetField(station, "_rotatablePart", rotPart);
			SetField(calc, "_rotatableStation", station);
			calc.Init();

			double expected9000 = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, 0.035, 90.0, isSmoothTransition: true);

			// Invalid waveSpeed (0, negative, NaN, Infinity) falls back cleanly to c = 3e8 m/s
			foreach (float badSpeed in new[] { 0f, -3e8f, float.NaN, float.PositiveInfinity })
			{
				SetField(calc, "waveSpeed", badSpeed);
				float val = calc.CalculateValue(1.5f, 9000f);
				Assert.AreEqual((float)expected9000, val, 1e-5f, $"waveSpeed={badSpeed} should fall back to 3e8 m/s.");
			}

			SetField(calc, "waveSpeed", (float)Lab2Math.SpeedOfLight);

			// Invalid waveguideRadius (0, negative, NaN) -> 0 without NaN/Infinity
			foreach (float badRadius in new[] { 0f, -0.015f, float.NaN })
			{
				SetField(calc, "waveguideRadius", badRadius);
				float val = calc.CalculateValue(1.5f, 9000f);
				Assert.AreEqual(0f, val, 0f);
				Assert.AreEqual(0f, calc.secondaryWaveLength, 0f);
				Assert.AreEqual(0f, calc.closedWaveLength, 0f);
			}

			SetField(calc, "waveguideRadius", (float)Lab2Math.DefaultWaveguideRadius);

			// Boundary frequencies (below H11, above H11, below E01, above E01, max 10500, NaN, -100)
			calc._isConnectionSmooth = false;
			foreach (float freq in new[] { float.NaN, -100f, 0f, 5859f, 5860f, 7500f, 7654f, 7655f, 10500f })
			{
				float val = calc.CalculateValue(1.5f, freq);
				Assert.IsFalse(float.IsNaN(val) || float.IsInfinity(val), $"Invalid result at f={freq} MHz");
				Assert.IsFalse(float.IsNaN(calc.waveLength) || float.IsInfinity(calc.waveLength));
				Assert.IsFalse(float.IsNaN(calc.secondaryWaveLength) || float.IsInfinity(calc.secondaryWaveLength));
				Assert.IsFalse(float.IsNaN(calc.closedWaveLength) || float.IsInfinity(calc.closedWaveLength));
			}

			// Invalid PowerFactor -> 0 without NaN/Infinity
			Assert.AreEqual(0f, calc.CalculateValue(float.NaN, 9000f), 0f);
			Assert.AreEqual(0f, calc.CalculateValue(float.PositiveInfinity, 9000f), 0f);
		}

		#endregion
	}
}
