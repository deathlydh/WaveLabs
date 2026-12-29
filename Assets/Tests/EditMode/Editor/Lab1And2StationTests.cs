using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Cinemachine;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using UnityEngine.UI;
using WaveProject.Interaction;
using WaveProject.PhysicsModels;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class Lab1And2StationTests
	{
		private const float PositionTol = 1e-5f;
		private const float SignalTol = 1e-4f;
		private const float AngleTol = 1e-3f;

		private const float LongCarriageSceneScale = 3f;
		private const float CrossCarriageSceneScale = 5f;

		private static readonly Assembly RuntimeAssembly = typeof(RotatableStation).Assembly;

		private static readonly Type InfiniteRotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InfiniteRotateInteractable", throwOnError: true);

		private static readonly Type InteractableButtonType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InteractableButton", throwOnError: true);

		private readonly List<UnityEngine.Object> _createdObjects = new List<UnityEngine.Object>();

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

		private static void DrainCoroutine(IEnumerator routine, int maxSteps = 16)
		{
			int steps = 0;
			while (routine.MoveNext())
			{
				steps++;
				Assert.LessOrEqual(steps, maxSteps, "Coroutine did not terminate within expected steps.");
			}
		}

		private TextMeshProUGUI CreateText(string name)
		{
			return CreateTrackedGameObject(name).AddComponent<TextMeshProUGUI>();
		}

		private Button CreateButton(string name)
		{
			return CreateTrackedGameObject(name).AddComponent<Button>();
		}

		private InputController CreateRegisteredInputController()
		{
			GameObject host = CreateTrackedGameObject("InputControllerHost");
			CameraDirectionSetter directionSetter = host.AddComponent<CameraDirectionSetter>();
			InputController inputController = host.AddComponent<InputController>();
			inputController.SetCameraDirectionMover(directionSetter);
			ServiceManager.TryAddService(inputController);
			return inputController;
		}

		private RoutineService CreateRegisteredRoutineService()
		{
			GameObject host = CreateTrackedGameObject("RoutineServiceHost");
			RoutineService routineService = host.AddComponent<RoutineService>();
			ServiceManager.TryAddService(routineService);
			return routineService;
		}

		private MoveBetweenPointsInteractable CreateMoveBetweenPoints(
			string name,
			Vector3 leftPos,
			Vector3 rightPos,
			Transform parent = null,
			bool useLocalPositions = false)
		{
			GameObject go = CreateTrackedGameObject(name);
			GameObject leftGo = CreateTrackedGameObject($"{name}_Left");
			GameObject rightGo = CreateTrackedGameObject($"{name}_Right");

			if (parent != null)
			{
				go.transform.SetParent(parent, false);
				leftGo.transform.SetParent(parent, false);
				rightGo.transform.SetParent(parent, false);
			}

			if (useLocalPositions)
			{
				leftGo.transform.localPosition = leftPos;
				rightGo.transform.localPosition = rightPos;
				go.transform.localPosition = leftPos;
			}
			else
			{
				leftGo.transform.position = leftPos;
				rightGo.transform.position = rightPos;
				go.transform.position = leftPos;
			}

			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			MoveBetweenPointsInteractable interactable = go.AddComponent<MoveBetweenPointsInteractable>();
			SetField(interactable, "<Outline>k__BackingField", outline);
			interactable._leftPoint = leftGo.transform;
			interactable._rightPoint = rightGo.transform;
			return interactable;
		}

		private InsertInteractable CreateInsertInteractable(
			string name,
			Vector3 leftLocalPos,
			Vector3 rightLocalPos,
			Vector3 baseLocalPos,
			out GameObject parentHolder)
		{
			parentHolder = CreateTrackedGameObject($"{name}_Parent");

			GameObject go = CreateTrackedGameObject(name);
			go.transform.SetParent(parentHolder.transform, false);
			go.transform.localPosition = baseLocalPos;

			GameObject leftGo = CreateTrackedGameObject($"{name}_RemovePoint");
			leftGo.transform.SetParent(parentHolder.transform, false);
			leftGo.transform.localPosition = leftLocalPos;

			GameObject rightGo = CreateTrackedGameObject($"{name}_InsertPoint");
			rightGo.transform.SetParent(parentHolder.transform, false);
			rightGo.transform.localPosition = rightLocalPos;

			GameObject baseGo = CreateTrackedGameObject($"{name}_BasePoint");
			baseGo.transform.SetParent(parentHolder.transform, false);
			baseGo.transform.localPosition = baseLocalPos;

			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			InsertInteractable insert = go.AddComponent<InsertInteractable>();
			SetField(insert, "<Outline>k__BackingField", outline);
			SetField(insert, "<Clicked>k__BackingField", new UnityEvent());
			insert._leftPoint = leftGo.transform;
			insert._rightPoint = rightGo.transform;
			insert._basePoint = baseGo.transform;
			insert._buttonMode = true;
			return insert;
		}

		private Component CreateInfiniteRotatePart(string name, Vector3 exitAxis, Transform parent = null)
		{
			GameObject go = CreateTrackedGameObject(name);
			if (parent != null)
			{
				go.transform.SetParent(parent, false);
			}

			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component rotPart = go.AddComponent(InfiniteRotateInteractableType);
			SetField(rotPart, "<Outline>k__BackingField", outline);
			SetField(rotPart, "<ExitAxis>k__BackingField", exitAxis);
			go.transform.localRotation = Quaternion.identity;
			return rotPart;
		}

		private Component CreateInteractableButton(string name, out UnityEvent clickedEvent)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component button = go.AddComponent(InteractableButtonType);
			clickedEvent = new UnityEvent();
			SetField(button, "<Outline>k__BackingField", outline);
			SetField(button, "<Clicked>k__BackingField", clickedEvent);
			return button;
		}

		#endregion

		#region Lab 1 Fixtures & Tests

		private struct Lab1StationRig
		{
			public CarriageStation Station;
			public Lab1Calculation Calculator;
			public MoveBetweenPointsInteractable Piston;
			public MoveBetweenPointsInteractable LongCarriage;
			public MoveBetweenPointsInteractable CrossCarriage;
			public TextMeshProUGUI CrossText;
			public TextMeshProUGUI LongText;
			public TextMeshProUGUI PistonText;
		}

		private Lab1StationRig CreateLab1StationRig()
		{
			GameObject root = CreateTrackedGameObject("Lab1StationRoot");
			CarriageStation station = root.AddComponent<CarriageStation>();
			Lab1Calculation calc = root.AddComponent<Lab1Calculation>();

			// Match Lab1.unity geometry:
			// - piston world Z travel: 0.070 m (starting at non-zero origin 0.1465 m to verify offset subtraction)
			// - long carriage local Z travel: 0.172 * 3 = 0.516 units (CarriageStation divides by 3)
			// - cross carriage world X travel: 0.023 * 5 = 0.115 units (CarriageStation divides by 5)
			MoveBetweenPointsInteractable piston = CreateMoveBetweenPoints(
				"Lab1Piston",
				new Vector3(0f, 0f, 0.1465f),
				new Vector3(0f, 0f, 0.1465f + (float)Lab1Math.MaxPistonOffsetMeters));

			GameObject longParent = CreateTrackedGameObject("LongCarriageParent");
			MoveBetweenPointsInteractable longCarriage = CreateMoveBetweenPoints(
				"LongCarriage",
				new Vector3(0f, 0f, 0.100f),
				new Vector3(0f, 0f, 0.100f + (float)Lab1Math.MaxLongitudinalCarriageOffsetMeters * LongCarriageSceneScale),
				parent: longParent.transform,
				useLocalPositions: true);

			MoveBetweenPointsInteractable crossCarriage = CreateMoveBetweenPoints(
				"CrossCarriage",
				new Vector3(-0.250f, 0f, 0f),
				new Vector3(-0.250f + (float)Lab1Math.MaxTransverseCarriageOffsetMeters * CrossCarriageSceneScale, 0f, 0f));

			TextMeshProUGUI crossText = CreateText("CrossOffsetText");
			TextMeshProUGUI longText = CreateText("LongOffsetText");
			TextMeshProUGUI pistonText = CreateText("PistonOffsetText");

			SetField(station, "_piston", piston);
			station._longCarriage = longCarriage;
			station._crossCarriage = crossCarriage;
			SetField(station, "_calculator", calc);
			SetField(station, "ConstDistFromLongToPiston", (float)Lab1Math.LongitudinalSlotBaseOffsetMeters);
			SetField(station, "ConstDistFromCrossToPiston", (float)Lab1Math.TransverseSlotBaseOffsetMeters);
			station.ConstStandWidth = (float)Lab1Math.WaveguideWidthMeters;
			SetField(station, "crossOffsetText", crossText);
			SetField(station, "longOffsetText", longText);
			SetField(station, "pistonOffsetText", pistonText);

			SetField(calc, "_carriageStation", station);
			SetField(calc, "waveSpeed", (float)Lab1Math.SpeedOfLight);

			calc.Init();
			station.Init();

			return new Lab1StationRig
			{
				Station = station,
				Calculator = calc,
				Piston = piston,
				LongCarriage = longCarriage,
				CrossCarriage = crossCarriage,
				CrossText = crossText,
				LongText = longText,
				PistonText = pistonText
			};
		}

		[Test]
		public void Lab1_CarriageStation_Init_CentersSlidersInMetersAndFormatsReadoutsInMillimeters()
		{
			Lab1StationRig rig = CreateLab1StationRig();

			// Init() calls SetDefaultPosition(0.5f) on piston, longCarriage, crossCarriage
			rig.Station.Update();

			Assert.AreEqual(35f.ToString("0.00"), rig.PistonText.text);
			Assert.AreEqual(86f.ToString("0.00"), rig.LongText.text);
			Assert.AreEqual(11.5f.ToString("0.00"), rig.CrossText.text);

			// With no probe inserted, x = 0, z = 0 and CalculateValue = 0
			Assert.AreEqual(0f, GetField<float>(rig.Calculator, "xDistance"), PositionTol);
			Assert.AreEqual(0f, GetField<float>(rig.Calculator, "zDistance"), PositionTol);
			Assert.AreEqual(0f, rig.Calculator.CalculateValue(1.5f, 9000f), SignalTol);
		}

		[Test]
		public void Lab1_CarriageStation_LongitudinalSlot_SendsMetersAndMatchesLab1MathForPinAndLoop()
		{
			Lab1StationRig rig = CreateLab1StationRig();
			rig.Station.crossInsert = false;
			rig.Station.longInsert = true;

			float[] pistonOffsetsM = { 0f, 0.018f, 0.035f, 0.070f };
			float[] longOffsetsM = { 0f, 0.045f, 0.086f, 0.172f };
			float[] frequenciesMHz = { 8000f, 9000f, 10000f };
			const float powerFactor = 1.4f;

			for (int i = 0; i < pistonOffsetsM.Length; i++)
			{
				float zKz = pistonOffsetsM[i];
				float zPrsh = longOffsetsM[i];

				rig.Piston.transform.position = rig.Piston._leftPoint.position + new Vector3(0f, 0f, zKz);
				rig.LongCarriage.transform.localPosition =
					rig.LongCarriage._leftPoint.localPosition + new Vector3(0f, 0f, zPrsh * LongCarriageSceneScale);

				float expectedZ = zKz + zPrsh + (float)Lab1Math.LongitudinalSlotBaseOffsetMeters;

				foreach (bool isLoop in new[] { false, true })
				{
					rig.Station.loopInsert = isLoop;
					rig.Station.Update();

					// Verify meters sent to Lab1Calculation (NOT millimeters!)
					float sentX = GetField<float>(rig.Calculator, "xDistance");
					float sentZ = GetField<float>(rig.Calculator, "zDistance");
					Assert.AreEqual(1f, sentX, PositionTol, "Longitudinal slot sends x = 1f");
					Assert.AreEqual(expectedZ, sentZ, PositionTol, $"Longitudinal z mismatch for z_kz={zKz}, z_prsh={zPrsh}");
					Assert.Less(sentZ, 1f, "zDistance must be in meters (< 1 m), not millimeters.");

					// Verify UI displays millimeters while physics receives meters
					Assert.AreEqual((zKz * 1000f).ToString("0.00"), rig.PistonText.text);
					Assert.AreEqual((zPrsh * 1000f).ToString("0.00"), rig.LongText.text);

					Lab1ProbeType probeType = isLoop ? Lab1ProbeType.Loop : Lab1ProbeType.Pin;
					foreach (float freqMHz in frequenciesMHz)
					{
						float actual = rig.Calculator.CalculateValue(powerFactor, freqMHz);
						double expected = Lab1Math.CalculateSquaredSignalTerm(
							powerFactor,
							freqMHz,
							Lab1SlotType.Longitudinal,
							probeType,
							1.0,
							Lab1Math.CalculateLongitudinalZ(zKz, zPrsh));

						Assert.AreEqual((float)expected, actual, SignalTol,
							$"Longitudinal {(isLoop ? "Loop" : "Pin")} mismatch at f={freqMHz}, z_kz={zKz}, z_prsh={zPrsh}");
					}
				}
			}

			// Verify pin/loop standing-wave quadrature at non-trivial position: pin + loop = powerFactor^2
			rig.Piston.transform.position = rig.Piston._leftPoint.position + new Vector3(0f, 0f, 0.027f);
			rig.LongCarriage.transform.localPosition =
				rig.LongCarriage._leftPoint.localPosition + new Vector3(0f, 0f, 0.063f * LongCarriageSceneScale);

			rig.Station.loopInsert = false;
			rig.Station.Update();
			float pinVal = rig.Calculator.CalculateValue(powerFactor, 9000f);

			rig.Station.loopInsert = true;
			rig.Station.Update();
			float loopVal = rig.Calculator.CalculateValue(powerFactor, 9000f);

			Assert.AreEqual(powerFactor * powerFactor, pinVal + loopVal, SignalTol);
		}

		[Test]
		public void Lab1_CarriageStation_TransverseSlot_SendsMetersNoMmMismatchAndMatchesLab1Math()
		{
			Lab1StationRig rig = CreateLab1StationRig();
			rig.Station.crossInsert = true;
			rig.Station.longInsert = false;

			float[] pistonOffsetsM = { 0f, 0.022f, 0.035f, 0.070f };
			float[] crossOffsetsM = { 0f, 0.00575f, 0.0115f, 0.023f };
			const float freqMHz = 9000f;
			const float powerFactor = 1.6f;

			for (int i = 0; i < pistonOffsetsM.Length; i++)
			{
				float zKz = pistonOffsetsM[i];
				float xMeters = crossOffsetsM[i];

				rig.Piston.transform.position = rig.Piston._leftPoint.position + new Vector3(0f, 0f, zKz);
				rig.CrossCarriage.transform.position =
					rig.CrossCarriage._leftPoint.position + new Vector3(xMeters * CrossCarriageSceneScale, 0f, 0f);

				float expectedZ = zKz + (float)Lab1Math.TransverseSlotBaseOffsetMeters;

				foreach (bool isLoop in new[] { false, true })
				{
					rig.Station.loopInsert = isLoop;
					rig.Station.Update();

					// Verify meters sent to Lab1Calculation: x in [0, 0.023] m, z = z_kz + 0.421 m
					float sentX = GetField<float>(rig.Calculator, "xDistance");
					float sentZ = GetField<float>(rig.Calculator, "zDistance");
					Assert.AreEqual(xMeters, sentX, PositionTol, $"Transverse x mismatch for x={xMeters}");
					Assert.AreEqual(expectedZ, sentZ, PositionTol, $"Transverse z mismatch for z_kz={zKz}");
					Assert.GreaterOrEqual(sentX, 0f);
					Assert.LessOrEqual(sentX, (float)Lab1Math.WaveguideWidthMeters + PositionTol);

					// Verify UI displays millimeters while physics receives meters
					Assert.AreEqual((xMeters * 1000f).ToString("0.00"), rig.CrossText.text);
					Assert.AreEqual((zKz * 1000f).ToString("0.00"), rig.PistonText.text);

					Lab1ProbeType probeType = isLoop ? Lab1ProbeType.Loop : Lab1ProbeType.Pin;
					float actual = rig.Calculator.CalculateValue(powerFactor, freqMHz);
					double expected = Lab1Math.CalculateSquaredSignalTerm(
						powerFactor,
						freqMHz,
						Lab1SlotType.Transverse,
						probeType,
						xMeters,
						Lab1Math.CalculateTransverseZ(zKz));

					Assert.AreEqual((float)expected, actual, SignalTol,
						$"Transverse {(isLoop ? "Loop" : "Pin")} mismatch at x={xMeters}, z_kz={zKz}");
				}
			}

			// Explicit anti-mm/m-mismatch check at waveguide center x = a/2 = 0.0115 m (11.5 mm):
			// At x = a/2, Pin has |sin(pi/2)| = 1 (maximum), Loop has |cos(pi/2)| = 0 (exact node).
			double lambdaG = Lab1Math.CalculateWaveguideWavelengthFromMHz(freqMHz);
			float zAntinodeKz = (float)(Math.Ceiling((0.421 / (lambdaG * 0.5)) - 0.5) * (lambdaG * 0.5) + lambdaG * 0.25 - 0.421);
			Assert.GreaterOrEqual(zAntinodeKz, 0f);
			Assert.LessOrEqual(zAntinodeKz, (float)Lab1Math.MaxPistonOffsetMeters);

			rig.Piston.transform.position = rig.Piston._leftPoint.position + new Vector3(0f, 0f, zAntinodeKz);
			rig.CrossCarriage.transform.position =
				rig.CrossCarriage._leftPoint.position + new Vector3(0.0115f * CrossCarriageSceneScale, 0f, 0f);

			rig.Station.loopInsert = false;
			rig.Station.Update();
			Assert.AreEqual(powerFactor * powerFactor, rig.Calculator.CalculateValue(powerFactor, freqMHz), 1e-3f,
				"Pin at transverse center (x = 0.0115 m) and z antinode must reach full n_g^2.");

			rig.Station.loopInsert = true;
			rig.Station.Update();
			Assert.AreEqual(0f, rig.Calculator.CalculateValue(powerFactor, freqMHz), 1e-3f,
				"Loop at transverse center (x = 0.0115 m) must sit at exact field node 0.");
		}

		[Test]
		public void Lab1_InsertableWaveguidesController_AndUIViews_SwitchSlotAndProbeFlagsIntoLab1Calculation()
		{
			Lab1StationRig rig = CreateLab1StationRig();
			InputController inputController = CreateRegisteredInputController();
			CreateRegisteredRoutineService();

			// Build InsertUIView
			GameObject insertViewGo = CreateTrackedGameObject("InsertUIView");
			InsertUIView insertUiView = insertViewGo.AddComponent<InsertUIView>();
			Button backButton = CreateButton("InsertBackButton");
			Button longButton = CreateButton("InsertLongButton");
			Button crossButton = CreateButton("InsertCrossButton");
			GameObject dropdownGo = CreateTrackedGameObject("InsertTypeDropdown");
			TMP_Dropdown dropdown = dropdownGo.AddComponent<TMP_Dropdown>();
			dropdown.captionText = CreateText("DropdownCaption");
			dropdown.options = new List<TMP_Dropdown.OptionData>
			{
				new TMP_Dropdown.OptionData("Штырь"),
				new TMP_Dropdown.OptionData("Петля")
			};

			SetField(insertUiView, "_backButton", backButton);
			SetField(insertUiView, "_longButton", longButton);
			SetField(insertUiView, "_crossButton", crossButton);
			SetField(insertUiView, "_insertTypeDropdown", dropdown);
			SetField(insertUiView, "_carriageStation", rig.Station);
			insertViewGo.SetActive(false);

			// Build RemoveInsertUIView
			GameObject removeViewGo = CreateTrackedGameObject("RemoveInsertUIView");
			RemoveInsertUIView removeUiView = removeViewGo.AddComponent<RemoveInsertUIView>();
			Button removeButton = CreateButton("RemoveInsertButton");
			SetField(removeUiView, "_button", removeButton);
			removeViewGo.SetActive(false);

			// Build InsertableWaveguidesController
			GameObject controllerGo = CreateTrackedGameObject("InsertableWaveguidesController");
			InsertableWaveguidesController controller = controllerGo.AddComponent<InsertableWaveguidesController>();

			Transform insertPos = CreateTrackedGameObject("InsertRestPos").transform;
			Transform midpointA = CreateTrackedGameObject("MidpointA").transform;
			Transform midpointB = CreateTrackedGameObject("MidpointB").transform;
			GameObject movingBody = CreateTrackedGameObject("MovingProbeBody");
			insertPos.position = new Vector3(0f, 1f, 0f);
			midpointA.position = new Vector3(0f, 1.5f, 0.2f);
			midpointB.position = new Vector3(0f, 1.5f, 0.5f);
			movingBody.transform.position = insertPos.position;

			Component selectButton = CreateInteractableButton("SelectWaveguidesButton", out UnityEvent selectClicked);

			SetField(controller, "_carriageStation", rig.Station);
			SetField(controller, "_insertUiView", insertUiView);
			SetField(controller, "_removeInsertUIView", removeUiView);
			SetField(controller, "_insertPosition", insertPos);
			SetField(controller, "_movingBody", movingBody);
			SetField(controller, "_selectWaveguidesButton", selectButton);
			SetField(controller, "_midpointA", midpointA);
			SetField(controller, "_midpointB", midpointB);
			SetField(controller, "_moveDuration", 0f);
			SetField(controller, "_rotateDuration", 0f);

			controller.Init();

			// 1. Clicking select button opens InsertUIView
			Assert.IsFalse(insertViewGo.activeSelf);
			selectClicked.Invoke();
			Assert.IsTrue(insertViewGo.activeSelf);

			// 2. Back button closes InsertUIView and unblocks input
			inputController.BlockUserInput(true);
			Assert.IsTrue(inputController.IsUserInputBlocked);
			backButton.onClick.Invoke();
			Assert.IsFalse(insertViewGo.activeSelf);
			Assert.IsFalse(inputController.IsUserInputBlocked);

			// 3. Dropdown switches loopInsert (0 = Pin, 1 = Loop)
			dropdown.value = 1;
			Assert.IsTrue(rig.Station.loopInsert, "Dropdown index 1 must select loop probe.");
			dropdown.value = 0;
			Assert.IsFalse(rig.Station.loopInsert, "Dropdown index 0 must select pin probe.");

			// 4. Insert into longitudinal slot via CurvedMovementAnimation
			insertViewGo.SetActive(true);
			Vector3 longEnd = rig.LongCarriage.transform.position + new Vector3(0f, 0.67f, 0.3f);
			IEnumerator longRoutine = (IEnumerator)InvokeMethod(
				controller,
				"CurvedMovementAnimation",
				insertPos.position,
				midpointA.position,
				midpointB.position,
				longEnd,
				rig.LongCarriage.transform,
				true,
				false);
			DrainCoroutine(longRoutine);

			Assert.IsFalse(insertViewGo.activeSelf);
			Assert.IsTrue(removeViewGo.activeSelf);
			Assert.IsTrue(rig.Station.longInsert);
			Assert.IsFalse(rig.Station.crossInsert);
			Assert.AreSame(rig.LongCarriage.transform, movingBody.transform.parent);
			Assert.AreEqual(longEnd, movingBody.transform.position);

			// While inserted, clicking select button must NOT re-open InsertUIView (listeners cleared)
			selectClicked.Invoke();
			Assert.IsFalse(insertViewGo.activeSelf);

			// Verify Lab1Calculation computes Longitudinal + Pin, then Longitudinal + Loop
			rig.Station.Update();
			double expectedLongPin = Lab1Math.CalculateSquaredSignalTerm(
				1.2, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 1.0,
				Lab1Math.CalculateLongitudinalZ(0.035, 0.086));
			Assert.AreEqual((float)expectedLongPin, rig.Calculator.CalculateValue(1.2f, 9000f), SignalTol);

			dropdown.value = 1;
			rig.Station.Update();
			double expectedLongLoop = Lab1Math.CalculateSquaredSignalTerm(
				1.2, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Loop, 1.0,
				Lab1Math.CalculateLongitudinalZ(0.035, 0.086));
			Assert.AreEqual((float)expectedLongLoop, rig.Calculator.CalculateValue(1.2f, 9000f), SignalTol);

			// 5. Remove probe via CurvedMovementAnimation
			IEnumerator removeRoutine = (IEnumerator)InvokeMethod(
				controller,
				"CurvedMovementAnimation",
				longEnd,
				midpointB.position,
				midpointA.position,
				insertPos.position,
				controllerGo.transform,
				false,
				false);
			DrainCoroutine(removeRoutine);

			Assert.IsFalse(removeViewGo.activeSelf);
			Assert.IsFalse(rig.Station.longInsert);
			Assert.IsFalse(rig.Station.crossInsert);
			Assert.AreSame(controllerGo.transform, movingBody.transform.parent);

			// Select button listener must be restored after removal
			selectClicked.Invoke();
			Assert.IsTrue(insertViewGo.activeSelf);

			rig.Station.Update();
			Assert.AreEqual(0f, rig.Calculator.CalculateValue(1.2f, 9000f), SignalTol);

			// 6. Insert into transverse slot via CurvedMovementAnimation
			Vector3 crossEnd = rig.CrossCarriage.transform.position + new Vector3(0f, 0.67f, -0.94f);
			IEnumerator crossRoutine = (IEnumerator)InvokeMethod(
				controller,
				"CurvedMovementAnimation",
				insertPos.position,
				midpointA.position,
				midpointB.position,
				crossEnd,
				rig.CrossCarriage.transform,
				true,
				true);
			DrainCoroutine(crossRoutine);

			Assert.IsTrue(rig.Station.crossInsert);
			Assert.IsFalse(rig.Station.longInsert);
			Assert.AreSame(rig.CrossCarriage.transform, movingBody.transform.parent);

			// Verify Transverse + Loop (dropdown still at 1 -> x = 0.0115 m is center node!) and Transverse + Pin
			rig.Station.Update();
			double expectedCrossLoop = Lab1Math.CalculateSquaredSignalTerm(
				1.2, 9000.0, Lab1SlotType.Transverse, Lab1ProbeType.Loop, 0.0115,
				Lab1Math.CalculateTransverseZ(0.035));
			Assert.AreEqual((float)expectedCrossLoop, rig.Calculator.CalculateValue(1.2f, 9000f), SignalTol);

			dropdown.value = 0;
			rig.Station.Update();
			double expectedCrossPin = Lab1Math.CalculateSquaredSignalTerm(
				1.2, 9000.0, Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0115,
				Lab1Math.CalculateTransverseZ(0.035));
			Assert.AreEqual((float)expectedCrossPin, rig.Calculator.CalculateValue(1.2f, 9000f), SignalTol);
		}

		[Test]
		public void Lab1_XRInsertableController_ConnectAndDisconnect_UpdatesFlagsAndLab1Calculation()
		{
			Lab1StationRig rig = CreateLab1StationRig();

			// Place cross carriage off-center (x = 0.006 m) so both Pin and Loop are non-zero
			rig.CrossCarriage.transform.position =
				rig.CrossCarriage._leftPoint.position + new Vector3(0.006f * CrossCarriageSceneScale, 0f, 0f);

			GameObject xrProbeGo = CreateTrackedGameObject("XRProbe");
			ParentConstraint constraint = xrProbeGo.AddComponent<ParentConstraint>();
			XR_InsertableController xrController = xrProbeGo.AddComponent<XR_InsertableController>();
			xrController.parentConstraint = constraint;
			SetField(xrController, "station", rig.Station);
			SetField(xrController, "loopInsert", true);

			GameObject crossSocketGo = CreateTrackedGameObject("CrossSocket");
			BoxCollider crossCollider = crossSocketGo.AddComponent<BoxCollider>();
			crossCollider.includeLayers = LayerMask.GetMask("Cross");

			GameObject longSocketGo = CreateTrackedGameObject("LongSocket");
			BoxCollider longCollider = longSocketGo.AddComponent<BoxCollider>();
			longCollider.includeLayers = LayerMask.GetMask("Long");

			// Connect to Cross slot with loop probe
			xrController.connectorPoint = crossCollider;
			xrController.Connect();
			Assert.IsTrue(rig.Station.crossInsert);
			Assert.IsFalse(rig.Station.longInsert);
			Assert.IsTrue(rig.Station.loopInsert);

			rig.Station.Update();
			double expectedCrossLoop = Lab1Math.CalculateSquaredSignalTerm(
				1.3, 9000.0, Lab1SlotType.Transverse, Lab1ProbeType.Loop, 0.006,
				Lab1Math.CalculateTransverseZ(0.035));
			Assert.AreEqual((float)expectedCrossLoop, rig.Calculator.CalculateValue(1.3f, 9000f), SignalTol);

			// Disconnect clears flags and zeroes signal
			xrController.Disconnect();
			Assert.IsFalse(rig.Station.crossInsert);
			Assert.IsFalse(rig.Station.longInsert);
			rig.Station.Update();
			Assert.AreEqual(0f, rig.Calculator.CalculateValue(1.3f, 9000f), SignalTol);

			// Connect to Long slot with pin probe
			SetField(xrController, "loopInsert", false);
			xrController.connectorPoint = longCollider;
			xrController.Connect();
			Assert.IsTrue(rig.Station.longInsert);
			Assert.IsFalse(rig.Station.crossInsert);
			Assert.IsFalse(rig.Station.loopInsert);

			rig.Station.Update();
			double expectedLongPin = Lab1Math.CalculateSquaredSignalTerm(
				1.3, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 1.0,
				Lab1Math.CalculateLongitudinalZ(0.035, 0.086));
			Assert.AreEqual((float)expectedLongPin, rig.Calculator.CalculateValue(1.3f, 9000f), SignalTol);
		}

		#endregion

		#region Lab 2 Fixtures & Tests

		private struct Lab2StationRig
		{
			public RotatableStation Station;
			public Lab2Calculation Calculator;
			public MoveBetweenPointsInteractable Piston;
			public Component RotatablePart;
			public Transform ModelParent;
			public TextMeshProUGUI PistonText;
			public TextMeshProUGUI RotationText;
			public ConnectorChoiceUIVIew ConnectorUiView;
			public Button SmoothButton;
			public Button SteppedButton;
			public Button BackButton;
			public InsertInteractable SmoothConnector;
			public InsertInteractable SteppedConnector;
			public GameObject SmoothParent;
			public GameObject SteppedParent;
			public CinemachineVirtualCamera VirtualCamera;
			public InputController InputController;
			public RoutineService RoutineService;
		}

		private Lab2StationRig CreateLab2StationRig(bool initComponents = true)
		{
			InputController inputController = CreateRegisteredInputController();
			RoutineService routineService = CreateRegisteredRoutineService();

			GameObject root = CreateTrackedGameObject("Lab2StationRoot");
			RotatableStation station = root.AddComponent<RotatableStation>();
			Lab2Calculation calc = root.AddComponent<Lab2Calculation>();

			// Match Lab2.unity world geometry: LeftPos.z = 0.1465 m, RightPos.z = 0.2165 m (stroke = 0.070 m)
			MoveBetweenPointsInteractable piston = CreateMoveBetweenPoints(
				"Lab2Piston",
				new Vector3(-9.648f, 1.910f, 0.1465f),
				new Vector3(-9.648f, 1.910f, 0.1465f + (float)Lab2Math.MaxPistonOffset));

			// Match Lab2.unity Model parent with 180 deg Y rotation and RotatablePart ExitAxis = (0, 0, 1)
			GameObject modelParent = CreateTrackedGameObject("Lab2ModelParent");
			modelParent.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
			Component rotPart = CreateInfiniteRotatePart("RotatablePart", Vector3.forward, modelParent.transform);

			TextMeshProUGUI pistonText = CreateText("Lab2PistonText");
			TextMeshProUGUI rotationText = CreateText("Lab2RotationText");

			// ConnectorChoiceUIVIew
			GameObject uiViewGo = CreateTrackedGameObject("ConnectorChoiceUIView");
			ConnectorChoiceUIVIew uiView = uiViewGo.AddComponent<ConnectorChoiceUIVIew>();
			Button backButton = CreateButton("ConnectorBackButton");
			Button smoothButton = CreateButton("SmoothConnectorButton");
			Button steppedButton = CreateButton("SteppedConnectorButton");
			SetField(uiView, "_backButton", backButton);
			SetField(uiView, "_smoothButton", smoothButton);
			SetField(uiView, "_steppedButton", steppedButton);
			uiViewGo.SetActive(false);

			// Smooth and Stepped InsertInteractable connectors matching Lab2.unity hierarchy
			InsertInteractable smoothConnector = CreateInsertInteractable(
				"SmoothConnector",
				new Vector3(0f, 1f, 4f),
				new Vector3(0f, 1f, 0f),
				Vector3.zero,
				out GameObject smoothParent);

			InsertInteractable steppedConnector = CreateInsertInteractable(
				"SteppedConnector",
				new Vector3(1f, 0f, 4f),
				new Vector3(1f, 0f, 0f),
				Vector3.zero,
				out GameObject steppedParent);

			smoothParent.SetActive(true);
			steppedParent.SetActive(false);

			GameObject vcamGo = CreateTrackedGameObject("Lab2VirtualCamera");
			CinemachineVirtualCamera vcam = vcamGo.AddComponent<CinemachineVirtualCamera>();
			vcamGo.SetActive(false);

			SetField(station, "_piston", piston);
			SetField(station, "_pistonText", pistonText);
			SetField(station, "_rotatablePart", rotPart);
			SetField(station, "_rotationText", rotationText);
			SetField(station, "_calculator", calc);
			SetField(station, "_connectorUiView", uiView);
			SetField(station, "_smoothConnectorButton", smoothConnector);
			SetField(station, "_steppedConnectorButton", steppedConnector);
			SetField(station, "_virtualCamera", vcam);

			SetField(calc, "_rotatableStation", station);
			SetField(calc, "waveSpeed", (float)Lab2Math.SpeedOfLight);
			SetField(calc, "waveSupression", (float)Lab2Math.DefaultH11Suppression);
			SetField(calc, "waveguideRadius", (float)Lab2Math.DefaultWaveguideRadius);
			SetField(calc, "basePistonOffset", (float)Lab2Math.DefaultProbeOffset);

			if (initComponents)
			{
				calc.Init();
				station.Init();
			}

			return new Lab2StationRig
			{
				Station = station,
				Calculator = calc,
				Piston = piston,
				RotatablePart = rotPart,
				ModelParent = modelParent.transform,
				PistonText = pistonText,
				RotationText = rotationText,
				ConnectorUiView = uiView,
				SmoothButton = smoothButton,
				SteppedButton = steppedButton,
				BackButton = backButton,
				SmoothConnector = smoothConnector,
				SteppedConnector = steppedConnector,
				SmoothParent = smoothParent,
				SteppedParent = steppedParent,
				VirtualCamera = vcam,
				InputController = inputController,
				RoutineService = routineService
			};
		}

		[Test]
		public void Lab2_RotatableStation_Init_SetsMidpointMetersSmoothDefaultAndServices()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);

			// Piston starts at t = 0.5 -> z_kz = 0.035 m (35.00 mm)
			Assert.AreEqual(0.035f, rig.Station.GetPistonOffset(), PositionTol);
			Assert.AreEqual(0f, rig.Station.GetRotation(), AngleTol);
			Assert.AreSame(rig.SmoothConnector, rig.Station._currentInsert);
			Assert.IsTrue(rig.Calculator._isConnectionSmooth);
			Assert.AreSame(rig.InputController, GetField<InputController>(rig.Station, "_inputController"));
			Assert.AreSame(rig.RoutineService, GetField<RoutineService>(rig.Station, "_routines"));

			// Update() formats piston in mm ("0.00") and rounded angle in degrees
			InvokeMethod(rig.Station, "Update");
			Assert.AreEqual(35f.ToString("0.00"), rig.PistonText.text);
			Assert.AreEqual("0", rig.RotationText.text);
		}

		[Test]
		public void Lab2_RotatableStation_GetPistonOffset_ReturnsMeters0To0070_NoDoubleBaseOffsetOrMmMismatch()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);

			float[] expectedOffsetsMeters = { 0f, 0.0175f, 0.035f, 0.0525f, 0.070f };
			for (int i = 0; i < expectedOffsetsMeters.Length; i++)
			{
				float t = i / 4f;
				rig.Piston.SetDefaultPosition(t);

				float actualMeters = rig.Station.GetPistonOffset();
				Assert.AreEqual(expectedOffsetsMeters[i], actualMeters, PositionTol, $"Piston offset mismatch at t={t}");
				Assert.GreaterOrEqual(actualMeters, (float)Lab2Math.MinPistonOffset - PositionTol);
				Assert.LessOrEqual(actualMeters, (float)Lab2Math.MaxPistonOffset + PositionTol);

				InvokeMethod(rig.Station, "Update");
				Assert.AreEqual((expectedOffsetsMeters[i] * 1000f).ToString("0.00"), rig.PistonText.text);
			}

			// Verify sign-safe distance when left/right span across Z = 0
			rig.Piston._leftPoint.position = new Vector3(0f, 0f, -0.020f);
			rig.Piston._rightPoint.position = new Vector3(0f, 0f, 0.050f);
			rig.Piston.SetDefaultPosition(0.5f); // z = +0.015 -> offset from -0.020 is 0.035 m
			Assert.AreEqual(0.035f, rig.Station.GetPistonOffset(), PositionTol);

			// Verify Lab2Calculation adds basePistonOffset (0.12 m) ONCE (no double 0.12 m addition and no mm mismatch)
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			rig.Calculator._isConnectionSmooth = true;

			float calcSignal = rig.Calculator.CalculateValue(1.5f, 9000f);
			double expectedSingleOffset = Lab2Math.CalculateSquaredSignal(
				1.5, 9000.0, pistonOffsetMeters: 0.035, angleDegrees: 90.0, isSmoothTransition: true, probeOffsetMeters: 0.12);
			double wrongDoubleOffset = Lab2Math.CalculateSquaredSignal(
				1.5, 9000.0, pistonOffsetMeters: 0.035, angleDegrees: 90.0, isSmoothTransition: true, probeOffsetMeters: 0.24);
			double wrongMmOffset = Lab2Math.CalculateSquaredSignal(
				1.5, 9000.0, pistonOffsetMeters: 35.0, angleDegrees: 90.0, isSmoothTransition: true, probeOffsetMeters: 0.12);

			Assert.AreEqual((float)expectedSingleOffset, calcSignal, SignalTol);
			Assert.Greater(Mathf.Abs((float)wrongDoubleOffset - calcSignal), 1e-2f,
				"GetPistonOffset() must NOT double-add basePistonOffset (0.12 m).");
			Assert.Greater(Mathf.Abs((float)wrongMmOffset - calcSignal), 1e-2f,
				"GetPistonOffset() must return meters, not millimeters.");
		}

		[Test]
		public void Lab2_RotatableStation_GetRotation_ReturnsDegrees0To360_WithSceneParentRotation()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);

			float[] testAngles = { 0f, 15f, 30f, 45f, 90f, 135f, 180f, 225f, 270f, 315f, 359f };
			foreach (float deg in testAngles)
			{
				rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, deg);
				float actualDeg = rig.Station.GetRotation();
				Assert.AreEqual(deg, actualDeg, AngleTol, $"Rotation degree mismatch at {deg} deg");

				InvokeMethod(rig.Station, "Update");
				Assert.AreEqual($"{MathF.Round(actualDeg)}", rig.RotationText.text);
			}

			// 360 deg wraps cleanly to 0 deg (use DeltaAngle to be immune to 0/360 float wrap)
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 360f);
			Assert.AreEqual(0f, Mathf.DeltaAngle(0f, rig.Station.GetRotation()), AngleTol);

			// Also verify without parent rotation (identity parent)
			rig.ModelParent.rotation = Quaternion.identity;
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 123.4f);
			Assert.AreEqual(123.4f, rig.Station.GetRotation(), 1e-2f);
			InvokeMethod(rig.Station, "Update");
			Assert.AreEqual("123", rig.RotationText.text);
		}

		[Test]
		public void Lab2_RotatableStation_ConnectorChoiceUI_SwitchesSmoothAndSteppedAndUpdatesLab2Calculation()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);
			rig.Piston.SetDefaultPosition(0.5f); // z_kz = 0.035 m
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

			// 1. Simulate removal completion: OnInsertMoved -> ChangingFinished -> FinishConnectorRemoving opens UI
			rig.SmoothConnector._removing = true;
			rig.ConnectorUiView.gameObject.SetActive(false);
			InvokeMethod(rig.Station, "OnInsertMoved");
			InvokeMethod(rig.SmoothConnector, "FinishChanging");

			Assert.IsFalse(rig.SmoothConnector._removing);
			Assert.IsTrue(rig.ConnectorUiView.gameObject.activeSelf);

			// 2. Click Stepped button on ConnectorChoiceUIVIew -> sets Lab2Calculation._isConnectionSmooth = false
			rig.SteppedButton.onClick.Invoke();

			Assert.IsFalse(rig.Calculator._isConnectionSmooth);
			Assert.IsTrue(rig.SteppedParent.activeSelf);
			Assert.IsFalse(rig.SmoothParent.activeSelf);
			Assert.IsFalse(rig.ConnectorUiView.gameObject.activeSelf);
			Assert.AreSame(rig.SteppedConnector, rig.Station._currentInsert);
			Assert.IsFalse(rig.SteppedConnector._buttonMode);
			Assert.IsFalse(rig.SteppedConnector._removing);
			Assert.AreSame(rig.SteppedConnector._rightPoint, rig.SteppedConnector._correctPoint);
			Assert.AreEqual(rig.SteppedConnector._leftPoint.position, rig.SteppedConnector.transform.position);

			float steppedSignal = rig.Calculator.CalculateValue(1.5f, 9000f);
			double expectedStepped = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, 0.035, 90.0, isSmoothTransition: false);
			Assert.AreEqual((float)expectedStepped, steppedSignal, SignalTol);

			// 3. Click Smooth button on ConnectorChoiceUIVIew -> sets Lab2Calculation._isConnectionSmooth = true
			rig.ConnectorUiView.gameObject.SetActive(true);
			rig.SmoothButton.onClick.Invoke();

			Assert.IsTrue(rig.Calculator._isConnectionSmooth);
			Assert.IsTrue(rig.SmoothParent.activeSelf);
			Assert.IsFalse(rig.SteppedParent.activeSelf);
			Assert.IsFalse(rig.ConnectorUiView.gameObject.activeSelf);
			Assert.AreSame(rig.SmoothConnector, rig.Station._currentInsert);
			Assert.IsFalse(rig.SmoothConnector._buttonMode);
			Assert.IsFalse(rig.SmoothConnector._removing);
			Assert.AreSame(rig.SmoothConnector._rightPoint, rig.SmoothConnector._correctPoint);
			Assert.AreEqual(rig.SmoothConnector._leftPoint.position, rig.SmoothConnector.transform.position);

			float smoothSignal = rig.Calculator.CalculateValue(1.5f, 9000f);
			double expectedSmooth = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, 0.035, 90.0, isSmoothTransition: true);
			Assert.AreEqual((float)expectedSmooth, smoothSignal, SignalTol);
			Assert.Greater(Mathf.Abs(steppedSignal - smoothSignal), 1e-2f,
				"Switching between smooth and stepped connectors must change Lab2Calculation output.");

			// 4. Back button hides UI, disables virtual camera, and unblocks user input
			rig.ConnectorUiView.gameObject.SetActive(true);
			rig.VirtualCamera.gameObject.SetActive(true);
			rig.InputController.BlockUserInput(true);

			rig.BackButton.onClick.Invoke();

			Assert.IsFalse(rig.ConnectorUiView.gameObject.activeSelf);
			Assert.IsFalse(rig.VirtualCamera.gameObject.activeSelf);
			Assert.IsFalse(rig.InputController.IsUserInputBlocked);
		}

		[Test]
		public void Lab2_RotatableStation_And_Lab2Calculation_FullPhysicsSweep_MatchesLab2Math()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);

			float[] frequenciesMHz = { 7500f, 9000f, 10000f };
			float[] pistonStepsT = { 0f, 0.3f, 0.5f, 0.8f, 1f };
			float[] anglesDeg = { 0f, 45f, 90f, 180f, 270f, 315f };
			const float powerFactor = 1.3f;

			foreach (bool isSmooth in new[] { true, false })
			{
				if (isSmooth)
				{
					rig.SmoothButton.onClick.Invoke();
				}
				else
				{
					rig.SteppedButton.onClick.Invoke();
				}

				Assert.AreEqual(isSmooth, rig.Calculator._isConnectionSmooth);

				foreach (float t in pistonStepsT)
				{
					rig.Piston.SetDefaultPosition(t);
					float pistonMeters = rig.Station.GetPistonOffset();
					Assert.AreEqual(t * (float)Lab2Math.MaxPistonOffset, pistonMeters, PositionTol);

					foreach (float deg in anglesDeg)
					{
						rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, deg);
						float actualDeg = rig.Station.GetRotation();
						Assert.AreEqual(deg, actualDeg, AngleTol);

						foreach (float freqMHz in frequenciesMHz)
						{
							float actual = rig.Calculator.CalculateValue(powerFactor, freqMHz);
							double expected = Lab2Math.CalculateSquaredSignal(
								powerFactor,
								freqMHz,
								pistonMeters,
								actualDeg,
								isSmoothTransition: isSmooth);

							Assert.IsFalse(float.IsNaN(actual) || float.IsInfinity(actual));
							Assert.AreEqual((float)expected, actual, SignalTol,
								$"Lab2 mismatch (smooth={isSmooth}, f={freqMHz} MHz, z_kz={pistonMeters:F4} m, phi={deg} deg)");
						}
					}
				}
			}

			// Verify key physical signatures at z_kz = 0.035 m, f = 9000 MHz:
			rig.Piston.SetDefaultPosition(0.5f);

			// Smooth: phi = 0° -> 0; phi = 90° and 270° -> identical squared H11 amplitude
			rig.SmoothButton.onClick.Invoke();
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			Assert.AreEqual(0f, rig.Calculator.CalculateValue(powerFactor, 9000f), SignalTol);

			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			float smooth90 = rig.Calculator.CalculateValue(powerFactor, 9000f);
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 270f);
			float smooth270 = rig.Calculator.CalculateValue(powerFactor, 9000f);
			Assert.AreEqual(smooth90, smooth270, SignalTol);

			// Stepped: phi = 0° -> non-zero E01; phi = 90° and 270° -> asymmetric interference
			rig.SteppedButton.onClick.Invoke();
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			float stepped0 = rig.Calculator.CalculateValue(powerFactor, 9000f);
			Assert.Greater(stepped0, 0.1f, "Stepped transition at 0 deg must still show E01 wave.");

			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			float stepped90 = rig.Calculator.CalculateValue(powerFactor, 9000f);
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 270f);
			float stepped270 = rig.Calculator.CalculateValue(powerFactor, 9000f);
			Assert.Greater(Mathf.Abs(stepped90 - stepped270), 1e-2f,
				"Stepped transition must exhibit asymmetric H11+E01 interference between 90 deg and 270 deg.");

			// Below E01 cutoff (7500 MHz) at 90 deg: E01 = 0, so stepped = (0.5)^2 * smooth = 0.25 * smooth
			rig.RotatablePart.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			float stepped7500 = rig.Calculator.CalculateValue(powerFactor, 7500f);
			rig.SmoothButton.onClick.Invoke();
			float smooth7500 = rig.Calculator.CalculateValue(powerFactor, 7500f);
			Assert.AreEqual(0.25f * smooth7500, stepped7500, SignalTol);
		}

		[Test]
		public void Lab2_RotatableStation_NullDependencies_DoNotThrow()
		{
			GameObject go = CreateTrackedGameObject("BareRotatableStation");
			RotatableStation station = go.AddComponent<RotatableStation>();

			Assert.DoesNotThrow(() =>
			{
				station.Init();
				InvokeMethod(station, "Update");
				Assert.AreEqual(0f, station.GetPistonOffset(), PositionTol);
				Assert.AreEqual(0f, station.GetRotation(), AngleTol);
			});
		}

		[Test]
		public void Lab1_CarriageStation_OffsetsRemainExactUnderWorldTranslationAndRotation()
		{
			// Build Lab1.unity-matched hierarchy under a movable/rotatable Stand parent
			GameObject stand = CreateTrackedGameObject("Lab1MovableStand");
			CarriageStation station = stand.AddComponent<CarriageStation>();
			Lab1Calculation calc = stand.AddComponent<Lab1Calculation>();

			MoveBetweenPointsInteractable piston = CreateMoveBetweenPoints(
				"StandPiston",
				new Vector3(-0.4347658f, 0.1087394f, -0.305f),
				new Vector3(-0.4347658f, 0.1087394f, -0.235f),
				parent: stand.transform,
				useLocalPositions: true);

			GameObject longHolder = CreateTrackedGameObject("LongHolder");
			longHolder.transform.SetParent(stand.transform, false);
			MoveBetweenPointsInteractable longCarriage = CreateMoveBetweenPoints(
				"StandLongCarriage",
				new Vector3(-0.4341927f, -0.329f, -2.018f),
				new Vector3(-0.4341927f, -0.329f, -1.502f),
				parent: longHolder.transform,
				useLocalPositions: true);

			MoveBetweenPointsInteractable crossCarriage = CreateMoveBetweenPoints(
				"StandCrossCarriage",
				new Vector3(-0.39f, -0.329f, -1.752309f),
				new Vector3(-0.505f, -0.329f, -1.752309f),
				parent: stand.transform,
				useLocalPositions: true);

			SetField(station, "_piston", piston);
			station._longCarriage = longCarriage;
			station._crossCarriage = crossCarriage;
			SetField(station, "_calculator", calc);
			SetField(station, "ConstDistFromLongToPiston", (float)Lab1Math.LongitudinalSlotBaseOffsetMeters);
			SetField(station, "ConstDistFromCrossToPiston", (float)Lab1Math.TransverseSlotBaseOffsetMeters);
			station.ConstStandWidth = (float)Lab1Math.WaveguideWidthMeters;

			SetField(calc, "_carriageStation", station);
			SetField(calc, "waveSpeed", (float)Lab1Math.SpeedOfLight);
			calc.Init();
			station.Init();

			Vector3[] standPositions =
			{
				Vector3.zero,
				new Vector3(-9.35f, 1.805f, 1.46f), // Lab1.unity actual world offset
				new Vector3(0.01f, -3.2f, -0.02f),  // Spanning across origin
				new Vector3(18.5f, 4.0f, -12.75f)
			};

			Quaternion[] standRotations =
			{
				Quaternion.identity,
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(0f, 180f, 0f),
				Quaternion.Euler(0f, 270f, 0f),
				Quaternion.Euler(25f, 90f, -15f)
			};

			const float tPiston = 0.4f; // 0.028 m
			const float tLong = 0.75f;  // 0.129 m
			const float tCross = 0.5f;  // 0.0115 m

			double expectedLongVal = Lab1Math.CalculateSquaredSignalTerm(
				1.4, 9000.0, Lab1SlotType.Longitudinal, Lab1ProbeType.Pin, 1.0,
				Lab1Math.CalculateLongitudinalZ(0.028, 0.129));
			double expectedCrossVal = Lab1Math.CalculateSquaredSignalTerm(
				1.4, 9000.0, Lab1SlotType.Transverse, Lab1ProbeType.Pin, 0.0115,
				Lab1Math.CalculateTransverseZ(0.028));

			foreach (Vector3 pos in standPositions)
			{
				foreach (Quaternion rot in standRotations)
				{
					stand.transform.position = pos;
					stand.transform.rotation = rot;

					// Verify full [0, max] travel at each pose
					piston.SetDefaultPosition(0f);
					Assert.AreEqual(0f, (float)InvokeMethod(station, "GetPistonOffset"), PositionTol);
					piston.SetDefaultPosition(1f);
					Assert.AreEqual(0.070f, (float)InvokeMethod(station, "GetPistonOffset"), PositionTol);

					longCarriage.SetDefaultPosition(0f);
					Assert.AreEqual(0f, (float)InvokeMethod(station, "GetLongOffset"), PositionTol);
					longCarriage.SetDefaultPosition(1f);
					Assert.AreEqual(0.172f, (float)InvokeMethod(station, "GetLongOffset"), PositionTol);

					crossCarriage.SetDefaultPosition(0f);
					Assert.AreEqual(0f, (float)InvokeMethod(station, "GetCrossOffset"), PositionTol);
					crossCarriage.SetDefaultPosition(1f);
					Assert.AreEqual(0.023f, (float)InvokeMethod(station, "GetCrossOffset"), PositionTol);

					// Verify physics calculation is invariant under pose
					piston.SetDefaultPosition(tPiston);
					longCarriage.SetDefaultPosition(tLong);
					crossCarriage.SetDefaultPosition(tCross);

					// 32-bit float world-space matrix roundoff at |pos|~23 m (~2e-6 m) maps to ~2e-4 signal delta
					const float poseSignalTol = 5e-4f;
					station.longInsert = true;
					station.crossInsert = false;
					station.loopInsert = false;
					station.Update();
					Assert.AreEqual((float)expectedLongVal, calc.CalculateValue(1.4f, 9000f), poseSignalTol,
						$"Longitudinal signal varied at pos={pos}, rot={rot.eulerAngles}");

					station.longInsert = false;
					station.crossInsert = true;
					station.Update();
					Assert.AreEqual((float)expectedCrossVal, calc.CalculateValue(1.4f, 9000f), poseSignalTol,
						$"Transverse signal varied at pos={pos}, rot={rot.eulerAngles}");
				}
			}
		}

		[Test]
		public void Lab1_CarriageStation_InitAndUpdate_WithNullSlidersOrMissingPoints_DoesNotThrow()
		{
			GameObject root = CreateTrackedGameObject("BareCarriageStation");
			CarriageStation station = root.AddComponent<CarriageStation>();
			TextMeshProUGUI pistonText = CreateText("BarePistonText");
			TextMeshProUGUI longText = CreateText("BareLongText");
			TextMeshProUGUI crossText = CreateText("BareCrossText");
			SetField(station, "pistonOffsetText", pistonText);
			SetField(station, "longOffsetText", longText);
			SetField(station, "crossOffsetText", crossText);

			// Sliders assigned without _leftPoint/_rightPoint
			GameObject sliderGo = CreateTrackedGameObject("PointlessSlider");
			sliderGo.AddComponent<BoxCollider>();
			Outline outline = sliderGo.AddComponent<Outline>();
			MoveBetweenPointsInteractable slider = sliderGo.AddComponent<MoveBetweenPointsInteractable>();
			SetField(slider, "<Outline>k__BackingField", outline);
			SetField(station, "_piston", slider);

			Assert.DoesNotThrow(() =>
			{
				station.Init();
				station.Update();
			});

			Assert.AreEqual(0f.ToString("0.00"), pistonText.text);
			Assert.AreEqual(0f.ToString("0.00"), longText.text);
			Assert.AreEqual(0f.ToString("0.00"), crossText.text);
		}

		[Test]
		public void Lab2_RotatableStation_GetPistonOffset_InvariantUnderTranslationAndRotationWithSceneScale()
		{
			// Exact Lab2.unity hierarchy: RotatingStation (scale 0.075) -> Model (rotY 180) -> Piston -> LeftPos(0,0,0.7), RightPos(0,0,-0.2333546)
			GameObject stationRoot = CreateTrackedGameObject("RotatingStationScene");
			stationRoot.transform.localScale = new Vector3(0.075f, 0.075f, 0.075f);
			RotatableStation station = stationRoot.AddComponent<RotatableStation>();
			Lab2Calculation calc = stationRoot.AddComponent<Lab2Calculation>();

			GameObject modelGo = CreateTrackedGameObject("Model");
			modelGo.transform.SetParent(stationRoot.transform, false);
			modelGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

			GameObject pistonParent = CreateTrackedGameObject("Piston");
			pistonParent.transform.SetParent(modelGo.transform, false);

			MoveBetweenPointsInteractable piston = CreateMoveBetweenPoints(
				"MovablePiston",
				new Vector3(0f, 0f, 0.7f),
				new Vector3(0f, 0f, -0.2333546f),
				parent: pistonParent.transform,
				useLocalPositions: true);

			Component rotPart = CreateInfiniteRotatePart("RotatablePart", Vector3.forward, modelGo.transform);

			SetField(station, "_piston", piston);
			SetField(station, "_rotatablePart", rotPart);
			SetField(station, "_calculator", calc);
			SetField(calc, "_rotatableStation", station);
			calc.Init();
			station.Init();

			Vector3[] positions =
			{
				new Vector3(-9.648f, 1.910f, 0.199f), // Lab2.unity actual world pos
				new Vector3(0f, 0f, 0f),              // Spanning across Z = 0
				new Vector3(12f, -3f, -8f)
			};

			Quaternion[] rotations =
			{
				Quaternion.identity,
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(0f, 180f, 0f),
				Quaternion.Euler(20f, 90f, -10f)
			};

			rotPart.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			double expectedSmoothMid = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, 0.035, 90.0, isSmoothTransition: true);

			foreach (Vector3 pos in positions)
			{
				foreach (Quaternion rot in rotations)
				{
					stationRoot.transform.position = pos;
					stationRoot.transform.rotation = rot;

					piston.SetDefaultPosition(0f);
					Assert.AreEqual(0f, station.GetPistonOffset(), 1e-4f);

					piston.SetDefaultPosition(1f);
					Assert.AreEqual(0.070f, station.GetPistonOffset(), 1e-4f);

					piston.SetDefaultPosition(0.5f);
					Assert.AreEqual(0.035f, station.GetPistonOffset(), 1e-4f);

					float actualSignal = calc.CalculateValue(1.5f, 9000f);
					Assert.AreEqual((float)expectedSmoothMid, actualSignal, 5e-4f,
						$"Lab2 signal varied under station pose pos={pos}, rot={rot.eulerAngles}");
				}
			}
		}

		[Test]
		public void Lab2_RotatableStation_GetRotation_InvariantUnderArbitraryParentRotationsAndSetDefaultRotation()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);
			rig.Piston.SetDefaultPosition(0.5f); // z_kz = 0.035 m

			Quaternion[] parentRotations =
			{
				Quaternion.identity,
				Quaternion.Euler(0f, 180f, 0f),
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.Euler(90f, 0f, 0f),
				Quaternion.Euler(35f, 90f, -20f)
			};

			// Test signed inputs via SetDefaultRotation (localRotation) -> GetRotation() in [0, 360)
			(float inputDeg, float expectedDeg)[] angleCases =
			{
				(0f, 0f),
				(45f, 45f),
				(90f, 90f),
				(180f, 180f),
				(270f, 270f),
				(-90f, 270f),
				(-45f, 315f),
				(359f, 359f)
			};

			foreach (Quaternion parentRot in parentRotations)
			{
				rig.ModelParent.rotation = parentRot;

				foreach ((float inputDeg, float expectedDeg) in angleCases)
				{
					InvokeMethod(rig.RotatablePart, "SetDefaultRotation", inputDeg);
					float reportedDeg = rig.Station.GetRotation();

					Assert.GreaterOrEqual(reportedDeg, 0f, $"GetRotation must be >= 0 for input {inputDeg}");
					Assert.Less(reportedDeg, 360f, $"GetRotation must be < 360 for input {inputDeg}");
					Assert.AreEqual(expectedDeg, reportedDeg, AngleTol,
						$"Parent rot={parentRot.eulerAngles}, input={inputDeg} deg");

					// Verify stepped transition signal uses reportedDeg consistently under any parent rotation
					rig.Calculator._isConnectionSmooth = false;
					float actualStepped = rig.Calculator.CalculateValue(1.5f, 9000f);
					double expectedStepped = Lab2Math.CalculateSquaredSignal(1.5, 9000.0, 0.035, expectedDeg, isSmoothTransition: false);
					Assert.AreEqual((float)expectedStepped, actualStepped, SignalTol,
						$"Stepped signal mismatch at parent rot={parentRot.eulerAngles}, angle={expectedDeg}");
				}

				// 360 deg wraps cleanly to 0 in [0, 360)
				InvokeMethod(rig.RotatablePart, "SetDefaultRotation", 360f);
				float wrapped = rig.Station.GetRotation();
				Assert.AreEqual(0f, Mathf.DeltaAngle(0f, wrapped), AngleTol);
				InvokeMethod(rig.Station, "Update");
				Assert.AreNotEqual("-0", rig.RotationText.text);
			}
		}

		[Test]
		public void Lab2_RotatableStation_InitAndConnectorSetup_SetsSteppedDefaultAndResetsTotalDeltaDistance()
		{
			Lab2StationRig rig = CreateLab2StationRig(initComponents: true);

			// Init() calls SetDefaultValue() on BOTH smooth and stepped connectors (matching game.wasm)
			float smoothInitDelta = GetField<float>(rig.SmoothConnector, "TotalDeltaDistance");
			float steppedInitDelta = GetField<float>(rig.SteppedConnector, "TotalDeltaDistance");
			Assert.Greater(smoothInitDelta, 0f, "SmoothConnector TotalDeltaDistance should be initialized at BasePoint (t=1).");
			Assert.Greater(steppedInitDelta, 0f, "SteppedConnector TotalDeltaDistance should be initialized at BasePoint (t=1).");

			// Switching to Stepped places connector at _leftPoint (t=0) and resets TotalDeltaDistance to 0
			rig.SteppedButton.onClick.Invoke();
			Assert.AreEqual(0f, GetField<float>(rig.SteppedConnector, "TotalDeltaDistance"), PositionTol,
				"InsertingConnectorSetup must reset TotalDeltaDistance to 0 at _leftPoint.");
			Assert.AreEqual(rig.SteppedConnector._leftPoint.position, rig.SteppedConnector.transform.position);

			// Switching to Smooth also resets TotalDeltaDistance to 0 at _leftPoint
			rig.SmoothButton.onClick.Invoke();
			Assert.AreEqual(0f, GetField<float>(rig.SmoothConnector, "TotalDeltaDistance"), PositionTol,
				"InsertingConnectorSetup must reset TotalDeltaDistance to 0 at _leftPoint.");
			Assert.AreEqual(rig.SmoothConnector._leftPoint.position, rig.SmoothConnector.transform.position);
		}

		#endregion
	}
}
