using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI.ExtendedButton
{
	[RequireComponent(typeof(ExtendedButtonData))]
	public class ExtendedButton : Button
	{
		private ExtendedButtonData _data;

		protected override void Awake()
		{
			base.Awake();
			_data = GetComponent<ExtendedButtonData>();
			transition = Transition.None;
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			if (!gameObject.activeInHierarchy || _data == null)
			{
				return;
			}

			if (_data.Edits == ExtendedButtonData.ExtendedButtonEdits.None)
			{
				return;
			}

			Color imageColor;
			Vector2 imageSize;
			Sprite overrideSprite;
			Color textColor;
			Vector2 textSize;

			switch (state)
			{
				case SelectionState.Highlighted:
					imageColor = _data.ImageColors.highlightedColor;
					imageSize = _data.ImageSizes.HighlightedSize;
					overrideSprite = _data.ImageSprites.highlightedSprite;
					textColor = _data.TextElementColors.highlightedColor;
					textSize = _data.TextElementSizes.HighlightedSize;
					break;
				case SelectionState.Pressed:
					imageColor = _data.ImageColors.pressedColor;
					imageSize = _data.ImageSizes.PressedSize;
					overrideSprite = _data.ImageSprites.pressedSprite;
					textColor = _data.TextElementColors.pressedColor;
					textSize = _data.TextElementSizes.PressedSize;
					break;
				case SelectionState.Selected:
					imageColor = _data.ImageColors.selectedColor;
					imageSize = _data.ImageSizes.SelectedSize;
					overrideSprite = _data.ImageSprites.selectedSprite;
					textColor = _data.TextElementColors.selectedColor;
					textSize = _data.TextElementSizes.SelectedSize;
					break;
				case SelectionState.Disabled:
					imageColor = _data.ImageColors.disabledColor;
					imageSize = _data.ImageSizes.DisabledSize;
					overrideSprite = _data.ImageSprites.disabledSprite;
					textColor = _data.TextElementColors.disabledColor;
					textSize = _data.TextElementSizes.DisabledSize;
					break;
				default:
					imageColor = _data.ImageColors.normalColor;
					imageSize = _data.ImageSizes.NormalSize;
					overrideSprite = null;
					textColor = _data.TextElementColors.normalColor;
					textSize = _data.TextElementSizes.NormalSize;
					break;
			}

			KillTweens();

			if ((_data.Edits & ExtendedButtonData.ExtendedButtonEdits.ImageColor) != 0 && _data.Image != null)
			{
				if (instant || _data.ImageColors.fadeDuration <= 0f)
				{
					_data.Image.color = imageColor;
				}
				else
				{
					_data.Image.DOColor(imageColor, _data.ImageColors.fadeDuration);
				}
			}

			if ((_data.Edits & ExtendedButtonData.ExtendedButtonEdits.ImageSize) != 0 && _data.Image != null)
			{
				if (instant || _data.ImageSizes.FadeDuration <= 0f)
				{
					_data.Image.transform.localScale = new Vector3(imageSize.x, imageSize.y, 1f);
				}
				else
				{
					_data.Image.transform.DOScale(imageSize, _data.ImageSizes.FadeDuration);
				}
			}

			if ((_data.Edits & ExtendedButtonData.ExtendedButtonEdits.ImageSprite) != 0 && _data.Image != null)
			{
				_data.Image.overrideSprite = overrideSprite;
			}

			if ((_data.Edits & ExtendedButtonData.ExtendedButtonEdits.TextColor) != 0 && _data.TextElement != null)
			{
				if (instant || _data.TextElementColors.fadeDuration <= 0f)
				{
					_data.TextElement.color = textColor;
				}
				else
				{
					_data.TextElement.DOColor(textColor, _data.TextElementColors.fadeDuration);
				}
			}

			if ((_data.Edits & ExtendedButtonData.ExtendedButtonEdits.TextSize) != 0 && _data.TextElement != null)
			{
				if (instant || _data.TextElementSizes.FadeDuration <= 0f)
				{
					_data.TextElement.transform.localScale = new Vector3(textSize.x, textSize.y, 1f);
				}
				else
				{
					_data.TextElement.transform.DOScale(textSize, _data.TextElementSizes.FadeDuration);
				}
			}
		}

		protected override void OnDisable()
		{
			KillTweens();
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			KillTweens();
			base.OnDestroy();
		}

		private void KillTweens()
		{
			if (_data == null)
			{
				return;
			}

			if (_data.Image != null)
			{
				_data.Image.DOKill();
				_data.Image.transform.DOKill();
			}

			if (_data.TextElement != null)
			{
				_data.TextElement.DOKill();
				_data.TextElement.transform.DOKill();
			}
		}
	}
}
