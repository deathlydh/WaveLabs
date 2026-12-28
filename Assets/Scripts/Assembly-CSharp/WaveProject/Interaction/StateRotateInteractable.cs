using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace WaveProject.Interaction
{
	public class StateRotateInteractable : DirectionInteractable
	{
		private float _minValue;

		private float _maxValue;

		public List<float> states;

		public int currentState;

		private float stateAngle;

		public float AngleRange
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public virtual void SetDefaultValue(float currentValue)
		{
		}

		public float GetValue()
		{
			return default;
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		public StateRotateInteractable()
		{
		}
	}
}
