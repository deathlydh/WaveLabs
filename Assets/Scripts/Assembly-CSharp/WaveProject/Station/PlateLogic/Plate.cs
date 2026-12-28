using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station.PlateLogic
{
	[Token(Token = "0x2000052")]
	public class Plate : MonoBehaviour
	{
		[Token(Token = "0x40001D7")]
		[FieldOffset(Offset = "0x14")]
		private Vector3 _defaultPosition;

		[Token(Token = "0x1700003B")]
		public PlateMovementInteractable MovementInteractable
		{
			[Token(Token = "0x6000216")]
			[Address(RVA = "0xB19A", Offset = "0xB19A", VA = "0xB19A")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000217")]
			[Address(RVA = "0xB19B", Offset = "0xB19B", VA = "0xB19B")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x6000218")]
		[Address(RVA = "0xB19C", Offset = "0xB19C", VA = "0xB19C")]
		private void Start()
		{
		}

		[Token(Token = "0x6000219")]
		[Address(RVA = "0xB19D", Offset = "0xB19D", VA = "0xB19D")]
		public void SetSize(float length, float thickness)
		{
		}

		[Token(Token = "0x600021A")]
		[Address(RVA = "0xAF33", Offset = "0xAF33", VA = "0xAF33")]
		public void Init()
		{
		}

		[Token(Token = "0x600021B")]
		[Address(RVA = "0xAF2A", Offset = "0xAF2A", VA = "0xAF2A")]
		public void Hide()
		{
		}

		[Token(Token = "0x600021C")]
		[Address(RVA = "0xAF32", Offset = "0xAF32", VA = "0xAF32")]
		public void MoveToAntenna(float moveDuration, TweenCallback callback)
		{
		}

		[Token(Token = "0x600021D")]
		[Address(RVA = "0xB19E", Offset = "0xB19E", VA = "0xB19E")]
		public Plate()
		{
		}
	}
}
