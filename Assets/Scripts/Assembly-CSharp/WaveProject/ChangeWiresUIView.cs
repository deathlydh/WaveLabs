using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	public class ChangeWiresUIView : MonoBehaviour
	{
		public const string ForwardTitle = "Режим: Прямое включение\nПоменять волноводные секции местами?";
		public const string ReversedTitle = "Режим: Обратное включение\nПоменять волноводные секции местами?";
		public const string ConfirmLabel = "Поменять секции";
		public const string CancelLabel = "Отмена";

		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

		[Space]
		[SerializeField]
		private Button _confirmChangeButton;

		[SerializeField]
		private Button _cancelChangeButton;

		public TextMeshProUGUI TitleText => _titleText;

		public void Init(Action changeWires, Action cancel)
		{
			if (_confirmChangeButton != null)
			{
				_confirmChangeButton.onClick.AddListener(() => changeWires?.Invoke());
				SetButtonLabel(_confirmChangeButton, ConfirmLabel);
			}

			if (_cancelChangeButton != null)
			{
				_cancelChangeButton.onClick.AddListener(() => cancel?.Invoke());
				SetButtonLabel(_cancelChangeButton, CancelLabel);
			}

			SetReversedState(false);
		}

		public void SetReversedState(bool isReversed)
		{
			if (_titleText != null)
			{
				_titleText.text = isReversed ? ReversedTitle : ForwardTitle;
			}
		}

		private static void SetButtonLabel(Button button, string label)
		{
			TMP_Text tmp = button != null ? button.GetComponentInChildren<TMP_Text>(true) : null;
			if (tmp != null)
			{
				tmp.text = label;
			}
		}
	}
}
