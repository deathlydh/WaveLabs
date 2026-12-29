using UnityEngine;
using WaveProject.PhysicsModels;
using WaveProject.Station;
using WaveProject.Station.PlateLogic.Plates;
using WaveProject.Utility;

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
			_phaseShiftPlate = new EmptyPhaseShiftPlate(0f, 0f);
		}

		public override float CalculateValue(float PowerFactor, float Frequency)
		{
			if (_receivingAntenna == null
				|| float.IsNaN(PowerFactor) || float.IsInfinity(PowerFactor)
				|| float.IsNaN(Frequency) || float.IsInfinity(Frequency)
				|| Frequency <= 0f)
			{
				value = 0.0;
				return 0f;
			}

			if (_phaseShiftPlate == null)
			{
				_phaseShiftPlate = new EmptyPhaseShiftPlate(0f, 0f);
			}

			float angleInRadians = Utils.DegreeToRadians(_receivingAntenna.GetRotation());
			double frequencyHz = Lab3Math.MHzToHz(Frequency);
			double variantWavelength = _phaseShiftPlate.GetVariantWavelength(frequencyHz);
			double polarizationTermSquared = _phaseShiftPlate.GetReceiverSignalLevel(angleInRadians, variantWavelength);

			value = Lab3Math.ComputeCalculatorValue(PowerFactor, polarizationTermSquared);
			if (double.IsNaN(value) || double.IsInfinity(value))
			{
				value = 0.0;
			}

			return (float)value;
		}

		public void SendFrequency(float frequency)
		{
			if (_receivingAntenna != null)
			{
				_receivingAntenna.SendFrequency(frequency);
			}
		}

		public void SendPowerFactor(float power)
		{
			if (_receivingAntenna != null)
			{
				_receivingAntenna.SendPowerFactor(power);
			}
		}

		public void SetPhaseShiftPlate(PlateType type, float plateLength = 0f, float plateThickness = 0f, float plateResistance = 0f)
		{
			float lengthMeters = Utils.MillimetersToMeters(plateLength);
			float thicknessMeters = Utils.MillimetersToMeters(plateThickness);

			switch (type)
			{
				case PlateType.None:
					_phaseShiftPlate = new EmptyPhaseShiftPlate(lengthMeters, thicknessMeters);
					break;
				case PlateType.Metal:
					_phaseShiftPlate = new MetalPhaseShiftPlate(lengthMeters, thicknessMeters);
					break;
				case PlateType.Dielectric:
					_phaseShiftPlate = new DielectricPhaseShiftPlate(lengthMeters, thicknessMeters, plateResistance);
					break;
				default:
					_phaseShiftPlate = new EmptyPhaseShiftPlate(0f, 0f);
					break;
			}
		}

		public Lab3Calculation()
		{
		}
	}
}
