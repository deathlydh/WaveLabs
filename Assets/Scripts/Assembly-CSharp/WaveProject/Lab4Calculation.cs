using UnityEngine;
using WaveProject.PhysicsModels;

namespace WaveProject
{
	public class Lab4Calculation : Calculator
	{
		[SerializeField]
		private PowerUnit powerUnit;

		public bool reversed;

		private float betta;

		private float phi;

		private float ferriteDiff;

		private float initialPolarizationAngle;

		public float InitialPolarizationAngleDeg => initialPolarizationAngle;

		public float FerriteAttenuationDiffDb => ferriteDiff;

		public float PolarizationAngleDeg => betta;

		public float HornAngleDeg => phi;

		public override void Init()
		{
			initialPolarizationAngle = UnityEngine.Random.Range(
				(float)Lab4Math.MinInitialPolarizationAngleDeg,
				(float)Lab4Math.MaxInitialPolarizationAngleDeg);

			ferriteDiff = UnityEngine.Random.Range(
				(float)Lab4Math.MinFerriteAttenuationDiffDb,
				(float)Lab4Math.MaxFerriteAttenuationDiffDb);

			betta = initialPolarizationAngle;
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

			float unitPolarizationAngle = powerUnit.GetPolarizationAngle();
			betta = (Lab4Math.IsFinite(unitPolarizationAngle) && unitPolarizationAngle != 0f)
				? unitPolarizationAngle
				: initialPolarizationAngle;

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

		public Lab4Calculation()
		{
		}
	}
}
