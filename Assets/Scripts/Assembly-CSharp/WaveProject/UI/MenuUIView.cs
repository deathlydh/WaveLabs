using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WaveProject.Services;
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

#pragma warning disable CS0169
		[SerializeField]
		private RectTransform _menuBackground;
#pragma warning restore CS0169

		[SerializeField]
		private Transform _buttonsHolder;

#pragma warning disable CS0169
		[SerializeField]
		private VerticalLayoutGroup _verticalLayoutGroup;
#pragma warning restore CS0169

		[SerializeField]
		private float _xOpenedPosition = -60f;

		[SerializeField]
		private float _animationDuration = 1.5f;

		[SerializeField]
		private Ease _animationEase;

		[SerializeField]
		private TMP_Dropdown _qualityDropdown;

		[SerializeField]
		private TMP_Dropdown _resolutionDropdown;

		[SerializeField]
		private TMP_Dropdown _fullscreenModeDropdown;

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

		public bool IsOpened => _opened;

		public void CloseIfOpen()
		{
			if (!_opened)
			{
				return;
			}

			if (_inProcess)
			{
				_animationSequence?.Kill();
				_animationSequence = null;
				_inProcess = false;
			}

			ToggleShowMenu();
		}

		private void OnEnable()
		{
			_settingsButton.onClick.AddListener(ToggleShowMenu);
			_settingsHideMenu.onClick.AddListener(exitButton);
			_qualityDropdown.onValueChanged.AddListener(SetQualityLevel);
			_resolutionDropdown.onValueChanged.AddListener(SetResolution);
			_fullscreenModeDropdown.onValueChanged.AddListener(SetFullscreenMode);
			_backToMenuButton.onClick.AddListener(BackToMenu);
			_exitButton.onClick.AddListener(Application.Quit);
		}

		private void OnDisable()
		{
			_settingsButton.onClick.RemoveListener(ToggleShowMenu);
			_settingsHideMenu.onClick.RemoveListener(exitButton);
			_qualityDropdown.onValueChanged.RemoveListener(SetQualityLevel);
			_resolutionDropdown.onValueChanged.RemoveListener(SetResolution);
			_fullscreenModeDropdown.onValueChanged.RemoveListener(SetFullscreenMode);
			_backToMenuButton.onClick.RemoveListener(BackToMenu);
			_exitButton.onClick.RemoveListener(Application.Quit);
			_inputController?.SetOverlayInputBlocked(this, false);
		}

		private void OnDestroy()
		{
			_animationSequence?.Kill();
			_animationSequence = null;
			_inProcess = false;
			_inputController?.SetOverlayInputBlocked(this, false);
		}

		private IEnumerator Start()
		{
			ServiceManager.TryGetService(out _inputController);
			_xHidedPosition = _menu.anchoredPosition.x;
			if (_buttonsHolder.childCount > 0)
			{
				_xHidedButtonsPosition = ((RectTransform)_buttonsHolder.transform.GetChild(0)).anchoredPosition.x;
			}
			_settingsHideMenu.gameObject.SetActive(_opened);
			LoadQuality();
			LoadResolution();
			LoadFullscreenMode();
			yield return HideButtonsIfWeb();
		}

		private IEnumerator HideButtonsIfWeb()
		{
#if UNITY_WEBGL
			if (_exitButton != null)
			{
				_exitButton.gameObject.SetActive(false);
			}

			if (_resolutionDropdown != null)
			{
				_resolutionDropdown.gameObject.SetActive(false);
			}

			if (_verticalLayoutGroup != null)
			{
				_verticalLayoutGroup.enabled = true;
				yield return null;
				_verticalLayoutGroup.enabled = false;
			}
			else
			{
				yield return null;
			}

			if (_buttonsHolder != null)
			{
				foreach (RectTransform child in _buttonsHolder)
				{
					child.anchoredPosition = new Vector2(_xHidedButtonsPosition, child.anchoredPosition.y);
				}
			}
#else
			yield break;
#endif
		}

		private void LoadQuality()
		{
			_qualityDropdown.options = new List<TMP_Dropdown.OptionData>();
			foreach (string qualityName in QualitySettings.names)
			{
				_qualityDropdown.options.Add(new TMP_Dropdown.OptionData(qualityName));
			}

			_qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
			_qualityDropdown.RefreshShownValue();
		}

		private void LoadResolution()
		{
			_resolutionDropdown.options = new List<TMP_Dropdown.OptionData>();
			foreach (Resolution resolution in Screen.resolutions)
			{
				_resolutionDropdown.options.Add(new TMP_Dropdown.OptionData(resolution.ToString()));
			}

			int idx = Screen.resolutions.ToList().FindIndex(
				resolution => resolution.width == Screen.width && resolution.height == Screen.height);
			_resolutionDropdown.SetValueWithoutNotify(idx >= 0 ? idx : 0);
			_resolutionDropdown.RefreshShownValue();
		}

		private void LoadFullscreenMode()
		{
			_fullscreenModeDropdown.options = new List<TMP_Dropdown.OptionData>
			{
				new TMP_Dropdown.OptionData("Полный экран"),
				new TMP_Dropdown.OptionData("Оконный")
			};
			_fullscreenModeDropdown.SetValueWithoutNotify(Screen.fullScreenMode == FullScreenMode.FullScreenWindow ? 0 : 1);
			_fullscreenModeDropdown.RefreshShownValue();
		}

		private void exitButton()
		{
			if (_opened)
			{
				ToggleShowMenu();
			}
		}

		private void ToggleShowMenu()
		{
			if (_inProcess)
			{
				return;
			}

			if (_inputController == null)
			{
				ServiceManager.TryGetService(out _inputController);
			}

			_inProcess = true;
			_opened = !_opened;
			_inputController?.SetOverlayInputBlocked(this, _opened);
			bool keepBackdrop = _opened || (_inputController != null && _inputController.HasBlockingOverlays);
			_settingsHideMenu.gameObject.SetActive(keepBackdrop);
			_animationSequence?.Kill();
			_animationSequence = DOTween.Sequence();

			int childCount = _buttonsHolder.childCount;
			float duration = childCount > 0 ? GetAnimationDuration(childCount) : _animationDuration;
			_animationSequence.Insert(0f, _menu.DOAnchorPosX(_opened ? _xOpenedPosition : _xHidedPosition, duration).SetEase(_animationEase));

			int index = 0;
			foreach (RectTransform child in _buttonsHolder.transform)
			{
				Tween buttonTween = _opened
					? child.DOAnchorPosX(0f, duration).SetEase(_animationEase)
					: child.DOAnchorPosX(_xHidedButtonsPosition, 0f).SetEase(_animationEase);
				_animationSequence.Insert(duration * (++index) / childCount, buttonTween);
			}

			_animationSequence.OnKill(() => _inProcess = false);
		}

		private float GetAnimationDuration(int maxCount)
		{
			return _animationDuration / maxCount;
		}

		private void SetQualityLevel(int value)
		{
			QualitySettings.SetQualityLevel(value, true);
		}

		private void SetResolution(int value)
		{
			Resolution[] resolutions = Screen.resolutions;
			if (value < 0 || value >= resolutions.Length)
			{
				return;
			}

			Resolution resolution = resolutions[value];
			Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode);
		}

		private void SetFullscreenMode(int value)
		{
			Screen.fullScreenMode = value == 0 ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
		}

		private void BackToMenu()
		{
			VR_Switch vrSwitch = FindFirstObjectByType<VR_Switch>();
			if (vrSwitch != null)
			{
				vrSwitch.SwitchToMainMenu();
			}

			SceneManager.LoadScene("MainMenu");
		}
	}
}
