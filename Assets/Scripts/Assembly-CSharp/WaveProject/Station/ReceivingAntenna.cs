using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	public class ReceivingAntenna : MonoBehaviour
	{
		[SerializeField]
		private float _baseDistance;

		[SerializeField]
		private MoveBetweenPointsInteractable _secondAntenna;

		[SerializeField]
		private Transform _thisAntennaDistancePoint;

		[SerializeField]
		private Transform _secondAntennaDistancePoint;

		[SerializeField]
		private InfiniteRotateInteractable _rotatePart;

		[SerializeField]
		private TMP_Text _rotationText;

		public float PowerFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float Frequency
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public bool GeneratorEnabled
		{
			get
			{
				return default;
			}
		}

		private void OnValidate()
		{
		}

		public void Init()
		{
		}

		private void Update()
		{
		}

		public float GetAntennasDistanceFactor()
		{
			return default;
		}

		private float GetPointsDistance()
		{
			return default;
		}

		public float GetRotation()
		{
			return default;
		}

		public void SendPowerFactor(float power)
		{
		}

		public void SendFrequency(float frequency)
		{
		}

		public ReceivingAntenna()
		{
		}
	}
}
