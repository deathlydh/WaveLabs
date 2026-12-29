using UnityEngine;
using WaveProject.Utility;

namespace WaveProject.Interaction
{
	internal class RotateInteractable : DirectionInteractable
	{
		private float _minValue;

		private float _maxValue;

		[field: SerializeField]
		public float AngleRange { get; protected set; } = 90f;

		public virtual void SetDefaultValue(float currentValue, float minValue, float maxValue)
		{
			_maxValue = maxValue;
			_minValue = minValue;
			Transform.localRotation = Utils.GetRotationInRange(currentValue, minValue, maxValue, -AngleRange, AngleRange, ExitAxis);
			if (Sensitivity > 0f && !Mathf.Approximately(_minValue, _maxValue))
			{
				float normalized = Mathf.Clamp01(Utils.Remap(GetValue(), _minValue, _maxValue, 0f, 1f));
				TotalDeltaDistance = normalized / Sensitivity;
			}
			else
			{
				TotalDeltaDistance = 0f;
			}
		}

		public float GetValue()
		{
			return Utils.GetValueByRotationInRange(Transform.localRotation, -AngleRange, AngleRange, _minValue, _maxValue, ExitAxis);
		}

		public override void CustomUpdate(Vector2 delta)
		{
			UpdateDeltaDistance(delta);
			Transform.localRotation = Utils.GetRotationInRange(TotalDeltaDistance * Sensitivity, 0f, 1f, -AngleRange, AngleRange, ExitAxis);
			if (Input.GetMouseButtonUp(0))
			{
				FinishChanging();
			}
		}
	}
}
