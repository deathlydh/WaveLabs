using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000065")]
	public class PlateMovementInteractable : MoveBetweenPointsInteractable
	{
		[Token(Token = "0x4000211")]
		[FieldOffset(Offset = "0x40")]
		[SerializeField]
		private Transform _correctPoint;

		[Token(Token = "0x4000212")]
		[FieldOffset(Offset = "0x44")]
		[SerializeField]
		private float _correctBuffer;

		[Token(Token = "0x4000213")]
		[FieldOffset(Offset = "0x48")]
		private Color _currentColor;

		[Token(Token = "0x17000046")]
		public Transform StartPoint
		{
			[Token(Token = "0x6000291")]
			[Address(RVA = "0xB1E0", Offset = "0xB1E0", VA = "0xB1E0")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000292")]
		[Address(RVA = "0xB1E1", Offset = "0xB1E1", VA = "0xB1E1", Slot = "15")]
		public override void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x6000293")]
		[Address(RVA = "0xB1E2", Offset = "0xB1E2", VA = "0xB1E2")]
		public void ResetToDefault()
		{
		}

		[Token(Token = "0x6000294")]
		[Address(RVA = "0xAF62", Offset = "0xAF62", VA = "0xAF62")]
		private void SetColor()
		{
		}

		[Token(Token = "0x6000295")]
		[Address(RVA = "0xAF63", Offset = "0xAF63", VA = "0xAF63")]
		private bool IsCorrectPlace()
		{
			return default;
		}

		[Token(Token = "0x6000296")]
		[Address(RVA = "0xB1E3", Offset = "0xB1E3", VA = "0xB1E3")]
		public PlateMovementInteractable()
		{
		}
	}
}
