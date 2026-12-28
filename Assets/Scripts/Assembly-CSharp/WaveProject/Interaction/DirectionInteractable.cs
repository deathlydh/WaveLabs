using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	[Token(Token = "0x200005E")]
	public abstract class DirectionInteractable : Interactable
	{
		[Token(Token = "0x1700003E")]
		public InputAxis InputAxis
		{
			[Token(Token = "0x6000260")]
			[Address(RVA = "0xB1C0", Offset = "0xB1C0", VA = "0xB1C0")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000261")]
			[Address(RVA = "0xB1C1", Offset = "0xB1C1", VA = "0xB1C1")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700003F")]
		public Vector3 ExitAxis
		{
			[Token(Token = "0x6000262")]
			[Address(RVA = "0xB1C2", Offset = "0xB1C2", VA = "0xB1C2")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000263")]
			[Address(RVA = "0xB1C3", Offset = "0xB1C3", VA = "0xB1C3")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x6000264")]
		[Address(RVA = "0xB1C4", Offset = "0xB1C4", VA = "0xB1C4", Slot = "18")]
		protected override void UpdateDeltaDistance(Vector2 delta)
		{
		}

		[Token(Token = "0x6000265")]
		[Address(RVA = "0xAF59", Offset = "0xAF59", VA = "0xAF59")]
		protected DirectionInteractable()
		{
		}
	}
}
