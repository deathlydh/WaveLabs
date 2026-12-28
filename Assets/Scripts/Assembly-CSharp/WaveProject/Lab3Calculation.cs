using UnityEngine;
using WaveProject.Station;
using WaveProject.Station.PlateLogic.Plates;

namespace WaveProject
{
	public class Lab3Calculation : Calculator
	{
		[SerializeField]
		private ReceivingAntenna _receivingAntenna;

		private PhaseShiftPlate _phaseShiftPlate;

		public double value;

		public override void Init()
		{
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			return default;
		}

		public void SendFrequency(float frequency)
		{
		}

		public void SendPowerFactor(float power)
		{
		}

		public void SetPhaseShiftPlate(PlateType type, float plateLength = 0f, float plateThickness = 0f, float plateResistance = 0f)
		{
		}

		public Lab3Calculation()
		{
		}
	}
}
