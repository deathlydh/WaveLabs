using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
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

		[CompilerGenerated]
		private Action<float> m_LengthChanged;

		[CompilerGenerated]
		private Action<float> m_ThicknessChanged;

		[CompilerGenerated]
		private Action<float> m_ResistanceChanged;

		public event Action<float> LengthChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<float> ThicknessChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<float> ResistanceChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Init(Action create, Action back, float lengthMinValue, float lengthMaxValue, float thicknessMinValue, float thicknessMaxValue, float resistanceMinValue, float resistanceMaxValue)
		{
		}

		private void ChangeLength(float value)
		{
		}

		private void ChangeThickness(float time)
		{
		}

		private void ChangeResistance(float time)
		{
		}

		private static float ChangeParameter(TMP_InputField text, float value)
		{
			return default;
		}

		public void SelectMetalPlate()
		{
		}

		public void SelectDielectricPlate()
		{
		}

		private IEnumerator WaitAllConfigured(bool isMetal)
		{
			return null;
		}

		public PlateUiView()
		{
		}
	}
}
