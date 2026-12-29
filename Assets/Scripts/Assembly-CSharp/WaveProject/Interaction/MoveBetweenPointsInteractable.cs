using UnityEngine;
using WaveProject.Utility;

namespace WaveProject.Interaction
{
	public class MoveBetweenPointsInteractable : DirectionInteractable
	{
		[SerializeField]
		public Transform _leftPoint;

		[SerializeField]
		public Transform _rightPoint;

		[SerializeField]
		public float precisionModifier = 1f;

		private float defaultValue;

		public void SetDefaultPosition(float time)
		{
			SetPosition(time);
		}

		public void SetDefaultValue()
		{
			defaultValue = Utils.InverseLerp(_leftPoint.position, _rightPoint.position, transform.position);
			TotalDeltaDistance = defaultValue / Sensitivity;
		}

		public override float GetPrecisionScale(bool fineAdjustment)
		{
			if (!fineAdjustment)
			{
				return 1f;
			}

			if (precisionModifier > 1f)
			{
				return 1f / precisionModifier;
			}

			return base.GetPrecisionScale(true);
		}

		public override void CustomUpdate(Vector2 delta)
		{
			UpdateDeltaDistance(delta);

			float time = TotalDeltaDistance * Sensitivity;
			SetPosition(time);

			if (Input.GetMouseButtonUp(0))
			{
				FinishChanging();
				Debug.Log(time);
			}
		}

		protected virtual void SetPosition(float time)
		{
			transform.position = Vector3.Lerp(_leftPoint.position, _rightPoint.position, time);
		}
	}
}
