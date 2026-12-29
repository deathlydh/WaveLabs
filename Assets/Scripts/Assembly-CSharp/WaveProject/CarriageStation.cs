using TMPro;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.PhysicsModels;

namespace WaveProject
{
	public class CarriageStation : MonoBehaviour
	{
		private const float LongCarriageScaleFactor = 3f;
		private const float CrossCarriageScaleFactor = 5f;

		[SerializeField]
		private MoveBetweenPointsInteractable _piston;

		[SerializeField]
		public MoveBetweenPointsInteractable _longCarriage;

		[SerializeField]
		public MoveBetweenPointsInteractable _crossCarriage;

		[SerializeField]
		private Lab1Calculation _calculator;

		[SerializeField]
		private float ConstDistFromLongToPiston = (float)Lab1Math.LongitudinalSlotBaseOffsetMeters;

		[SerializeField]
		private float ConstDistFromCrossToPiston = (float)Lab1Math.TransverseSlotBaseOffsetMeters;

		[SerializeField]
		public float ConstStandWidth = (float)Lab1Math.WaveguideWidthMeters;

		[SerializeField]
		private TMP_Text crossOffsetText;

		[SerializeField]
		private TMP_Text longOffsetText;

		[SerializeField]
		private TMP_Text pistonOffsetText;

		private float xDistance;

		private float zDistance;

		public bool crossInsert;

		public bool longInsert;

		public bool loopInsert;

		public void Init()
		{
			if (_piston != null)
			{
				_piston.Init();
				if (_piston._leftPoint != null && _piston._rightPoint != null)
				{
					_piston.SetDefaultPosition(0.5f);
					_piston.SetDefaultValue();
				}
			}

			if (_crossCarriage != null)
			{
				_crossCarriage.Init();
				if (_crossCarriage._leftPoint != null && _crossCarriage._rightPoint != null)
				{
					_crossCarriage.SetDefaultPosition(0.5f);
					_crossCarriage.SetDefaultValue();
				}
			}

			if (_longCarriage != null)
			{
				_longCarriage.Init();
				if (_longCarriage._leftPoint != null && _longCarriage._rightPoint != null)
				{
					_longCarriage.SetDefaultPosition(0.5f);
					_longCarriage.SetDefaultValue();
				}
			}
		}

		public void Update()
		{
			if (crossOffsetText != null)
			{
				crossOffsetText.text = (GetCrossOffset() * 1000f).ToString("0.00");
			}

			if (longOffsetText != null)
			{
				longOffsetText.text = (GetLongOffset() * 1000f).ToString("0.00");
			}

			if (pistonOffsetText != null)
			{
				pistonOffsetText.text = (GetPistonOffset() * 1000f).ToString("0.00");
			}

			if (crossInsert)
			{
				zDistance = GetCrossDistanceToPiston();
				xDistance = GetCrossOffset();
			}
			else if (longInsert)
			{
				xDistance = 1f;
				zDistance = GetLongDistanceToPiston();
			}
			else
			{
				xDistance = 0f;
				zDistance = 0f;
			}

			SendData();
		}

		private float GetCrossDistanceToPiston()
		{
			return SanitizeFloat(GetPistonOffset() + ConstDistFromCrossToPiston);
		}

		private float GetLongDistanceToPiston()
		{
			return SanitizeFloat(GetPistonOffset() + GetLongOffset() + ConstDistFromLongToPiston);
		}

		private float GetPistonOffset()
		{
			if (_piston == null || _piston._leftPoint == null)
			{
				return 0f;
			}

			return SanitizeFloat(Vector3.Distance(_piston.transform.position, _piston._leftPoint.position));
		}

		private float GetLongOffset()
		{
			if (_longCarriage == null || _longCarriage._leftPoint == null)
			{
				return 0f;
			}

			return SanitizeFloat(
				Vector3.Distance(_longCarriage.transform.localPosition, _longCarriage._leftPoint.localPosition)
				/ LongCarriageScaleFactor);
		}

		private float GetCrossOffset()
		{
			if (_crossCarriage == null || _crossCarriage._leftPoint == null)
			{
				return 0f;
			}

			return SanitizeFloat(
				Vector3.Distance(_crossCarriage.transform.position, _crossCarriage._leftPoint.position)
				/ CrossCarriageScaleFactor);
		}

		private static float SanitizeFloat(float value)
		{
			return float.IsNaN(value) || float.IsInfinity(value) ? 0f : value;
		}

		private void SendData()
		{
			if (_calculator == null)
			{
				return;
			}

			_calculator.SendX(xDistance);
			_calculator.SendZ(zDistance);
		}
	}
}
