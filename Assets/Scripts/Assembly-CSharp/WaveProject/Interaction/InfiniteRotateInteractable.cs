using UnityEngine;

namespace WaveProject.Interaction
{
	internal class InfiniteRotateInteractable : DirectionInteractable
	{
		public virtual void SetDefaultRotation(float rotationInDegree)
		{
		}

		protected override void UpdateDeltaDistance(Vector2 delta)
		{
		}

		public float GetRotation()
		{
			return default;
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		public InfiniteRotateInteractable()
		{
		}
	}
}
