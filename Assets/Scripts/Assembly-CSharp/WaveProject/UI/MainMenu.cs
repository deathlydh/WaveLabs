using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.UserInput;

namespace WaveProject.UI
{
	[Token(Token = "0x2000035")]
	public class MainMenu : MonoBehaviour
	{
		[Token(Token = "0x2000037")]
		[CompilerGenerated]
		private sealed class _003CHideButtonsIfWeb_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000131")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000132")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000133")]
			[FieldOffset(Offset = "0x10")]
			public MainMenu _003C_003E4__this;

			[Token(Token = "0x17000019")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x600015E")]
				[Address(RVA = "0xB10E", Offset = "0xB10E", VA = "0xB10E", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700001A")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000160")]
				[Address(RVA = "0xB110", Offset = "0xB110", VA = "0xB110", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x600015B")]
			[Address(RVA = "0xB10B", Offset = "0xB10B", VA = "0xB10B")]
			[DebuggerHidden]
			public _003CHideButtonsIfWeb_003Ed__11(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x600015C")]
			[Address(RVA = "0xB10C", Offset = "0xB10C", VA = "0xB10C", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x600015D")]
			[Address(RVA = "0xB10D", Offset = "0xB10D", VA = "0xB10D", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x600015E")]
			[Address(RVA = "0xB10E", Offset = "0xB10E", VA = "0xB10E", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x600015F")]
			[Address(RVA = "0xB10F", Offset = "0xB10F", VA = "0xB10F", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000160")]
			[Address(RVA = "0xB110", Offset = "0xB110", VA = "0xB110", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x2000038")]
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000134")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000135")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000136")]
			[FieldOffset(Offset = "0x10")]
			public MainMenu _003C_003E4__this;

			[Token(Token = "0x1700001B")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x6000164")]
				[Address(RVA = "0xB114", Offset = "0xB114", VA = "0xB114", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700001C")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000166")]
				[Address(RVA = "0xB116", Offset = "0xB116", VA = "0xB116", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x6000161")]
			[Address(RVA = "0xB111", Offset = "0xB111", VA = "0xB111")]
			[DebuggerHidden]
			public _003CStart_003Ed__10(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x6000162")]
			[Address(RVA = "0xB112", Offset = "0xB112", VA = "0xB112", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x6000163")]
			[Address(RVA = "0xB113", Offset = "0xB113", VA = "0xB113", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6000164")]
			[Address(RVA = "0xB114", Offset = "0xB114", VA = "0xB114", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x6000165")]
			[Address(RVA = "0xB115", Offset = "0xB115", VA = "0xB115", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000166")]
			[Address(RVA = "0xB116", Offset = "0xB116", VA = "0xB116", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x4000127")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Transform[] _menuList;

		[Token(Token = "0x4000128")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private TMP_Dropdown _qualityDropdown;

		[Token(Token = "0x4000129")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private TMP_Dropdown _resolutionDropdown;

		[Token(Token = "0x400012A")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private TMP_Dropdown _fullscreenModeDropdown;

		[Token(Token = "0x400012B")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private Button _manualButton;

		[Token(Token = "0x400012C")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private Button _exitButton;

		[Token(Token = "0x400012D")]
		[FieldOffset(Offset = "0x28")]
		private InputController _inputController;

		[Token(Token = "0x400012E")]
		[FieldOffset(Offset = "0x2C")]
		private readonly string _manualPath;

		[Token(Token = "0x600014A")]
		[Address(RVA = "0xB0FE", Offset = "0xB0FE", VA = "0xB0FE")]
		private void OnEnable()
		{
		}

		[Token(Token = "0x600014B")]
		[Address(RVA = "0xB0FF", Offset = "0xB0FF", VA = "0xB0FF")]
		private void OnDisable()
		{
		}

		[Token(Token = "0x600014C")]
		[Address(RVA = "0xB100", Offset = "0xB100", VA = "0xB100")]
		[IteratorStateMachine(typeof(_003CStart_003Ed__10))]
		private IEnumerator Start()
		{
			return null;
		}

		[Token(Token = "0x600014D")]
		[Address(RVA = "0xB004", Offset = "0xB004", VA = "0xB004")]
		[IteratorStateMachine(typeof(_003CHideButtonsIfWeb_003Ed__11))]
		private IEnumerator HideButtonsIfWeb()
		{
			return null;
		}

		[Token(Token = "0x600014E")]
		[Address(RVA = "0xB001", Offset = "0xB001", VA = "0xB001")]
		private void LoadQuality()
		{
		}

		[Token(Token = "0x600014F")]
		[Address(RVA = "0xB002", Offset = "0xB002", VA = "0xB002")]
		private void LoadResolution()
		{
		}

		[Token(Token = "0x6000150")]
		[Address(RVA = "0xB003", Offset = "0xB003", VA = "0xB003")]
		private void LoadFullscreenMode()
		{
		}

		[Token(Token = "0x6000151")]
		[Address(RVA = "0xB101", Offset = "0xB101", VA = "0xB101")]
		private void SetQualityLevel(int value)
		{
		}

		[Token(Token = "0x6000152")]
		[Address(RVA = "0xB102", Offset = "0xB102", VA = "0xB102")]
		private void SetResolution(int value)
		{
		}

		[Token(Token = "0x6000153")]
		[Address(RVA = "0xB103", Offset = "0xB103", VA = "0xB103")]
		private void SetFullscreenMode(int value)
		{
		}

		[Token(Token = "0x6000154")]
		[Address(RVA = "0xB104", Offset = "0xB104", VA = "0xB104")]
		private void OpenManual()
		{
		}

		[Token(Token = "0x6000155")]
		[Address(RVA = "0xB105", Offset = "0xB105", VA = "0xB105")]
		public void LoadLevel(int levelId)
		{
		}

		[Token(Token = "0x6000156")]
		[Address(RVA = "0xB106", Offset = "0xB106", VA = "0xB106")]
		public void SetActiveMenu(Transform activeMenu)
		{
		}

		[Token(Token = "0x6000157")]
		[Address(RVA = "0xB107", Offset = "0xB107", VA = "0xB107")]
		public MainMenu()
		{
		}
	}
}
