using UnityEngine;
using WaveProject.PhysicsModels;

namespace WaveProject
{
	public class Lab4Calculation : Calculator
	{
		/// <summary>
		/// Deterministic fallback theta_init (midpoint of [110, 130] deg) used only when
		/// PowerUnit is null or has not been initialized (e.g. isolated unit tests).
		/// In runtime scenes, PowerUnit.Init() is the single source of truth for theta_init.
		/// </summary>
		public const float FallbackInitialPolarizationAngleDeg = (float)Lab4Math.DefaultInitialPolarizationAngleDeg;

		[SerializeField]
		private PowerUnit powerUnit;

		public bool reversed;

		private float betta;

		private float phi;

		private float ferriteDiff;

		public float InitialPolarizationAngleDeg =>
			(powerUnit != null && powerUnit.HasInitialPolarizationAngle)
				? powerUnit.InitialPolarizationAngleDeg
				: FallbackInitialPolarizationAngleDeg;

		public float FerriteAttenuationDiffDb => ferriteDiff;

		public float PolarizationAngleDeg => betta;

		public float HornAngleDeg => phi;

		public override void Init()
		{
			ferriteDiff = UnityEngine.Random.Range(
				(float)Lab4Math.MinFerriteAttenuationDiffDb,
				(float)Lab4Math.MaxFerriteAttenuationDiffDb);

			betta = ResolvePolarizationAngle();
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			if (powerUnit == null)
			{
				return 0f;
			}

			if (!Lab4Math.IsFinite(Frequency) || Frequency <= 0f ||
				!Lab4Math.IsFinite(PowerFactor) || PowerFactor <= 0f)
			{
				return 0f;
			}

			betta = ResolvePolarizationAngle();

			float unitRotation = powerUnit.GetRotation();
			if (!Lab4Math.IsFinite(unitRotation))
			{
				return 0f;
			}

			phi = unitRotation;

			double squaredSignal = Lab4Math.CalculateSignalSquared(
				PowerFactor,
				phi,
				betta,
				ferriteDiff,
				reversed);

			float result = (float)squaredSignal;
			return Lab4Math.IsFinite(result) ? result : 0f;
		}

		private float ResolvePolarizationAngle()
		{
			if (powerUnit != null && powerUnit.HasInitialPolarizationAngle)
			{
				float unitPolarizationAngle = powerUnit.GetPolarizationAngle();
				if (Lab4Math.IsFinite(unitPolarizationAngle))
				{
					return unitPolarizationAngle;
				}
			}

			return FallbackInitialPolarizationAngleDeg;
		}

		public Lab4Calculation()
		{
		}
	}
}
