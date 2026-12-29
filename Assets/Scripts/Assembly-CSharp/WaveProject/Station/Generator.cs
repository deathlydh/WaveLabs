using System;
using TMPro;
using UnityEngine;
using WaveProject.Configs;
using WaveProject.Interaction;
using WaveProject.Utility;

namespace WaveProject.Station
{
	public class Generator : MonoBehaviour
	{
		[SerializeField]
		[Min(0f)]
		[Header("Frequency settings")]
		private float _defaultFrequency = 8000f;

		[SerializeField]
		private RotateInteractable _frequencyHandle;

		[SerializeField]
		private TMP_Text _textFrequency;

#pragma warning disable CS0414
		[Header("DB weakening settings")]
		[Min(0f)]
		[SerializeField]
		private float _defaultDBWeakening = 30f;
#pragma warning restore CS0414

		[SerializeField]
		private RotateInteractable _DBWeakeningHandle;

		[SerializeField]
		private TMP_Text _textDBWeakening;

		[Header("Power settings")]
		[Min(0f)]
		[SerializeField]
		private float _defaultPower = 10f;

		[SerializeField]
		private Toggle _powerToggle;

		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[SerializeField]
		private RotateInteractable _powerHandle;

		[SerializeField]
		[Space]
		private Receiver _receiver;

		private float _minFrequency;

		private float _maxFrequency;

		private float _frequencyStep;

		private float _currentFrequency;

		private float _minDBWeakening;

		private float _maxDBWeakening;

		private float _DBWeakeningStep;

		private float _currentDBWeakening;

		private float _maxPower;

		private float _powerStep;

		private float _currentPower;

		private bool _isEnable;

		private bool DBhandleIsActive;

		public bool IsEnable => _isEnable;

		private void OnValidate()
		{
			if (_defaultFrequency > InteractionSettings.MAX_FREQUENCY)
			{
				_defaultFrequency = InteractionSettings.MAX_FREQUENCY;
			}

			if (InteractionSettings.Data != null && _defaultPower > InteractionSettings.Data.MaxPower)
			{
				_defaultPower = InteractionSettings.Data.MaxPower;
			}
		}

		public void Init(bool useExtraHandles)
		{
			LoadData();

			_frequencyHandle.Init();
			_frequencyHandle.SetDefaultValue(_defaultFrequency, _minFrequency, _maxFrequency);

			_powerToggle.Init();
			_powerToggle.SetDefaultToggledState(false);
			_powerToggle.Toggled.AddListener(ToggleEnabling);
			ToggleEnabling(false);

			if (useExtraHandles)
			{
				DBhandleIsActive = true;
				_DBWeakeningHandle.Init();
				_DBWeakeningHandle.SetDefaultValue(InteractionSettings.MIN_WEAKENING, _minDBWeakening, _maxDBWeakening);
			}
			else
			{
				_powerHandle.Init();
				_powerHandle.SetDefaultValue(_defaultPower, 0f, _maxPower);
			}
		}

		private void LoadData()
		{
			_minDBWeakening = InteractionSettings.MIN_WEAKENING;
			_maxDBWeakening = InteractionSettings.MAX_WEAKENING;
			_minFrequency = InteractionSettings.MIH_FREQUENCY;
			_maxFrequency = InteractionSettings.MAX_FREQUENCY;

			_maxPower = InteractionSettings.Data.MaxPower;
			_frequencyStep = InteractionSettings.Data.FrequencyStep;
			_DBWeakeningStep = InteractionSettings.Data.WeakeningStep;
			_powerStep = InteractionSettings.Data.PowerStep;
		}

		private void Update()
		{
			_currentFrequency = _isEnable
				? Utils.RoundToIncrement(_frequencyHandle.GetValue(), _frequencyStep)
				: 0f;

			_currentPower = (_isEnable && !DBhandleIsActive)
				? Utils.RoundToIncrement(_powerHandle.GetValue(), _powerStep)
				: 0f;

			_currentDBWeakening = (_isEnable && DBhandleIsActive)
				? Utils.RoundToIncrement(_DBWeakeningHandle.GetValue(), _DBWeakeningStep)
				: 0f;

			SendData();
		}

		public void ToggleEnabling(bool value)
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
		}

		private void SendData()
		{
			_textFrequency.text = $"{MathF.Round(_currentFrequency)}";
			_receiver.SendFrequency(_currentFrequency);

			if (DBhandleIsActive)
			{
				_textDBWeakening.text = $"{MathF.Round(_currentDBWeakening)}";
				// Lab 4 (useExtraHandles == true): passes n_г in [20, 80] dB (0 when generator off).
				// Lab4Calculation converts dB to U_г = 10^((40 - n_г) / 20) per docs/MATH_MODELS.md.
				_receiver.SendPowerFactor(_currentDBWeakening);
			}
			else
			{
				// Labs 1-3: maps _currentPower in [0, _maxPower] to n_г in [0, 2] (0 when generator off).
				float powerFactor = _maxPower > 0f ? _currentPower * 2f / _maxPower : 0f;
				_receiver.SendPowerFactor(powerFactor);
			}
		}
	}
}
