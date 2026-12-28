using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000067")]
	public class Slider3D : MoveBetweenPointsInteractable
	{
		[Token(Token = "0x17000048")]
		public UnityEvent<float> OnValueChanged
		{
			[Token(Token = "0x600029D")]
			[Address(RVA = "0xB1E9", Offset = "0xB1E9", VA = "0xB1E9")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600029E")]
			[Address(RVA = "0xB1EA", Offset = "0xB1EA", VA = "0xB1EA")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		[Token(Token = "0x600029F")]
		[Address(RVA = "0xB1EB", Offset = "0xB1EB", VA = "0xB1EB", Slot = "11")]
		public override void Init()
		{
		}

		[Token(Token = "0x60002A0")]
		[Address(RVA = "0xB1EC", Offset = "0xB1EC", VA = "0xB1EC", Slot = "19")]
		protected override void SetPosition(float time)
		{
		}

		[Token(Token = "0x60002A1")]
		[Address(RVA = "0xB1ED", Offset = "0xB1ED", VA = "0xB1ED")]
		public void Show()
		{
		}

		[Token(Token = "0x60002A2")]
		[Address(RVA = "0xB1EE", Offset = "0xB1EE", VA = "0xB1EE")]
		public void Hide()
		{
		}

		[Token(Token = "0x60002A3")]
		[Address(RVA = "0xB1EF", Offset = "0xB1EF", VA = "0xB1EF")]
		public Slider3D()
		{
		}
	}
}
