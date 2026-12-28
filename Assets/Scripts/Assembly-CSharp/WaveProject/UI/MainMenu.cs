using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.UserInput;

namespace WaveProject.UI
{
	public class MainMenu : MonoBehaviour
	{
		[SerializeField]
		private Transform[] _menuList;

		[SerializeField]
		private TMP_Dropdown _qualityDropdown;

		[SerializeField]
		private TMP_Dropdown _resolutionDropdown;

		[SerializeField]
		private TMP_Dropdown _fullscreenModeDropdown;

		[SerializeField]
		private Button _manualButton;

		[SerializeField]
		private Button _exitButton;

		private InputController _inputController;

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

		public void LoadLevel(int levelId)
		{
		}

		public void SetActiveMenu(Transform activeMenu)
		{
		}

		public MainMenu()
		{
		}
	}
}
