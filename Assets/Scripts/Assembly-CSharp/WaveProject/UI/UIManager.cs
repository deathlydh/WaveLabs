using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using WaveProject.Services;
using WaveProject.UI.View;

namespace WaveProject.UI
{
	internal class UIManager : IService
	{
		private readonly RoutineService _routineService;

		private readonly Canvas _canvas;

		private readonly Dictionary<Type, IView> _spawnedUiViews;

		private Dictionary<Type, AbstractView> _uiViewsPrefabs;

		private IView _currentView;

		private IView _currentPopupView;

		private IView _lastClosedUI;

		public UIManager(UIViews uiViews, Canvas canvas, Canvas bestiaryCanvas)
		{
		}

		public void OpenUI(Type type, [Optional] Action openedCallback, [Optional] Action closedCallback)
		{
		}

		public void OpenLastUI([Optional] Action openedCallback, [Optional] Action closedCallback)
		{
		}

		public void OpenPopup(Type type)
		{
		}

		public void ClosePopup(Type type)
		{
		}

		public AbstractView GetViewByType(Type type)
		{
			return null;
		}

		private bool TryGetNewView(Type type, out AbstractView abstractView)
		{
			abstractView = default;
			return default;
		}

		private bool TryGetSpawnedView(Type type, out AbstractView abstractView)
		{
			abstractView = default;
			return default;
		}
	}
}
