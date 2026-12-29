using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using UnityEngine.TestTools;
using WaveProject.Configs;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.Station;
using WaveProject.UI.View;
using WaveProject.UserInput;
using WaveProject.Utility;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class InstrumentsAndUITests
	{
		private static readonly Assembly RuntimeAssembly = typeof(Receiver).Assembly;

		private static readonly Type RotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.RotateInteractable", throwOnError: true);

		private static readonly Type InfiniteRotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InfiniteRotateInteractable", throwOnError: true);

		private static readonly Type SwitcherType =
			RuntimeAssembly.GetType("WaveProject.Interaction.Switcher", throwOnError: true);

		private static readonly Type ToggleType =
			RuntimeAssembly.GetType("WaveProject.Interaction.Toggle", throwOnError: true);

		private static readonly Type UIManagerType =
			RuntimeAssembly.GetType("WaveProject.UI.UIManager", throwOnError: true);

		private static readonly Type UIViewsType =
			RuntimeAssembly.GetType("WaveProject.UI.UIViews", throwOnError: true);

		private readonly List<UnityEngine.Object> _createdObjects = new List<UnityEngine.Object>();

		private class MockCalculator : Calculator
		{
			public int InitCount { get; private set; }

			public float NextValue { get; set; }

			public float LastPowerFactor { get; private set; }

			public float LastFrequency { get; private set; }

			public int CalculateCount { get; private set; }

			public override void Init()
			{
				InitCount++;
			}

			public override float CalculateValue(float powerFactor, float frequency)
			{
				CalculateCount++;
				LastPowerFactor = powerFactor;
				LastFrequency = frequency;
				return NextValue;
			}
		}

		private class TestViewA : AbstractView
		{
			public int InitCount { get; private set; }

			public override void Init()
			{
				InitCount++;
			}
		}

		private class TestPopupB : AbstractPopup
		{
			public int InitCount { get; private set; }

			public override void Init()
			{
				InitCount++;
			}
		}

		private class UnregisteredView : AbstractView
		{
		}

		[SetUp]
		public void SetUp()
		{
			ServiceManager.ClearServices();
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
			ServiceManager.ClearServices();
		}

		#region Reflection & Fixture Helpers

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
			return handle;
		}

		private StateRotateInteractable CreateStateRotateHandle(string name, List<float> states)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			StateRotateInteractable handle = go.AddComponent<StateRotateInteractable>();
			SetField(handle, "<Outline>k__BackingField", outline);
			handle.states = new List<float>(states);
			return handle;
		}

		private Component CreateInfiniteRotateHandle(string name, Vector3 exitAxis, InputAxis inputAxis = InputAxis.Vertical)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component handle = go.AddComponent(InfiniteRotateInteractableType);
			SetField(handle, "<Outline>k__BackingField", outline);
			SetField(handle, "<ExitAxis>k__BackingField", exitAxis);
			SetField(handle, "<InputAxis>k__BackingField", inputAxis);
			return handle;
		}

		private Component CreateToggleOrSwitcher(string name, Type toggleOrSwitcherType)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component toggle = go.AddComponent(toggleOrSwitcherType);
			SetField(toggle, "<Outline>k__BackingField", outline);
			SetField(toggle, "_toggled", new UnityEvent<bool>());
			return toggle;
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

		private TextMeshProUGUI CreateText(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			return go.AddComponent<TextMeshProUGUI>();
		}

		private struct ReceiverRig
		{
			public Receiver Receiver;
			public MockCalculator Calculator;
			public Component ScaleHandle;
			public StateRotateInteractable MultiplierHandle;
			public Component ZeroOffsetHandle;
			public Component ZeroSwitcher;
			public Component PowerSwitcher;
			public MeshRenderer PowerLamp;
			public MeshRenderer ZeroLamp;
			public TextMeshProUGUI DisplayText;
			public Transform Arrow;
		}

		private ReceiverRig CreateReceiverRig(bool withExtraHandles = false, float defaultScaleFactor = 1f, float defaultMultiplierIndex = 1f)
		{
			GameObject root = CreateTrackedGameObject("ReceiverRoot");
			Receiver receiver = root.AddComponent<Receiver>();
			MockCalculator calculator = root.AddComponent<MockCalculator>();

			Component scaleHandle = CreateRotateHandle("ScaleFactorHandle");
			Component zeroHandle = CreateRotateHandle("ZeroOffsetHandle");
			Component zeroSwitcher = CreateToggleOrSwitcher("ZeroSwitcher", SwitcherType);
			Component powerSwitcher = CreateToggleOrSwitcher("PowerSwitcher", SwitcherType);
			MeshRenderer powerLamp = CreateIndicatorRenderer("PowerLamp");
			MeshRenderer zeroLamp = CreateIndicatorRenderer("ZeroLamp");
			TextMeshProUGUI displayText = CreateText("ReceiverText");
			Transform arrow = CreateTrackedGameObject("ReceiverArrow").transform;

			StateRotateInteractable multiplierHandle = null;
			if (withExtraHandles)
			{
				multiplierHandle = CreateStateRotateHandle(
					"MultiplierHandle",
					new List<float> { 1f, 10f, 100f, 1000f, 10000f });
			}

			receiver._defaultScaleFactor = defaultScaleFactor;
			SetField(receiver, "_defaultMultiplierFactor", defaultMultiplierIndex);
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
			SetField(receiver, "calculator", calculator);

			return new ReceiverRig
			{
				Receiver = receiver,
				Calculator = calculator,
				ScaleHandle = scaleHandle,
				MultiplierHandle = multiplierHandle,
				ZeroOffsetHandle = zeroHandle,
				ZeroSwitcher = zeroSwitcher,
				PowerSwitcher = powerSwitcher,
				PowerLamp = powerLamp,
				ZeroLamp = zeroLamp,
				DisplayText = displayText,
				Arrow = arrow
			};
		}

		private struct GeneratorRig
		{
			public Generator Generator;
			public ReceiverRig ReceiverRig;
			public Component FrequencyHandle;
			public TextMeshProUGUI FrequencyText;
			public Component PowerHandle;
			public Component DBWeakeningHandle;
			public TextMeshProUGUI DBWeakeningText;
			public Component PowerToggle;
			public MeshRenderer PowerLamp;
		}

		private GeneratorRig CreateGeneratorRig(bool withExtraHandles = false, float defaultFrequency = 8000f, float defaultPower = 50f)
		{
			ReceiverRig receiverRig = CreateReceiverRig(withExtraHandles);
			RunAllowingEditModeMaterialLog(() => receiverRig.Receiver.Init(withExtraHandles));

			GameObject root = CreateTrackedGameObject("GeneratorRoot");
			Generator generator = root.AddComponent<Generator>();

			Component freqHandle = CreateRotateHandle("FrequencyHandle");
			TextMeshProUGUI freqText = CreateText("FrequencyText");
			Component powerToggle = CreateToggleOrSwitcher("GeneratorPowerToggle", ToggleType);
			MeshRenderer powerLamp = CreateIndicatorRenderer("GeneratorPowerLamp");

			Component powerHandle = withExtraHandles ? null : CreateRotateHandle("PowerHandle");
			Component dbHandle = withExtraHandles ? CreateRotateHandle("DBWeakeningHandle") : null;
			TextMeshProUGUI dbText = withExtraHandles ? CreateText("DBWeakeningText") : null;

			SetField(generator, "_defaultFrequency", defaultFrequency);
			SetField(generator, "_frequencyHandle", freqHandle);
			SetField(generator, "_textFrequency", freqText);
			SetField(generator, "_DBWeakeningHandle", dbHandle);
			SetField(generator, "_textDBWeakening", dbText);
			SetField(generator, "_defaultPower", defaultPower);
			SetField(generator, "_powerToggle", powerToggle);
			SetField(generator, "_powerMeshRenderer", powerLamp);
			SetField(generator, "_powerHandle", powerHandle);
			SetField(generator, "_receiver", receiverRig.Receiver);

			return new GeneratorRig
			{
				Generator = generator,
				ReceiverRig = receiverRig,
				FrequencyHandle = freqHandle,
				FrequencyText = freqText,
				PowerHandle = powerHandle,
				DBWeakeningHandle = dbHandle,
				DBWeakeningText = dbText,
				PowerToggle = powerToggle,
				PowerLamp = powerLamp
			};
		}

		private static void SetRotateHandleValue(Component handle, float value, float min, float max)
		{
			InvokeMethod(handle, "SetDefaultValue", value, min, max);
		}

		private static float GetRotateHandleValue(Component handle)
		{
			return (float)InvokeMethod(handle, "GetValue");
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

		#region Receiver & Generator

		[Test]
		public void Receiver_Init_RandomizesZeroOffsetInMathModelRange()
		{
			ReceiverRig rig = CreateReceiverRig(withExtraHandles: false);

			for (int i = 0; i < 25; i++)
			{
				RunAllowingEditModeMaterialLog(() => rig.Receiver.Init(useExtraHandles: false));

				float zeroOffset = GetField<float>(rig.Receiver, "_zeroOffset");
				float handleVal = GetRotateHandleValue(rig.ZeroOffsetHandle);

				Assert.GreaterOrEqual(zeroOffset, 4f, $"Iteration {i}: zeroOffset below 4 (0.04 * 100)");
				Assert.LessOrEqual(zeroOffset, 15f, $"Iteration {i}: zeroOffset above 15 (0.15 * 100)");
				Assert.AreEqual(zeroOffset, handleVal, 1e-2f, $"Iteration {i}: zeroOffsetHandle did not match initialized _zeroOffset");
			}

			Assert.AreEqual(25, rig.Calculator.InitCount);
			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ZeroLamp);
		}

		[Test]
		public void Receiver_PowerOff_ZeroesOffsetResultAndTarget()
		{
			ReceiverRig rig = CreateReceiverRig(withExtraHandles: false, defaultScaleFactor: 1.5f);
			RunAllowingEditModeMaterialLog(() => rig.Receiver.Init(useExtraHandles: false));

			rig.Calculator.NextValue = 0.5f;
			rig.Receiver.SendPowerFactor(1.2f);
			rig.Receiver.SendFrequency(9000f);

			// Power is off (p_п = 0) after Init
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-5f);
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_result"), 1e-5f);
			Assert.AreEqual(0f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-5f);

			// Even with p_ун = 1 while p_п = 0, target stays 0 and lamp emission stays disabled
			RunAllowingEditModeMaterialLog(() => rig.Receiver.ToggleZeroSetter(true));
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-5f);
			Assert.AreEqual(0f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-5f);

			// Turn power on, get non-zero state, then turn power off WITHOUT calling Update first:
			// AimForResultValue must still target 0 immediately.
			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(true));
			SetRotateHandleValue(rig.ZeroOffsetHandle, 12f, 0f, 15f);
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(12f, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-2f);

			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(false));
			Assert.AreEqual(0f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-5f);

			IEnumerator aim = (IEnumerator)InvokeMethod(rig.Receiver, "AimForResultValue");
			Assert.IsTrue(aim.MoveNext());
			Assert.AreEqual("0", rig.DisplayText.text);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ZeroLamp);
		}

		[Test]
		public void Receiver_PowerToggleOffAndBackOn_RestoresZeroOffsetFromHandle()
		{
			ReceiverRig rig = CreateReceiverRig(withExtraHandles: false, defaultScaleFactor: 1f);
			RunAllowingEditModeMaterialLog(() => rig.Receiver.Init(useExtraHandles: false));

			const float expectedZeroOffset = 9.5f;
			SetRotateHandleValue(rig.ZeroOffsetHandle, expectedZeroOffset, 0f, 15f);
			SetRotateHandleValue(rig.ScaleHandle, 1f, 0f, 2f);
			rig.Calculator.NextValue = 0.25f;
			rig.Receiver.SendPowerFactor(1f);
			rig.Receiver.SendFrequency(8500f);

			// 1. Turn ON -> reads zero offset from handle and computes result
			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(true));
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(expectedZeroOffset, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-2f);
			Assert.AreEqual(25f, GetField<float>(rig.Receiver, "_result"), 1e-2f);
			Assert.AreEqual(34.5f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 2e-2f);

			// 2. Turn OFF -> zeroes runtime _zeroOffset and _result
			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(false));
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-5f);
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_result"), 1e-5f);
			Assert.AreEqual(0f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-5f);

			// 3. Turn BACK ON -> _zeroOffset must recover from _zeroOffsetHandle, NOT stay permanently 0
			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(true));
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(expectedZeroOffset, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-2f);
			Assert.AreEqual(25f, GetField<float>(rig.Receiver, "_result"), 1e-2f);
			Assert.AreEqual(34.5f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 2e-2f);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ZeroLamp);
		}

		[Test]
		public void Receiver_ZeroSetMode_AndGeneratorOff_FollowMathModel()
		{
			ReceiverRig rig = CreateReceiverRig(withExtraHandles: false, defaultScaleFactor: 1f);
			RunAllowingEditModeMaterialLog(() => rig.Receiver.Init(useExtraHandles: false));

			const float zeroOffset = 10f;
			SetRotateHandleValue(rig.ZeroOffsetHandle, zeroOffset, 0f, 15f);
			SetRotateHandleValue(rig.ScaleHandle, 1f, 0f, 2f);
			rig.Calculator.NextValue = 0.4f;
			rig.Receiver.SendPowerFactor(1f);
			rig.Receiver.SendFrequency(9000f);

			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(true));
			InvokeMethod(rig.Receiver, "Update");

			// Normal mode (p_ун = 0, p_г = 1): speedFactor = 1, CurrentTarget = result + zeroOffset = 50
			Assert.AreEqual(1, GetField<int>(rig.Receiver, "_speedFactor"));
			Assert.AreEqual(50f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 2e-2f);

			// Zero-set mode (p_ун = 1, p_г = 1): speedFactor = 2; AimForResultValue targets _zeroOffset (10), not 50
			RunAllowingEditModeMaterialLog(() => rig.Receiver.ToggleZeroSetter(true));
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(2, GetField<int>(rig.Receiver, "_speedFactor"));
			Assert.IsTrue(GetField<bool>(rig.Receiver, "_isZeroOffset"));
			Assert.AreEqual(zeroOffset, GetField<float>(rig.Receiver, "_zeroOffset"), 1e-2f);

			// Force large speedToTarget so single coroutine step converges directly to target even if Time.deltaTime is small
			if (Time.deltaTime > 0f)
			{
				SetField(rig.Receiver, "_speedToTarget", 10000f);
				IEnumerator aimZero = (IEnumerator)InvokeMethod(rig.Receiver, "AimForResultValue");
				Assert.IsTrue(aimZero.MoveNext());
				Assert.AreEqual("10", rig.DisplayText.text);
			}

			// Generator turned OFF (p_г = 0 -> Frequency = 0) with p_ун = 0: stale _result must be cleared to 0
			RunAllowingEditModeMaterialLog(() => rig.Receiver.ToggleZeroSetter(false));
			rig.Receiver.SendFrequency(0f);
			rig.Receiver.SendPowerFactor(0f);
			InvokeMethod(rig.Receiver, "Update");

			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_result"), 1e-5f);
			Assert.AreEqual(zeroOffset, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-2f);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ZeroLamp);
		}

		[Test]
		public void Receiver_GainRange_Clamping_OnValidate_AndNaNGuard()
		{
			ReceiverRig rig = CreateReceiverRig(withExtraHandles: false, defaultScaleFactor: 99f, defaultMultiplierIndex: 999f);

			// OnValidate clamps against InteractionSettings.Data (MaxReceiverScaleFactor = 2, MaxReceiverMultiplierFactor = 100)
			InvokeMethod(rig.Receiver, "OnValidate");
			Assert.AreEqual(InteractionSettings.Data.MaxReceiverScaleFactor, rig.Receiver._defaultScaleFactor, 1e-5f);
			Assert.AreEqual(InteractionSettings.Data.MaxReceiverMultiplierFactor, GetField<float>(rig.Receiver, "_defaultMultiplierFactor"), 1e-5f);

			RunAllowingEditModeMaterialLog(() => rig.Receiver.Init(useExtraHandles: false));
			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(true));
			SetRotateHandleValue(rig.ZeroOffsetHandle, 5f, 0f, 15f);
			rig.Receiver.SendPowerFactor(1f);
			rig.Receiver.SendFrequency(8000f);

			// Gain n_п = 0 -> _result = 0, CurrentTarget = zeroOffset (5)
			SetRotateHandleValue(rig.ScaleHandle, 0f, 0f, 2f);
			rig.Calculator.NextValue = 0.5f;
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_result"), 1e-2f);
			Assert.AreEqual(5f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-2f);

			// Gain n_п = 2 -> _result = 0.3 * 2 * 100 = 60, CurrentTarget = 65
			SetRotateHandleValue(rig.ScaleHandle, 2f, 0f, 2f);
			rig.Calculator.NextValue = 0.3f;
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(60f, GetField<float>(rig.Receiver, "_result"), 2e-2f);
			Assert.AreEqual(65f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 2e-2f);

			// Overflow clamping -> capped at 100
			rig.Calculator.NextValue = 5f;
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(100f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-5f);

			// NaN calculator output -> guarded to 0 so CurrentTarget falls back cleanly to zeroOffset
			rig.Calculator.NextValue = float.NaN;
			InvokeMethod(rig.Receiver, "Update");
			Assert.AreEqual(0f, GetField<float>(rig.Receiver, "_result"), 1e-5f);
			Assert.AreEqual(5f, GetProperty<float>(rig.Receiver, "CurrentTarget"), 1e-2f);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ZeroLamp);
		}

		[Test]
		public void Receiver_ExtraHandles_MultiplierSwitching_ScalesSignalByNx()
		{
			// Lab4.unity serializes _defaultMultiplierFactor = 1f (x1) with states = [1, 10, 100, 1000, 10000].
			ReceiverRig rig = CreateReceiverRig(withExtraHandles: true, defaultScaleFactor: 2f, defaultMultiplierIndex: 1f);
			RunAllowingEditModeMaterialLog(() => rig.Receiver.Init(useExtraHandles: true));
			RunAllowingEditModeMaterialLog(() => rig.Receiver.TogglePower(true));

			SetRotateHandleValue(rig.ZeroOffsetHandle, 5f, 0f, 15f);
			SetRotateHandleValue(rig.ScaleHandle, 2f, 0f, 2f);
			rig.Receiver.SendPowerFactor(40f);
			rig.Receiver.SendFrequency(9000f);

			// A3 / P8 fix: _defaultMultiplierFactor = 1f must resolve to index 0 (x1) aligned to X1 (-72 deg), NOT index 1 (x10)!
			Assert.AreEqual(0, rig.MultiplierHandle.currentState);
			Assert.AreEqual(1f, rig.MultiplierHandle.GetValue(), 1e-5f);
			Assert.AreEqual(-72f, Utils.GetSignedAngleAroundAxis(rig.MultiplierHandle.transform.localRotation, rig.MultiplierHandle.ExitAxis), 1e-2f);

			// Check n_x in {1, 10, 100} and Lab 4 extra dial states {1000, 10000}
			float[] expectedMultipliers = { 1f, 10f, 100f, 1000f, 10000f };
			rig.Calculator.NextValue = 0.4f;

			for (int stateIndex = 0; stateIndex < expectedMultipliers.Length; stateIndex++)
			{
				rig.MultiplierHandle.currentState = stateIndex;
				Assert.AreEqual(expectedMultipliers[stateIndex], rig.MultiplierHandle.GetValue(), 1e-5f);

				InvokeMethod(rig.Receiver, "Update");

				float expectedResult = 0.4f * (2f / expectedMultipliers[stateIndex]) * 100f;
				float expectedTarget = Math.Clamp(expectedResult + 5f, 0f, 100f);

				Assert.AreEqual(expectedResult, GetField<float>(rig.Receiver, "_result"), 2e-2f, $"Multiplier state {stateIndex} (x{expectedMultipliers[stateIndex]})");
				Assert.AreEqual(expectedTarget, GetProperty<float>(rig.Receiver, "CurrentTarget"), 2e-2f, $"CurrentTarget at x{expectedMultipliers[stateIndex]}");
			}

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ZeroLamp);
		}

		[Test]
		public void StateRotateInteractable_SetDefaultValueAndCustomUpdate_AlignsToPanelAndWorksUnderRotatedParent()
		{
			var lab4States = new List<float> { 1f, 10f, 100f, 1000f, 10000f };
			float[] expectedAngles = { -72f, -36f, 0f, 36f, 72f };

			GameObject parent = CreateTrackedGameObject("RotatedReceiverParent");
			StateRotateInteractable handle = CreateStateRotateHandle("MultiplierHandle", lab4States);
			handle.transform.SetParent(parent.transform, false);
			SetField(handle, "<ExitAxis>k__BackingField", Vector3.right);
			SetField(handle, "<InputAxis>k__BackingField", InputAxis.Horizontal);
			handle.Init();

			Quaternion[] parentRotations =
			{
				Quaternion.identity,
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(0f, 180f, 0f),
				Quaternion.Euler(30f, 135f, -45f)
			};

			foreach (Quaternion parentRot in parentRotations)
			{
				parent.transform.rotation = parentRot;

				for (int i = 0; i < lab4States.Count; i++)
				{
					handle.SetDefaultValue(lab4States[i]);
					Assert.AreEqual(i, handle.currentState, $"Parent {parentRot.eulerAngles}, value {lab4States[i]}");
					Assert.AreEqual(lab4States[i], handle.GetValue(), 1e-5f);

					float localAngle = Utils.GetSignedAngleAroundAxis(handle.transform.localRotation, Vector3.right);
					Assert.AreEqual(expectedAngles[i], localAngle, 1e-2f, $"Panel tick angle mismatch for state {i}");
				}

				// Passing 0f snaps cleanly to nearest state (x1 -> index 0, -72 deg)
				handle.SetDefaultValue(0f);
				Assert.AreEqual(0, handle.currentState);
				Assert.AreEqual(1f, handle.GetValue(), 1e-5f);
				Assert.AreEqual(-72f, Utils.GetSignedAngleAroundAxis(handle.transform.localRotation, Vector3.right), 1e-2f);

				// Dragging via CustomUpdate across full range steps cleanly through all 5 states under rotated parent
				float sensitivity = InteractionSettings.Data.Sensitivity;
				float stepDelta = 0.2f / sensitivity; // 0.2 of [0, 1] range = 36 deg per state
				for (int expectedState = 1; expectedState < lab4States.Count; expectedState++)
				{
					handle.CustomUpdate(new Vector2(stepDelta, 0f));
					Assert.AreEqual(expectedState, handle.currentState, $"Drag step to state {expectedState} under parent {parentRot.eulerAngles}");
					Assert.AreEqual(lab4States[expectedState], handle.GetValue(), 1e-5f);
				}
			}
		}

		[Test]
		public void RotateInteractable_LocalRotation_InvariantUnderRotatedParents()
		{
			GameObject parent = CreateTrackedGameObject("RotatedKnobParent");
			Component handle = CreateRotateHandle("FreqHandle");
			handle.transform.SetParent(parent.transform, false);
			SetField(handle, "<InputAxis>k__BackingField", InputAxis.Horizontal);
			InvokeMethod(handle, "Init");

			Quaternion[] parentRotations =
			{
				Quaternion.identity,
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(0f, 180f, 0f),
				Quaternion.Euler(90f, 0f, 0f),
				Quaternion.Euler(35f, 140f, -60f)
			};
			Vector3[] axes = { Vector3.right, Vector3.up, Vector3.forward };

			foreach (Quaternion parentRot in parentRotations)
			{
				parent.transform.rotation = parentRot;

				foreach (Vector3 axis in axes)
				{
					SetField(handle, "<ExitAxis>k__BackingField", axis);
					SetRotateHandleValue(handle, 8000f, 7500f, 10500f);
					Assert.AreEqual(8000f, GetRotateHandleValue(handle), 1e-1f, $"Init value under parent {parentRot.eulerAngles}, axis {axis}");

					// Drag right by +25% of full travel -> +750 MHz (8000 -> 8750 MHz)
					float quarterTravelDelta = 0.25f / InteractionSettings.Data.Sensitivity;
					InvokeMethod(handle, "CustomUpdate", new Vector2(quarterTravelDelta, 0f));
					Assert.AreEqual(8750f, GetRotateHandleValue(handle), 1f, $"Post-drag value under parent {parentRot.eulerAngles}, axis {axis}");

					// Drag past max -> clamps cleanly at 10500 MHz
					float overMaxDelta = 2f / InteractionSettings.Data.Sensitivity;
					InvokeMethod(handle, "CustomUpdate", new Vector2(overMaxDelta, 0f));
					Assert.AreEqual(10500f, GetRotateHandleValue(handle), 1e-1f);

					// Drag past min -> clamps cleanly at 7500 MHz
					InvokeMethod(handle, "CustomUpdate", new Vector2(-overMaxDelta, 0f));
					Assert.AreEqual(7500f, GetRotateHandleValue(handle), 1e-1f);
				}
			}
		}

		[Test]
		public void InfiniteRotateInteractable_LocalRotation_ReturnsZeroTo360UnderRotatedParents()
		{
			GameObject parent = CreateTrackedGameObject("RotatedHornParent");
			Component horn = CreateInfiniteRotateHandle("RotatablePart", Vector3.forward, InputAxis.Vertical);
			horn.transform.SetParent(parent.transform, false);
			InvokeMethod(horn, "Init");

			Quaternion[] parentRotations =
			{
				Quaternion.identity,
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(0f, 180f, 0f), // Lab2 RotatingStation & Lab4 T6.4 flipped horn
				Quaternion.Euler(90f, 0f, 0f),
				Quaternion.Euler(25f, 135f, -70f)
			};
			Vector3[] axes = { Vector3.forward, Vector3.right, Vector3.up };

			foreach (Quaternion parentRot in parentRotations)
			{
				parent.transform.rotation = parentRot;

				foreach (Vector3 axis in axes)
				{
					SetField(horn, "<ExitAxis>k__BackingField", axis);

					(float input, float expected)[] samples =
					{
						(0f, 0f),
						(45f, 45f),
						(180f, 180f),
						(270f, 270f),
						(-45f, 315f),
						(-90f, 270f),
						(360f, 0f),
						(405f, 45f),
						(-360f, 0f)
					};

					foreach (var sample in samples)
					{
						InvokeMethod(horn, "SetDefaultRotation", sample.input);
						float actual = (float)InvokeMethod(horn, "GetRotation");
						Assert.GreaterOrEqual(actual, 0f);
						Assert.Less(actual, 360f);
						Assert.AreEqual(sample.expected, actual, 1e-2f, $"Parent {parentRot.eulerAngles}, axis {axis}, input {sample.input}");
					}

					// Continuous wrapping via CustomUpdate forward and backward across 0 / 360
					InvokeMethod(horn, "SetDefaultRotation", 350f);
					InvokeMethod(horn, "CustomUpdate", new Vector2(0f, 25f));
					Assert.AreEqual(15f, (float)InvokeMethod(horn, "GetRotation"), 1e-2f, $"Wrap forward under parent {parentRot.eulerAngles}, axis {axis}");

					InvokeMethod(horn, "CustomUpdate", new Vector2(0f, -30f));
					Assert.AreEqual(345f, (float)InvokeMethod(horn, "GetRotation"), 1e-2f, $"Wrap backward under parent {parentRot.eulerAngles}, axis {axis}");
				}
			}
		}

		[Test]
		public void Generator_And_Receiver_PowerIndicatorEmission_ClearsAndRestoresHdrColorInURP17()
		{
			Material powerMatAsset = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/PowerSwitcher.mat");
			Material greenMatAsset = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/PowerSwitcherGreen.mat");
			Assert.IsNotNull(powerMatAsset, "Assets/Material/PowerSwitcher.mat must exist.");
			Assert.IsNotNull(greenMatAsset, "Assets/Material/PowerSwitcherGreen.mat must exist.");

			Color expectedOrangeHdr = powerMatAsset.GetColor("_EmissionColor");
			Color expectedGreenHdr = greenMatAsset.GetColor("_EmissionColor");
			Assert.Greater(expectedOrangeHdr.r, 1f, "PowerSwitcher.mat should carry HDR orange emission.");
			Assert.Greater(expectedGreenHdr.g, 1f, "PowerSwitcherGreen.mat should carry HDR green emission.");

			// Clone assets in memory so the serialized .mat files on disk are never touched.
			GeneratorRig rig = CreateGeneratorRig(withExtraHandles: false);
			DestroyInstantiatedRendererMaterials(rig.ReceiverRig.PowerLamp, rig.ReceiverRig.ZeroLamp);
			rig.PowerLamp.sharedMaterial = Track(new Material(powerMatAsset));
			rig.ReceiverRig.PowerLamp.sharedMaterial = Track(new Material(powerMatAsset));
			rig.ReceiverRig.ZeroLamp.sharedMaterial = Track(new Material(greenMatAsset));
			// Reset emission caches because CreateGeneratorRig already called Receiver.Init once on the dummy material.
			SetField(rig.ReceiverRig.Receiver, "_powerEmissionCached", false);
			SetField(rig.ReceiverRig.Receiver, "_zeroEmissionCached", false);

			RunAllowingEditModeMaterialLog(() =>
			{
				rig.Generator.Init(useExtraHandles: false);
				rig.ReceiverRig.Receiver.Init(useExtraHandles: false);
			});

			// Initially OFF: _EMISSION disabled AND _EmissionColor zeroed to Color.black (URP 17 stripped-variant safety)
			Assert.IsFalse(rig.PowerLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.PowerLamp.sharedMaterial.GetColor("_EmissionColor"));
			Assert.AreEqual(MaterialGlobalIlluminationFlags.EmissiveIsBlack, rig.PowerLamp.sharedMaterial.globalIlluminationFlags);

			Assert.IsFalse(rig.ReceiverRig.PowerLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.ReceiverRig.PowerLamp.sharedMaterial.GetColor("_EmissionColor"));
			Assert.IsFalse(rig.ReceiverRig.ZeroLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.ReceiverRig.ZeroLamp.sharedMaterial.GetColor("_EmissionColor"));

			// Turn Generator ON -> restores original HDR orange emission
			RunAllowingEditModeMaterialLog(() => rig.Generator.ToggleEnabling(true));
			Assert.IsTrue(rig.PowerLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(expectedOrangeHdr.r, rig.PowerLamp.sharedMaterial.GetColor("_EmissionColor").r, 1e-3f);
			Assert.AreEqual(expectedOrangeHdr.g, rig.PowerLamp.sharedMaterial.GetColor("_EmissionColor").g, 1e-3f);
			Assert.AreEqual(expectedOrangeHdr.b, rig.PowerLamp.sharedMaterial.GetColor("_EmissionColor").b, 1e-3f);
			Assert.AreEqual(MaterialGlobalIlluminationFlags.RealtimeEmissive, rig.PowerLamp.sharedMaterial.globalIlluminationFlags);

			// Turn Generator OFF -> cleanly back to Color.black
			RunAllowingEditModeMaterialLog(() => rig.Generator.ToggleEnabling(false));
			Assert.IsFalse(rig.PowerLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.PowerLamp.sharedMaterial.GetColor("_EmissionColor"));

			// Receiver: ZeroSetter ON while Power OFF keeps green lamp OFF
			RunAllowingEditModeMaterialLog(() => rig.ReceiverRig.Receiver.ToggleZeroSetter(true));
			Assert.IsFalse(rig.ReceiverRig.ZeroLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.ReceiverRig.ZeroLamp.sharedMaterial.GetColor("_EmissionColor"));

			// Receiver: Power ON turns BOTH orange power lamp and green zero lamp ON with original HDR colors
			RunAllowingEditModeMaterialLog(() => rig.ReceiverRig.Receiver.TogglePower(true));
			Assert.IsTrue(rig.ReceiverRig.PowerLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(expectedOrangeHdr.r, rig.ReceiverRig.PowerLamp.sharedMaterial.GetColor("_EmissionColor").r, 1e-3f);
			Assert.IsTrue(rig.ReceiverRig.ZeroLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(expectedGreenHdr.g, rig.ReceiverRig.ZeroLamp.sharedMaterial.GetColor("_EmissionColor").g, 1e-3f);

			// Receiver: Power OFF turns both lamps OFF again
			RunAllowingEditModeMaterialLog(() => rig.ReceiverRig.Receiver.TogglePower(false));
			Assert.IsFalse(rig.ReceiverRig.PowerLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.ReceiverRig.PowerLamp.sharedMaterial.GetColor("_EmissionColor"));
			Assert.IsFalse(rig.ReceiverRig.ZeroLamp.sharedMaterial.IsKeywordEnabled("_EMISSION"));
			Assert.AreEqual(Color.black, rig.ReceiverRig.ZeroLamp.sharedMaterial.GetColor("_EmissionColor"));

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ReceiverRig.PowerLamp, rig.ReceiverRig.ZeroLamp);
		}

		[Test]
		public void Generator_And_Receiver_UnderRotatedParent_FrequencyPowerAndArrowOperateNormally()
		{
			GameObject stationRoot = CreateTrackedGameObject("RotatedStationRoot");
			stationRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

			GeneratorRig rig = CreateGeneratorRig(withExtraHandles: false, defaultFrequency: 8000f, defaultPower: 50f);
			rig.Generator.transform.SetParent(stationRoot.transform, false);
			rig.FrequencyHandle.transform.SetParent(rig.Generator.transform, false);
			rig.PowerHandle.transform.SetParent(rig.Generator.transform, false);
			rig.ReceiverRig.Receiver.transform.SetParent(stationRoot.transform, false);
			rig.ReceiverRig.ScaleHandle.transform.SetParent(rig.ReceiverRig.Receiver.transform, false);
			rig.ReceiverRig.ZeroOffsetHandle.transform.SetParent(rig.ReceiverRig.Receiver.transform, false);
			rig.ReceiverRig.Arrow.SetParent(rig.ReceiverRig.Receiver.transform, false);

			RunAllowingEditModeMaterialLog(() => rig.Generator.Init(useExtraHandles: false));

			// Click PowerToggle -> turns Generator ON (P9 end-to-end check)
			RunAllowingEditModeMaterialLog(() => InvokeMethod(rig.PowerToggle, "CustomUpdate", Vector2.zero));
			Assert.IsTrue(rig.Generator.IsEnable);

			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(8000f, rig.ReceiverRig.Receiver.Frequency, 1e-2f);
			Assert.AreEqual("8000", rig.FrequencyText.text);

			// Drag FreqHandler while Generator is rotated 180 deg around Y -> frequency adjusts smoothly
			float thirdTravel = (1f / 3f) / InteractionSettings.Data.Sensitivity; // +1000 MHz
			InvokeMethod(rig.FrequencyHandle, "CustomUpdate", new Vector2(thirdTravel, 0f));
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(9000f, rig.ReceiverRig.Receiver.Frequency, 10f);
			Assert.AreEqual("9000", rig.FrequencyText.text);

			// Receiver arrow uses localRotation, so rotating parent does not corrupt local needle angle
			RunAllowingEditModeMaterialLog(() => rig.ReceiverRig.Receiver.TogglePower(true));
			SetRotateHandleValue(rig.ReceiverRig.ZeroOffsetHandle, 0f, 0f, 15f);
			SetRotateHandleValue(rig.ReceiverRig.ScaleHandle, 1f, 0f, 2f);
			rig.ReceiverRig.Calculator.NextValue = 0.5f;
			InvokeMethod(rig.ReceiverRig.Receiver, "Update");

			if (Time.deltaTime > 0f)
			{
				SetField(rig.ReceiverRig.Receiver, "_speedToTarget", 10000f);
				IEnumerator aim = (IEnumerator)InvokeMethod(rig.ReceiverRig.Receiver, "AimForResultValue");
				Assert.IsTrue(aim.MoveNext());
				// At 50% of [0, 100] -> local angle around X is 0 deg regardless of 180-deg parent rotation
				float localArrowAngle = Utils.GetSignedAngleAroundAxis(rig.ReceiverRig.Arrow.localRotation, Vector3.right);
				Assert.AreEqual(0f, localArrowAngle, 1f);
			}

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ReceiverRig.PowerLamp, rig.ReceiverRig.ZeroLamp);
		}

		[Test]
		public void Generator_NormalMode_MapsPowerToZeroToTwoAndHandlesNullDBHandle()
		{
			GeneratorRig rig = CreateGeneratorRig(withExtraHandles: false, defaultFrequency: 8000f, defaultPower: 50f);
			RunAllowingEditModeMaterialLog(() => rig.Generator.Init(useExtraHandles: false));

			// Disabled initially (p_г = 0)
			Assert.IsFalse(rig.Generator.IsEnable);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.Frequency, 1e-5f);
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.PowerFactor, 1e-5f);
			Assert.AreEqual("0", rig.FrequencyText.text);

			// Enable generator (p_г = 1) with null _DBWeakeningHandle (must not NRE)
			RunAllowingEditModeMaterialLog(() => rig.Generator.ToggleEnabling(true));
			Assert.IsTrue(rig.Generator.IsEnable);

			// Power = 0 -> PowerFactor = 0
			SetRotateHandleValue(rig.PowerHandle, 0f, 0f, 100f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.PowerFactor, 1e-4f);

			// Power = 50 -> PowerFactor = 1.0
			SetRotateHandleValue(rig.PowerHandle, 50f, 0f, 100f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(1f, rig.ReceiverRig.Receiver.PowerFactor, 1e-4f);

			// Power = 37 -> rounded to step 5 -> 35 -> 35 * 2 / 100 = 0.7
			SetRotateHandleValue(rig.PowerHandle, 37f, 0f, 100f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(0.7f, rig.ReceiverRig.Receiver.PowerFactor, 1e-4f);

			// Power = 100 -> PowerFactor = 2.0
			SetRotateHandleValue(rig.PowerHandle, 100f, 0f, 100f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(2f, rig.ReceiverRig.Receiver.PowerFactor, 1e-4f);

			// Disable again -> sends 0 frequency and 0 power
			RunAllowingEditModeMaterialLog(() => rig.Generator.ToggleEnabling(false));
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.Frequency, 1e-5f);
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.PowerFactor, 1e-5f);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ReceiverRig.PowerLamp, rig.ReceiverRig.ZeroLamp);
		}

		[Test]
		public void Generator_ExtraHandlesMode_PassesDBWeakeningIn20To80RangeWithTenthDbPrecision()
		{
			GeneratorRig rig = CreateGeneratorRig(withExtraHandles: true, defaultFrequency: 9000f);
			RunAllowingEditModeMaterialLog(() => rig.Generator.Init(useExtraHandles: true));

			// Disabled initially -> sends 0 dB and 0 Hz, displays "0.0"
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.Frequency, 1e-5f);
			Assert.AreEqual(0f, rig.ReceiverRig.Receiver.PowerFactor, 1e-5f);
			Assert.AreEqual("0.0", rig.DBWeakeningText.text);

			// Enable -> initialized to InteractionSettings.MIN_WEAKENING (20.0 dB)
			RunAllowingEditModeMaterialLog(() => rig.Generator.ToggleEnabling(true));
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(20f, rig.ReceiverRig.Receiver.PowerFactor, 1e-3f);
			Assert.AreEqual("20.0", rig.DBWeakeningText.text);

			// P4 tenths rounding (WeakeningStep = 0.1 dB): 43.44 -> 43.4, 43.46 -> 43.5
			SetRotateHandleValue(rig.DBWeakeningHandle, 43.44f, 20f, 80f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(43.4f, rig.ReceiverRig.Receiver.PowerFactor, 1e-3f);
			Assert.AreEqual("43.4", rig.DBWeakeningText.text);

			SetRotateHandleValue(rig.DBWeakeningHandle, 43.46f, 20f, 80f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(43.5f, rig.ReceiverRig.Receiver.PowerFactor, 1e-3f);
			Assert.AreEqual("43.5", rig.DBWeakeningText.text);

			// Upper bound 80.0 dB
			SetRotateHandleValue(rig.DBWeakeningHandle, 80f, 20f, 80f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(80f, rig.ReceiverRig.Receiver.PowerFactor, 1e-3f);
			Assert.AreEqual("80.0", rig.DBWeakeningText.text);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ReceiverRig.PowerLamp, rig.ReceiverRig.ZeroLamp);
		}

		[Test]
		public void DirectionInteractable_ShiftFineAdjustment_ScalesDeltaAcrossRotateInfiniteAndMove()
		{
			float expectedFineScale = InteractionSettings.Data.FineAdjustmentMultiplier;
			Assert.Greater(expectedFineScale, 0.01f);
			Assert.Less(expectedFineScale, 0.5f);

			// 1. RotateInteractable (e.g., 20..80 dB knob)
			Component rotateHandle = CreateRotateHandle("FineRotateHandle");
			SetField(rotateHandle, "<InputAxis>k__BackingField", InputAxis.Horizontal);
			SetField(rotateHandle, "<ExitAxis>k__BackingField", Vector3.right);
			InvokeMethod(rotateHandle, "Init");
			SetRotateHandleValue(rotateHandle, 40f, 20f, 80f);

			Assert.AreEqual(1f, (float)InvokeMethod(rotateHandle, "GetPrecisionScale", false), 1e-5f);
			Assert.AreEqual(expectedFineScale, (float)InvokeMethod(rotateHandle, "GetPrecisionScale", true), 1e-5f);

			float startTotal = GetField<float>(rotateHandle, "TotalDeltaDistance");
			InvokeMethod(rotateHandle, "UpdateDeltaDistance", new Vector2(10f, 0f), false);
			float normalAdvance = GetField<float>(rotateHandle, "TotalDeltaDistance") - startTotal;
			Assert.AreEqual(10f, normalAdvance, 1e-4f);

			SetRotateHandleValue(rotateHandle, 40f, 20f, 80f);
			float fineStart = GetField<float>(rotateHandle, "TotalDeltaDistance");
			InvokeMethod(rotateHandle, "UpdateDeltaDistance", new Vector2(10f, 0f), true);
			float fineAdvance = GetField<float>(rotateHandle, "TotalDeltaDistance") - fineStart;
			Assert.AreEqual(10f * expectedFineScale, fineAdvance, 1e-4f);

			// 2. InfiniteRotateInteractable (horn 0..360 deg)
			Component hornHandle = CreateInfiniteRotateHandle("FineHornHandle", Vector3.forward, InputAxis.Vertical);
			InvokeMethod(hornHandle, "Init");
			InvokeMethod(hornHandle, "SetDefaultRotation", 100f);

			InvokeMethod(hornHandle, "UpdateDeltaDistance", new Vector2(0f, 10f), false);
			Assert.AreEqual(110f, GetField<float>(hornHandle, "TotalDeltaDistance"), 1e-3f);

			InvokeMethod(hornHandle, "SetDefaultRotation", 100f);
			InvokeMethod(hornHandle, "UpdateDeltaDistance", new Vector2(0f, 10f), true);
			Assert.AreEqual(100f + 10f * expectedFineScale, GetField<float>(hornHandle, "TotalDeltaDistance"), 1e-3f);

			// 3. MoveBetweenPointsInteractable: preserves precisionModifier > 1 (e.g. 30 for carriages), falls back to FineAdjustmentMultiplier when <= 1
			GameObject moveGo = CreateTrackedGameObject("FineMoveHandle");
			moveGo.AddComponent<BoxCollider>();
			Outline moveOutline = moveGo.AddComponent<Outline>();
			MoveBetweenPointsInteractable moveHandle = moveGo.AddComponent<MoveBetweenPointsInteractable>();
			SetField(moveHandle, "<Outline>k__BackingField", moveOutline);
			moveHandle.Init();

			moveHandle.precisionModifier = 30f;
			Assert.AreEqual(1f, moveHandle.GetPrecisionScale(false), 1e-5f);
			Assert.AreEqual(1f / 30f, moveHandle.GetPrecisionScale(true), 1e-5f);

			moveHandle.precisionModifier = 1f;
			Assert.AreEqual(expectedFineScale, moveHandle.GetPrecisionScale(true), 1e-5f);
		}

		[Test]
		public void Generator_FrequencyClampingAndRounding()
		{
			GeneratorRig rig = CreateGeneratorRig(withExtraHandles: false, defaultFrequency: 20000f, defaultPower: 500f);

			// OnValidate clamps _defaultFrequency <= 10500 and _defaultPower <= 100
			InvokeMethod(rig.Generator, "OnValidate");
			Assert.AreEqual(InteractionSettings.MAX_FREQUENCY, GetField<float>(rig.Generator, "_defaultFrequency"), 1e-5f);
			Assert.AreEqual(InteractionSettings.Data.MaxPower, GetField<float>(rig.Generator, "_defaultPower"), 1e-5f);

			RunAllowingEditModeMaterialLog(() => rig.Generator.Init(useExtraHandles: false));
			RunAllowingEditModeMaterialLog(() => rig.Generator.ToggleEnabling(true));

			// Lower bound (clamped at 7500 MHz)
			SetRotateHandleValue(rig.FrequencyHandle, 5000f, 7500f, 10500f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(7500f, rig.ReceiverRig.Receiver.Frequency, 1e-3f);
			Assert.AreEqual("7500", rig.FrequencyText.text);

			// Rounding to FrequencyStep = 10 MHz: 8004 -> 8000, 8006 -> 8010
			SetRotateHandleValue(rig.FrequencyHandle, 8004f, 7500f, 10500f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(8000f, rig.ReceiverRig.Receiver.Frequency, 1e-3f);
			Assert.AreEqual("8000", rig.FrequencyText.text);

			SetRotateHandleValue(rig.FrequencyHandle, 8006f, 7500f, 10500f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(8010f, rig.ReceiverRig.Receiver.Frequency, 1e-3f);
			Assert.AreEqual("8010", rig.FrequencyText.text);

			// Upper bound (clamped at 10500 MHz)
			SetRotateHandleValue(rig.FrequencyHandle, 15000f, 7500f, 10500f);
			InvokeMethod(rig.Generator, "Update");
			Assert.AreEqual(10500f, rig.ReceiverRig.Receiver.Frequency, 1e-3f);
			Assert.AreEqual("10500", rig.FrequencyText.text);

			DestroyInstantiatedRendererMaterials(rig.PowerLamp, rig.ReceiverRig.PowerLamp, rig.ReceiverRig.ZeroLamp);
		}

		#endregion

		#region UIManager & AbstractView

		private object CreateUIManagerRig(out Canvas canvas, out SettingsView settingsPrefab, out TestViewA viewAPrefab, out TestPopupB popupBPrefab)
		{
			GameObject canvasGo = CreateTrackedGameObject("TestCanvas");
			canvas = canvasGo.AddComponent<Canvas>();

			GameObject settingsGo = CreateTrackedGameObject("SettingsViewPrefab");
			settingsPrefab = settingsGo.AddComponent<SettingsView>();

			GameObject viewAGo = CreateTrackedGameObject("TestViewAPrefab");
			viewAPrefab = viewAGo.AddComponent<TestViewA>();

			GameObject popupBGo = CreateTrackedGameObject("TestPopupBPrefab");
			popupBPrefab = popupBGo.AddComponent<TestPopupB>();

			object uiViews = Activator.CreateInstance(UIViewsType);
			SetField(uiViews, "<BestiaryUiView>k__BackingField", settingsPrefab);

			object uiManager = Activator.CreateInstance(UIManagerType, uiViews, canvas, canvas);

			// Register additional test view/popup prefabs to verify multi-view switching and OpenLastUI
			var prefabsDict = GetField<Dictionary<Type, AbstractView>>(uiManager, "_uiViewsPrefabs");
			prefabsDict.Add(typeof(TestViewA), viewAPrefab);
			prefabsDict.Add(typeof(TestPopupB), popupBPrefab);

			return uiManager;
		}

		[Test]
		public void AbstractView_OpenAndClose_ToggleActiveStateAndInvokeCallbacks()
		{
			GameObject go = CreateTrackedGameObject("ViewHost");
			TestViewA view = go.AddComponent<TestViewA>();

			int closeCalls = 0;
			int openCalls = 0;

			view.Close(() => closeCalls++);
			Assert.IsFalse(go.activeSelf);
			Assert.AreEqual(1, closeCalls);

			view.Open(() => openCalls++);
			Assert.IsTrue(go.activeSelf);
			Assert.AreEqual(1, openCalls);

			// Null callbacks must not throw
			Assert.DoesNotThrow(() => view.Close(null));
			Assert.IsFalse(go.activeSelf);
			Assert.DoesNotThrow(() => view.Open(null));
			Assert.IsTrue(go.activeSelf);
		}

		[Test]
		public void UIManager_GetViewByTypeAndTryGetSpawnedView_SpawnsClosedAndCaches()
		{
			object uiManager = CreateUIManagerRig(out Canvas canvas, out _, out _, out _);

			// Before spawning, TryGetSpawnedView returns false
			MethodInfo tryGetSpawned = UIManagerType.GetMethod("TryGetSpawnedView", BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.IsNotNull(tryGetSpawned);

			object[] beforeArgs = { typeof(SettingsView), null };
			Assert.IsFalse((bool)tryGetSpawned.Invoke(uiManager, beforeArgs));
			Assert.IsNull(beforeArgs[1]);

			// First GetViewByType instantiates under canvas, closes it, places it as first sibling, and calls Init()
			LogAssert.Expect(LogType.Log, new Regex("was inited!$"));
			AbstractView first = (AbstractView)InvokeMethod(uiManager, "GetViewByType", typeof(SettingsView));
			Assert.IsNotNull(first);
			Track(first.gameObject);
			Assert.AreSame(canvas.transform, first.transform.parent);
			Assert.AreEqual(0, first.transform.GetSiblingIndex());
			Assert.IsFalse(first.gameObject.activeSelf);

			// TryGetSpawnedView now succeeds and returns the exact same cached instance
			object[] afterArgs = { typeof(SettingsView), null };
			Assert.IsTrue((bool)tryGetSpawned.Invoke(uiManager, afterArgs));
			Assert.AreSame(first, afterArgs[1]);

			// Second GetViewByType returns cached instance without re-instantiating
			AbstractView second = (AbstractView)InvokeMethod(uiManager, "GetViewByType", typeof(SettingsView));
			Assert.AreSame(first, second);
		}

		[Test]
		public void UIManager_OpenUIAndOpenLastUI_SwitchesViewsAndInvokesCallbacks()
		{
			object uiManager = CreateUIManagerRig(out _, out _, out _, out _);

			int openedA = 0;
			int closedA = 0;
			int openedB = 0;
			int closedB = 0;
			int reopenedA = 0;

			// Open TestViewA
			InvokeMethod(uiManager, "OpenUI", typeof(TestViewA), (Action)(() => openedA++), (Action)null);
			TestViewA viewA = (TestViewA)InvokeMethod(uiManager, "GetViewByType", typeof(TestViewA));
			Track(viewA.gameObject);

			Assert.AreEqual(1, openedA);
			Assert.AreEqual(1, viewA.InitCount);
			Assert.IsTrue(viewA.gameObject.activeSelf);

			// Switch to TestPopupB via OpenUI -> closes viewA (with closedA callback), opens viewB (with openedB callback)
			InvokeMethod(uiManager, "OpenUI", typeof(TestPopupB), (Action)(() => openedB++), (Action)(() => closedA++));
			TestPopupB viewB = (TestPopupB)InvokeMethod(uiManager, "GetViewByType", typeof(TestPopupB));
			Track(viewB.gameObject);

			Assert.AreEqual(1, closedA);
			Assert.AreEqual(1, openedB);
			Assert.AreEqual(1, viewB.InitCount);
			Assert.IsFalse(viewA.gameObject.activeSelf);
			Assert.IsTrue(viewB.gameObject.activeSelf);

			// OpenLastUI -> closes viewB (closedB), reopens viewA (reopenedA)
			InvokeMethod(uiManager, "OpenLastUI", (Action)(() => reopenedA++), (Action)(() => closedB++));

			Assert.AreEqual(1, closedB);
			Assert.AreEqual(1, reopenedA);
			Assert.IsFalse(viewB.gameObject.activeSelf);
			Assert.IsTrue(viewA.gameObject.activeSelf);
			Assert.AreEqual(1, viewA.InitCount, "Re-opening cached view should not call Init() again.");
		}

		[Test]
		public void UIManager_OpenPopup_SpawnsInitializesAndReopensCachedPopup()
		{
			object uiManager = CreateUIManagerRig(out Canvas canvas, out _, out _, out _);

			// First OpenPopup instantiates under canvas, calls Init(), and caches in _spawnedUiViews
			InvokeMethod(uiManager, "OpenPopup", typeof(TestPopupB));
			TestPopupB popup = (TestPopupB)InvokeMethod(uiManager, "GetViewByType", typeof(TestPopupB));
			Assert.IsNotNull(popup);
			Track(popup.gameObject);

			Assert.AreSame(canvas.transform, popup.transform.parent);
			Assert.AreEqual(1, popup.InitCount);
			Assert.IsTrue(popup.gameObject.activeSelf);

			// Close popup and call OpenPopup again -> reuses cached instance and activates it
			popup.Close();
			Assert.IsFalse(popup.gameObject.activeSelf);

			InvokeMethod(uiManager, "OpenPopup", typeof(TestPopupB));
			Assert.IsTrue(popup.gameObject.activeSelf);
			Assert.AreEqual(1, popup.InitCount);
		}

		[Test]
		public void UIManager_UnregisteredType_LogsErrorAndReturnsNull()
		{
			object uiManager = CreateUIManagerRig(out _, out _, out _, out _);

			LogAssert.Expect(LogType.Error, new Regex("_uiViewsPrefabs not contains the prefab"));
			AbstractView missing = (AbstractView)InvokeMethod(uiManager, "GetViewByType", typeof(UnregisteredView));
			Assert.IsNull(missing);

			LogAssert.Expect(LogType.Error, new Regex("_uiViewsPrefabs not contains the prefab"));
			InvokeMethod(uiManager, "OpenUI", typeof(UnregisteredView), (Action)null, (Action)null);

			LogAssert.Expect(LogType.Error, new Regex("_uiViewsPrefabs not contains the prefab"));
			InvokeMethod(uiManager, "OpenPopup", typeof(UnregisteredView));
		}

		#endregion

		#region ConnectableObject & ConnectingObject

		[Test]
		public void ConnectingObject_Awake_ResetsStateAndCachesParentConstraint()
		{
			GameObject go = CreateTrackedGameObject("ConnectableHost");
			ParentConstraint constraint = go.AddComponent<ParentConstraint>();
			ConnectingObject connectable = go.AddComponent<ConnectingObject>();

			connectable.connected = true;
			InvokeMethod(connectable, "Awake");

			Assert.IsFalse(connectable.connected);
			Assert.IsFalse(GetField<bool>(connectable, "canBeConnected"));
			Assert.IsNull(connectable.connectorPoint);
			Assert.AreSame(constraint, connectable.parentConstraint);
		}

		[Test]
		public void ConnectingObject_TriggerLayerFiltering_OnlyMatchesConnectableTriggers()
		{
			int connectableMask = LayerMask.GetMask("Connectable");
			Assert.AreNotEqual(0, connectableMask, "Project TagManager must define the 'Connectable' layer.");

			GameObject host = CreateTrackedGameObject("ConnectableHost");
			host.AddComponent<ParentConstraint>();
			ConnectingObject connectable = host.AddComponent<ConnectingObject>();
			InvokeMethod(connectable, "Awake");

			// 1. Wrong layer (Default) even with isTrigger = true -> ignored
			GameObject wrongLayerGo = CreateTrackedGameObject("WrongLayerTrigger");
			BoxCollider wrongLayerCollider = wrongLayerGo.AddComponent<BoxCollider>();
			wrongLayerCollider.isTrigger = true;
			wrongLayerCollider.includeLayers = LayerMask.GetMask("Default");

			InvokeMethod(connectable, "OnTriggerEnter", wrongLayerCollider);
			Assert.IsNull(connectable.connectorPoint);
			Assert.IsFalse(GetField<bool>(connectable, "canBeConnected"));

			// 2. Right layer (Connectable) but isTrigger = false -> ignored
			GameObject nonTriggerGo = CreateTrackedGameObject("NonTriggerConnectable");
			BoxCollider nonTriggerCollider = nonTriggerGo.AddComponent<BoxCollider>();
			nonTriggerCollider.isTrigger = false;
			nonTriggerCollider.includeLayers = connectableMask;

			InvokeMethod(connectable, "OnTriggerEnter", nonTriggerCollider);
			Assert.IsNull(connectable.connectorPoint);
			Assert.IsFalse(GetField<bool>(connectable, "canBeConnected"));

			// 3. Valid trigger with Connectable includeLayers -> accepted
			GameObject validTriggerGo = CreateTrackedGameObject("ValidConnectableTrigger");
			BoxCollider validCollider = validTriggerGo.AddComponent<BoxCollider>();
			validCollider.isTrigger = true;
			validCollider.includeLayers = connectableMask;

			InvokeMethod(connectable, "OnTriggerEnter", validCollider);
			Assert.AreSame(validCollider, connectable.connectorPoint);
			Assert.IsTrue(GetField<bool>(connectable, "canBeConnected"));

			// 4. OnTriggerExit with wrong layer does NOT clear current connector
			InvokeMethod(connectable, "OnTriggerExit", wrongLayerCollider);
			Assert.AreSame(validCollider, connectable.connectorPoint);
			Assert.IsTrue(GetField<bool>(connectable, "canBeConnected"));

			// 5. OnTriggerExit with matching Connectable trigger clears connectorPoint and canBeConnected
			InvokeMethod(connectable, "OnTriggerExit", validCollider);
			Assert.IsNull(connectable.connectorPoint);
			Assert.IsFalse(GetField<bool>(connectable, "canBeConnected"));
		}

		[Test]
		public void ConnectingObject_InvokeConnection_ConnectsAndDisconnectsViaParentConstraint()
		{
			GameObject host = CreateTrackedGameObject("ConnectableHost");
			ParentConstraint constraint = host.AddComponent<ParentConstraint>();
			ConnectingObject connectable = host.AddComponent<ConnectingObject>();
			InvokeMethod(connectable, "Awake");

			// Cannot connect before entering a valid trigger
			connectable.InvokeConnection();
			Assert.AreEqual(0, constraint.sourceCount);

			GameObject socketGo = CreateTrackedGameObject("ConnectorSocket");
			BoxCollider socketCollider = socketGo.AddComponent<BoxCollider>();
			socketCollider.isTrigger = true;
			socketCollider.includeLayers = LayerMask.GetMask("Connectable");

			InvokeMethod(connectable, "OnTriggerEnter", socketCollider);
			connectable.InvokeConnection();

			Assert.AreEqual(1, constraint.sourceCount);
			Assert.AreSame(socketGo.transform, constraint.GetSource(0).sourceTransform);
			Assert.AreSame(socketGo.transform, connectable.newConstraint.sourceTransform);

			// When connected == true, InvokeConnection calls Disconnect() and removes source 0
			connectable.connected = true;
			connectable.InvokeConnection();
			Assert.AreEqual(0, constraint.sourceCount);
		}

		[Test]
		public void ConnectingObject_NullSafety_ConnectAndDisconnectDoNotThrow()
		{
			GameObject host = CreateTrackedGameObject("ConnectableNoConstraint");
			ConnectingObject connectable = host.AddComponent<ConnectingObject>();
			InvokeMethod(connectable, "Awake");

			Assert.IsNull(connectable.parentConstraint);
			Assert.DoesNotThrow(() => connectable.Connect());
			Assert.DoesNotThrow(() => connectable.Disconnect());
		}

		#endregion

		#region TubeRenderer

		private TubeRenderer CreateTubeRenderer(int sides, float radiusOne, float radiusTwo = 0f, bool useWorldSpace = false, bool useTwoRadii = false)
		{
			GameObject go = CreateTrackedGameObject("TubeHost");
			TubeRenderer tube = go.AddComponent<TubeRenderer>();
			SetField(tube, "_sides", sides);
			SetField(tube, "_radiusOne", radiusOne);
			SetField(tube, "_radiusTwo", radiusTwo);
			SetField(tube, "_useWorldSpace", useWorldSpace);
			SetField(tube, "_useTwoRadii", useTwoRadii);
			return tube;
		}

		[Test]
		public void TubeRenderer_OnValidate_ClampsSidesToAtLeastThree()
		{
			TubeRenderer tube = CreateTubeRenderer(sides: 0, radiusOne: 0.05f);

			SetField(tube, "_sides", -10);
			InvokeMethod(tube, "OnValidate");
			Assert.AreEqual(3, GetField<int>(tube, "_sides"));

			SetField(tube, "_sides", 0);
			InvokeMethod(tube, "OnValidate");
			Assert.AreEqual(3, GetField<int>(tube, "_sides"));

			SetField(tube, "_sides", 2);
			InvokeMethod(tube, "OnValidate");
			Assert.AreEqual(3, GetField<int>(tube, "_sides"));

			SetField(tube, "_sides", 8);
			InvokeMethod(tube, "OnValidate");
			Assert.AreEqual(8, GetField<int>(tube, "_sides"));
		}

		[Test]
		public void TubeRenderer_SetPositions_GeneratesExpectedMeshTopologyUVsNormalsAndBounds()
		{
			const int sides = 6;
			Vector3[] positions =
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 1f),
				new Vector3(0f, 0.5f, 2f),
				new Vector3(1f, 0.5f, 3f)
			};

			TubeRenderer tube = CreateTubeRenderer(sides: sides, radiusOne: 0.05f, useWorldSpace: false);
			tube.SetPositions(positions);

			MeshFilter mf = tube.GetComponent<MeshFilter>();
			Assert.IsNotNull(mf);
			Mesh mesh = mf.sharedMesh;
			Assert.IsNotNull(mesh);
			Track(mesh);

			int expectedVerts = sides * positions.Length;
			Assert.AreEqual(expectedVerts, mesh.vertexCount);

			// Original game.wasm allocates positions.Length * sides * 2 * 3 indices
			int[] triangles = mesh.triangles;
			Assert.AreEqual(positions.Length * sides * 2 * 3, triangles.Length);
			foreach (int idx in triangles)
			{
				Assert.GreaterOrEqual(idx, 0);
				Assert.Less(idx, expectedVerts);
			}

			// Verify UVs span [0, 1] x [0, 1]
			Vector2[] uvs = mesh.uv;
			Assert.AreEqual(expectedVerts, uvs.Length);
			Assert.AreEqual(0f, uvs[0].x, 1e-5f);
			Assert.AreEqual(0f, uvs[0].y, 1e-5f);
			Assert.AreEqual(1f, uvs[sides - 1].x, 1e-5f);
			Assert.AreEqual(1f, uvs[expectedVerts - 1].x, 1e-5f);
			Assert.AreEqual(1f, uvs[expectedVerts - 1].y, 1e-5f);

			// Normals and bounds populated
			Assert.AreEqual(expectedVerts, mesh.normals.Length);
			Assert.Greater(mesh.bounds.size.sqrMagnitude, 0.01f);
		}

		[Test]
		public void TubeRenderer_UseTwoRadii_InterpolatesRadiusFromStartToEnd()
		{
			const int sides = 8;
			const float r1 = 0.1f;
			const float r2 = 0.5f;
			Vector3[] positions =
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 2f),
				new Vector3(0f, 0f, 4f)
			};

			TubeRenderer tube = CreateTubeRenderer(sides: sides, radiusOne: r1, radiusTwo: r2, useWorldSpace: false, useTwoRadii: true);
			tube.SetPositions(positions);

			Mesh mesh = tube.GetComponent<MeshFilter>().sharedMesh;
			Track(mesh);
			Vector3[] verts = mesh.vertices;

			for (int i = 0; i < sides; i++)
			{
				float distStart = Vector3.Distance(verts[i], positions[0]);
				float distMid = Vector3.Distance(verts[sides + i], positions[1]);
				float distEnd = Vector3.Distance(verts[2 * sides + i], positions[2]);

				Assert.AreEqual(r1, distStart, 1e-3f);
				Assert.AreEqual(Mathf.Lerp(r1, r2, 0.5f), distMid, 1e-3f);
				Assert.AreEqual(r2, distEnd, 1e-3f);
			}
		}

		[Test]
		public void TubeRenderer_WorldSpaceVsLocalSpace_TransformsVerticesByInverseTransformPoint()
		{
			Vector3 offset = new Vector3(10f, -4f, 6f);
			Vector3[] positions =
			{
				new Vector3(10f, -4f, 6f),
				new Vector3(10f, -4f, 8f),
				new Vector3(10f, -4f, 10f)
			};

			TubeRenderer localTube = CreateTubeRenderer(sides: 6, radiusOne: 0.1f, useWorldSpace: false);
			localTube.transform.position = offset;
			localTube.SetPositions(positions);
			Mesh localMesh = localTube.GetComponent<MeshFilter>().sharedMesh;
			Track(localMesh);

			TubeRenderer worldTube = CreateTubeRenderer(sides: 6, radiusOne: 0.1f, useWorldSpace: true);
			worldTube.transform.position = offset;
			worldTube.SetPositions(positions);
			Mesh worldMesh = worldTube.GetComponent<MeshFilter>().sharedMesh;
			Track(worldMesh);

			Vector3[] localVerts = localMesh.vertices;
			Vector3[] worldVerts = worldMesh.vertices;
			Assert.AreEqual(localVerts.Length, worldVerts.Length);

			for (int i = 0; i < localVerts.Length; i++)
			{
				Vector3 diff = localVerts[i] - worldVerts[i];
				Assert.AreEqual(offset.x, diff.x, 1e-3f);
				Assert.AreEqual(offset.y, diff.y, 1e-3f);
				Assert.AreEqual(offset.z, diff.z, 1e-3f);
			}
		}

		[Test]
		public void TubeRenderer_NullEmptyAndSinglePoint_SafelyResetsWithoutThrowing()
		{
			TubeRenderer tube = CreateTubeRenderer(sides: 6, radiusOne: 0.05f, useWorldSpace: false);

			Assert.DoesNotThrow(() => tube.SetPositions(null));
			Mesh afterNull = GetField<Mesh>(tube, "_mesh");
			Assert.IsNotNull(afterNull);
			Assert.AreEqual(0, afterNull.vertexCount);
			Track(afterNull);

			Assert.DoesNotThrow(() => tube.SetPositions(Array.Empty<Vector3>()));
			Mesh afterEmpty = GetField<Mesh>(tube, "_mesh");
			Assert.IsNotNull(afterEmpty);
			Assert.AreEqual(0, afterEmpty.vertexCount);
			Track(afterEmpty);

			Assert.DoesNotThrow(() => tube.SetPositions(new[] { Vector3.one }));
			Mesh afterSingle = GetField<Mesh>(tube, "_mesh");
			Assert.IsNotNull(afterSingle);
			Assert.AreEqual(0, afterSingle.vertexCount);
			Track(afterSingle);
		}

		[Test]
		public void TubeRenderer_EnableAndDisable_TogglesMeshRenderer()
		{
			TubeRenderer tube = CreateTubeRenderer(sides: 6, radiusOne: 0.05f);
			MeshRenderer renderer = tube.GetComponent<MeshRenderer>();
			Assert.IsNotNull(renderer);
			Assert.IsTrue(renderer.enabled);

			tube.enabled = false;
			Assert.IsFalse(renderer.enabled);

			tube.enabled = true;
			Assert.IsTrue(renderer.enabled);
		}

		#endregion
	}
}
