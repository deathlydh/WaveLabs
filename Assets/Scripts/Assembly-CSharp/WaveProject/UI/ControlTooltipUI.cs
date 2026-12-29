using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject.UI
{
	/// <summary>
	/// Bottom-center contextual hover pill that identifies the 3D instrument control
	/// under the pointer without adding any extra 3D geometry to laboratory equipment.
	/// </summary>
	public class ControlTooltipUI : MonoBehaviour
	{
		[SerializeField]
		private LabId _labId = LabId.Lab1;

		[SerializeField]
		private CanvasGroup _canvasGroup = null;

		[SerializeField]
		private RectTransform _pillRect = null;

		[SerializeField]
		private TMP_Text _titleText = null;

		[SerializeField]
		private TMP_Text _hintText = null;

		[SerializeField]
		private Image _dotImage = null;

		[SerializeField]
		private float _fadeSpeed = 9f;

		private InputController _inputController;
		private bool _subscribed;
		private bool _isPreviewOverride;
		private bool _shouldShow;
		private string _currentTitle = string.Empty;
		private string _currentHint = string.Empty;

		public LabId LabId => _labId;
		public bool IsVisible => _shouldShow && (_canvasGroup == null || _canvasGroup.alpha > 0.01f);
		public string CurrentTitle => _currentTitle;
		public string CurrentHint => _currentHint;

		private void Awake()
		{
			if (_labId == LabId.MainMenu)
			{
				_labId = EquipmentGuideCatalog.FromSceneName(SceneManager.GetActiveScene().name);
			}

			if (_canvasGroup != null)
			{
				_canvasGroup.alpha = 0f;
				_canvasGroup.blocksRaycasts = false;
				_canvasGroup.interactable = false;
			}
		}

		private void Start()
		{
			TryBindInputController();
		}

		private void OnEnable()
		{
			TryBindInputController();
		}

		private void OnDisable()
		{
			UnbindInputController();
			HideImmediate();
		}

		private void OnDestroy()
		{
			UnbindInputController();
		}

		private void TryBindInputController()
		{
			if (_subscribed)
			{
				return;
			}

			if (_inputController == null)
			{
				ServiceManager.TryGetService(out _inputController);
			}

			if (_inputController != null)
			{
				_inputController.HoveredSelectableChanged += OnHoveredSelectableChanged;
				_subscribed = true;
			}
		}

		private void UnbindInputController()
		{
			if (_subscribed && _inputController != null)
			{
				_inputController.HoveredSelectableChanged -= OnHoveredSelectableChanged;
			}

			_subscribed = false;
		}

		private void Update()
		{
			if (!_subscribed)
			{
				TryBindInputController();
			}

			if (!_isPreviewOverride)
			{
				if (_inputController == null || _inputController.IsUserInputBlocked)
				{
					_shouldShow = false;
				}
				else
				{
					ISelectable target = _inputController.CurrentHoveredSelectable;
					if (target == null && _inputController.CurrentActiveSubscriber is ISelectable activeSelectable)
					{
						target = activeSelectable;
					}

					UpdateFromSelectable(target);
				}
			}

			if (_canvasGroup != null)
			{
				float targetAlpha = _shouldShow ? 1f : 0f;
				_canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, targetAlpha, Time.unscaledDeltaTime * _fadeSpeed);
			}
		}

		private void OnHoveredSelectableChanged(ISelectable selectable)
		{
			if (_isPreviewOverride)
			{
				return;
			}

			if (_inputController != null && _inputController.IsUserInputBlocked)
			{
				_shouldShow = false;
				return;
			}

			UpdateFromSelectable(selectable);
		}

		private void UpdateFromSelectable(ISelectable selectable)
		{
			if (!(selectable is Component comp) || comp == null)
			{
				_shouldShow = false;
				return;
			}

			string path = BuildHierarchyPath(comp.transform);
			ControlTooltipInfo info = EquipmentGuideCatalog.ResolveControlTooltip(comp.gameObject.name, path, _labId);
			ApplyTooltip(info);
			_shouldShow = info.IsValid;
		}

		public void ShowForSelectable(ISelectable selectable, bool instant = false)
		{
			_isPreviewOverride = true;
			UpdateFromSelectable(selectable);
			if (instant && _canvasGroup != null)
			{
				_canvasGroup.alpha = _shouldShow ? 1f : 0f;
			}
		}

		public void ShowPreviewForObject(string objectName, string hierarchyPath, bool instant = true)
		{
			_isPreviewOverride = true;
			ControlTooltipInfo info = EquipmentGuideCatalog.ResolveControlTooltip(objectName, hierarchyPath, _labId);
			ApplyTooltip(info);
			_shouldShow = info.IsValid;
			if (instant && _canvasGroup != null)
			{
				_canvasGroup.alpha = _shouldShow ? 1f : 0f;
			}
		}

		public void ClearPreview()
		{
			_isPreviewOverride = false;
			_shouldShow = false;
		}

		public void HideImmediate()
		{
			_isPreviewOverride = false;
			_shouldShow = false;
			if (_canvasGroup != null)
			{
				_canvasGroup.alpha = 0f;
			}
		}

		private void ApplyTooltip(ControlTooltipInfo info)
		{
			if (!info.IsValid)
			{
				return;
			}

			if (_currentTitle == info.Title && _currentHint == info.Hint)
			{
				return;
			}

			_currentTitle = info.Title;
			_currentHint = info.Hint;

			if (_titleText != null)
			{
				_titleText.text = info.Title;
			}

			if (_hintText != null)
			{
				string formattedHint = info.Hint.Replace("Shift", $"<color={LabUITheme.HexAmber}><b>Shift</b></color>");
				_hintText.text = formattedHint;
			}

			if (_dotImage != null)
			{
				_dotImage.color = info.SupportsFineAdjustment ? LabUITheme.Amber : LabUITheme.Cyan;
			}

			if (_pillRect != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(_pillRect);
			}
		}

		public static string BuildHierarchyPath(Transform target)
		{
			if (target == null)
			{
				return string.Empty;
			}

			string path = target.name;
			Transform current = target.parent;
			while (current != null)
			{
				path = current.name + "/" + path;
				current = current.parent;
			}

			return path;
		}
	}
}
