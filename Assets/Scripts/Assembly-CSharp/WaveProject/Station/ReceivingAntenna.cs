using System;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	public class ReceivingAntenna : MonoBehaviour
	{
		[SerializeField]
		private float _baseDistance = 4f;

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

		public float PowerFactor { get; private set; }

		public float Frequency { get; private set; }

		public bool GeneratorEnabled => Frequency != 0f;

		private void OnValidate()
		{
			if (_thisAntennaDistancePoint != null && _secondAntennaDistancePoint != null)
			{
				_baseDistance = GetPointsDistance();
			}
		}

		public void Init()
		{
			_secondAntenna.Init();
			_secondAntenna.SetDefaultPosition(UnityEngine.Random.Range(0f, 1f));
			_secondAntenna.SetDefaultValue();

			_rotatePart.Init();
			_rotatePart.SetDefaultRotation(UnityEngine.Random.Range(-90, 90));
		}

		private void Update()
		{
			_rotationText.text = $"{MathF.Round(GetRotation())}";
		}

		public float GetAntennasDistanceFactor()
		{
			float distance = GetPointsDistance();
			return _baseDistance / (distance * distance);
		}

		private float GetPointsDistance()
		{
			return Vector3.Distance(_thisAntennaDistancePoint.position, _secondAntennaDistancePoint.position);
		}

		public float GetRotation()
		{
			return _rotatePart.GetRotation();
		}

		public void SendPowerFactor(float power)
		{
			PowerFactor = power;
		}

		public void SendFrequency(float frequency)
		{
			Frequency = frequency;
		}
	}
}
