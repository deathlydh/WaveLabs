using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	[Token(Token = "0x2000025")]
	public class RemoveInsertUIView : MonoBehaviour
	{
		[Token(Token = "0x40000F2")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Button _button;

		[Token(Token = "0x60000E6")]
		[Address(RVA = "0xAFB4", Offset = "0xAFB4", VA = "0xAFB4")]
		public void AddListener(Action action)
		{
		}

		[Token(Token = "0x60000E7")]
		[Address(RVA = "0xB0C4", Offset = "0xB0C4", VA = "0xB0C4")]
		public RemoveInsertUIView()
		{
		}
	}
}
