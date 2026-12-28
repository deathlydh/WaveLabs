using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	[Token(Token = "0x200001F")]
	public class ConnectorChoiceUIVIew : MonoBehaviour
	{
		[Token(Token = "0x40000D5")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Button _backButton;

		[Token(Token = "0x40000D6")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Button _smoothButton;

		[Token(Token = "0x40000D7")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private Button _steppedButton;

		[Token(Token = "0x60000CC")]
		[Address(RVA = "0xAFB5", Offset = "0xAFB5", VA = "0xAFB5")]
		public void Init(Action chooseSmoothConnector, Action chooseSteppedConnector, Action back)
		{
		}

		[Token(Token = "0x60000CD")]
		[Address(RVA = "0xB0AD", Offset = "0xB0AD", VA = "0xB0AD")]
		public ConnectorChoiceUIVIew()
		{
		}
	}
}
