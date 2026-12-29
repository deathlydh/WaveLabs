using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WaveProject.Services;
using WaveProject.UserInput;

namespace WaveProject.UI
{
	/// <summary>
	/// Unified Interactive Tour (Labs 1-4) and Equipment Reference Guide (MainMenu + Labs 1-4).
	/// Never auto-opens on scene start; blocks 3D scene input cleanly while open;
	/// highlights 3D instruments during tour steps and guarantees complete cleanup on close.
	/// </summary>
	public class EquipmentGuideUIView : MonoBehaviour
	{
		[Serializable]
		public class TourHighlightTarget
		{
			public string Key;
			public Transform TargetTransform;
			public string DisplayLabel;
		}

		private struct OutlineSnapshot
		{
			public Color Color;
			public float Width;
			public bool Enabled;
		}

		[Header("Context")]
		[SerializeField]
		private LabId _labId = LabId.MainMenu;

		[SerializeField]
		private bool _enableTourMode = true;

		[Header("Triggers & Containers")]
		[SerializeField]
		private Button _openButton = null;

		[SerializeField]
		private GameObject _rootOverlay = null;

		[SerializeField]
		private Button _backdropButton = null;

		[SerializeField]
		private Image _backdropImage = null;

		[SerializeField]
		private GameObject _tourPanel = null;

		[SerializeField]
		private GameObject _guidePanel = null;

		[Header("2D Focus Marker (Tour Mode)")]
		[SerializeField]
		private RectTransform _focusMarker = null;

		[SerializeField]
		private Image _focusRingImage = null;

		[SerializeField]
		private TMP_Text _focusLabelText = null;

		[Header("Tour Controls")]
		[SerializeField]
		private TMP_Text _tourStepBadgeText = null;

		[SerializeField]
		private Image _tourProgressFill = null;

		[SerializeField]
		private TMP_Text _tourTitleText = null;

		[SerializeField]
		private TMP_Text _tourBodyText = null;

		[SerializeField]
		private TMP_Text _tourTipText = null;

		[SerializeField]
		private GameObject _tourTipContainer = null;

		[SerializeField]
		private Button _tourPrevButton = null;

		[SerializeField]
		private Button _tourNextButton = null;

		[SerializeField]
		private TMP_Text _tourNextButtonText = null;

		[SerializeField]
		private Button _tourCloseButton = null;

		[SerializeField]
		private Button _tourModeTabGuideButton = null;

		[Header("Reference Guide Controls")]
		[SerializeField]
		private TMP_Text _guideTitleText = null;

		[SerializeField]
		private TMP_Text _guideSubtitleText = null;

		[SerializeField]
		private Button _guideCloseButton = null;

		[SerializeField]
		private Button _guideModeTabTourButton = null;

		[SerializeField]
		private Button _guideModeTabGuideButton = null;

		[SerializeField]
		private Button _tabControlsButton = null;

		[SerializeField]
		private Button _tabGeneratorButton = null;

		[SerializeField]
		private Button _tabReceiverButton = null;

		[SerializeField]
		private Button _tabStandButton = null;

		[SerializeField]
		private GameObject _standSelectorRow = null;

		[SerializeField]
		private Button[] _standLabButtons = null;

		[SerializeField]
		private ScrollRect _guideScrollRect = null;

		[SerializeField]
		private RectTransform _guideContent = null;

		[Header("Card Styling Assets")]
		[SerializeField]
		private TMP_FontAsset _headingFont = null;

		[SerializeField]
		private TMP_FontAsset _bodyFont = null;

		[SerializeField]
		private Sprite _cardSprite = null;

		[SerializeField]
		private Sprite _cardBorderSprite = null;

		[SerializeField]
		private Sprite _pillSprite = null;

		[Header("3D Tour Highlight Targets")]
		[SerializeField]
		private TourHighlightTarget[] _highlightTargets = null;

		private readonly Dictionary<Outline, OutlineSnapshot> _savedOutlines = new Dictionary<Outline, OutlineSnapshot>();
		private readonly List<GameObject> _spawnedGuideCards = new List<GameObject>();

		private InputController _inputController;
		private Transform _activeTargetTransform;
		private RectTransform _canvasRect;
		private Canvas _parentCanvas;

		private bool _isOpen;
		private bool _isTourMode;
		private int _currentStepIndex;
		private GuideCategory _currentCategory = GuideCategory.Controls;
		private LabId _selectedStandLab = LabId.Lab1;

		public bool IsOpen => _isOpen;
		public bool IsTourMode => _isTourMode;
		public int CurrentStepIndex => _currentStepIndex;
		public int StepCount => EquipmentGuideCatalog.GetTourSteps(_labId).Count;
		public GuideCategory CurrentCategory => _currentCategory;
		public LabId SelectedStandLab => _selectedStandLab;
		public LabId LabId => _labId;

		private void Awake()
		{
			if (_labId == LabId.MainMenu)
			{
				LabId detected = EquipmentGuideCatalog.FromSceneName(SceneManager.GetActiveScene().name);
				if (detected != LabId.MainMenu)
				{
					_labId = detected;
				}
			}

			_selectedStandLab = _labId == LabId.MainMenu ? LabId.Lab1 : _labId;
			_parentCanvas = GetComponentInParent<Canvas>();
			if (_parentCanvas != null)
			{
				_canvasRect = _parentCanvas.GetComponent<RectTransform>();
			}

			// Never auto-open on start (preserves clean entry and existing PlayMode tests).
			_isOpen = false;
			if (_rootOverlay != null)
			{
				_rootOverlay.SetActive(false);
			}

			if (_focusMarker != null)
			{
				_focusMarker.gameObject.SetActive(false);
			}
		}

		private void Start()
		{
			ServiceManager.TryGetService(out _inputController);
		}

		private void OnEnable()
		{
			if (_openButton != null) _openButton.onClick.AddListener(OnOpenButtonClicked);
			if (_backdropButton != null) _backdropButton.onClick.AddListener(Close);
			if (_tourCloseButton != null) _tourCloseButton.onClick.AddListener(Close);
			if (_guideCloseButton != null) _guideCloseButton.onClick.AddListener(Close);

			if (_tourPrevButton != null) _tourPrevButton.onClick.AddListener(PreviousStep);
			if (_tourNextButton != null) _tourNextButton.onClick.AddListener(NextStep);
			if (_tourModeTabGuideButton != null) _tourModeTabGuideButton.onClick.AddListener(SwitchToGuide);
			if (_guideModeTabTourButton != null) _guideModeTabTourButton.onClick.AddListener(SwitchToTour);

			if (_tabControlsButton != null) _tabControlsButton.onClick.AddListener(SelectControlsCategory);
			if (_tabGeneratorButton != null) _tabGeneratorButton.onClick.AddListener(SelectGeneratorCategory);
			if (_tabReceiverButton != null) _tabReceiverButton.onClick.AddListener(SelectReceiverCategory);
			if (_tabStandButton != null) _tabStandButton.onClick.AddListener(SelectStandCategory);

			if (_standLabButtons != null)
			{
				for (int i = 0; i < _standLabButtons.Length; i++)
				{
					if (_standLabButtons[i] == null) continue;
					LabId labForButton = (LabId)(i + 1);
					_standLabButtons[i].onClick.AddListener(() => SelectStandLab(labForButton));
				}
			}
		}

		private void OnDisable()
		{
			if (_openButton != null) _openButton.onClick.RemoveListener(OnOpenButtonClicked);
			if (_backdropButton != null) _backdropButton.onClick.RemoveListener(Close);
			if (_tourCloseButton != null) _tourCloseButton.onClick.RemoveListener(Close);
			if (_guideCloseButton != null) _guideCloseButton.onClick.RemoveListener(Close);

			if (_tourPrevButton != null) _tourPrevButton.onClick.RemoveListener(PreviousStep);
			if (_tourNextButton != null) _tourNextButton.onClick.RemoveListener(NextStep);
			if (_tourModeTabGuideButton != null) _tourModeTabGuideButton.onClick.RemoveListener(SwitchToGuide);
			if (_guideModeTabTourButton != null) _guideModeTabTourButton.onClick.RemoveListener(SwitchToTour);

			if (_tabControlsButton != null) _tabControlsButton.onClick.RemoveListener(SelectControlsCategory);
			if (_tabGeneratorButton != null) _tabGeneratorButton.onClick.RemoveListener(SelectGeneratorCategory);
			if (_tabReceiverButton != null) _tabReceiverButton.onClick.RemoveListener(SelectReceiverCategory);
			if (_tabStandButton != null) _tabStandButton.onClick.RemoveListener(SelectStandCategory);

			if (_standLabButtons != null)
			{
				for (int i = 0; i < _standLabButtons.Length; i++)
				{
					if (_standLabButtons[i] != null)
					{
						_standLabButtons[i].onClick.RemoveAllListeners();
					}
				}
			}

			ClearHighlights();
			_inputController?.SetOverlayInputBlocked(this, false);
		}

		private void OnDestroy()
		{
			ClearHighlights();
			_inputController?.SetOverlayInputBlocked(this, false);
		}

		private void LateUpdate()
		{
			if (!_isOpen || !_isTourMode || _focusMarker == null)
			{
				return;
			}

			if (_activeTargetTransform == null)
			{
				if (_focusMarker.gameObject.activeSelf)
				{
					_focusMarker.gameObject.SetActive(false);
				}

				return;
			}

			UpdateFocusMarkerPosition();
		}

		private void OnOpenButtonClicked()
		{
			if (_isOpen)
			{
				Close();
				return;
			}

			if (_enableTourMode && StepCount > 0)
			{
				OpenTour(0);
			}
			else
			{
				OpenGuide(GuideCategory.Controls);
			}
		}

		public void OpenTour(int stepIndex = 0)
		{
			IReadOnlyList<TourStepInfo> steps = EquipmentGuideCatalog.GetTourSteps(_labId);
			if (!_enableTourMode || steps.Count == 0)
			{
				OpenGuide(GuideCategory.Controls);
				return;
			}

			EnsureInputController();
			_isOpen = true;
			_isTourMode = true;
			_currentStepIndex = Mathf.Clamp(stepIndex, 0, steps.Count - 1);

			if (_rootOverlay != null) _rootOverlay.SetActive(true);
			if (_tourPanel != null) _tourPanel.SetActive(true);
			if (_guidePanel != null) _guidePanel.SetActive(false);

			// Keep backdrop nearly transparent in Tour mode so the 3D lab stand stays crisp and visible
			if (_backdropImage != null)
			{
				_backdropImage.color = new Color(6f / 255f, 11f / 255f, 12f / 255f, 0.08f);
			}

			_inputController?.SetOverlayInputBlocked(this, true);
			RenderCurrentTourStep();
		}

		public void OpenGuide(GuideCategory category = GuideCategory.Controls)
		{
			EnsureInputController();
			_isOpen = true;
			_isTourMode = false;
			_currentCategory = category;

			ClearHighlights();
			if (_focusMarker != null) _focusMarker.gameObject.SetActive(false);

			if (_rootOverlay != null) _rootOverlay.SetActive(true);
			if (_tourPanel != null) _tourPanel.SetActive(false);
			if (_guidePanel != null) _guidePanel.SetActive(true);

			if (_backdropImage != null)
			{
				_backdropImage.color = LabUITheme.BackdropDim;
			}

			if (_guideModeTabTourButton != null)
			{
				_guideModeTabTourButton.gameObject.SetActive(_enableTourMode && StepCount > 0);
			}

			if (_guideModeTabGuideButton != null)
			{
				_guideModeTabGuideButton.gameObject.SetActive(_enableTourMode && StepCount > 0);
			}

			_inputController?.SetOverlayInputBlocked(this, true);
			RenderGuideCategory();
		}

		public void Close()
		{
			_isOpen = false;
			ClearHighlights();

			if (_focusMarker != null) _focusMarker.gameObject.SetActive(false);
			if (_tourPanel != null) _tourPanel.SetActive(false);
			if (_guidePanel != null) _guidePanel.SetActive(false);
			if (_rootOverlay != null) _rootOverlay.SetActive(false);

			EnsureInputController();
			_inputController?.SetOverlayInputBlocked(this, false);
		}

		public void NextStep()
		{
			if (!_isOpen || !_isTourMode)
			{
				return;
			}

			IReadOnlyList<TourStepInfo> steps = EquipmentGuideCatalog.GetTourSteps(_labId);
			if (_currentStepIndex + 1 >= steps.Count)
			{
				Close();
				return;
			}

			_currentStepIndex++;
			RenderCurrentTourStep();
		}

		public void PreviousStep()
		{
			if (!_isOpen || !_isTourMode || _currentStepIndex <= 0)
			{
				return;
			}

			_currentStepIndex--;
			RenderCurrentTourStep();
		}

		public void SwitchToGuide()
		{
			OpenGuide(_currentCategory);
		}

		public void SwitchToTour()
		{
			OpenTour(_currentStepIndex);
		}

		public void SelectCategory(GuideCategory category)
		{
			_currentCategory = category;
			if (_isOpen && !_isTourMode)
			{
				RenderGuideCategory();
			}
		}

		public void SelectStandLab(LabId lab)
		{
			if (lab == LabId.MainMenu)
			{
				return;
			}

			_selectedStandLab = lab;
			if (_isOpen && !_isTourMode && _currentCategory == GuideCategory.Stand)
			{
				RenderGuideCategory();
			}
		}

		private void SelectControlsCategory() => SelectCategory(GuideCategory.Controls);
		private void SelectGeneratorCategory() => SelectCategory(GuideCategory.Generator);
		private void SelectReceiverCategory() => SelectCategory(GuideCategory.Receiver);
		private void SelectStandCategory() => SelectCategory(GuideCategory.Stand);

		private void EnsureInputController()
		{
			if (_inputController == null)
			{
				ServiceManager.TryGetService(out _inputController);
			}
		}

		private void RenderCurrentTourStep()
		{
			IReadOnlyList<TourStepInfo> steps = EquipmentGuideCatalog.GetTourSteps(_labId);
			if (steps.Count == 0)
			{
				return;
			}

			_currentStepIndex = Mathf.Clamp(_currentStepIndex, 0, steps.Count - 1);
			TourStepInfo step = steps[_currentStepIndex];

			if (_tourStepBadgeText != null)
			{
				_tourStepBadgeText.text = $"ШАГ {_currentStepIndex + 1} ИЗ {steps.Count}";
			}

			if (_tourProgressFill != null)
			{
				_tourProgressFill.fillAmount = (float)(_currentStepIndex + 1) / steps.Count;
			}

			if (_tourTitleText != null)
			{
				_tourTitleText.text = step.Title;
			}

			if (_tourBodyText != null)
			{
				_tourBodyText.text = step.Body.Replace("Shift", $"<color={LabUITheme.HexAmber}><b>Shift</b></color>");
			}

			bool hasTip = !string.IsNullOrEmpty(step.Tip);
			if (_tourTipContainer != null)
			{
				_tourTipContainer.SetActive(hasTip);
			}

			if (_tourTipText != null && hasTip)
			{
				_tourTipText.text = step.Tip.Replace("Shift", $"<color={LabUITheme.HexAmber}><b>Shift</b></color>");
			}

			if (_tourPrevButton != null)
			{
				_tourPrevButton.interactable = _currentStepIndex > 0;
			}

			if (_tourNextButtonText != null)
			{
				_tourNextButtonText.text = _currentStepIndex + 1 >= steps.Count ? "Готово" : "Далее";
			}

			ApplyHighlightForStep(step);
		}

		private void ApplyHighlightForStep(TourStepInfo step)
		{
			ClearHighlights();
			_activeTargetTransform = null;

			if (string.IsNullOrEmpty(step.TargetKey))
			{
				if (_focusMarker != null) _focusMarker.gameObject.SetActive(false);
				return;
			}

			TourHighlightTarget matched = FindHighlightTarget(step.TargetKey);
			if (matched == null || matched.TargetTransform == null)
			{
				if (_focusMarker != null) _focusMarker.gameObject.SetActive(false);
				return;
			}

			_activeTargetTransform = matched.TargetTransform;

			// Highlight existing Outline components under target instrument (guaranteed restored on ClearHighlights)
			Outline[] outlines = _activeTargetTransform.GetComponentsInChildren<Outline>(includeInactive: false);
			for (int i = 0; i < outlines.Length; i++)
			{
				Outline outline = outlines[i];
				if (outline == null || _savedOutlines.ContainsKey(outline))
				{
					continue;
				}

				_savedOutlines[outline] = new OutlineSnapshot
				{
					Color = outline.OutlineColor,
					Width = outline.OutlineWidth,
					Enabled = outline.enabled
				};

				outline.enabled = true;
				outline.OutlineColor = LabUITheme.Cyan;
				outline.OutlineWidth = Mathf.Max(outline.OutlineWidth, 4.5f);
			}

			if (_focusMarker != null)
			{
				_focusMarker.gameObject.SetActive(true);
				if (_focusLabelText != null)
				{
					_focusLabelText.text = !string.IsNullOrEmpty(step.TargetLabel)
						? step.TargetLabel
						: matched.DisplayLabel;
				}

				UpdateFocusMarkerPosition();
			}
		}

		private void ClearHighlights()
		{
			foreach (KeyValuePair<Outline, OutlineSnapshot> kvp in _savedOutlines)
			{
				if (kvp.Key != null)
				{
					kvp.Key.OutlineColor = kvp.Value.Color;
					kvp.Key.OutlineWidth = kvp.Value.Width;
					kvp.Key.enabled = kvp.Value.Enabled;
				}
			}

			_savedOutlines.Clear();
			_activeTargetTransform = null;
		}

		private TourHighlightTarget FindHighlightTarget(string key)
		{
			if (_highlightTargets == null)
			{
				return null;
			}

			for (int i = 0; i < _highlightTargets.Length; i++)
			{
				if (_highlightTargets[i] != null &&
					string.Equals(_highlightTargets[i].Key, key, StringComparison.OrdinalIgnoreCase))
				{
					return _highlightTargets[i];
				}
			}

			return null;
		}

		private void UpdateFocusMarkerPosition()
		{
			Camera cam = Camera.main;
			if (cam == null || _activeTargetTransform == null || _focusMarker == null)
			{
				return;
			}

			Vector3 worldPoint = ComputeTargetCenter(_activeTargetTransform);
			Vector3 screenPoint = cam.WorldToScreenPoint(worldPoint);
			if (screenPoint.z <= 0f)
			{
				_focusMarker.gameObject.SetActive(false);
				return;
			}

			if (!_focusMarker.gameObject.activeSelf)
			{
				_focusMarker.gameObject.SetActive(true);
			}

			if (_canvasRect != null)
			{
				Camera uiCam = (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
					? _parentCanvas.worldCamera
					: null;
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPoint, uiCam, out Vector2 localPoint))
				{
					float halfW = _canvasRect.rect.width * 0.5f - 110f;
					float halfH = _canvasRect.rect.height * 0.5f - 90f;
					localPoint.x = Mathf.Clamp(localPoint.x, -halfW, halfW);
					localPoint.y = Mathf.Clamp(localPoint.y, -halfH + 140f, halfH);
					_focusMarker.anchoredPosition = localPoint;
				}
			}

			if (_focusRingImage != null)
			{
				float pulse = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 3.5f);
				_focusRingImage.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
			}
		}

		private static Vector3 ComputeTargetCenter(Transform target)
		{
			Renderer[] renderers = target.GetComponentsInChildren<Renderer>(includeInactive: false);
			bool hasBounds = false;
			Bounds combined = new Bounds(target.position, Vector3.zero);
			for (int i = 0; i < renderers.Length; i++)
			{
				if (renderers[i] == null) continue;
				if (!hasBounds)
				{
					combined = renderers[i].bounds;
					hasBounds = true;
				}
				else
				{
					combined.Encapsulate(renderers[i].bounds);
				}
			}

			return hasBounds ? combined.center : target.position;
		}

		private void RenderGuideCategory()
		{
			UpdateCategoryTabVisuals();

			bool showStandSelector = _currentCategory == GuideCategory.Stand;
			if (_standSelectorRow != null)
			{
				_standSelectorRow.SetActive(showStandSelector);
			}

			if (_guideScrollRect != null)
			{
				RectTransform scRt = _guideScrollRect.GetComponent<RectTransform>();
				if (scRt != null)
				{
					scRt.offsetMax = new Vector2(scRt.offsetMax.x, showStandSelector ? -212f : -166f);
				}
			}

			if (showStandSelector)
			{
				UpdateStandSelectorVisuals();
			}

			if (_guideTitleText != null)
			{
				_guideTitleText.text = "Справочник оборудования";
			}

			if (_guideSubtitleText != null)
			{
				if (_currentCategory == GuideCategory.Stand)
				{
					LabMetadata meta = EquipmentGuideCatalog.GetLabMetadata(_selectedStandLab);
					_guideSubtitleText.text = $"{meta.Badge} · {meta.CardTitle}";
				}
				else
				{
					_guideSubtitleText.text = $"Раздел: {EquipmentGuideCatalog.GetCategoryTitle(_currentCategory)}";
				}
			}

			RebuildGuideCards(EquipmentGuideCatalog.GetGuideItems(_currentCategory, _selectedStandLab));
		}

		private void UpdateCategoryTabVisuals()
		{
			SetTabStyle(_tabControlsButton, _currentCategory == GuideCategory.Controls);
			SetTabStyle(_tabGeneratorButton, _currentCategory == GuideCategory.Generator);
			SetTabStyle(_tabReceiverButton, _currentCategory == GuideCategory.Receiver);
			SetTabStyle(_tabStandButton, _currentCategory == GuideCategory.Stand);
		}

		private void UpdateStandSelectorVisuals()
		{
			if (_standLabButtons == null)
			{
				return;
			}

			for (int i = 0; i < _standLabButtons.Length; i++)
			{
				LabId lab = (LabId)(i + 1);
				SetSubPillStyle(_standLabButtons[i], _selectedStandLab == lab);
			}
		}

		private static void SetTabStyle(Button button, bool active)
		{
			if (button == null) return;
			Image img = button.GetComponent<Image>();
			if (img != null)
			{
				img.color = active ? LabUITheme.Amber : LabUITheme.CardBg;
			}

			TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
			if (label != null)
			{
				label.color = active ? LabUITheme.TextOnAmber : LabUITheme.TextSecondary;
			}
		}

		private static void SetSubPillStyle(Button button, bool active)
		{
			if (button == null) return;
			Image img = button.GetComponent<Image>();
			if (img != null)
			{
				img.color = active ? LabUITheme.CyanSoftBg : LabUITheme.PanelBgDeep;
			}

			Transform border = button.transform.Find("Border");
			if (border != null && border.TryGetComponent(out Image borderImg))
			{
				borderImg.color = active ? LabUITheme.Cyan : LabUITheme.BorderMuted;
			}

			TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
			if (label != null)
			{
				label.color = active ? LabUITheme.Cyan : LabUITheme.TextSecondary;
			}
		}

		private void RebuildGuideCards(IReadOnlyList<EquipmentItemInfo> items)
		{
			if (_guideContent == null)
			{
				return;
			}

			for (int i = 0; i < _spawnedGuideCards.Count; i++)
			{
				if (_spawnedGuideCards[i] != null)
				{
					Destroy(_spawnedGuideCards[i]);
				}
			}

			_spawnedGuideCards.Clear();

			// Also clear any leftover children safely
			for (int i = _guideContent.childCount - 1; i >= 0; i--)
			{
				Destroy(_guideContent.GetChild(i).gameObject);
			}

			for (int i = 0; i < items.Count; i++)
			{
				GameObject card = CreateGuideItemCard(items[i]);
				card.transform.SetParent(_guideContent, false);
				_spawnedGuideCards.Add(card);
			}

			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate(_guideContent);
			if (_guideScrollRect != null)
			{
				_guideScrollRect.verticalNormalizedPosition = 1f;
			}
		}

		private GameObject CreateGuideItemCard(EquipmentItemInfo item)
		{
			var cardGo = new GameObject("GuideItemCard", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
			Image cardImg = cardGo.GetComponent<Image>();
			cardImg.sprite = _cardSprite;
			cardImg.type = _cardSprite != null ? Image.Type.Sliced : Image.Type.Simple;
			cardImg.color = LabUITheme.CardBg;
			cardImg.raycastTarget = false;

			VerticalLayoutGroup vlg = cardGo.GetComponent<VerticalLayoutGroup>();
			vlg.padding = new RectOffset(22, 22, 16, 16);
			vlg.spacing = 8f;
			vlg.childAlignment = TextAnchor.UpperLeft;
			vlg.childControlWidth = true;
			vlg.childControlHeight = true;
			vlg.childForceExpandWidth = true;
			vlg.childForceExpandHeight = false;

			LayoutElement cardLe = cardGo.GetComponent<LayoutElement>();
			cardLe.minHeight = 96f;

			// Subtle crisp border overlay (ignores layout)
			var borderGo = new GameObject("Border", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
			borderGo.transform.SetParent(cardGo.transform, false);
			RectTransform borderRt = borderGo.GetComponent<RectTransform>();
			borderRt.anchorMin = Vector2.zero;
			borderRt.anchorMax = Vector2.one;
			borderRt.offsetMin = Vector2.zero;
			borderRt.offsetMax = Vector2.zero;
			Image borderImg = borderGo.GetComponent<Image>();
			borderImg.sprite = _cardBorderSprite;
			borderImg.type = _cardBorderSprite != null ? Image.Type.Sliced : Image.Type.Simple;
			borderImg.color = item.Accent == GuideAccent.Amber
				? new Color(LabUITheme.Amber.r, LabUITheme.Amber.g, LabUITheme.Amber.b, 0.52f)
				: (item.Accent == GuideAccent.Cyan
					? new Color(LabUITheme.Cyan.r, LabUITheme.Cyan.g, LabUITheme.Cyan.b, 0.45f)
					: LabUITheme.BorderSubtle);
			borderImg.raycastTarget = false;
			borderGo.GetComponent<LayoutElement>().ignoreLayout = true;

			// Left accent stripe (ignores layout)
			var stripeGo = new GameObject("AccentBar", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
			stripeGo.transform.SetParent(cardGo.transform, false);
			RectTransform stripeRt = stripeGo.GetComponent<RectTransform>();
			stripeRt.anchorMin = new Vector2(0f, 0f);
			stripeRt.anchorMax = new Vector2(0f, 1f);
			stripeRt.pivot = new Vector2(0f, 0.5f);
			stripeRt.anchoredPosition = new Vector2(0f, 0f);
			stripeRt.sizeDelta = new Vector2(4f, -16f);
			Image stripeImg = stripeGo.GetComponent<Image>();
			stripeImg.color = item.Accent == GuideAccent.Amber
				? LabUITheme.Amber
				: (item.Accent == GuideAccent.Cyan ? LabUITheme.Cyan : LabUITheme.BorderSubtle);
			stripeImg.raycastTarget = false;
			stripeGo.GetComponent<LayoutElement>().ignoreLayout = true;

			// Header row: Name + Key/Range badge
			var headerGo = new GameObject("Header", typeof(RectTransform), typeof(HorizontalLayoutGroup));
			headerGo.transform.SetParent(cardGo.transform, false);
			HorizontalLayoutGroup hlg = headerGo.GetComponent<HorizontalLayoutGroup>();
			hlg.spacing = 14f;
			hlg.childAlignment = TextAnchor.MiddleLeft;
			hlg.childControlWidth = true;
			hlg.childControlHeight = true;
			hlg.childForceExpandWidth = false;
			hlg.childForceExpandHeight = false;

			var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
			titleGo.transform.SetParent(headerGo.transform, false);
			TextMeshProUGUI titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
			titleTmp.text = item.Name;
			titleTmp.font = _headingFont != null ? _headingFont : TMP_Settings.defaultFontAsset;
			titleTmp.fontSize = 23f;
			titleTmp.color = LabUITheme.TextPrimary;
			titleTmp.textWrappingMode = TextWrappingModes.Normal;
			titleTmp.overflowMode = TextOverflowModes.Overflow;
			titleTmp.raycastTarget = false;
			LayoutElement titleLe = titleGo.GetComponent<LayoutElement>();
			titleLe.flexibleWidth = 1f;

			if (!string.IsNullOrEmpty(item.Badge))
			{
				var badgeGo = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
				badgeGo.transform.SetParent(headerGo.transform, false);
				Image badgeImg = badgeGo.GetComponent<Image>();
				badgeImg.sprite = _pillSprite;
				badgeImg.type = _pillSprite != null ? Image.Type.Sliced : Image.Type.Simple;
				badgeImg.color = item.Accent == GuideAccent.Amber
					? LabUITheme.AmberSoftBg
					: (item.Accent == GuideAccent.Cyan ? LabUITheme.CyanSoftBg : LabUITheme.PanelBgDeep);
				badgeImg.raycastTarget = false;

				HorizontalLayoutGroup badgeHlg = badgeGo.GetComponent<HorizontalLayoutGroup>();
				badgeHlg.padding = new RectOffset(12, 12, 4, 4);
				badgeHlg.childAlignment = TextAnchor.MiddleCenter;
				badgeHlg.childControlWidth = true;
				badgeHlg.childControlHeight = true;
				badgeHlg.childForceExpandWidth = false;
				badgeHlg.childForceExpandHeight = false;

				var badgeTxtGo = new GameObject("BadgeText", typeof(RectTransform), typeof(TextMeshProUGUI));
				badgeTxtGo.transform.SetParent(badgeGo.transform, false);
				TextMeshProUGUI badgeTmp = badgeTxtGo.GetComponent<TextMeshProUGUI>();
				badgeTmp.text = item.Badge;
				badgeTmp.font = _bodyFont != null ? _bodyFont : TMP_Settings.defaultFontAsset;
				badgeTmp.fontSize = 15f;
				badgeTmp.fontStyle = FontStyles.Bold;
				badgeTmp.color = item.Accent == GuideAccent.Amber
					? LabUITheme.Amber
					: (item.Accent == GuideAccent.Cyan ? LabUITheme.Cyan : LabUITheme.TextSecondary);
				badgeTmp.alignment = TextAlignmentOptions.Center;
				badgeTmp.textWrappingMode = TextWrappingModes.NoWrap;
				badgeTmp.overflowMode = TextOverflowModes.Overflow;
				badgeTmp.raycastTarget = false;
			}

			// Description body
			var descGo = new GameObject("Description", typeof(RectTransform), typeof(TextMeshProUGUI));
			descGo.transform.SetParent(cardGo.transform, false);
			TextMeshProUGUI descTmp = descGo.GetComponent<TextMeshProUGUI>();
			descTmp.text = item.Description.Replace("Shift", $"<color={LabUITheme.HexAmber}><b>Shift</b></color>");
			descTmp.font = _bodyFont != null ? _bodyFont : TMP_Settings.defaultFontAsset;
			descTmp.fontSize = 17f;
			descTmp.lineSpacing = 4f;
			descTmp.color = LabUITheme.TextSecondary;
			descTmp.textWrappingMode = TextWrappingModes.Normal;
			descTmp.overflowMode = TextOverflowModes.Overflow;
			descTmp.raycastTarget = false;

			return cardGo;
		}
	}
}
