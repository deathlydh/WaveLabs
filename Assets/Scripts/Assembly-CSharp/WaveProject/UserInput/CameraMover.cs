using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.UserInput
{
	[Token(Token = "0x200002D")]
	public class CameraMover : MonoBehaviour, IInputSubscriber
	{
		[Token(Token = "0x4000103")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		[Token(Token = "0x4000104")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Transform _rotatePoint;

		[Token(Token = "0x4000105")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private float _moveSpeed;

		[Token(Token = "0x4000106")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private float _maxAngle;

		[Token(Token = "0x4000107")]
		[FieldOffset(Offset = "0x20")]
		private float _currentAngle;

		[Token(Token = "0x4000108")]
		[FieldOffset(Offset = "0x24")]
		private CinemachinePOV _povCamera;

		[Token(Token = "0x4000109")]
		[FieldOffset(Offset = "0x28")]
		private (float min, float max) _cameraValueRange;

		[Token(Token = "0x400010A")]
		[FieldOffset(Offset = "0x30")]
		private (float min, float max) _defaultValueRange;

		[Token(Token = "0x400010B")]
		[FieldOffset(Offset = "0x38")]
		[CompilerGenerated]
		private Action m_ChangingFinished;

		[Token(Token = "0x14000002")]
		public event Action ChangingFinished
		{
			[Token(Token = "0x6000111")]
			[Address(RVA = "0xB0DD", Offset = "0xB0DD", VA = "0xB0DD", Slot = "4")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000112")]
			[Address(RVA = "0xB0DE", Offset = "0xB0DE", VA = "0xB0DE", Slot = "5")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x6000113")]
		[Address(RVA = "0xB0DF", Offset = "0xB0DF", VA = "0xB0DF")]
		private void Start()
		{
		}

		[Token(Token = "0x6000114")]
		[Address(RVA = "0xB0E0", Offset = "0xB0E0", VA = "0xB0E0")]
		private void LoadData()
		{
		}

		[Token(Token = "0x6000115")]
		[Address(RVA = "0xB0E1", Offset = "0xB0E1", VA = "0xB0E1", Slot = "6")]
		public void Enable()
		{
		}

		[Token(Token = "0x6000116")]
		[Address(RVA = "0xB0E2", Offset = "0xB0E2", VA = "0xB0E2", Slot = "7")]
		public void Disable()
		{
		}

		[Token(Token = "0x6000117")]
		[Address(RVA = "0xB0E3", Offset = "0xB0E3", VA = "0xB0E3", Slot = "8")]
		public void CustomUpdate(Vector2 _)
		{
		}

		[Token(Token = "0x6000118")]
		[Address(RVA = "0xB0E4", Offset = "0xB0E4", VA = "0xB0E4")]
		public CameraMover()
		{
		}
	}
}
