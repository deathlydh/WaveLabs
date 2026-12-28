using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.UserInput;

namespace WaveProject.UI
{
	[Token(Token = "0x2000039")]
	public class MenuUIView : MonoBehaviour
	{
		[Token(Token = "0x200003B")]
		[CompilerGenerated]
		private sealed class _003CHideButtonsIfWeb_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x400014F")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000150")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000151")]
			[FieldOffset(Offset = "0x10")]
			public MenuUIView _003C_003E4__this;

			[Token(Token = "0x1700001D")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x600017E")]
				[Address(RVA = "0xB129", Offset = "0xB129", VA = "0xB129", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700001E")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000180")]
				[Address(RVA = "0xB12B", Offset = "0xB12B", VA = "0xB12B", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x600017B")]
			[Address(RVA = "0xB126", Offset = "0xB126", VA = "0xB126")]
			[DebuggerHidden]
			public _003CHideButtonsIfWeb_003Ed__25(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x600017C")]
			[Address(RVA = "0xB127", Offset = "0xB127", VA = "0xB127", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x600017D")]
			[Address(RVA = "0xB128", Offset = "0xB128", VA = "0xB128", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x600017E")]
			[Address(RVA = "0xB129", Offset = "0xB129", VA = "0xB129", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x600017F")]
			[Address(RVA = "0xB12A", Offset = "0xB12A", VA = "0xB12A", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000180")]
			[Address(RVA = "0xB12B", Offset = "0xB12B", VA = "0xB12B", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x200003C")]
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000152")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000153")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000154")]
			[FieldOffset(Offset = "0x10")]
			public MenuUIView _003C_003E4__this;

			[Token(Token = "0x1700001F")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x6000184")]
				[Address(RVA = "0xB12F", Offset = "0xB12F", VA = "0xB12F", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x17000020")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000186")]
				[Address(RVA = "0xB131", Offset = "0xB131", VA = "0xB131", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x6000181")]
			[Address(RVA = "0xB12C", Offset = "0xB12C", VA = "0xB12C")]
			[DebuggerHidden]
			public _003CStart_003Ed__24(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x6000182")]
			[Address(RVA = "0xB12D", Offset = "0xB12D", VA = "0xB12D", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x6000183")]
			[Address(RVA = "0xB12E", Offset = "0xB12E", VA = "0xB12E", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6000184")]
			[Address(RVA = "0xB12F", Offset = "0xB12F", VA = "0xB12F", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x6000185")]
			[Address(RVA = "0xB130", Offset = "0xB130", VA = "0xB130", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000186")]
			[Address(RVA = "0xB131", Offset = "0xB131", VA = "0xB131", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x4000137")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Button _settingsButton;

		[Token(Token = "0x4000138")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Button _settingsHideMenu;

		[Token(Token = "0x4000139")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private RectTransform _menu;

		[Token(Token = "0x400013A")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private RectTransform _menuBackground;

		[Token(Token = "0x400013B")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private Transform _buttonsHolder;

		[Token(Token = "0x400013C")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private VerticalLayoutGroup _verticalLayoutGroup;

		[Token(Token = "0x400013D")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private float _xOpenedPosition;

		[Token(Token = "0x400013E")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private float _animationDuration;

		[Token(Token = "0x400013F")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private Ease _animationEase;

		[Token(Token = "0x4000140")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private TMP_Dropdown _qualityDropdown;

		[Token(Token = "0x4000141")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		private TMP_Dropdown _resolutionDropdown;

		[Token(Token = "0x4000142")]
		[FieldOffset(Offset = "0x3C")]
		[SerializeField]
		private TMP_Dropdown _fullscreenModeDropdown;

		[Token(Token = "0x4000143")]
		[FieldOffset(Offset = "0x40")]
		[SerializeField]
		private Button _manualButton;

		[Token(Token = "0x4000144")]
		[FieldOffset(Offset = "0x44")]
		[SerializeField]
		private Button _backToMenuButton;

		[Token(Token = "0x4000145")]
		[FieldOffset(Offset = "0x48")]
		[SerializeField]
		private Button _exitButton;

		[Token(Token = "0x4000146")]
		[FieldOffset(Offset = "0x4C")]
		private InputController _inputController;

		[Token(Token = "0x4000147")]
		[FieldOffset(Offset = "0x50")]
		private bool _opened;

		[Token(Token = "0x4000148")]
		[FieldOffset(Offset = "0x54")]
		private float _xHidedPosition;

		[Token(Token = "0x4000149")]
		[FieldOffset(Offset = "0x58")]
		private float _xHidedButtonsPosition;

		[Token(Token = "0x400014A")]
		[FieldOffset(Offset = "0x5C")]
		private Sequence _animationSequence;

		[Token(Token = "0x400014B")]
		[FieldOffset(Offset = "0x60")]
		private bool _inProcess;

		[Token(Token = "0x400014C")]
		[FieldOffset(Offset = "0x64")]
		private readonly string _manualPath;

		[Token(Token = "0x6000167")]
		[Address(RVA = "0xB117", Offset = "0xB117", VA = "0xB117")]
		private void OnEnable()
		{
		}

		[Token(Token = "0x6000168")]
		[Address(RVA = "0xB118", Offset = "0xB118", VA = "0xB118")]
		private void OnDisable()
		{
		}

		[Token(Token = "0x6000169")]
		[Address(RVA = "0xB119", Offset = "0xB119", VA = "0xB119")]
		[IteratorStateMachine(typeof(_003CStart_003Ed__24))]
		private IEnumerator Start()
		{
			return null;
		}

		[Token(Token = "0x600016A")]
		[Address(RVA = "0xB00D", Offset = "0xB00D", VA = "0xB00D")]
		[IteratorStateMachine(typeof(_003CHideButtonsIfWeb_003Ed__25))]
		private IEnumerator HideButtonsIfWeb()
		{
			return null;
		}

		[Token(Token = "0x600016B")]
		[Address(RVA = "0xB00A", Offset = "0xB00A", VA = "0xB00A")]
		private void LoadQuality()
		{
		}

		[Token(Token = "0x600016C")]
		[Address(RVA = "0xB00B", Offset = "0xB00B", VA = "0xB00B")]
		private void LoadResolution()
		{
		}

		[Token(Token = "0x600016D")]
		[Address(RVA = "0xB00C", Offset = "0xB00C", VA = "0xB00C")]
		private void LoadFullscreenMode()
		{
		}

		[Token(Token = "0x600016E")]
		[Address(RVA = "0xB11A", Offset = "0xB11A", VA = "0xB11A")]
		private void exitButton()
		{
		}

		[Token(Token = "0x600016F")]
		[Address(RVA = "0xB005", Offset = "0xB005", VA = "0xB005")]
		private void ToggleShowMenu()
		{
		}

		[Token(Token = "0x6000170")]
		[Address(RVA = "0xB11B", Offset = "0xB11B", VA = "0xB11B")]
		private float GetAnimationDuration(int maxCount)
		{
			return default;
		}

		[Token(Token = "0x6000171")]
		[Address(RVA = "0xB11C", Offset = "0xB11C", VA = "0xB11C")]
		private void SetQualityLevel(int value)
		{
		}

		[Token(Token = "0x6000172")]
		[Address(RVA = "0xB11D", Offset = "0xB11D", VA = "0xB11D")]
		private void SetResolution(int value)
		{
		}

		[Token(Token = "0x6000173")]
		[Address(RVA = "0xB11E", Offset = "0xB11E", VA = "0xB11E")]
		private void SetFullscreenMode(int value)
		{
		}

		[Token(Token = "0x6000174")]
		[Address(RVA = "0xB11F", Offset = "0xB11F", VA = "0xB11F")]
		private void OpenManual()
		{
		}

		[Token(Token = "0x6000175")]
		[Address(RVA = "0xB120", Offset = "0xB120", VA = "0xB120")]
		private void BackToMenu()
		{
		}

		[Token(Token = "0x6000176")]
		[Address(RVA = "0xB121", Offset = "0xB121", VA = "0xB121")]
		public MenuUIView()
		{
		}
	}
}
