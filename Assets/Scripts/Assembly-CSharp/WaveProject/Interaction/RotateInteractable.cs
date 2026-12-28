using System.Runtime.CompilerServices;
using UnityEngine;

namespace WaveProject.Interaction
{
	internal class RotateInteractable : DirectionInteractable
	{
		private float _minValue;

		private float _maxValue;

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

		public virtual void SetDefaultValue(float currentValue, float minValue, float maxValue)
		{
		}

		public float GetValue()
		{
			return default;
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		public RotateInteractable()
		{
		}
	}
}
