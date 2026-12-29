using System;
using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI
{
	public class PlateUiView : MonoBehaviour
	{
		[Space]
		[SerializeField]
		private Slider _lengthSlider;

		[SerializeField]
		private Slider _thicknessSlider;

		[SerializeField]
		private Slider _resistanceSlider;

		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

		[SerializeField]
		[Space]
		private TMP_InputField _lengthText;

		[SerializeField]
		private TMP_InputField _thicknessText;

		[SerializeField]
		private TMP_InputField _resistanceText;

		[Space]
		[SerializeField]
		private GameObject _resistance;

		[Space]
		[SerializeField]
		private Button _backButton;

		[SerializeField]
		private Button _createButton;

		private bool _lengthConfigured;

		private bool _thicknessConfigured;

		private bool _resistanceConfigured;

		private Coroutine _waitConfiguredCoroutine;

		public event Action<float> LengthChanged;

		public event Action<float> ThicknessChanged;

		public event Action<float> ResistanceChanged;

		public void Init(
			Action create,
			Action back,
			float lengthMinValue,
			float lengthMaxValue,
			float thicknessMinValue,
			float thicknessMaxValue,
			float resistanceMinValue,
			float resistanceMaxValue)
		{
			_lengthSlider.minValue = lengthMinValue;
			_lengthSlider.maxValue = lengthMaxValue;
			_lengthSlider.SetValueWithoutNotify(lengthMinValue);

			_thicknessSlider.minValue = thicknessMinValue;
			_thicknessSlider.maxValue = thicknessMaxValue;
			_thicknessSlider.SetValueWithoutNotify(thicknessMinValue);

			_resistanceSlider.minValue = resistanceMinValue;
			_resistanceSlider.maxValue = resistanceMaxValue;
			_resistanceSlider.SetValueWithoutNotify(resistanceMinValue);

			_lengthSlider.onValueChanged.AddListener(v => ChangeLength(v, updateInputField: true));
			_thicknessSlider.onValueChanged.AddListener(v => ChangeThickness(v, updateInputField: true));
			_resistanceSlider.onValueChanged.AddListener(v => ChangeResistance(v, updateInputField: true));

			_lengthText.onValueChanged.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeLength(parsed, updateInputField: false);
				}
			});
			_lengthText.onEndEdit.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeLength(parsed, updateInputField: true);
				}
			});

			_thicknessText.onValueChanged.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeThickness(parsed, updateInputField: false);
				}
			});
			_thicknessText.onEndEdit.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeThickness(parsed, updateInputField: true);
				}
			});

			_resistanceText.onValueChanged.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeResistance(parsed, updateInputField: false);
				}
			});
			_resistanceText.onEndEdit.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeResistance(parsed, updateInputField: true);
				}
			});

			_backButton.onClick.AddListener(() => back?.Invoke());
			_createButton.onClick.AddListener(() => create?.Invoke());
			_createButton.interactable = false;
		}

		private void ChangeLength(float value, bool updateInputField)
		{
			value = Mathf.Clamp(value, _lengthSlider.minValue, _lengthSlider.maxValue);
			_lengthSlider.SetValueWithoutNotify(value);
			_lengthConfigured = true;
			if (updateInputField)
			{
				ChangeParameter(_lengthText, value);
			}
			LengthChanged?.Invoke(value);
		}

		private void ChangeThickness(float value, bool updateInputField)
		{
			value = Mathf.Clamp(value, _thicknessSlider.minValue, _thicknessSlider.maxValue);
			_thicknessSlider.SetValueWithoutNotify(value);
			_thicknessConfigured = true;
			if (updateInputField)
			{
				ChangeParameter(_thicknessText, value);
			}
			ThicknessChanged?.Invoke(value);
		}

		private void ChangeResistance(float value, bool updateInputField)
		{
			value = Mathf.Clamp(value, _resistanceSlider.minValue, _resistanceSlider.maxValue);
			_resistanceSlider.SetValueWithoutNotify(value);
			_resistanceConfigured = true;
			if (updateInputField)
			{
				ChangeParameter(_resistanceText, value);
			}
			ResistanceChanged?.Invoke(value);
		}

		private static float ChangeParameter(TMP_InputField text, float value)
		{
			text.SetTextWithoutNotify(value.ToString("F"));
			return value;
		}

		private static bool TryParseInput(string value, out float parsed)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				parsed = 0f;
				return false;
			}

			if (float.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out parsed)
				&& !float.IsNaN(parsed) && !float.IsInfinity(parsed))
			{
				return true;
			}

			string normalized = value.Replace(',', '.');
			return float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed)
				&& !float.IsNaN(parsed) && !float.IsInfinity(parsed);
		}

		public void SelectMetalPlate()
		{
			_resistance.gameObject.SetActive(false);
			_createButton.interactable = false;
			_titleText.text = "Размеры металлической пластинки";
			RestartWaitConfigured(true);
		}

		public void SelectDielectricPlate()
		{
			_resistance.gameObject.SetActive(true);
			_createButton.interactable = false;
			_titleText.text = "Параметры диэлектрической пластинки";
			RestartWaitConfigured(false);
		}

		private void RestartWaitConfigured(bool isMetal)
		{
			if (_waitConfiguredCoroutine != null)
			{
				StopCoroutine(_waitConfiguredCoroutine);
				_waitConfiguredCoroutine = null;
			}

			if (isActiveAndEnabled)
			{
				_waitConfiguredCoroutine = StartCoroutine(WaitAllConfigured(isMetal));
			}
		}

		private IEnumerator WaitAllConfigured(bool isMetal)
		{
			if (isMetal)
			{
				yield return new WaitWhile(() => !(_lengthConfigured && _thicknessConfigured));
			}
			else
			{
				yield return new WaitWhile(() => !(_lengthConfigured && _thicknessConfigured && _resistanceConfigured));
			}

			_createButton.interactable = true;
			_waitConfiguredCoroutine = null;
		}
	}
}
