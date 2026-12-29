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
			_lengthSlider.value = 0f;

			_thicknessSlider.minValue = thicknessMinValue;
			_thicknessSlider.maxValue = thicknessMaxValue;
			_thicknessSlider.value = 0f;

			_resistanceSlider.minValue = resistanceMinValue;
			_resistanceSlider.maxValue = resistanceMaxValue;
			_resistanceSlider.value = 0f;

			_lengthSlider.onValueChanged.AddListener(ChangeLength);
			_thicknessSlider.onValueChanged.AddListener(ChangeThickness);
			_resistanceSlider.onValueChanged.AddListener(ChangeResistance);

			_lengthText.onValueChanged.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeLength(parsed);
				}
			});
			_thicknessText.onValueChanged.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeThickness(parsed);
				}
			});
			_resistanceText.onValueChanged.AddListener(value =>
			{
				if (TryParseInput(value, out float parsed))
				{
					ChangeResistance(parsed);
				}
			});

			_backButton.onClick.AddListener(() => back?.Invoke());
			_createButton.onClick.AddListener(() => create?.Invoke());
			_createButton.interactable = false;
		}

		private void ChangeLength(float value)
		{
			value = Mathf.Clamp(value, _lengthSlider.minValue, _lengthSlider.maxValue);
			_lengthSlider.value = value;
			_lengthConfigured = true;
			LengthChanged?.Invoke(ChangeParameter(_lengthText, value));
		}

		private void ChangeThickness(float time)
		{
			time = Mathf.Clamp(time, _thicknessSlider.minValue, _thicknessSlider.maxValue);
			_thicknessSlider.value = time;
			_thicknessConfigured = true;
			ThicknessChanged?.Invoke(ChangeParameter(_thicknessText, time));
		}

		private void ChangeResistance(float time)
		{
			time = Mathf.Clamp(time, _resistanceSlider.minValue, _resistanceSlider.maxValue);
			_resistanceSlider.value = time;
			_resistanceConfigured = true;
			ResistanceChanged?.Invoke(ChangeParameter(_resistanceText, time));
		}

		private static float ChangeParameter(TMP_InputField text, float value)
		{
			text.text = value.ToString("F");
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
			StartCoroutine(WaitAllConfigured(true));
		}

		public void SelectDielectricPlate()
		{
			_resistance.gameObject.SetActive(true);
			_createButton.interactable = false;
			_titleText.text = "Параметры диэлектрической пластинки";
			StartCoroutine(WaitAllConfigured(false));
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
		}
	}
}
