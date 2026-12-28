using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	[Token(Token = "0x200001E")]
	public static class DOTweenModuleSprite
	{
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xAD82", Offset = "0xAD82", VA = "0xAD82")]
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this SpriteRenderer target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000067")]
		[Address(RVA = "0xAE15", Offset = "0xAE15", VA = "0xAE15")]
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this SpriteRenderer target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000068")]
		[Address(RVA = "0xAE16", Offset = "0xAE16", VA = "0xAE16")]
		public static Sequence DOGradientColor(this SpriteRenderer target, Gradient gradient, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000069")]
		[Address(RVA = "0xAE17", Offset = "0xAE17", VA = "0xAE17")]
		public static Tweener DOBlendableColor(this SpriteRenderer target, Color endValue, float duration)
		{
			return null;
		}
	}
}
