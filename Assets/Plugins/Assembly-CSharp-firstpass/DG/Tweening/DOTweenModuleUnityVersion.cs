using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	[Token(Token = "0x200004D")]
	public static class DOTweenModuleUnityVersion
	{
		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x2000050")]
		[CompilerGenerated]
		private struct _003CAsyncWaitForCompletion_003Ed__10 : IAsyncStateMachine
		{
			[Token(Token = "0x400006A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x400006B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x400006C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Tween t;

			[Token(Token = "0x400006D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			[Token(Token = "0x6000133")]
			[Address(RVA = "0x8B13", Offset = "0x8B13", VA = "0x8B13", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x6000134")]
			[Address(RVA = "0xAEE0", Offset = "0xAEE0", VA = "0xAEE0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x2000051")]
		[CompilerGenerated]
		private struct _003CAsyncWaitForElapsedLoops_003Ed__13 : IAsyncStateMachine
		{
			[Token(Token = "0x400006E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x400006F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000070")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Tween t;

			[Token(Token = "0x4000071")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			public int elapsedLoops;

			[Token(Token = "0x4000072")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			[Token(Token = "0x6000135")]
			[Address(RVA = "0x8B15", Offset = "0x8B15", VA = "0x8B15", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x6000136")]
			[Address(RVA = "0xAEE1", Offset = "0xAEE1", VA = "0xAEE1", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x2000052")]
		[CompilerGenerated]
		private struct _003CAsyncWaitForKill_003Ed__12 : IAsyncStateMachine
		{
			[Token(Token = "0x4000073")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000074")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000075")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Tween t;

			[Token(Token = "0x4000076")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			[Token(Token = "0x6000137")]
			[Address(RVA = "0x8B17", Offset = "0x8B17", VA = "0x8B17", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x6000138")]
			[Address(RVA = "0xAEE2", Offset = "0xAEE2", VA = "0xAEE2", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x2000053")]
		[CompilerGenerated]
		private struct _003CAsyncWaitForPosition_003Ed__14 : IAsyncStateMachine
		{
			[Token(Token = "0x4000077")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000078")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000079")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Tween t;

			[Token(Token = "0x400007A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			public float position;

			[Token(Token = "0x400007B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			[Token(Token = "0x6000139")]
			[Address(RVA = "0x8B19", Offset = "0x8B19", VA = "0x8B19", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x600013A")]
			[Address(RVA = "0xAEE3", Offset = "0xAEE3", VA = "0xAEE3", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x2000054")]
		[CompilerGenerated]
		private struct _003CAsyncWaitForRewind_003Ed__11 : IAsyncStateMachine
		{
			[Token(Token = "0x400007C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x400007D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x400007E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Tween t;

			[Token(Token = "0x400007F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			[Token(Token = "0x600013B")]
			[Address(RVA = "0x8B1B", Offset = "0x8B1B", VA = "0x8B1B", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x600013C")]
			[Address(RVA = "0xAEE4", Offset = "0xAEE4", VA = "0xAEE4", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[Token(Token = "0x2000055")]
		[CompilerGenerated]
		private struct _003CAsyncWaitForStart_003Ed__15 : IAsyncStateMachine
		{
			[Token(Token = "0x4000080")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000081")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000082")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public Tween t;

			[Token(Token = "0x4000083")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			[Token(Token = "0x600013D")]
			[Address(RVA = "0x8B1D", Offset = "0x8B1D", VA = "0x8B1D", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x600013E")]
			[Address(RVA = "0xAEE5", Offset = "0xAEE5", VA = "0xAEE5", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[Token(Token = "0x600011D")]
		[Address(RVA = "0xAECA", Offset = "0xAECA", VA = "0xAECA")]
		public static Sequence DOGradientColor(this Material target, Gradient gradient, float duration)
		{
			return null;
		}

		[Token(Token = "0x600011E")]
		[Address(RVA = "0xAECB", Offset = "0xAECB", VA = "0xAECB")]
		public static Sequence DOGradientColor(this Material target, Gradient gradient, string property, float duration)
		{
			return null;
		}

		[Token(Token = "0x600011F")]
		[Address(RVA = "0xAECC", Offset = "0xAECC", VA = "0xAECC")]
		public static CustomYieldInstruction WaitForCompletion(this Tween t, bool returnCustomYieldInstruction)
		{
			return null;
		}

		[Token(Token = "0x6000120")]
		[Address(RVA = "0xAECD", Offset = "0xAECD", VA = "0xAECD")]
		public static CustomYieldInstruction WaitForRewind(this Tween t, bool returnCustomYieldInstruction)
		{
			return null;
		}

		[Token(Token = "0x6000121")]
		[Address(RVA = "0xAECE", Offset = "0xAECE", VA = "0xAECE")]
		public static CustomYieldInstruction WaitForKill(this Tween t, bool returnCustomYieldInstruction)
		{
			return null;
		}

		[Token(Token = "0x6000122")]
		[Address(RVA = "0xAECF", Offset = "0xAECF", VA = "0xAECF")]
		public static CustomYieldInstruction WaitForElapsedLoops(this Tween t, int elapsedLoops, bool returnCustomYieldInstruction)
		{
			return null;
		}

		[Token(Token = "0x6000123")]
		[Address(RVA = "0xAED0", Offset = "0xAED0", VA = "0xAED0")]
		public static CustomYieldInstruction WaitForPosition(this Tween t, float position, bool returnCustomYieldInstruction)
		{
			return null;
		}

		[Token(Token = "0x6000124")]
		[Address(RVA = "0xAED1", Offset = "0xAED1", VA = "0xAED1")]
		public static CustomYieldInstruction WaitForStart(this Tween t, bool returnCustomYieldInstruction)
		{
			return null;
		}

		[Token(Token = "0x6000125")]
		[Address(RVA = "0xAED2", Offset = "0xAED2", VA = "0xAED2")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOOffset(this Material target, Vector2 endValue, int propertyID, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000126")]
		[Address(RVA = "0xAED3", Offset = "0xAED3", VA = "0xAED3")]
		public static TweenerCore<Vector2, Vector2, VectorOptions> DOTiling(this Material target, Vector2 endValue, int propertyID, float duration)
		{
			return null;
		}

		[Token(Token = "0x6000127")]
		[Address(RVA = "0xAED4", Offset = "0xAED4", VA = "0xAED4")]
		[AsyncStateMachine(typeof(_003CAsyncWaitForCompletion_003Ed__10))]
		public static Task AsyncWaitForCompletion(this Tween t)
		{
			return null;
		}

		[Token(Token = "0x6000128")]
		[Address(RVA = "0xAED5", Offset = "0xAED5", VA = "0xAED5")]
		[AsyncStateMachine(typeof(_003CAsyncWaitForRewind_003Ed__11))]
		public static Task AsyncWaitForRewind(this Tween t)
		{
			return null;
		}

		[Token(Token = "0x6000129")]
		[Address(RVA = "0xAED6", Offset = "0xAED6", VA = "0xAED6")]
		[AsyncStateMachine(typeof(_003CAsyncWaitForKill_003Ed__12))]
		public static Task AsyncWaitForKill(this Tween t)
		{
			return null;
		}

		[Token(Token = "0x600012A")]
		[Address(RVA = "0xAED7", Offset = "0xAED7", VA = "0xAED7")]
		[AsyncStateMachine(typeof(_003CAsyncWaitForElapsedLoops_003Ed__13))]
		public static Task AsyncWaitForElapsedLoops(this Tween t, int elapsedLoops)
		{
			return null;
		}

		[Token(Token = "0x600012B")]
		[Address(RVA = "0xAED8", Offset = "0xAED8", VA = "0xAED8")]
		[AsyncStateMachine(typeof(_003CAsyncWaitForPosition_003Ed__14))]
		public static Task AsyncWaitForPosition(this Tween t, float position)
		{
			return null;
		}

		[Token(Token = "0x600012C")]
		[Address(RVA = "0xAED9", Offset = "0xAED9", VA = "0xAED9")]
		[AsyncStateMachine(typeof(_003CAsyncWaitForStart_003Ed__15))]
		public static Task AsyncWaitForStart(this Tween t)
		{
			return null;
		}
	}
}
