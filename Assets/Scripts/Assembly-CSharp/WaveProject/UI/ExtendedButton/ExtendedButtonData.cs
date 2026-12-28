using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI.ExtendedButton
{
	[Serializable]
	public class ExtendedButtonData : MonoBehaviour
	{
		[Flags]
		public enum ExtendedButtonEdits
		{
			None = 0,
			ImageColor = 1,
			ImageSize = 2,
			ImageSprite = 4,
			TextColor = 8,
			TextSize = 0x10
		}

		[SerializeField]
		private ExtendedButtonEdits _edits;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private ColorBlock _imageColors;

		[SerializeField]
		private SizeBlock _imageSizes;

		[SerializeField]
		private SpriteState _imageSprites;

		[SerializeField]
		private TextMeshProUGUI _textElement;

		[SerializeField]
		private ColorBlock _textElementColors;

		[SerializeField]
		private SizeBlock _textElementSizes;

		public ExtendedButtonEdits Edits
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		public Image Image
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public ColorBlock ImageColors
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		public SizeBlock ImageSizes
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		public SpriteState ImageSprites
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		public TextMeshProUGUI TextElement
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public ColorBlock TextElementColors
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		public SizeBlock TextElementSizes
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		protected void OnValidate()
		{
		}

		public ExtendedButtonData()
		{
		}
	}
}
