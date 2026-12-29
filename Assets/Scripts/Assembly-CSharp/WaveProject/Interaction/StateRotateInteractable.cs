using System.Collections.Generic;
using UnityEngine;
using WaveProject.Utility;

namespace WaveProject.Interaction
{
	public class StateRotateInteractable : DirectionInteractable
	{
		private float _minValue;

		private float _maxValue;

		public List<float> states;

		public int currentState;

		private float stateAngle;

		[field: SerializeField]
		public float AngleRange { get; protected set; } = 90f;

		public virtual void SetDefaultValue(float currentValue)
		{
			_minValue = 0f;
			stateAngle = AngleRange / states.Count;
			_maxValue = states.Count - 1;
			Transform.localRotation = Utils.GetRotationForState(currentValue, stateAngle, ExitAxis);
			currentState = (int)currentValue;
			TotalDeltaDistance = Utils.Remap(currentValue, _minValue, _maxValue, 0f, 1f) / Sensitivity;
		}

		public float GetValue()
		{
			return states[currentState];
		}

		public override void CustomUpdate(Vector2 delta)
		{
			UpdateDeltaDistance(delta);
			Transform.localRotation = Utils.GetRotationInRange(TotalDeltaDistance * Sensitivity, 0f, 1f, -AngleRange, AngleRange, ExitAxis);
			float value = Utils.GetValueByRotationInRange(Transform.rotation, -AngleRange, AngleRange, _minValue, _maxValue, ExitAxis);
			currentState = Mathf.RoundToInt(Mathf.Clamp(value, _minValue, _maxValue));

			if (Input.GetMouseButtonUp(0))
			{
				Transform.localRotation = Utils.GetRotationForState(currentState, stateAngle, ExitAxis);
				FinishChanging();
			}
		}
	}
}
