using System.Runtime.CompilerServices;
using UnityEngine;

namespace WaveProject.Configs
{
	[CreateAssetMenu(fileName = "InteractionSettings", menuName = "Configs/InteractionSettings", order = 0)]
	public class InteractionSettings : ScriptableObject
	{
		public const float INTERNAL_WAVEGUIDE_WIDTH = 0.023f;

		public const float SPEED_OF_LIGHT = 300000000f;

		public const float MIH_FREQUENCY = 7500f;

		public const float MAX_FREQUENCY = 10500f;

		public const float MIN_WEAKENING = 20f;

		public const float MAX_WEAKENING = 80f;

		private static InteractionSettings _instance;

		public float Sensitivity
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float FovMinValue
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float FovDefaultValue
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float FovChangingSpeed
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float FovSensitivity
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float CameraMoveSpeed
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float MaxPower
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float PowerStep
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float FrequencyStep
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float WeakeningStep
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float MaxReceiverScaleFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float MaxReceiverMultiplierFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float MinZeroOffsetFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float StartZeroOffsetFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float MaxZeroOffsetFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float ReceiverArrowSpeedToTarget
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float MaxElectricPower
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float ElectricPowerStep
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public static InteractionSettings Data
		{
			get
			{
				return null;
			}
		}

		public InteractionSettings()
		{
		}
	}
}
