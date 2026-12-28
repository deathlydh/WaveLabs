using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Scripting;

namespace DG.Tweening
{
	[Token(Token = "0x200005D")]
	public static class DOTweenModuleUtils
	{
		[Token(Token = "0x200005E")]
		public static class Physics
		{
			[Token(Token = "0x600014D")]
			[Address(RVA = "0xAEF4", Offset = "0xAEF4", VA = "0xAEF4")]
			public static void SetOrientationOnPath(PathOptions options, Tween t, Quaternion newRot, Transform trans)
			{
			}

			[Token(Token = "0x600014E")]
			[Address(RVA = "0xAEF5", Offset = "0xAEF5", VA = "0xAEF5")]
			public static bool HasRigidbody2D(Component target)
			{
				return default;
			}

			[Token(Token = "0x600014F")]
			[Address(RVA = "0xAEF6", Offset = "0xAEF6", VA = "0xAEF6")]
			[Preserve]
			public static bool HasRigidbody(Component target)
			{
				return default;
			}

			[Token(Token = "0x6000150")]
			[Address(RVA = "0xAEF7", Offset = "0xAEF7", VA = "0xAEF7")]
			[Preserve]
			public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
			{
				return null;
			}
		}

		[Token(Token = "0x400008C")]
		[FieldOffset(Offset = "0x0")]
		private static bool _initialized;

		[Token(Token = "0x600014B")]
		[Address(RVA = "0xAEF2", Offset = "0xAEF2", VA = "0xAEF2")]
		[Preserve]
		public static void Init()
		{
		}

		[Token(Token = "0x600014C")]
		[Address(RVA = "0xAEF3", Offset = "0xAEF3", VA = "0xAEF3")]
		[Preserve]
		private static void Preserver()
		{
		}
	}
}
