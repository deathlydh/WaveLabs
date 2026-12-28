using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI
{
	[Token(Token = "0x2000040")]
	public class RemovePlateUIView : MonoBehaviour
	{
		[Token(Token = "0x400016C")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Button _button;

		[Token(Token = "0x60001A4")]
		[Address(RVA = "0xAF24", Offset = "0xAF24", VA = "0xAF24")]
		public void AddListener(Action action)
		{
		}

		[Token(Token = "0x60001A5")]
		[Address(RVA = "0xB141", Offset = "0xB141", VA = "0xB141")]
		public RemovePlateUIView()
		{
		}
	}
}
