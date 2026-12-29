using UnityEngine;
using WaveProject.PhysicsModels;

namespace WaveProject
{
	public class Lab2Calculation : Calculator
	{
		[SerializeField]
		private RotatableStation _rotatableStation;

		[SerializeField]
		[Space]
		private float waveSpeed = (float)Lab2Math.SpeedOfLight;

		[SerializeField]
		private float waveSupression = (float)Lab2Math.DefaultH11Suppression;

		[SerializeField]
		private float waveguideRadius = (float)Lab2Math.DefaultWaveguideRadius;

		[SerializeField]
		private float basePistonOffset = (float)Lab2Math.DefaultProbeOffset;

		[SerializeField]
		[Space]
		public float waveLength;

		[SerializeField]
		public float secondaryWaveLength;

		[SerializeField]
		public float closedWaveLength;

		public bool _isConnectionSmooth;

		public override void Init()
		{
			_isConnectionSmooth = true;
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			double frequencyHz = Lab2Math.MHzToHz(Frequency);
			double lambda = Lab2Math.CalculateFreeSpaceWavelength(frequencyHz, waveSpeed);
			double lambdaE01 = Lab2Math.CalculateWaveguideWavelengthE01(frequencyHz, waveguideRadius, waveSpeed);
			double lambdaH11 = Lab2Math.CalculateWaveguideWavelengthH11(frequencyHz, waveguideRadius, waveSpeed);

			waveLength = ToSafeFloat(lambda);
			secondaryWaveLength = ToSafeFloat(lambdaE01);
			closedWaveLength = ToSafeFloat(lambdaH11);

			if (_rotatableStation == null || lambda <= 0.0)
			{
				return 0f;
			}

			float pistonOffsetMeters = _rotatableStation.GetPistonOffset();
			float rotationDegrees = _rotatableStation.GetRotation();

			double squaredSignal = Lab2Math.CalculateSquaredSignal(
				PowerFactor,
				Frequency,
				pistonOffsetMeters,
				rotationDegrees,
				_isConnectionSmooth,
				waveguideRadius,
				basePistonOffset,
				waveSupression,
				waveSpeed);

			return ToSafeFloat(squaredSignal);
		}

		public Lab2Calculation()
		{
		}

		private static float ToSafeFloat(double value)
		{
			float result = (float)value;
			return float.IsNaN(result) || float.IsInfinity(result) ? 0f : result;
		}
	}
}
