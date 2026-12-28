using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000062")]
	internal class InteractableButton : Interactable
	{
		[Token(Token = "0x17000045")]
		public UnityEvent Clicked
		{
			[Token(Token = "0x6000286")]
			[Address(RVA = "0xB1DA", Offset = "0xB1DA", VA = "0xB1DA")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000287")]
			[Address(RVA = "0xB1DB", Offset = "0xB1DB", VA = "0xB1DB")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		[Token(Token = "0x6000288")]
		[Address(RVA = "0xB1DC", Offset = "0xB1DC", VA = "0xB1DC", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x6000289")]
		[Address(RVA = "0xB1DD", Offset = "0xB1DD", VA = "0xB1DD")]
		public InteractableButton()
		{
		}
	}
}
