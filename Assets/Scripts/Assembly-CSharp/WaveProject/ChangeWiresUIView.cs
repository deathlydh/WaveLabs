using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	public class ChangeWiresUIView : MonoBehaviour
	{
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

		[Space]
		[SerializeField]
		private Button _confirmChangeButton;

		[SerializeField]
		private Button _cancelChangeButton;

		public void Init(Action changeWires, Action cancel)
		{
		}

		public ChangeWiresUIView()
		{
		}
	}
}
