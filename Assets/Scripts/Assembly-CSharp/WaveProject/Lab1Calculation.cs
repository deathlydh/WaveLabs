using UnityEngine;

namespace WaveProject
{
	public class Lab1Calculation : Calculator
	{
		[SerializeField]
		private CarriageStation _carriageStation;

		[Space]
		[SerializeField]
		private float waveSpeed;

		[SerializeField]
		public float waveLength;

		[SerializeField]
		public float closedWaveLength;

		private float xDistance;

		private float zDistance;

		public override void Init()
		{
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		public void SendX(float x)
		{
		}

		public void SendZ(float z)
		{
		}

		public Lab1Calculation()
		{
		}
	}
}
