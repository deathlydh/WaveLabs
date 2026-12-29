using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DG.Tweening;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace WaveProject.Tests.PlayMode
{
	[TestFixture]
	public class WaveLabsPlayModeTests
	{
		private static readonly string[] AllScenes =
		{
			"MainMenu",
			"Lab1",
			"Lab2",
			"Lab3",
			"Lab4"
		};

		private static Assembly _runtimeAssembly;
		private readonly List<string> _capturedErrors = new List<string>();
		private bool _capturingLogs;

		#region Lifecycle & Error Capture

		[SetUp]
		public void SetUp()
		{
			_capturedErrors.Clear();
			StartLogCapture();
		}

		[TearDown]
		public void TearDown()
		{
			StopLogCapture();
			DOTween.KillAll();
		}

		private void StartLogCapture()
		{
			if (_capturingLogs)
			{
				return;
			}

			Application.logMessageReceived += OnLogMessageReceived;
			_capturingLogs = true;
		}

		private void StopLogCapture()
		{
			if (!_capturingLogs)
			{
				return;
			}

			Application.logMessageReceived -= OnLogMessageReceived;
			_capturingLogs = false;
		}

		private void OnLogMessageReceived(string condition, string stackTrace, LogType type)
		{
			bool isErrorType = type == LogType.Error || type == LogType.Exception || type == LogType.Assert;
			bool hasExceptionMarker = !string.IsNullOrEmpty(condition) && (
				condition.IndexOf("NullReferenceException", StringComparison.OrdinalIgnoreCase) >= 0 ||
				condition.IndexOf("MissingReferenceException", StringComparison.OrdinalIgnoreCase) >= 0 ||
				condition.IndexOf("UnassignedReferenceException", StringComparison.OrdinalIgnoreCase) >= 0 ||
				condition.IndexOf("Exception", StringComparison.OrdinalIgnoreCase) >= 0);

			if (isErrorType || hasExceptionMarker)
			{
				_capturedErrors.Add($"[{type}] {condition}\n{stackTrace}");
			}
		}

		private void AssertNoCapturedErrors(string context)
		{
			if (_capturedErrors.Count > 0)
			{
				Assert.Fail(
					$"[{context}] Captured {_capturedErrors.Count} runtime error(s)/exception(s):\n" +
					string.Join("\n---\n", _capturedErrors));
			}
		}

		private static IEnumerator LoadSceneAndTick(string sceneName, int frames = 10)
		{
			AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
			Assert.IsNotNull(loadOp, $"Failed to start loading scene '{sceneName}'. Ensure it is enabled in EditorBuildSettings.");

			while (!loadOp.isDone)
			{
				yield return null;
			}

			Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name, $"Active scene mismatch after loading '{sceneName}'.");

			for (int i = 0; i < frames; i++)
			{
				yield return null;
			}

			yield return new WaitForFixedUpdate();
			yield return null;
		}

		#endregion

		#region Runtime Reflection Helpers (Assembly-CSharp)

		private static Assembly RuntimeAssembly
		{
			get
			{
				if (_runtimeAssembly == null)
				{
					_runtimeAssembly = AppDomain.CurrentDomain
						.GetAssemblies()
						.FirstOrDefault(a => string.Equals(a.GetName().Name, "Assembly-CSharp", StringComparison.Ordinal));
					Assert.IsNotNull(_runtimeAssembly, "Assembly-CSharp was not found in AppDomain.");
				}

				return _runtimeAssembly;
			}
		}

		private static Type GetRuntimeType(string fullName)
		{
			Type t = RuntimeAssembly.GetType(fullName, throwOnError: false);
			Assert.IsNotNull(t, $"Type '{fullName}' not found in Assembly-CSharp.");
			return t;
		}

		private static UnityEngine.Object FindSingleRuntimeObject(string fullTypeName, bool includeInactive = false)
		{
			Type type = GetRuntimeType(fullTypeName);
			FindObjectsInactive mode = includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude;
			UnityEngine.Object[] found = UnityEngine.Object.FindObjectsByType(type, mode, FindObjectsSortMode.None);
			Assert.Greater(found.Length, 0, $"Expected at least one '{fullTypeName}' in active scene '{SceneManager.GetActiveScene().name}'.");
			return found[0];
		}

		private static FieldInfo FindField(Type type, string fieldName)
		{
			Type current = type;
			while (current != null)
			{
				FieldInfo fi = current.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
				if (fi != null)
				{
					return fi;
				}

				current = current.BaseType;
			}

			Assert.Fail($"Field '{fieldName}' not found on type '{type.FullName}'.");
			return null;
		}

		private static T GetField<T>(object target, string fieldName)
		{
			return (T)FindField(target.GetType(), fieldName).GetValue(target);
		}

		private static void SetField(object target, string fieldName, object value)
		{
			FindField(target.GetType(), fieldName).SetValue(target, value);
		}

		private static T GetProperty<T>(object target, string propertyName)
		{
			Type current = target.GetType();
			while (current != null)
			{
				PropertyInfo pi = current.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
				if (pi != null)
				{
					return (T)pi.GetValue(target);
				}

				current = current.BaseType;
			}

			Assert.Fail($"Property '{propertyName}' not found on type '{target.GetType().FullName}'.");
			return default;
		}

		private static object InvokeMethod(object target, string methodName, params object[] args)
		{
			Type current = target.GetType();
			while (current != null)
			{
				MethodInfo[] methods = current.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
				foreach (MethodInfo mi in methods)
				{
					if (mi.Name == methodName && ParametersMatch(mi.GetParameters(), args))
					{
						return mi.Invoke(target, args);
					}
				}

				current = current.BaseType;
			}

			Assert.Fail($"Method '{methodName}' with {args.Length} arg(s) not found on type '{target.GetType().FullName}'.");
			return null;
		}

		private static object InvokeStatic(string fullTypeName, string methodName, params object[] args)
		{
			Type type = GetRuntimeType(fullTypeName);
			MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo mi in methods)
			{
				if (mi.Name == methodName && ParametersMatch(mi.GetParameters(), args))
				{
					return mi.Invoke(null, args);
				}
			}

			Assert.Fail($"Static method '{fullTypeName}.{methodName}' with {args.Length} arg(s) not found.");
			return null;
		}

		private static bool ParametersMatch(ParameterInfo[] parameters, object[] args)
		{
			if (args.Length > parameters.Length)
			{
				return false;
			}

			for (int i = 0; i < parameters.Length; i++)
			{
				if (i >= args.Length)
				{
					if (!parameters[i].IsOptional)
					{
						return false;
					}

					continue;
				}

				if (args[i] == null)
				{
					if (parameters[i].ParameterType.IsValueType && Nullable.GetUnderlyingType(parameters[i].ParameterType) == null)
					{
						return false;
					}
				}
				else if (!parameters[i].ParameterType.IsInstanceOfType(args[i]))
				{
					return false;
				}
			}

			return true;
		}

		private static object InvokeStaticWithDefaults(string fullTypeName, string methodName, params object[] providedArgs)
		{
			Type type = GetRuntimeType(fullTypeName);
			MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo mi in methods)
			{
				if (mi.Name != methodName)
				{
					continue;
				}

				ParameterInfo[] ps = mi.GetParameters();
				if (!ParametersMatch(ps, providedArgs))
				{
					continue;
				}

				object[] fullArgs = new object[ps.Length];
				for (int i = 0; i < ps.Length; i++)
				{
					fullArgs[i] = i < providedArgs.Length ? providedArgs[i] : ps[i].DefaultValue;
				}

				return mi.Invoke(null, fullArgs);
			}

			Assert.Fail($"Static method '{fullTypeName}.{methodName}' matching {providedArgs.Length} arg(s) not found.");
			return null;
		}

		private static bool TryGetService(string serviceTypeName, out object service)
		{
			Type serviceManagerType = GetRuntimeType("WaveProject.Services.ServiceManager");
			Type serviceType = GetRuntimeType(serviceTypeName);
			MethodInfo genericTryGet = serviceManagerType
				.GetMethod("TryGetService", BindingFlags.Static | BindingFlags.Public)
				.MakeGenericMethod(serviceType);

			object[] args = { null };
			bool found = (bool)genericTryGet.Invoke(null, args);
			service = args[0];
			return found;
		}

		private static void AssertAncestorsIdentityRotation(Transform leaf, string label)
		{
			Transform parent = leaf.parent;
			while (parent != null)
			{
				float angleFromIdentity = Quaternion.Angle(parent.rotation, Quaternion.identity);
				Assert.Less(
					angleFromIdentity,
					0.1f,
					$"{label}: ancestor '{parent.name}' has non-identity world rotation {parent.rotation.eulerAngles}, which would misalign world _arrow.rotation.");
				parent = parent.parent;
			}
		}

		private static void AssertQuaternionFinite(Quaternion q, string label)
		{
			Assert.IsFalse(float.IsNaN(q.x) || float.IsNaN(q.y) || float.IsNaN(q.z) || float.IsNaN(q.w), $"{label} has NaN quaternion.");
			Assert.IsFalse(float.IsInfinity(q.x) || float.IsInfinity(q.y) || float.IsInfinity(q.z) || float.IsInfinity(q.w), $"{label} has Infinity quaternion.");
		}

		#endregion

		#region 1. Clean Load & Tick of All 5 Build Scenes

		[UnityTest]
		public IEnumerator BuildSettings_ContainsAllFiveScenesEnabled()
		{
			// Unity Test Framework temporarily prepends an InitTestScene<timestamp> scene during PlayMode execution.
			var projectScenes = new List<string>();
			for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
			{
				string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
				string sceneName = Path.GetFileNameWithoutExtension(scenePath);
				if (sceneName.StartsWith("InitTestScene", StringComparison.Ordinal))
				{
					continue;
				}

				projectScenes.Add(sceneName);
			}

			CollectionAssert.AreEqual(
				AllScenes,
				projectScenes,
				"EditorBuildSettings must contain all 5 project scenes (MainMenu, Lab1, Lab2, Lab3, Lab4) enabled in order.");

			yield return null;
			AssertNoCapturedErrors("BuildSettings_ContainsAllFiveScenesEnabled");
		}

		[UnityTest]
		public IEnumerator Scene_MainMenu_LoadsAndTicksWithoutErrors()
		{
			yield return LoadSceneAndTick("MainMenu", 10);

			FindSingleRuntimeObject("WaveProject.UI.MainMenu");
			AssertNoManualButtonsOrTexts("MainMenu");

			AssertNoCapturedErrors("Scene_MainMenu_LoadsAndTicksWithoutErrors");
		}

		[UnityTest]
		public IEnumerator Scene_Lab1_LoadsAndTicksWithoutErrors()
		{
			yield return LoadSceneAndTick("Lab1", 10);

			AssertLabCommonComponents("Lab1");
			FindSingleRuntimeObject("WaveProject.CarriageStation");
			FindSingleRuntimeObject("WaveProject.Lab1Calculation");
			FindSingleRuntimeObject("WaveProject.InsertableWaveguidesController");

			AssertNoCapturedErrors("Scene_Lab1_LoadsAndTicksWithoutErrors");
		}

		[UnityTest]
		public IEnumerator Scene_Lab2_LoadsAndTicksWithoutErrors()
		{
			yield return LoadSceneAndTick("Lab2", 10);

			AssertLabCommonComponents("Lab2");
			FindSingleRuntimeObject("WaveProject.RotatableStation");
			FindSingleRuntimeObject("WaveProject.Lab2Calculation");

			AssertNoCapturedErrors("Scene_Lab2_LoadsAndTicksWithoutErrors");
		}

		[UnityTest]
		public IEnumerator Scene_Lab3_LoadsAndTicksWithoutErrors()
		{
			yield return LoadSceneAndTick("Lab3", 10);

			AssertLabCommonComponents("Lab3");
			FindSingleRuntimeObject("WaveProject.Station.ReceivingAntenna");
			FindSingleRuntimeObject("WaveProject.Station.PlateLogic.PlateGenerator");
			FindSingleRuntimeObject("WaveProject.Lab3Calculation");

			AssertNoCapturedErrors("Scene_Lab3_LoadsAndTicksWithoutErrors");
		}

		[UnityTest]
		public IEnumerator Scene_Lab4_LoadsAndTicksWithoutErrors()
		{
			yield return LoadSceneAndTick("Lab4", 10);

			AssertLabCommonComponents("Lab4");
			FindSingleRuntimeObject("WaveProject.PowerUnit");
			FindSingleRuntimeObject("WaveProject.Lab4Calculation");

			AssertNoCapturedErrors("Scene_Lab4_LoadsAndTicksWithoutErrors");
		}

		private static void AssertLabCommonComponents(string sceneName)
		{
			Assert.IsNotNull(Camera.main, $"{sceneName}: Camera.main is null.");
			FindSingleRuntimeObject("WaveProject.EntryPoint");
			FindSingleRuntimeObject("WaveProject.Station.Generator");
			FindSingleRuntimeObject("WaveProject.Station.Receiver");
			FindSingleRuntimeObject("WaveProject.UI.MenuUIView", includeInactive: true);
			AssertNoManualButtonsOrTexts(sceneName);

			Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputService), $"{sceneName}: InputController service missing.");
			Assert.IsNotNull(inputService);
			Assert.IsTrue(TryGetService("WaveProject.Services.RoutineService", out object routineService), $"{sceneName}: RoutineService missing.");
			Assert.IsNotNull(routineService);
		}

		private static void AssertNoManualButtonsOrTexts(string sceneName)
		{
			foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				Assert.IsFalse(
					t.name.IndexOf("ManualButton", StringComparison.OrdinalIgnoreCase) >= 0,
					$"{sceneName}: ManualButton '{t.name}' must be removed (P2).");
			}

			foreach (TMP_Text tmp in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				if (string.IsNullOrEmpty(tmp.text))
				{
					continue;
				}

				Assert.IsFalse(
					tmp.text.IndexOf("методич", StringComparison.OrdinalIgnoreCase) >= 0 ||
					tmp.text.IndexOf("manual.pdf", StringComparison.OrdinalIgnoreCase) >= 0 ||
					tmp.text.IndexOf("disk.yandex", StringComparison.OrdinalIgnoreCase) >= 0,
					$"{sceneName}: TMP_Text '{tmp.name}' still contains forbidden manual text '{tmp.text}' (P2).");
			}
		}

		#endregion

		#region 2. Sequential Scene Transitions & Cleanup (ServiceManager, DOTween, Events)

		[UnityTest]
		public IEnumerator SceneTransitions_FullCycle_CleansUpServicesAndActiveDOTweensWithoutErrors()
		{
			// MainMenu -> Lab1 -> MainMenu -> Lab2 -> Lab3 -> Lab4 -> MainMenu
			yield return LoadSceneAndTick("MainMenu", 5);

			// -> Lab1: trigger MenuUIView & HelpUIView DOTween animations mid-flight, then unload to MainMenu
			yield return LoadSceneAndTick("Lab1", 5);
			object lab1Menu = FindSingleRuntimeObject("WaveProject.UI.MenuUIView", includeInactive: true);
			object lab1Help = FindSingleRuntimeObject("WaveProject.HelpUIView", includeInactive: true);
			InvokeMethod(lab1Menu, "ToggleShowMenu");
			InvokeMethod(lab1Help, "ToggleShowMenu");
			Tween lab1MenuSeq = GetField<Tween>(lab1Menu, "_animationSequence");
			Tween lab1HelpSeq = GetField<Tween>(lab1Help, "_animationSequence");
			yield return null;
			yield return null;
			Assert.IsTrue(lab1MenuSeq != null && lab1MenuSeq.IsActive(), "Lab1 MenuUIView tween should be active before scene unload.");
			Assert.IsTrue(lab1HelpSeq != null && lab1HelpSeq.IsActive(), "Lab1 HelpUIView tween should be active before scene unload.");

			// -> MainMenu: verify EntryPoint.OnDestroy cleared ServiceManager and Lab1 tweens were killed cleanly
			yield return LoadSceneAndTick("MainMenu", 8);
			Assert.IsFalse(TryGetService("WaveProject.UserInput.InputController", out _), "InputController service leaked after unloading Lab1.");
			Assert.IsFalse(TryGetService("WaveProject.Services.RoutineService", out _), "RoutineService leaked after unloading Lab1.");
			Assert.IsFalse(lab1MenuSeq.IsActive(), "Lab1 MenuUIView sequence was not killed in OnDestroy.");
			Assert.IsFalse(lab1HelpSeq.IsActive(), "Lab1 HelpUIView sequence was not killed in OnDestroy.");
			Assert.AreEqual(0, DOTween.TotalPlayingTweens(), "No active DOTweens should remain after unloading Lab1 into MainMenu.");

			// -> Lab2: start InsertInteractable.MoveUp tween mid-flight, then unload directly to Lab3
			yield return LoadSceneAndTick("Lab2", 5);
			object rotStation = FindSingleRuntimeObject("WaveProject.RotatableStation");
			object currentInsert = GetField<object>(rotStation, "_currentInsert");
			Assert.IsNotNull(currentInsert, "Lab2 _currentInsert should be initialized.");
			InvokeMethod(currentInsert, "MoveUp", 1.5f, null);
			Tween lab2InsertTween = GetField<Tween>(currentInsert, "_moveTween");
			yield return null;
			yield return null;
			Assert.IsTrue(lab2InsertTween != null && lab2InsertTween.IsActive(), "Lab2 InsertInteractable tween should be active before scene unload.");

			// -> Lab3: verify Lab2 tween killed on unload, then start Plate.MoveToAntenna tween mid-flight before unloading to Lab4
			yield return LoadSceneAndTick("Lab3", 5);
			Assert.IsFalse(lab2InsertTween.IsActive(), "Lab2 InsertInteractable tween was not killed in OnDestroy.");
			object plateGen = FindSingleRuntimeObject("WaveProject.Station.PlateLogic.PlateGenerator");
			Component metalPlate = GetField<Component>(plateGen, "_metalPlate");
			Assert.IsNotNull(metalPlate, "Lab3 _metalPlate should be assigned.");
			metalPlate.gameObject.SetActive(true);
			InvokeMethod(metalPlate, "MoveToAntenna", 1.5f, null);
			Tween lab3PlateTween = GetField<Tween>(metalPlate, "_moveTween");
			yield return null;
			yield return null;
			Assert.IsTrue(lab3PlateTween != null && lab3PlateTween.IsActive(), "Lab3 Plate.MoveToAntenna tween should be active before scene unload.");

			// -> Lab4: verify Lab3 tween killed on unload, then start PowerUnit wire swap DOPath + MenuUIView tween mid-flight
			yield return LoadSceneAndTick("Lab4", 5);
			Assert.IsFalse(lab3PlateTween.IsActive(), "Lab3 Plate tween was not killed in OnDestroy.");
			object powerUnit = FindSingleRuntimeObject("WaveProject.PowerUnit");
			InvokeMethod(powerUnit, "OpenChangeWiresMenu");
			InvokeMethod(powerUnit, "ChangeWires");
			Tween lab4PowerSeq = GetField<Tween>(powerUnit, "_animationSequence");
			object lab4Menu = FindSingleRuntimeObject("WaveProject.UI.MenuUIView", includeInactive: true);
			InvokeMethod(lab4Menu, "ToggleShowMenu");
			Tween lab4MenuSeq = GetField<Tween>(lab4Menu, "_animationSequence");
			yield return null;
			yield return null;
			Assert.IsTrue(lab4PowerSeq != null && lab4PowerSeq.IsActive(), "Lab4 PowerUnit sequence should be active before scene unload.");
			Assert.IsTrue(lab4MenuSeq != null && lab4MenuSeq.IsActive(), "Lab4 MenuUIView sequence should be active before scene unload.");

			// -> Final MainMenu: wait multiple frames to guarantee no MissingReferenceException from killed tweens
			yield return LoadSceneAndTick("MainMenu", 10);
			Assert.IsFalse(TryGetService("WaveProject.UserInput.InputController", out _), "InputController service leaked after unloading Lab4.");
			Assert.IsFalse(TryGetService("WaveProject.Services.RoutineService", out _), "RoutineService leaked after unloading Lab4.");
			Assert.IsFalse(lab4PowerSeq.IsActive(), "Lab4 PowerUnit sequence was not killed in OnDestroy.");
			Assert.IsFalse(lab4MenuSeq.IsActive(), "Lab4 MenuUIView sequence was not killed in OnDestroy.");
			Assert.AreEqual(0, DOTween.TotalPlayingTweens(), "No active DOTweens should remain after unloading Lab4 into MainMenu.");

			AssertNoCapturedErrors("SceneTransitions_FullCycle_CleansUpServicesAndActiveDOTweensWithoutErrors");
		}

		#endregion

		#region 3. End-to-End Lab 1 (Rectangular Waveguide H10)

		[UnityTest]
		public IEnumerator Lab1_EndToEnd_PhysicalRanges_Inserts_SignalAndZeroSet()
		{
			yield return LoadSceneAndTick("Lab1", 5);

			object station = FindSingleRuntimeObject("WaveProject.CarriageStation");
			object calculator = FindSingleRuntimeObject("WaveProject.Lab1Calculation");
			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");

			// 1. Verify actual physical ranges in Lab1.unity against docs/MATH_MODELS.md
			Component piston = GetField<Component>(station, "_piston");
			Component longCarriage = GetField<Component>(station, "_longCarriage");
			Component crossCarriage = GetField<Component>(station, "_crossCarriage");

			Transform pistonLeft = GetField<Transform>(piston, "_leftPoint");
			Transform pistonRight = GetField<Transform>(piston, "_rightPoint");
			Transform longLeft = GetField<Transform>(longCarriage, "_leftPoint");
			Transform longRight = GetField<Transform>(longCarriage, "_rightPoint");
			Transform crossLeft = GetField<Transform>(crossCarriage, "_leftPoint");
			Transform crossRight = GetField<Transform>(crossCarriage, "_rightPoint");

			InvokeMethod(piston, "SetDefaultPosition", 0f);
			float pistonMinM = (float)InvokeMethod(station, "GetPistonOffset");
			InvokeMethod(piston, "SetDefaultPosition", 1f);
			float pistonMaxM = (float)InvokeMethod(station, "GetPistonOffset");
			float pistonRawSpanM = Mathf.Abs(pistonRight.position.z - pistonLeft.position.z);

			InvokeMethod(longCarriage, "SetDefaultPosition", 0f);
			float longMinM = (float)InvokeMethod(station, "GetLongOffset");
			InvokeMethod(longCarriage, "SetDefaultPosition", 1f);
			float longMaxM = (float)InvokeMethod(station, "GetLongOffset");
			float longRawSpanM = Mathf.Abs(longRight.localPosition.z - longLeft.localPosition.z);

			InvokeMethod(crossCarriage, "SetDefaultPosition", 0f);
			float crossMinM = (float)InvokeMethod(station, "GetCrossOffset");
			InvokeMethod(crossCarriage, "SetDefaultPosition", 1f);
			float crossMaxM = (float)InvokeMethod(station, "GetCrossOffset");
			float crossRawSpanM = Mathf.Abs(crossRight.position.x - crossLeft.position.x);

			Debug.Log(
				$"[PlayMode QA][Lab1 Ranges] " +
				$"Piston: [{pistonMinM:F5}, {pistonMaxM:F5}] m (raw dZ={pistonRawSpanM:F5} m, spec [0, 0.070]); " +
				$"LongCarriage: [{longMinM:F5}, {longMaxM:F5}] m (raw dZ={longRawSpanM:F5} m / 3, spec [0, 0.172]); " +
				$"CrossCarriage: [{crossMinM:F5}, {crossMaxM:F5}] m (raw dX={crossRawSpanM:F5} m / 5, spec [0, 0.023])");

			Assert.AreEqual(0f, pistonMinM, 1e-4f);
			Assert.AreEqual(0.070f, pistonMaxM, 1e-3f, "Lab1 piston range must match 0.070 m from docs/MATH_MODELS.md");
			Assert.AreEqual(0f, longMinM, 1e-4f);
			Assert.AreEqual(0.172f, longMaxM, 1e-3f, "Lab1 longitudinal carriage range must match 0.172 m from docs/MATH_MODELS.md");
			Assert.AreEqual(0f, crossMinM, 1e-4f);
			Assert.AreEqual(0.023f, crossMaxM, 1e-3f, "Lab1 transverse carriage range must match 0.023 m from docs/MATH_MODELS.md");

			// Verify Receiver arrow parent orientation is identity so world rotation == local rotation
			Transform receiverArrow = GetField<Transform>(receiver, "_arrow");
			Assert.IsNotNull(receiverArrow);
			AssertAncestorsIdentityRotation(receiverArrow, "Lab1 Receiver._arrow");

			// 2. Enable Generator (9000 MHz, power=75 -> n_g=1.5) and Receiver (gain=1.0, zeroOffset=10)
			object freqHandle = GetField<object>(generator, "_frequencyHandle");
			object powerHandle = GetField<object>(generator, "_powerHandle");
			object scaleHandle = GetField<object>(receiver, "_scaleFactorHandle");
			object zeroHandle = GetField<object>(receiver, "_zeroOffsetHandle");

			InvokeMethod(freqHandle, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(powerHandle, "SetDefaultValue", 75f, 0f, 100f);
			InvokeMethod(scaleHandle, "SetDefaultValue", 1f, 0f, 2f);
			InvokeMethod(zeroHandle, "SetDefaultValue", 10f, 0f, 15f);

			InvokeMethod(generator, "ToggleEnabling", true);
			InvokeMethod(receiver, "TogglePower", true);
			InvokeMethod(receiver, "ToggleZeroSetter", false);

			yield return null;
			yield return null;

			float actualFreq = GetProperty<float>(receiver, "Frequency");
			float actualPowerFactor = GetProperty<float>(receiver, "PowerFactor");
			float actualGain = GetField<float>(receiver, "_defaultScaleFactor");
			float actualZeroOffset = GetField<float>(receiver, "_zeroOffset");

			Assert.AreEqual(9000f, actualFreq, 15f);
			Assert.AreEqual(1.5f, actualPowerFactor, 0.15f);
			Assert.AreEqual(1f, actualGain, 0.05f);
			Assert.AreEqual(10f, actualZeroOffset, 0.5f);

			Type slotEnumType = GetRuntimeType("WaveProject.PhysicsModels.Lab1SlotType");
			Type probeEnumType = GetRuntimeType("WaveProject.PhysicsModels.Lab1ProbeType");
			object slotLong = Enum.Parse(slotEnumType, "Longitudinal");
			object slotTrans = Enum.Parse(slotEnumType, "Transverse");
			object probePin = Enum.Parse(probeEnumType, "Pin");
			object probeLoop = Enum.Parse(probeEnumType, "Loop");

			// 3a. Longitudinal + Pin at two carriage/piston positions
			SetField(station, "longInsert", true);
			SetField(station, "crossInsert", false);
			SetField(station, "loopInsert", false);

			InvokeMethod(piston, "SetDefaultPosition", 0.25f);
			InvokeMethod(longCarriage, "SetDefaultPosition", 0.30f);
			yield return null;
			yield return null;

			float zKz1 = (float)InvokeMethod(station, "GetPistonOffset");
			float zLong1 = (float)InvokeMethod(station, "GetLongOffset");
			double z1 = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab1Math", "CalculateLongitudinalZ", (double)zKz1, (double)zLong1);
			double expectedSq1 = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab1Math",
				"CalculateSquaredSignalTerm",
				(double)actualPowerFactor, (double)actualFreq, slotLong, probePin, 1.0, z1);
			float resultLongPin1 = GetField<float>(receiver, "_result");
			Assert.IsFalse(float.IsNaN(resultLongPin1), "Lab1 Longitudinal Pin _result must not be NaN.");
			Assert.AreEqual((float)(expectedSq1 * actualGain * 100.0), resultLongPin1, 0.25f, "Lab1 Longitudinal Pin mismatch at pos 1.");

			// Move carriage & piston -> signal must change and match Lab1Math
			InvokeMethod(piston, "SetDefaultPosition", 0.80f);
			InvokeMethod(longCarriage, "SetDefaultPosition", 0.72f);
			yield return null;
			yield return null;

			float zKz2 = (float)InvokeMethod(station, "GetPistonOffset");
			float zLong2 = (float)InvokeMethod(station, "GetLongOffset");
			double z2 = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab1Math", "CalculateLongitudinalZ", (double)zKz2, (double)zLong2);
			double expectedSq2 = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab1Math",
				"CalculateSquaredSignalTerm",
				(double)actualPowerFactor, (double)actualFreq, slotLong, probePin, 1.0, z2);
			float resultLongPin2 = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedSq2 * actualGain * 100.0), resultLongPin2, 0.25f, "Lab1 Longitudinal Pin mismatch at pos 2.");
			Assert.Greater(Mathf.Abs(resultLongPin2 - resultLongPin1), 1f, "Lab1 signal should vary when moving piston/carriage.");

			// 3b. Longitudinal + Loop at same position -> pin + loop == (n_g^2 * n_p * 100)
			SetField(station, "loopInsert", true);
			yield return null;
			yield return null;

			double expectedLongLoopSq = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab1Math",
				"CalculateSquaredSignalTerm",
				(double)actualPowerFactor, (double)actualFreq, slotLong, probeLoop, 1.0, z2);
			float resultLongLoop = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedLongLoopSq * actualGain * 100.0), resultLongLoop, 0.25f, "Lab1 Longitudinal Loop mismatch.");
			Assert.AreEqual(actualPowerFactor * actualPowerFactor * actualGain * 100f, resultLongPin2 + resultLongLoop, 0.5f, "Lab1 Pin + Loop standing-wave quadrature.");

			// 3c. Transverse + Pin vs Loop at waveguide center x = a/2 (t = 0.5)
			SetField(station, "longInsert", false);
			SetField(station, "crossInsert", true);
			SetField(station, "loopInsert", false);

			// Pick piston offset near an antinode of sin(2*pi*z / lambda_g)
			double lambdaG = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab1Math", "CalculateWaveguideWavelengthFromMHz", (double)actualFreq);
			float zAntinodeKz = (float)(Math.Ceiling((0.421 / (lambdaG * 0.5)) - 0.5) * (lambdaG * 0.5) + lambdaG * 0.25 - 0.421);
			float tAntinode = Mathf.Clamp01(zAntinodeKz / 0.070f);

			InvokeMethod(piston, "SetDefaultPosition", tAntinode);
			InvokeMethod(crossCarriage, "SetDefaultPosition", 0.5f);
			yield return null;
			yield return null;

			float xCenter = (float)InvokeMethod(station, "GetCrossOffset");
			float zKzTrans = (float)InvokeMethod(station, "GetPistonOffset");
			double zTrans = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab1Math", "CalculateTransverseZ", (double)zKzTrans);
			double expectedCrossPinSq = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab1Math",
				"CalculateSquaredSignalTerm",
				(double)actualPowerFactor, (double)actualFreq, slotTrans, probePin, (double)xCenter, zTrans);
			float resultCrossPin = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedCrossPinSq * actualGain * 100.0), resultCrossPin, 0.35f, "Lab1 Transverse Pin mismatch at center.");
			Assert.Greater(resultCrossPin, 50f, "Transverse Pin at x=a/2 and z antinode should produce strong signal.");

			// Switch to Loop at x = a/2 -> node (~0)
			SetField(station, "loopInsert", true);
			yield return null;
			yield return null;

			float resultCrossLoopCenter = GetField<float>(receiver, "_result");
			Assert.Less(resultCrossLoopCenter, 1f, "Transverse Loop at x=a/2 must sit near field node (0).");

			// Move Loop to wall x = 0 -> max
			InvokeMethod(crossCarriage, "SetDefaultPosition", 0f);
			yield return null;
			yield return null;

			float resultCrossLoopWall = GetField<float>(receiver, "_result");
			Assert.Greater(resultCrossLoopWall, 50f, "Transverse Loop at wall x=0 must see strong magnetic field.");

			// 4. Zero-set switch (p_ун = 1): arrow and text must move to n_ун (~10) even with strong signal (>50)
			TMP_Text receiverText = GetField<TMP_Text>(receiver, "_text");
			float arrowRange = GetField<float>(receiver, "_arrowAngleRange");

			// First wait briefly with p_ун = 0 so needle rises well above n_ун
			float startWait = Time.time;
			while (Time.time - startWait < 2.0f)
			{
				if (float.TryParse(receiverText.text, out float currentDisplay) && currentDisplay > 40f)
				{
					break;
				}

				yield return null;
			}

			Assert.IsTrue(float.TryParse(receiverText.text, out float preZeroDisplay), $"Receiver text '{receiverText.text}' should parse as number.");
			Assert.Greater(preZeroDisplay, 40f, "Before enabling zero-set, meter needle should rise above 40.");

			// Now enable zero-set (p_ун = 1) -> needle must converge to actualZeroOffset (~10)
			InvokeMethod(receiver, "ToggleZeroSetter", true);
			startWait = Time.time;
			while (Time.time - startWait < 3.0f)
			{
				if (float.TryParse(receiverText.text, out float currentDisplay) && Mathf.Abs(currentDisplay - actualZeroOffset) <= 1.5f)
				{
					break;
				}

				yield return null;
			}

			Assert.IsTrue(float.TryParse(receiverText.text, out float zeroDisplay));
			Assert.AreEqual(actualZeroOffset, zeroDisplay, 1.5f, "With zero-set ON (p_ун=1), receiver display must settle on n_ун.");
			AssertQuaternionFinite(receiverArrow.rotation, "Lab1 Receiver._arrow");

			Quaternion expectedZeroRot = (Quaternion)InvokeStatic(
				"WaveProject.Utility.Utils",
				"GetRotationInRange",
				actualZeroOffset, 0f, 100f, -arrowRange, arrowRange, Vector3.right);
			Assert.Less(
				Quaternion.Angle(receiverArrow.rotation, expectedZeroRot),
				3.0f,
				"With zero-set ON (p_ун=1), receiver arrow rotation must align with n_ун.");

			AssertNoCapturedErrors("Lab1_EndToEnd_PhysicalRanges_Inserts_SignalAndZeroSet");
		}

		#endregion

		#region 4. End-to-End Lab 2 (Circular Waveguide E01 / H11)

		[UnityTest]
		public IEnumerator Lab2_EndToEnd_PhysicalRanges_SmoothAndStepped_MinFrequency7500NoNaN()
		{
			yield return LoadSceneAndTick("Lab2", 5);

			object station = FindSingleRuntimeObject("WaveProject.RotatableStation");
			object calculator = FindSingleRuntimeObject("WaveProject.Lab2Calculation");
			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");

			// 1. Verify actual piston physical range and 0..360 deg probe rotation
			Component piston = GetField<Component>(station, "_piston");
			object rotatablePart = GetField<object>(station, "_rotatablePart");

			Transform pistonLeft = GetField<Transform>(piston, "_leftPoint");
			Transform pistonRight = GetField<Transform>(piston, "_rightPoint");

			InvokeMethod(piston, "SetDefaultPosition", 0f);
			float pistonMinM = (float)InvokeMethod(station, "GetPistonOffset");
			InvokeMethod(piston, "SetDefaultPosition", 1f);
			float pistonMaxM = (float)InvokeMethod(station, "GetPistonOffset");
			float pistonRawSpanM = Mathf.Abs(pistonRight.position.z - pistonLeft.position.z);

			Debug.Log(
				$"[PlayMode QA][Lab2 Ranges] " +
				$"Piston: [{pistonMinM:F5}, {pistonMaxM:F5}] m (raw world dZ={pistonRawSpanM:F5} m, spec [0, 0.070]); " +
				$"Probe rotation sweep: 0..360 deg");

			Assert.AreEqual(0f, pistonMinM, 1e-4f);
			Assert.AreEqual(0.070f, pistonMaxM, 1e-3f, "Lab2 piston range must match 0.070 m from docs/MATH_MODELS.md");

			foreach (float deg in new[] { 0f, 45f, 90f, 180f, 270f, 359f })
			{
				InvokeMethod(rotatablePart, "SetDefaultRotation", deg);
				float reported = (float)InvokeMethod(station, "GetRotation");
				Assert.AreEqual(deg, reported, 0.25f, $"Lab2 GetRotation mismatch at {deg} deg.");
			}

			Transform receiverArrow = GetField<Transform>(receiver, "_arrow");
			AssertAncestorsIdentityRotation(receiverArrow, "Lab2 Receiver._arrow");

			// 2. Enable Generator (9000 MHz, power=50 -> n_g=1.0) and Receiver (gain=1.0)
			object freqHandle = GetField<object>(generator, "_frequencyHandle");
			object powerHandle = GetField<object>(generator, "_powerHandle");
			object scaleHandle = GetField<object>(receiver, "_scaleFactorHandle");

			InvokeMethod(freqHandle, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(powerHandle, "SetDefaultValue", 50f, 0f, 100f);
			InvokeMethod(scaleHandle, "SetDefaultValue", 1f, 0f, 2f);

			InvokeMethod(generator, "ToggleEnabling", true);
			InvokeMethod(receiver, "TogglePower", true);
			InvokeMethod(receiver, "ToggleZeroSetter", false);
			yield return null;
			yield return null;

			float actualFreq = GetProperty<float>(receiver, "Frequency");
			float actualPowerFactor = GetProperty<float>(receiver, "PowerFactor");
			float actualGain = GetField<float>(receiver, "_defaultScaleFactor");

			// 3a. Smooth transition (_isConnectionSmooth = true): depends on sin(|phi|) and piston z
			SetField(calculator, "_isConnectionSmooth", true);
			InvokeMethod(piston, "SetDefaultPosition", 0.35f);

			InvokeMethod(rotatablePart, "SetDefaultRotation", 0f);
			yield return null;
			yield return null;
			float smoothPhi0 = GetField<float>(receiver, "_result");
			Assert.AreEqual(0f, smoothPhi0, 0.1f, "Smooth transition at phi=0 deg must yield 0 signal.");

			InvokeMethod(rotatablePart, "SetDefaultRotation", 90f);
			yield return null;
			yield return null;
			float z1 = (float)InvokeMethod(station, "GetPistonOffset");
			float phi1 = (float)InvokeMethod(station, "GetRotation");
			double expectedSmooth90 = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab2Math",
				"CalculateSquaredSignal",
				(double)actualPowerFactor, (double)actualFreq, (double)z1, (double)phi1, true);
			float smoothPhi90 = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedSmooth90 * actualGain * 100.0), smoothPhi90, 0.35f, "Lab2 smooth phi=90 mismatch.");

			// Move piston -> signal changes and matches Lab2Math
			InvokeMethod(piston, "SetDefaultPosition", 0.85f);
			yield return null;
			yield return null;
			float z2 = (float)InvokeMethod(station, "GetPistonOffset");
			double expectedSmooth90Moved = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab2Math",
				"CalculateSquaredSignal",
				(double)actualPowerFactor, (double)actualFreq, (double)z2, (double)phi1, true);
			float smoothPhi90Moved = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedSmooth90Moved * actualGain * 100.0), smoothPhi90Moved, 0.35f, "Lab2 smooth piston shift mismatch.");
			Assert.Greater(Mathf.Abs(smoothPhi90Moved - smoothPhi90), 0.5f, "Lab2 smooth signal must respond to piston shift.");

			// 3b. Stepped transition (_isConnectionSmooth = false): E01 present even at phi = 0 deg
			SetField(calculator, "_isConnectionSmooth", false);
			InvokeMethod(rotatablePart, "SetDefaultRotation", 0f);
			InvokeMethod(piston, "SetDefaultPosition", 0.40f);
			yield return null;
			yield return null;

			float zStep = (float)InvokeMethod(station, "GetPistonOffset");
			double expectedStepPhi0 = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab2Math",
				"CalculateSquaredSignal",
				(double)actualPowerFactor, (double)actualFreq, (double)zStep, 0.0, false);
			float stepPhi0 = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedStepPhi0 * actualGain * 100.0), stepPhi0, 0.35f, "Lab2 stepped phi=0 mismatch.");
			Assert.Greater(stepPhi0, 1f, "Stepped transition at phi=0 deg (9000 MHz) must show non-zero E01 wave.");

			// Rotate probe to 90 deg in stepped mode -> reacts to phi (H11 superposition)
			InvokeMethod(rotatablePart, "SetDefaultRotation", 90f);
			yield return null;
			yield return null;

			double expectedStepPhi90 = (double)InvokeStaticWithDefaults(
				"WaveProject.PhysicsModels.Lab2Math",
				"CalculateSquaredSignal",
				(double)actualPowerFactor, (double)actualFreq, (double)zStep, 90.0, false);
			float stepPhi90 = GetField<float>(receiver, "_result");
			Assert.AreEqual((float)(expectedStepPhi90 * actualGain * 100.0), stepPhi90, 0.35f, "Lab2 stepped phi=90 mismatch.");
			Assert.Greater(Mathf.Abs(stepPhi90 - stepPhi0), 0.5f, "Lab2 stepped signal must respond to probe angle phi.");

			// 4. Minimum frequency 7500 MHz (below E01 cutoff ~7654 MHz): ZERO NaN/Infinity in both smooth and stepped modes!
			InvokeMethod(freqHandle, "SetDefaultValue", 7500f, 7500f, 10500f);
			foreach (bool smooth in new[] { true, false })
			{
				SetField(calculator, "_isConnectionSmooth", smooth);
				yield return null;
				yield return null;

				float freq7500 = GetProperty<float>(receiver, "Frequency");
				Assert.AreEqual(7500f, freq7500, 15f);

				float wl = GetField<float>(calculator, "waveLength");
				float wlE01 = GetField<float>(calculator, "secondaryWaveLength");
				float wlH11 = GetField<float>(calculator, "closedWaveLength");
				float res7500 = GetField<float>(receiver, "_result");
				TMP_Text recText = GetField<TMP_Text>(receiver, "_text");

				Assert.IsFalse(float.IsNaN(wl) || float.IsInfinity(wl), $"Lab2 7500 MHz waveLength invalid (smooth={smooth}).");
				Assert.IsFalse(float.IsNaN(wlE01) || float.IsInfinity(wlE01), $"Lab2 7500 MHz secondaryWaveLength invalid (smooth={smooth}).");
				Assert.IsFalse(float.IsNaN(wlH11) || float.IsInfinity(wlH11), $"Lab2 7500 MHz closedWaveLength invalid (smooth={smooth}).");
				Assert.IsFalse(float.IsNaN(res7500) || float.IsInfinity(res7500), $"Lab2 7500 MHz Receiver._result invalid (smooth={smooth}).");
				Assert.IsFalse(recText.text.Contains("NaN"), $"Lab2 7500 MHz Receiver text contains NaN (smooth={smooth}).");
				AssertQuaternionFinite(receiverArrow.rotation, $"Lab2 7500 MHz Receiver._arrow (smooth={smooth})");
			}

			AssertNoCapturedErrors("Lab2_EndToEnd_PhysicalRanges_SmoothAndStepped_MinFrequency7500NoNaN");
		}

		#endregion

		#region 5. End-to-End Lab 3 (Polarization & Phase-Shift Plates)

		[UnityTest]
		public IEnumerator Lab3_EndToEnd_PlateGeneratorRanges_EmptyMetalDielectricAndHornRotation()
		{
			yield return LoadSceneAndTick("Lab3", 5);

			object plateGenerator = FindSingleRuntimeObject("WaveProject.Station.PlateLogic.PlateGenerator");
			object antenna = FindSingleRuntimeObject("WaveProject.Station.ReceivingAntenna");
			object calculator = FindSingleRuntimeObject("WaveProject.Lab3Calculation");
			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");

			// 1. Verify actual PlateGenerator serialized ranges in Lab3.unity (mm and epsilon)
			float lengthMin = GetField<float>(plateGenerator, "_lengthMinValue");
			float lengthMax = GetField<float>(plateGenerator, "_lengthMaxValue");
			float thicknessMin = GetField<float>(plateGenerator, "_thicknessMinValue");
			float thicknessMax = GetField<float>(plateGenerator, "_thicknessMaxValue");
			float epsMin = GetField<float>(plateGenerator, "_resistanceMinValue");
			float epsMax = GetField<float>(plateGenerator, "_resistanceMaxValue");

			Debug.Log(
				$"[PlayMode QA][Lab3 PlateGenerator Ranges] " +
				$"Length: [{lengthMin}, {lengthMax}] mm; " +
				$"Thickness: [{thicknessMin}, {thicknessMax}] mm; " +
				$"Permittivity (eps): [{epsMin}, {epsMax}]");

			Assert.Greater(lengthMin, 0f);
			Assert.AreEqual(1f, lengthMin, 1e-4f);
			Assert.AreEqual(200f, lengthMax, 1e-4f);
			Assert.AreEqual(0.1f, thicknessMin, 1e-4f);
			Assert.AreEqual(5f, thicknessMax, 1e-4f);
			Assert.AreEqual(2f, epsMin, 1e-4f);
			Assert.AreEqual(10f, epsMax, 1e-4f);

			Transform receiverArrow = GetField<Transform>(receiver, "_arrow");
			AssertAncestorsIdentityRotation(receiverArrow, "Lab3 Receiver._arrow");

			// 2. Enable Generator (9000 MHz, power=50 -> n_g=1.0) and Receiver (gain=1.0)
			object freqHandle = GetField<object>(generator, "_frequencyHandle");
			object powerHandle = GetField<object>(generator, "_powerHandle");
			object scaleHandle = GetField<object>(receiver, "_scaleFactorHandle");
			object hornRotatePart = GetField<object>(antenna, "_rotatePart");

			InvokeMethod(freqHandle, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(powerHandle, "SetDefaultValue", 50f, 0f, 100f);
			InvokeMethod(scaleHandle, "SetDefaultValue", 1f, 0f, 2f);

			InvokeMethod(generator, "ToggleEnabling", true);
			InvokeMethod(receiver, "TogglePower", true);
			InvokeMethod(receiver, "ToggleZeroSetter", false);
			yield return null;
			yield return null;

			float actualFreq = GetProperty<float>(receiver, "Frequency");
			float actualPowerFactor = GetProperty<float>(receiver, "PowerFactor");
			float actualGain = GetField<float>(receiver, "_defaultScaleFactor");
			double lambda = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "ComputeFreeSpaceWavelengthFromMHz", (double)actualFreq);

			Type plateTypeEnum = GetRuntimeType("WaveProject.Station.PlateLogic.Plates.PlateType");
			object plateNone = Enum.Parse(plateTypeEnum, "None");
			object plateMetal = Enum.Parse(plateTypeEnum, "Metal");
			object plateDielectric = Enum.Parse(plateTypeEnum, "Dielectric");

			// 3a. Empty plate: sweeps horn theta = 0, 45, 90 deg -> peak at 0 deg, null at 90 deg
			InvokeMethod(calculator, "SetPhaseShiftPlate", plateNone, 0f, 0f, 0f);
			float emptyAt0 = 0f;
			float emptyAt90 = 0f;
			foreach (float deg in new[] { 0f, 45f, 90f })
			{
				InvokeMethod(hornRotatePart, "SetDefaultRotation", deg);
				yield return null;
				yield return null;

				float thetaDeg = (float)InvokeMethod(antenna, "GetRotation");
				double thetaRad = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "DegreesToRadians", (double)thetaDeg);
				double polSq = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "ComputeEmptySignalLevel", thetaRad);
				double expectedCalc = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "ComputeCalculatorValue", (double)actualPowerFactor, polSq);
				float actualResult = GetField<float>(receiver, "_result");

				Assert.IsFalse(float.IsNaN(actualResult), $"Lab3 empty plate NaN at theta={deg}");
				Assert.AreEqual((float)(expectedCalc * actualGain * 100.0), actualResult, 0.35f, $"Lab3 empty plate mismatch at theta={deg}");

				if (Mathf.Approximately(deg, 0f)) emptyAt0 = actualResult;
				if (Mathf.Approximately(deg, 90f)) emptyAt90 = actualResult;
			}
			Assert.Greater(emptyAt0 - emptyAt90, 50f, "Lab3 empty plate signal must drop from peak (0 deg) to null (90 deg).");

			// 3b. Metal plate (l = 50 mm, t = 2 mm)
			InvokeMethod(calculator, "SetPhaseShiftPlate", plateMetal, 50f, 2f, 0f);
			var metalReadings = new List<float>();
			foreach (float deg in new[] { 0f, 35f, 70f, 125f })
			{
				InvokeMethod(hornRotatePart, "SetDefaultRotation", deg);
				yield return null;
				yield return null;

				float thetaDeg = (float)InvokeMethod(antenna, "GetRotation");
				double thetaRad = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "DegreesToRadians", (double)thetaDeg);
				double polSq = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab3Math", "ComputeMetalSignalLevel", thetaRad, lambda, 0.050, 0.002);
				double expectedCalc = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "ComputeCalculatorValue", (double)actualPowerFactor, polSq);
				float actualResult = GetField<float>(receiver, "_result");

				Assert.IsFalse(float.IsNaN(actualResult), $"Lab3 metal plate NaN at theta={deg}");
				Assert.AreEqual((float)(expectedCalc * actualGain * 100.0), actualResult, 0.35f, $"Lab3 metal plate mismatch at theta={deg}");
				metalReadings.Add(actualResult);
			}
			Assert.Greater(metalReadings.Max() - metalReadings.Min(), 5f, "Lab3 metal plate signal must vary with horn angle theta.");

			// 3c. Dielectric plate (l = 30 mm, t = 2 mm, eps = 4.5)
			InvokeMethod(calculator, "SetPhaseShiftPlate", plateDielectric, 30f, 2f, 4.5f);
			var dielectricReadings = new List<float>();
			foreach (float deg in new[] { 0f, 30f, 60f, 110f })
			{
				InvokeMethod(hornRotatePart, "SetDefaultRotation", deg);
				yield return null;
				yield return null;

				float thetaDeg = (float)InvokeMethod(antenna, "GetRotation");
				double thetaRad = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "DegreesToRadians", (double)thetaDeg);
				double polSq = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab3Math", "ComputeDielectricSignalLevel", thetaRad, lambda, 0.030, 0.002, 4.5);
				double expectedCalc = (double)InvokeStatic("WaveProject.PhysicsModels.Lab3Math", "ComputeCalculatorValue", (double)actualPowerFactor, polSq);
				float actualResult = GetField<float>(receiver, "_result");

				Assert.IsFalse(float.IsNaN(actualResult), $"Lab3 dielectric plate NaN at theta={deg}");
				Assert.AreEqual((float)(expectedCalc * actualGain * 100.0), actualResult, 0.35f, $"Lab3 dielectric plate mismatch at theta={deg}");
				dielectricReadings.Add(actualResult);
			}
			Assert.Greater(dielectricReadings.Max() - dielectricReadings.Min(), 5f, "Lab3 dielectric plate signal must vary with horn angle theta.");

			AssertNoCapturedErrors("Lab3_EndToEnd_PlateGeneratorRanges_EmptyMetalDielectricAndHornRotation");
		}

		#endregion

		#region 6. End-to-End Lab 4 (Faraday Effect in Ferrite)

		[UnityTest]
		public IEnumerator Lab4_EndToEnd_ExtraHandles_PowerUnitCurrent_WireSwapRatioAndInputBlocking()
		{
			yield return LoadSceneAndTick("Lab4", 5);

			object entryPoint = FindSingleRuntimeObject("WaveProject.EntryPoint");
			object powerUnit = FindSingleRuntimeObject("WaveProject.PowerUnit");
			object calculator = FindSingleRuntimeObject("WaveProject.Lab4Calculation");
			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");

			// 1. Verify extra handles mode is enabled across EntryPoint, Generator, and Receiver
			Assert.IsTrue(GetField<bool>(entryPoint, "useExtraHandles"), "Lab4 EntryPoint.useExtraHandles must be true.");
			Assert.IsTrue(GetField<bool>(generator, "DBhandleIsActive"), "Lab4 Generator must run in dB weakening mode.");
			Assert.IsTrue(GetField<bool>(receiver, "_multiplierIsEnabled"), "Lab4 Receiver must enable scale multiplier handle.");

			object multiplierHandle = GetField<object>(receiver, "_scaleMultiplierHandle");
			List<float> multiplierStates = GetField<List<float>>(multiplierHandle, "states");
			Assert.IsNotNull(multiplierStates);
			Assert.GreaterOrEqual(multiplierStates.Count, 3, "Lab4 Receiver multiplier handle must have at least 3 states (x1, x10, x100).");
			Assert.IsTrue(multiplierStates.Contains(1f) && multiplierStates.Contains(10f) && multiplierStates.Contains(100f),
				$"Lab4 multiplier states missing 1/10/100: [{string.Join(", ", multiplierStates)}]");

			float minCurrent = GetField<float>(powerUnit, "_minPower");
			float maxCurrent = GetField<float>(powerUnit, "_maxPower");
			Debug.Log(
				$"[PlayMode QA][Lab4 Config] " +
				$"PowerUnit current range: [{minCurrent}, {maxCurrent}] A; " +
				$"Receiver multiplier states: [{string.Join(", ", multiplierStates)}]; " +
				$"gamma={GetProperty<float>(calculator, "FerriteAttenuationDiffDb"):F2} dB");

			Assert.AreEqual(0f, minCurrent, 1e-4f);
			Assert.AreEqual(1f, maxCurrent, 1e-4f);

			// Verify both Receiver and PowerUnit arrow parents have identity rotation
			Transform receiverArrow = GetField<Transform>(receiver, "_arrow");
			Transform powerArrow = GetField<Transform>(powerUnit, "_arrow");
			AssertAncestorsIdentityRotation(receiverArrow, "Lab4 Receiver._arrow");
			AssertAncestorsIdentityRotation(powerArrow, "Lab4 PowerUnit._arrow");

			// 2. Enable Generator (9000 MHz, dB attenuation in [20, 80]), Receiver (gain=1.0), and PowerUnit
			object freqHandle = GetField<object>(generator, "_frequencyHandle");
			object dbHandle = GetField<object>(generator, "_DBWeakeningHandle");
			object scaleHandle = GetField<object>(receiver, "_scaleFactorHandle");
			object powerHandle = GetField<object>(powerUnit, "_powerHandle");
			object antennaHandle = GetField<object>(powerUnit, "_rotatableAntenna");

			InvokeMethod(freqHandle, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(dbHandle, "SetDefaultValue", 60f, 20f, 80f);
			InvokeMethod(scaleHandle, "SetDefaultValue", 1f, 0f, 2f);
			SetField(multiplierHandle, "currentState", multiplierStates.IndexOf(1f));

			InvokeMethod(generator, "ToggleEnabling", true);
			InvokeMethod(receiver, "TogglePower", true);
			InvokeMethod(receiver, "ToggleZeroSetter", false);
			InvokeMethod(powerUnit, "ToggleEnabling", true);
			yield return null;
			yield return null;

			Assert.AreEqual(60f, GetProperty<float>(receiver, "PowerFactor"), 1.5f, "Lab4 Generator must pass dB weakening value (60 dB) to Receiver.");

			// Verify Generator dB endpoints 20 dB and 80 dB
			InvokeMethod(dbHandle, "SetDefaultValue", 20f, 20f, 80f);
			yield return null;
			Assert.AreEqual(20f, GetProperty<float>(receiver, "PowerFactor"), 1.5f, "Lab4 Generator min dB (20 dB) check.");

			InvokeMethod(dbHandle, "SetDefaultValue", 80f, 20f, 80f);
			yield return null;
			Assert.AreEqual(80f, GetProperty<float>(receiver, "PowerFactor"), 1.5f, "Lab4 Generator max dB (80 dB) check.");

			// Restore to 60 dB (U_g = 0.1, U_g^2 = 0.01) so both forward & reversed stay cleanly in (0, 100)
			InvokeMethod(dbHandle, "SetDefaultValue", 60f, 20f, 80f);
			yield return null;

			// 3. Verify PowerUnit current sweep I in [0, 1] A changes beta(I) per Lab4Math
			float thetaInit = GetField<float>(powerUnit, "startPolarizationAngle");
			Assert.GreaterOrEqual(thetaInit, 110f);
			Assert.LessOrEqual(thetaInit, 130f);

			float prevBeta = float.NegativeInfinity;
			foreach (float targetCurrent in new[] { 0f, 0.25f, 0.60f, 1.0f })
			{
				InvokeMethod(powerHandle, "SetDefaultValue", targetCurrent, 0f, 1f);
				yield return null;
				yield return null;

				float currentAmp = GetField<float>(powerUnit, "_currentPower");
				float actualBeta = (float)InvokeMethod(powerUnit, "GetPolarizationAngle");
				double expectedBeta = (double)InvokeStatic(
					"WaveProject.PhysicsModels.Lab4Math",
					"CalculatePolarizationAngleDeg",
					(double)thetaInit, (double)currentAmp);

				Assert.AreEqual((float)expectedBeta, actualBeta, 0.05f, $"Lab4 beta(I) mismatch at I={currentAmp:F3} A.");
				Assert.Greater(actualBeta, prevBeta, $"Lab4 beta(I) must strictly increase with current I={currentAmp:F3} A.");
				prevBeta = actualBeta;
				AssertQuaternionFinite(powerArrow.rotation, $"Lab4 PowerUnit._arrow at I={targetCurrent}");
			}

			// 4. Verify Receiver multiplier states scale _result by 1 / n_x
			InvokeMethod(powerHandle, "SetDefaultValue", 0.5f, 0f, 1f);
			yield return null;
			float betaAt05 = (float)InvokeMethod(powerUnit, "GetPolarizationAngle");
			InvokeMethod(antennaHandle, "SetDefaultRotation", betaAt05 + 20f);
			InvokeMethod(dbHandle, "SetDefaultValue", 40f, 20f, 80f); // U_g = 1.0 -> strong signal (~88 at x1)
			SetField(multiplierHandle, "currentState", multiplierStates.IndexOf(1f));
			yield return null;
			yield return null;
			float resultX1 = GetField<float>(receiver, "_result");

			SetField(multiplierHandle, "currentState", multiplierStates.IndexOf(10f));
			yield return null;
			yield return null;
			float resultX10 = GetField<float>(receiver, "_result");

			SetField(multiplierHandle, "currentState", multiplierStates.IndexOf(100f));
			yield return null;
			yield return null;
			float resultX100 = GetField<float>(receiver, "_result");

			Assert.Greater(resultX1, 50f);
			Assert.AreEqual(resultX1 / 10f, resultX10, 0.25f, "Lab4 Receiver x10 multiplier scaling mismatch.");
			Assert.AreEqual(resultX1 / 100f, resultX100, 0.1f, "Lab4 Receiver x100 multiplier scaling mismatch.");

			// 5. Verify PowerUnit wire-swap input blocking (Open -> Cancel, Open -> ChangeWires) & Forward/Reversed ratio = 10^(gamma/10)
			Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputController));
			Component changeWiresUi = GetField<Component>(powerUnit, "_changeWireUiView");
			Assert.IsNotNull(changeWiresUi);

			// Set 60 dB + x1 so neither forward nor reversed saturates
			InvokeMethod(dbHandle, "SetDefaultValue", 60f, 20f, 80f);
			SetField(multiplierHandle, "currentState", multiplierStates.IndexOf(1f));
			yield return null;
			yield return null;

			Assert.IsFalse(GetField<bool>(calculator, "reversed"));
			float forwardResult = GetField<float>(receiver, "_result");
			float forwardCalc = (float)InvokeMethod(calculator, "CalculateValue", 60f, 9000f);
			Assert.Greater(forwardResult, 0.1f);

			// Open menu -> UI shown & user input blocked
			InvokeMethod(powerUnit, "OpenChangeWiresMenu");
			Assert.IsTrue(changeWiresUi.gameObject.activeSelf, "OpenChangeWiresMenu must activate ChangeWiresUIView.");
			Assert.IsTrue(GetProperty<bool>(inputController, "IsUserInputBlocked"), "OpenChangeWiresMenu must block user input while modal is open.");

			// Cancel -> UI hidden, input unblocked, reversed unchanged
			InvokeMethod(powerUnit, "Cancel");
			Assert.IsFalse(changeWiresUi.gameObject.activeSelf, "Cancel must hide ChangeWiresUIView.");
			Assert.IsFalse(GetProperty<bool>(inputController, "IsUserInputBlocked"), "Cancel must unblock user input.");
			Assert.IsFalse(GetField<bool>(calculator, "reversed"), "Cancel must not flip reversed.");

			// Open menu -> Confirm ChangeWires -> UI hidden, input unblocked, reversed toggled to true
			InvokeMethod(powerUnit, "OpenChangeWiresMenu");
			Assert.IsTrue(GetProperty<bool>(inputController, "IsUserInputBlocked"));
			InvokeMethod(powerUnit, "ChangeWires");
			Assert.IsFalse(changeWiresUi.gameObject.activeSelf, "ChangeWires must hide ChangeWiresUIView.");
			Assert.IsFalse(GetProperty<bool>(inputController, "IsUserInputBlocked"), "ChangeWires must unblock user input so player does not get stuck.");
			Assert.IsTrue(GetField<bool>(calculator, "reversed"), "ChangeWires must toggle calculator.reversed.");

			yield return null;
			yield return null;

			float reversedResult = GetField<float>(receiver, "_result");
			float reversedCalc = (float)InvokeMethod(calculator, "CalculateValue", 60f, 9000f);
			float gammaDb = GetProperty<float>(calculator, "FerriteAttenuationDiffDb");
			double expectedRatio = Math.Pow(10.0, gammaDb / 10.0);

			Assert.AreEqual(expectedRatio, reversedCalc / forwardCalc, expectedRatio * 1e-3,
				$"Lab4 reversed/forward calculator ratio must equal L_phi^2 = 10^(gamma/10) (gamma={gammaDb:F2} dB).");
			Assert.AreEqual(expectedRatio, reversedResult / forwardResult, expectedRatio * 5e-3,
				$"Lab4 reversed/forward Receiver._result ratio must equal L_phi^2 = 10^(gamma/10) (gamma={gammaDb:F2} dB).");

			AssertQuaternionFinite(receiverArrow.rotation, "Lab4 Receiver._arrow");
			AssertNoCapturedErrors("Lab4_EndToEnd_ExtraHandles_PowerUnitCurrent_WireSwapRatioAndInputBlocking");
		}

		#endregion

		#region 7. Teacher Fixes P1-P5 & Collider Hygiene Verification

		[UnityTest]
		public IEnumerator P1_AllFourLabs_ReceiverHasNoKhzText_AndDisplayIsCentered()
		{
			foreach (string sceneName in new[] { "Lab1", "Lab2", "Lab3", "Lab4" })
			{
				yield return LoadSceneAndTick(sceneName, 5);

				Component receiver = (Component)FindSingleRuntimeObject("WaveProject.Station.Receiver");
				Transform khzChild = receiver.transform.Find("KHZ_Text");
				Assert.IsTrue(khzChild == null || !khzChild.gameObject.activeInHierarchy,
					$"{sceneName}: Receiver/KHZ_Text must be removed or inactive (P1).");

				foreach (TMP_Text tmp in receiver.GetComponentsInChildren<TMP_Text>(true))
				{
					if (!tmp.gameObject.activeInHierarchy || string.IsNullOrEmpty(tmp.text))
					{
						continue;
					}

					Assert.IsFalse(
						tmp.text.IndexOf("khz", StringComparison.OrdinalIgnoreCase) >= 0,
						$"{sceneName}: Active Receiver TMP_Text '{tmp.name}' still displays '{tmp.text}' (P1).");
				}

				TMP_Text displayText = GetField<TMP_Text>(receiver, "_text");
				Assert.IsNotNull(displayText, $"{sceneName}: Receiver._text must be assigned.");
				Assert.AreEqual(TextAlignmentOptions.Center, displayText.alignment, $"{sceneName}: Receiver._text must be centered.");
				Assert.AreEqual(-0.01677f, displayText.transform.parent.localPosition.z, 0.005f,
					$"{sceneName}: Receiver display parent must be centered horizontally in the dark display bezel.");
			}

			AssertNoCapturedErrors("P1_AllFourLabs_ReceiverHasNoKhzText_AndDisplayIsCentered");
		}

		[UnityTest]
		public IEnumerator P2_AllFiveScenes_HaveNoManualButtonsTextsOrRemovedCodeMembers()
		{
			Type utilsType = GetRuntimeType("WaveProject.Utility.Utils");
			Type mainMenuType = GetRuntimeType("WaveProject.UI.MainMenu");
			Type menuViewType = GetRuntimeType("WaveProject.UI.MenuUIView");

			Assert.IsNull(utilsType.GetField("DefaultManualUrl", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			Assert.IsNull(utilsType.GetMethod("ResolveManualUrl", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			Assert.IsNull(mainMenuType.GetField("_manualButton", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			Assert.IsNull(mainMenuType.GetMethod("OpenManual", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			Assert.IsNull(menuViewType.GetField("_manualButton", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			Assert.IsNull(menuViewType.GetMethod("OpenManual", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));

			foreach (string sceneName in AllScenes)
			{
				yield return LoadSceneAndTick(sceneName, 5);
				AssertNoManualButtonsOrTexts(sceneName);
			}

			AssertNoCapturedErrors("P2_AllFiveScenes_HaveNoManualButtonsTextsOrRemovedCodeMembers");
		}

		[UnityTest]
		public IEnumerator P3_P4_P5_Lab4_AmmeterScale_TenthDbGenerator_LiveHornDegrees_AndColliderHygiene()
		{
			yield return LoadSceneAndTick("Lab4", 5);

			// P3: Calibrated ammeter scale Quad exists under ElectricGenerator behind Arrow
			Component powerUnit = (Component)FindSingleRuntimeObject("WaveProject.PowerUnit");
			Transform ammeterScale = powerUnit.transform.Find("AmmeterScale");
			Assert.IsNotNull(ammeterScale, "Lab4: PowerUnit must contain calibrated AmmeterScale child (P3).");
			MeshRenderer scaleRenderer = ammeterScale.GetComponent<MeshRenderer>();
			Assert.IsNotNull(scaleRenderer);
			Assert.IsNotNull(scaleRenderer.sharedMaterial);
			Assert.IsNotNull(scaleRenderer.sharedMaterial.GetTexture("_BaseMap"), "Lab4: AmmeterScale material must reference PowerUnit_AmmeterScale texture.");
			Assert.IsNull(ammeterScale.GetComponent<Collider>(), "Lab4: AmmeterScale must not have a Collider.");

			// P4: WeakeningStep = 0.1 and Generator displays tenths of dB (e.g. 40.3, 80.0)
			Type settingsType = GetRuntimeType("WaveProject.Configs.InteractionSettings");
			object settingsData = settingsType.GetProperty("Data", BindingFlags.Static | BindingFlags.Public).GetValue(null);
			Assert.IsNotNull(settingsData);
			Assert.AreEqual(0.1f, GetProperty<float>(settingsData, "WeakeningStep"), 1e-4f, "WeakeningStep must be 0.1 dB (P4).");

			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");
			object dbHandle = GetField<object>(generator, "_DBWeakeningHandle");
			TMP_Text dbText = GetField<TMP_Text>(generator, "_textDBWeakening");
			Assert.IsNotNull(dbText);

			// OFF -> "0.0"
			yield return null;
			Assert.AreEqual("0.0", dbText.text);

			InvokeMethod(generator, "ToggleEnabling", true);
			foreach (var sample in new[] { (20.0f, "20.0"), (40.3f, "40.3"), (57.8f, "57.8"), (80.0f, "80.0") })
			{
				InvokeMethod(dbHandle, "SetDefaultValue", sample.Item1, 20f, 80f);
				yield return null;
				yield return null;
				Assert.AreEqual(sample.Item1, GetProperty<float>(receiver, "PowerFactor"), 0.05f, $"Lab4 Generator PowerFactor mismatch at {sample.Item1} dB.");
				Assert.AreEqual(sample.Item2, dbText.text, $"Lab4 Generator _textDBWeakening mismatch at {sample.Item1} dB.");
			}

			// Verify HelpUIView mentions Shift fine adjustment
			Component helpView = (Component)FindSingleRuntimeObject("WaveProject.HelpUIView", includeInactive: true);
			TMP_Text helpBody = helpView.transform.Find("Text (TMP)")?.GetComponent<TMP_Text>();
			Assert.IsNotNull(helpBody);
			Assert.IsTrue(helpBody.text.IndexOf("Shift", StringComparison.OrdinalIgnoreCase) >= 0, "Lab4 HelpUIView must document Shift fine adjustment (P4).");

			// P5: RotateChecker _rotationText updates live with horn rotation (0, 45, 180, 270, 359.6 -> 0) and never sticks at 100
			TMP_Text rotText = GetField<TMP_Text>(powerUnit, "_rotationText");
			Assert.IsNotNull(rotText, "Lab4: PowerUnit._rotationText must be bound to RotateChecker/Text/Text (TMP) (P5).");
			object antenna = GetField<object>(powerUnit, "_rotatableAntenna");

			foreach (var degSample in new[] { (0f, "0"), (45f, "45"), (180f, "180"), (270f, "270"), (359.6f, "0") })
			{
				InvokeMethod(antenna, "SetDefaultRotation", degSample.Item1);
				yield return null;
				yield return null;
				Assert.AreEqual(degSample.Item2, rotText.text, $"Lab4 RotateChecker text mismatch at {degSample.Item1} deg (P5).");
			}

			// Bonus collider hygiene: Lab4 unused PowerHandler collider disabled, and no layer-6 Marker without ISelectable
			Component genComp = (Component)generator;
			Transform powerHandler = genComp.transform.Find("Model/Generator/PowerHandler");
			Assert.IsNotNull(powerHandler);
			Collider phCol = powerHandler.GetComponent<Collider>();
			Assert.IsTrue(phCol == null || !phCol.enabled, "Lab4: Unused Generator PowerHandler collider must be disabled.");

			Type selectableType = GetRuntimeType("WaveProject.Interaction.ISelectable");
			foreach (Collider col in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				if (col.gameObject.layer == 6 && col.name.IndexOf("Marker", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Assert.IsNotNull(col.GetComponent(selectableType),
						$"Lab4: Decorative Marker '{col.name}' without ISelectable must not be on layer 6.");
				}
			}

			AssertNoCapturedErrors("P3_P4_P5_Lab4_AmmeterScale_TenthDbGenerator_LiveHornDegrees_AndColliderHygiene");
		}

		#endregion

		#region 8. P9 (PowerToggle / FreqHandler / Rotated Parents) & P8 (Lab4 80 dB / MultiplierHandle x1)

		[UnityTest]
		public IEnumerator P9_AllFourLabs_PowerToggleEmission_And_FreqHandlerDragUpdate()
		{
			int emissionColorId = Shader.PropertyToID("_EmissionColor");
			string[] labScenes = { "Lab1", "Lab2", "Lab3", "Lab4" };

			foreach (string sceneName in labScenes)
			{
				yield return LoadSceneAndTick(sceneName, 5);

				object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
				object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");
				object powerToggle = GetField<object>(generator, "_powerToggle");
				MeshRenderer powerLamp = GetField<MeshRenderer>(generator, "_powerMeshRenderer");
				object freqHandle = GetField<object>(generator, "_frequencyHandle");
				TMP_Text textFrequency = GetField<TMP_Text>(generator, "_textFrequency");

				Assert.IsNotNull(powerToggle, $"{sceneName}: Generator._powerToggle is null.");
				Assert.IsNotNull(powerLamp, $"{sceneName}: Generator._powerMeshRenderer is null.");
				Assert.IsNotNull(freqHandle, $"{sceneName}: Generator._frequencyHandle is null.");
				Assert.IsNotNull(textFrequency, $"{sceneName}: Generator._textFrequency is null.");

				// 1. Initial boot state: Generator OFF, _EMISSION disabled & Color.black, display shows 0
				Assert.IsFalse(GetField<bool>(generator, "_isEnable"), $"{sceneName}: Generator must start OFF.");
				Material lampMat = powerLamp.material;
				Assert.IsFalse(lampMat.IsKeywordEnabled("_EMISSION"), $"{sceneName}: Power lamp _EMISSION must start OFF.");
				if (lampMat.HasProperty(emissionColorId))
				{
					Assert.AreEqual(Color.black, lampMat.GetColor(emissionColorId), $"{sceneName}: Power lamp _EmissionColor must be black when OFF.");
				}

				Assert.AreEqual(MaterialGlobalIlluminationFlags.EmissiveIsBlack, lampMat.globalIlluminationFlags, $"{sceneName}: GI flags must be EmissiveIsBlack when OFF.");
				Assert.AreEqual("0", textFrequency.text.Trim(), $"{sceneName}: Frequency readout must be 0 when Generator is OFF.");

				// 2. Click PowerToggle via real CustomUpdate(Vector2.zero) -> turns Generator ON & lights HDR lamp
				InvokeMethod(powerToggle, "CustomUpdate", Vector2.zero);
				yield return null;
				yield return null;

				Assert.IsTrue(GetField<bool>(generator, "_isEnable"), $"{sceneName}: PowerToggle click must enable Generator.");
				lampMat = powerLamp.material;
				Assert.IsTrue(lampMat.IsKeywordEnabled("_EMISSION"), $"{sceneName}: Power lamp _EMISSION must be enabled when ON.");
				if (lampMat.HasProperty(emissionColorId))
				{
					Color onColor = lampMat.GetColor(emissionColorId);
					Assert.Greater(onColor.r + onColor.g + onColor.b, 1f, $"{sceneName}: Power lamp _EmissionColor must restore bright HDR color when ON.");
				}

				Assert.AreEqual(MaterialGlobalIlluminationFlags.RealtimeEmissive, lampMat.globalIlluminationFlags, $"{sceneName}: GI flags must be RealtimeEmissive when ON.");
				Assert.IsTrue(float.TryParse(textFrequency.text.Trim(), out float initialOnFreq),
					$"{sceneName}: _textFrequency '{textFrequency.text}' must parse to a number when ON.");
				Assert.GreaterOrEqual(initialOnFreq, 7500f, $"{sceneName}: Enabled frequency must be >= 7500 MHz (not 0).");
				Assert.LessOrEqual(initialOnFreq, 10500f, $"{sceneName}: Enabled frequency must be <= 10500 MHz.");
				Assert.AreEqual(initialOnFreq, GetProperty<float>(receiver, "Frequency"), 0.5f, $"{sceneName}: Receiver.Frequency must match _textFrequency.");

				// 3. Real drag of FreqHandler via CustomUpdate(delta) up to 10500 MHz and down to 7500 MHz
				float sensitivity = GetField<float>(freqHandle, "Sensitivity");
				Assert.Greater(sensitivity, 0f, $"{sceneName}: FreqHandler Sensitivity must be > 0.");
				float stepDelta = (1f / sensitivity) * 0.125f;

				var distinctUpFreqs = new HashSet<int>();
				float prevFreq = initialOnFreq;
				for (int step = 0; step < 10; step++)
				{
					InvokeMethod(freqHandle, "CustomUpdate", new Vector2(stepDelta, stepDelta));
					yield return null;
					yield return null;

					Assert.IsTrue(float.TryParse(textFrequency.text.Trim(), out float fUp),
						$"{sceneName}: _textFrequency '{textFrequency.text}' unparseable during upward drag.");
					Assert.GreaterOrEqual(fUp, prevFreq - 0.1f, $"{sceneName}: Upward drag must not decrease frequency.");
					Assert.GreaterOrEqual(fUp, 7500f);
					Assert.LessOrEqual(fUp, 10500f);
					Assert.AreEqual(fUp, GetProperty<float>(receiver, "Frequency"), 0.5f);
					distinctUpFreqs.Add(Mathf.RoundToInt(fUp));
					prevFreq = fUp;
				}

				Assert.GreaterOrEqual(distinctUpFreqs.Count, 3, $"{sceneName}: Dragging FreqHandler up must sweep smoothly through multiple frequencies.");
				Assert.AreEqual(10500f, prevFreq, 15f, $"{sceneName}: Dragging FreqHandler to top must reach 10500 MHz.");

				var distinctDownFreqs = new HashSet<int>();
				for (int step = 0; step < 10; step++)
				{
					InvokeMethod(freqHandle, "CustomUpdate", new Vector2(-stepDelta, -stepDelta));
					yield return null;
					yield return null;

					Assert.IsTrue(float.TryParse(textFrequency.text.Trim(), out float fDown),
						$"{sceneName}: _textFrequency '{textFrequency.text}' unparseable during downward drag.");
					Assert.LessOrEqual(fDown, prevFreq + 0.1f, $"{sceneName}: Downward drag must not increase frequency.");
					Assert.GreaterOrEqual(fDown, 7500f);
					Assert.LessOrEqual(fDown, 10500f);
					Assert.AreEqual(fDown, GetProperty<float>(receiver, "Frequency"), 0.5f);
					distinctDownFreqs.Add(Mathf.RoundToInt(fDown));
					prevFreq = fDown;
				}

				Assert.GreaterOrEqual(distinctDownFreqs.Count, 5, $"{sceneName}: Dragging FreqHandler down must sweep smoothly across 10500..7500 MHz.");
				Assert.AreEqual(7500f, prevFreq, 15f, $"{sceneName}: Dragging FreqHandler to bottom must reach 7500 MHz.");

				// 4. Click PowerToggle again -> turns Generator OFF, disables _EMISSION, clears _EmissionColor, resets readout to 0
				InvokeMethod(powerToggle, "CustomUpdate", Vector2.zero);
				yield return null;
				yield return null;

				Assert.IsFalse(GetField<bool>(generator, "_isEnable"), $"{sceneName}: Second PowerToggle click must disable Generator.");
				lampMat = powerLamp.material;
				Assert.IsFalse(lampMat.IsKeywordEnabled("_EMISSION"), $"{sceneName}: Power lamp _EMISSION must turn OFF.");
				if (lampMat.HasProperty(emissionColorId))
				{
					Assert.AreEqual(Color.black, lampMat.GetColor(emissionColorId), $"{sceneName}: Power lamp _EmissionColor must return to black when OFF.");
				}

				Assert.AreEqual(MaterialGlobalIlluminationFlags.EmissiveIsBlack, lampMat.globalIlluminationFlags);
				Assert.AreEqual("0", textFrequency.text.Trim(), $"{sceneName}: Frequency readout must return to 0 when Generator turns OFF.");
				Assert.AreEqual(0f, GetProperty<float>(receiver, "Frequency"), 1e-4f);
			}

			AssertNoCapturedErrors("P9_AllFourLabs_PowerToggleEmission_And_FreqHandlerDragUpdate");
		}

		[UnityTest]
		public IEnumerator P9_RotateAndInfiniteRotate_WorkIdenticallyUnder90And180RotatedParents()
		{
			Quaternion[] parentRotations =
			{
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(0f, 180f, 0f),
				Quaternion.Euler(15f, 90f, -10f)
			};

			// 1. Lab3: RotateInteractable (Generator.FreqHandler) + InfiniteRotateInteractable (ReceivingAntenna._rotatePart)
			yield return LoadSceneAndTick("Lab3", 5);

			Component generatorComp = (Component)FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");
			Component antennaComp = (Component)FindSingleRuntimeObject("WaveProject.Station.ReceivingAntenna");

			object freqHandle = GetField<object>(generatorComp, "_frequencyHandle");
			object powerToggle = GetField<object>(generatorComp, "_powerToggle");
			object hornRotate = GetField<object>(antennaComp, "_rotatePart");
			float freqSens = GetField<float>(freqHandle, "Sensitivity");

			InvokeMethod(powerToggle, "CustomUpdate", Vector2.zero);
			yield return null;

			foreach (Quaternion parentRot in parentRotations)
			{
				generatorComp.transform.rotation = parentRot;
				antennaComp.transform.rotation = parentRot;

				// RotateInteractable: SetDefaultValue + CustomUpdate drag under rotated parent
				InvokeMethod(freqHandle, "SetDefaultValue", 8500f, 7500f, 10500f);
				yield return null;
				Assert.AreEqual(8500f, (float)InvokeMethod(freqHandle, "GetValue"), 5f,
					$"Lab3 FreqHandler.GetValue broke under parent rotation {parentRot.eulerAngles}.");
				Assert.AreEqual(8500f, GetProperty<float>(receiver, "Frequency"), 15f,
					$"Lab3 Receiver.Frequency broke under parent rotation {parentRot.eulerAngles}.");

				float halfRangeDelta = (1f / freqSens) * 0.25f; // +750 MHz -> ~9250 MHz
				InvokeMethod(freqHandle, "CustomUpdate", new Vector2(halfRangeDelta, halfRangeDelta));
				yield return null;
				Assert.AreEqual(9250f, (float)InvokeMethod(freqHandle, "GetValue"), 10f,
					$"Lab3 FreqHandler.CustomUpdate broke under parent rotation {parentRot.eulerAngles}.");

				// InfiniteRotateInteractable: SetDefaultRotation + CustomUpdate drag under rotated parent
				foreach (float deg in new[] { 0f, 45f, 90f, 180f, 270f, 330f })
				{
					InvokeMethod(hornRotate, "SetDefaultRotation", deg);
					float reported = (float)InvokeMethod(antennaComp, "GetRotation");
					Assert.AreEqual(deg, reported, 0.25f,
						$"Lab3 ReceivingAntenna.GetRotation broke at {deg} deg under parent rotation {parentRot.eulerAngles}.");
				}

				InvokeMethod(hornRotate, "SetDefaultRotation", 350f);
				InvokeMethod(hornRotate, "CustomUpdate", new Vector2(25f, 25f));
				float wrappedAngle = (float)InvokeMethod(antennaComp, "GetRotation");
				Assert.AreEqual(15f, wrappedAngle, 0.5f,
					$"Lab3 InfiniteRotateInteractable wrap-around broke under parent rotation {parentRot.eulerAngles}.");
			}

			// 2. Lab4: InfiniteRotateInteractable (PowerUnit._rotatableAntenna) + StateRotateInteractable (Receiver.MultiplierHandle)
			yield return LoadSceneAndTick("Lab4", 5);

			Component powerUnitComp = (Component)FindSingleRuntimeObject("WaveProject.PowerUnit");
			Component receiverComp = (Component)FindSingleRuntimeObject("WaveProject.Station.Receiver");
			object lab4Antenna = GetField<object>(powerUnitComp, "_rotatableAntenna");
			object multHandle = GetField<object>(receiverComp, "_scaleMultiplierHandle");

			foreach (Quaternion parentRot in parentRotations)
			{
				powerUnitComp.transform.rotation = parentRot;
				receiverComp.transform.rotation = parentRot;

				foreach (float deg in new[] { 0f, 90f, 180f, 270f })
				{
					InvokeMethod(lab4Antenna, "SetDefaultRotation", deg);
					float reported = (float)InvokeMethod(powerUnitComp, "GetRotation");
					Assert.AreEqual(deg, reported, 0.25f,
						$"Lab4 PowerUnit.GetRotation broke at {deg} deg under parent rotation {parentRot.eulerAngles}.");
				}

				foreach (float multValue in new[] { 1f, 10f, 100f })
				{
					InvokeMethod(multHandle, "SetDefaultValue", multValue);
					Assert.AreEqual(multValue, (float)InvokeMethod(multHandle, "GetValue"), 1e-4f,
						$"Lab4 MultiplierHandle broke for x{multValue} under parent rotation {parentRot.eulerAngles}.");
				}
			}

			AssertNoCapturedErrors("P9_RotateAndInfiniteRotate_WorkIdenticallyUnder90And180RotatedParents");
		}

		[UnityTest]
		public IEnumerator P8_Lab4_MultiplierStartsAtX1_And80DbDropsSignalNearZeroAcrossAllModes()
		{
			yield return LoadSceneAndTick("Lab4", 5);

			object powerUnit = FindSingleRuntimeObject("WaveProject.PowerUnit");
			object calculator = FindSingleRuntimeObject("WaveProject.Lab4Calculation");
			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");

			// 1. Verify A3 / P8 default MultiplierHandle state IMMEDIATELY on scene start (before touching controls)
			Component multiplierComp = GetField<Component>(receiver, "_scaleMultiplierHandle");
			Assert.IsNotNull(multiplierComp, "Lab4 Receiver._scaleMultiplierHandle must be assigned.");
			int initialState = GetField<int>(multiplierComp, "currentState");
			float initialMultiplier = (float)InvokeMethod(multiplierComp, "GetValue");
			Vector3 multAxis = GetProperty<Vector3>(multiplierComp, "ExitAxis");
			float initialAngleDeg = (float)InvokeStatic(
				"WaveProject.Utility.Utils",
				"GetSignedAngleAroundAxis",
				multiplierComp.transform.localRotation,
				multAxis);

			Assert.AreEqual(0, initialState, "Lab4 MultiplierHandle must start at state index 0 (x1), NOT index 1 (x10).");
			Assert.AreEqual(1f, initialMultiplier, 1e-4f, "Lab4 MultiplierHandle initial value must be x1 (1.0).");
			Assert.AreEqual(-72f, initialAngleDeg, 0.5f, "Lab4 MultiplierHandle initial local rotation must align with X1 (-72 deg) on panel.");

			// 2. Enable Generator, Receiver (max gain n_p = 2.0 worst-case), PowerUnit (I = 0.5 A), align horn to peak (theta == beta)
			object freqHandle = GetField<object>(generator, "_frequencyHandle");
			object dbHandle = GetField<object>(generator, "_DBWeakeningHandle");
			object scaleHandle = GetField<object>(receiver, "_scaleFactorHandle");
			object powerHandle = GetField<object>(powerUnit, "_powerHandle");
			object antennaHandle = GetField<object>(powerUnit, "_rotatableAntenna");

			InvokeMethod(freqHandle, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(scaleHandle, "SetDefaultValue", 2f, 0f, 2f);
			InvokeMethod(powerHandle, "SetDefaultValue", 0.5f, 0f, 1f);

			InvokeMethod(generator, "ToggleEnabling", true);
			InvokeMethod(receiver, "TogglePower", true);
			InvokeMethod(receiver, "ToggleZeroSetter", false);
			InvokeMethod(powerUnit, "ToggleEnabling", true);
			yield return null;
			yield return null;

			float betaPeak = (float)InvokeMethod(powerUnit, "GetPolarizationAngle");
			InvokeMethod(antennaHandle, "SetDefaultRotation", betaPeak);
			yield return null;

			float actualGain = GetField<float>(receiver, "_defaultScaleFactor");
			float actualZeroOffset = GetField<float>(receiver, "_zeroOffset");
			float gammaDb = GetProperty<float>(calculator, "FerriteAttenuationDiffDb");
			Assert.AreEqual(2f, actualGain, 0.05f, "Expected max receiver gain n_p = 2.0 for worst-case P8 check.");
			Assert.GreaterOrEqual(actualZeroOffset, 4f);
			Assert.LessOrEqual(actualZeroOffset, 15f);

			// 3. Exhaustive matrix: Forward & Reversed x {x1, x10, x100} x {20, 40, 60, 80 dB}
			float[] dbSteps = { 20f, 40f, 60f, 80f };
			float[] multipliers = { 1f, 10f, 100f };

			foreach (bool reversed in new[] { false, true })
			{
				SetField(calculator, "reversed", reversed);

				foreach (float nx in multipliers)
				{
					InvokeMethod(multiplierComp, "SetDefaultValue", nx);
					Assert.AreEqual(nx, (float)InvokeMethod(multiplierComp, "GetValue"), 1e-4f);

					float prevSignal = float.PositiveInfinity;
					foreach (float db in dbSteps)
					{
						InvokeMethod(dbHandle, "SetDefaultValue", db, 20f, 80f);
						yield return null;
						yield return null;

						float actualDb = GetProperty<float>(receiver, "PowerFactor");
						Assert.AreEqual(db, actualDb, 1.0f, $"Generator dB mismatch at target {db} dB.");

						float thetaDeg = (float)InvokeMethod(powerUnit, "GetRotation");
						double expectedSq = (double)InvokeStatic(
							"WaveProject.PhysicsModels.Lab4Math",
							"CalculateSignalSquared",
							(double)actualDb, (double)thetaDeg, (double)betaPeak, (double)gammaDb, reversed);
						float expectedSignal = (float)(expectedSq * (actualGain / nx) * 100.0);
						float actualSignal = GetField<float>(receiver, "_result");

						Assert.IsFalse(float.IsNaN(actualSignal) || float.IsInfinity(actualSignal),
							$"Lab4 _result invalid at reversed={reversed}, nx={nx}, db={db}.");
						Assert.AreEqual(expectedSignal, actualSignal, Mathf.Max(0.25f, expectedSignal * 0.02f),
							$"Lab4 _result mismatch at reversed={reversed}, nx={nx}, db={db} (gamma={gammaDb:F2} dB).");
						Assert.LessOrEqual(actualSignal, prevSignal + 1e-3f,
							$"Lab4 signal must decrease monotonically with dB at reversed={reversed}, nx={nx}, db={db}.");
						prevSignal = actualSignal;

						if (Mathf.Approximately(db, 80f))
						{
							// P8 core guarantee: at 80 dB (U_g = 0.01, U_g^2 = 1e-4), signal drops near 0 and NEVER pegs at 100
							float maxAllowedSignal = reversed ? (2.1f / nx) : (0.05f / nx);
							Assert.LessOrEqual(actualSignal, maxAllowedSignal,
								$"P8 FAILURE: At 80 dB (reversed={reversed}, nx={nx}, n_p={actualGain:F2}), signal _result={actualSignal:F4} exceeded {maxAllowedSignal:F4}.");
							Assert.Less(actualSignal + actualZeroOffset, 20f,
								$"P8 FAILURE: Total meter reading at 80 dB ({actualSignal + actualZeroOffset:F2}) must never peg near 100.");
						}
					}
				}
			}

			AssertNoCapturedErrors("P8_Lab4_MultiplierStartsAtX1_And80DbDropsSignalNearZeroAcrossAllModes");
		}

		#endregion

		#region 9. T6.4 — Lab4 Stand Rebuild (P6 Rear Cables, P7 Swapped Horns & Waveguide Sections) + P1b Receiver Scale

		[UnityTest]
		public IEnumerator P6_P7_Lab4_SwappedHorns_WaveguideSectionSwap_RearCables_RotationAndPhysics()
		{
			yield return LoadSceneAndTick("Lab4", 5);

			Camera cam = Camera.main;
			Assert.IsNotNull(cam, "Lab4: Camera.main is null.");

			Component powerUnit = (Component)FindSingleRuntimeObject("WaveProject.PowerUnit");
			object calculator = FindSingleRuntimeObject("WaveProject.Lab4Calculation");
			object generator = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object receiver = FindSingleRuntimeObject("WaveProject.Station.Receiver");
			Component cableRouter = (Component)FindSingleRuntimeObject("WaveProject.Lab4CableRouter");
			Component changeWiresUi = GetField<Component>(powerUnit, "_changeWireUiView");
			Assert.IsNotNull(changeWiresUi);

			// 1. P7 Layout: rotatable pyramidal horn is on the LEFT of static conical ferrite horn in Camera.main viewport
			Component rotatableAntenna = GetField<Component>(powerUnit, "_rotatableAntenna");
			Assert.IsNotNull(rotatableAntenna, "Lab4: _rotatableAntenna is null.");

			GameObject trumpetGo = GameObject.Find("[GAME]/Station/Elecrtowave trumpet");
			Assert.IsNotNull(trumpetGo, "Lab4: Elecrtowave trumpet not found.");
			Transform conicalHorn = trumpetGo.transform.Find("Circle.002");
			Assert.IsNotNull(conicalHorn, "Lab4: Conical horn mesh Circle.002 not found.");

			Vector3 leftHornWorld = rotatableAntenna.transform.position;
			Vector3 rightHornWorld = conicalHorn.GetComponent<MeshRenderer>().bounds.center;
			Vector3 leftVp = cam.WorldToViewportPoint(leftHornWorld);
			Vector3 rightVp = cam.WorldToViewportPoint(rightHornWorld);

			Assert.Greater(leftVp.z, 0f, "Left rotatable horn must be in front of Camera.main.");
			Assert.Greater(rightVp.z, 0f, "Right static conical horn must be in front of Camera.main.");
			Assert.Less(leftVp.x, rightVp.x,
				$"P7 FAILURE: Rotatable horn (vp.x={leftVp.x:F3}) must be to the LEFT of static conical horn (vp.x={rightVp.x:F3}).");

			// Verify RotateChecker DEG display sits near left horn and faces the camera
			TMP_Text rotText = GetField<TMP_Text>(powerUnit, "_rotationText");
			Assert.IsNotNull(rotText, "Lab4: PowerUnit._rotationText must be assigned.");
			Vector3 checkerVp = cam.WorldToViewportPoint(rotText.transform.position);
			Assert.Less(checkerVp.x, 0.5f, $"P7: RotateChecker display (vp.x={checkerVp.x:F3}) must sit on the left half of screen with the rotatable horn.");

			// 2. P6 Cable non-occlusion check in Forward mode
			AssertLab4CablesDoNotOccludePowerUnit(cam, powerUnit, cableRouter, "Forward");

			// 3. Verify initial Forward section docking & ChangeWiresUIView text
			Transform genSection = GetProperty<Transform>(powerUnit, "GeneratorWaveguideSection");
			Transform recSection = GetProperty<Transform>(powerUnit, "ReceiverWaveguideSection");
			Transform leftMount = GetProperty<Transform>(powerUnit, "LeftMountPoint");
			Transform rightMount = GetProperty<Transform>(powerUnit, "RightMountPoint");
			Assert.IsNotNull(genSection, "Lab4: GeneratorWaveguideSection must be assigned.");
			Assert.IsNotNull(recSection, "Lab4: ReceiverWaveguideSection must be assigned.");
			Assert.IsNotNull(leftMount, "Lab4: LeftMountPoint must be assigned.");
			Assert.IsNotNull(rightMount, "Lab4: RightMountPoint must be assigned.");

			Assert.IsFalse(GetField<bool>(calculator, "reversed"));
			Assert.Less(Vector3.Distance(genSection.position, leftMount.position), 0.02f, "Forward: Generator section must be docked on LeftMountPoint.");
			Assert.Less(Vector3.Distance(recSection.position, rightMount.position), 0.02f, "Forward: Receiver section must be docked on RightMountPoint.");

			// Enable devices for physics ratio check
			object freqHandle = GetField<object>(generator, "_frequencyHandle");
			object dbHandle = GetField<object>(generator, "_DBWeakeningHandle");
			object scaleHandle = GetField<object>(receiver, "_scaleFactorHandle");
			object multHandle = GetField<object>(receiver, "_scaleMultiplierHandle");
			object powerHandle = GetField<object>(powerUnit, "_powerHandle");

			InvokeMethod(freqHandle, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(dbHandle, "SetDefaultValue", 60f, 20f, 80f);
			InvokeMethod(scaleHandle, "SetDefaultValue", 1f, 0f, 2f);
			InvokeMethod(multHandle, "SetDefaultValue", 1f);
			InvokeMethod(powerHandle, "SetDefaultValue", 0.5f, 0f, 1f);
			InvokeMethod(generator, "ToggleEnabling", true);
			InvokeMethod(receiver, "TogglePower", true);
			InvokeMethod(receiver, "ToggleZeroSetter", false);
			InvokeMethod(powerUnit, "ToggleEnabling", true);
			yield return null;
			yield return null;

			float beta = (float)InvokeMethod(powerUnit, "GetPolarizationAngle");
			InvokeMethod(rotatableAntenna, "SetDefaultRotation", beta + 15f);
			yield return null;
			yield return null;
			float forwardCalc = (float)InvokeMethod(calculator, "CalculateValue", 60f, 9000f);
			Assert.Greater(forwardCalc, 0f);

			// 4. P7 Waveguide section swap: Forward -> Reversed
			InvokeMethod(powerUnit, "OpenChangeWiresMenu");
			TMP_Text modalTitle = GetProperty<TMP_Text>(changeWiresUi, "TitleText");
			Assert.IsNotNull(modalTitle, "ChangeWiresUIView._titleText must be bound.");
			StringAssert.Contains("Прямое включение", modalTitle.text);

			InvokeMethod(powerUnit, "ChangeWires");
			Assert.IsTrue(GetField<bool>(calculator, "reversed"), "ChangeWires must set calculator.reversed = true.");

			// Check P6 non-occlusion mid-animation too
			float animStart = Time.time;
			bool checkedMidFlight = false;
			while (GetProperty<bool>(powerUnit, "IsInProcess") && Time.time - animStart < 6f)
			{
				if (!checkedMidFlight && Time.time - animStart > 0.75f)
				{
					AssertLab4CablesDoNotOccludePowerUnit(cam, powerUnit, cableRouter, "MidSwap_ForwardToReversed");
					checkedMidFlight = true;
				}
				yield return null;
			}

			Assert.IsFalse(GetProperty<bool>(powerUnit, "IsInProcess"), "Waveguide swap animation should finish within timeout.");
			yield return null;

			// Verify both waveguide sections actually exchanged mounts
			Assert.Less(Vector3.Distance(genSection.position, rightMount.position), 0.02f, "Reversed: Generator section must dock onto RightMountPoint.");
			Assert.Less(Vector3.Distance(recSection.position, leftMount.position), 0.02f, "Reversed: Receiver section must dock onto LeftMountPoint.");
			Assert.AreSame(rightMount, genSection.parent, "Reversed: Generator section must be parented to RightMountPoint.");
			Assert.AreSame(leftMount, recSection.parent, "Reversed: Receiver section must be parented to LeftMountPoint.");
			AssertLab4CablesDoNotOccludePowerUnit(cam, powerUnit, cableRouter, "Reversed");

			// Verify physics ratio reversed / forward == 10^(gamma/10)
			float reversedCalc = (float)InvokeMethod(calculator, "CalculateValue", 60f, 9000f);
			float gammaDb = GetProperty<float>(calculator, "FerriteAttenuationDiffDb");
			double expectedRatio = Math.Pow(10.0, gammaDb / 10.0);
			Assert.AreEqual(expectedRatio, reversedCalc / forwardCalc, expectedRatio * 1e-3,
				$"Lab4 reversed/forward ratio must remain 10^(gamma/10) after stand rebuild (gamma={gammaDb:F2} dB).");

			// 5. Left horn rotation 0 / 90 / 180 / 270 deg updates GetRotation(), _rotationText, docked section stays flush, and P6 holds
			foreach (float deg in new[] { 0f, 90f, 180f, 270f })
			{
				InvokeMethod(rotatableAntenna, "SetDefaultRotation", deg);
				yield return null;
				yield return null;

				float reportedDeg = (float)InvokeMethod(powerUnit, "GetRotation");
				Assert.AreEqual(deg, reportedDeg, 0.25f, $"Left horn GetRotation mismatch at {deg} deg.");
				Assert.AreEqual($"{Mathf.RoundToInt(deg)}", rotText.text, $"RotateChecker _rotationText mismatch at {deg} deg.");
				Assert.Less(Vector3.Distance(recSection.position, leftMount.position), 0.01f,
					$"Docked waveguide section drifted off LeftMountPoint at {deg} deg.");
				AssertLab4CablesDoNotOccludePowerUnit(cam, powerUnit, cableRouter, $"Reversed_Horn_{deg}deg");
			}

			// 6. Swap back Reversed -> Forward
			InvokeMethod(powerUnit, "OpenChangeWiresMenu");
			StringAssert.Contains("Обратное включение", modalTitle.text);
			InvokeMethod(powerUnit, "ChangeWires");
			Assert.IsFalse(GetField<bool>(calculator, "reversed"), "Second ChangeWires must restore calculator.reversed = false.");

			animStart = Time.time;
			while (GetProperty<bool>(powerUnit, "IsInProcess") && Time.time - animStart < 6f)
			{
				yield return null;
			}

			Assert.IsFalse(GetProperty<bool>(powerUnit, "IsInProcess"), "Second waveguide swap animation should finish within timeout.");
			yield return null;

			Assert.Less(Vector3.Distance(genSection.position, leftMount.position), 0.02f, "Restored Forward: Generator section must return to LeftMountPoint.");
			Assert.Less(Vector3.Distance(recSection.position, rightMount.position), 0.02f, "Restored Forward: Receiver section must return to RightMountPoint.");
			AssertLab4CablesDoNotOccludePowerUnit(cam, powerUnit, cableRouter, "RestoredForward");

			AssertNoCapturedErrors("P6_P7_Lab4_SwappedHorns_WaveguideSectionSwap_RearCables_RotationAndPhysics");
		}

		[UnityTest]
		public IEnumerator P1b_AllFourLabs_ReceiverHasCalibratedAnalogScaleWithoutCollider()
		{
			foreach (string sceneName in new[] { "Lab1", "Lab2", "Lab3", "Lab4" })
			{
				yield return LoadSceneAndTick(sceneName, 5);

				Component receiver = (Component)FindSingleRuntimeObject("WaveProject.Station.Receiver");
				Transform scaleQuad = receiver.transform.Find("Model/Receiver/ReceiverScale");
				Assert.IsNotNull(scaleQuad, $"{sceneName}: Receiver/Model/Receiver/ReceiverScale missing (P1b).");
				Assert.IsTrue(scaleQuad.gameObject.activeInHierarchy, $"{sceneName}: ReceiverScale must be active.");
				Assert.IsNull(scaleQuad.GetComponent<Collider>(), $"{sceneName}: ReceiverScale must not have a Collider.");

				MeshRenderer mr = scaleQuad.GetComponent<MeshRenderer>();
				Assert.IsNotNull(mr);
				Assert.IsNotNull(mr.sharedMaterial, $"{sceneName}: ReceiverScale material missing.");
				Assert.IsNotNull(mr.sharedMaterial.GetTexture("_BaseMap"), $"{sceneName}: ReceiverScale _BaseMap texture missing.");
			}

			AssertNoCapturedErrors("P1b_AllFourLabs_ReceiverHasCalibratedAnalogScaleWithoutCollider");
		}

		private static void AssertLab4CablesDoNotOccludePowerUnit(Camera cam, Component powerUnit, Component cableRouter, string context)
		{
			Transform puCube = powerUnit.transform.Find("Model/Cube");
			Transform puAmmeter = powerUnit.transform.Find("Model/Cube.006");
			Transform puDisplay = powerUnit.transform.Find("Model/TextWindow");
			Assert.IsNotNull(puCube);
			Assert.IsNotNull(puAmmeter);
			Assert.IsNotNull(puDisplay);

			float frontPlaneX = puCube.GetComponent<MeshRenderer>().bounds.max.x;
			Rect ammeterRect = ComputeViewportRect(cam, puAmmeter.GetComponent<MeshRenderer>().bounds);
			Rect displayRect = ComputeViewportRect(cam, puDisplay.GetComponent<MeshRenderer>().bounds);

			string[] tubeProps = { "GeneratorTube", "ReceiverTube", "CoilTube" };
			foreach (string propName in tubeProps)
			{
				Component tube = GetProperty<Component>(cableRouter, propName);
				Assert.IsNotNull(tube, $"[{context}] Lab4CableRouter.{propName} is null.");
				Vector3[] positions = GetProperty<Vector3[]>(tube, "Positions");
				bool useWorld = GetProperty<bool>(tube, "UseWorldSpace");
				Assert.IsNotNull(positions, $"[{context}] {propName}.Positions is null.");
				Assert.Greater(positions.Length, 4, $"[{context}] {propName} should have rendered spline segments.");
				MeshFilter tubeMf = tube.GetComponent<MeshFilter>();
				Assert.IsNotNull(tubeMf, $"[{context}] {propName} missing MeshFilter.");
				Assert.IsNotNull(tubeMf.sharedMesh, $"[{context}] {propName} missing rendered Mesh.");
				Assert.Greater(tubeMf.sharedMesh.GetIndexCount(0), 0u, $"[{context}] {propName} rendered Mesh must have non-zero triangles.");

				for (int i = 0; i < positions.Length; i++)
				{
					Vector3 wp = useWorld ? positions[i] : tube.transform.TransformPoint(positions[i]);
					// Only points physically in front of PowerUnit's front panel could ever occlude it
					if (wp.x <= frontPlaneX - 0.02f)
					{
						continue;
					}

					Vector3 vp = cam.WorldToViewportPoint(wp);
					if (vp.z <= 0f)
					{
						continue;
					}

					Vector2 pt2d = new Vector2(vp.x, vp.y);
					Assert.IsFalse(ammeterRect.Contains(pt2d),
						$"P6 FAILURE [{context}]: {propName}[{i}] at world {wp} (vp={pt2d}) occludes PowerUnit ammeter ({ammeterRect}).");
					Assert.IsFalse(displayRect.Contains(pt2d),
						$"P6 FAILURE [{context}]: {propName}[{i}] at world {wp} (vp={pt2d}) occludes PowerUnit digital display ({displayRect}).");
				}
			}
		}

		private static Rect ComputeViewportRect(Camera cam, Bounds b)
		{
			Vector3[] corners =
			{
				new Vector3(b.min.x, b.min.y, b.min.z), new Vector3(b.max.x, b.min.y, b.min.z),
				new Vector3(b.min.x, b.max.y, b.min.z), new Vector3(b.max.x, b.max.y, b.min.z),
				new Vector3(b.min.x, b.min.y, b.max.z), new Vector3(b.max.x, b.min.y, b.max.z),
				new Vector3(b.min.x, b.max.y, b.max.z), new Vector3(b.max.x, b.max.y, b.max.z)
			};

			float minX = float.MaxValue;
			float maxX = float.MinValue;
			float minY = float.MaxValue;
			float maxY = float.MinValue;
			for (int i = 0; i < corners.Length; i++)
			{
				Vector3 vp = cam.WorldToViewportPoint(corners[i]);
				minX = Mathf.Min(minX, vp.x);
				maxX = Mathf.Max(maxX, vp.x);
				minY = Mathf.Min(minY, vp.y);
				maxY = Mathf.Max(maxY, vp.y);
			}

			return Rect.MinMaxRect(minX, minY, maxX, maxY);
		}

		#endregion

		#region 10. T6.5 — AI Playtest Regression Tests (Raycast, UI Blocking, Camera & Student Scenarios)

		[UnityTest]
		public IEnumerator T65_AllFourLabs_RaycastHygiene_ZeroDeadLayer6Colliders_AndAllActiveControlsReachable()
		{
			Type selectableType = GetRuntimeType("WaveProject.Interaction.ISelectable");
			Type outlineType = GetRuntimeType("Outline");
			const int layer6Mask = 1 << 6;

			foreach (string sceneName in new[] { "Lab1", "Lab2", "Lab3", "Lab4" })
			{
				yield return LoadSceneAndTick(sceneName, 8);

				Camera cam = Camera.main;
				Assert.IsNotNull(cam, $"{sceneName}: Camera.main is null.");

				// 1. Verify zero dead layer-6 colliders and every active layer-6 control is reachable by Camera.main raycast
				Collider[] allCols = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				int checkedActiveControls = 0;

				foreach (Collider col in allCols)
				{
					if (col.gameObject.layer != 6)
					{
						continue;
					}

					Component selectable = col.GetComponent(selectableType);
					Assert.IsNotNull(selectable, $"{sceneName}: Dead layer-6 collider '{col.name}' has no ISelectable.");

					if (!col.gameObject.activeInHierarchy || !col.enabled)
					{
						continue;
					}

					checkedActiveControls++;
					Component outline = col.GetComponent(outlineType);
					Assert.IsNotNull(outline, $"{sceneName}: Active layer-6 control '{col.name}' is missing Outline.");

					Bounds b = col.bounds;
					bool hitSelf = false;
					float[] ts = { 0.2f, 0.5f, 0.8f };
					foreach (float tx in ts)
					{
						foreach (float ty in ts)
						{
							foreach (float tz in ts)
							{
								Vector3 pt = new Vector3(
									Mathf.Lerp(b.min.x, b.max.x, tx),
									Mathf.Lerp(b.min.y, b.max.y, ty),
									Mathf.Lerp(b.min.z, b.max.z, tz));
								Vector3 vp = cam.WorldToViewportPoint(pt);
								if (vp.z <= 0f || vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f)
								{
									continue;
								}

								Ray ray = cam.ScreenPointToRay(cam.WorldToScreenPoint(pt));
								if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layer6Mask) && hit.collider == col)
								{
									hitSelf = true;
									break;
								}
							}

							if (hitSelf) break;
						}

						if (hitSelf) break;
					}

					Assert.IsTrue(hitSelf, $"{sceneName}: Active layer-6 control '{col.name}' was never hit by Physics.Raycast from Camera.main.");
				}

				Assert.GreaterOrEqual(checkedActiveControls, 9, $"{sceneName}: Expected at least 9 active clickable controls.");

				// 2. Verify ZeroOffsetHandler is NOT blocked by lamp_zero on layer 6
				Component receiver = (Component)FindSingleRuntimeObject("WaveProject.Station.Receiver");
				Transform lampZero = receiver.transform.Find("Model/Receiver/lamp_zero");
				if (lampZero != null)
				{
					Assert.AreNotEqual(6, lampZero.gameObject.layer, $"{sceneName}: lamp_zero must not be on layer 6.");
				}

				Transform lampPower = receiver.transform.Find("Model/Receiver/lamp_power");
				if (lampPower != null)
				{
					Assert.AreNotEqual(6, lampPower.gameObject.layer, $"{sceneName}: lamp_power must not be on layer 6.");
				}

				// 3. Lab4 specific: unused PowerHandler off layer 6; WireConnector and both waveguide sections hit by raycast
				if (sceneName == "Lab4")
				{
					Component generator = (Component)FindSingleRuntimeObject("WaveProject.Station.Generator");
					Transform unusedPh = generator.transform.Find("Model/Generator/PowerHandler");
					Assert.IsNotNull(unusedPh);
					Assert.AreNotEqual(6, unusedPh.gameObject.layer, "Lab4: Unused PowerHandler must not be on layer 6.");

					Component powerUnit = (Component)FindSingleRuntimeObject("WaveProject.PowerUnit");
					Transform genSec = GetProperty<Transform>(powerUnit, "GeneratorWaveguideSection");
					Transform recSec = GetProperty<Transform>(powerUnit, "ReceiverWaveguideSection");
					Transform wireConn = generator.transform.Find("Model/Generator/WireConnector");
					Assert.IsNotNull(wireConn);

					foreach (Transform target in new[] { wireConn, genSec, recSec })
					{
						Collider col = target.GetComponent<Collider>();
						Assert.IsNotNull(col, $"Lab4: '{target.name}' missing collider.");
						Ray ray = cam.ScreenPointToRay(cam.WorldToScreenPoint(col.bounds.center));
						Assert.IsTrue(
							Physics.Raycast(ray, out RaycastHit hit, 1000f, layer6Mask) && hit.collider == col,
							$"Lab4: Center raycast failed to hit '{target.name}'.");
					}
				}
			}

			AssertNoCapturedErrors("T65_AllFourLabs_RaycastHygiene_ZeroDeadLayer6Colliders_AndAllActiveControlsReachable");
		}

		[UnityTest]
		public IEnumerator T65_AllFourLabs_MenuAndHelpUI_DoubleClick_AnchoredPos_OverlayLock_AndFovChanger()
		{
			foreach (string sceneName in new[] { "Lab1", "Lab2", "Lab3", "Lab4" })
			{
				yield return LoadSceneAndTick(sceneName, 6);

				Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputCtrl));
				object menuView = FindSingleRuntimeObject("WaveProject.UI.MenuUIView", includeInactive: true);
				object helpView = FindSingleRuntimeObject("WaveProject.HelpUIView", includeInactive: true);

				RectTransform menuRt = GetField<RectTransform>(menuView, "_menu");
				Button settingsBtn = GetField<Button>(menuView, "_settingsButton");
				Button settingsHideBtn = GetField<Button>(menuView, "_settingsHideMenu");
				float menuStartX = menuRt.anchoredPosition.x;

				RectTransform helpRt = GetField<RectTransform>(helpView, "_menu");
				Button helpBtn = GetField<Button>(helpView, "_helpButton");
				Button helpHideBtn = GetField<Button>(helpView, "_helpHideMenu");
				float helpStartX = helpRt.anchoredPosition.x;

				// 1. Cached hidden positions match anchoredPosition.x (no 960px localPosition mismatch)
				Assert.AreEqual(menuStartX, GetField<float>(menuView, "_xHidedPosition"), 1f, $"{sceneName}: MenuUIView _xHidedPosition must match anchoredPosition.x.");
				Assert.AreEqual(helpStartX, GetField<float>(helpView, "_xHidedPosition"), 1f, $"{sceneName}: HelpUIView _xHidedPosition must match anchoredPosition.x.");

				// 2. Open MenuUIView + rapid double-click during animation -> blocks 3D input, finishes cleanly
				Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
				settingsBtn.onClick.Invoke();
				yield return null;
				Assert.IsTrue(GetField<bool>(menuView, "_inProcess"), $"{sceneName}: MenuUIView should be animating.");
				Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), $"{sceneName}: Opening MenuUIView must block 3D input.");
				settingsBtn.onClick.Invoke(); // rapid double-click mid-animation must be ignored cleanly
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsFalse(GetField<bool>(menuView, "_inProcess"), $"{sceneName}: MenuUIView _inProcess must clear after animation.");
				Assert.IsTrue(GetField<bool>(menuView, "_opened"));

				// 3. Open HelpUIView while MenuUIView is STILL open (ref-counted overlay lock test)
				helpBtn.onClick.Invoke();
				yield return null;
				helpBtn.onClick.Invoke(); // rapid double-click
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsFalse(GetField<bool>(helpView, "_inProcess"));
				Assert.IsTrue(GetField<bool>(helpView, "_opened"));
				Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

				// 4. Close ONLY MenuUIView via Settings toggle button -> anchoredPos returns to menuStartX, input & shared backdrop stay active while HelpUIView is open
				settingsBtn.onClick.Invoke();
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsFalse(GetField<bool>(menuView, "_opened"));
				Assert.IsFalse(GetField<bool>(menuView, "_inProcess"));
				Assert.AreEqual(menuStartX, menuRt.anchoredPosition.x, 1f, $"{sceneName}: MenuUIView did not return to initial anchoredPosition.x.");
				Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), $"{sceneName}: Input must remain blocked while HelpUIView is still open.");
				Assert.IsTrue(helpHideBtn.gameObject.activeSelf, $"{sceneName}: Shared backdrop button must stay active while HelpUIView is still open.");

				// 5. Close HelpUIView via backdrop button -> anchoredPos returns to helpStartX, backdrop hides, input cleanly unblocks
				helpHideBtn.onClick.Invoke();
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsFalse(GetField<bool>(helpView, "_opened"));
				Assert.IsFalse(GetField<bool>(helpView, "_inProcess"));
				Assert.AreEqual(helpStartX, helpRt.anchoredPosition.x, 1f, $"{sceneName}: HelpUIView did not return to initial anchoredPosition.x.");
				Assert.IsFalse(helpHideBtn.gameObject.activeSelf, $"{sceneName}: Shared backdrop must hide once all overlays are closed.");
				Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), $"{sceneName}: Input must unblock once all UI panels close.");

				// 6. Verify FovChanger smoothly converges to new target and back (WaitUntil fix)
				object fovChanger = FindSingleRuntimeObject("WaveProject.UserInput.FovChanger");
				object vcam = GetField<object>(fovChanger, "_camera");
				SetField(fovChanger, "_fovTarget", 35f);
				float waitStart = Time.realtimeSinceStartup;
				while (Time.realtimeSinceStartup - waitStart < 1.5f)
				{
					object lens = FindField(vcam.GetType(), "m_Lens").GetValue(vcam);
					float fov = (float)lens.GetType().GetField("FieldOfView").GetValue(lens);
					if (Mathf.Abs(fov - 35f) < 0.5f) break;
					yield return null;
				}
				object lensZoomed = FindField(vcam.GetType(), "m_Lens").GetValue(vcam);
				float zoomedFov = (float)lensZoomed.GetType().GetField("FieldOfView").GetValue(lensZoomed);
				Assert.AreEqual(35f, zoomedFov, 1f, $"{sceneName}: FovChanger must converge to 35 deg.");

				SetField(fovChanger, "_fovTarget", 60f);
				waitStart = Time.realtimeSinceStartup;
				while (Time.realtimeSinceStartup - waitStart < 1.5f)
				{
					object lens = FindField(vcam.GetType(), "m_Lens").GetValue(vcam);
					float fov = (float)lens.GetType().GetField("FieldOfView").GetValue(lens);
					if (Mathf.Abs(fov - 60f) < 0.5f) break;
					yield return null;
				}
				object lensRestored = FindField(vcam.GetType(), "m_Lens").GetValue(vcam);
				float restoredFov = (float)lensRestored.GetType().GetField("FieldOfView").GetValue(lensRestored);
				Assert.AreEqual(60f, restoredFov, 1f, $"{sceneName}: FovChanger must restore cleanly to 60 deg.");
			}

			AssertNoCapturedErrors("T65_AllFourLabs_MenuAndHelpUI_DoubleClick_AnchoredPos_OverlayLock_AndFovChanger");
		}

		[UnityTest]
		public IEnumerator T65_Lab1_StudentFlow_InsertRemoveUI_ZeroJumpZeroDrift_AndLongitudinalMinima()
		{
			yield return LoadSceneAndTick("Lab1", 6);

			Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputCtrl));
			object gen = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object rec = FindSingleRuntimeObject("WaveProject.Station.Receiver");
			object station = FindSingleRuntimeObject("WaveProject.CarriageStation");
			object insertCtrl = FindSingleRuntimeObject("WaveProject.InsertableWaveguidesController");

			object insertUi = GetField<object>(insertCtrl, "_insertUiView");
			object removeUi = GetField<object>(insertCtrl, "_removeInsertUIView");
			object selectBtn = GetField<object>(insertCtrl, "_selectWaveguidesButton");
			GameObject movingBody = GetField<GameObject>(insertCtrl, "_movingBody");
			TMP_Dropdown dropdown = GetField<TMP_Dropdown>(insertUi, "_insertTypeDropdown");
			Button longBtn = GetField<Button>(insertUi, "_longButton");
			Button crossBtn = GetField<Button>(insertUi, "_crossButton");
			Button backBtn = GetField<Button>(insertUi, "_backButton");
			Button removeBtn = GetField<Button>(removeUi, "_button");
			Component longCarriage = GetField<Component>(station, "_longCarriage");
			Component piston = GetField<Component>(station, "_piston");

			Quaternion initRot = movingBody.transform.rotation;
			Vector3 initPos = movingBody.transform.position;

			// 1. SelectInsert blocks input; Back unblocks input cleanly
			InvokeMethod(selectBtn, "CustomUpdate", Vector2.zero);
			yield return null;
			Assert.IsTrue(((Component)insertUi).gameObject.activeSelf);
			Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), "Lab1 SelectInsert must block 3D input while InsertUIView is open.");
			backBtn.onClick.Invoke();
			yield return null;
			Assert.IsFalse(((Component)insertUi).gameObject.activeSelf);
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), "Lab1 Back must unblock 3D input.");

			// 2. Insert Pin into Longitudinal, move carriage to 0.9, then Remove -> zero teleport jump & zero rotation drift
			InvokeMethod(selectBtn, "CustomUpdate", Vector2.zero);
			dropdown.value = 0;
			longBtn.onClick.Invoke();
			float t0 = Time.realtimeSinceStartup;
			while (GetField<bool>(insertCtrl, "_inProcess") && Time.realtimeSinceStartup - t0 < 3f) yield return null;
			yield return null;
			Assert.IsTrue(GetField<bool>(station, "longInsert"));
			Assert.IsFalse(GetField<bool>(station, "loopInsert"));
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

			// Move carriage far away before removing
			InvokeMethod(longCarriage, "SetDefaultPosition", 0.95f);
			yield return null;
			Vector3 posBeforeRemove = movingBody.transform.position;
			removeBtn.onClick.Invoke();
			yield return null;
			float firstFrameJump = Vector3.Distance(posBeforeRemove, movingBody.transform.position);
			Assert.Less(firstFrameJump, 0.08f, $"Lab1 RemoveInsert teleported probe by {firstFrameJump:F4} m instead of animating from live carriage position.");

			t0 = Time.realtimeSinceStartup;
			while (GetField<bool>(insertCtrl, "_inProcess") && Time.realtimeSinceStartup - t0 < 3f) yield return null;
			yield return null;
			Assert.Less(Vector3.Distance(initPos, movingBody.transform.position), 0.005f, "Lab1 probe must return to exact rest position.");
			Assert.Less(Quaternion.Angle(initRot, movingBody.transform.rotation), 0.1f, "Lab1 probe must return with zero cumulative rotation drift.");
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

			// 3. Insert Loop into Transverse and Remove -> zero drift & clean re-enable of select button
			InvokeMethod(selectBtn, "CustomUpdate", Vector2.zero);
			dropdown.value = 1;
			crossBtn.onClick.Invoke();
			t0 = Time.realtimeSinceStartup;
			while (GetField<bool>(insertCtrl, "_inProcess") && Time.realtimeSinceStartup - t0 < 3f) yield return null;
			yield return null;
			Assert.IsTrue(GetField<bool>(station, "crossInsert"));
			Assert.IsTrue(GetField<bool>(station, "loopInsert"));

			removeBtn.onClick.Invoke();
			t0 = Time.realtimeSinceStartup;
			while (GetField<bool>(insertCtrl, "_inProcess") && Time.realtimeSinceStartup - t0 < 3f) yield return null;
			yield return null;
			Assert.Less(Quaternion.Angle(initRot, movingBody.transform.rotation), 0.1f);
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

			// 4. Measure longitudinal standing-wave minima spacing at 9000 MHz -> matches lambda_g/2 within < 1 mm
			InvokeMethod(GetField<object>(gen, "_frequencyHandle"), "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(GetField<object>(gen, "_powerHandle"), "SetDefaultValue", 70f, 0f, 100f);
			InvokeMethod(GetField<object>(rec, "_scaleFactorHandle"), "SetDefaultValue", 1f, 0f, 2f);
			InvokeMethod(GetField<object>(rec, "_zeroOffsetHandle"), "SetDefaultValue", 0f, 0f, 15f);
			InvokeMethod(gen, "ToggleEnabling", true);
			InvokeMethod(rec, "TogglePower", true);
			InvokeMethod(piston, "SetDefaultPosition", 0f);
			SetField(station, "longInsert", true);
			SetField(station, "crossInsert", false);
			SetField(station, "loopInsert", false);

			var minimaMm = new List<double>();
			double[] vals = new double[173];
			double[] zs = new double[173];
			for (int mm = 0; mm <= 172; mm++)
			{
				InvokeMethod(longCarriage, "SetDefaultPosition", mm / 172f);
				InvokeMethod(station, "Update");
				yield return null;
				zs[mm] = (float)InvokeMethod(station, "GetLongOffset") * 1000.0;
				vals[mm] = GetField<float>(rec, "_result");
			}
			for (int i = 1; i < 172; i++)
			{
				if (vals[i] <= vals[i - 1] && vals[i] <= vals[i + 1] && vals[i] < 5.0)
				{
					minimaMm.Add(zs[i]);
				}
			}

			Assert.GreaterOrEqual(minimaMm.Count, 5);
			double avgDz = (minimaMm[minimaMm.Count - 1] - minimaMm[0]) / (minimaMm.Count - 1);
			double lambdaG = (double)InvokeStaticWithDefaults("WaveProject.PhysicsModels.Lab1Math", "CalculateWaveguideWavelengthFromMHz", 9000.0);
			Assert.AreEqual(lambdaG * 500.0, avgDz, 1.0, "Lab1 measured longitudinal minima spacing must match lambda_g/2 within 1 mm.");

			AssertNoCapturedErrors("T65_Lab1_StudentFlow_InsertRemoveUI_ZeroJumpZeroDrift_AndLongitudinalMinima");
		}

		[UnityTest]
		public IEnumerator T65_Lab2_StudentFlow_BackRestoresConnectorAndReclick_AndSteppedSmoothSwitch()
		{
			yield return LoadSceneAndTick("Lab2", 6);

			Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputCtrl));
			object station = FindSingleRuntimeObject("WaveProject.RotatableStation");
			object calc = FindSingleRuntimeObject("WaveProject.Lab2Calculation");
			Component choiceUi = GetField<Component>(station, "_connectorUiView");
			Component vcam = GetField<Component>(station, "_virtualCamera");
			Component smoothBtn = GetField<Component>(station, "_smoothConnectorButton");
			Component steppedBtn = GetField<Component>(station, "_steppedConnectorButton");
			Button backBtn = GetField<Button>(choiceUi, "_backButton");
			Button steppedUiBtn = GetField<Button>(choiceUi, "_steppedButton");
			Button smoothUiBtn = GetField<Button>(choiceUi, "_smoothButton");
			Transform smoothBase = GetField<Transform>(smoothBtn, "_basePoint");
			Transform smoothLeft = GetField<Transform>(smoothBtn, "_leftPoint");

			// 1. Click smooth connector -> MoveUp -> FinishConnectorRemoving -> click Back
			InvokeMethod(smoothBtn, "CustomUpdate", Vector2.zero);
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;
			Assert.IsTrue(vcam.gameObject.activeSelf);
			Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

			smoothBtn.transform.position = smoothLeft.position;
			InvokeMethod(station, "FinishConnectorRemoving");
			yield return null;
			Assert.IsTrue(choiceUi.gameObject.activeSelf);

			// Click Back -> must return connector to _basePoint, restore _buttonMode=true, disable vcam, unblock input!
			backBtn.onClick.Invoke();
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;

			Assert.IsFalse(choiceUi.gameObject.activeSelf);
			Assert.IsFalse(vcam.gameObject.activeSelf);
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
			Assert.IsTrue(GetField<bool>(smoothBtn, "_buttonMode"), "Lab2 Back must restore _buttonMode=true so user can click connector again.");
			Assert.Less(Vector3.Distance(smoothBtn.transform.position, smoothBase.position), 0.01f,
				"Lab2 Back must dock connector back onto _basePoint instead of leaving it floating.");

			// 2. Re-click connector after Back -> switch to Stepped -> finish inserting -> switch back to Smooth
			InvokeMethod(smoothBtn, "CustomUpdate", Vector2.zero);
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;
			Assert.IsTrue(vcam.gameObject.activeSelf, "Connector must be clickable again after Back.");

			InvokeMethod(station, "FinishConnectorRemoving");
			steppedUiBtn.onClick.Invoke();
			yield return null;
			Assert.IsFalse(GetField<bool>(calc, "_isConnectionSmooth"));
			Assert.IsTrue(steppedBtn.gameObject.activeInHierarchy);

			InvokeMethod(station, "FinishConnectorInserting");
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;
			Assert.IsFalse(vcam.gameObject.activeSelf);
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
			Assert.IsTrue(GetField<bool>(steppedBtn, "_buttonMode"));
			Assert.Less(Vector3.Distance(steppedBtn.transform.position, GetField<Transform>(steppedBtn, "_basePoint").position), 0.01f);

			// Switch back to Smooth
			InvokeMethod(steppedBtn, "CustomUpdate", Vector2.zero);
			DOTween.CompleteAll(withCallbacks: true);
			InvokeMethod(station, "FinishConnectorRemoving");
			smoothUiBtn.onClick.Invoke();
			InvokeMethod(station, "FinishConnectorInserting");
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;
			Assert.IsTrue(GetField<bool>(calc, "_isConnectionSmooth"));
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

			AssertNoCapturedErrors("T65_Lab2_StudentFlow_BackRestoresConnectorAndReclick_AndSteppedSmoothSwitch");
		}

		[UnityTest]
		public IEnumerator T65_Lab3_StudentFlow_TypingNoOverwrite_BackCancelsWait_AndSecondInsertResetsPose()
		{
			yield return LoadSceneAndTick("Lab3", 6);

			Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputCtrl));
			object plateGen = FindSingleRuntimeObject("WaveProject.Station.PlateLogic.PlateGenerator");
			object gen = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object rec = FindSingleRuntimeObject("WaveProject.Station.Receiver");
			object calc = FindSingleRuntimeObject("WaveProject.Lab3Calculation");

			Component plateUi = GetField<Component>(plateGen, "_plateUiView");
			Component removeUi = GetField<Component>(plateGen, "_removePlateUIView");
			Component vcam = GetField<Component>(plateGen, "_virtualCamera");
			object metalBtn = GetField<object>(plateGen, "_selectMetalButton");
			Component metalPlate = GetField<Component>(plateGen, "_metalPlate");
			Button backBtn = GetField<Button>(plateUi, "_backButton");
			Button createBtn = GetField<Button>(plateUi, "_createButton");
			Button removeBtn = GetField<Button>(removeUi, "_button");
			TMP_InputField lenInput = GetField<TMP_InputField>(plateUi, "_lengthText");
			Slider lenSlider = GetField<Slider>(plateUi, "_lengthSlider");
			Slider thkSlider = GetField<Slider>(plateUi, "_thicknessSlider");

			// 1. Click Metal then immediately Back BEFORE 1s delay -> delayed coroutine must be cancelled!
			InvokeMethod(metalBtn, "CustomUpdate", Vector2.zero);
			yield return null;
			Assert.IsTrue(vcam.gameObject.activeSelf);
			Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
			backBtn.onClick.Invoke();
			yield return new WaitForSeconds(1.25f);
			Assert.IsFalse(plateUi.gameObject.activeSelf, "Lab3 Back during delay must cancel pending PlateUiView activation.");
			Assert.IsFalse(vcam.gameObject.activeSelf);
			Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

			// 2. Open Metal UI -> typing "5" must NOT overwrite text to "5.00" during onValueChanged
			InvokeMethod(metalBtn, "CustomUpdate", Vector2.zero);
			yield return new WaitForSeconds(1.15f);
			Assert.IsTrue(plateUi.gameObject.activeSelf);
			lenInput.text = "5";
			yield return null;
			Assert.AreEqual("5", lenInput.text, "Lab3 PlateUiView must not overwrite input text mid-typing.");
			Assert.AreEqual(5f, lenSlider.value, 1e-3f);
			lenInput.text = "50";
			yield return null;
			Assert.AreEqual("50", lenInput.text);
			Assert.AreEqual(50f, lenSlider.value, 1e-3f);

			// 3. Insert Metal plate -> simulate dragging child PlateModel to _correctPoint -> Remove -> Re-insert
			thkSlider.value = 3f;
			yield return null;
			Assert.IsTrue(createBtn.interactable);
			createBtn.onClick.Invoke();
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;

			Component plateModel = GetProperty<Component>(metalPlate, "MovementInteractable");
			Transform correctPt = GetField<Transform>(plateModel, "_correctPoint");
			plateModel.transform.position = correctPt.position;
			InvokeMethod(plateGen, "FinishPlateInserting");
			yield return null;
			Assert.IsTrue(removeUi.gameObject.activeSelf);

			// Remove plate -> must reset child PlateModel localPosition back to zero
			removeBtn.onClick.Invoke();
			yield return null;
			Assert.Less(plateModel.transform.localPosition.magnitude, 1e-3f,
				"Lab3 Plate.Hide must reset child PlateModel localPosition so second insert doesn't skip dragging.");

			// Second Metal insert starts cleanly from default pose (not already at _correctPoint)
			InvokeMethod(metalBtn, "CustomUpdate", Vector2.zero);
			yield return new WaitForSeconds(1.15f);
			createBtn.onClick.Invoke();
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;
			Assert.Greater(Mathf.Abs(plateModel.transform.position.z - correctPt.position.z), 0.1f,
				"Lab3 second plate insertion must start at StartPoint, not already at _correctPoint.");
			InvokeMethod(plateGen, "FinishPlateInserting");
			removeBtn.onClick.Invoke();

			// 4. Extreme values l=200mm, t=5mm, f=7500MHz -> zero NaN
			InvokeMethod(GetField<object>(gen, "_frequencyHandle"), "SetDefaultValue", 7500f, 7500f, 10500f);
			InvokeMethod(gen, "ToggleEnabling", true);
			InvokeMethod(rec, "TogglePower", true);
			Type ptEnum = GetRuntimeType("WaveProject.Station.PlateLogic.Plates.PlateType");
			InvokeMethod(calc, "SetPhaseShiftPlate", Enum.Parse(ptEnum, "Dielectric"), 200f, 5f, 10f);
			yield return null;
			yield return null;
			Assert.IsFalse(float.IsNaN(GetField<float>(rec, "_result")), "Lab3 extreme dielectric at 7500 MHz must not produce NaN.");

			AssertNoCapturedErrors("T65_Lab3_StudentFlow_TypingNoOverwrite_BackCancelsWait_AndSecondInsertResetsPose");
		}

		[UnityTest]
		public IEnumerator T65_Lab4_StudentFlow_TenthDbGammaRecoveryWithin02Db()
		{
			yield return LoadSceneAndTick("Lab4", 6);

			object gen = FindSingleRuntimeObject("WaveProject.Station.Generator");
			object rec = FindSingleRuntimeObject("WaveProject.Station.Receiver");
			object pu = FindSingleRuntimeObject("WaveProject.PowerUnit");
			object calc = FindSingleRuntimeObject("WaveProject.Lab4Calculation");

			object freqH = GetField<object>(gen, "_frequencyHandle");
			object dbH = GetField<object>(gen, "_DBWeakeningHandle");
			object scaleH = GetField<object>(rec, "_scaleFactorHandle");
			object multH = GetField<object>(rec, "_scaleMultiplierHandle");
			object zeroH = GetField<object>(rec, "_zeroOffsetHandle");
			object powH = GetField<object>(pu, "_powerHandle");
			object horn = GetField<object>(pu, "_rotatableAntenna");

			InvokeMethod(freqH, "SetDefaultValue", 9000f, 7500f, 10500f);
			InvokeMethod(dbH, "SetDefaultValue", 45.0f, 20f, 80f);
			InvokeMethod(scaleH, "SetDefaultValue", 1f, 0f, 2f);
			InvokeMethod(multH, "SetDefaultValue", 1f);
			InvokeMethod(powH, "SetDefaultValue", 0.5f, 0f, 1f);
			InvokeMethod(zeroH, "SetDefaultValue", 0f, 0f, 15f);
			InvokeMethod(gen, "ToggleEnabling", true);
			InvokeMethod(rec, "TogglePower", true);
			InvokeMethod(pu, "ToggleEnabling", true);
			yield return null;

			float beta = (float)InvokeMethod(pu, "GetPolarizationAngle");
			InvokeMethod(horn, "SetDefaultRotation", beta);
			yield return null;
			yield return null;

			float uForward = GetField<float>(rec, "_result");
			Assert.Greater(uForward, 10f);

			// Swap waveguide sections to Reversed via real UI button
			InvokeMethod(pu, "OpenChangeWiresMenu");
			Component changeUi = GetField<Component>(pu, "_changeWireUiView");
			Button confirmBtn = GetField<Button>(changeUi, "_confirmChangeButton");
			confirmBtn.onClick.Invoke();
			DOTween.CompleteAll(withCallbacks: true);
			yield return null;
			Assert.IsTrue(GetProperty<bool>(pu, "IsReversed"));

			// Tune attenuation in 0.1 dB steps to match uForward
			float bestDb = 45.0f;
			float bestDiff = float.PositiveInfinity;
			for (float db = 45.0f; db <= 80.0f; db += 0.1f)
			{
				float rounded = Mathf.Round(db * 10f) / 10f;
				InvokeMethod(dbH, "SetDefaultValue", rounded, 20f, 80f);
				yield return null;
				float uRev = GetField<float>(rec, "_result");
				float diff = Mathf.Abs(uRev - uForward);
				if (diff < bestDiff)
				{
					bestDiff = diff;
					bestDb = rounded;
				}
				if (uRev < uForward - 1f) break;
			}

			float measuredGamma = bestDb - 45.0f;
			float trueGamma = GetProperty<float>(calc, "FerriteAttenuationDiffDb");
			Assert.AreEqual(trueGamma, measuredGamma, 0.2f,
				$"Lab4 0.1 dB student recovery of gamma failed: measured={measuredGamma:F1} dB vs true={trueGamma:F2} dB.");

			AssertNoCapturedErrors("T65_Lab4_StudentFlow_TenthDbGammaRecoveryWithin02Db");
		}

		#endregion

		#region 11. T6.6 — UI Redesign, Interactive Equipment Guide, Tooltips & Esc

		[UnityTest]
		public IEnumerator T66_MainMenu_GuideAndSettingsWithShift_OpenCloseAndEscape()
		{
			yield return LoadSceneAndTick("MainMenu", 6);

			Component mainMenu = (Component)FindSingleRuntimeObject("WaveProject.UI.MainMenu");
			Component guideView = (Component)FindSingleRuntimeObject("WaveProject.UI.EquipmentGuideUIView", includeInactive: true);
			Component escHandler = (Component)FindSingleRuntimeObject("WaveProject.UI.LabEscKeyHandler", includeInactive: true);

			Transform homePanel = mainMenu.transform.Find("MainMenu");
			Transform labsPanel = mainMenu.transform.Find("LabSelectMenu");
			Transform settingsPanel = mainMenu.transform.Find("SettingsMenu");
			Assert.IsNotNull(homePanel);
			Assert.IsNotNull(labsPanel);
			Assert.IsNotNull(settingsPanel);

			// 1. Starts on Home screen with EquipmentGuide closed, zero truncated texts
			Assert.IsTrue(homePanel.gameObject.activeSelf);
			Assert.IsFalse(GetProperty<bool>(guideView, "IsOpen"), "MainMenu EquipmentGuideUIView must start closed.");
			AssertNoTruncatedActiveTexts("MainMenu_Home");
			AssertNoManualButtonsOrTexts("MainMenu");

			// 2. Open "Обучение и оборудование" -> browse all 4 categories + all 4 stands -> close with Esc
			Button guideOpenBtn = GetField<Button>(guideView, "_openButton");
			Assert.IsNotNull(guideOpenBtn, "MainMenu GuideButton must be wired to EquipmentGuideUIView._openButton.");
			guideOpenBtn.onClick.Invoke();
			yield return null;

			Assert.IsTrue(GetProperty<bool>(guideView, "IsOpen"), "GuideButton must open EquipmentGuideUIView.");
			Assert.IsFalse(GetProperty<bool>(guideView, "IsTourMode"), "MainMenu opens Reference Guide mode (not Tour).");

			Type catEnum = GetRuntimeType("WaveProject.UI.GuideCategory");
			Type labEnum = GetRuntimeType("WaveProject.UI.LabId");
			foreach (string catName in new[] { "Controls", "Generator", "Receiver", "Stand" })
			{
				InvokeMethod(guideView, "SelectCategory", Enum.Parse(catEnum, catName));
				yield return null;
				AssertNoTruncatedActiveTexts($"MainMenu_Guide_{catName}");
			}

			foreach (string labName in new[] { "Lab1", "Lab2", "Lab3", "Lab4" })
			{
				InvokeMethod(guideView, "SelectStandLab", Enum.Parse(labEnum, labName));
				yield return null;
				AssertNoTruncatedActiveTexts($"MainMenu_Guide_Stand_{labName}");
			}

			AssertNoManualButtonsOrTexts("MainMenu_GuideOpen");
			Assert.IsTrue((bool)InvokeMethod(escHandler, "HandleEscape"), "Esc must close EquipmentGuideUIView in MainMenu.");
			yield return null;
			Assert.IsFalse(GetProperty<bool>(guideView, "IsOpen"), "EquipmentGuideUIView must be closed after Esc.");

			// 3. Open LabSelectMenu -> verify 4 cards & close via Esc
			InvokeMethod(mainMenu, "SetActiveMenu", labsPanel);
			yield return null;
			Assert.IsTrue(labsPanel.gameObject.activeSelf);
			AssertNoTruncatedActiveTexts("MainMenu_Labs");
			Assert.IsTrue((bool)InvokeMethod(escHandler, "HandleEscape"), "Esc must return from LabSelectMenu to Home.");
			yield return null;
			Assert.IsTrue(homePanel.gameObject.activeSelf);

			// 4. Open SettingsMenu -> verify Controls card with Shift & close via Esc
			InvokeMethod(mainMenu, "SetActiveMenu", settingsPanel);
			yield return null;
			Assert.IsTrue(settingsPanel.gameObject.activeSelf);
			bool hasShiftControlDoc = settingsPanel
				.GetComponentsInChildren<TMP_Text>(false)
				.Any(t => !string.IsNullOrEmpty(t.text) && t.text.IndexOf("Shift", StringComparison.OrdinalIgnoreCase) >= 0);
			Assert.IsTrue(hasShiftControlDoc, "MainMenu SettingsMenu must display Controls card mentioning Shift.");
			AssertNoTruncatedActiveTexts("MainMenu_Settings");

			Assert.IsTrue((bool)InvokeMethod(escHandler, "HandleEscape"), "Esc must return from SettingsMenu to Home.");
			yield return null;
			Assert.IsTrue(homePanel.gameObject.activeSelf);

			AssertNoCapturedErrors("T66_MainMenu_GuideAndSettingsWithShift_OpenCloseAndEscape");
		}

		[UnityTest]
		public IEnumerator T66_AllFourLabs_Tour_Guide_Tooltip_Esc_InputLock_ZeroTruncation_AndP2()
		{
			foreach (string sceneName in new[] { "Lab1", "Lab2", "Lab3", "Lab4" })
			{
				yield return LoadSceneAndTick(sceneName, 6);

				Assert.IsTrue(TryGetService("WaveProject.UserInput.InputController", out object inputCtrl), $"{sceneName}: InputController missing.");
				Component guideView = (Component)FindSingleRuntimeObject("WaveProject.UI.EquipmentGuideUIView", includeInactive: true);
				Component tooltipUi = (Component)FindSingleRuntimeObject("WaveProject.UI.ControlTooltipUI", includeInactive: true);
				Component escHandler = (Component)FindSingleRuntimeObject("WaveProject.UI.LabEscKeyHandler", includeInactive: true);
				object helpView = FindSingleRuntimeObject("WaveProject.HelpUIView", includeInactive: true);
				object menuView = FindSingleRuntimeObject("WaveProject.UI.MenuUIView", includeInactive: true);

				// 1. Starts closed without blocking input; tooltip starts hidden
				Assert.IsFalse(GetProperty<bool>(guideView, "IsOpen"), $"{sceneName}: Guide must NOT auto-open on scene start.");
				Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), $"{sceneName}: Input must start unblocked.");
				Assert.IsFalse(GetProperty<bool>(tooltipUi, "IsVisible"), $"{sceneName}: ControlTooltipUI must start hidden.");
				AssertNoTruncatedActiveTexts($"{sceneName}_InitialHUD");

				// 2. Verify ControlTooltipUI resolves real Generator FreqHandler and displays Shift hint
				InvokeMethod(tooltipUi, "ShowPreviewForObject", "FreqHandler", "[GAME]/Station/Generator/Model/Generator/FreqHandler", true);
				yield return null;
				Assert.IsTrue(GetProperty<bool>(tooltipUi, "IsVisible"), $"{sceneName}: Tooltip preview should be visible.");
				StringAssert.Contains("Частота", GetProperty<string>(tooltipUi, "CurrentTitle"));
				StringAssert.Contains("Shift", GetProperty<string>(tooltipUi, "CurrentHint"));
				AssertNoTruncatedActiveTexts($"{sceneName}_Tooltip");
				InvokeMethod(tooltipUi, "HideImmediate");

				// 3. Open Interactive Tour via real GuideButton -> blocks input
				Button openBtn = GetField<Button>(guideView, "_openButton");
				Button nextBtn = GetField<Button>(guideView, "_tourNextButton");
				Button prevBtn = GetField<Button>(guideView, "_tourPrevButton");
				Button switchToGuideBtn = GetField<Button>(guideView, "_tourModeTabGuideButton");
				Assert.IsNotNull(openBtn);
				Assert.IsNotNull(nextBtn);
				Assert.IsNotNull(prevBtn);
				Assert.IsNotNull(switchToGuideBtn);

				openBtn.onClick.Invoke();
				yield return null;
				Assert.IsTrue(GetProperty<bool>(guideView, "IsOpen"), $"{sceneName}: GuideButton must open tour.");
				Assert.IsTrue(GetProperty<bool>(guideView, "IsTourMode"), $"{sceneName}: GuideButton in lab must open Tour mode.");
				Assert.AreEqual(0, GetProperty<int>(guideView, "CurrentStepIndex"));
				Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), $"{sceneName}: Open tour must block 3D input.");

				int stepCount = GetProperty<int>(guideView, "StepCount");
				Assert.GreaterOrEqual(stepCount, 5);

				// Walk Next -> Next -> Prev -> through to last step
				nextBtn.onClick.Invoke();
				yield return null;
				Assert.AreEqual(1, GetProperty<int>(guideView, "CurrentStepIndex"));
				AssertNoTruncatedActiveTexts($"{sceneName}_TourStep2");

				IDictionary savedOutlines = GetField<IDictionary>(guideView, "_savedOutlines");
				Assert.Greater(savedOutlines.Count, 0, $"{sceneName}: Tour step 2 (Generator) must highlight 3D Outline(s).");

				prevBtn.onClick.Invoke();
				yield return null;
				Assert.AreEqual(0, GetProperty<int>(guideView, "CurrentStepIndex"));
				Assert.AreEqual(0, savedOutlines.Count, $"{sceneName}: Tour step 1 (overview) must clear 3D outlines.");

				for (int s = 1; s < stepCount; s++)
				{
					nextBtn.onClick.Invoke();
					yield return null;
					Assert.AreEqual(s, GetProperty<int>(guideView, "CurrentStepIndex"));
					AssertNoTruncatedActiveTexts($"{sceneName}_TourStep_{s + 1}");
				}

				// 4. Switch from Tour to Equipment Reference Guide -> outlines cleared, all 4 categories render cleanly
				switchToGuideBtn.onClick.Invoke();
				yield return null;
				Assert.IsTrue(GetProperty<bool>(guideView, "IsOpen"));
				Assert.IsFalse(GetProperty<bool>(guideView, "IsTourMode"));
				Assert.AreEqual(0, savedOutlines.Count, $"{sceneName}: Switching to Guide must clear 3D outlines.");

				Type catEnum = GetRuntimeType("WaveProject.UI.GuideCategory");
				foreach (string catName in new[] { "Controls", "Generator", "Receiver", "Stand" })
				{
					InvokeMethod(guideView, "SelectCategory", Enum.Parse(catEnum, catName));
					yield return null;
					AssertNoTruncatedActiveTexts($"{sceneName}_Guide_{catName}");
				}

				AssertNoManualButtonsOrTexts($"{sceneName}_GuideOpen");

				// 5. Close Guide via Esc -> unblocks 3D input and leaves 0 saved outlines
				Assert.IsTrue((bool)InvokeMethod(escHandler, "HandleEscape"), $"{sceneName}: Esc must close EquipmentGuideUIView.");
				yield return null;
				Assert.IsFalse(GetProperty<bool>(guideView, "IsOpen"));
				Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"), $"{sceneName}: Closing guide must unblock 3D input.");
				Assert.AreEqual(0, savedOutlines.Count);

				// 6. Esc cleanly closes HelpUIView & MenuUIView and unblocks input
				Button helpBtn = GetField<Button>(helpView, "_helpButton");
				Button settingsBtn = GetField<Button>(menuView, "_settingsButton");
				helpBtn.onClick.Invoke();
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsTrue(GetProperty<bool>(helpView, "IsOpened"));
				Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
				Assert.IsTrue((bool)InvokeMethod(escHandler, "HandleEscape"), $"{sceneName}: Esc must close HelpUIView.");
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsFalse(GetProperty<bool>(helpView, "IsOpened"));
				Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));

				settingsBtn.onClick.Invoke();
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsTrue(GetProperty<bool>(menuView, "IsOpened"));
				Assert.IsTrue(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
				Assert.IsTrue((bool)InvokeMethod(escHandler, "HandleEscape"), $"{sceneName}: Esc must close MenuUIView.");
				DOTween.CompleteAll(withCallbacks: true);
				yield return null;
				Assert.IsFalse(GetProperty<bool>(menuView, "IsOpened"));
				Assert.IsFalse(GetProperty<bool>(inputCtrl, "IsUserInputBlocked"));
			}

			AssertNoCapturedErrors("T66_AllFourLabs_Tour_Guide_Tooltip_Esc_InputLock_ZeroTruncation_AndP2");
		}

		private static void AssertNoTruncatedActiveTexts(string context)
		{
			Canvas.ForceUpdateCanvases();
			foreach (TMP_Text tmp in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
			{
				if (tmp == null || !tmp.isActiveAndEnabled || string.IsNullOrEmpty(tmp.text))
				{
					continue;
				}

				if (tmp.GetComponentInParent<Canvas>() == null)
				{
					continue;
				}

				tmp.ForceMeshUpdate();
				Assert.IsFalse(
					tmp.isTextTruncated,
					$"[{context}] TMP_Text '{tmp.name}' is truncated: '{tmp.text}'.");
			}
		}

		#endregion
	}
}
