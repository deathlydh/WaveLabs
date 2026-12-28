using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Services
{
	[Token(Token = "0x200005A")]
	public class RoutineService : MonoBehaviour, IService
	{
		[Token(Token = "0x200005B")]
		[CompilerGenerated]
		private sealed class _003CWaitForTime_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x40001F9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x40001FA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x40001FB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public float time;

			[Token(Token = "0x40001FC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			public Action callback;

			[Token(Token = "0x1700003C")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x6000251")]
				[Address(RVA = "0xB1B6", Offset = "0xB1B6", VA = "0xB1B6", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700003D")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000253")]
				[Address(RVA = "0xB1B8", Offset = "0xB1B8", VA = "0xB1B8", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x600024E")]
			[Address(RVA = "0xB1B3", Offset = "0xB1B3", VA = "0xB1B3")]
			[DebuggerHidden]
			public _003CWaitForTime_003Ed__2(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x600024F")]
			[Address(RVA = "0xB1B4", Offset = "0xB1B4", VA = "0xB1B4", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x6000250")]
			[Address(RVA = "0xB1B5", Offset = "0xB1B5", VA = "0xB1B5", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6000251")]
			[Address(RVA = "0xB1B6", Offset = "0xB1B6", VA = "0xB1B6", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x6000252")]
			[Address(RVA = "0xB1B7", Offset = "0xB1B7", VA = "0xB1B7", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000253")]
			[Address(RVA = "0xB1B8", Offset = "0xB1B8", VA = "0xB1B8", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x600024A")]
		[Address(RVA = "0xB1B1", Offset = "0xB1B1", VA = "0xB1B1")]
		private void Awake()
		{
		}

		[Token(Token = "0x600024B")]
		[Address(RVA = "0xAF30", Offset = "0xAF30", VA = "0xAF30")]
		public void WaitTime(float time, [Optional] MonoBehaviour owner, [Optional] Action callback)
		{
		}

		[Token(Token = "0x600024C")]
		[Address(RVA = "0xAF31", Offset = "0xAF31", VA = "0xAF31")]
		[IteratorStateMachine(typeof(_003CWaitForTime_003Ed__2))]
		private IEnumerator WaitForTime(float time, [Optional] Action callback)
		{
			return null;
		}

		[Token(Token = "0x600024D")]
		[Address(RVA = "0xB1B2", Offset = "0xB1B2", VA = "0xB1B2")]
		public RoutineService()
		{
		}
	}
}
