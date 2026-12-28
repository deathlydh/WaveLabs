using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	[Token(Token = "0x200001D")]
	public class ChangeWiresUIView : MonoBehaviour
	{
		[Token(Token = "0x40000D0")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

		[Token(Token = "0x40000D1")]
		[FieldOffset(Offset = "0x14")]
		[Space]
		[SerializeField]
		private Button _confirmChangeButton;

		[Token(Token = "0x40000D2")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private Button _cancelChangeButton;

		[Token(Token = "0x60000C7")]
		[Address(RVA = "0xAFAF", Offset = "0xAFAF", VA = "0xAFAF")]
		public void Init(Action changeWires, Action cancel)
		{
		}

		[Token(Token = "0x60000C8")]
		[Address(RVA = "0xB0A9", Offset = "0xB0A9", VA = "0xB0A9")]
		public ChangeWiresUIView()
		{
		}
	}
}
