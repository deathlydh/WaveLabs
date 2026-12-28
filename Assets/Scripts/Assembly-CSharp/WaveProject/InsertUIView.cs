using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	public class InsertUIView : MonoBehaviour
	{
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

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
		}

		private void SetInsertType(int value)
		{
		}

		public InsertUIView()
		{
		}
	}
}
