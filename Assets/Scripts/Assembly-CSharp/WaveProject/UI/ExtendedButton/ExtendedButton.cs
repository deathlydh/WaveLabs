using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI.ExtendedButton
{
	[Token(Token = "0x2000049")]
	[RequireComponent(typeof(ExtendedButtonData))]
	public class ExtendedButton : Button
	{
		[Token(Token = "0x4000179")]
		[FieldOffset(Offset = "0xB8")]
		private ExtendedButtonData _data;

		[Token(Token = "0x60001BF")]
		[Address(RVA = "0xB154", Offset = "0xB154", VA = "0xB154", Slot = "4")]
		protected override void Awake()
		{
		}

		[Token(Token = "0x60001C0")]
		[Address(RVA = "0xB155", Offset = "0xB155", VA = "0xB155", Slot = "26")]
		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		[Token(Token = "0x60001C1")]
		[Address(RVA = "0xB156", Offset = "0xB156", VA = "0xB156")]
		public ExtendedButton()
		{
		}
	}
}
