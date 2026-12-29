using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject
{
	public class HelpUIView : MonoBehaviour
	{
		[SerializeField]
		private Button _helpButton;

		[SerializeField]
		private Button _helpHideMenu;

		[SerializeField]
		private RectTransform _menu;

		[SerializeField]
		private float _xOpenedPosition = -60f;

		[SerializeField]
		private float _animationDuration = 1.5f;

		[SerializeField]
		private Ease _animationEase;

		private InputController _inputController;

		private float _xHidedPosition;

		private bool _opened;

		private bool _inProcess;

		private Sequence _animationSequence;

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
			_helpButton.onClick.AddListener(ToggleShowMenu);
			_helpHideMenu.onClick.AddListener(exitButton);
		}

		private void OnDisable()
		{
			_helpButton.onClick.RemoveListener(ToggleShowMenu);
			_helpHideMenu.onClick.RemoveListener(exitButton);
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
			_helpHideMenu.gameObject.SetActive(_opened);
			yield return null;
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
			_helpHideMenu.gameObject.SetActive(keepBackdrop);
			_animationSequence?.Kill();
			_animationSequence = DOTween.Sequence();
			_animationSequence.Insert(0f, _menu.DOAnchorPosX(_opened ? _xOpenedPosition : _xHidedPosition, _animationDuration).SetEase(_animationEase));
			_animationSequence.OnKill(() => _inProcess = false);
		}
	}
}
