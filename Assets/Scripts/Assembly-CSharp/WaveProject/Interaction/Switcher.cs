using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000069")]
	internal class Switcher : Toggle
	{
		[Token(Token = "0x400021E")]
		[FieldOffset(Offset = "0x28")]
		private Vector3 _defaultScale;

		[Token(Token = "0x60002AA")]
		[Address(RVA = "0xB1F5", Offset = "0xB1F5", VA = "0xB1F5", Slot = "19")]
		public override void SetDefaultToggledState(bool value)
		{
		}

		[Token(Token = "0x60002AB")]
		[Address(RVA = "0xB1F6", Offset = "0xB1F6", VA = "0xB1F6", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x60002AC")]
		[Address(RVA = "0xB1F7", Offset = "0xB1F7", VA = "0xB1F7")]
		public Switcher()
		{
		}
	}
}
