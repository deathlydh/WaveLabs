using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	[Token(Token = "0x2000014")]
	public static class DOTweenModulePhysics2D
	{
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xADF3", Offset = "0xADF3", VA = "0xADF3")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOMove(this Rigidbody2D target, Vector2 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000043")]
		[Address(RVA = "0xADF4", Offset = "0xADF4", VA = "0xADF4")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOMoveX(this Rigidbody2D target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000044")]
		[Address(RVA = "0xADF5", Offset = "0xADF5", VA = "0xADF5")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOMoveY(this Rigidbody2D target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000045")]
		[Address(RVA = "0xADF6", Offset = "0xADF6", VA = "0xADF6")]
		public static TweenerCore<float, float, FloatOptions> DORotate(this Rigidbody2D target, float endValue, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000046")]
		[Address(RVA = "0xADF7", Offset = "0xADF7", VA = "0xADF7")]
		public static Sequence DOJump(this Rigidbody2D target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000047")]
		[Address(RVA = "0xADF8", Offset = "0xADF8", VA = "0xADF8")]
		public static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody2D target, Vector2[] path, float duration, [Optional][DefaultParameterValue(0)] PathType pathType, [Optional][DefaultParameterValue(1)] PathMode pathMode, [Optional][DefaultParameterValue(10)] int resolution, [Optional] Color? gizmoColor)
		{
			return null;
		}

		[Token(Token = "0x6000048")]
		[Address(RVA = "0xADF9", Offset = "0xADF9", VA = "0xADF9")]
		public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody2D target, Vector2[] path, float duration, [Optional][DefaultParameterValue(0)] PathType pathType, [Optional][DefaultParameterValue(1)] PathMode pathMode, [Optional][DefaultParameterValue(10)] int resolution, [Optional] Color? gizmoColor)
		{
			return null;
		}

		[Token(Token = "0x6000049")]
		[Address(RVA = "0xADB0", Offset = "0xADB0", VA = "0xADB0")]
		internal static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody2D target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			return null;
		}

		[Token(Token = "0x600004A")]
		[Address(RVA = "0xADB1", Offset = "0xADB1", VA = "0xADB1")]
		internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody2D target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			return null;
		}
	}
}
