using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000068")]
	public class StateRotateInteractable : DirectionInteractable
	{
		[Token(Token = "0x4000218")]
		[FieldOffset(Offset = "0x30")]
		private float _minValue;

		[Token(Token = "0x4000219")]
		[FieldOffset(Offset = "0x34")]
		private float _maxValue;

		[Token(Token = "0x400021A")]
		[FieldOffset(Offset = "0x38")]
		public List<float> states;

		[Token(Token = "0x400021B")]
		[FieldOffset(Offset = "0x3C")]
		public int currentState;

		[Token(Token = "0x400021C")]
		[FieldOffset(Offset = "0x40")]
		private float stateAngle;

		[Token(Token = "0x17000049")]
		public float AngleRange
		{
			[Token(Token = "0x60002A4")]
			[Address(RVA = "0xB1F0", Offset = "0xB1F0", VA = "0xB1F0")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002A5")]
			[Address(RVA = "0xB1F1", Offset = "0xB1F1", VA = "0xB1F1")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		[Token(Token = "0x60002A6")]
		[Address(RVA = "0xB1F2", Offset = "0xB1F2", VA = "0xB1F2", Slot = "19")]
		public virtual void SetDefaultValue(float currentValue)
		{
		}

		[Token(Token = "0x60002A7")]
		[Address(RVA = "0xAF1D", Offset = "0xAF1D", VA = "0xAF1D")]
		public float GetValue()
		{
			return default;
		}

		[Token(Token = "0x60002A8")]
		[Address(RVA = "0xB1F3", Offset = "0xB1F3", VA = "0xB1F3", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x60002A9")]
		[Address(RVA = "0xB1F4", Offset = "0xB1F4", VA = "0xB1F4")]
		public StateRotateInteractable()
		{
		}
	}
}
