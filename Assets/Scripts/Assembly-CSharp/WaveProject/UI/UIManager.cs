using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Services;
using WaveProject.UI.View;

namespace WaveProject.UI
{
	[Token(Token = "0x2000042")]
	internal class UIManager : IService
	{
		[Token(Token = "0x400016E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		private readonly RoutineService _routineService;

		[Token(Token = "0x400016F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
		private readonly Canvas _canvas;

		[Token(Token = "0x4000170")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private readonly Dictionary<Type, IView> _spawnedUiViews;

		[Token(Token = "0x4000171")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		private Dictionary<Type, AbstractView> _uiViewsPrefabs;

		[Token(Token = "0x4000172")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private IView _currentView;

		[Token(Token = "0x4000173")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		private IView _currentPopupView;

		[Token(Token = "0x4000174")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private IView _lastClosedUI;

		[Token(Token = "0x60001A8")]
		[Address(RVA = "0xB144", Offset = "0xB144", VA = "0xB144")]
		public UIManager(UIViews uiViews, Canvas canvas, Canvas bestiaryCanvas)
		{
		}

		[Token(Token = "0x60001A9")]
		[Address(RVA = "0xB145", Offset = "0xB145", VA = "0xB145")]
		public void OpenUI(Type type, [Optional] Action openedCallback, [Optional] Action closedCallback)
		{
		}

		[Token(Token = "0x60001AA")]
		[Address(RVA = "0xB146", Offset = "0xB146", VA = "0xB146")]
		public void OpenLastUI([Optional] Action openedCallback, [Optional] Action closedCallback)
		{
		}

		[Token(Token = "0x60001AB")]
		[Address(RVA = "0xB147", Offset = "0xB147", VA = "0xB147")]
		public void OpenPopup(Type type)
		{
		}

		[Token(Token = "0x60001AC")]
		[Address(RVA = "0xB148", Offset = "0xB148", VA = "0xB148")]
		public void ClosePopup(Type type)
		{
		}

		[Token(Token = "0x60001AD")]
		[Address(RVA = "0xB149", Offset = "0xB149", VA = "0xB149")]
		public AbstractView GetViewByType(Type type)
		{
			return null;
		}

		[Token(Token = "0x60001AE")]
		[Address(RVA = "0xB01A", Offset = "0xB01A", VA = "0xB01A")]
		private bool TryGetNewView(Type type, out AbstractView abstractView)
		{
			return default;
		}

		[Token(Token = "0x60001AF")]
		[Address(RVA = "0xB018", Offset = "0xB018", VA = "0xB018")]
		private bool TryGetSpawnedView(Type type, out AbstractView abstractView)
		{
			return default;
		}
	}
}
