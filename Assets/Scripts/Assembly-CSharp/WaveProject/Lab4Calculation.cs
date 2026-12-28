using UnityEngine;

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

		public override void Init()
		{
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		public Lab4Calculation()
		{
		}
	}
}
