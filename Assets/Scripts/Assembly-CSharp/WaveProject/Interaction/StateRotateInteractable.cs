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
			if (states == null || states.Count == 0)
			{
				_maxValue = 0f;
				stateAngle = 0f;
				currentState = 0;
				Transform.localRotation = Quaternion.identity;
				TotalDeltaDistance = 0f;
				return;
			}

			stateAngle = AngleRange / states.Count;
			_maxValue = states.Count - 1;
			currentState = ResolveStateIndex(currentValue);
			Transform.localRotation = GetRotationForStateIndex(currentState);
			SyncDeltaDistanceToState(currentState);
		}

		public float GetValue()
		{
			if (states == null || states.Count == 0)
			{
				return 0f;
			}

			int clampedIndex = Mathf.Clamp(currentState, 0, states.Count - 1);
			return states[clampedIndex];
		}

		public override void CustomUpdate(Vector2 delta)
		{
			if (states == null || states.Count == 0)
			{
				if (Input.GetMouseButtonUp(0))
				{
					FinishChanging();
				}

				return;
			}

			if (stateAngle <= 0f)
			{
				stateAngle = AngleRange / states.Count;
				_minValue = 0f;
				_maxValue = states.Count - 1;
			}

			UpdateDeltaDistance(delta);
			Transform.localRotation = Utils.GetRotationInRange(TotalDeltaDistance * Sensitivity, 0f, 1f, -AngleRange, AngleRange, ExitAxis);
			float statePosition = Utils.GetValueByRotationInRange(Transform.localRotation, -AngleRange, AngleRange, _minValue, states.Count, ExitAxis);
			currentState = Mathf.Clamp(Mathf.FloorToInt(statePosition), (int)_minValue, (int)_maxValue);

			if (Input.GetMouseButtonUp(0))
			{
				Transform.localRotation = GetRotationForStateIndex(currentState);
				SyncDeltaDistanceToState(currentState);
				FinishChanging();
			}
		}

		private int ResolveStateIndex(float targetValue)
		{
			int bestIndex = 0;
			float bestDiff = float.PositiveInfinity;
			for (int i = 0; i < states.Count; i++)
			{
				float diff = Mathf.Abs(states[i] - targetValue);
				if (diff < bestDiff)
				{
					bestDiff = diff;
					bestIndex = i;
				}
			}

			return bestIndex;
		}

		private Quaternion GetRotationForStateIndex(int stateIndex)
		{
			float stepAngle = stateAngle > 0f
				? stateAngle
				: (states != null && states.Count > 0 ? AngleRange / states.Count : 0f);
			if (Mathf.Approximately(AngleRange, 90f))
			{
				return Utils.GetRotationForState(stateIndex, stepAngle, ExitAxis);
			}

			if (ExitAxis.sqrMagnitude < 1e-12f)
			{
				return Quaternion.identity;
			}

			float angle = stepAngle * 2f * stateIndex + stepAngle - AngleRange;
			return Quaternion.AngleAxis(angle, ExitAxis.normalized);
		}

		private void SyncDeltaDistanceToState(int stateIndex)
		{
			if (Sensitivity <= 0f || states == null || states.Count == 0)
			{
				TotalDeltaDistance = 0f;
				return;
			}

			float normalized = (2f * stateIndex + 1f) / (2f * states.Count);
			TotalDeltaDistance = Mathf.Clamp01(normalized) / Sensitivity;
		}
	}
}
