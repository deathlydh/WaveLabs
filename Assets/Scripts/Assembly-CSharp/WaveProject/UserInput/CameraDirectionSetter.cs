using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.UserInput
{
	[Token(Token = "0x200002C")]
	public class CameraDirectionSetter : MonoBehaviour, IInputSubscriber
	{
		[Token(Token = "0x40000FE")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		[Token(Token = "0x40000FF")]
		[FieldOffset(Offset = "0x14")]
		private Vector3? _moveTargetPosition;

		[Token(Token = "0x4000100")]
		[FieldOffset(Offset = "0x24")]
		private float _moveSpeed;

		[Token(Token = "0x4000101")]
		[FieldOffset(Offset = "0x28")]
		private CinemachinePOV _povCamera;

		[Token(Token = "0x4000102")]
		[FieldOffset(Offset = "0x2C")]
		[CompilerGenerated]
		private Action m_ChangingFinished;

		[Token(Token = "0x14000001")]
		public event Action ChangingFinished
		{
			[Token(Token = "0x6000109")]
			[Address(RVA = "0xB0D6", Offset = "0xB0D6", VA = "0xB0D6", Slot = "4")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600010A")]
			[Address(RVA = "0xB0D7", Offset = "0xB0D7", VA = "0xB0D7", Slot = "5")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x600010B")]
		[Address(RVA = "0xB0D8", Offset = "0xB0D8", VA = "0xB0D8")]
		private void Start()
		{
		}

		[Token(Token = "0x600010C")]
		[Address(RVA = "0xAFE6", Offset = "0xAFE6", VA = "0xAFE6")]
		private void LoadData()
		{
		}

		[Token(Token = "0x600010D")]
		[Address(RVA = "0xB0D9", Offset = "0xB0D9", VA = "0xB0D9", Slot = "6")]
		public void Enable()
		{
		}

		[Token(Token = "0x600010E")]
		[Address(RVA = "0xB0DA", Offset = "0xB0DA", VA = "0xB0DA", Slot = "7")]
		public void Disable()
		{
		}

		[Token(Token = "0x600010F")]
		[Address(RVA = "0xB0DB", Offset = "0xB0DB", VA = "0xB0DB", Slot = "8")]
		public void CustomUpdate(Vector2 delta)
		{
		}

		[Token(Token = "0x6000110")]
		[Address(RVA = "0xB0DC", Offset = "0xB0DC", VA = "0xB0DC")]
		public CameraDirectionSetter()
		{
		}
	}
}
