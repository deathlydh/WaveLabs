using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	public class InsertUIView : MonoBehaviour
	{
#pragma warning disable CS0169
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;
#pragma warning restore CS0169

		[Space]
		[SerializeField]
		private Button _backButton;

		[SerializeField]
		private Button _longButton;

		[SerializeField]
		private Button _crossButton;

		[SerializeField]
		[Space]
		private TMP_Dropdown _insertTypeDropdown;

		[SerializeField]
		private CarriageStation _carriageStation;

		public void Init(Action insertLong, Action insertCross, Action back)
		{
			if (_backButton != null)
			{
				_backButton.onClick.AddListener(() => back?.Invoke());
			}

			if (_longButton != null)
			{
				_longButton.onClick.AddListener(() => insertLong?.Invoke());
			}

			if (_crossButton != null)
			{
				_crossButton.onClick.AddListener(() => insertCross?.Invoke());
			}

			if (_insertTypeDropdown != null)
			{
				_insertTypeDropdown.onValueChanged.AddListener(SetInsertType);
				SetInsertType(_insertTypeDropdown.value);
			}
		}

		private void SetInsertType(int value)
		{
			if (_carriageStation != null)
			{
				_carriageStation.loopInsert = value != 0;
			}
		}
	}
}
