using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.UserInput;

namespace WaveProject
{
	[Token(Token = "0x2000021")]
	public class HelpUIView : MonoBehaviour
	{
		[Token(Token = "0x2000022")]
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x40000E6")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x40000E7")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x40000E8")]
			[FieldOffset(Offset = "0x10")]
			public HelpUIView _003C_003E4__this;

			[Token(Token = "0x1700000C")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x60000DC")]
				[Address(RVA = "0xB0BB", Offset = "0xB0BB", VA = "0xB0BB", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700000D")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60000DE")]
				[Address(RVA = "0xB0BD", Offset = "0xB0BD", VA = "0xB0BD", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x60000D9")]
			[Address(RVA = "0xB0B8", Offset = "0xB0B8", VA = "0xB0B8")]
			[DebuggerHidden]
			public _003CStart_003Ed__13(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x60000DA")]
			[Address(RVA = "0xB0B9", Offset = "0xB0B9", VA = "0xB0B9", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x60000DB")]
			[Address(RVA = "0xB0BA", Offset = "0xB0BA", VA = "0xB0BA", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60000DC")]
			[Address(RVA = "0xB0BB", Offset = "0xB0BB", VA = "0xB0BB", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x60000DD")]
			[Address(RVA = "0xB0BC", Offset = "0xB0BC", VA = "0xB0BC", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x60000DE")]
			[Address(RVA = "0xB0BD", Offset = "0xB0BD", VA = "0xB0BD", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x40000DB")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Button _helpButton;

		[Token(Token = "0x40000DC")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Button _helpHideMenu;

		[Token(Token = "0x40000DD")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private RectTransform _menu;

		[Token(Token = "0x40000DE")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private float _xOpenedPosition;

		[Token(Token = "0x40000DF")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private float _animationDuration;

		[Token(Token = "0x40000E0")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private Ease _animationEase;

		[Token(Token = "0x40000E1")]
		[FieldOffset(Offset = "0x28")]
		private InputController _inputController;

		[Token(Token = "0x40000E2")]
		[FieldOffset(Offset = "0x2C")]
		private float _xHidedPosition;

		[Token(Token = "0x40000E3")]
		[FieldOffset(Offset = "0x30")]
		private bool _opened;

		[Token(Token = "0x40000E4")]
		[FieldOffset(Offset = "0x31")]
		private bool _inProcess;

		[Token(Token = "0x40000E5")]
		[FieldOffset(Offset = "0x34")]
		private Sequence _animationSequence;

		[Token(Token = "0x60000D2")]
		[Address(RVA = "0xB0B2", Offset = "0xB0B2", VA = "0xB0B2")]
		private void OnEnable()
		{
		}

		[Token(Token = "0x60000D3")]
		[Address(RVA = "0xB0B3", Offset = "0xB0B3", VA = "0xB0B3")]
		private void OnDisable()
		{
		}

		[Token(Token = "0x60000D4")]
		[Address(RVA = "0xB0B4", Offset = "0xB0B4", VA = "0xB0B4")]
		[IteratorStateMachine(typeof(_003CStart_003Ed__13))]
		private IEnumerator Start()
		{
			return null;
		}

		[Token(Token = "0x60000D5")]
		[Address(RVA = "0xB0B5", Offset = "0xB0B5", VA = "0xB0B5")]
		private void exitButton()
		{
		}

		[Token(Token = "0x60000D6")]
		[Address(RVA = "0xAFDE", Offset = "0xAFDE", VA = "0xAFDE")]
		private void ToggleShowMenu()
		{
		}

		[Token(Token = "0x60000D7")]
		[Address(RVA = "0xB0B6", Offset = "0xB0B6", VA = "0xB0B6")]
		public HelpUIView()
		{
		}
	}
}
