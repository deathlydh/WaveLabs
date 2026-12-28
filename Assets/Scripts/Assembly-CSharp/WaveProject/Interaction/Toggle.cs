using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	[Token(Token = "0x200006A")]
	internal class Toggle : Interactable
	{
		[Token(Token = "0x400021F")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private UnityEvent<bool> _toggled;

		[Token(Token = "0x4000220")]
		[FieldOffset(Offset = "0x24")]
		protected bool TurnOn;

		[Token(Token = "0x1700004A")]
		public override bool OneClickInteracting
		{
			[Token(Token = "0x60002AD")]
			[Address(RVA = "0xB1F8", Offset = "0xB1F8", VA = "0xB1F8", Slot = "12")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700004B")]
		public UnityEvent<bool> Toggled
		{
			[Token(Token = "0x60002AE")]
			[Address(RVA = "0xB1F9", Offset = "0xB1F9", VA = "0xB1F9")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60002AF")]
		[Address(RVA = "0xB1FA", Offset = "0xB1FA", VA = "0xB1FA", Slot = "19")]
		public virtual void SetDefaultToggledState(bool value)
		{
		}

		[Token(Token = "0x60002B0")]
		[Address(RVA = "0xB1FB", Offset = "0xB1FB", VA = "0xB1FB", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x60002B1")]
		[Address(RVA = "0xAF67", Offset = "0xAF67", VA = "0xAF67")]
		public Toggle()
		{
		}
	}
}
