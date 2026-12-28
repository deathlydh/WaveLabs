using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.UserInput;

namespace WaveProject.UI
{
	public class MenuUIView : MonoBehaviour
	{
		[SerializeField]
		private Button _settingsButton;

		[SerializeField]
		private Button _settingsHideMenu;

		[SerializeField]
		private RectTransform _menu;

		[SerializeField]
		private RectTransform _menuBackground;

		[SerializeField]
		private Transform _buttonsHolder;

		[SerializeField]
		private VerticalLayoutGroup _verticalLayoutGroup;

		[SerializeField]
		private float _xOpenedPosition;

		[SerializeField]
		private float _animationDuration;

		[SerializeField]
		private Ease _animationEase;

		[SerializeField]
		private TMP_Dropdown _qualityDropdown;

		[SerializeField]
		private TMP_Dropdown _resolutionDropdown;

		[SerializeField]
		private TMP_Dropdown _fullscreenModeDropdown;

		[SerializeField]
		private Button _manualButton;

		[SerializeField]
		private Button _backToMenuButton;

		[SerializeField]
		private Button _exitButton;

		private InputController _inputController;

		private bool _opened;

		private float _xHidedPosition;

		private float _xHidedButtonsPosition;

		private Sequence _animationSequence;

		private bool _inProcess;

		private readonly string _manualPath;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private IEnumerator Start()
		{
			return null;
		}

		private IEnumerator HideButtonsIfWeb()
		{
			return null;
		}

		private void LoadQuality()
		{
		}

		private void LoadResolution()
		{
		}

		private void LoadFullscreenMode()
		{
		}

		private void exitButton()
		{
		}

		private void ToggleShowMenu()
		{
		}

		private float GetAnimationDuration(int maxCount)
		{
			return default;
		}

		private void SetQualityLevel(int value)
		{
		}

		private void SetResolution(int value)
		{
		}

		private void SetFullscreenMode(int value)
		{
		}

		private void OpenManual()
		{
		}

		private void BackToMenu()
		{
		}

		public MenuUIView()
		{
		}
	}
}
