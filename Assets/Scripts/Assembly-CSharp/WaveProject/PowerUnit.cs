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

		private Sequence _animationSequence;

		private bool _inProcess;

		private float _currentPower;

		private bool _isEnable;

		private float startPolarizationAngle;

		private float polarizationAngle;

		private InputController _inputController;

		public bool IsEnable => _isEnable;

		public void Init()
		{
			LoadData();

			startPolarizationAngle = UnityEngine.Random.Range(
				(float)Lab4Math.MinInitialPolarizationAngleDeg,
				(float)Lab4Math.MaxInitialPolarizationAngleDeg);
			polarizationAngle = (float)Lab4Math.CalculatePolarizationAngleDeg(startPolarizationAngle, _currentPower);

			if (_rotatableAntenna != null)
			{
				_rotatableAntenna.Init();
				_rotatableAntenna.SetDefaultRotation(UnityEngine.Random.Range(-90, 90));
			}

			if (_wireChanger != null)
			{
				_wireChanger.Init();
				_wireChanger.Clicked.AddListener(OpenChangeWiresMenu);
			}

			if (_changeWireUiView != null)
			{
				_changeWireUiView.Init(ChangeWires, Cancel);
			}

			if (_powerHandle != null)
			{
				_powerHandle.Init();
				_powerHandle.SetDefaultValue(_defaultPower, 0f, _maxPower);
			}

			if (_powerToggle != null)
			{
				_powerToggle.Init();
				_powerToggle.SetDefaultToggledState(false);
				_powerToggle.Toggled.AddListener(ToggleEnabling);
			}

			ToggleEnabling(false);

			if (ServiceManager.TryGetService(out InputController inputController))
			{
				_inputController = inputController;
			}

			GeneratorWirePath?.Reverse();
			ReceiverWirePath?.Reverse();

			StartCoroutine(AimForResultValue());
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
			_currentPower = (_isEnable && _powerHandle != null) ? _powerHandle.GetValue() : 0f;
			polarizationAngle = (float)Lab4Math.CalculatePolarizationAngleDeg(startPolarizationAngle, _currentPower);

			if (_powerText != null)
			{
				_powerText.text = $"{_currentPower:0.00}";
			}
		}

		public void ToggleEnabling(bool value)
		{
			_isEnable = value;
			if (_powerMeshRenderer == null)
			{
				return;
			}

			if (value)
			{
				_powerMeshRenderer.material.EnableKeyword("_EMISSION");
			}
			else
			{
				_powerMeshRenderer.material.DisableKeyword("_EMISSION");
			}
		}

		public float GetRotation()
		{
			return _rotatableAntenna != null ? _rotatableAntenna.GetRotation() : 0f;
		}

		public float GetPolarizationAngle()
		{
			polarizationAngle = (float)Lab4Math.CalculatePolarizationAngleDeg(startPolarizationAngle, _currentPower);
			return polarizationAngle;
		}

		private IEnumerator AimForResultValue()
		{
			float currentValue = 0f;

			while (true)
			{
				currentValue = Mathf.Lerp(currentValue, _currentPower, _arrowSpeedToTarget * _arrowSpeedFactor * Time.deltaTime);
				if (_arrow != null)
				{
					_arrow.rotation = Utils.GetRotationInRange(
						currentValue,
						_minPower,
						_maxPower,
						_minPower - _arrowAngleRange,
						_arrowAngleRange,
						Vector3.right);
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

			GeneratorWirePath?.Reverse();
			ReceiverWirePath?.Reverse();

			_animationSequence?.Kill();
			_animationSequence = DOTween.Sequence();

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

			_animationSequence.OnKill(() => _inProcess = false);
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
