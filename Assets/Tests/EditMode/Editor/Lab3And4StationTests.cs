using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Cinemachine;
using DG.Tweening;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;
using UnityEngine.UI;
using WaveProject.Interaction;
using WaveProject.PhysicsModels;
using WaveProject.Services;
using WaveProject.Station;
using WaveProject.Station.PlateLogic;
using WaveProject.Station.PlateLogic.Plates;
using WaveProject.UI;
using WaveProject.UserInput;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class Lab3And4StationTests
	{
		private static readonly Assembly RuntimeAssembly = typeof(Lab3Calculation).Assembly;

		private static readonly Type InfiniteRotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InfiniteRotateInteractable", throwOnError: true);

		private static readonly Type RotateInteractableType =
			RuntimeAssembly.GetType("WaveProject.Interaction.RotateInteractable", throwOnError: true);

		private static readonly Type ToggleType =
			RuntimeAssembly.GetType("WaveProject.Interaction.Toggle", throwOnError: true);

		private static readonly Type InteractableButtonType =
			RuntimeAssembly.GetType("WaveProject.Interaction.InteractableButton", throwOnError: true);

		private static readonly Type EmptyPlateType =
			RuntimeAssembly.GetType("WaveProject.Station.PlateLogic.Plates.EmptyPhaseShiftPlate", throwOnError: true);

		private static readonly Type MetalPlateType =
			RuntimeAssembly.GetType("WaveProject.Station.PlateLogic.Plates.MetalPhaseShiftPlate", throwOnError: true);

		private static readonly Type DielectricPlateType =
			RuntimeAssembly.GetType("WaveProject.Station.PlateLogic.Plates.DielectricPhaseShiftPlate", throwOnError: true);

		private readonly List<UnityEngine.Object> _createdObjects = new List<UnityEngine.Object>();
		private readonly List<MeshRenderer> _instantiatedMaterialRenderers = new List<MeshRenderer>();

		[SetUp]
		public void SetUp()
		{
			DOTween.CompleteAll(withCallbacks: false);
			DOTween.KillAll();
			ServiceManager.ClearServices();
			_createdObjects.Clear();
			_instantiatedMaterialRenderers.Clear();
		}

		[TearDown]
		public void TearDown()
		{
			DOTween.CompleteAll(withCallbacks: false);
			DOTween.KillAll();

			for (int i = _instantiatedMaterialRenderers.Count - 1; i >= 0; i--)
			{
				MeshRenderer r = _instantiatedMaterialRenderers[i];
				if (r != null && r.sharedMaterial != null)
				{
					UnityEngine.Object.DestroyImmediate(r.sharedMaterial);
				}
			}

			_instantiatedMaterialRenderers.Clear();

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
			GameObject go = new GameObject(name);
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

		private InputController CreateAndRegisterServices(out RoutineService routineService)
		{
			GameObject servicesGo = CreateTrackedGameObject("TestServices");
			routineService = servicesGo.AddComponent<RoutineService>();
			ServiceManager.TryAddService(routineService);

			InputController inputController = servicesGo.AddComponent<InputController>();
			CameraDirectionSetter cameraSetter = CreateTrackedGameObject("TestCameraDirectionSetter").AddComponent<CameraDirectionSetter>();
			inputController.SetCameraDirectionMover(cameraSetter);
			ServiceManager.TryAddService(inputController);

			return inputController;
		}

		private Component CreateInteractableButton(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component button = go.AddComponent(InteractableButtonType);
			SetField(button, "<Outline>k__BackingField", outline);
			SetField(button, "<Clicked>k__BackingField", new UnityEvent());
			return button;
		}

		private Component CreateInfiniteRotatePart(string name, Vector3 exitAxis, float initialAngleDeg = 0f)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component part = go.AddComponent(InfiniteRotateInteractableType);
			SetField(part, "<Outline>k__BackingField", outline);
			SetField(part, "<ExitAxis>k__BackingField", exitAxis);
			go.transform.localRotation = Quaternion.Euler(exitAxis * initialAngleDeg);
			return part;
		}

		private Component CreateRotateHandle(string name, Vector3 exitAxis, float angleRange = 90f)
		{
			GameObject go = CreateTrackedGameObject(name);
			go.AddComponent<BoxCollider>();
			Outline outline = go.AddComponent<Outline>();
			Component handle = go.AddComponent(RotateInteractableType);
			SetField(handle, "<Outline>k__BackingField", outline);
			SetField(handle, "<ExitAxis>k__BackingField", exitAxis);
			SetField(handle, "<AngleRange>k__BackingField", angleRange);
			return handle;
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

		private MeshRenderer CreateIndicatorRenderer(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			MeshRenderer renderer = go.AddComponent<MeshRenderer>();
			Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Sprites/Default");
			Material mat = Track(new Material(shader));
			renderer.sharedMaterial = mat;
			_instantiatedMaterialRenderers.Add(renderer);
			return renderer;
		}

		private TMP_InputField CreateInputField(string name)
		{
			GameObject go = CreateTrackedGameObject(name);
			TMP_InputField inputField = go.AddComponent<TMP_InputField>();
			GameObject textGo = CreateTrackedGameObject(name + "_Text");
			textGo.transform.SetParent(go.transform, false);
			TextMeshProUGUI text = textGo.AddComponent<TextMeshProUGUI>();
			inputField.textComponent = text;
			return inputField;
		}

		private Slider CreateSlider(string name)
		{
			return CreateTrackedGameObject(name).AddComponent<Slider>();
		}

		private Button CreateButton(string name)
		{
			return CreateTrackedGameObject(name).AddComponent<Button>();
		}

		private struct PlateUiRig
		{
			public PlateUiView View;
			public Slider LengthSlider;
			public Slider ThicknessSlider;
			public Slider ResistanceSlider;
			public TextMeshProUGUI TitleText;
			public TMP_InputField LengthText;
			public TMP_InputField ThicknessText;
			public TMP_InputField ResistanceText;
			public GameObject ResistanceContainer;
			public Button BackButton;
			public Button CreateButton;
		}

		private PlateUiRig CreatePlateUiRig(string prefix = "PlateUi")
		{
			GameObject root = CreateTrackedGameObject(prefix + "Root");
			PlateUiView view = root.AddComponent<PlateUiView>();

			Slider lengthSlider = CreateSlider(prefix + "_LengthSlider");
			Slider thicknessSlider = CreateSlider(prefix + "_ThicknessSlider");
			Slider resistanceSlider = CreateSlider(prefix + "_ResistanceSlider");
			TextMeshProUGUI titleText = CreateTrackedGameObject(prefix + "_TitleText").AddComponent<TextMeshProUGUI>();
			TMP_InputField lengthText = CreateInputField(prefix + "_LengthInput");
			TMP_InputField thicknessText = CreateInputField(prefix + "_ThicknessInput");
			TMP_InputField resistanceText = CreateInputField(prefix + "_ResistanceInput");
			GameObject resistanceContainer = CreateTrackedGameObject(prefix + "_ResistanceGroup");
			Button backButton = CreateButton(prefix + "_BackButton");
			Button createButton = CreateButton(prefix + "_CreateButton");

			SetField(view, "_lengthSlider", lengthSlider);
			SetField(view, "_thicknessSlider", thicknessSlider);
			SetField(view, "_resistanceSlider", resistanceSlider);
			SetField(view, "_titleText", titleText);
			SetField(view, "_lengthText", lengthText);
			SetField(view, "_thicknessText", thicknessText);
			SetField(view, "_resistanceText", resistanceText);
			SetField(view, "_resistance", resistanceContainer);
			SetField(view, "_backButton", backButton);
			SetField(view, "_createButton", createButton);

			return new PlateUiRig
			{
				View = view,
				LengthSlider = lengthSlider,
				ThicknessSlider = thicknessSlider,
				ResistanceSlider = resistanceSlider,
				TitleText = titleText,
				LengthText = lengthText,
				ThicknessText = thicknessText,
				ResistanceText = resistanceText,
				ResistanceContainer = resistanceContainer,
				BackButton = backButton,
				CreateButton = createButton
			};
		}

		private Plate CreatePlate(string name, float startZ, float endZ)
		{
			GameObject plateGo = CreateTrackedGameObject(name);
			plateGo.transform.position = new Vector3(0f, 0f, startZ + 1f);
			plateGo.AddComponent<BoxCollider>();
			Outline outline = plateGo.AddComponent<Outline>();

			PlateMovementInteractable movement = plateGo.AddComponent<PlateMovementInteractable>();
			SetField(movement, "<Outline>k__BackingField", outline);
			SetField(movement, "<ExitAxis>k__BackingField", Vector3.forward);

			Transform leftPoint = CreateTrackedGameObject(name + "_Left").transform;
			leftPoint.position = new Vector3(0f, 0f, startZ);
			Transform rightPoint = CreateTrackedGameObject(name + "_Right").transform;
			rightPoint.position = new Vector3(0f, 0f, endZ);
			Transform correctPoint = CreateTrackedGameObject(name + "_Correct").transform;
			correctPoint.position = new Vector3(0f, 0f, endZ);

			movement._leftPoint = leftPoint;
			movement._rightPoint = rightPoint;
			SetField(movement, "_correctPoint", correctPoint);
			SetField(movement, "_correctBuffer", 0.02f);

			Plate plate = plateGo.AddComponent<Plate>();
			SetField(plate, "<MovementInteractable>k__BackingField", movement);
			return plate;
		}

		private struct Lab3StationRig
		{
			public Lab3Calculation Calculation;
			public ReceivingAntenna Antenna;
			public Transform AntennaRotateTransform;
			public PlateGenerator PlateGenerator;
			public PlateUiRig PlateUi;
			public RemovePlateUIView RemovePlateUi;
			public Button RemovePlateButton;
			public Transform MoveAntennaTransform;
			public Component SelectMetalButton;
			public Component SelectDielectricButton;
			public Plate MetalPlate;
			public Plate DielectricPlate;
			public CinemachineVirtualCamera VirtualCamera;
			public InputController InputController;
			public RoutineService RoutineService;
		}

		private Lab3StationRig CreateLab3StationRig(float antennaAngleDeg = 35f)
		{
			InputController inputController = CreateAndRegisterServices(out RoutineService routineService);

			GameObject root = CreateTrackedGameObject("Lab3StationRoot");
			Lab3Calculation calc = root.AddComponent<Lab3Calculation>();
			ReceivingAntenna antenna = root.AddComponent<ReceivingAntenna>();
			Component rotatePart = CreateInfiniteRotatePart("Lab3AntennaRotatePart", Vector3.forward, antennaAngleDeg);

			SetField(antenna, "_rotatePart", rotatePart);
			SetField(calc, "_receivingAntenna", antenna);
			calc.Init();

			PlateUiRig uiRig = CreatePlateUiRig("Lab3PlateUi");
			uiRig.View.gameObject.SetActive(false);

			GameObject removeGo = CreateTrackedGameObject("Lab3RemovePlateUi");
			RemovePlateUIView removeUi = removeGo.AddComponent<RemovePlateUIView>();
			Button removeBtn = CreateButton("Lab3RemovePlateButton");
			SetField(removeUi, "_button", removeBtn);

			Transform moveAntenna = CreateTrackedGameObject("Lab3MoveAntenna").transform;
			Component selectMetalBtn = CreateInteractableButton("SelectMetalButton");
			Component selectDielectricBtn = CreateInteractableButton("SelectDielectricButton");

			Plate metalPlate = CreatePlate("MetalPlate", startZ: 0.25f, endZ: 1.25f);
			Plate dielectricPlate = CreatePlate("DielectricPlate", startZ: 0.35f, endZ: 1.35f);
			metalPlate.gameObject.SetActive(false);
			dielectricPlate.gameObject.SetActive(false);

			CinemachineVirtualCamera vcam = CreateTrackedGameObject("Lab3VirtualCamera").AddComponent<CinemachineVirtualCamera>();
			vcam.gameObject.SetActive(false);

			PlateGenerator generator = root.AddComponent<PlateGenerator>();
			SetField(generator, "_calculator", calc);
			SetField(generator, "_plateUiView", uiRig.View);
			SetField(generator, "_removePlateUIView", removeUi);
			SetField(generator, "_moveAntenn", moveAntenna);
			SetField(generator, "_selectMetalButton", selectMetalBtn);
			SetField(generator, "_selectDielectricButton", selectDielectricBtn);
			// Exact serialized ranges from Lab3.unity: length [1, 200] mm, thickness [0.1, 5] mm, epsilon [2, 10]
			SetField(generator, "_lengthMinValue", 1f);
			SetField(generator, "_lengthMaxValue", 200f);
			SetField(generator, "_thicknessMinValue", 0.1f);
			SetField(generator, "_thicknessMaxValue", 5f);
			SetField(generator, "_resistanceMinValue", 2f);
			SetField(generator, "_resistanceMaxValue", 10f);
			SetField(generator, "_metalPlate", metalPlate);
			SetField(generator, "_dielectricPlate", dielectricPlate);
			SetField(generator, "_moveDuration", 0.5f);
			SetField(generator, "_virtualCamera", vcam);

			return new Lab3StationRig
			{
				Calculation = calc,
				Antenna = antenna,
				AntennaRotateTransform = rotatePart.transform,
				PlateGenerator = generator,
				PlateUi = uiRig,
				RemovePlateUi = removeUi,
				RemovePlateButton = removeBtn,
				MoveAntennaTransform = moveAntenna,
				SelectMetalButton = selectMetalBtn,
				SelectDielectricButton = selectDielectricBtn,
				MetalPlate = metalPlate,
				DielectricPlate = dielectricPlate,
				VirtualCamera = vcam,
				InputController = inputController,
				RoutineService = routineService
			};
		}

		private struct Lab4PowerRig
		{
			public PowerUnit PowerUnit;
			public Lab4Calculation Calculation;
			public Component RotatableAntenna;
			public Component PowerToggle;
			public MeshRenderer PowerLamp;
			public Component PowerHandle;
			public TextMeshProUGUI PowerText;
			public Transform Arrow;
			public Component WireChanger;
			public ChangeWiresUIView ChangeWiresUi;
			public Button ConfirmChangeButton;
			public Button CancelChangeButton;
			public GameObject GeneratorWire;
			public GameObject ReceiverWire;
			public List<GameObject> GeneratorPathOriginal;
			public List<GameObject> ReceiverPathOriginal;
			public InputController InputController;
		}

		private Lab4PowerRig CreateLab4PowerRig()
		{
			InputController inputController = CreateAndRegisterServices(out _);

			GameObject root = CreateTrackedGameObject("Lab4PowerUnitRoot");
			PowerUnit powerUnit = root.AddComponent<PowerUnit>();
			Lab4Calculation calc = root.AddComponent<Lab4Calculation>();

			// Match Lab4.unity: antenna rotates around Z (0,0,1), power handle rotates around X (1,0,0) with AngleRange=90
			Component antenna = CreateInfiniteRotatePart("Lab4RotatableAntenna", Vector3.forward, 0f);
			Component powerToggle = CreateToggle("Lab4PowerToggle");
			MeshRenderer powerLamp = CreateIndicatorRenderer("Lab4PowerLamp");
			Component powerHandle = CreateRotateHandle("Lab4PowerHandle", Vector3.right, 90f);
			TextMeshProUGUI powerText = CreateTrackedGameObject("Lab4PowerText").AddComponent<TextMeshProUGUI>();
			Transform arrow = CreateTrackedGameObject("Lab4PowerArrow").transform;
			Component wireChanger = CreateInteractableButton("Lab4WireChanger");

			GameObject changeWiresGo = CreateTrackedGameObject("Lab4ChangeWiresUi");
			ChangeWiresUIView changeWiresUi = changeWiresGo.AddComponent<ChangeWiresUIView>();
			Button confirmBtn = CreateButton("Lab4ConfirmChangeWires");
			Button cancelBtn = CreateButton("Lab4CancelChangeWires");
			SetField(changeWiresUi, "_confirmChangeButton", confirmBtn);
			SetField(changeWiresUi, "_cancelChangeButton", cancelBtn);
			changeWiresGo.SetActive(false);

			GameObject genWire = CreateTrackedGameObject("Lab4GeneratorWire");
			GameObject recWire = CreateTrackedGameObject("Lab4ReceiverWire");

			var genPath = new List<GameObject>
			{
				CreateTrackedGameObject("GenWP0"),
				CreateTrackedGameObject("GenWP1"),
				CreateTrackedGameObject("GenWP2")
			};
			genPath[0].transform.position = new Vector3(0f, 0f, 0f);
			genPath[1].transform.position = new Vector3(0f, 1f, 1f);
			genPath[2].transform.position = new Vector3(0f, 0f, 2f);

			var recPath = new List<GameObject>
			{
				CreateTrackedGameObject("RecWP0"),
				CreateTrackedGameObject("RecWP1"),
				CreateTrackedGameObject("RecWP2")
			};
			recPath[0].transform.position = new Vector3(1f, 0f, 0f);
			recPath[1].transform.position = new Vector3(1f, 1f, 1f);
			recPath[2].transform.position = new Vector3(1f, 0f, 2f);

			SetField(powerUnit, "_rotatableAntenna", antenna);
			SetField(powerUnit, "_powerToggle", powerToggle);
			SetField(powerUnit, "_powerMeshRenderer", powerLamp);
			SetField(powerUnit, "_powerHandle", powerHandle);
			SetField(powerUnit, "_defaultPower", 0f);
			SetField(powerUnit, "_maxPower", 1f);
			SetField(powerUnit, "_minPower", 0f);
			SetField(powerUnit, "_powerText", powerText);
			SetField(powerUnit, "_arrowAngleRange", 50f);
			SetField(powerUnit, "_arrow", arrow);
			SetField(powerUnit, "_arrowSpeedFactor", 1);
			SetField(powerUnit, "_arrowSpeedToTarget", 1f);
			SetField(powerUnit, "_wireChanger", wireChanger);
			SetField(powerUnit, "_changeWireUiView", changeWiresUi);
			SetField(powerUnit, "calculator", calc);
			powerUnit.animationTime = 1f;
			powerUnit.GeneratorWire = genWire;
			powerUnit.ReceiverWire = recWire;
			powerUnit.GeneratorWirePath = new List<GameObject>(genPath);
			powerUnit.ReceiverWirePath = new List<GameObject>(recPath);

			SetField(calc, "powerUnit", powerUnit);

			return new Lab4PowerRig
			{
				PowerUnit = powerUnit,
				Calculation = calc,
				RotatableAntenna = antenna,
				PowerToggle = powerToggle,
				PowerLamp = powerLamp,
				PowerHandle = powerHandle,
				PowerText = powerText,
				Arrow = arrow,
				WireChanger = wireChanger,
				ChangeWiresUi = changeWiresUi,
				ConfirmChangeButton = confirmBtn,
				CancelChangeButton = cancelBtn,
				GeneratorWire = genWire,
				ReceiverWire = recWire,
				GeneratorPathOriginal = genPath,
				ReceiverPathOriginal = recPath,
				InputController = inputController
			};
		}

		#endregion

		#region Lab 3 Integration Tests (Plate, PlateUiView, RemovePlateUIView, PlateGenerator -> Lab3Calculation)

		[Test]
		public void Plate_SetSizeInitHideAndMoveToAntenna_WorkWithMillimeterToMeterScale()
		{
			Plate plate = CreatePlate("UnitTestPlate", startZ: 0.4f, endZ: 1.4f);

			// SetSize converts mm -> m into localScale = (1, thickness_m, length_m)
			plate.SetSize(length: 80f, thickness: 2.5f);
			Assert.AreEqual(1f, plate.transform.localScale.x, 1e-6f);
			Assert.AreEqual(0.0025f, plate.transform.localScale.y, 1e-6f);
			Assert.AreEqual(0.080f, plate.transform.localScale.z, 1e-6f);

			// Init initializes PlateMovementInteractable cleanly
			Assert.DoesNotThrow(() => plate.Init());

			// MoveToAntenna tweens Z to MovementInteractable.StartPoint.position.z and fires callback on completion
			int callbackCount = 0;
			plate.MoveToAntenna(0.5f, () => callbackCount++);
			DOTween.CompleteAll(withCallbacks: true);

			Assert.AreEqual(1, callbackCount);
			Assert.AreEqual(0.4f, plate.transform.position.z, 1e-4f);

			// Hide deactivates GameObject
			Assert.IsTrue(plate.gameObject.activeSelf);
			plate.Hide();
			Assert.IsFalse(plate.gameObject.activeSelf);
		}

		[Test]
		public void PlateUiView_ClampsBoundsParsesLocaleSafeTextAndGatesCreateButton()
		{
			PlateUiRig rig = CreatePlateUiRig("PlateUiUnit");

			int createClicks = 0;
			int backClicks = 0;
			float lastLength = -1f;
			float lastThickness = -1f;
			float lastResistance = -1f;

			rig.View.Init(
				() => createClicks++,
				() => backClicks++,
				lengthMinValue: 1f,
				lengthMaxValue: 200f,
				thicknessMinValue: 0.1f,
				thicknessMaxValue: 5f,
				resistanceMinValue: 2f,
				resistanceMaxValue: 10f);

			rig.View.LengthChanged += v => lastLength = v;
			rig.View.ThicknessChanged += v => lastThickness = v;
			rig.View.ResistanceChanged += v => lastResistance = v;

			Assert.IsFalse(rig.CreateButton.interactable);

			// SelectMetalPlate hides resistance group, sets Russian title, and WaitAllConfigured(true) waits for length & thickness
			rig.View.SelectMetalPlate();
			Assert.IsFalse(rig.ResistanceContainer.activeSelf);
			Assert.IsFalse(rig.CreateButton.interactable);
			Assert.AreEqual("Размеры металлической пластинки", rig.TitleText.text);

			IEnumerator waitMetal = (IEnumerator)InvokeMethod(rig.View, "WaitAllConfigured", true);
			Assert.IsTrue(waitMetal.MoveNext());
			WaitWhile metalPredicate = waitMetal.Current as WaitWhile;
			Assert.IsNotNull(metalPredicate);
			Assert.IsTrue(metalPredicate.keepWaiting, "Should wait until length and thickness are configured");

			// Slider values emit millimeters directly (no /1000 scaling)
			rig.LengthSlider.value = 50f;
			Assert.AreEqual(50f, lastLength, 1e-5f);
			Assert.AreEqual(50f.ToString("F", CultureInfo.CurrentCulture), rig.LengthText.text);
			Assert.IsTrue(metalPredicate.keepWaiting, "Should still wait until thickness is configured");

			// Locale-safe text parsing: dot decimal, comma decimal, clamping, and invalid strings
			rig.ThicknessText.text = "2.5";
			Assert.AreEqual(2.5f, lastThickness, 1e-4f);
			Assert.AreEqual(2.5f, rig.ThicknessSlider.value, 1e-4f);
			Assert.IsFalse(metalPredicate.keepWaiting, "Metal plate only needs length + thickness");
			Assert.IsFalse(waitMetal.MoveNext());
			Assert.IsTrue(rig.CreateButton.interactable);

			// Comma decimal input works regardless of system locale
			rig.ThicknessText.text = "1,75";
			Assert.AreEqual(1.75f, lastThickness, 1e-4f);

			// Clamping to [min, max] bounds
			rig.LengthText.text = "999";
			Assert.AreEqual(200f, lastLength, 1e-4f);
			Assert.AreEqual(200f, rig.LengthSlider.value, 1e-4f);

			rig.ThicknessText.text = "0.001";
			Assert.AreEqual(0.1f, lastThickness, 1e-4f);
			Assert.AreEqual(0.1f, rig.ThicknessSlider.value, 1e-4f);

			// Empty / non-numeric input does not throw or overwrite last valid value
			Assert.DoesNotThrow(() =>
			{
				rig.LengthText.text = "";
				rig.LengthText.text = "-";
				rig.LengthText.text = "not_a_number";
			});
			Assert.AreEqual(200f, lastLength, 1e-4f);

			// SelectDielectricPlate shows resistance group, sets Russian title, and waits for resistance too
			rig.View.SelectDielectricPlate();
			Assert.IsTrue(rig.ResistanceContainer.activeSelf);
			Assert.IsFalse(rig.CreateButton.interactable);
			Assert.AreEqual("Параметры диэлектрической пластинки", rig.TitleText.text);

			IEnumerator waitDielectric = (IEnumerator)InvokeMethod(rig.View, "WaitAllConfigured", false);
			Assert.IsTrue(waitDielectric.MoveNext());
			WaitWhile dielectricPredicate = waitDielectric.Current as WaitWhile;
			Assert.IsNotNull(dielectricPredicate);
			Assert.IsTrue(dielectricPredicate.keepWaiting, "Dielectric plate must wait until resistance (epsilon) is configured");

			rig.ResistanceSlider.value = 4.5f;
			Assert.AreEqual(4.5f, lastResistance, 1e-4f);
			Assert.IsFalse(dielectricPredicate.keepWaiting);
			Assert.IsFalse(waitDielectric.MoveNext());
			Assert.IsTrue(rig.CreateButton.interactable);

			// Clamping resistance to [2, 10]
			rig.ResistanceText.text = "25";
			Assert.AreEqual(10f, lastResistance, 1e-4f);

			// Button callbacks
			rig.CreateButton.onClick.Invoke();
			rig.BackButton.onClick.Invoke();
			Assert.AreEqual(1, createClicks);
			Assert.AreEqual(1, backClicks);
		}

		[Test]
		public void RemovePlateUIView_AddListener_InvokesCallbackOnClick()
		{
			GameObject go = CreateTrackedGameObject("RemovePlateViewTest");
			RemovePlateUIView view = go.AddComponent<RemovePlateUIView>();
			Button btn = CreateButton("RemoveBtn");
			SetField(view, "_button", btn);

			int clicks = 0;
			view.AddListener(() => clicks++);

			btn.onClick.Invoke();
			btn.onClick.Invoke();

			Assert.AreEqual(2, clicks);
		}

		[Test]
		public void Lab3Station_MetalPlateFlow_PassesMillimetersWithoutDoubleDivisionAndResetsOnRemove()
		{
			const float hornAngleDeg = 35f;
			const float frequencyMHz = 9000f;
			const float powerFactor = 1.3f;
			const float lengthMm = 50f;
			const float thicknessMm = 2f;

			Lab3StationRig rig = CreateLab3StationRig(hornAngleDeg);
			rig.PlateGenerator.Init();

			// Init parents plates to _moveAntenn, hides RemovePlateUIView, and sets EmptyPhaseShiftPlate
			Assert.AreEqual(rig.MoveAntennaTransform, rig.MetalPlate.transform.parent);
			Assert.AreEqual(rig.MoveAntennaTransform, rig.DielectricPlate.transform.parent);
			Assert.IsFalse(rig.RemovePlateUi.gameObject.activeSelf);
			Assert.AreEqual(EmptyPlateType, GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate").GetType());

			// Trigger metal plate selection via InteractableButton
			UnityEvent metalClicked = GetField<UnityEvent>(rig.SelectMetalButton, "<Clicked>k__BackingField");
			metalClicked.Invoke();

			Assert.IsTrue(rig.InputController.IsUserInputBlocked);
			Assert.IsTrue(rig.VirtualCamera.gameObject.activeSelf);
			Assert.AreEqual(PlateType.Metal, GetField<PlateType>(rig.PlateGenerator, "_plateType"));

			// Simulate UI activation after RoutineService wait and set parameters in MILLIMETERS via PlateUiView
			rig.PlateUi.View.gameObject.SetActive(true);
			rig.PlateUi.View.SelectMetalPlate();
			rig.PlateUi.LengthSlider.value = lengthMm;
			rig.PlateUi.ThicknessSlider.value = thicknessMm;

			// Click Create -> invokes PlateGenerator.Show() -> Lab3Calculation.SetPhaseShiftPlate(Metal, 50, 2, _)
			rig.PlateUi.CreateButton.onClick.Invoke();

			Assert.IsFalse(rig.PlateUi.View.gameObject.activeSelf);
			Assert.IsTrue(rig.MetalPlate.gameObject.activeSelf);

			// Verify MetalPhaseShiftPlate received exact meters (0.050 m, 0.002 m) — NO double /1000!
			PhaseShiftPlate activePlate = GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate");
			Assert.AreEqual(MetalPlateType, activePlate.GetType());
			Assert.AreEqual(0.050f, GetField<float>(activePlate, "PlateLength"), 1e-6f);
			Assert.AreEqual(0.002f, GetField<float>(activePlate, "PlateThickness"), 1e-6f);

			// Verify CalculateValue matches Lab3Math reference for (0.050 m, 0.002 m) across multiple horn angles
			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(frequencyMHz);
			foreach (float angleDeg in new[] { 0f, 35f, 70f, 125f })
			{
				rig.AntennaRotateTransform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
				float actual = rig.Calculation.CalculateValue(powerFactor, frequencyMHz);

				double expectedMmConvertedOnce = Lab3Math.ComputeCalculatorValue(
					powerFactor,
					Lab3Math.ComputeMetalSignalLevel(Lab3Math.DegreesToRadians(angleDeg), lambda, 0.050, 0.002));

				Assert.AreEqual(expectedMmConvertedOnce, actual, 1e-5,
					$"Metal plate CalculateValue mismatch at theta={angleDeg} deg");
			}

			// Explicitly verify result differs substantially from the buggy double-divided-by-1000 value
			// (0.000050 m, 0.000002 m), tested at theta = 90 deg (orthogonal to beta -> 0 deg where tiny l -> 0 plate nears zero).
			rig.AntennaRotateTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			float actualAt90 = rig.Calculation.CalculateValue(powerFactor, frequencyMHz);
			double buggyDoubleDivided = Lab3Math.ComputeCalculatorValue(
				powerFactor,
				Lab3Math.ComputeMetalSignalLevel(Lab3Math.DegreesToRadians(90.0), lambda, 0.000050, 0.000002));
			Assert.Less(buggyDoubleDivided, 1e-4,
				"Tiny double-divided plate at theta = 90 deg should approach EmptyPhaseShiftPlate null (~0)");
			Assert.Greater(Math.Abs(actualAt90 - buggyDoubleDivided), 0.25,
				"Actual signal must not match double-divided (mm/1000/1000) plate dimensions");

			// Restore theta = 35 deg for post-removal empty-plate verification
			rig.AntennaRotateTransform.localRotation = Quaternion.Euler(0f, 0f, 35f);

			// Complete MoveToAntenna tween -> OnPlateMoved subscribes FinishPlateInserting -> simulate insert finish
			DOTween.CompleteAll(withCallbacks: true);
			InvokeMethod(rig.MetalPlate.MovementInteractable, "FinishChanging");

			Assert.IsFalse(rig.VirtualCamera.gameObject.activeSelf);
			Assert.IsFalse(rig.InputController.IsUserInputBlocked);
			Assert.IsTrue(rig.RemovePlateUi.gameObject.activeSelf);

			// Click RemovePlateUIView -> hides plate, hides remove UI, and resets Lab3Calculation to PlateType.None
			rig.RemovePlateButton.onClick.Invoke();

			Assert.IsFalse(rig.MetalPlate.gameObject.activeSelf);
			Assert.IsFalse(rig.RemovePlateUi.gameObject.activeSelf);
			Assert.AreEqual(EmptyPlateType, GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate").GetType());

			double expectedEmpty = Lab3Math.ComputeCalculatorValue(
				powerFactor,
				Lab3Math.ComputeEmptySignalLevel(Lab3Math.DegreesToRadians(35.0)));
			Assert.AreEqual(expectedEmpty, rig.Calculation.CalculateValue(powerFactor, frequencyMHz), 1e-5);
		}

		[Test]
		public void Lab3Station_DielectricPlateFlow_PassesMillimetersAndEpsilonWithoutDoubleDivisionAndResetsOnRemove()
		{
			const float frequencyMHz = 9000f;
			const float powerFactor = 1.1f;
			const float lengthMm = 25f;
			const float thicknessMm = 2f;
			const float epsilon = 4.5f;

			Lab3StationRig rig = CreateLab3StationRig(antennaAngleDeg: 20f);
			rig.PlateGenerator.Init();

			// Select dielectric plate
			UnityEvent dielectricClicked = GetField<UnityEvent>(rig.SelectDielectricButton, "<Clicked>k__BackingField");
			dielectricClicked.Invoke();
			Assert.AreEqual(PlateType.Dielectric, GetField<PlateType>(rig.PlateGenerator, "_plateType"));

			// Configure length (mm), thickness (mm), and epsilon via PlateUiView
			rig.PlateUi.View.gameObject.SetActive(true);
			rig.PlateUi.View.SelectDielectricPlate();
			rig.PlateUi.LengthSlider.value = lengthMm;
			rig.PlateUi.ThicknessSlider.value = thicknessMm;
			rig.PlateUi.ResistanceSlider.value = epsilon;

			// Create plate -> PlateGenerator.Show() -> Lab3Calculation.SetPhaseShiftPlate(Dielectric, 25, 2, 4.5)
			rig.PlateUi.CreateButton.onClick.Invoke();

			Assert.IsTrue(rig.DielectricPlate.gameObject.activeSelf);

			PhaseShiftPlate activePlate = GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate");
			Assert.AreEqual(DielectricPlateType, activePlate.GetType());
			Assert.AreEqual(0.025f, GetField<float>(activePlate, "PlateLength"), 1e-6f);
			Assert.AreEqual(0.002f, GetField<float>(activePlate, "PlateThickness"), 1e-6f);
			Assert.AreEqual(epsilon, GetField<double>(activePlate, "_resistance"), 1e-5);

			double lambda = Lab3Math.ComputeFreeSpaceWavelengthFromMHz(frequencyMHz);
			foreach (float angleDeg in new[] { 0f, 30f, 60f, 110f })
			{
				rig.AntennaRotateTransform.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
				float actual = rig.Calculation.CalculateValue(powerFactor, frequencyMHz);

				double expected = Lab3Math.ComputeCalculatorValue(
					powerFactor,
					Lab3Math.ComputeDielectricSignalLevel(
						Lab3Math.DegreesToRadians(angleDeg), lambda, 0.025, 0.002, epsilon));

				Assert.AreEqual(expected, actual, 1e-5,
					$"Dielectric plate CalculateValue mismatch at theta={angleDeg} deg");
			}

			// Explicitly verify it diverges from double-divided (0.000025 m, 0.000002 m) and wrong epsilon (2.0)
			rig.AntennaRotateTransform.localRotation = Quaternion.Euler(0f, 0f, 60f);
			float actualAt60 = rig.Calculation.CalculateValue(powerFactor, frequencyMHz);
			double buggyDoubleDivided = Lab3Math.ComputeCalculatorValue(
				powerFactor,
				Lab3Math.ComputeDielectricSignalLevel(
					Lab3Math.DegreesToRadians(60.0), lambda, 0.000025, 0.000002, epsilon));
			double wrongEpsilon = Lab3Math.ComputeCalculatorValue(
				powerFactor,
				Lab3Math.ComputeDielectricSignalLevel(
					Lab3Math.DegreesToRadians(60.0), lambda, 0.025, 0.002, 2.0));

			Assert.Greater(Math.Abs(actualAt60 - buggyDoubleDivided), 0.05,
				"Dielectric calculation must not double-divide mm by 1000");
			Assert.Greater(Math.Abs(actualAt60 - wrongEpsilon), 0.05,
				"Dielectric calculation must use exact epsilon passed from PlateUiView");

			// Complete tween, finish inserting, then remove plate -> resets to PlateType.None
			DOTween.CompleteAll(withCallbacks: true);
			InvokeMethod(rig.DielectricPlate.MovementInteractable, "FinishChanging");
			Assert.IsTrue(rig.RemovePlateUi.gameObject.activeSelf);

			rig.RemovePlateButton.onClick.Invoke();
			Assert.IsFalse(rig.DielectricPlate.gameObject.activeSelf);
			Assert.IsFalse(rig.RemovePlateUi.gameObject.activeSelf);
			Assert.AreEqual(EmptyPlateType, GetField<PhaseShiftPlate>(rig.Calculation, "_phaseShiftPlate").GetType());
		}

		[Test]
		public void Lab3Station_BackButton_ClosesUiDeactivatesCameraAndUnblocksInput()
		{
			Lab3StationRig rig = CreateLab3StationRig();
			rig.PlateGenerator.Init();

			UnityEvent metalClicked = GetField<UnityEvent>(rig.SelectMetalButton, "<Clicked>k__BackingField");
			metalClicked.Invoke();
			rig.PlateUi.View.gameObject.SetActive(true);

			Assert.IsTrue(rig.InputController.IsUserInputBlocked);
			Assert.IsTrue(rig.VirtualCamera.gameObject.activeSelf);

			rig.PlateUi.BackButton.onClick.Invoke();

			Assert.IsFalse(rig.PlateUi.View.gameObject.activeSelf);
			Assert.IsFalse(rig.VirtualCamera.gameObject.activeSelf);
			Assert.IsFalse(rig.InputController.IsUserInputBlocked);
		}

		#endregion

		#region Lab 4 Integration Tests (PowerUnit, ChangeWiresUIView, ConnectorChoiceUIVIew -> Lab4Calculation)

		[Test]
		public void PowerUnit_Init_SamplesThetaInitIn110To130DegAndReversesWirePathsOnce()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();

			var distinctThetas = new HashSet<float>();
			for (int i = 0; i < 60; i++)
			{
				// Reset wire paths to original order before each Init
				rig.PowerUnit.GeneratorWirePath = new List<GameObject>(rig.GeneratorPathOriginal);
				rig.PowerUnit.ReceiverWirePath = new List<GameObject>(rig.ReceiverPathOriginal);

				RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());

				float thetaInit = GetField<float>(rig.PowerUnit, "startPolarizationAngle");
				Assert.GreaterOrEqual(thetaInit, (float)Lab4Math.MinInitialPolarizationAngleDeg,
					$"Iteration {i}: theta_init < 110 deg");
				Assert.LessOrEqual(thetaInit, (float)Lab4Math.MaxInitialPolarizationAngleDeg,
					$"Iteration {i}: theta_init > 130 deg");

				// Power starts OFF (I = 0) so GetPolarizationAngle() equals theta_init immediately
				Assert.IsFalse(rig.PowerUnit.IsEnable);
				Assert.AreEqual(thetaInit, rig.PowerUnit.GetPolarizationAngle(), 1e-4f);

				// Init reverses GeneratorWirePath and ReceiverWirePath once (so first ChangeWires restores start->end)
				Assert.AreSame(rig.GeneratorPathOriginal[2], rig.PowerUnit.GeneratorWirePath[0]);
				Assert.AreSame(rig.GeneratorPathOriginal[0], rig.PowerUnit.GeneratorWirePath[2]);
				Assert.AreSame(rig.ReceiverPathOriginal[2], rig.PowerUnit.ReceiverWirePath[0]);
				Assert.AreSame(rig.ReceiverPathOriginal[0], rig.PowerUnit.ReceiverWirePath[2]);

				distinctThetas.Add(thetaInit);
			}

			Assert.Greater(distinctThetas.Count, 10, "PowerUnit.Init() should randomize theta_init across runs");
		}

		[Test]
		public void PowerUnit_GetPolarizationAngle_MatchesLab4MathForCurrentSweepAndPowerToggleOff()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());

			float thetaInit = GetField<float>(rig.PowerUnit, "startPolarizationAngle");
			Assert.GreaterOrEqual(thetaInit, 110f);
			Assert.LessOrEqual(thetaInit, 130f);

			// 1. Power toggle OFF with non-zero handle position -> current is 0 A, beta == theta_init
			InvokeMethod(rig.PowerHandle, "SetDefaultValue", 0.65f, 0f, 1f);
			rig.PowerUnit.Update();

			Assert.IsFalse(rig.PowerUnit.IsEnable);
			Assert.AreEqual(0f, GetField<float>(rig.PowerUnit, "_currentPower"), 1e-5f);
			Assert.AreEqual($"{0f:0.00}", rig.PowerText.text);
			Assert.AreEqual(thetaInit, rig.PowerUnit.GetPolarizationAngle(), 1e-4f);

			// 2. Power toggle ON -> sweep I in [0, 1] A and verify exact match to Lab4Math.CalculatePolarizationAngleDeg
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.ToggleEnabling(true));
			Assert.IsTrue(rig.PowerUnit.IsEnable);

			float[] testCurrents = { 0f, 0.1f, 0.15f, 0.35f, 0.5f, 0.75f, 1.0f };
			float previousBeta = float.NegativeInfinity;

			foreach (float targetCurrent in testCurrents)
			{
				InvokeMethod(rig.PowerHandle, "SetDefaultValue", targetCurrent, 0f, 1f);
				float handleCurrent = (float)InvokeMethod(rig.PowerHandle, "GetValue");
				Assert.AreEqual(targetCurrent, handleCurrent, 1e-2f);

				rig.PowerUnit.Update();

				Assert.AreEqual($"{handleCurrent:0.00}", rig.PowerText.text);

				double expectedBeta = Lab4Math.CalculatePolarizationAngleDeg(thetaInit, handleCurrent);
				float actualBeta = rig.PowerUnit.GetPolarizationAngle();

				Assert.AreEqual((float)expectedBeta, actualBeta, 1e-3f,
					$"GetPolarizationAngle mismatch at I={handleCurrent:F3} A");
				Assert.Greater(actualBeta, previousBeta,
					$"Polarization angle must strictly increase with current (I={handleCurrent:F3} A)");
				previousBeta = actualBeta;
			}

			// 3. Turn power toggle back OFF -> Update resets current to 0 and returns theta_init
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.ToggleEnabling(false));
			rig.PowerUnit.Update();

			Assert.IsFalse(rig.PowerUnit.IsEnable);
			Assert.AreEqual(0f, GetField<float>(rig.PowerUnit, "_currentPower"), 1e-5f);
			Assert.AreEqual(thetaInit, rig.PowerUnit.GetPolarizationAngle(), 1e-4f);
		}

		[Test]
		public void PowerUnit_GetRotation_ReturnsDegreesAndIntegratesWithLab4Calculation()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());
			rig.Calculation.Init();

			// Pin deterministic theta_init on single-source PowerUnit (distinct from fallback 120 deg)
			// to prove Lab4Calculation reads live beta(I) exclusively from PowerUnit.
			const float powerUnitThetaInit = 124f;
			const float gammaDb = 15f;
			SetField(rig.PowerUnit, "startPolarizationAngle", powerUnitThetaInit);
			SetField(rig.Calculation, "ferriteDiff", gammaDb);

			Assert.AreEqual(powerUnitThetaInit, rig.PowerUnit.InitialPolarizationAngleDeg, 1e-6f);
			Assert.AreEqual(powerUnitThetaInit, rig.Calculation.InitialPolarizationAngleDeg, 1e-6f);

			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.ToggleEnabling(true));
			InvokeMethod(rig.PowerHandle, "SetDefaultValue", 0.5f, 0f, 1f);
			float currentAmp = (float)InvokeMethod(rig.PowerHandle, "GetValue");
			rig.PowerUnit.Update();
			Assert.AreEqual(currentAmp, rig.PowerUnit.CurrentAmp, 1e-5f);

			double expectedBeta = Lab4Math.CalculatePolarizationAngleDeg(powerUnitThetaInit, currentAmp);
			Assert.AreEqual((float)expectedBeta, rig.PowerUnit.GetPolarizationAngle(), 1e-3f);

			// Sweep horn rotation angles in degrees (including negative/wrapped values -> [0, 360))
			float[] testAnglesDeg = { -90f, -45f, 0f, 30f, 45f, 90f, 135f, 180f, 270f };
			foreach (float angleDeg in testAnglesDeg)
			{
				InvokeMethod(rig.RotatableAntenna, "SetDefaultRotation", angleDeg);
				float reportedRotation = rig.PowerUnit.GetRotation();
				float expectedNormalized = ((angleDeg % 360f) + 360f) % 360f;
				Assert.GreaterOrEqual(reportedRotation, 0f, $"GetRotation() must be >= 0 at {angleDeg} deg");
				Assert.Less(reportedRotation, 360f, $"GetRotation() must be < 360 at {angleDeg} deg");
				Assert.AreEqual(expectedNormalized, reportedRotation, 1e-2f, $"GetRotation() mismatch at {angleDeg} deg");

				float calcVal = rig.Calculation.CalculateValue(PowerFactor: 40f, Frequency: 9000f);
				Assert.AreEqual((float)expectedBeta, rig.Calculation.PolarizationAngleDeg, 1e-3f);
				Assert.AreEqual(reportedRotation, rig.Calculation.HornAngleDeg, 1e-3f);

				double expectedSignal = Lab4Math.CalculateSignalSquaredFromCurrent(
					generatorAttenuationDb: 40.0,
					hornAngleDeg: reportedRotation,
					initialPolarizationAngleDeg: powerUnitThetaInit,
					currentAmp: currentAmp,
					ferriteAttenuationDiffDb: gammaDb,
					reversed: false);

				Assert.AreEqual((float)expectedSignal, calcVal, 1e-4f,
					$"Lab4Calculation.CalculateValue mismatch at horn angle {angleDeg} deg");
			}

			// Verify peak at theta == beta(I) and null at theta == beta(I) + 90 deg
			InvokeMethod(rig.RotatableAntenna, "SetDefaultRotation", (float)expectedBeta);
			Assert.AreEqual(1f, rig.Calculation.CalculateValue(40f, 9000f), 1e-3f);

			InvokeMethod(rig.RotatableAntenna, "SetDefaultRotation", (float)(expectedBeta + 90.0));
			Assert.AreEqual(0f, rig.Calculation.CalculateValue(40f, 9000f), 1e-3f);
		}

		[Test]
		public void PowerUnit_RotationText_UpdatesLiveDegreesNormalizesZeroAnd360AndIsNullSafe()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();

			// Null-safety when _rotationText is unassigned
			SetField(rig.PowerUnit, "_rotationText", null);
			Assert.DoesNotThrow(() =>
			{
				RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());
				rig.PowerUnit.Update();
			});

			// Bind live rotation display TMP_Text (P5)
			TextMeshProUGUI rotText = CreateTrackedGameObject("Lab4RotationText").AddComponent<TextMeshProUGUI>();
			rotText.text = "100";
			SetField(rig.PowerUnit, "_rotationText", rotText);

			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());
			Assert.IsTrue(int.TryParse(rotText.text, out int initDeg), $"Init should populate integer degrees, got '{rotText.text}'");
			Assert.GreaterOrEqual(initDeg, 0);
			Assert.Less(initDeg, 360);

			(float inputDeg, string expectedText)[] cases =
			{
				(0f, "0"),
				(45f, "45"),
				(180f, "180"),
				(270f, "270"),
				(-90f, "270"),
				(359.4f, "359"),
				(359.6f, "0"),
				(360f, "0"),
				(-0.01f, "0")
			};

			foreach (var tc in cases)
			{
				InvokeMethod(rig.RotatableAntenna, "SetDefaultRotation", tc.inputDeg);
				rig.PowerUnit.Update();
				Assert.AreEqual(tc.expectedText, rotText.text, $"_rotationText mismatch for input angle {tc.inputDeg} deg");
				Assert.IsFalse(rotText.text.StartsWith("-", StringComparison.Ordinal), "_rotationText must never display negative zero");
			}
		}

		[Test]
		public void PowerUnit_GetRotation_And_ArrowLocalRotation_AreInvariantToRotatedParents()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();

			// Mount antenna and power unit under non-identity rotated parents (e.g. T6.4 stand rearrangement)
			GameObject rotatedAntennaParent = CreateTrackedGameObject("RotatedAntennaParent");
			rotatedAntennaParent.transform.rotation = Quaternion.Euler(25f, 135f, -40f);
			rig.RotatableAntenna.transform.SetParent(rotatedAntennaParent.transform, worldPositionStays: false);

			GameObject rotatedPowerUnitParent = CreateTrackedGameObject("RotatedPowerUnitParent");
			rotatedPowerUnitParent.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
			rig.Arrow.SetParent(rotatedPowerUnitParent.transform, worldPositionStays: false);

			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());
			rig.Calculation.Init();

			// 1. InfiniteRotateInteractable -> PowerUnit.GetRotation() returns [0, 360) in local space regardless of parent rotation
			foreach (float signedDeg in new[] { -90f, -30f, 0f, 45f, 120f, 225f, 355f })
			{
				InvokeMethod(rig.RotatableAntenna, "SetDefaultRotation", signedDeg);
				float reported = rig.PowerUnit.GetRotation();
				float expected = ((signedDeg % 360f) + 360f) % 360f;
				Assert.GreaterOrEqual(reported, 0f);
				Assert.Less(reported, 360f);
				Assert.AreEqual(expected, reported, 0.25f,
					$"PowerUnit.GetRotation() must remain parent-invariant at {signedDeg} deg");
			}

			// 2. AimForResultValue drives _arrow.localRotation around Vector3.right to -_arrowAngleRange (-50 deg) at I = _minPower
			IEnumerator arrowRoutine = (IEnumerator)InvokeMethod(rig.PowerUnit, "AimForResultValue");
			Assert.IsTrue(arrowRoutine.MoveNext());
			Quaternion expectedMinLocalRot = Quaternion.Euler(Vector3.right * -50f);
			Assert.Less(Quaternion.Angle(rig.Arrow.localRotation, expectedMinLocalRot), 0.1f,
				"PowerUnit._arrow.localRotation must point to -50 deg around Vector3.right at I=0 A");

			// 3. Verify mixed-units fix: non-zero _minPower must still start at exact -_arrowAngleRange (-50 deg), not (_minPower - 50)
			SetField(rig.PowerUnit, "_minPower", 0.2f);
			SetField(rig.PowerUnit, "_maxPower", 1.0f);
			SetField(rig.PowerUnit, "_currentPower", 0.2f);
			IEnumerator arrowRoutineNonZeroMin = (IEnumerator)InvokeMethod(rig.PowerUnit, "AimForResultValue");
			Assert.IsTrue(arrowRoutineNonZeroMin.MoveNext());
			Assert.Less(Quaternion.Angle(rig.Arrow.localRotation, expectedMinLocalRot), 0.01f,
				"PowerUnit._arrow.localRotation must use -_arrowAngleRange regardless of _minPower");
		}

		[Test]
		public void PowerUnit_ToggleEnabling_ControlsUrpEmissionColorAndKeywordCleanly()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();
			Color hdrEmission = new Color(16f, 3.45f, 0f, 1f);
			int emissionColorId = Shader.PropertyToID("_EmissionColor");
			if (rig.PowerLamp.sharedMaterial.HasProperty(emissionColorId))
			{
				rig.PowerLamp.sharedMaterial.SetColor(emissionColorId, hdrEmission);
				rig.PowerLamp.sharedMaterial.EnableKeyword("_EMISSION");
			}

			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());

			// Starts OFF: _EMISSION disabled, _EmissionColor forced to black for URP 17 stripped-variant safety
			Assert.IsFalse(rig.PowerUnit.IsEnable);
			Material offMat = rig.PowerLamp.sharedMaterial;
			Assert.IsFalse(offMat.IsKeywordEnabled("_EMISSION"));
			if (offMat.HasProperty(emissionColorId))
			{
				Assert.AreEqual(Color.black, offMat.GetColor(emissionColorId));
			}

			Assert.AreEqual(MaterialGlobalIlluminationFlags.EmissiveIsBlack, offMat.globalIlluminationFlags);

			// Toggle ON: _EMISSION enabled and cached HDR _EmissionColor restored
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.ToggleEnabling(true));
			Assert.IsTrue(rig.PowerUnit.IsEnable);
			Material onMat = rig.PowerLamp.sharedMaterial;
			Assert.IsTrue(onMat.IsKeywordEnabled("_EMISSION"));
			if (onMat.HasProperty(emissionColorId))
			{
				Color actualOn = onMat.GetColor(emissionColorId);
				Assert.AreEqual(hdrEmission.r, actualOn.r, 1e-3f);
				Assert.AreEqual(hdrEmission.g, actualOn.g, 1e-3f);
				Assert.AreEqual(hdrEmission.b, actualOn.b, 1e-3f);
			}

			Assert.AreEqual(MaterialGlobalIlluminationFlags.RealtimeEmissive, onMat.globalIlluminationFlags);

			// Toggle OFF again: back to black & disabled
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.ToggleEnabling(false));
			Assert.IsFalse(rig.PowerUnit.IsEnable);
			Assert.IsFalse(onMat.IsKeywordEnabled("_EMISSION"));
			if (onMat.HasProperty(emissionColorId))
			{
				Assert.AreEqual(Color.black, onMat.GetColor(emissionColorId));
			}
		}

		[Test]
		public void PowerUnit_ChangeWires_TogglesReversedScalesSignalBy10PowGammaOver10AndGuardsReentrancy()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();
			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());
			rig.Calculation.Init();

			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.ToggleEnabling(true));
			InvokeMethod(rig.PowerHandle, "SetDefaultValue", 0.4f, 0f, 1f);
			rig.PowerUnit.Update();

			// Align horn 20 deg off beta so cos^2 != 0
			float beta = rig.PowerUnit.GetPolarizationAngle();
			InvokeMethod(rig.RotatableAntenna, "SetDefaultRotation", beta + 20f);

			foreach (float gammaDb in new[] { 10f, 15f, 20f })
			{
				SetField(rig.Calculation, "ferriteDiff", gammaDb);
				rig.Calculation.reversed = false;
				DOTween.CompleteAll(withCallbacks: false);

				float forwardVal = rig.Calculation.CalculateValue(PowerFactor: 40f, Frequency: 9000f);
				Assert.Greater(forwardVal, 0.5f);

				// Open change wires menu via InteractableButton
				UnityEvent wireBtnClicked = GetField<UnityEvent>(rig.WireChanger, "<Clicked>k__BackingField");
				wireBtnClicked.Invoke();
				Assert.IsTrue(rig.ChangeWiresUi.gameObject.activeSelf);

				// Confirm wire swap -> flips reversed = true, hides UI, reverses paths back to start->end, starts tween
				rig.ConfirmChangeButton.onClick.Invoke();

				Assert.IsFalse(rig.ChangeWiresUi.gameObject.activeSelf);
				Assert.IsTrue(rig.Calculation.reversed);
				Assert.IsTrue(GetField<bool>(rig.PowerUnit, "_inProcess"));

				// Re-entrancy guard: confirming again while _inProcess == true must NOT flip reversed back
				rig.ConfirmChangeButton.onClick.Invoke();
				Assert.IsTrue(rig.Calculation.reversed);

				// Exact attenuation scaling: reversed / forward == 10^(gamma / 10)
				float reversedVal = rig.Calculation.CalculateValue(PowerFactor: 40f, Frequency: 9000f);
				double expectedFactor = Math.Pow(10.0, gammaDb / 10.0);
				Assert.AreEqual(expectedFactor, reversedVal / forwardVal, expectedFactor * 1e-4,
					$"Reversed/Forward ratio must equal 10^(gamma/10) for gamma={gammaDb} dB");

				double expectedReversed = Lab4Math.CalculateSignalSquared(
					40.0, rig.PowerUnit.GetRotation(), beta, gammaDb, reversed: true);
				Assert.AreEqual((float)expectedReversed, reversedVal, (float)(expectedReversed * 1e-4 + 1e-5));

				// Completing the auto-kill sequence despawns it and invokes OnKill -> clears _inProcess
				Sequence seq = GetField<Sequence>(rig.PowerUnit, "_animationSequence");
				Assert.IsNotNull(seq);
				seq.Complete(withCallbacks: true);
				Assert.IsFalse(GetField<bool>(rig.PowerUnit, "_inProcess"));

				// Swap back to forward -> reversed becomes false and signal returns to forwardVal
				rig.PowerUnit.OpenChangeWiresMenu();
				rig.ConfirmChangeButton.onClick.Invoke();
				Assert.IsFalse(rig.Calculation.reversed);
				Assert.AreEqual(forwardVal, rig.Calculation.CalculateValue(40f, 9000f), 1e-5f);

				// Finish second sequence so _inProcess resets cleanly for the next iteration
				Sequence backSeq = GetField<Sequence>(rig.PowerUnit, "_animationSequence");
				Assert.IsNotNull(backSeq);
				backSeq.Complete(withCallbacks: true);
				Assert.IsFalse(GetField<bool>(rig.PowerUnit, "_inProcess"));
			}

			// Cancel button hides menu, preserves reversed flag, and unblocks user input
			rig.InputController.BlockUserInput(true);
			rig.PowerUnit.OpenChangeWiresMenu();
			Assert.IsTrue(rig.ChangeWiresUi.gameObject.activeSelf);
			bool reversedBeforeCancel = rig.Calculation.reversed;

			rig.CancelChangeButton.onClick.Invoke();

			Assert.IsFalse(rig.ChangeWiresUi.gameObject.activeSelf);
			Assert.AreEqual(reversedBeforeCancel, rig.Calculation.reversed);
			Assert.IsFalse(rig.InputController.IsUserInputBlocked);
		}

		[Test]
		public void ChangeWiresUIView_And_ConnectorChoiceUIVIew_WireButtonCallbacksCleanly()
		{
			// 1. ChangeWiresUIView
			GameObject wiresGo = CreateTrackedGameObject("ChangeWiresUiUnit");
			ChangeWiresUIView wiresView = wiresGo.AddComponent<ChangeWiresUIView>();
			Button confirmBtn = CreateButton("ConfirmWiresBtn");
			Button cancelBtn = CreateButton("CancelWiresBtn");
			SetField(wiresView, "_confirmChangeButton", confirmBtn);
			SetField(wiresView, "_cancelChangeButton", cancelBtn);

			int confirmCount = 0;
			int cancelCount = 0;
			wiresView.Init(() => confirmCount++, () => cancelCount++);

			confirmBtn.onClick.Invoke();
			Assert.AreEqual(1, confirmCount);
			Assert.AreEqual(0, cancelCount);

			cancelBtn.onClick.Invoke();
			Assert.AreEqual(1, confirmCount);
			Assert.AreEqual(1, cancelCount);

			// Null-button safety on bare ChangeWiresUIView
			ChangeWiresUIView bareWires = CreateTrackedGameObject("BareChangeWiresUi").AddComponent<ChangeWiresUIView>();
			Assert.DoesNotThrow(() => bareWires.Init(() => { }, () => { }));

			// 2. ConnectorChoiceUIVIew
			GameObject connGo = CreateTrackedGameObject("ConnectorChoiceUiUnit");
			ConnectorChoiceUIVIew connView = connGo.AddComponent<ConnectorChoiceUIVIew>();
			Button backBtn = CreateButton("ConnectorBackBtn");
			Button smoothBtn = CreateButton("ConnectorSmoothBtn");
			Button steppedBtn = CreateButton("ConnectorSteppedBtn");
			SetField(connView, "_backButton", backBtn);
			SetField(connView, "_smoothButton", smoothBtn);
			SetField(connView, "_steppedButton", steppedBtn);

			int smoothCount = 0;
			int steppedCount = 0;
			int backCount = 0;
			connView.Init(() => smoothCount++, () => steppedCount++, () => backCount++);

			smoothBtn.onClick.Invoke();
			Assert.AreEqual(1, smoothCount);
			Assert.AreEqual(0, steppedCount);
			Assert.AreEqual(0, backCount);

			steppedBtn.onClick.Invoke();
			Assert.AreEqual(1, smoothCount);
			Assert.AreEqual(1, steppedCount);
			Assert.AreEqual(0, backCount);

			backBtn.onClick.Invoke();
			Assert.AreEqual(1, smoothCount);
			Assert.AreEqual(1, steppedCount);
			Assert.AreEqual(1, backCount);

			// Null-button safety on bare ConnectorChoiceUIVIew
			ConnectorChoiceUIVIew bareConn = CreateTrackedGameObject("BareConnectorChoiceUi").AddComponent<ConnectorChoiceUIVIew>();
			Assert.DoesNotThrow(() => bareConn.Init(() => { }, () => { }, () => { }));
		}

		[Test]
		public void PowerUnit_WaveguideSectionSwap_DocksSwapsMountsAndUpdatesChangeWiresUIView()
		{
			Lab4PowerRig rig = CreateLab4PowerRig();

			TextMeshProUGUI titleText = CreateTrackedGameObject("ChangeWiresTitleText").AddComponent<TextMeshProUGUI>();
			SetField(rig.ChangeWiresUi, "_titleText", titleText);

			Transform transitParent = CreateTrackedGameObject("WaveguideSections").transform;
			Transform leftMount = CreateTrackedGameObject("LeftMountPoint").transform;
			leftMount.position = new Vector3(-9.34f, 2.32f, -1.54f);
			leftMount.rotation = Quaternion.Euler(0f, 180f, 0f);

			Transform rightMount = CreateTrackedGameObject("RightMountPoint").transform;
			rightMount.position = new Vector3(-9.34f, 2.32f, 1.87f);
			rightMount.rotation = Quaternion.identity;

			Transform genSection = CreateTrackedGameObject("GeneratorWaveguideSection").transform;
			Transform recSection = CreateTrackedGameObject("ReceiverWaveguideSection").transform;

			SetField(rig.PowerUnit, "_generatorWaveguideSection", genSection);
			SetField(rig.PowerUnit, "_receiverWaveguideSection", recSection);
			SetField(rig.PowerUnit, "_leftMountPoint", leftMount);
			SetField(rig.PowerUnit, "_rightMountPoint", rightMount);
			SetField(rig.PowerUnit, "_sectionsTransitParent", transitParent);

			RunAllowingEditModeMaterialLog(() => rig.PowerUnit.Init());

			// Initial forward state: Generator section docked on Left, Receiver section docked on Right
			Assert.IsFalse(rig.Calculation.reversed);
			Assert.AreSame(leftMount, genSection.parent);
			Assert.AreSame(rightMount, recSection.parent);
			Assert.Less(Vector3.Distance(genSection.position, leftMount.position), 1e-4f);
			Assert.Less(Vector3.Distance(recSection.position, rightMount.position), 1e-4f);
			StringAssert.Contains("Прямое включение", titleText.text);

			// Confirm swap -> Reversed: sections exchange mount points cleanly
			rig.PowerUnit.OpenChangeWiresMenu();
			rig.ConfirmChangeButton.onClick.Invoke();
			Assert.IsTrue(rig.Calculation.reversed);
			Assert.IsTrue(rig.PowerUnit.IsInProcess);

			Sequence seq = GetField<Sequence>(rig.PowerUnit, "_animationSequence");
			Assert.IsNotNull(seq);
			seq.Complete(withCallbacks: true);

			Assert.IsFalse(rig.PowerUnit.IsInProcess);
			Assert.AreSame(rightMount, genSection.parent);
			Assert.AreSame(leftMount, recSection.parent);
			Assert.Less(Vector3.Distance(genSection.position, rightMount.position), 1e-4f);
			Assert.Less(Vector3.Distance(recSection.position, leftMount.position), 1e-4f);
			StringAssert.Contains("Обратное включение", titleText.text);

			// Swap back -> Forward: sections return to original mounts
			rig.PowerUnit.OpenChangeWiresMenu();
			rig.ConfirmChangeButton.onClick.Invoke();
			Sequence backSeq = GetField<Sequence>(rig.PowerUnit, "_animationSequence");
			Assert.IsNotNull(backSeq);
			backSeq.Complete(withCallbacks: true);

			Assert.IsFalse(rig.Calculation.reversed);
			Assert.AreSame(leftMount, genSection.parent);
			Assert.AreSame(rightMount, recSection.parent);
			StringAssert.Contains("Прямое включение", titleText.text);
		}

		[Test]
		public void Outline_LoadSmoothNormals_ClonesRuntimeMeshWithoutMutatingSourceMesh()
		{
			// Build a 2-submesh source mesh with empty UV4 to verify Outline never mutates it
			Mesh sourceMesh = Track(new Mesh { name = "SourceTestMesh" });
			sourceMesh.vertices = new[]
			{
				new Vector3(0f, 0f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f),
				new Vector3(0f, 0f, 1f), new Vector3(1f, 0f, 1f), new Vector3(0f, 1f, 1f)
			};
			sourceMesh.normals = new[]
			{
				Vector3.forward, Vector3.forward, Vector3.forward,
				Vector3.back, Vector3.back, Vector3.back
			};
			sourceMesh.subMeshCount = 2;
			sourceMesh.SetTriangles(new[] { 0, 1, 2 }, 0);
			sourceMesh.SetTriangles(new[] { 3, 4, 5 }, 1);

			Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Sprites/Default");
			Material matA = Track(new Material(shader));
			Material matB = Track(new Material(shader));

			GameObject go1 = CreateTrackedGameObject("OutlineTest1");
			MeshFilter mf1 = go1.AddComponent<MeshFilter>();
			mf1.sharedMesh = sourceMesh;
			MeshRenderer mr1 = go1.AddComponent<MeshRenderer>();
			mr1.sharedMaterials = new[] { matA, matB };
			Outline outline1 = go1.AddComponent<Outline>();

			GameObject go2 = CreateTrackedGameObject("OutlineTest2");
			MeshFilter mf2 = go2.AddComponent<MeshFilter>();
			mf2.sharedMesh = sourceMesh;
			MeshRenderer mr2 = go2.AddComponent<MeshRenderer>();
			mr2.sharedMaterials = new[] { matA, matB };
			Outline outline2 = go2.AddComponent<Outline>();

			InvokeMethod(outline1, "Awake");
			InvokeMethod(outline2, "Awake");

			// Source mesh must remain 100% untouched (no UV4 written, no extra submesh appended)
			Assert.AreEqual(0, sourceMesh.uv4.Length, "Outline must never write UV4 onto source Mesh asset.");
			Assert.AreEqual(2, sourceMesh.subMeshCount, "Outline must never mutate subMeshCount on source Mesh asset.");

			// Both MeshFilters must share a single DontSave runtime clone with smooth normals & combined submesh
			Mesh runtimeClone = mf1.sharedMesh;
			Assert.IsNotNull(runtimeClone);
			Assert.AreNotSame(sourceMesh, runtimeClone);
			Assert.AreSame(runtimeClone, mf2.sharedMesh, "Outline should cache and reuse the runtime mesh clone per source mesh.");
			Assert.AreEqual(HideFlags.DontSave, runtimeClone.hideFlags);
			Assert.AreEqual(3, runtimeClone.subMeshCount);

			var smoothUvs = new List<Vector3>();
			runtimeClone.GetUVs(3, smoothUvs);
			Assert.AreEqual(sourceMesh.vertexCount, smoothUvs.Count);

			// Destroying first Outline restores its MeshFilter but keeps shared clone alive for second Outline
			InvokeMethod(outline1, "OnDestroy");
			Assert.AreSame(sourceMesh, mf1.sharedMesh);
			Assert.IsTrue(runtimeClone != null, "Shared runtime clone must remain alive while another Outline references it.");

			// Destroying second Outline restores its MeshFilter and destroys the runtime clone cleanly
			InvokeMethod(outline2, "OnDestroy");
			Assert.AreSame(sourceMesh, mf2.sharedMesh);
			Assert.IsTrue(runtimeClone == null, "Runtime clone should be destroyed once last Outline referencing it is destroyed.");
		}

		[Test]
		public void T65_InputController_OverlayBlocking_RefCountsMultipleOverlaysIndependently()
		{
			InputController inputController = CreateAndRegisterServices(out _);
			object overlayA = new object();
			object overlayB = new object();

			Assert.IsFalse(inputController.IsUserInputBlocked);

			inputController.SetOverlayInputBlocked(overlayA, true);
			Assert.IsTrue(inputController.IsUserInputBlocked);

			inputController.SetOverlayInputBlocked(overlayB, true);
			Assert.IsTrue(inputController.IsUserInputBlocked);

			// Closing overlayA must keep input blocked because overlayB is still open
			inputController.SetOverlayInputBlocked(overlayA, false);
			Assert.IsTrue(inputController.IsUserInputBlocked);

			// Closing overlayB unblocks input
			inputController.SetOverlayInputBlocked(overlayB, false);
			Assert.IsFalse(inputController.IsUserInputBlocked);

			// Explicit BlockUserInput stays independent of overlay ref-count
			inputController.BlockUserInput(true);
			inputController.SetOverlayInputBlocked(overlayA, true);
			inputController.SetOverlayInputBlocked(overlayA, false);
			Assert.IsTrue(inputController.IsUserInputBlocked);
			inputController.BlockUserInput(false);
			Assert.IsFalse(inputController.IsUserInputBlocked);
		}

		[Test]
		public void T65_PlateUiView_TypingDoesNotOverwriteTextMidEdit_AndOnEndEditFormatsClampedValue()
		{
			PlateUiRig rig = CreatePlateUiRig("PlateUiTyping");
			float lastLength = -1f;
			rig.View.Init(() => { }, () => { }, 1f, 200f, 0.1f, 5f, 2f, 10f);
			rig.View.LengthChanged += v => lastLength = v;

			// Typing "5" updates slider & callback without clobbering text to "5.00"
			rig.LengthText.text = "5";
			Assert.AreEqual("5", rig.LengthText.text);
			Assert.AreEqual(5f, rig.LengthSlider.value, 1e-4f);
			Assert.AreEqual(5f, lastLength, 1e-4f);

			// Completing edit via onEndEdit formats the clamped value cleanly
			rig.LengthText.onEndEdit.Invoke("50");
			Assert.AreEqual(50f, rig.LengthSlider.value, 1e-4f);
			Assert.AreEqual(50f.ToString("F", CultureInfo.CurrentCulture), rig.LengthText.text);
		}

		#endregion
	}
}
