using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Configs
{
	[Token(Token = "0x200006E")]
	[CreateAssetMenu(fileName = "InteractionSettings", menuName = "Configs/InteractionSettings", order = 0)]
	public class InteractionSettings : ScriptableObject
	{
		[Token(Token = "0x4000233")]
		public const float INTERNAL_WAVEGUIDE_WIDTH = 0.023f;

		[Token(Token = "0x4000234")]
		public const float SPEED_OF_LIGHT = 300000000f;

		[Token(Token = "0x4000235")]
		public const float MIH_FREQUENCY = 7500f;

		[Token(Token = "0x4000236")]
		public const float MAX_FREQUENCY = 10500f;

		[Token(Token = "0x4000237")]
		public const float MIN_WEAKENING = 20f;

		[Token(Token = "0x4000238")]
		public const float MAX_WEAKENING = 80f;

		[Token(Token = "0x4000239")]
		[FieldOffset(Offset = "0x0")]
		private static InteractionSettings _instance;

		[Token(Token = "0x1700004C")]
		public float Sensitivity
		{
			[Token(Token = "0x60002B5")]
			[Address(RVA = "0xB1FE", Offset = "0xB1FE", VA = "0xB1FE")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002B6")]
			[Address(RVA = "0xB1FF", Offset = "0xB1FF", VA = "0xB1FF")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004D")]
		public float FovMinValue
		{
			[Token(Token = "0x60002B7")]
			[Address(RVA = "0xB200", Offset = "0xB200", VA = "0xB200")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002B8")]
			[Address(RVA = "0xB201", Offset = "0xB201", VA = "0xB201")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004E")]
		public float FovDefaultValue
		{
			[Token(Token = "0x60002B9")]
			[Address(RVA = "0xB202", Offset = "0xB202", VA = "0xB202")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002BA")]
			[Address(RVA = "0xB203", Offset = "0xB203", VA = "0xB203")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004F")]
		public float FovChangingSpeed
		{
			[Token(Token = "0x60002BB")]
			[Address(RVA = "0xB204", Offset = "0xB204", VA = "0xB204")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002BC")]
			[Address(RVA = "0xB205", Offset = "0xB205", VA = "0xB205")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000050")]
		public float FovSensitivity
		{
			[Token(Token = "0x60002BD")]
			[Address(RVA = "0xB206", Offset = "0xB206", VA = "0xB206")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002BE")]
			[Address(RVA = "0xB207", Offset = "0xB207", VA = "0xB207")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000051")]
		public float CameraMoveSpeed
		{
			[Token(Token = "0x60002BF")]
			[Address(RVA = "0xB208", Offset = "0xB208", VA = "0xB208")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0xB209", Offset = "0xB209", VA = "0xB209")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000052")]
		public float MaxPower
		{
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0xB20A", Offset = "0xB20A", VA = "0xB20A")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0xB20B", Offset = "0xB20B", VA = "0xB20B")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000053")]
		public float PowerStep
		{
			[Token(Token = "0x60002C3")]
			[Address(RVA = "0xB20C", Offset = "0xB20C", VA = "0xB20C")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002C4")]
			[Address(RVA = "0xB20D", Offset = "0xB20D", VA = "0xB20D")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000054")]
		public float FrequencyStep
		{
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0xB20E", Offset = "0xB20E", VA = "0xB20E")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002C6")]
			[Address(RVA = "0xB20F", Offset = "0xB20F", VA = "0xB20F")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000055")]
		public float WeakeningStep
		{
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0xB210", Offset = "0xB210", VA = "0xB210")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002C8")]
			[Address(RVA = "0xB211", Offset = "0xB211", VA = "0xB211")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000056")]
		public float MaxReceiverScaleFactor
		{
			[Token(Token = "0x60002C9")]
			[Address(RVA = "0xB212", Offset = "0xB212", VA = "0xB212")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002CA")]
			[Address(RVA = "0xB213", Offset = "0xB213", VA = "0xB213")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000057")]
		public float MaxReceiverMultiplierFactor
		{
			[Token(Token = "0x60002CB")]
			[Address(RVA = "0xB214", Offset = "0xB214", VA = "0xB214")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002CC")]
			[Address(RVA = "0xB215", Offset = "0xB215", VA = "0xB215")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000058")]
		public float MinZeroOffsetFactor
		{
			[Token(Token = "0x60002CD")]
			[Address(RVA = "0xB216", Offset = "0xB216", VA = "0xB216")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002CE")]
			[Address(RVA = "0xB217", Offset = "0xB217", VA = "0xB217")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000059")]
		public float StartZeroOffsetFactor
		{
			[Token(Token = "0x60002CF")]
			[Address(RVA = "0xB218", Offset = "0xB218", VA = "0xB218")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002D0")]
			[Address(RVA = "0xB219", Offset = "0xB219", VA = "0xB219")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005A")]
		public float MaxZeroOffsetFactor
		{
			[Token(Token = "0x60002D1")]
			[Address(RVA = "0xB21A", Offset = "0xB21A", VA = "0xB21A")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002D2")]
			[Address(RVA = "0xB21B", Offset = "0xB21B", VA = "0xB21B")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005B")]
		public float ReceiverArrowSpeedToTarget
		{
			[Token(Token = "0x60002D3")]
			[Address(RVA = "0xB21C", Offset = "0xB21C", VA = "0xB21C")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002D4")]
			[Address(RVA = "0xB21D", Offset = "0xB21D", VA = "0xB21D")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005C")]
		public float MaxElectricPower
		{
			[Token(Token = "0x60002D5")]
			[Address(RVA = "0xB21E", Offset = "0xB21E", VA = "0xB21E")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002D6")]
			[Address(RVA = "0xB21F", Offset = "0xB21F", VA = "0xB21F")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005D")]
		public float ElectricPowerStep
		{
			[Token(Token = "0x60002D7")]
			[Address(RVA = "0xB220", Offset = "0xB220", VA = "0xB220")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60002D8")]
			[Address(RVA = "0xB221", Offset = "0xB221", VA = "0xB221")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005E")]
		public static InteractionSettings Data
		{
			[Token(Token = "0x60002D9")]
			[Address(RVA = "0xAF0D", Offset = "0xAF0D", VA = "0xAF0D")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60002DA")]
		[Address(RVA = "0xB222", Offset = "0xB222", VA = "0xB222")]
		public InteractionSettings()
		{
		}
	}
}
