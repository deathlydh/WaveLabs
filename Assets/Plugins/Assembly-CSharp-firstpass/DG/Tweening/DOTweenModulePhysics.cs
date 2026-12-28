using System.Runtime.InteropServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	[Token(Token = "0x2000008")]
	public static class DOTweenModulePhysics
	{
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xADCE", Offset = "0xADCE", VA = "0xADCE")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMove(this Rigidbody target, Vector3 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600001C")]
		[Address(RVA = "0xADCF", Offset = "0xADCF", VA = "0xADCF")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveX(this Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600001D")]
		[Address(RVA = "0xADD0", Offset = "0xADD0", VA = "0xADD0")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveY(this Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600001E")]
		[Address(RVA = "0xADD1", Offset = "0xADD1", VA = "0xADD1")]
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveZ(this Rigidbody target, float endValue, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x600001F")]
		[Address(RVA = "0xADD2", Offset = "0xADD2", VA = "0xADD2")]
		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DORotate(this Rigidbody target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			return null;
		}

		[Token(Token = "0x6000020")]
		[Address(RVA = "0xADD3", Offset = "0xADD3", VA = "0xADD3")]
		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DOLookAt(this Rigidbody target, Vector3 towards, float duration, [Optional][DefaultParameterValue(0)] AxisConstraint axisConstraint, [Optional] Vector3? up)
		{
			return null;
		}

		[Token(Token = "0x6000021")]
		[Address(RVA = "0xADD4", Offset = "0xADD4", VA = "0xADD4")]
		public static Sequence DOJump(this Rigidbody target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			return null;
		}

		[Token(Token = "0x6000022")]
		[Address(RVA = "0xADD5", Offset = "0xADD5", VA = "0xADD5")]
		public static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Vector3[] path, float duration, [Optional][DefaultParameterValue(0)] PathType pathType, [Optional][DefaultParameterValue(1)] PathMode pathMode, [Optional][DefaultParameterValue(10)] int resolution, [Optional] Color? gizmoColor)
		{
			return null;
		}

		[Token(Token = "0x6000023")]
		[Address(RVA = "0xADD6", Offset = "0xADD6", VA = "0xADD6")]
		public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Vector3[] path, float duration, [Optional][DefaultParameterValue(0)] PathType pathType, [Optional][DefaultParameterValue(1)] PathMode pathMode, [Optional][DefaultParameterValue(10)] int resolution, [Optional] Color? gizmoColor)
		{
			return null;
		}

		[Token(Token = "0x6000024")]
		[Address(RVA = "0xADAE", Offset = "0xADAE", VA = "0xADAE")]
		internal static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			return null;
		}

		[Token(Token = "0x6000025")]
		[Address(RVA = "0xADAF", Offset = "0xADAF", VA = "0xADAF")]
		internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
		{
			return null;
		}
	}
}
