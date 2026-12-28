using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	[Token(Token = "0x2000023")]
	public class InsertUIView : MonoBehaviour
	{
		[Token(Token = "0x40000E9")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

		[Token(Token = "0x40000EA")]
		[FieldOffset(Offset = "0x14")]
		[Space]
		[SerializeField]
		private Button _backButton;

		[Token(Token = "0x40000EB")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private Button _longButton;

		[Token(Token = "0x40000EC")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private Button _crossButton;

		[Token(Token = "0x40000ED")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		[Space]
		private TMP_Dropdown _insertTypeDropdown;

		[Token(Token = "0x40000EE")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private CarriageStation _carriageStation;

		[Token(Token = "0x60000DF")]
		[Address(RVA = "0xAFB3", Offset = "0xAFB3", VA = "0xAFB3")]
		public void Init(Action insertLong, Action insertCross, Action back)
		{
		}

		[Token(Token = "0x60000E0")]
		[Address(RVA = "0xB0BE", Offset = "0xB0BE", VA = "0xB0BE")]
		private void SetInsertType(int value)
		{
		}

		[Token(Token = "0x60000E1")]
		[Address(RVA = "0xB0BF", Offset = "0xB0BF", VA = "0xB0BF")]
		public InsertUIView()
		{
		}
	}
}
