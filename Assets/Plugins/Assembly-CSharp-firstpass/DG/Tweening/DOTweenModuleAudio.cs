using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace DG.Tweening
{
	[Token(Token = "0x2000004")]
	public static class DOTweenModuleAudio
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0xADB6", Offset = "0xADB6", VA = "0xADB6")]
		public static TweenerCore<float, float, FloatOptions> DOFade(this AudioSource target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000004")]
		[Address(RVA = "0xADB7", Offset = "0xADB7", VA = "0xADB7")]
		public static TweenerCore<float, float, FloatOptions> DOPitch(this AudioSource target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000005")]
		[Address(RVA = "0xADB8", Offset = "0xADB8", VA = "0xADB8")]
		public static TweenerCore<float, float, FloatOptions> DOSetFloat(this AudioMixer target, string floatName, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000006")]
		[Address(RVA = "0xADB9", Offset = "0xADB9", VA = "0xADB9")]
		public static int DOComplete(this AudioMixer target, bool withCallbacks = false)
		{
			return default;
		}

		[Token(Token = "0x6000007")]
		[Address(RVA = "0xADBA", Offset = "0xADBA", VA = "0xADBA")]
		public static int DOKill(this AudioMixer target, bool complete = false)
		{
			return default;
		}

		[Token(Token = "0x6000008")]
		[Address(RVA = "0xADBB", Offset = "0xADBB", VA = "0xADBB")]
		public static int DOFlip(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x6000009")]
		[Address(RVA = "0xADBC", Offset = "0xADBC", VA = "0xADBC")]
		public static int DOGoto(this AudioMixer target, float to, bool andPlay = false)
		{
			return default;
		}

		[Token(Token = "0x600000A")]
		[Address(RVA = "0xADBD", Offset = "0xADBD", VA = "0xADBD")]
		public static int DOPause(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x600000B")]
		[Address(RVA = "0xADBE", Offset = "0xADBE", VA = "0xADBE")]
		public static int DOPlay(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x600000C")]
		[Address(RVA = "0xADBF", Offset = "0xADBF", VA = "0xADBF")]
		public static int DOPlayBackwards(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x600000D")]
		[Address(RVA = "0xADC0", Offset = "0xADC0", VA = "0xADC0")]
		public static int DOPlayForward(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x600000E")]
		[Address(RVA = "0xADC1", Offset = "0xADC1", VA = "0xADC1")]
		public static int DORestart(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x600000F")]
		[Address(RVA = "0xADC2", Offset = "0xADC2", VA = "0xADC2")]
		public static int DORewind(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x6000010")]
		[Address(RVA = "0xADC3", Offset = "0xADC3", VA = "0xADC3")]
		public static int DOSmoothRewind(this AudioMixer target)
		{
			return default;
		}

		[Token(Token = "0x6000011")]
		[Address(RVA = "0xADC4", Offset = "0xADC4", VA = "0xADC4")]
		public static int DOTogglePause(this AudioMixer target)
		{
			return default;
		}
	}
}
