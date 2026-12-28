using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject
{
	public class CarriageStation : MonoBehaviour
	{
		[SerializeField]
		private MoveBetweenPointsInteractable _piston;

		[SerializeField]
		public MoveBetweenPointsInteractable _longCarriage;

		[SerializeField]
		public MoveBetweenPointsInteractable _crossCarriage;

		[SerializeField]
		private Lab1Calculation _calculator;

		[SerializeField]
		private float ConstDistFromLongToPiston;

		[SerializeField]
		private float ConstDistFromCrossToPiston;

		[SerializeField]
		public float ConstStandWidth;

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
		}

		public void Update()
		{
		}

		private float GetCrossDistanceToPiston()
		{
			return default;
		}

		private float GetLongDistanceToPiston()
		{
			return default;
		}

		private float GetPistonOffset()
		{
			return default;
		}

		private float GetLongOffset()
		{
			return default;
		}

		private float GetCrossOffset()
		{
			return default;
		}

		private void SendData()
		{
		}

		public CarriageStation()
		{
		}
	}
}
