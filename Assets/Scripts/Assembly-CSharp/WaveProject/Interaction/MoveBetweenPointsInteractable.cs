using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000064")]
	public class MoveBetweenPointsInteractable : DirectionInteractable
	{
		[Token(Token = "0x400020D")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		public Transform _leftPoint;

		[Token(Token = "0x400020E")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		public Transform _rightPoint;

		[Token(Token = "0x400020F")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		public float precisionModifier;

		[Token(Token = "0x4000210")]
		[FieldOffset(Offset = "0x3C")]
		private float defaultValue;

		[Token(Token = "0x600028C")]
		[Address(RVA = "0xAFB2", Offset = "0xAFB2", VA = "0xAFB2")]
		public void SetDefaultPosition(float time)
		{
		}

		[Token(Token = "0x600028D")]
		[Address(RVA = "0xAF15", Offset = "0xAF15", VA = "0xAF15")]
		public void SetDefaultValue()
		{
		}

		[Token(Token = "0x600028E")]
		[Address(RVA = "0xB1DE", Offset = "0xB1DE", VA = "0xB1DE", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x600028F")]
		[Address(RVA = "0xB1DF", Offset = "0xB1DF", VA = "0xB1DF", Slot = "19")]
		protected virtual void SetPosition(float time)
		{
		}

		[Token(Token = "0x6000290")]
		[Address(RVA = "0xAF5E", Offset = "0xAF5E", VA = "0xAF5E")]
		public MoveBetweenPointsInteractable()
		{
		}
	}
}
