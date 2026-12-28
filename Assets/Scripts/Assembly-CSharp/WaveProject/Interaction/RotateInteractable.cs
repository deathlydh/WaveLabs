using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000066")]
	internal class RotateInteractable : DirectionInteractable
	{
		[Token(Token = "0x4000214")]
		[FieldOffset(Offset = "0x30")]
		private float _minValue;

		[Token(Token = "0x4000215")]
		[FieldOffset(Offset = "0x34")]
		private float _maxValue;

		[Token(Token = "0x17000047")]
		public float AngleRange
		{
			[Token(Token = "0x6000297")]
			[Address(RVA = "0xB1E4", Offset = "0xB1E4", VA = "0xB1E4")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000298")]
			[Address(RVA = "0xB1E5", Offset = "0xB1E5", VA = "0xB1E5")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		[Token(Token = "0x6000299")]
		[Address(RVA = "0xB1E6", Offset = "0xB1E6", VA = "0xB1E6", Slot = "19")]
		public virtual void SetDefaultValue(float currentValue, float minValue, float maxValue)
		{
		}

		[Token(Token = "0x600029A")]
		[Address(RVA = "0xAF10", Offset = "0xAF10", VA = "0xAF10")]
		public float GetValue()
		{
			return default;
		}

		[Token(Token = "0x600029B")]
		[Address(RVA = "0xB1E7", Offset = "0xB1E7", VA = "0xB1E7", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x600029C")]
		[Address(RVA = "0xB1E8", Offset = "0xB1E8", VA = "0xB1E8")]
		public RotateInteractable()
		{
		}
	}
}
