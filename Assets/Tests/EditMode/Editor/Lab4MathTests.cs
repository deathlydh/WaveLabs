using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;
using WaveProject.Interaction;
using WaveProject.PhysicsModels;
using WaveProject.Station;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class Lab4MathTests
	{
		private static readonly Assembly RuntimeAssembly = typeof(Receiver).Assembly;

		private static readonly Type RotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.RotateInteractable", throwOnError: true);

		private static readonly Type SwitcherType =
			RuntimeAssembly.GetType("WaveProject.Interaction.Switcher", throwOnError: true);

		private static readonly Type ToggleType =
			RuntimeAssembly.GetType("WaveProject.Interaction.Toggle", throwOnError: true);

		private static readonly Type InfiniteRotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InfiniteRotateInteractable", throwOnError: true);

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

		private T Track<T>(T obj) where T : UnityEngine.Object
		{
			if (obj != null)
			{
				_createdObjects.Add(obj);
			}

			return obj;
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

		private static object InvokeMethod(object target, string methodName, params object[] args)
		{
			Type current = target.GetType();
			while (current != null)
			{
				MethodInfo[] methods = current.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
				foreach (MethodInfo mi in methods)
				{
					if (mi.Name == methodName && mi.GetParameters().Length == args.Length)
					{
						return mi.Invoke(target, args);
					}
				}

				current = current.BaseType;
			}

			Assert.Fail($"Method '{methodName}' with {args.Length} arg(s) not found on type '{target.GetType().FullName}'.");
			return null;
		}

		private static void RunAllowingEditModeMaterialLog(Action action)
		{
			bool previous = LogAssert.ignoreFailingMessages;
			LogAssert.ignoreFailingMessages = true;
			try
			{
				action();
			}
			finally
			{
				LogAssert.ignoreFailingMessages = previous;
			}
		}

		private Component CreateRotateHandle(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component handle = go.AddComponent(RotateInteractableType);
			SetField(handle, "<Outline>k__BackingField", outline);
			SetField(handle, "<ExitAxis>k__BackingField", Vector3.right);
			SetField(handle, "<AngleRange>k__BackingField", 90f);
			return handle;
		}

		private StateRotateInteractable CreateStateRotateHandle(string name, List<float> states)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			StateRotateInteractable handle = go.AddComponent<StateRotateInteractable>();
			SetField(handle, "<Outline>k__BackingField", outline);
			SetField(handle, "<ExitAxis>k__BackingField", Vector3.right);
			SetField(handle, "<AngleRange>k__BackingField", 90f);
			handle.states = new List<float>(states);
			return handle;
		}

		private Component CreateInfiniteRotatePart(string name, Vector3 exitAxis)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component part = go.AddComponent(InfiniteRotateInteractableType);
			SetField(part, "<Outline>k__BackingField", outline);
			SetField(part, "<ExitAxis>k__BackingField", exitAxis);
			return part;
		}

		private Component CreateToggle(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component toggle = go.AddComponent(ToggleType);
			SetField(toggle, "<Outline>k__BackingField", outline);
			SetField(toggle, "_toggled", new UnityEvent<bool>());
			return toggle;
		}

		private Component CreateSwitcher(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component switcher = go.AddComponent(SwitcherType);
			SetField(switcher, "<Outline>k__BackingField", outline);
			SetField(switcher, "_toggled", new UnityEvent<bool>());
			return switcher;
		}

		private MeshRenderer CreateIndicatorRenderer(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			MeshRenderer renderer = go.AddComponent<MeshRenderer>();
			Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Sprites/Default");
			Material mat = Track(new Material(shader));
			renderer.sharedMaterial = mat;
			return renderer;
		}

		private static void DestroyInstantiatedRendererMaterials(params MeshRenderer[] renderers)
		{
			foreach (MeshRenderer r in renderers)
			{
				if (r != null && r.sharedMaterial != null)
				{
					UnityEngine.Object.DestroyImmediate(r.sharedMaterial);
				}
			}
		}

		#endregion

		#region Random Initialization

		[Test]
		public void SampleRandomParameters_StaysWithinBoundsAndVaries()
		{
			var rng = new System.Random(4242);
			var distinctTheta = new HashSet<double>();
			var distinctGamma = new HashSet<double>();

			for (int i = 0; i < 200; i++)
			{
				double theta = Lab4Math.SampleInitialPolarizationAngleDeg(rng);
				double gamma = Lab4Math.SampleFerriteAttenuationDiffDb(rng);

				Assert.GreaterOrEqual(theta, Lab4Math.MinInitialPolarizationAngleDeg, $"Iteration {i}: theta_init below 110 deg");
				Assert.LessOrEqual(theta, Lab4Math.MaxInitialPolarizationAngleDeg, $"Iteration {i}: theta_init above 130 deg");

				Assert.GreaterOrEqual(gamma, Lab4Math.MinFerriteAttenuationDiffDb, $"Iteration {i}: gamma below 10 dB");
				Assert.LessOrEqual(gamma, Lab4Math.MaxFerriteAttenuationDiffDb, $"Iteration {i}: gamma above 20 dB");

				distinctTheta.Add(theta);
				distinctGamma.Add(gamma);
			}

			Assert.Greater(distinctTheta.Count, 10, "theta_init samples should vary");
			Assert.Greater(distinctGamma.Count, 10, "gamma samples should vary");
		}

		[Test]
		public void SampleRandomParameters_NormalizedBoundariesAndGuards()
		{
			Assert.AreEqual(110.0, Lab4Math.SampleInitialPolarizationAngleDeg(0.0), 1e-12);
			Assert.AreEqual(120.0, Lab4Math.SampleInitialPolarizationAngleDeg(0.5), 1e-12);
			Assert.AreEqual(130.0, Lab4Math.SampleInitialPolarizationAngleDeg(1.0), 1e-12);
			Assert.AreEqual(110.0, Lab4Math.SampleInitialPolarizationAngleDeg(-0.5), 1e-12);
			Assert.AreEqual(130.0, Lab4Math.SampleInitialPolarizationAngleDeg(2.0), 1e-12);
			Assert.AreEqual(110.0, Lab4Math.SampleInitialPolarizationAngleDeg(double.NaN), 1e-12);

			Assert.AreEqual(10.0, Lab4Math.SampleFerriteAttenuationDiffDb(0.0), 1e-12);
			Assert.AreEqual(15.0, Lab4Math.SampleFerriteAttenuationDiffDb(0.5), 1e-12);
			Assert.AreEqual(20.0, Lab4Math.SampleFerriteAttenuationDiffDb(1.0), 1e-12);
			Assert.AreEqual(10.0, Lab4Math.SampleFerriteAttenuationDiffDb(-1.0), 1e-12);
			Assert.AreEqual(20.0, Lab4Math.SampleFerriteAttenuationDiffDb(3.0), 1e-12);
			Assert.AreEqual(10.0, Lab4Math.SampleFerriteAttenuationDiffDb(double.NaN), 1e-12);

			Assert.Throws<ArgumentNullException>(() => Lab4Math.SampleInitialPolarizationAngleDeg((System.Random)null));
			Assert.Throws<ArgumentNullException>(() => Lab4Math.SampleFerriteAttenuationDiffDb((System.Random)null));
		}

		[Test]
		public void Lab4Calculation_Init_RandomizesGammaOnlyAndUsesDeterministicFallbackWithoutPowerUnit()
		{
			GameObject go = CreateTrackedGameObject("Lab4CalcInitTest");
			Lab4Calculation calc = go.AddComponent<Lab4Calculation>();

			var gammaValues = new HashSet<float>();

			for (int i = 0; i < 150; i++)
			{
				calc.Init();

				float thetaInit = calc.InitialPolarizationAngleDeg;
				float gammaDb = calc.FerriteAttenuationDiffDb;

				// Finding A6: without PowerUnit, Lab4Calculation must NOT draw an independent random theta_0;
				// it uses the deterministic fallback midpoint (120 deg).
				Assert.AreEqual(Lab4Calculation.FallbackInitialPolarizationAngleDeg, thetaInit, 1e-6f,
					$"Iteration {i}: expected deterministic fallback theta_init without PowerUnit");
				Assert.AreEqual(Lab4Calculation.FallbackInitialPolarizationAngleDeg, calc.PolarizationAngleDeg, 1e-6f,
					$"Iteration {i}: betta should match fallback when PowerUnit is absent");

				Assert.GreaterOrEqual(gammaDb, 10f, $"Iteration {i}: gamma < 10");
				Assert.LessOrEqual(gammaDb, 20f, $"Iteration {i}: gamma > 20");

				gammaValues.Add(gammaDb);
			}

			Assert.Greater(gammaValues.Count, 10, "Lab4Calculation.Init() must vary gamma across calls");

			// Verify forced gamma is overwritten / reset on Init()
			SetField(calc, "ferriteDiff", -999f);
			calc.Init();

			Assert.GreaterOrEqual(calc.FerriteAttenuationDiffDb, 10f);
			Assert.LessOrEqual(calc.FerriteAttenuationDiffDb, 20f);
		}

		[Test]
		public void Lab4Calculation_And_PowerUnit_ShareSingleRandomTheta0Source()
		{
			GameObject root = CreateTrackedGameObject("Lab4SingleTheta0Root");
			PowerUnit powerUnit = root.AddComponent<PowerUnit>();
			Lab4Calculation calc = root.AddComponent<Lab4Calculation>();
			SetField(calc, "powerUnit", powerUnit);

			// 1. Before PowerUnit.Init(), Lab4Calculation.Init() uses deterministic fallback (120 deg)
			calc.Init();
			Assert.AreEqual(Lab4Calculation.FallbackInitialPolarizationAngleDeg, calc.InitialPolarizationAngleDeg, 1e-6f);

			// 2. Once PowerUnit.Init() runs, PowerUnit is the single source of truth for theta_0 in [110, 130] deg
			var distinctPowerUnitThetas = new HashSet<float>();
			for (int i = 0; i < 50; i++)
			{
				RunAllowingEditModeMaterialLog(() => powerUnit.Init());
				calc.Init();

				float unitTheta = powerUnit.InitialPolarizationAngleDeg;
				Assert.GreaterOrEqual(unitTheta, 110f, $"Run {i}: PowerUnit theta_0 < 110");
				Assert.LessOrEqual(unitTheta, 130f, $"Run {i}: PowerUnit theta_0 > 130");
				Assert.AreEqual(unitTheta, calc.InitialPolarizationAngleDeg, 1e-6f,
					$"Run {i}: Lab4Calculation.InitialPolarizationAngleDeg must match PowerUnit");
				Assert.AreEqual(unitTheta, calc.PolarizationAngleDeg, 1e-6f,
					$"Run {i}: Lab4Calculation.PolarizationAngleDeg must match PowerUnit at I=0");

				distinctPowerUnitThetas.Add(unitTheta);
			}

			Assert.Greater(distinctPowerUnitThetas.Count, 10, "PowerUnit.Init() must vary theta_0 across runs");

			// 3. Re-calling Lab4Calculation.Init() MUST NOT change theta_0 (only gamma re-rolls)
			float lockedUnitTheta = powerUnit.InitialPolarizationAngleDeg;
			var gammasAfterReinit = new HashSet<float>();
			for (int i = 0; i < 30; i++)
			{
				calc.Init();
				Assert.AreEqual(lockedUnitTheta, powerUnit.InitialPolarizationAngleDeg, 1e-6f);
				Assert.AreEqual(lockedUnitTheta, calc.InitialPolarizationAngleDeg, 1e-6f);
				Assert.AreEqual(lockedUnitTheta, calc.PolarizationAngleDeg, 1e-6f);
				gammasAfterReinit.Add(calc.FerriteAttenuationDiffDb);
			}

			Assert.Greater(gammasAfterReinit.Count, 5, "Lab4Calculation.Init() should re-roll gamma without altering PowerUnit theta_0");
		}

		#endregion

		#region Polarization Angle beta(I)

		[Test]
		public void CalculatePolarizationAngleDeg_ExactReferencePoints()
		{
			const double thetaInit = 120.0;

			// I = 0 A -> beta = theta_init
			Assert.AreEqual(thetaInit, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 0.0), 1e-12);

			// I = 0.15 A -> 0.15 / 0.30 = 0.5 -> beta = 120 + 100 * 0.5^1.25
			double expectedAt015 = thetaInit + 100.0 * Math.Pow(0.5, 1.25);
			Assert.AreEqual(expectedAt015, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 0.15), 1e-12);
			Assert.AreEqual(162.04482076268573, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 0.15), 1e-9);

			// I = 0.5 A -> 0.5 / 0.65 -> beta = 120 + 100 * (0.5 / 0.65)^1.25
			double expectedAt050 = thetaInit + 100.0 * Math.Pow(0.5 / 0.65, 1.25);
			Assert.AreEqual(expectedAt050, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 0.5), 1e-12);
			Assert.AreEqual(192.03951986191387, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 0.5), 1e-9);

			// I = 1.0 A -> 1.0 / 1.15 -> beta = 120 + 100 * (1.0 / 1.15)^1.25
			double expectedAt100 = thetaInit + 100.0 * Math.Pow(1.0 / 1.15, 1.25);
			Assert.AreEqual(expectedAt100, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 1.0), 1e-12);
			Assert.AreEqual(203.97068568701326, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 1.0), 1e-9);
		}

		[Test]
		public void CalculatePolarizationAngleDeg_IsStrictlyMonotonicInCurrent()
		{
			const double thetaInit = 115.0;
			double previous = Lab4Math.CalculatePolarizationAngleDeg(thetaInit, 0.0);

			for (int step = 1; step <= 20; step++)
			{
				double current = step * 0.05; // 0.05 .. 1.00 A
				double beta = Lab4Math.CalculatePolarizationAngleDeg(thetaInit, current);

				Assert.Greater(beta, previous, $"beta({current:F2}) should exceed beta({(step - 1) * 0.05:F2})");
				Assert.Less(beta, thetaInit + 100.0, $"beta({current:F2}) must remain below asymptote theta_init + 100");
				previous = beta;
			}
		}

		[Test]
		public void CalculatePolarizationAngleDeg_NegativeAndNonFiniteGuardsNeverReturnNaN()
		{
			const double thetaInit = 125.0;

			double[] negativeOrBadCurrents = { -1e-6, -0.05, -0.15, -1.0, -100.0, double.NegativeInfinity, double.NaN };
			foreach (double badCurrent in negativeOrBadCurrents)
			{
				double beta = Lab4Math.CalculatePolarizationAngleDeg(thetaInit, badCurrent);
				Assert.IsFalse(double.IsNaN(beta), $"NaN returned for I={badCurrent}");
				Assert.IsFalse(double.IsInfinity(beta), $"Infinity returned for I={badCurrent}");
				Assert.AreEqual(thetaInit, beta, 1e-12, $"Clamped negative/NaN current I={badCurrent} must return theta_init");
			}

			// +Infinity approaches asymptote theta_init + 100
			Assert.AreEqual(thetaInit + 100.0, Lab4Math.CalculatePolarizationAngleDeg(thetaInit, double.PositiveInfinity), 1e-12);

			// Non-finite theta_init guarded cleanly
			Assert.AreEqual(0.0, Lab4Math.CalculatePolarizationAngleDeg(double.NaN, 0.5), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculatePolarizationAngleDeg(double.PositiveInfinity, 0.5), 1e-12);
		}

		#endregion

		#region Generator Amplitude U_g and Ferrite Factor L_phi

		[Test]
		public void CalculateGeneratorAmplitude_ExactReferencePointsAndMonotonicDecrease()
		{
			Assert.AreEqual(10.0, Lab4Math.CalculateGeneratorAmplitude(20.0), 1e-12);
			Assert.AreEqual(1.0, Lab4Math.CalculateGeneratorAmplitude(40.0), 1e-12);
			Assert.AreEqual(0.1, Lab4Math.CalculateGeneratorAmplitude(60.0), 1e-12);
			Assert.AreEqual(0.01, Lab4Math.CalculateGeneratorAmplitude(80.0), 1e-12);
			Assert.AreEqual(Math.Sqrt(10.0), Lab4Math.CalculateGeneratorAmplitude(30.0), 1e-12);

			// Higher attenuation (dB) must strictly decrease generator amplitude
			double prev = Lab4Math.CalculateGeneratorAmplitude(20.0);
			for (int db = 25; db <= 80; db += 5)
			{
				double curr = Lab4Math.CalculateGeneratorAmplitude(db);
				Assert.Less(curr, prev, $"U_g({db} dB) must be smaller than U_g({db - 5} dB)");
				prev = curr;
			}

			// Non-finite guards
			Assert.AreEqual(0.0, Lab4Math.CalculateGeneratorAmplitude(double.NaN), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculateGeneratorAmplitude(double.PositiveInfinity), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculateGeneratorAmplitude(double.NegativeInfinity), 1e-12);
		}

		[Test]
		public void CalculateFerriteAttenuationFactor_ExactReferencePoints()
		{
			Assert.AreEqual(1.0, Lab4Math.CalculateFerriteAttenuationFactor(0.0), 1e-12);
			Assert.AreEqual(Math.Sqrt(10.0), Lab4Math.CalculateFerriteAttenuationFactor(10.0), 1e-12);
			Assert.AreEqual(Math.Pow(10.0, 0.75), Lab4Math.CalculateFerriteAttenuationFactor(15.0), 1e-12);
			Assert.AreEqual(10.0, Lab4Math.CalculateFerriteAttenuationFactor(20.0), 1e-12);

			// Non-finite guards
			Assert.AreEqual(0.0, Lab4Math.CalculateFerriteAttenuationFactor(double.NaN), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculateFerriteAttenuationFactor(double.PositiveInfinity), 1e-12);
		}

		#endregion

		#region Forward vs Reversed Ratio & Horn Angle Sweep

		[Test]
		public void CalculateSignalSquared_ReversedToForwardRatioEqualsLPhiSquared()
		{
			double[] gammas = { 10.0, 12.5, 15.0, 17.5, 20.0 };
			double[] attenuations = { 20.0, 40.0, 60.0, 80.0 };
			const double betaDeg = 147.3;
			const double hornDeg = 172.3; // delta = 25 deg -> cos(25 deg) != 0

			foreach (double gamma in gammas)
			{
				double expectedRatio = Math.Pow(10.0, gamma / 10.0); // L_phi^2 = (10^(gamma/20))^2 = 10^(gamma/10)
				double lPhi = Lab4Math.CalculateFerriteAttenuationFactor(gamma);
				Assert.AreEqual(expectedRatio, lPhi * lPhi, 1e-10);

				foreach (double ngDb in attenuations)
				{
					double forward = Lab4Math.CalculateSignalSquared(ngDb, hornDeg, betaDeg, gamma, reversed: false);
					double reversed = Lab4Math.CalculateSignalSquared(ngDb, hornDeg, betaDeg, gamma, reversed: true);

					Assert.Greater(forward, 0.0);
					Assert.AreEqual(expectedRatio, reversed / forward, expectedRatio * 1e-11,
						$"Ratio mismatch at gamma={gamma} dB, n_g={ngDb} dB");
				}
			}

			// Specifically verify endpoints: gamma=10 dB -> 10x, gamma=20 dB -> 100x
			double fwd10 = Lab4Math.CalculateSignalSquared(40.0, betaDeg, betaDeg, 10.0, reversed: false);
			double rev10 = Lab4Math.CalculateSignalSquared(40.0, betaDeg, betaDeg, 10.0, reversed: true);
			Assert.AreEqual(10.0, rev10 / fwd10, 1e-12);

			double fwd20 = Lab4Math.CalculateSignalSquared(40.0, betaDeg, betaDeg, 20.0, reversed: false);
			double rev20 = Lab4Math.CalculateSignalSquared(40.0, betaDeg, betaDeg, 20.0, reversed: true);
			Assert.AreEqual(100.0, rev20 / fwd20, 1e-12);
		}

		[Test]
		public void CalculateSignalSquared_HornAngleSweep_MaxNullPeriodicityAndDegreesToRadians()
		{
			const double betaDeg = 135.0;
			const double ngDb = 40.0; // U_g = 1.0
			const double gammaDb = 16.0;
			double lPhiSquared = Math.Pow(10.0, gammaDb / 10.0);

			// Maximum at theta == beta
			Assert.AreEqual(1.0, Lab4Math.CalculateSignalSquared(ngDb, betaDeg, betaDeg, gammaDb, reversed: false), 1e-12);
			Assert.AreEqual(lPhiSquared, Lab4Math.CalculateSignalSquared(ngDb, betaDeg, betaDeg, gammaDb, reversed: true), 1e-10);

			// Zero at theta == beta +/- 90 deg
			Assert.AreEqual(0.0, Lab4Math.CalculateSignalSquared(ngDb, betaDeg + 90.0, betaDeg, gammaDb, reversed: false), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculateSignalSquared(ngDb, betaDeg - 90.0, betaDeg, gammaDb, reversed: false), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculateSignalSquared(ngDb, betaDeg + 90.0, betaDeg, gammaDb, reversed: true), 1e-12);
			Assert.AreEqual(0.0, Lab4Math.CalculateSignalSquared(ngDb, betaDeg - 90.0, betaDeg, gammaDb, reversed: true), 1e-12);

			// Known intermediate angles (explicitly verifies degrees -> radians conversion!)
			// cos^2(45 deg) = 0.5, cos^2(60 deg) = 0.25, cos^2(30 deg) = 0.75
			Assert.AreEqual(0.5, Lab4Math.CalculateSignalSquared(ngDb, betaDeg + 45.0, betaDeg, gammaDb, reversed: false), 1e-12);
			Assert.AreEqual(0.5, Lab4Math.CalculateSignalSquared(ngDb, betaDeg - 45.0, betaDeg, gammaDb, reversed: false), 1e-12);
			Assert.AreEqual(0.25, Lab4Math.CalculateSignalSquared(ngDb, betaDeg + 60.0, betaDeg, gammaDb, reversed: false), 1e-12);
			Assert.AreEqual(0.75, Lab4Math.CalculateSignalSquared(ngDb, betaDeg + 30.0, betaDeg, gammaDb, reversed: false), 1e-12);

			// 180-degree periodicity across full sweep
			for (double theta = 0.0; theta < 180.0; theta += 11.25)
			{
				double baseFwd = Lab4Math.CalculateSignalSquared(ngDb, theta, betaDeg, gammaDb, reversed: false);
				double plus180Fwd = Lab4Math.CalculateSignalSquared(ngDb, theta + 180.0, betaDeg, gammaDb, reversed: false);
				double minus180Fwd = Lab4Math.CalculateSignalSquared(ngDb, theta - 180.0, betaDeg, gammaDb, reversed: false);
				double plus360Fwd = Lab4Math.CalculateSignalSquared(ngDb, theta + 360.0, betaDeg, gammaDb, reversed: false);

				Assert.AreEqual(baseFwd, plus180Fwd, 1e-12, $"180 deg periodicity failed at theta={theta}");
				Assert.AreEqual(baseFwd, minus180Fwd, 1e-12, $"-180 deg periodicity failed at theta={theta}");
				Assert.AreEqual(baseFwd, plus360Fwd, 1e-12, $"360 deg periodicity failed at theta={theta}");

				double baseRev = Lab4Math.CalculateSignalSquared(ngDb, theta, betaDeg, gammaDb, reversed: true);
				double plus180Rev = Lab4Math.CalculateSignalSquared(ngDb, theta + 180.0, betaDeg, gammaDb, reversed: true);
				Assert.AreEqual(baseRev, plus180Rev, 1e-10, $"Reversed 180 deg periodicity failed at theta={theta}");
			}
		}

		#endregion

		#region End-to-End Receiver Reading U_s

		[Test]
		public void CalculateReceiverReading_EndToEndControlsAndScaleMultipliersNx()
		{
			const double thetaInit = 120.0;
			const double currentAmp = 0.15; // beta = 120 + 100 * 0.5^1.25
			double beta = Lab4Math.CalculatePolarizationAngleDeg(thetaInit, currentAmp);
			const double hornDeg = 162.04482076268573; // aligned with beta -> |cos| = 1
			const double ngDb = 40.0; // U_g = 1.0
			const double gammaDb = 20.0; // L_phi = 10.0, L_phi^2 = 100.0
			const double receiverGain = 1.5; // n_p
			const double zeroOffset = 0.08; // n_un -> 8.0 divisions

			// 1. Receiver OFF (p_p = 0) -> U_s = 0 regardless of other controls
			Assert.AreEqual(0.0, Lab4Math.CalculateReceiverReadingFromCurrent(
				ngDb, hornDeg, thetaInit, currentAmp, gammaDb,
				reversed: false, generatorPowerOn: true, receiverPowerOn: false, zeroSetOn: false,
				receiverGain, scaleMultiplier: 1.0, zeroOffset), 1e-12);

			// 2. Generator OFF (p_g = 0), Receiver ON (p_p = 1) -> U_s = n_un * 100
			Assert.AreEqual(zeroOffset * 100.0, Lab4Math.CalculateReceiverReadingFromCurrent(
				ngDb, hornDeg, thetaInit, currentAmp, gammaDb,
				reversed: true, generatorPowerOn: false, receiverPowerOn: true, zeroSetOn: false,
				receiverGain, scaleMultiplier: 1.0, zeroOffset), 1e-12);

			// 3. Zero-set mode ON (p_un = 1), Generator ON, Receiver ON -> U_s = n_un * 100
			Assert.AreEqual(zeroOffset * 100.0, Lab4Math.CalculateReceiverReadingFromCurrent(
				ngDb, hornDeg, thetaInit, currentAmp, gammaDb,
				reversed: true, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: true,
				receiverGain, scaleMultiplier: 1.0, zeroOffset), 1e-12);

			// 4. Normal measurement mode across n_x in {1, 10, 100} (forward & reversed)
			double[] multipliers = { 1.0, 10.0, 100.0 };
			foreach (double nx in multipliers)
			{
				double expectedFwd = (1.0 * (receiverGain / nx) + zeroOffset) * 100.0;
				double actualFwd = Lab4Math.CalculateReceiverReadingFromCurrent(
					ngDb, hornDeg, thetaInit, currentAmp, gammaDb,
					reversed: false, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
					receiverGain, scaleMultiplier: nx, zeroOffset);

				Assert.AreEqual(expectedFwd, actualFwd, 1e-9, $"Forward U_s mismatch at n_x={nx}");

				double expectedRev = (100.0 * (receiverGain / nx) + zeroOffset) * 100.0;
				double actualRev = Lab4Math.CalculateReceiverReadingFromCurrent(
					ngDb, hornDeg, thetaInit, currentAmp, gammaDb,
					reversed: true, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
					receiverGain, scaleMultiplier: nx, zeroOffset);

				Assert.AreEqual(expectedRev, actualRev, 1e-8, $"Reversed U_s mismatch at n_x={nx}");

				// Signal contribution above zeroOffset scales by L_phi^2 = 100
				double fwdSignal = actualFwd - zeroOffset * 100.0;
				double revSignal = actualRev - zeroOffset * 100.0;
				Assert.AreEqual(100.0, revSignal / fwdSignal, 1e-9, $"Reversed/forward signal ratio mismatch at n_x={nx}");
			}

			// 5. Direct overload matches FromCurrent overload
			double directUs = Lab4Math.CalculateReceiverReading(
				ngDb, hornDeg, beta, gammaDb,
				reversed: false, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
				receiverGain, scaleMultiplier: 10.0, zeroOffset);
			double fromCurrentUs = Lab4Math.CalculateReceiverReadingFromCurrent(
				ngDb, hornDeg, thetaInit, currentAmp, gammaDb,
				reversed: false, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
				receiverGain, scaleMultiplier: 10.0, zeroOffset);
			Assert.AreEqual(directUs, fromCurrentUs, 1e-12);

			// 6. Invalid scaleMultiplier (<= 0 or NaN) safely drops signal term instead of returning NaN/Infinity
			double zeroNx = Lab4Math.CalculateReceiverReading(
				ngDb, hornDeg, beta, gammaDb,
				reversed: false, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
				receiverGain, scaleMultiplier: 0.0, zeroOffset);
			Assert.AreEqual(zeroOffset * 100.0, zeroNx, 1e-12);
		}

		[Test]
		public void P8_At80Db_ReceiverReadingDropsNearZeroOffsetAndNeverPegsAt100()
		{
			const double ngDb = 80.0; // U_g = 10^((40 - 80)/20) = 0.01, U_g^2 = 1e-4
			const double betaDeg = 145.0;
			double[] gains = { 0.0, 0.6, 1.0, 1.5, 2.0 };
			double[] multipliers = { 1.0, 10.0, 100.0 };
			double[] gammas = { 10.0, 15.0, 20.0 };
			double[] zeroOffsets = { 0.04, 0.10, 0.15 };
			double[] hornOffsets = { 0.0, 30.0, 60.0, 90.0 }; // 0.0 => worst-case |cos| = 1.0

			Assert.AreEqual(0.01, Lab4Math.CalculateGeneratorAmplitude(ngDb), 1e-12);

			foreach (double zeroOffset in zeroOffsets)
			{
				double zeroDivisions = zeroOffset * 100.0;

				foreach (double gain in gains)
				{
					foreach (double nx in multipliers)
					{
						foreach (double gamma in gammas)
						{
							foreach (double offsetDeg in hornOffsets)
							{
								double hornDeg = betaDeg + offsetDeg;

								// Forward mode at 80 dB: max signal above n_un is 1e-4 * (2 / 1) * 100 = 0.02 div
								double forwardUs = Lab4Math.CalculateReceiverReading(
									ngDb, hornDeg, betaDeg, gamma,
									reversed: false, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
									receiverGain: gain, scaleMultiplier: nx, zeroOffset: zeroOffset);

								double forwardDelta = forwardUs - zeroDivisions;
								Assert.GreaterOrEqual(forwardDelta, -1e-12);
								Assert.LessOrEqual(forwardDelta, 0.02 + 1e-12,
									$"P8 forward excess at 80 dB too large (gain={gain}, nx={nx}, delta={forwardDelta})");
								Assert.Less(forwardUs, 20.0,
									$"P8 forward U_s must never peg near 100 at 80 dB (got {forwardUs})");

								// Reverse mode at 80 dB: max signal above n_un is 100 * 1e-4 * (2 / nx) * 100 = 2.0 / nx div
								double reverseUs = Lab4Math.CalculateReceiverReading(
									ngDb, hornDeg, betaDeg, gamma,
									reversed: true, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
									receiverGain: gain, scaleMultiplier: nx, zeroOffset: zeroOffset);

								double reverseDelta = reverseUs - zeroDivisions;
								double maxReverseDeltaForNx = 2.0 / nx;
								Assert.GreaterOrEqual(reverseDelta, -1e-12);
								Assert.LessOrEqual(reverseDelta, maxReverseDeltaForNx + 1e-10,
									$"P8 reverse excess at 80 dB too large (gamma={gamma}, gain={gain}, nx={nx}, delta={reverseDelta})");
								Assert.Less(reverseUs, 20.0,
									$"P8 reverse U_s must never peg near 100 at 80 dB (got {reverseUs})");
							}
						}
					}
				}
			}
		}

		[Test]
		public void CalculateReceiverReading_ExplicitMatrix_20_40_60_80Db_Multipliers1_10_100_ForwardAndReverse()
		{
			const double thetaInit = 120.0;
			const double currentAmp = 0.25;
			double betaDeg = Lab4Math.CalculatePolarizationAngleDeg(thetaInit, currentAmp);
			double hornDeg = betaDeg; // |cos(theta - beta)| = 1
			const double gammaDb = 15.0; // L_phi^2 = 10^1.5
			double lPhiSq = Math.Pow(10.0, gammaDb / 10.0);
			const double gain = 1.0;
			const double zeroOffset = 0.05; // 5.0 divisions
			double zeroDiv = zeroOffset * 100.0;

			double[] dbPoints = { 20.0, 40.0, 60.0, 80.0 };
			double[] expectedUgSq = { 100.0, 1.0, 0.01, 0.0001 };
			double[] multipliers = { 1.0, 10.0, 100.0 };

			foreach (bool reversed in new[] { false, true })
			{
				double dirFactor = reversed ? lPhiSq : 1.0;

				foreach (double nx in multipliers)
				{
					double[] signalDivs = new double[dbPoints.Length];

					for (int i = 0; i < dbPoints.Length; i++)
					{
						double us = Lab4Math.CalculateReceiverReadingFromCurrent(
							dbPoints[i], hornDeg, thetaInit, currentAmp, gammaDb,
							reversed: reversed, generatorPowerOn: true, receiverPowerOn: true, zeroSetOn: false,
							receiverGain: gain, scaleMultiplier: nx, zeroOffset: zeroOffset);

						double expectedSignalDiv = expectedUgSq[i] * dirFactor * (gain / nx) * 100.0;
						Assert.AreEqual(expectedSignalDiv + zeroDiv, us, Math.Max(1e-9, expectedSignalDiv * 1e-11),
							$"Matrix mismatch at n_g={dbPoints[i]} dB, n_x={nx}, reversed={reversed}");

						signalDivs[i] = us - zeroDiv;
					}

					// Every +20 dB step reduces squared signal by exactly 100x
					for (int i = 1; i < signalDivs.Length; i++)
					{
						Assert.AreEqual(100.0, signalDivs[i - 1] / signalDivs[i], 1e-8,
							$"+20 dB step ratio must be 100x (reversed={reversed}, n_x={nx}, step {dbPoints[i - 1]}->{dbPoints[i]} dB)");
					}
				}
			}
		}

		#endregion

		#region Lab4Calculation Component & Receiver Integration

		[Test]
		public void Lab4Calculation_NullPowerUnitAndInvalidInputs_ReturnZeroSafely()
		{
			GameObject go = CreateTrackedGameObject("Lab4CalcGuardTest");
			Lab4Calculation calc = go.AddComponent<Lab4Calculation>();
			calc.Init();

			// Null powerUnit -> 0f, no NRE
			Assert.AreEqual(0f, calc.CalculateValue(40f, 8000f), 1e-6f);

			// Attach PowerUnit and verify invalid/off inputs return 0f (never NaN/Infinity)
			PowerUnit powerUnit = CreateTrackedGameObject("PowerUnitGuard").AddComponent<PowerUnit>();
			SetField(calc, "powerUnit", powerUnit);

			Assert.AreEqual(0f, calc.CalculateValue(40f, 0f), 1e-6f);
			Assert.AreEqual(0f, calc.CalculateValue(40f, -8000f), 1e-6f);
			Assert.AreEqual(0f, calc.CalculateValue(40f, float.NaN), 1e-6f);
			Assert.AreEqual(0f, calc.CalculateValue(40f, float.PositiveInfinity), 1e-6f);

			Assert.AreEqual(0f, calc.CalculateValue(0f, 8000f), 1e-6f);
			Assert.AreEqual(0f, calc.CalculateValue(-20f, 8000f), 1e-6f);
			Assert.AreEqual(0f, calc.CalculateValue(float.NaN, 8000f), 1e-6f);
			Assert.AreEqual(0f, calc.CalculateValue(float.PositiveInfinity, 8000f), 1e-6f);
		}

		[Test]
		public void Lab4Calculation_ForwardAndReversedToggle_MatchesLab4MathAndRatio()
		{
			GameObject calcGo = CreateTrackedGameObject("Lab4CalcComponent");
			Lab4Calculation calc = calcGo.AddComponent<Lab4Calculation>();
			PowerUnit powerUnit = CreateTrackedGameObject("PowerUnitStub").AddComponent<PowerUnit>();
			SetField(calc, "powerUnit", powerUnit);

			calc.Init();

			// Pin deterministic randomized fields on single-source PowerUnit and Lab4Calculation
			const float thetaInit = 120f; // cos(0 - 120 deg) = -0.5 -> cos^2 = 0.25
			const float gammaDb = 15f;    // L_phi^2 = 10^(15/10) = 31.6227766...
			SetField(powerUnit, "startPolarizationAngle", thetaInit);
			SetField(calc, "ferriteDiff", gammaDb);

			float[] powerFactorsDb = { 20f, 40f, 60f, 80f };
			double expectedRatio = Math.Pow(10.0, gammaDb / 10.0);

			foreach (float ngDb in powerFactorsDb)
			{
				calc.reversed = false;
				float forward = calc.CalculateValue(ngDb, 8500f);
				double expectedForward = Lab4Math.CalculateSignalSquared(
					ngDb, calc.HornAngleDeg, calc.PolarizationAngleDeg, gammaDb, reversed: false);

				Assert.Greater(forward, 0f);
				Assert.AreEqual((float)expectedForward, forward, (float)(expectedForward * 1e-5 + 1e-7),
					$"Forward mismatch at n_g={ngDb} dB");

				// Simulate PowerUnit.ChangeWires() toggle: calculator.reversed = !calculator.reversed
				calc.reversed = !calc.reversed;
				Assert.IsTrue(calc.reversed);

				float reversedVal = calc.CalculateValue(ngDb, 8500f);
				double expectedReversed = Lab4Math.CalculateSignalSquared(
					ngDb, calc.HornAngleDeg, calc.PolarizationAngleDeg, gammaDb, reversed: true);

				Assert.AreEqual((float)expectedReversed, reversedVal, (float)(expectedReversed * 1e-5 + 1e-6),
					$"Reversed mismatch at n_g={ngDb} dB");

				Assert.AreEqual(expectedRatio, reversedVal / forward, expectedRatio * 1e-4,
					$"Forward/reversed ratio mismatch at n_g={ngDb} dB");

				// Toggle back to forward
				calc.reversed = !calc.reversed;
				Assert.IsFalse(calc.reversed);
				Assert.AreEqual(forward, calc.CalculateValue(ngDb, 8500f), 1e-7f);
			}
		}

		[Test]
		public void Lab4Calculation_WithReceiverExtraHandles_ComputesExpectedUsAcrossNxAndWireSwap()
		{
			GameObject root = CreateTrackedGameObject("Lab4ReceiverRoot");
			Receiver receiver = root.AddComponent<Receiver>();
			Lab4Calculation calc = root.AddComponent<Lab4Calculation>();
			PowerUnit powerUnit = CreateTrackedGameObject("Lab4PowerUnit").AddComponent<PowerUnit>();
			SetField(calc, "powerUnit", powerUnit);

			Component scaleHandle = CreateRotateHandle("ScaleHandle");
			StateRotateInteractable multiplierHandle = CreateStateRotateHandle(
				"MultiplierHandle",
				new List<float> { 1f, 10f, 100f, 1000f, 10000f });
			Component zeroHandle = CreateRotateHandle("ZeroHandle");
			Component zeroSwitcher = CreateSwitcher("ZeroSwitcher");
			Component powerSwitcher = CreateSwitcher("PowerSwitcher");
			MeshRenderer powerLamp = CreateIndicatorRenderer("PowerLamp");
			MeshRenderer zeroLamp = CreateIndicatorRenderer("ZeroLamp");
			TextMeshProUGUI displayText = CreateTrackedGameObject("DisplayText").AddComponent<TextMeshProUGUI>();
			Transform arrow = CreateTrackedGameObject("Arrow").transform;

			receiver._defaultScaleFactor = 1f;
			SetField(receiver, "_defaultMultiplierFactor", 1f);
			SetField(receiver, "_scaleMultiplierHandle", multiplierHandle);
			SetField(receiver, "_scaleFactorHandle", scaleHandle);
			SetField(receiver, "_zeroOffsetHandle", zeroHandle);
			SetField(receiver, "_zeroSwitcher", zeroSwitcher);
			SetField(receiver, "_powerSwitcher", powerSwitcher);
			SetField(receiver, "_powerMeshRenderer", powerLamp);
			SetField(receiver, "_powerZeroOffsetMeshRenderer", zeroLamp);
			SetField(receiver, "_text", displayText);
			SetField(receiver, "_arrowAngleRange", 45f);
			SetField(receiver, "_arrow", arrow);
			SetField(receiver, "calculator", calc);

			try
			{
				RunAllowingEditModeMaterialLog(() => powerUnit.Init());
				RunAllowingEditModeMaterialLog(() => receiver.Init(useExtraHandles: true));

				// Finding A3: Receiver default multiplier _defaultMultiplierFactor = 1f must start at x1 (index 0), not x10!
				Assert.AreEqual(0, multiplierHandle.currentState, "Receiver must initialize MultiplierHandle to index 0 (x1)");
				Assert.AreEqual(1f, multiplierHandle.GetValue(), 1e-6f, "Receiver default multiplier must be x1");

				// Finding A6: single theta_0 source in PowerUnit, gamma initialized by Lab4Calculation.Init()
				Assert.AreEqual(powerUnit.InitialPolarizationAngleDeg, calc.InitialPolarizationAngleDeg, 1e-6f);
				Assert.GreaterOrEqual(calc.InitialPolarizationAngleDeg, 110f);
				Assert.LessOrEqual(calc.InitialPolarizationAngleDeg, 130f);
				Assert.GreaterOrEqual(calc.FerriteAttenuationDiffDb, 10f);
				Assert.LessOrEqual(calc.FerriteAttenuationDiffDb, 20f);

				// Pin deterministic parameters on PowerUnit (single source) and Lab4Calculation (gamma)
				const float thetaInit = 120f;
				const float gammaDb = 10f; // L_phi^2 = 10
				SetField(powerUnit, "startPolarizationAngle", thetaInit);
				SetField(calc, "ferriteDiff", gammaDb);

				RunAllowingEditModeMaterialLog(() => receiver.TogglePower(true));
				InvokeMethod(zeroHandle, "SetDefaultValue", 6f, 0f, 15f); // n_un = 0.06
				InvokeMethod(scaleHandle, "SetDefaultValue", 1.2f, 0f, 2f); // n_p = 1.2
				float actualGain = (float)InvokeMethod(scaleHandle, "GetValue");
				float actualZeroDiv = (float)InvokeMethod(zeroHandle, "GetValue");
				Assert.AreEqual(1.2f, actualGain, 1e-2f);
				Assert.AreEqual(6f, actualZeroDiv, 1e-2f);

				receiver.SendFrequency(9000f);
				receiver.SendPowerFactor(40f); // n_g = 40 dB -> U_g = 1.0

				int[] multiplierStates = { 0, 1, 2 }; // n_x = 1, 10, 100
				double[] multiplierValues = { 1.0, 10.0, 100.0 };

				foreach (bool isReversed in new[] { false, true })
				{
					calc.reversed = isReversed;

					for (int i = 0; i < multiplierStates.Length; i++)
					{
						multiplierHandle.currentState = multiplierStates[i];
						InvokeMethod(receiver, "Update");

						float receiverResult = GetField<float>(receiver, "_result");
						float receiverZero = GetField<float>(receiver, "_zeroOffset");

						double expectedUs = Lab4Math.CalculateReceiverReading(
							generatorAttenuationDb: 40.0,
							hornAngleDeg: calc.HornAngleDeg,
							polarizationAngleDeg: calc.PolarizationAngleDeg,
							ferriteAttenuationDiffDb: gammaDb,
							reversed: isReversed,
							generatorPowerOn: true,
							receiverPowerOn: true,
							zeroSetOn: false,
							receiverGain: actualGain,
							scaleMultiplier: multiplierValues[i],
							zeroOffset: actualZeroDiv / 100.0);

						Assert.AreEqual((float)expectedUs, receiverResult + receiverZero, (float)(expectedUs * 1e-4 + 1e-3),
							$"Receiver U_s mismatch for reversed={isReversed}, n_x={multiplierValues[i]}");
					}
				}
			}
			finally
			{
				DestroyInstantiatedRendererMaterials(powerLamp, zeroLamp);
			}
		}

		[Test]
		public void Lab4EndToEndPipeline_GeneratorToReceiver_AttenuationSweep20To80Db_NeverPegsAt80Db()
		{
			GameObject root = CreateTrackedGameObject("Lab4FullPipelineRoot");
			Generator generator = root.AddComponent<Generator>();
			Receiver receiver = root.AddComponent<Receiver>();
			Lab4Calculation calc = root.AddComponent<Lab4Calculation>();
			PowerUnit powerUnit = CreateTrackedGameObject("Lab4PipelinePowerUnit").AddComponent<PowerUnit>();

			// Wire PowerUnit (with antenna + handle + toggle)
			Component antenna = CreateInfiniteRotatePart("Lab4PipelineAntenna", Vector3.forward);
			Component puPowerHandle = CreateRotateHandle("Lab4PipelineCurrentHandle");
			Component puToggle = CreateToggle("Lab4PipelinePowerToggle");
			MeshRenderer puLamp = CreateIndicatorRenderer("Lab4PipelinePowerLamp");
			SetField(powerUnit, "_rotatableAntenna", antenna);
			SetField(powerUnit, "_powerHandle", puPowerHandle);
			SetField(powerUnit, "_powerToggle", puToggle);
			SetField(powerUnit, "_powerMeshRenderer", puLamp);
			SetField(powerUnit, "_minPower", 0f);
			SetField(powerUnit, "_maxPower", 1f);
			SetField(powerUnit, "_defaultPower", 0f);
			SetField(powerUnit, "calculator", calc);
			SetField(calc, "powerUnit", powerUnit);

			// Wire Generator (useExtraHandles == true -> DBWeakeningHandle in [20, 80] dB)
			Component freqHandle = CreateRotateHandle("Lab4PipelineFreqHandle");
			Component dbHandle = CreateRotateHandle("Lab4PipelineDbHandle");
			Component genToggle = CreateToggle("Lab4PipelineGenToggle");
			MeshRenderer genLamp = CreateIndicatorRenderer("Lab4PipelineGenLamp");
			TextMeshProUGUI freqText = CreateTrackedGameObject("Lab4PipelineFreqText").AddComponent<TextMeshProUGUI>();
			TextMeshProUGUI dbText = CreateTrackedGameObject("Lab4PipelineDbText").AddComponent<TextMeshProUGUI>();
			SetField(generator, "_defaultFrequency", 9000f);
			SetField(generator, "_frequencyHandle", freqHandle);
			SetField(generator, "_textFrequency", freqText);
			SetField(generator, "_DBWeakeningHandle", dbHandle);
			SetField(generator, "_textDBWeakening", dbText);
			SetField(generator, "_powerToggle", genToggle);
			SetField(generator, "_powerMeshRenderer", genLamp);
			SetField(generator, "_receiver", receiver);

			// Wire Receiver (useExtraHandles == true -> MultiplierHandle [1, 10, 100, 1000, 10000], default x1)
			Component scaleHandle = CreateRotateHandle("Lab4PipelineScaleHandle");
			StateRotateInteractable multiplierHandle = CreateStateRotateHandle(
				"Lab4PipelineMultiplierHandle",
				new List<float> { 1f, 10f, 100f, 1000f, 10000f });
			Component zeroHandle = CreateRotateHandle("Lab4PipelineZeroHandle");
			Component zeroSwitcher = CreateSwitcher("Lab4PipelineZeroSwitcher");
			Component recPowerSwitcher = CreateSwitcher("Lab4PipelineRecPowerSwitcher");
			MeshRenderer recPowerLamp = CreateIndicatorRenderer("Lab4PipelineRecPowerLamp");
			MeshRenderer recZeroLamp = CreateIndicatorRenderer("Lab4PipelineRecZeroLamp");
			TextMeshProUGUI recText = CreateTrackedGameObject("Lab4PipelineRecText").AddComponent<TextMeshProUGUI>();
			Transform recArrow = CreateTrackedGameObject("Lab4PipelineRecArrow").transform;

			receiver._defaultScaleFactor = 0.6f;
			SetField(receiver, "_defaultMultiplierFactor", 1f);
			SetField(receiver, "_scaleMultiplierHandle", multiplierHandle);
			SetField(receiver, "_scaleFactorHandle", scaleHandle);
			SetField(receiver, "_zeroOffsetHandle", zeroHandle);
			SetField(receiver, "_zeroSwitcher", zeroSwitcher);
			SetField(receiver, "_powerSwitcher", recPowerSwitcher);
			SetField(receiver, "_powerMeshRenderer", recPowerLamp);
			SetField(receiver, "_powerZeroOffsetMeshRenderer", recZeroLamp);
			SetField(receiver, "_text", recText);
			SetField(receiver, "_arrowAngleRange", 45f);
			SetField(receiver, "_arrow", recArrow);
			SetField(receiver, "calculator", calc);

			try
			{
				// Mirror EntryPoint.Awake() Lab 4 init order
				RunAllowingEditModeMaterialLog(() =>
				{
					powerUnit.Init();
					generator.Init(useExtraHandles: true);
					receiver.Init(useExtraHandles: true);
				});

				// Pin worst-case P8 conditions: gamma = 20 dB (max reverse boost), n_p = 2.0 (max gain), theta == beta (|cos| = 1)
				const float thetaInit = 122f;
				const float gammaDb = 20f;
				SetField(powerUnit, "startPolarizationAngle", thetaInit);
				SetField(calc, "ferriteDiff", gammaDb);

				RunAllowingEditModeMaterialLog(() =>
				{
					powerUnit.ToggleEnabling(true);
					generator.ToggleEnabling(true);
					receiver.TogglePower(true);
				});

				InvokeMethod(puPowerHandle, "SetDefaultValue", 0.5f, 0f, 1f);
				powerUnit.Update();
				float betaDeg = powerUnit.GetPolarizationAngle();
				InvokeMethod(antenna, "SetDefaultRotation", betaDeg); // exact peak |cos(theta - beta)| == 1

				InvokeMethod(zeroHandle, "SetDefaultValue", 8f, 0f, 15f); // n_un = 0.08 -> 8 div
				InvokeMethod(scaleHandle, "SetDefaultValue", 2f, 0f, 2f); // max receiver gain n_p = 2.0

				// 1. Verify 20 -> 40 -> 60 -> 80 dB monotonic attenuation across x1 / x10 / x100 in forward & reverse
				float[] dbSteps = { 20f, 40f, 60f, 80f };
				int[] multIndices = { 0, 1, 2 }; // x1, x10, x100
				double[] multVals = { 1.0, 10.0, 100.0 };

				foreach (bool isReversed in new[] { false, true })
				{
					calc.reversed = isReversed;

					for (int m = 0; m < multIndices.Length; m++)
					{
						multiplierHandle.currentState = multIndices[m];
						float prevResult = float.PositiveInfinity;

						foreach (float db in dbSteps)
						{
							InvokeMethod(dbHandle, "SetDefaultValue", db, 20f, 80f);
							InvokeMethod(generator, "Update");
							InvokeMethod(receiver, "Update");

							Assert.AreEqual(db, receiver.PowerFactor, 1e-2f,
								$"Generator did not pass {db} dB to Receiver");

							float result = GetField<float>(receiver, "_result");
							float zeroDiv = GetField<float>(receiver, "_zeroOffset");

							Assert.Less(result, prevResult,
								$"Signal must strictly drop as attenuation increases to {db} dB (reversed={isReversed}, nx={multVals[m]})");
							prevResult = result;

							if (Mathf.Approximately(db, 80f))
							{
								float expectedMaxSignal = isReversed ? (float)(2.0 / multVals[m]) : (float)(0.02 / multVals[m]);
								Assert.AreEqual(expectedMaxSignal, result, expectedMaxSignal * 0.05f + 1e-3f,
									$"P8 mismatch at 80 dB (reversed={isReversed}, nx={multVals[m]})");
								Assert.Less(result + zeroDiv, 20f,
									$"P8: Receiver target at 80 dB must stay near zeroOffset (~8 div) and NEVER peg at 100 (got {result + zeroDiv})");
							}
						}
					}
				}
			}
			finally
			{
				DestroyInstantiatedRendererMaterials(puLamp, genLamp, recPowerLamp, recZeroLamp);
			}
		}

		#endregion
	}
}
