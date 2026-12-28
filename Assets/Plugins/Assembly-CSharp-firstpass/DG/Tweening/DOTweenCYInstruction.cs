using Il2CppDummyDll;
using UnityEngine;

namespace DG.Tweening
{
	[Token(Token = "0x2000056")]
	public static class DOTweenCYInstruction
	{
		[Token(Token = "0x2000057")]
		public class WaitForCompletion : CustomYieldInstruction
		{
			[Token(Token = "0x4000084")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			[Token(Token = "0x17000001")]
			public override bool keepWaiting
			{
				[Token(Token = "0x600013F")]
				[Address(RVA = "0xAEE6", Offset = "0xAEE6", VA = "0xAEE6", Slot = "7")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x6000140")]
			[Address(RVA = "0xAEE7", Offset = "0xAEE7", VA = "0xAEE7")]
			public WaitForCompletion(Tween tween)
			{
			}
		}

		[Token(Token = "0x2000058")]
		public class WaitForRewind : CustomYieldInstruction
		{
			[Token(Token = "0x4000085")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			[Token(Token = "0x17000002")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000141")]
				[Address(RVA = "0xAEE8", Offset = "0xAEE8", VA = "0xAEE8", Slot = "7")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x6000142")]
			[Address(RVA = "0xAEE9", Offset = "0xAEE9", VA = "0xAEE9")]
			public WaitForRewind(Tween tween)
			{
			}
		}

		[Token(Token = "0x2000059")]
		public class WaitForKill : CustomYieldInstruction
		{
			[Token(Token = "0x4000086")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			[Token(Token = "0x17000003")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000143")]
				[Address(RVA = "0xAEEA", Offset = "0xAEEA", VA = "0xAEEA", Slot = "7")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x6000144")]
			[Address(RVA = "0xAEEB", Offset = "0xAEEB", VA = "0xAEEB")]
			public WaitForKill(Tween tween)
			{
			}
		}

		[Token(Token = "0x200005A")]
		public class WaitForElapsedLoops : CustomYieldInstruction
		{
			[Token(Token = "0x4000087")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			[Token(Token = "0x4000088")]
			[FieldOffset(Offset = "0xC")]
			private readonly int elapsedLoops;

			[Token(Token = "0x17000004")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000145")]
				[Address(RVA = "0xAEEC", Offset = "0xAEEC", VA = "0xAEEC", Slot = "7")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x6000146")]
			[Address(RVA = "0xAEED", Offset = "0xAEED", VA = "0xAEED")]
			public WaitForElapsedLoops(Tween tween, int elapsedLoops)
			{
			}
		}

		[Token(Token = "0x200005B")]
		public class WaitForPosition : CustomYieldInstruction
		{
			[Token(Token = "0x4000089")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			[Token(Token = "0x400008A")]
			[FieldOffset(Offset = "0xC")]
			private readonly float position;

			[Token(Token = "0x17000005")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000147")]
				[Address(RVA = "0xAEEE", Offset = "0xAEEE", VA = "0xAEEE", Slot = "7")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x6000148")]
			[Address(RVA = "0xAEEF", Offset = "0xAEEF", VA = "0xAEEF")]
			public WaitForPosition(Tween tween, float position)
			{
			}
		}

		[Token(Token = "0x200005C")]
		public class WaitForStart : CustomYieldInstruction
		{
			[Token(Token = "0x400008B")]
			[FieldOffset(Offset = "0x8")]
			private readonly Tween t;

			[Token(Token = "0x17000006")]
			public override bool keepWaiting
			{
				[Token(Token = "0x6000149")]
				[Address(RVA = "0xAEF0", Offset = "0xAEF0", VA = "0xAEF0", Slot = "7")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x600014A")]
			[Address(RVA = "0xAEF1", Offset = "0xAEF1", VA = "0xAEF1")]
			public WaitForStart(Tween tween)
			{
			}
		}
	}
}
