using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using WaveProject.PhysicsModels;
using WaveProject.Station;
using WaveProject.Station.PlateLogic.Plates;
using Complex = System.Numerics.Complex;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class Lab3MathTests
	{
		private static readonly Assembly RuntimeAssembly = typeof(Lab3Calculation).Assembly;

		private static readonly Type InfiniteRotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InfiniteRotateInteractable", throwOnError: true);

		private static readonly Type EmptyPlateType =
			RuntimeAssembly.GetType("WaveProject.Station.PlateLogic.Plates.EmptyPhaseShiftPlate", throwOnError: true);

		private static readonly Type MetalPlateType =
			RuntimeAssembly.GetType("WaveProject.Station.PlateLogic.Plates.MetalPhaseShiftPlate", throwOnError: true);

		private static readonly Type DielectricPlateType =
			RuntimeAssembly.GetType("WaveProject.Station.PlateLogic.Plates.DielectricPhaseShiftPlate", throwOnError: true);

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

		#region Helpers

		private GameObject CreateTrackedGameObject(string name)
		{
			GameObject go = new GameObject(name);
			_createdObjects.Add(go);
			return go;
		}

		private static FieldInfo FindField(Type type, string fieldName)
		{
			Type current = type;
			while (current != null)
			{
				FieldInfo fi = current.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
				if (fi != null)
				{
					return fi;
				}

				current = current.BaseType;
			}

			Assert.Fail($"Field '{fieldName}' not found on type '{type.FullName}'.");
			return null;
		}

		private static void SetField(object target, string fieldName, object value)
		{
			FindField(target.GetType(), fieldName).SetValue(target, value);
		}

		private static T GetField<T>(object target, string fieldName)
		{
			return (T)FindField(target.GetType(), fieldName).GetValue(target);
		}

		private struct Lab3Rig
		{
			public Lab3Calculation Calculation;
			public ReceivingAntenna Antenna;
			public Transform RotateTransform;
		}

		private Lab3Rig CreateLab3Rig(float initialAngleDegrees = 0f)
		{
			GameObject root = CreateTrackedGameObject("Lab3RigRoot");
			Lab3Calculation calc = root.AddComponent<Lab3Calculation>();
			ReceivingAntenna antenna = root.AddComponent<ReceivingAntenna>();

			GameObject rotateGo = CreateTrackedGameObject("AntennaRotatePart");
			rotateGo.AddComponent<BoxCollider>();
			Outline outline = rotateGo.AddComponent<Outline>();
			Component rotatePart = rotateGo.AddComponent(InfiniteRotateInteractableType);
			SetField(rotatePart, "<Outline>k__BackingField", outline);
			SetField(rotatePart, "<ExitAxis>k__BackingField", Vector3.forward);
			rotateGo.transform.rotation = Quaternion.Euler(0f, 0f, initialAngleDegrees);

			SetField(antenna, "_rotatePart", rotatePart);
			SetField(calc, "_receivingAntenna", antenna);

			return new Lab3Rig
			{
				Calculation = calc,
				Antenna = antenna,
				RotateTransform = rotateGo.transform
			};
		}

		#endregion

		#region Unit Conversions & Wavelength

		[Test]
		public void UnitConversions_MHzToHz_MillimetersToMeters_DegreesRadians()
		{
			Assert.AreEqual(7500000000.0, Lab3Math.MHzToHz(7500.0), 1e-6);
			Assert.AreEqual(9000000000.0, Lab3Math.MHzToHz(9000.0), 1e-6);
			Assert.AreEqual(10500000000.0, Lab3Math.MHzToHz(10500.0), 1e-6);

			Assert.AreEqual(0.001, Lab3Math.MillimetersToMeters(1.0), 1e-12);
			Assert.AreEqual(0.200, Lab3Math.MillimetersToMeters(200.0), 1e-12);
			Assert.AreEqual(0.0001, Lab3Math.MillimetersToMeters(0.1), 1e-12);
			Assert.AreEqual(0.005, Lab3Math.MillimetersToMeters(5.0), 1e-12);

			Assert.AreEqual(Math.PI / 4.0, Lab3Math.DegreesToRadians(45.0), 1e-12);
			Assert.AreEqual(Math.PI / 2.0, Lab3Math.DegreesToRadians(90.0), 1e-12);
			Assert.AreEqual(45.0, Lab3Math.RadiansToDegrees(Math.PI / 4.0), 1e-12);
		}

		[Test]
		public void ComputeFreeSpaceWavelength_ValidAndInvalidFrequencies()
		{
			Assert.AreEqual(0.04, Lab3Math.ComputeFreeSpaceWavelengthFromMHz(7500.0), 1e-12);
			Assert.AreEqual(1.0 / 30.0, Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0), 1e-12);
			Assert.AreEqual(3e8 / 10500e6, Lab3Math.ComputeFreeSpaceWavelengthFromMHz(10500.0), 1e-12);

			Assert.AreEqual(0.0, Lab3Math.ComputeFreeSpaceWavelength(0.0));
			Assert.AreEqual(0.0, Lab3Math.ComputeFreeSpaceWavelength(-9000e6));
			Assert.AreEqual(0.0, Lab3Math.ComputeFreeSpaceWavelength(double.NaN));
			Assert.AreEqual(0.0, Lab3Math.ComputeFreeSpaceWavelength(double.PositiveInfinity));
		}

		#endregion

		#region Metal Plate

		[Test]
		public void MetalPlate_WavelengthsAndImpedances_MatchAnalyticalFormulas()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0); // 1/30 m
			double a = Lab3Math.WaveguideWidth; // 0.023 m
			double t = Lab3Math.MillimetersToMeters(2.0); // 0.002 m

			double s10 = Math.Sqrt(1.0 - Math.Pow(lambda / (2.0 * a), 2.0));
			double s01 = Math.Sqrt(1.0 - Math.Pow(lambda / (2.0 * (a - t)), 2.0));
			double expectedLambda10 = lambda / s10;
			double expectedLambda01 = lambda / s01;
			double expectedZ10 = 120.0 * Math.PI / s10;
			double expectedZ01 = 120.0 * Math.PI / s01;

			double actualLambda10 = Lab3Math.ComputeMetalWavelength10(lambda);
			double actualLambda01 = Lab3Math.ComputeMetalWavelength01(lambda, t);
			double actualZ10 = Lab3Math.ComputeMetalZ10(lambda);
			double actualZ01 = Lab3Math.ComputeMetalZ01(lambda, t);

			Assert.AreEqual(expectedLambda10, actualLambda10, 1e-12);
			Assert.AreEqual(expectedLambda01, actualLambda01, 1e-12);
			Assert.AreEqual(expectedZ10, actualZ10, 1e-10);
			Assert.AreEqual(expectedZ01, actualZ01, 1e-10);

			// Physical ordering: narrowing the guide increases cutoff wavelength -> lambda_g01 > lambda_g10 > lambda
			Assert.Greater(actualLambda01, actualLambda10);
			Assert.Greater(actualLambda10, lambda);
			Assert.Greater(actualZ01, actualZ10);
		}

		[Test]
		public void MetalPlate_ComplexInputImpedance_MatchesTanFormAndHandlesQuarterWaveResonance()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double t = Lab3Math.MillimetersToMeters(2.0);
			double lambda01 = Lab3Math.ComputeMetalWavelength01(lambda, t);
			double z10 = Lab3Math.ComputeMetalZ10(lambda);
			double z01 = Lab3Math.ComputeMetalZ01(lambda, t);

			// 1. Non-resonant length: must match literal tan(phi) formula from docs/MATH_MODELS.md
			double lengthNormal = Lab3Math.MillimetersToMeters(30.0);
			double phi = 2.0 * Math.PI * lengthNormal / lambda01;
			double tanPhi = Math.Tan(phi);
			Complex expectedZIn = z01 * (new Complex(z10, z01 * tanPhi) / new Complex(z01, z10 * tanPhi));
			Complex actualZIn = Lab3Math.ComputeMetalZIn(lambda, lengthNormal, t);

			Assert.AreEqual(expectedZIn.Real, actualZIn.Real, 1e-10);
			Assert.AreEqual(expectedZIn.Imaginary, actualZIn.Imaginary, 1e-10);

			// 2. Quarter-wave resonance lengths phi = pi/2 and 3*pi/2 where tan(phi) blows up:
			// Exact analytical limit is purely real Z_in = (Z_01)^2 / Z_10.
			double quarterWaveLength = lambda01 / 4.0;
			double threeQuarterWaveLength = 3.0 * lambda01 / 4.0;
			double expectedQuarterWaveZ = (z01 * z01) / z10;

			foreach (double resonantLength in new[] { quarterWaveLength, threeQuarterWaveLength })
			{
				Complex zInRes = Lab3Math.ComputeMetalZIn(lambda, resonantLength, t);
				Complex gRes = Lab3Math.ComputeMetalG(lambda, resonantLength, t);
				double aRes = Lab3Math.ComputeMetalA(lambda, resonantLength, t);

				Assert.IsFalse(double.IsNaN(zInRes.Real) || double.IsInfinity(zInRes.Real));
				Assert.IsFalse(double.IsNaN(zInRes.Imaginary) || double.IsInfinity(zInRes.Imaginary));
				Assert.AreEqual(expectedQuarterWaveZ, zInRes.Real, 1e-9);
				Assert.AreEqual(0.0, zInRes.Imaginary, 1e-9);
				Assert.LessOrEqual(Complex.Abs(gRes), 1.0);
				Assert.GreaterOrEqual(aRes, 0.0);
				Assert.LessOrEqual(aRes, 1.0);
			}

			// 3. Half-wave length phi = pi: Z_in == Z_10 -> G == 0, A == 1
			double halfWaveLength = lambda01 / 2.0;
			Complex zInHalf = Lab3Math.ComputeMetalZIn(lambda, halfWaveLength, t);
			Complex gHalf = Lab3Math.ComputeMetalG(lambda, halfWaveLength, t);
			double aHalf = Lab3Math.ComputeMetalA(lambda, halfWaveLength, t);

			Assert.AreEqual(z10, zInHalf.Real, 1e-9);
			Assert.AreEqual(0.0, zInHalf.Imaginary, 1e-9);
			Assert.AreEqual(0.0, Complex.Abs(gHalf), 1e-12);
			Assert.AreEqual(1.0, aHalf, 1e-12);
		}

		[Test]
		public void MetalPlate_ReflectionAmplitudePhaseAndEllipticity_InPhysicalBoundsAcrossSweep()
		{
			double[] freqsMHz = { 7500.0, 8500.0, 9000.0, 10000.0, 10500.0 };
			double[] lengthsMm = { 1.0, 15.0, 50.0, 100.0, 200.0 };
			double[] thicknessesMm = { 0.1, 1.0, 2.0, 2.5 };

			foreach (double fMHz in freqsMHz)
			{
				double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(fMHz);
				foreach (double lMm in lengthsMm)
				{
					double l = Lab3Math.MillimetersToMeters(lMm);
					foreach (double tMm in thicknessesMm)
					{
						double t = Lab3Math.MillimetersToMeters(tMm);
						Lab3Math.PolarizationResult res = Lab3Math.ComputeMetalParameters(lambda, l, t);

						Assert.IsTrue(res.IsPropagating, $"Expected propagation at f={fMHz}, l={lMm}, t={tMm}");
						Assert.Greater(res.Wavelength10, 0.0);
						Assert.Greater(res.Wavelength01, 0.0);
						Assert.LessOrEqual(Complex.Abs(res.ReflectionG), 1.0 + 1e-12);
						Assert.GreaterOrEqual(res.AmplitudeA, 0.0);
						Assert.LessOrEqual(res.AmplitudeA, 1.0);
						Assert.IsFalse(double.IsNaN(res.PhaseShiftPsi) || double.IsInfinity(res.PhaseShiftPsi));
						Assert.IsFalse(double.IsNaN(res.InclinationAngleBeta) || double.IsInfinity(res.InclinationAngleBeta));
						Assert.GreaterOrEqual(res.EllipticityR, 0.0);
						Assert.LessOrEqual(res.EllipticityR, 1.0);

						double signal = Lab3Math.ComputeMetalSignalLevel(0.3, lambda, l, t);
						Assert.IsFalse(double.IsNaN(signal) || double.IsInfinity(signal));
						Assert.GreaterOrEqual(signal, 0.0);
						Assert.LessOrEqual(signal, 1.0);
					}
				}
			}
		}

		[Test]
		public void MetalPlate_QuarterWavePhaseShift_ProducesNearCircularPolarization()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double t = Lab3Math.MillimetersToMeters(2.0);
			double lambda10 = Lab3Math.ComputeMetalWavelength10(lambda);
			double lambda01 = Lab3Math.ComputeMetalWavelength01(lambda, t);

			// Exact length where psi = 2*pi*l*(1/lambda10 - 1/lambda01) = pi/2
			double quarterPhaseLength = 0.25 / (1.0 / lambda10 - 1.0 / lambda01);
			Lab3Math.PolarizationResult res = Lab3Math.ComputeMetalParameters(lambda, quarterPhaseLength, t);

			Assert.AreEqual(Math.PI / 2.0, res.PhaseShiftPsi, 1e-12);
			Assert.Greater(res.EllipticityR, 0.98, "Quarter-wave metal plate should yield near-circular polarization");
		}

		[Test]
		public void MetalPlate_ZeroThicknessOrZeroLength_ReducesToNoReflectionAndZeroPhaseShift()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);

			Lab3Math.PolarizationResult zeroT = Lab3Math.ComputeMetalParameters(lambda, 0.05, 0.0);
			Assert.IsTrue(zeroT.IsPropagating);
			Assert.AreEqual(0.0, Complex.Abs(zeroT.ReflectionG), 1e-12);
			Assert.AreEqual(1.0, zeroT.AmplitudeA, 1e-12);
			Assert.AreEqual(0.0, zeroT.PhaseShiftPsi, 1e-12);
			Assert.AreEqual(0.0, zeroT.EllipticityR, 1e-12);
			Assert.AreEqual(Math.PI / 4.0, zeroT.InclinationAngleBeta, 1e-12);

			Lab3Math.PolarizationResult zeroL = Lab3Math.ComputeMetalParameters(lambda, 0.0, 0.002);
			Assert.IsTrue(zeroL.IsPropagating);
			Assert.AreEqual(0.0, Complex.Abs(zeroL.ReflectionG), 1e-12);
			Assert.AreEqual(1.0, zeroL.AmplitudeA, 1e-12);
			Assert.AreEqual(0.0, zeroL.PhaseShiftPsi, 1e-12);
			Assert.AreEqual(0.0, zeroL.EllipticityR, 1e-12);
			Assert.AreEqual(Math.PI / 4.0, zeroL.InclinationAngleBeta, 1e-12);
		}

		[Test]
		public void MetalPlate_CutoffAndThicknessExceedingWidth_GuardedWithoutNaN()
		{
			// 1. Main waveguide H10 cutoff: f_c = c / (2 * 0.023) ~= 6521.7 MHz
			double lambdaBelowH10 = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(6000.0);
			Assert.AreEqual(0.0, Lab3Math.ComputeMetalWavelength10(lambdaBelowH10));
			Assert.AreEqual(0.0, Lab3Math.ComputeMetalZ10(lambdaBelowH10));
			double sigBelowH10 = Lab3Math.ComputeMetalSignalLevel(0.5, lambdaBelowH10, 0.05, 0.002);
			Assert.AreEqual(0.0, sigBelowH10);

			// 2. Thickness >= waveguide width a (0.023 m)
			double lambda9000 = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			foreach (double badThickness in new[] { 0.023, 0.025, 0.05, -0.001 })
			{
				Assert.AreEqual(0.0, Lab3Math.ComputeMetalWavelength01(lambda9000, badThickness));
				Assert.AreEqual(0.0, Lab3Math.ComputeMetalZ01(lambda9000, badThickness));
				double sig = Lab3Math.ComputeMetalSignalLevel(0.5, lambda9000, 0.05, badThickness);
				Assert.IsFalse(double.IsNaN(sig) || double.IsInfinity(sig));
				Assert.AreEqual(0.0, sig);
			}

			// 3. H01 cutoff inside valid UI slider range: f = 7500 MHz (lambda = 40 mm), t = 3..5 mm => 2*(a-t) <= 40 mm
			double lambda7500 = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(7500.0);
			foreach (double tMm in new[] { 3.0, 4.0, 5.0 })
			{
				double t = Lab3Math.MillimetersToMeters(tMm);
				Assert.AreEqual(0.0, Lab3Math.ComputeMetalWavelength01(lambda7500, t));
				Lab3Math.PolarizationResult res = Lab3Math.ComputeMetalParameters(lambda7500, 0.05, t);
				Assert.IsTrue(res.IsPropagating);
				Assert.AreEqual(1.0, Complex.Abs(res.ReflectionG), 1e-12);
				Assert.AreEqual(0.0, res.AmplitudeA, 1e-12);
				Assert.AreEqual(0.0, res.EllipticityR, 1e-12);
				Assert.AreEqual(Math.PI / 2.0, res.InclinationAngleBeta, 1e-12);

				double sig = Lab3Math.ComputeMetalSignalLevel(Math.PI / 2.0, lambda7500, 0.05, t);
				Assert.IsFalse(double.IsNaN(sig) || double.IsInfinity(sig));
				Assert.AreEqual(1.0, sig, 1e-12);
			}
		}

		#endregion

		#region Dielectric Plate

		[Test]
		public void DielectricPlate_PermittivityOne_ReducesToZeroReflectionAndZeroPhaseShift()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double l = Lab3Math.MillimetersToMeters(50.0);
			double t = Lab3Math.MillimetersToMeters(2.0);

			Lab3Math.PolarizationResult res = Lab3Math.ComputeDielectricParameters(lambda, l, t, 1.0);

			Assert.IsTrue(res.IsPropagating);
			Assert.AreEqual(res.Wavelength01, res.Wavelength10, 1e-12);
			Assert.AreEqual(res.Z01, res.Z10, 1e-12);
			Assert.AreEqual(res.Z01, res.ZIn.Real, 1e-10);
			Assert.AreEqual(0.0, res.ZIn.Imaginary, 1e-10);
			Assert.AreEqual(0.0, Complex.Abs(res.ReflectionG), 1e-12);
			Assert.AreEqual(1.0, res.AmplitudeA, 1e-12);
			Assert.AreEqual(0.0, res.PhaseShiftPsi, 1e-12);
			Assert.AreEqual(0.0, res.EllipticityR, 1e-12);
			Assert.AreEqual(Math.PI / 4.0, res.InclinationAngleBeta, 1e-12);
		}

		[Test]
		public void DielectricPlate_TypicalPermittivities_MatchAnalyticalFormulasAndBounds()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double a = Lab3Math.WaveguideWidth;
			double l = Lab3Math.MillimetersToMeters(20.0);
			double t = Lab3Math.MillimetersToMeters(2.0);

			foreach (double eps in new[] { 2.25, 4.0, 9.0 })
			{
				double s01 = Math.Sqrt(1.0 - Math.Pow(lambda / (2.0 * a), 2.0));
				double expectedLambda01 = lambda / s01;
				double expectedLambda10 = 1.0 / ((eps - 1.0) * (t / a) * (expectedLambda01 / (lambda * lambda)) + 1.0 / expectedLambda01);
				double expectedZ01 = 120.0 * Math.PI / s01;
				double expectedZ10 = (expectedLambda10 / expectedLambda01) * expectedZ01;
				double expectedPsi = (2.0 * Math.PI / expectedLambda10 - 2.0 * Math.PI / expectedLambda01) * l;

				double phi = 2.0 * Math.PI * l / expectedLambda10;
				double tanPhi = Math.Tan(phi);
				Complex expectedZIn = expectedZ10 * (new Complex(expectedZ01, expectedZ10 * tanPhi) / new Complex(expectedZ10, expectedZ01 * tanPhi));
				Complex expectedG = (expectedZ01 - expectedZIn) / (expectedZ01 + expectedZIn);
				double expectedA = Math.Sqrt(1.0 - Math.Pow(Complex.Abs(expectedG), 2.0));

				Lab3Math.PolarizationResult res = Lab3Math.ComputeDielectricParameters(lambda, l, t, eps);

				Assert.IsTrue(res.IsPropagating);
				Assert.AreEqual(expectedLambda01, res.Wavelength01, 1e-12);
				Assert.AreEqual(expectedLambda10, res.Wavelength10, 1e-12);
				Assert.Less(res.Wavelength10, res.Wavelength01);
				Assert.AreEqual(expectedZ01, res.Z01, 1e-10);
				Assert.AreEqual(expectedZ10, res.Z10, 1e-10);
				Assert.AreEqual(expectedZIn.Real, res.ZIn.Real, 1e-9);
				Assert.AreEqual(expectedZIn.Imaginary, res.ZIn.Imaginary, 1e-9);
				Assert.AreEqual(expectedG.Real, res.ReflectionG.Real, 1e-12);
				Assert.AreEqual(expectedG.Imaginary, res.ReflectionG.Imaginary, 1e-12);
				Assert.LessOrEqual(Complex.Abs(res.ReflectionG), 1.0 + 1e-12);
				Assert.AreEqual(expectedA, res.AmplitudeA, 1e-12);
				Assert.GreaterOrEqual(res.AmplitudeA, 0.0);
				Assert.LessOrEqual(res.AmplitudeA, 1.0);
				Assert.AreEqual(expectedPsi, res.PhaseShiftPsi, 1e-12);
				Assert.GreaterOrEqual(res.EllipticityR, 0.0);
				Assert.LessOrEqual(res.EllipticityR, 1.0);
			}
		}

		[Test]
		public void DielectricPlate_QuarterWaveImpedanceResonance_AvoidsTanSingularity()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double t = Lab3Math.MillimetersToMeters(2.0);
			double eps = 4.0;

			double lambda10 = Lab3Math.ComputeDielectricWavelength10(lambda, t, eps);
			double z01 = Lab3Math.ComputeDielectricZ01(lambda);
			double z10 = Lab3Math.ComputeDielectricZ10(lambda, t, eps);

			double quarterWaveLength = lambda10 / 4.0;
			Complex zIn = Lab3Math.ComputeDielectricZIn(lambda, quarterWaveLength, t, eps);

			Assert.IsFalse(double.IsNaN(zIn.Real) || double.IsInfinity(zIn.Real));
			Assert.IsFalse(double.IsNaN(zIn.Imaginary) || double.IsInfinity(zIn.Imaginary));
			Assert.AreEqual((z10 * z10) / z01, zIn.Real, 1e-9);
			Assert.AreEqual(0.0, zIn.Imaginary, 1e-9);
		}

		[Test]
		public void DielectricPlate_QuarterWavePhaseShift_ProducesNearCircularPolarization()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double t = Lab3Math.MillimetersToMeters(2.0);

			foreach (double eps in new[] { 2.25, 4.0 })
			{
				double lambda01 = Lab3Math.ComputeDielectricWavelength01(lambda);
				double lambda10 = Lab3Math.ComputeDielectricWavelength10(lambda, t, eps);
				double quarterPhaseLength = 0.25 / (1.0 / lambda10 - 1.0 / lambda01);

				Lab3Math.PolarizationResult res = Lab3Math.ComputeDielectricParameters(lambda, quarterPhaseLength, t, eps);
				Assert.AreEqual(Math.PI / 2.0, res.PhaseShiftPsi, 1e-12);
				Assert.Greater(res.EllipticityR, 0.90, $"Quarter-wave dielectric plate (eps={eps}) should be near circular");
			}
		}

		[Test]
		public void DielectricPlate_CutoffAndInvalidParameters_GuardedWithoutNaN()
		{
			double lambdaBelowCutoff = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(6000.0);
			Assert.AreEqual(0.0, Lab3Math.ComputeDielectricSignalLevel(0.4, lambdaBelowCutoff, 0.05, 0.002, 4.0));

			double lambda9000 = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			Assert.AreEqual(0.0, Lab3Math.ComputeDielectricSignalLevel(0.4, lambda9000, -0.01, 0.002, 4.0));
			Assert.AreEqual(0.0, Lab3Math.ComputeDielectricSignalLevel(0.4, lambda9000, 0.05, -0.001, 4.0));
			Assert.AreEqual(0.0, Lab3Math.ComputeDielectricSignalLevel(0.4, lambda9000, 0.05, 0.002, 0.0));
			Assert.AreEqual(0.0, Lab3Math.ComputeDielectricSignalLevel(0.4, lambda9000, 0.05, 0.002, -2.0));
		}

		#endregion

		#region Empty Plate & Common Polarization & A->1 Singularity

		[Test]
		public void EmptyPlate_LinearPolarization_HitsOneAtBetaAndZeroAtBetaPlusMinus90()
		{
			double beta = Lab3Math.EmptyPlateInclinationAngleRadians; // 0 rad (0 deg)

			Assert.AreEqual(1.0, Lab3Math.ComputeEmptySignalLevel(beta), 1e-12);
			Assert.AreEqual(1.0, Lab3Math.ComputeEmptySignalLevel(beta + Math.PI), 1e-12);
			Assert.AreEqual(1.0, Lab3Math.ComputeEmptySignalLevel(beta + 2.0 * Math.PI), 1e-12);

			Assert.AreEqual(0.0, Lab3Math.ComputeEmptySignalLevel(beta + Math.PI / 2.0), 1e-12);
			Assert.AreEqual(0.0, Lab3Math.ComputeEmptySignalLevel(beta - Math.PI / 2.0), 1e-12);

			Assert.AreEqual(0.5, Lab3Math.ComputeEmptySignalLevel(beta + Math.PI / 4.0), 1e-12);
			Assert.AreEqual(0.5, Lab3Math.ComputeEmptySignalLevel(beta - Math.PI / 4.0), 1e-12);
		}

		[Test]
		public void InclinationAngleAndEllipticity_SingularityAtAToOne_SmoothAndFinite()
		{
			double[] amplitudes = { 1.0, 1.0 - 1e-14 };
			double[] phases = { 0.0, Math.PI / 2.0, Math.PI };

			foreach (double a in amplitudes)
			{
				foreach (double psi in phases)
				{
					double beta = Lab3Math.ComputeInclinationAngle(a, psi);
					double r = Lab3Math.ComputeEllipticityCoefficient(a, psi);

					Assert.IsFalse(double.IsNaN(beta) || double.IsInfinity(beta), $"beta non-finite at A={a}, psi={psi}");
					Assert.IsFalse(double.IsNaN(r) || double.IsInfinity(r), $"r non-finite at A={a}, psi={psi}");
					Assert.GreaterOrEqual(r, 0.0);
					Assert.LessOrEqual(r, 1.0);
				}
			}

			// Smooth continuity at psi = 0: A = 1 and A = 1 - 1e-14 both yield +45 deg (+pi/4), NO 90-deg jump
			Assert.AreEqual(Math.PI / 4.0, Lab3Math.ComputeInclinationAngle(1.0, 0.0), 1e-12);
			Assert.AreEqual(Math.PI / 4.0, Lab3Math.ComputeInclinationAngle(1.0 - 1e-14, 0.0), 1e-10);
			Assert.AreEqual(0.0, Lab3Math.ComputeEllipticityCoefficient(1.0, 0.0), 1e-12);

			// Smooth continuity at psi = pi: A = 1 and A = 1 - 1e-14 both yield -45 deg (-pi/4)
			Assert.AreEqual(-Math.PI / 4.0, Lab3Math.ComputeInclinationAngle(1.0, Math.PI), 1e-12);
			Assert.AreEqual(-Math.PI / 4.0, Lab3Math.ComputeInclinationAngle(1.0 - 1e-14, Math.PI), 1e-10);
			Assert.AreEqual(0.0, Lab3Math.ComputeEllipticityCoefficient(1.0, Math.PI), 1e-12);

			// Circular polarization at A = 1, psi = pi/2: r = 1, signal = 1 for every horn angle theta
			double rCircular = Lab3Math.ComputeEllipticityCoefficient(1.0, Math.PI / 2.0);
			double betaCircular = Lab3Math.ComputeInclinationAngle(1.0, Math.PI / 2.0);
			Assert.AreEqual(1.0, rCircular, 1e-12);
			for (double deg = 0.0; deg <= 360.0; deg += 15.0)
			{
				double sig = Lab3Math.ComputePolarizationSignalFactorSquared(
					Lab3Math.DegreesToRadians(deg), betaCircular, rCircular);
				Assert.AreEqual(1.0, sig, 1e-12);
			}
		}

		[Test]
		public void InclinationAngle_MajorAxisQuadrant_MatchesPolarizationEllipsePhysics()
		{
			// For E_vert = A * cos(wt + psi), E_horiz = 1 * cos(wt), psi = 0:
			// Major axis from vertical is atan(1 / A) > 45 deg when 0 < A < 1.
			double beta08 = Lab3Math.ComputeInclinationAngle(0.8, 0.0);
			Assert.AreEqual(Math.Atan(1.0 / 0.8), beta08, 1e-12);

			// For psi = pi, major axis is -atan(1 / A) (equiv. 180 - atan(1 / A)).
			double beta08Pi = Lab3Math.ComputeInclinationAngle(0.8, Math.PI);
			Assert.AreEqual(-Math.Atan(1.0 / 0.8), beta08Pi, 1e-12);

			// For A = 0, purely horizontal polarization -> beta = +90 deg (+pi/2), r = 0.
			Assert.AreEqual(Math.PI / 2.0, Lab3Math.ComputeInclinationAngle(0.0, 0.0), 1e-12);
			Assert.AreEqual(Math.PI / 2.0, Lab3Math.ComputeInclinationAngle(0.0, Math.PI / 3.0), 1e-12);
			Assert.AreEqual(0.0, Lab3Math.ComputeEllipticityCoefficient(0.0, Math.PI / 2.0), 1e-12);
		}

		[Test]
		public void HornAngleSweep_HitsMaxOneAtBetaAndMinRSquaredAtOrthogonal()
		{
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			Lab3Math.PolarizationResult metal = Lab3Math.ComputeMetalParameters(lambda, 0.050, 0.002);
			Lab3Math.PolarizationResult dielectric = Lab3Math.ComputeDielectricParameters(lambda, 0.020, 0.002, 4.0);

			foreach (Lab3Math.PolarizationResult res in new[] { metal, dielectric })
			{
				// Exact max at theta = beta (and beta + pi)
				Assert.AreEqual(1.0, Lab3Math.ComputePolarizationSignalFactorSquared(res.InclinationAngleBeta, res.InclinationAngleBeta, res.EllipticityR), 1e-12);
				Assert.AreEqual(1.0, Lab3Math.ComputePolarizationSignalFactorSquared(res.InclinationAngleBeta + Math.PI, res.InclinationAngleBeta, res.EllipticityR), 1e-12);

				// Exact min = r^2 at theta = beta +/- pi/2
				double expectedMin = res.EllipticityR * res.EllipticityR;
				Assert.AreEqual(expectedMin, Lab3Math.ComputePolarizationSignalFactorSquared(res.InclinationAngleBeta + Math.PI / 2.0, res.InclinationAngleBeta, res.EllipticityR), 1e-12);
				Assert.AreEqual(expectedMin, Lab3Math.ComputePolarizationSignalFactorSquared(res.InclinationAngleBeta - Math.PI / 2.0, res.InclinationAngleBeta, res.EllipticityR), 1e-12);

				// Full 360-degree sweep stays in [r^2, 1] and is 180-degree periodic
				for (double deg = 0.0; deg < 180.0; deg += 5.0)
				{
					double rad = Lab3Math.DegreesToRadians(deg);
					double s0 = Lab3Math.ComputePolarizationSignalFactorSquared(rad, res.InclinationAngleBeta, res.EllipticityR);
					double s180 = Lab3Math.ComputePolarizationSignalFactorSquared(rad + Math.PI, res.InclinationAngleBeta, res.EllipticityR);

					Assert.GreaterOrEqual(s0, expectedMin - 1e-12);
					Assert.LessOrEqual(s0, 1.0 + 1e-12);
					Assert.AreEqual(s0, s180, 1e-12);
				}
			}
		}

		[Test]
		public void ComputeReceiverSignalUs_MatchesFullMathModelsEquationAcrossModes()
		{
			double beta = Lab3Math.DegreesToRadians(50.0);
			double r = 0.4;
			double thetaDeg = 20.0;
			double nGen = 1.25;
			double nRec = 1.5;
			double nZero = 0.09;

			// 1. Receiver OFF (p_п = 0) -> U_s = 0
			Assert.AreEqual(0.0, Lab3Math.ComputeReceiverSignalUs(1.0, 0.0, 0.0, nZero, nRec, nGen, thetaDeg, beta, r), 1e-12);

			// 2. Zero-set mode (p_ун = 1, p_п = 1) -> U_s = 100 * n_ун
			Assert.AreEqual(nZero * 100.0, Lab3Math.ComputeReceiverSignalUs(1.0, 1.0, 1.0, nZero, nRec, nGen, thetaDeg, beta, r), 1e-12);

			// 3. Generator OFF (p_г = 0, p_п = 1, p_ун = 0) -> U_s = 100 * n_ун
			Assert.AreEqual(nZero * 100.0, Lab3Math.ComputeReceiverSignalUs(0.0, 1.0, 0.0, nZero, nRec, nGen, thetaDeg, beta, r), 1e-12);

			// 4. Active measurement (p_п = 1, p_г = 1, p_ун = 0)
			double cosTerm = Math.Abs(Math.Cos(Lab3Math.DegreesToRadians(thetaDeg) - beta));
			double expectedUs = (Math.Pow(nGen * (cosTerm * (1.0 - r) + r), 2.0) * nRec + nZero) * 100.0;
			double actualUs = Lab3Math.ComputeReceiverSignalUs(1.0, 1.0, 0.0, nZero, nRec, nGen, thetaDeg, beta, r);
			Assert.AreEqual(expectedUs, actualUs, 1e-10);
		}

		#endregion

		#region PhaseShiftPlate Hierarchy & Lab3Calculation Component Tests

		[Test]
		public void PhaseShiftPlateHierarchy_DirectInstances_MatchLab3Math()
		{
			double freqHz = Lab3Math.MHzToHz(9000.0);
			float angleRad = (float)Lab3Math.DegreesToRadians(35.0);

			// EmptyPhaseShiftPlate: NO * 100 scaling bug; linear polarization with beta = 0
			PhaseShiftPlate empty = (PhaseShiftPlate)Activator.CreateInstance(EmptyPlateType, 0f, 0f);
			double lambda = empty.GetVariantWavelength(freqHz);
			Assert.AreEqual(Lab3Math.ComputeFreeSpaceWavelength(freqHz), lambda, 1e-12);
			double emptySignal = empty.GetReceiverSignalLevel(angleRad, lambda);
			Assert.AreEqual(Lab3Math.ComputeEmptySignalLevel(angleRad), emptySignal, 1e-12);
			Assert.LessOrEqual(emptySignal, 1.0);

			// MetalPhaseShiftPlate (length & thickness in meters)
			float lengthM = 0.050f;
			float thicknessM = 0.002f;
			PhaseShiftPlate metal = (PhaseShiftPlate)Activator.CreateInstance(MetalPlateType, lengthM, thicknessM);
			Assert.AreEqual(
				Lab3Math.ComputeMetalSignalLevel(angleRad, lambda, lengthM, thicknessM),
				metal.GetReceiverSignalLevel(angleRad, lambda),
				1e-12);

			// DielectricPhaseShiftPlate (length & thickness in meters, resistance = eps)
			double eps = 4.0;
			PhaseShiftPlate dielectric = (PhaseShiftPlate)Activator.CreateInstance(DielectricPlateType, lengthM, thicknessM, eps);
			Assert.AreEqual(
				Lab3Math.ComputeDielectricSignalLevel(angleRad, lambda, lengthM, thicknessM, eps),
				dielectric.GetReceiverSignalLevel(angleRad, lambda),
				1e-12);
		}

		[Test]
		public void Lab3Calculation_InitAndSetPhaseShiftPlate_ConvertsMmToMetersAndSquaresPowerFactor()
		{
			Lab3Rig rig = CreateLab3Rig(initialAngleDegrees: 30f);
			rig.Calculation.Init();

			// Verify Init creates EmptyPhaseShiftPlate
			PhaseShiftPlate initialPlate = GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate");
			Assert.IsNotNull(initialPlate);
			Assert.AreEqual(EmptyPlateType, initialPlate.GetType());

			// Empty plate at theta = 30 deg, n_г = 1.5, f = 9000 MHz -> (1.5 * cos(30 deg))^2 = 2.25 * 0.75 = 1.6875
			float emptyVal = rig.Calculation.CalculateValue(1.5f, 9000f);
			double expectedEmpty = Math.Pow(1.5 * Math.Cos(Lab3Math.DegreesToRadians(30.0)), 2.0);
			Assert.AreEqual(expectedEmpty, emptyVal, 1e-5);
			Assert.AreEqual(expectedEmpty, rig.Calculation.value, 1e-5);

			// Verify quadratic scaling with PowerFactor (n_г = 2.0 -> 4x of n_г = 1.0)
			float valP1 = rig.Calculation.CalculateValue(1.0f, 9000f);
			float valP2 = rig.Calculation.CalculateValue(2.0f, 9000f);
			Assert.AreEqual(4.0 * valP1, valP2, 1e-5);

			// Metal plate via SetPhaseShiftPlate (inputs in MILLIMETERS: 50 mm, 2 mm)
			rig.Calculation.SetPhaseShiftPlate(PlateType.Metal, plateLength: 50f, plateThickness: 2f);
			Assert.AreEqual(MetalPlateType, GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate").GetType());

			float metalVal = rig.Calculation.CalculateValue(1.2f, 9000f);
			double lambda9000 = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(9000.0);
			double expectedMetal = Lab3Math.ComputeCalculatorValue(
				1.2,
				Lab3Math.ComputeMetalSignalLevel(Lab3Math.DegreesToRadians(30.0), lambda9000, 0.050, 0.002));
			Assert.AreEqual(expectedMetal, metalVal, 1e-5);

			// Dielectric plate via SetPhaseShiftPlate (inputs in MILLIMETERS: 20 mm, 2 mm, eps = 4)
			rig.Calculation.SetPhaseShiftPlate(PlateType.Dielectric, plateLength: 20f, plateThickness: 2f, plateResistance: 4f);
			Assert.AreEqual(DielectricPlateType, GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate").GetType());

			rig.RotateTransform.rotation = Quaternion.Euler(0f, 0f, 60f);
			float dielectricVal = rig.Calculation.CalculateValue(0.8f, 9000f);
			double expectedDielectric = Lab3Math.ComputeCalculatorValue(
				0.8,
				Lab3Math.ComputeDielectricSignalLevel(Lab3Math.DegreesToRadians(60.0), lambda9000, 0.020, 0.002, 4.0));
			Assert.AreEqual(expectedDielectric, dielectricVal, 1e-5);

			// PlateType.None restores EmptyPhaseShiftPlate
			rig.Calculation.SetPhaseShiftPlate(PlateType.None);
			Assert.AreEqual(EmptyPlateType, GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate").GetType());

			// SendFrequency & SendPowerFactor forward to ReceivingAntenna
			rig.Calculation.SendFrequency(9500f);
			rig.Calculation.SendPowerFactor(1.4f);
			Assert.AreEqual(9500f, rig.Antenna.Frequency, 1e-5f);
			Assert.AreEqual(1.4f, rig.Antenna.PowerFactor, 1e-5f);
		}

		[Test]
		public void Lab3Calculation_EdgeCasesAndNullAntenna_NeverReturnsNaNOrInfinity()
		{
			Lab3Rig rig = CreateLab3Rig(initialAngleDegrees: 45f);
			rig.Calculation.Init();

			// Generator off / zero or negative frequency / NaN / Infinity
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(1f, 0f));
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(1f, -9000f));
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(float.NaN, 9000f));
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(1f, float.NaN));
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(float.PositiveInfinity, 9000f));
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(1f, float.PositiveInfinity));

			// Metal plate below H10 cutoff and with thickness >= waveguide width (25 mm >= 23 mm)
			rig.Calculation.SetPhaseShiftPlate(PlateType.Metal, 50f, 2f);
			float cutoffVal = rig.Calculation.CalculateValue(1f, 5000f);
			Assert.IsFalse(float.IsNaN(cutoffVal) || float.IsInfinity(cutoffVal));
			Assert.AreEqual(0f, cutoffVal);

			rig.Calculation.SetPhaseShiftPlate(PlateType.Metal, 50f, 25f);
			float blockedVal = rig.Calculation.CalculateValue(1f, 9000f);
			Assert.IsFalse(float.IsNaN(blockedVal) || float.IsInfinity(blockedVal));
			Assert.AreEqual(0f, blockedVal);

			// Null _receivingAntenna guard
			GameObject bareGo = CreateTrackedGameObject("BareLab3Calc");
			Lab3Calculation bareCalc = bareGo.AddComponent<Lab3Calculation>();
			bareCalc.Init();
			Assert.AreEqual(0f, bareCalc.CalculateValue(1f, 9000f));
			Assert.DoesNotThrow(() => bareCalc.SendFrequency(9000f));
			Assert.DoesNotThrow(() => bareCalc.SendPowerFactor(1f));
		}

		#endregion
	}
}
