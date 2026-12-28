using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Management;

namespace WaveProject
{
	[Token(Token = "0x2000027")]
	public class VR_ModeManager : MonoBehaviour
	{
		[Token(Token = "0x2000028")]
		[CompilerGenerated]
		private sealed class _003CStartXRCoroutine_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x40000FA")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x40000FB")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x40000FC")]
			[FieldOffset(Offset = "0x10")]
			public VR_ModeManager _003C_003E4__this;

			[Token(Token = "0x17000010")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x60000F7")]
				[Address(RVA = "0xB0CE", Offset = "0xB0CE", VA = "0xB0CE", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x17000011")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60000F9")]
				[Address(RVA = "0xB0D0", Offset = "0xB0D0", VA = "0xB0D0", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x60000F4")]
			[Address(RVA = "0xB0CB", Offset = "0xB0CB", VA = "0xB0CB")]
			[DebuggerHidden]
			public _003CStartXRCoroutine_003Ed__15(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x60000F5")]
			[Address(RVA = "0xB0CC", Offset = "0xB0CC", VA = "0xB0CC", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x60000F6")]
			[Address(RVA = "0xB0CD", Offset = "0xB0CD", VA = "0xB0CD", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60000F7")]
			[Address(RVA = "0xB0CE", Offset = "0xB0CE", VA = "0xB0CE", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x60000F8")]
			[Address(RVA = "0xB0CF", Offset = "0xB0CF", VA = "0xB0CF", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x60000F9")]
			[Address(RVA = "0xB0D0", Offset = "0xB0D0", VA = "0xB0D0", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x40000F4")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private bool enableVR;

		[Token(Token = "0x40000F5")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Transform cameraOffset;

		[Token(Token = "0x40000F6")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private UnityEvent vrOn;

		[Token(Token = "0x40000F7")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private UnityEvent vrOff;

		[Token(Token = "0x40000F8")]
		[FieldOffset(Offset = "0x20")]
		private XRLoader SelectedXRLoader;

		[Token(Token = "0x40000F9")]
		[FieldOffset(Offset = "0x0")]
		private static VR_ModeManager instance;

		[Token(Token = "0x1700000E")]
		public bool EnableVR
		{
			[Token(Token = "0x60000EA")]
			[Address(RVA = "0xB0C7", Offset = "0xB0C7", VA = "0xB0C7")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700000F")]
		public static VR_ModeManager Instance
		{
			[Token(Token = "0x60000EB")]
			[Address(RVA = "0xAFE4", Offset = "0xAFE4", VA = "0xAFE4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60000EC")]
		[Address(RVA = "0xB0C8", Offset = "0xB0C8", VA = "0xB0C8")]
		private void Awake()
		{
		}

		[Token(Token = "0x60000ED")]
		[Address(RVA = "0xAFDF", Offset = "0xAFDF", VA = "0xAFDF")]
		public VR_ModeManager IsSessionExist()
		{
			return null;
		}

		[Token(Token = "0x60000EE")]
		[Address(RVA = "0xB0C9", Offset = "0xB0C9", VA = "0xB0C9")]
		private void Start()
		{
		}

		[Token(Token = "0x60000EF")]
		[Address(RVA = "0xAFE5", Offset = "0xAFE5", VA = "0xAFE5")]
		public void SwitchMode()
		{
		}

		[Token(Token = "0x60000F0")]
		[Address(RVA = "0xAFE2", Offset = "0xAFE2", VA = "0xAFE2")]
		public void StartXR(int loaderIndex)
		{
		}

		[Token(Token = "0x60000F1")]
		[Address(RVA = "0xAFE3", Offset = "0xAFE3", VA = "0xAFE3")]
		[IteratorStateMachine(typeof(_003CStartXRCoroutine_003Ed__15))]
		private IEnumerator StartXRCoroutine()
		{
			return null;
		}

		[Token(Token = "0x60000F2")]
		[Address(RVA = "0xAFE1", Offset = "0xAFE1", VA = "0xAFE1")]
		public void StopXR()
		{
		}

		[Token(Token = "0x60000F3")]
		[Address(RVA = "0xB0CA", Offset = "0xB0CA", VA = "0xB0CA")]
		public VR_ModeManager()
		{
		}
	}
}
