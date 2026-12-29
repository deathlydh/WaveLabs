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
			TotalDeltaDistance = Utils.Remap(GetValue(), _minValue, _maxValue, 0f, 1f) / Sensitivity;
		}

		public float GetValue()
		{
			return Utils.GetValueByRotationInRange(Transform.rotation, -AngleRange, AngleRange, _minValue, _maxValue, ExitAxis);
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
