using System;
using System.Collections.Generic;
using UnityEngine;
using WaveProject.Services;
using WaveProject.UI.View;

namespace WaveProject.UI
{
	internal class UIManager : IService
	{
#pragma warning disable CS0169
		private readonly RoutineService _routineService;
#pragma warning restore CS0169

		private readonly Canvas _canvas;

		private readonly Dictionary<Type, IView> _spawnedUiViews = new Dictionary<Type, IView>();

		private Dictionary<Type, AbstractView> _uiViewsPrefabs;

		private IView _currentView;

		private IView _currentPopupView;

		private IView _lastClosedUI;

		public UIManager(UIViews uiViews, Canvas canvas, Canvas bestiaryCanvas)
		{
			_uiViewsPrefabs = new Dictionary<Type, AbstractView>
			{
				{ uiViews.BestiaryUiView.GetType(), uiViews.BestiaryUiView }
			};
			_canvas = canvas;
		}

		public void OpenUI(Type type, Action openedCallback = null, Action closedCallback = null)
		{
			_lastClosedUI = _currentView;
			_currentView?.Close(closedCallback);

			if (TryGetSpawnedView(type, out AbstractView spawnedView))
			{
				_currentView = spawnedView;
				spawnedView.Open(openedCallback);
				return;
			}

			if (TryGetNewView(type, out AbstractView newView))
			{
				_currentView = newView;
				_currentView.Open(openedCallback);
				return;
			}

			Debug.LogError($"{nameof(_uiViewsPrefabs)} not contains the prefab of type {type}. Register it in constructor!");
		}

		public void OpenLastUI(Action openedCallback = null, Action closedCallback = null)
		{
			_currentView?.Close(closedCallback);
			_currentView = _lastClosedUI;
			_currentView?.Open(openedCallback);
		}

		public void OpenPopup(Type type)
		{
			if (_spawnedUiViews.TryGetValue(type, out IView spawnedView))
			{
				_currentPopupView = spawnedView;
				_currentPopupView.Open();
				return;
			}

			if (_uiViewsPrefabs.TryGetValue(type, out AbstractView prefab))
			{
				_currentPopupView = UnityEngine.Object.Instantiate(prefab, _canvas.transform);
				_currentPopupView.Init();
				_spawnedUiViews.Add(_currentPopupView.GetType(), _currentPopupView);
				return;
			}

			Debug.LogError($"{nameof(_uiViewsPrefabs)} not contains the prefab of type {type}. Register it in constructor!");
		}

		public void ClosePopup(Type type)
		{
		}

		public AbstractView GetViewByType(Type type)
		{
			if (TryGetSpawnedView(type, out AbstractView spawnedView))
			{
				return spawnedView;
			}

			if (TryGetNewView(type, out AbstractView newView))
			{
				return newView;
			}

			Debug.LogError($"{nameof(_uiViewsPrefabs)} not contains the prefab of type {type}. Register it in constructor!");
			return null;
		}

		private bool TryGetNewView(Type type, out AbstractView abstractView)
		{
			if (_uiViewsPrefabs.TryGetValue(type, out AbstractView prefab))
			{
				abstractView = UnityEngine.Object.Instantiate(prefab, _canvas.transform);
				abstractView.Close();
				abstractView.transform.SetAsFirstSibling();
				abstractView.Init();
				_spawnedUiViews.Add(abstractView.GetType(), abstractView);
				return true;
			}

			abstractView = null;
			return false;
		}

		private bool TryGetSpawnedView(Type type, out AbstractView abstractView)
		{
			if (_spawnedUiViews.TryGetValue(type, out IView view))
			{
				abstractView = (AbstractView)view;
				return true;
			}

			abstractView = null;
			return false;
		}
	}
}
