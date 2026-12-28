using UnityEngine;

namespace WaveProject.Interaction
{
	public class MoveBetweenPointsInteractable : DirectionInteractable
	{
		[SerializeField]
		public Transform _leftPoint;

		[SerializeField]
		public Transform _rightPoint;

		[SerializeField]
		public float precisionModifier;

		private float defaultValue;

		public void SetDefaultPosition(float time)
		{
		}

		public void SetDefaultValue()
		{
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		protected virtual void SetPosition(float time)
		{
		}

		public MoveBetweenPointsInteractable()
		{
		}
	}
}
