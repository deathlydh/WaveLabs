using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000060")]
	public class InsertInteractable : MoveBetweenPointsInteractable
	{
		[Token(Token = "0x4000202")]
		[FieldOffset(Offset = "0x40")]
		public bool _removing;

		[Token(Token = "0x4000204")]
		[FieldOffset(Offset = "0x48")]
		[SerializeField]
		public Transform _basePoint;

		[Token(Token = "0x4000205")]
		[FieldOffset(Offset = "0x4C")]
		public Transform _correctPoint;

		[Token(Token = "0x4000206")]
		[FieldOffset(Offset = "0x50")]
		private Color _currentColor;

		[Token(Token = "0x4000207")]
		[FieldOffset(Offset = "0x60")]
		public bool _buttonMode;

		[Token(Token = "0x17000040")]
		public UnityEvent Clicked
		{
			[Token(Token = "0x600026B")]
			[Address(RVA = "0xB1C9", Offset = "0xB1C9", VA = "0xB1C9")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600026C")]
			[Address(RVA = "0xB1CA", Offset = "0xB1CA", VA = "0xB1CA")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		[Token(Token = "0x600026D")]
		[Address(RVA = "0xB1CB", Offset = "0xB1CB", VA = "0xB1CB", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x600026E")]
		[Address(RVA = "0xB1CC", Offset = "0xB1CC", VA = "0xB1CC")]
		public void ResetToDefault()
		{
		}

		[Token(Token = "0x600026F")]
		[Address(RVA = "0xAF5A", Offset = "0xAF5A", VA = "0xAF5A")]
		private void SetColor()
		{
		}

		[Token(Token = "0x6000270")]
		[Address(RVA = "0xAF5B", Offset = "0xAF5B", VA = "0xAF5B")]
		private bool IsCorrectPlace()
		{
			return default;
		}

		[Token(Token = "0x6000271")]
		[Address(RVA = "0xAFCC", Offset = "0xAFCC", VA = "0xAFCC")]
		public void MoveUp(float moveDuration, TweenCallback callback)
		{
		}

		[Token(Token = "0x6000272")]
		[Address(RVA = "0xAFCF", Offset = "0xAFCF", VA = "0xAFCF")]
		public void MoveDown(float moveDuration)
		{
		}

		[Token(Token = "0x6000273")]
		[Address(RVA = "0xB1CD", Offset = "0xB1CD", VA = "0xB1CD")]
		public InsertInteractable()
		{
		}
	}
}
