using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	public class ChangeWiresUIView : MonoBehaviour
	{
#pragma warning disable CS0169
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;
#pragma warning restore CS0169

		[Space]
		[SerializeField]
		private Button _confirmChangeButton;

		[SerializeField]
		private Button _cancelChangeButton;

		public void Init(Action changeWires, Action cancel)
		{
			if (_confirmChangeButton != null)
			{
				_confirmChangeButton.onClick.AddListener(() => changeWires?.Invoke());
			}

			if (_cancelChangeButton != null)
			{
				_cancelChangeButton.onClick.AddListener(() => cancel?.Invoke());
			}
		}
	}
}
