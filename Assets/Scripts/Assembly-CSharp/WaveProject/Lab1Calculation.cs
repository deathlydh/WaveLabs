using UnityEngine;
using WaveProject.PhysicsModels;

namespace WaveProject
{
	public class Lab1Calculation : Calculator
	{
		[SerializeField]
		private CarriageStation _carriageStation;

		[Space]
		[SerializeField]
		private float waveSpeed = (float)Lab1Math.SpeedOfLight;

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
			double speed = waveSpeed > 0f && !float.IsNaN(waveSpeed) && !float.IsInfinity(waveSpeed)
				? waveSpeed
				: Lab1Math.SpeedOfLight;

			if (_carriageStation == null)
			{
				double frequencyHz = Lab1Math.MHzToHz(Frequency);
				waveLength = SanitizeFloat(Lab1Math.CalculateFreeSpaceWavelength(frequencyHz, speed));
				closedWaveLength = 0f;
				return 0f;
			}

			Lab1SlotType slotType = _carriageStation.crossInsert
				? Lab1SlotType.Transverse
				: (_carriageStation.longInsert ? Lab1SlotType.Longitudinal : Lab1SlotType.None);

			Lab1ProbeType probeType = _carriageStation.loopInsert
				? Lab1ProbeType.Loop
				: Lab1ProbeType.Pin;

			double result = Lab1Math.CalculateSquaredSignalTerm(
				PowerFactor,
				Frequency,
				slotType,
				probeType,
				xDistance,
				zDistance,
				out double freeSpaceWavelength,
				out double waveguideWavelength,
				_carriageStation.ConstStandWidth,
				speed);

			waveLength = SanitizeFloat(freeSpaceWavelength);
			closedWaveLength = SanitizeFloat(waveguideWavelength);

			return SanitizeFloat(result);
		}

		public void SendX(float x)
		{
			xDistance = float.IsNaN(x) || float.IsInfinity(x) ? 0f : x;
		}

		public void SendZ(float z)
		{
			zDistance = float.IsNaN(z) || float.IsInfinity(z) ? 0f : z;
		}

		public Lab1Calculation()
		{
		}

		private static float SanitizeFloat(double value)
		{
			if (double.IsNaN(value) || double.IsInfinity(value))
			{
				return 0f;
			}

			float converted = (float)value;
			return float.IsNaN(converted) || float.IsInfinity(converted) ? 0f : converted;
		}
	}
}
