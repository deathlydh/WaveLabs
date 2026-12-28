using UnityEngine;

namespace WaveProject
{
	public class Lab2Calculation : Calculator
	{
		[SerializeField]
		private RotatableStation _rotatableStation;

		[SerializeField]
		[Space]
		private float waveSpeed;

		[SerializeField]
		private float waveSupression;

		[SerializeField]
		private float waveguideRadius;

		[SerializeField]
		private float basePistonOffset;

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
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		public Lab2Calculation()
		{
		}
	}
}
