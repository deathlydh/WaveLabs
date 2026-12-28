using System.Globalization;
using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
	[Token(Token = "0x2000022")]
	public static class DOTweenModuleUI
	{
		[Token(Token = "0x2000023")]
		public static class Utils
		{
			[Token(Token = "0x600009D")]
			[Address(RVA = "0xAE4A", Offset = "0xAE4A", VA = "0xAE4A")]
			public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
			{
				return default;
			}
		}

		[Token(Token = "0x6000073")]
		[Address(RVA = "0xAE21", Offset = "0xAE21", VA = "0xAE21")]
		public static TweenerCore<float, float, FloatOptions> DOFade(this CanvasGroup target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000074")]
		[Address(RVA = "0xAE22", Offset = "0xAE22", VA = "0xAE22")]
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Graphic target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000075")]
		[Address(RVA = "0xAE23", Offset = "0xAE23", VA = "0xAE23")]
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Graphic target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000076")]
		[Address(RVA = "0xAD84", Offset = "0xAD84", VA = "0xAD84")]
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Image target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000077")]
		[Address(RVA = "0xAE24", Offset = "0xAE24", VA = "0xAE24")]
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Image target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000078")]
		[Address(RVA = "0xAE25", Offset = "0xAE25", VA = "0xAE25")]
		public static TweenerCore<float, float, FloatOptions> DOFillAmount(this Image target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000079")]
		[Address(RVA = "0xAE26", Offset = "0xAE26", VA = "0xAE26")]
		public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration)
		{
			return null;
		}

		[Token(Token = "0x600007A")]
		[Address(RVA = "0xAE27", Offset = "0xAE27", VA = "0xAE27")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOFlexibleSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600007B")]
		[Address(RVA = "0xAE28", Offset = "0xAE28", VA = "0xAE28")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOMinSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600007C")]
		[Address(RVA = "0xAE29", Offset = "0xAE29", VA = "0xAE29")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPreferredSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600007D")]
		[Address(RVA = "0xAE2A", Offset = "0xAE2A", VA = "0xAE2A")]
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Outline target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600007E")]
		[Address(RVA = "0xAE2B", Offset = "0xAE2B", VA = "0xAE2B")]
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Outline target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600007F")]
		[Address(RVA = "0xAE2C", Offset = "0xAE2C", VA = "0xAE2C")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOScale(this Outline target, Vector2 endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000080")]
		[Address(RVA = "0xAE2D", Offset = "0xAE2D", VA = "0xAE2D")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000081")]
		[Address(RVA = "0xAE2E", Offset = "0xAE2E", VA = "0xAE2E")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000082")]
		[Address(RVA = "0xAE2F", Offset = "0xAE2F", VA = "0xAE2F")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosY(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000083")]
		[Address(RVA = "0xAE30", Offset = "0xAE30", VA = "0xAE30")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000084")]
		[Address(RVA = "0xAE31", Offset = "0xAE31", VA = "0xAE31")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DX(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000085")]
		[Address(RVA = "0xAE32", Offset = "0xAE32", VA = "0xAE32")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DY(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000086")]
		[Address(RVA = "0xAE33", Offset = "0xAE33", VA = "0xAE33")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DZ(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000087")]
		[Address(RVA = "0xAE34", Offset = "0xAE34", VA = "0xAE34")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMax(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000088")]
		[Address(RVA = "0xAE35", Offset = "0xAE35", VA = "0xAE35")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMin(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000089")]
		[Address(RVA = "0xAE36", Offset = "0xAE36", VA = "0xAE36")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivot(this RectTransform target, Vector2 endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600008A")]
		[Address(RVA = "0xAE37", Offset = "0xAE37", VA = "0xAE37")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotX(this RectTransform target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600008B")]
		[Address(RVA = "0xAE38", Offset = "0xAE38", VA = "0xAE38")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotY(this RectTransform target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600008C")]
		[Address(RVA = "0xAE39", Offset = "0xAE39", VA = "0xAE39")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600008D")]
		[Address(RVA = "0xAE3A", Offset = "0xAE3A", VA = "0xAE3A")]
		public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600008E")]
		[Address(RVA = "0xAE3B", Offset = "0xAE3B", VA = "0xAE3B")]
		public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			return null;
		}

		[Token(Token = "0x600008F")]
		[Address(RVA = "0xAE3C", Offset = "0xAE3C", VA = "0xAE3C")]
		public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			return null;
		}

		[Token(Token = "0x6000090")]
		[Address(RVA = "0xAE3D", Offset = "0xAE3D", VA = "0xAE3D")]
		public static Sequence DOJumpAnchorPos(this RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000091")]
		[Address(RVA = "0xAE3E", Offset = "0xAE3E", VA = "0xAE3E")]
		public static Tweener DONormalizedPos(this ScrollRect target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000092")]
		[Address(RVA = "0xAE3F", Offset = "0xAE3F", VA = "0xAE3F")]
		public static Tweener DOHorizontalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000093")]
		[Address(RVA = "0xAE40", Offset = "0xAE40", VA = "0xAE40")]
		public static Tweener DOVerticalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000094")]
		[Address(RVA = "0xAE41", Offset = "0xAE41", VA = "0xAE41")]
		public static TweenerCore<float, float, FloatOptions> DOValue(this Slider target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000095")]
		[Address(RVA = "0xAE42", Offset = "0xAE42", VA = "0xAE42")]
		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Text target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000096")]
		[Address(RVA = "0xAE43", Offset = "0xAE43", VA = "0xAE43")]
		public static TweenerCore<int, int, NoOptions> DOCounter(this Text target, int fromValue, int endValue, float duration, [Optional][DefaultParameterValue(true)] bool addThousandsSeparator, [Optional] CultureInfo culture)
		{
			return null;
		}

		[Token(Token = "0x6000097")]
		[Address(RVA = "0xAE44", Offset = "0xAE44", VA = "0xAE44")]
		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Text target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000098")]
		[Address(RVA = "0xAE45", Offset = "0xAE45", VA = "0xAE45")]
		public static TweenerCore<string, string, StringOptions> DOText(this Text target, string endValue, float duration, [Optional][DefaultParameterValue(true)] bool richTextEnabled, [Optional][DefaultParameterValue(0)] ScrambleMode scrambleMode, [Optional] string scrambleChars)
		{
			return null;
		}

		[Token(Token = "0x6000099")]
		[Address(RVA = "0xAE46", Offset = "0xAE46", VA = "0xAE46")]
		public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600009A")]
		[Address(RVA = "0xAE47", Offset = "0xAE47", VA = "0xAE47")]
		public static Tweener DOBlendableColor(this Image target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600009B")]
		[Address(RVA = "0xAE48", Offset = "0xAE48", VA = "0xAE48")]
		public static Tweener DOBlendableColor(this Text target, Color endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x600009C")]
		[Address(RVA = "0xAE49", Offset = "0xAE49", VA = "0xAE49")]
		public static TweenerCore<Vector2, Vector2, CircleOptions> DOShapeCircle(this RectTransform target, Vector2 center, float endValueDegrees, float duration, bool relativeCenter = false, bool snapping = false)
		{
			return null;
		}
	}
}
