using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.UserInput
{
	[Token(Token = "0x200002E")]
	public class FovChanger : MonoBehaviour, IInputSubscriber
	{
		[Token(Token = "0x2000030")]
		[CompilerGenerated]
		private sealed class _003CChangeFovRoutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000115")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000116")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000117")]
			[FieldOffset(Offset = "0x10")]
			public FovChanger _003C_003E4__this;

			[Token(Token = "0x17000012")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x6000128")]
				[Address(RVA = "0xB0F2", Offset = "0xB0F2", VA = "0xB0F2", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x17000013")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x600012A")]
				[Address(RVA = "0xB0F4", Offset = "0xB0F4", VA = "0xB0F4", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x6000125")]
			[Address(RVA = "0xB0EF", Offset = "0xB0EF", VA = "0xB0EF")]
			[DebuggerHidden]
			public _003CChangeFovRoutine_003Ed__14(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x6000126")]
			[Address(RVA = "0xB0F0", Offset = "0xB0F0", VA = "0xB0F0", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x6000127")]
			[Address(RVA = "0xB0F1", Offset = "0xB0F1", VA = "0xB0F1", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6000128")]
			[Address(RVA = "0xB0F2", Offset = "0xB0F2", VA = "0xB0F2", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x6000129")]
			[Address(RVA = "0xB0F3", Offset = "0xB0F3", VA = "0xB0F3", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x600012A")]
			[Address(RVA = "0xB0F4", Offset = "0xB0F4", VA = "0xB0F4", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x400010C")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private CinemachineVirtualCamera _camera;

		[Token(Token = "0x400010D")]
		[FieldOffset(Offset = "0x14")]
		private float _defaultFov;

		[Token(Token = "0x400010E")]
		[FieldOffset(Offset = "0x18")]
		private float _fovChangingSpeed;

		[Token(Token = "0x400010F")]
		[FieldOffset(Offset = "0x1C")]
		private float _fovMinValue;

		[Token(Token = "0x4000110")]
		[FieldOffset(Offset = "0x20")]
		private float _fovTarget;

		[Token(Token = "0x4000111")]
		[FieldOffset(Offset = "0x24")]
		private float _fovSensitivity;

		[Token(Token = "0x4000112")]
		[FieldOffset(Offset = "0x28")]
		[CompilerGenerated]
		private Action m_ChangingFinished;

		[Token(Token = "0x14000003")]
		public event Action ChangingFinished
		{
			[Token(Token = "0x6000119")]
			[Address(RVA = "0xB0E5", Offset = "0xB0E5", VA = "0xB0E5", Slot = "4")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600011A")]
			[Address(RVA = "0xB0E6", Offset = "0xB0E6", VA = "0xB0E6", Slot = "5")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x600011B")]
		[Address(RVA = "0xB0E7", Offset = "0xB0E7", VA = "0xB0E7")]
		private void Start()
		{
		}

		[Token(Token = "0x600011C")]
		[Address(RVA = "0xAFE7", Offset = "0xAFE7", VA = "0xAFE7")]
		private void LoadData()
		{
		}

		[Token(Token = "0x600011D")]
		[Address(RVA = "0xB0E8", Offset = "0xB0E8", VA = "0xB0E8", Slot = "6")]
		public void Enable()
		{
		}

		[Token(Token = "0x600011E")]
		[Address(RVA = "0xB0E9", Offset = "0xB0E9", VA = "0xB0E9", Slot = "7")]
		public void Disable()
		{
		}

		[Token(Token = "0x600011F")]
		[Address(RVA = "0xB0EA", Offset = "0xB0EA", VA = "0xB0EA", Slot = "8")]
		public void CustomUpdate(Vector2 _)
		{
		}

		[Token(Token = "0x6000120")]
		[Address(RVA = "0xAFE8", Offset = "0xAFE8", VA = "0xAFE8")]
		[IteratorStateMachine(typeof(_003CChangeFovRoutine_003Ed__14))]
		private IEnumerator ChangeFovRoutine()
		{
			return null;
		}

		[Token(Token = "0x6000121")]
		[Address(RVA = "0xB0EB", Offset = "0xB0EB", VA = "0xB0EB")]
		public FovChanger()
		{
		}
	}
}
