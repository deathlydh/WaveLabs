using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI.ExtendedButton
{
	[Serializable]
	[Token(Token = "0x200004A")]
	public class ExtendedButtonData : MonoBehaviour
	{
		[Token(Token = "0x200004B")]
		[Flags]
		public enum ExtendedButtonEdits
		{
			[Token(Token = "0x4000183")]
			None = 0,
			[Token(Token = "0x4000184")]
			ImageColor = 1,
			[Token(Token = "0x4000185")]
			ImageSize = 2,
			[Token(Token = "0x4000186")]
			ImageSprite = 4,
			[Token(Token = "0x4000187")]
			TextColor = 8,
			[Token(Token = "0x4000188")]
			TextSize = 0x10
		}

		[Token(Token = "0x400017A")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private ExtendedButtonEdits _edits;

		[Token(Token = "0x400017B")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Image _image;

		[Token(Token = "0x400017C")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private ColorBlock _imageColors;

		[Token(Token = "0x400017D")]
		[FieldOffset(Offset = "0x70")]
		[SerializeField]
		private SizeBlock _imageSizes;

		[Token(Token = "0x400017E")]
		[FieldOffset(Offset = "0x9C")]
		[SerializeField]
		private SpriteState _imageSprites;

		[Token(Token = "0x400017F")]
		[FieldOffset(Offset = "0xAC")]
		[SerializeField]
		private TextMeshProUGUI _textElement;

		[Token(Token = "0x4000180")]
		[FieldOffset(Offset = "0xB0")]
		[SerializeField]
		private ColorBlock _textElementColors;

		[Token(Token = "0x4000181")]
		[FieldOffset(Offset = "0x108")]
		[SerializeField]
		private SizeBlock _textElementSizes;

		[Token(Token = "0x17000024")]
		public ExtendedButtonEdits Edits
		{
			[Token(Token = "0x60001C2")]
			[Address(RVA = "0xB157", Offset = "0xB157", VA = "0xB157")]
			get
			{
				return default;
			}
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0xB158", Offset = "0xB158", VA = "0xB158")]
			private set
			{
			}
		}

		[Token(Token = "0x17000025")]
		public Image Image
		{
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0xB159", Offset = "0xB159", VA = "0xB159")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0xB15A", Offset = "0xB15A", VA = "0xB15A")]
			private set
			{
			}
		}

		[Token(Token = "0x17000026")]
		public ColorBlock ImageColors
		{
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0xB15B", Offset = "0xB15B", VA = "0xB15B")]
			get
			{
				return default;
			}
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0xB15C", Offset = "0xB15C", VA = "0xB15C")]
			private set
			{
			}
		}

		[Token(Token = "0x17000027")]
		public SizeBlock ImageSizes
		{
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0xB15D", Offset = "0xB15D", VA = "0xB15D")]
			get
			{
				return default;
			}
			[Token(Token = "0x60001C9")]
			[Address(RVA = "0xB15E", Offset = "0xB15E", VA = "0xB15E")]
			private set
			{
			}
		}

		[Token(Token = "0x17000028")]
		public SpriteState ImageSprites
		{
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0xB15F", Offset = "0xB15F", VA = "0xB15F")]
			get
			{
				return default;
			}
			[Token(Token = "0x60001CB")]
			[Address(RVA = "0xB160", Offset = "0xB160", VA = "0xB160")]
			private set
			{
			}
		}

		[Token(Token = "0x17000029")]
		public TextMeshProUGUI TextElement
		{
			[Token(Token = "0x60001CC")]
			[Address(RVA = "0xB161", Offset = "0xB161", VA = "0xB161")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001CD")]
			[Address(RVA = "0xB162", Offset = "0xB162", VA = "0xB162")]
			private set
			{
			}
		}

		[Token(Token = "0x1700002A")]
		public ColorBlock TextElementColors
		{
			[Token(Token = "0x60001CE")]
			[Address(RVA = "0xB163", Offset = "0xB163", VA = "0xB163")]
			get
			{
				return default;
			}
			[Token(Token = "0x60001CF")]
			[Address(RVA = "0xB164", Offset = "0xB164", VA = "0xB164")]
			private set
			{
			}
		}

		[Token(Token = "0x1700002B")]
		public SizeBlock TextElementSizes
		{
			[Token(Token = "0x60001D0")]
			[Address(RVA = "0xB165", Offset = "0xB165", VA = "0xB165")]
			get
			{
				return default;
			}
			[Token(Token = "0x60001D1")]
			[Address(RVA = "0xB166", Offset = "0xB166", VA = "0xB166")]
			private set
			{
			}
		}

		[Token(Token = "0x60001D2")]
		[Address(RVA = "0xB167", Offset = "0xB167", VA = "0xB167")]
		protected void OnValidate()
		{
		}

		[Token(Token = "0x60001D3")]
		[Address(RVA = "0xB168", Offset = "0xB168", VA = "0xB168")]
		public ExtendedButtonData()
		{
		}
	}
}
