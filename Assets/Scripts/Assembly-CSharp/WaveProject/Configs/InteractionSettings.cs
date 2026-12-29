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

		[field: Header("Interactable")]
		[field: SerializeField]
		public float Sensitivity { get; private set; } = 0.005f;

		[field: Range(0.01f, 1f)]
		[field: SerializeField]
		public float FineAdjustmentMultiplier { get; private set; } = 0.12f;

		[field: Header("Camera Fov")]
		[field: SerializeField]
		public float FovMinValue { get; private set; } = 20f;

		[field: SerializeField]
		public float FovDefaultValue { get; private set; } = 60f;

		[field: SerializeField]
		public float FovChangingSpeed { get; private set; } = 10f;

		[field: SerializeField]
		public float FovSensitivity { get; private set; } = 3f;

		[field: Header("Camera Movement")]
		[field: SerializeField]
		public float CameraMoveSpeed { get; private set; } = 2f;

		[field: Header("Generator")]
		[field: SerializeField]
		public float MaxPower { get; private set; } = 100f;

		[field: Min(0.01f)]
		[field: SerializeField]
		public float PowerStep { get; private set; } = 1.5f;

		[field: Min(0.01f)]
		[field: SerializeField]
		public float FrequencyStep { get; private set; } = 1.5f;

		[field: Min(0.01f)]
		[field: SerializeField]
		public float WeakeningStep { get; private set; } = 0.1f;

		[field: Header("Receiver")]
		[field: SerializeField]
		public float MaxReceiverScaleFactor { get; private set; } = 5f;

		[field: SerializeField]
		public float MaxReceiverMultiplierFactor { get; private set; } = 100f;

		[field: SerializeField]
		public float MinZeroOffsetFactor { get; private set; } = 0f;

		[field: SerializeField]
		public float StartZeroOffsetFactor { get; private set; } = 4f;

		[field: SerializeField]
		public float MaxZeroOffsetFactor { get; private set; } = 15f;

		[field: SerializeField]
		public float ReceiverArrowSpeedToTarget { get; private set; } = 2f;

		[field: Header("Power Unit")]
		[field: SerializeField]
		public float MaxElectricPower { get; private set; } = 1f;

		[field: SerializeField]
		public float ElectricPowerStep { get; private set; } = 1f;

		public static InteractionSettings Data
		{
			get
			{
				if (_instance == null)
				{
					_instance = Resources.Load<InteractionSettings>("Configs/InteractionSettings");
				}

				return _instance;
			}
		}
	}
}
