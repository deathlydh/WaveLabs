using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Interaction
{
	[Token(Token = "0x200005F")]
	internal class InfiniteRotateInteractable : DirectionInteractable
	{
		[Token(Token = "0x6000266")]
		[Address(RVA = "0xB1C5", Offset = "0xB1C5", VA = "0xB1C5", Slot = "19")]
		public virtual void SetDefaultRotation(float rotationInDegree)
		{
		}

		[Token(Token = "0x6000267")]
		[Address(RVA = "0xB1C6", Offset = "0xB1C6", VA = "0xB1C6", Slot = "18")]
		protected override void UpdateDeltaDistance(Vector2 delta)
		{
		}

		[Token(Token = "0x6000268")]
		[Address(RVA = "0xAF18", Offset = "0xAF18", VA = "0xAF18")]
		public float GetRotation()
		{
			return default;
		}

		[Token(Token = "0x6000269")]
		[Address(RVA = "0xB1C7", Offset = "0xB1C7", VA = "0xB1C7", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x600026A")]
		[Address(RVA = "0xB1C8", Offset = "0xB1C8", VA = "0xB1C8")]
		public InfiniteRotateInteractable()
		{
		}
	}
}
