using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using WaveProject.Configs;
using WaveProject.Interaction;
using WaveProject.PhysicsModels;
using WaveProject.Services;
using WaveProject.UserInput;
using WaveProject.Utility;

namespace WaveProject
{
	public class PowerUnit : MonoBehaviour
	{
		[SerializeField]
		private InfiniteRotateInteractable _rotatableAntenna;

		[SerializeField]
		private Toggle _powerToggle;

		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[SerializeField]
		private RotateInteractable _powerHandle;

		[Min(0f)]
		[SerializeField]
		private float _defaultPower;

		[Min(0f)]
		[SerializeField]
		private float _maxPower = 1f;

		[Min(0f)]
		[SerializeField]
		private float _minPower;

		[Space]
		[SerializeField]
		private TMP_Text _powerText;

		[SerializeField]
		private TMP_Text _rotationText;

		[Space]
		[SerializeField]
		private float _arrowAngleRange = 70f;

		[SerializeField]
		private Transform _arrow;

		[SerializeField]
		private int _arrowSpeedFactor = 1;

		[SerializeField]
		private float _arrowSpeedToTarget = 1f;

		[Space]
		[SerializeField]
		private InteractableButton _wireChanger;

		[SerializeField]
		private InteractableButton[] _extraWireChangers;

		[SerializeField]
		private ChangeWiresUIView _changeWireUiView;

		[SerializeField]
		private Lab4Calculation calculator;

		[SerializeField]
		[Space]
		public float animationTime = 2f;

		[SerializeField]
		public List<GameObject> GeneratorWirePath;

		[SerializeField]
		public List<GameObject> ReceiverWirePath;

		[SerializeField]
		public GameObject GeneratorWire;

		[SerializeField]
		public GameObject ReceiverWire;

		[Header("Waveguide Section Swap (Lab 4 P7)")]
		[SerializeField]
		private Transform _generatorWaveguideSection;

		[SerializeField]
		private Transform _receiverWaveguideSection;

		[SerializeField]
		private Transform _leftMountPoint;

		[SerializeField]
		private Transform _rightMountPoint;

		[SerializeField]
		private Transform _sectionsTransitParent;

		[SerializeField]
		private float _sectionDetachDistance = 0.24f;

		[SerializeField]
		private float _transitBackX = -9.98f;

		[SerializeField]
		private float _generatorTransitY = 2.66f;

		[SerializeField]
		private float _receiverTransitY = 2.42f;

		[SerializeField]
		private Lab4CableRouter _cableRouter;

		private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

		private Sequence _animationSequence;

		private bool _inProcess;

		private float _currentPower;

		private bool _isEnable;

		private float startPolarizationAngle;

		private float polarizationAngle;

		private bool _isPolarizationAngleInitialized;

		private Color _cachedPowerEmissionColor = Color.black;

		private bool _hasCachedPowerEmissionColor;

		private InputController _inputController;

		public bool IsEnable => _isEnable;

		public bool IsReversed => calculator != null && calculator.reversed;

		public bool IsInProcess => _inProcess;

		public Transform GeneratorWaveguideSection => _generatorWaveguideSection;

		public Transform ReceiverWaveguideSection => _receiverWaveguideSection;

		public Transform LeftMountPoint => _leftMountPoint;

		public Transform RightMountPoint => _rightMountPoint;

		/// <summary>
		/// Single source of truth for Lab 4 initial polarization angle theta_init in [110, 130] deg.
		/// </summary>
		public float InitialPolarizationAngleDeg => startPolarizationAngle;

		public bool HasInitialPolarizationAngle =>
			_isPolarizationAngleInitialized ||
			(Lab4Math.IsFinite(startPolarizationAngle) && startPolarizationAngle > 0f);

		public float CurrentAmp => _currentPower;

		private bool HasWaveguideSections =>
			_generatorWaveguideSection != null &&
			_receiverWaveguideSection != null &&
			_leftMountPoint != null &&
			_rightMountPoint != null;

		public void Init()
		{
			LoadData();

			startPolarizationAngle = UnityEngine.Random.Range(
				(float)Lab4Math.MinInitialPolarizationAngleDeg,
				(float)Lab4Math.MaxInitialPolarizationAngleDeg);
			_isPolarizationAngleInitialized = true;
			polarizationAngle = (float)Lab4Math.CalculatePolarizationAngleDeg(startPolarizationAngle, _currentPower);

			if (_rotatableAntenna != null)
			{
				_rotatableAntenna.Init();
				_rotatableAntenna.SetDefaultRotation(UnityEngine.Random.Range(-90, 90));
			}

			UpdateRotationText();

			InitWireChangerButton(_wireChanger);
			if (_extraWireChangers != null)
			{
				for (int i = 0; i < _extraWireChangers.Length; i++)
				{
					InitWireChangerButton(_extraWireChangers[i]);
				}
			}

			if (_changeWireUiView != null)
			{
				_changeWireUiView.Init(ChangeWires, Cancel);
				_changeWireUiView.SetReversedState(IsReversed);
			}

			if (_powerHandle != null)
			{
				_powerHandle.Init();
				float clampedDefault = _maxPower >= _minPower
					? Mathf.Clamp(_defaultPower, _minPower, _maxPower)
					: _minPower;
				_powerHandle.SetDefaultValue(clampedDefault, _minPower, _maxPower);
			}

			if (_powerToggle != null)
			{
				_powerToggle.Init();
				_powerToggle.SetDefaultToggledState(false);
				if (_powerToggle.Toggled != null)
				{
					_powerToggle.Toggled.RemoveListener(ToggleEnabling);
					_powerToggle.Toggled.AddListener(ToggleEnabling);
				}
			}

			ToggleEnabling(false);

			if (ServiceManager.TryGetService(out InputController inputController))
			{
				_inputController = inputController;
			}

			GeneratorWirePath?.Reverse();
			ReceiverWirePath?.Reverse();

			if (HasWaveguideSections)
			{
				DockSectionsImmediate(IsReversed);
			}

			_cableRouter?.UpdateAllCables();

			StartCoroutine(AimForResultValue());
		}

		private void InitWireChangerButton(InteractableButton button)
		{
			if (button == null)
			{
				return;
			}

			button.Init();
			if (button.Clicked != null)
			{
				button.Clicked.RemoveListener(OpenChangeWiresMenu);
				button.Clicked.AddListener(OpenChangeWiresMenu);
			}
		}

		private void LoadData()
		{
			if (InteractionSettings.Data != null)
			{
				_maxPower = InteractionSettings.Data.MaxElectricPower;
			}
		}

		public void Update()
		{
			_arrowSpeedFactor = _isEnable ? 1 : 2;
			if (_isEnable && _powerHandle != null)
			{
				float handleValue = _powerHandle.GetValue();
				_currentPower = Lab4Math.IsFinite(handleValue)
					? Mathf.Clamp(handleValue, _minPower, _maxPower)
					: 0f;
			}
			else
			{
				_currentPower = 0f;
			}

			polarizationAngle = (float)Lab4Math.CalculatePolarizationAngleDeg(startPolarizationAngle, _currentPower);

			if (_powerText != null)
			{
				_powerText.text = $"{_currentPower:0.00}";
			}

			UpdateRotationText();
		}

		private void UpdateRotationText()
		{
			if (_rotationText == null)
			{
				return;
			}

			float normalized = Mathf.Repeat(GetRotation(), 360f);
			float rounded = MathF.Round(normalized);
			if (rounded == 0f || rounded >= 360f)
			{
				rounded = 0f;
			}

			_rotationText.text = $"{rounded}";
		}

		public void ToggleEnabling(bool value)
		{
			_isEnable = value;
			if (_powerMeshRenderer == null)
			{
				return;
			}

			Material sharedMat = _powerMeshRenderer.sharedMaterial;
			if (!_hasCachedPowerEmissionColor && sharedMat != null && sharedMat.HasProperty(EmissionColorId))
			{
				_cachedPowerEmissionColor = sharedMat.GetColor(EmissionColorId);
				_hasCachedPowerEmissionColor = true;
			}

			Material mat = Application.isPlaying ? _powerMeshRenderer.material : _powerMeshRenderer.sharedMaterial;
			if (mat == null)
			{
				return;
			}

			if (value)
			{
				mat.EnableKeyword("_EMISSION");
				if (mat.HasProperty(EmissionColorId))
				{
					mat.SetColor(EmissionColorId, _hasCachedPowerEmissionColor ? _cachedPowerEmissionColor : Color.white);
				}

				mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
			}
			else
			{
				mat.DisableKeyword("_EMISSION");
				if (mat.HasProperty(EmissionColorId))
				{
					mat.SetColor(EmissionColorId, Color.black);
				}

				mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
			}
		}

		public float GetRotation()
		{
			if (_rotatableAntenna == null)
			{
				return 0f;
			}

			float rotation = _rotatableAntenna.GetRotation();
			return Lab4Math.IsFinite(rotation) ? rotation : 0f;
		}

		public float GetPolarizationAngle()
		{
			polarizationAngle = (float)Lab4Math.CalculatePolarizationAngleDeg(startPolarizationAngle, _currentPower);
			return polarizationAngle;
		}

		private IEnumerator AimForResultValue()
		{
			float currentValue = _minPower;

			while (true)
			{
				currentValue = Mathf.Lerp(currentValue, _currentPower, _arrowSpeedToTarget * _arrowSpeedFactor * Time.deltaTime);
				if (_arrow != null)
				{
					_arrow.localRotation = _maxPower > _minPower
						? Utils.GetRotationInRange(
							currentValue,
							_minPower,
							_maxPower,
							-_arrowAngleRange,
							_arrowAngleRange,
							Vector3.right)
						: Quaternion.Euler(Vector3.right * -_arrowAngleRange);
				}

				yield return null;
			}
		}

		public void OpenChangeWiresMenu()
		{
			if (_inProcess)
			{
				return;
			}

			if (_changeWireUiView != null)
			{
				_changeWireUiView.SetReversedState(IsReversed);
				_changeWireUiView.gameObject.SetActive(true);
			}

			_inputController?.BlockUserInput(true);
		}

		private void ChangeWires()
		{
			if (_inProcess)
			{
				if (_changeWireUiView != null)
				{
					_changeWireUiView.gameObject.SetActive(false);
				}

				_inputController?.BlockUserInput(false);
				return;
			}

			if (_changeWireUiView != null)
			{
				_changeWireUiView.gameObject.SetActive(false);
			}

			_inputController?.BlockUserInput(false);

			_inProcess = true;

			if (calculator != null)
			{
				calculator.reversed = !calculator.reversed;
			}

			bool targetReversed = IsReversed;
			if (_changeWireUiView != null)
			{
				_changeWireUiView.SetReversedState(targetReversed);
			}

			GeneratorWirePath?.Reverse();
			ReceiverWirePath?.Reverse();

			_animationSequence?.Kill();
			_animationSequence = DOTween.Sequence();

			if (HasWaveguideSections)
			{
				BuildWaveguideSwapSequence(_animationSequence, targetReversed);
			}
			else
			{
				if (GeneratorWire != null && GeneratorWirePath != null && GeneratorWirePath.Count > 0)
				{
					Vector3[] generatorWaypoints = GeneratorWirePath.Select(a => a.transform.position).ToArray();
					_animationSequence.Insert(0f, GeneratorWire.transform.DOPath(generatorWaypoints, animationTime, PathType.CatmullRom));
				}

				if (ReceiverWire != null && ReceiverWirePath != null && ReceiverWirePath.Count > 0)
				{
					Vector3[] receiverWaypoints = ReceiverWirePath.Select(a => a.transform.position).ToArray();
					_animationSequence.Insert(0f, ReceiverWire.transform.DOPath(receiverWaypoints, animationTime, PathType.CatmullRom));
				}
			}

			_animationSequence.OnKill(() => _inProcess = false);
		}

		private void BuildWaveguideSwapSequence(Sequence sequence, bool targetReversed)
		{
			Transform transitParent = _sectionsTransitParent != null ? _sectionsTransitParent : transform.parent;
			_generatorWaveguideSection.SetParent(transitParent, worldPositionStays: true);
			_receiverWaveguideSection.SetParent(transitParent, worldPositionStays: true);

			Transform genTargetMount = targetReversed ? _rightMountPoint : _leftMountPoint;
			Transform recTargetMount = targetReversed ? _leftMountPoint : _rightMountPoint;

			float total = Mathf.Max(0.25f, animationTime);
			float detachTime = total * 0.22f;
			float transitTime = total * 0.56f;
			float dockTime = total * 0.22f;

			AppendSectionSwapTweens(
				sequence,
				_generatorWaveguideSection,
				genTargetMount,
				_transitBackX,
				_generatorTransitY,
				detachTime,
				transitTime,
				dockTime);

			AppendSectionSwapTweens(
				sequence,
				_receiverWaveguideSection,
				recTargetMount,
				_transitBackX - 0.14f,
				_receiverTransitY,
				detachTime,
				transitTime,
				dockTime);

			sequence.OnUpdate(() => _cableRouter?.UpdateAllCables());
			sequence.OnComplete(() =>
			{
				DockSectionsImmediate(targetReversed);
				_cableRouter?.UpdateAllCables();
			});
		}

		private void AppendSectionSwapTweens(
			Sequence sequence,
			Transform section,
			Transform targetMount,
			float transitX,
			float transitY,
			float detachTime,
			float transitTime,
			float dockTime)
		{
			Vector3 startPos = section.position;
			Vector3 detachPos = startPos + section.forward * _sectionDetachDistance;
			Vector3 approachPos = targetMount.position + targetMount.forward * _sectionDetachDistance;

			float midZ = (detachPos.z + approachPos.z) * 0.5f;
			Vector3 midBackPos = new Vector3(transitX, transitY, midZ);
			Vector3 preBackPos = new Vector3(
				Mathf.Min(detachPos.x - 0.35f, transitX + 0.10f),
				Mathf.Lerp(detachPos.y, transitY, 0.75f),
				Mathf.Lerp(detachPos.z, midZ, 0.35f));
			Vector3 postBackPos = new Vector3(
				Mathf.Min(approachPos.x - 0.35f, transitX + 0.10f),
				Mathf.Lerp(approachPos.y, transitY, 0.75f),
				Mathf.Lerp(midZ, approachPos.z, 0.65f));

			// Phase 1: Axial detach straight back off current flange
			sequence.Insert(0f, section.DOMove(detachPos, detachTime).SetEase(Ease.OutCubic));

			// Phase 2: Smooth arc strictly behind PowerUnit front face and above PowerUnit body + 180 deg turn
			Vector3[] transitWaypoints = { preBackPos, midBackPos, postBackPos, approachPos };
			sequence.Insert(detachTime, section.DOPath(transitWaypoints, transitTime, PathType.CatmullRom).SetEase(Ease.InOutSine));

			Quaternion startRot = section.rotation;
			float rotProgress = 0f;
			sequence.Insert(
				detachTime,
				DOTween.To(
					() => rotProgress,
					t =>
					{
						rotProgress = t;
						if (section != null && targetMount != null)
						{
							section.rotation = Quaternion.Slerp(startRot, targetMount.rotation, t);
						}
					},
					1f,
					transitTime).SetEase(Ease.InOutSine));

			// Phase 3: Axial dock onto live target mount pose (stays exact even if left horn rotated mid-swap)
			float dockProgress = 0f;
			sequence.Insert(
				detachTime + transitTime,
				DOTween.To(
					() => dockProgress,
					t =>
					{
						dockProgress = t;
						if (section != null && targetMount != null)
						{
							Vector3 liveApproach = targetMount.position + targetMount.forward * _sectionDetachDistance;
							section.position = Vector3.Lerp(liveApproach, targetMount.position, t);
							section.rotation = targetMount.rotation;
						}
					},
					1f,
					dockTime).SetEase(Ease.InCubic));
		}

		public void DockSectionsImmediate(bool reversedState)
		{
			if (!HasWaveguideSections)
			{
				return;
			}

			Transform genMount = reversedState ? _rightMountPoint : _leftMountPoint;
			Transform recMount = reversedState ? _leftMountPoint : _rightMountPoint;

			DockSectionToMount(_generatorWaveguideSection, genMount);
			DockSectionToMount(_receiverWaveguideSection, recMount);
		}

		private static void DockSectionToMount(Transform section, Transform mount)
		{
			if (section == null || mount == null)
			{
				return;
			}

			section.SetParent(mount, worldPositionStays: false);
			section.localPosition = Vector3.zero;
			section.localRotation = Quaternion.identity;
		}

		private void Cancel()
		{
			if (_changeWireUiView != null)
			{
				_changeWireUiView.gameObject.SetActive(false);
			}

			_inputController?.BlockUserInput(false);
		}

		private void OnDestroy()
		{
			_animationSequence?.Kill();
			_animationSequence = null;
			_inProcess = false;
		}
	}
}
