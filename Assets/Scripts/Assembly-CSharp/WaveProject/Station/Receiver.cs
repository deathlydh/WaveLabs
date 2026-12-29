using System;
using System.Collections;
using TMPro;
using UnityEngine;
using WaveProject.Configs;
using WaveProject.Interaction;
using WaveProject.Utility;

namespace WaveProject.Station
{
	public class Receiver : MonoBehaviour
	{
		[SerializeField]
		[Min(0f)]
		public float _defaultScaleFactor = 1f;

		[Min(0f)]
		[SerializeField]
		private float _defaultMultiplierFactor = 1f;

		[SerializeField]
		private StateRotateInteractable _scaleMultiplierHandle;

		[SerializeField]
		private RotateInteractable _scaleFactorHandle;

		[SerializeField]
		private RotateInteractable _zeroOffsetHandle;

		[SerializeField]
		private Switcher _zeroSwitcher;

		[SerializeField]
		private Switcher _powerSwitcher;

		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[SerializeField]
		private MeshRenderer _powerZeroOffsetMeshRenderer;

		[Space]
		[SerializeField]
		private TMP_Text _text;

		[SerializeField]
		private float _arrowAngleRange = 70f;

		[SerializeField]
		private Transform _arrow;

		[Space]
		[SerializeField]
		private Calculator calculator;

		private int _speedFactor;

		private float _speedToTarget;

		private float _maxScaleFactor;

		private float _maxMultiplierFactor;

		private float _startZeroOffsetFactor;

		private float _minZeroOffsetFactor;

		private float _maxZeroOffsetFactor;

		private bool _isEnable;

		private bool _multiplierIsEnabled;

		private bool _isZeroOffset;

		private float _zeroOffset;

		private float _result;

		public float PowerFactor { get; private set; }

		public float Frequency { get; private set; }

		private float CurrentTarget =>
			Math.Clamp(_isEnable ? (_result + _zeroOffset) : 0f, _minZeroOffsetFactor, 100f);

		private void OnValidate()
		{
			if (InteractionSettings.Data == null)
			{
				return;
			}

			if (_defaultScaleFactor > InteractionSettings.Data.MaxReceiverScaleFactor)
			{
				_defaultScaleFactor = InteractionSettings.Data.MaxReceiverScaleFactor;
			}

			if (_defaultMultiplierFactor > InteractionSettings.Data.MaxReceiverMultiplierFactor)
			{
				_defaultMultiplierFactor = InteractionSettings.Data.MaxReceiverMultiplierFactor;
			}
		}

		public void Init(bool useExtraHandles)
		{
			LoadData();
			StartCoroutine(AimForResultValue());

			// Initial zero-set n_ун in [0.04, 0.15] scaled to [0, 100] meter divisions -> [4, 15].
			_zeroOffset = UnityEngine.Random.Range(_startZeroOffsetFactor, _maxZeroOffsetFactor);

			_scaleFactorHandle.Init();
			_scaleFactorHandle.SetDefaultValue(_defaultScaleFactor, 0f, _maxScaleFactor);

			if (useExtraHandles)
			{
				_multiplierIsEnabled = true;
				_scaleMultiplierHandle.Init();
				_scaleMultiplierHandle.SetDefaultValue(_defaultMultiplierFactor);
			}

			_zeroOffsetHandle.Init();
			_zeroOffsetHandle.SetDefaultValue(_zeroOffset, _minZeroOffsetFactor, _maxZeroOffsetFactor);

			_zeroSwitcher.Init();
			_zeroSwitcher.SetDefaultToggledState(false);
			_zeroSwitcher.Toggled.AddListener(ToggleZeroSetter);
			ToggleZeroSetter(false);

			_powerSwitcher.Init();
			_powerSwitcher.SetDefaultToggledState(false);
			_powerSwitcher.Toggled.AddListener(TogglePower);
			TogglePower(false);

			calculator.Init();
		}

		private void LoadData()
		{
			_maxScaleFactor = InteractionSettings.Data.MaxReceiverScaleFactor;
			_startZeroOffsetFactor = InteractionSettings.Data.StartZeroOffsetFactor;
			_minZeroOffsetFactor = InteractionSettings.Data.MinZeroOffsetFactor;
			_maxZeroOffsetFactor = InteractionSettings.Data.MaxZeroOffsetFactor;
			_maxMultiplierFactor = InteractionSettings.Data.MaxReceiverMultiplierFactor;
			_speedToTarget = InteractionSettings.Data.ReceiverArrowSpeedToTarget;
		}

		public void TogglePower(bool value)
		{
			_isEnable = value;
			if (value)
			{
				_powerMeshRenderer.material.EnableKeyword("_EMISSION");
			}
			else
			{
				_powerMeshRenderer.material.DisableKeyword("_EMISSION");
			}

			if (_isEnable && _isZeroOffset)
			{
				_powerZeroOffsetMeshRenderer.material.EnableKeyword("_EMISSION");
			}
			else
			{
				_powerZeroOffsetMeshRenderer.material.DisableKeyword("_EMISSION");
			}
		}

		public void ToggleZeroSetter(bool value)
		{
			_isZeroOffset = value;
			if (_isEnable && value)
			{
				_powerZeroOffsetMeshRenderer.material.EnableKeyword("_EMISSION");
			}
			else
			{
				_powerZeroOffsetMeshRenderer.material.DisableKeyword("_EMISSION");
			}
		}

		public void SendPowerFactor(float power)
		{
			PowerFactor = power;
		}

		public void SendFrequency(float frequency)
		{
			Frequency = frequency;
		}

		private void Update()
		{
			_speedFactor = _isZeroOffset ? 2 : 1;

			if (!_isEnable)
			{
				_zeroOffset = 0f;
				_result = 0f;
				return;
			}

			_zeroOffset = _zeroOffsetHandle.GetValue();

			if (Frequency == 0f)
			{
				_result = 0f;
				return;
			}

			_defaultScaleFactor = _scaleFactorHandle.GetValue();

			if (_multiplierIsEnabled)
			{
				float multiplier = _scaleMultiplierHandle.GetValue();
				if (multiplier != 0f)
				{
					_defaultScaleFactor /= multiplier;
				}
			}

			float calculatedValue = calculator != null ? calculator.CalculateValue(PowerFactor, Frequency) : 0f;
			_result = float.IsNaN(calculatedValue) ? 0f : calculatedValue * _defaultScaleFactor * 100f;
		}

		private IEnumerator AimForResultValue()
		{
			float currentValue = 0f;
			float minValue = _minZeroOffsetFactor;

			while (true)
			{
				float target = (_isEnable && _isZeroOffset) ? _zeroOffset : CurrentTarget;
				currentValue = Mathf.Lerp(currentValue, target, _speedToTarget * _speedFactor * Time.deltaTime);

				double roundedValue = Math.Clamp(Math.Round(currentValue), minValue, 100.0);
				_text.text = $"{roundedValue}";
				_arrow.rotation = Utils.GetRotationInRange(currentValue, minValue, 100f, -_arrowAngleRange, _arrowAngleRange, Vector3.right);

				yield return null;
			}
		}
	}
}
