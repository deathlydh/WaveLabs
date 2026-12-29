using UnityEngine;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	internal class InfiniteRotateInteractable : DirectionInteractable
	{
		public virtual void SetDefaultRotation(float rotationInDegree)
		{
			Transform.rotation = Quaternion.Euler(ExitAxis * rotationInDegree);
			TotalDeltaDistance = Vector3.Scale(Transform.rotation.eulerAngles, ExitAxis).magnitude;
		}

		protected override void UpdateDeltaDistance(Vector2 delta)
		{
			TotalDeltaDistance += InputAxis == InputAxis.Horizontal ? delta.x : delta.y;
		}

		public float GetRotation()
		{
			return Vector3.Scale(transform.rotation.eulerAngles, ExitAxis).magnitude;
		}

		public override void CustomUpdate(Vector2 delta)
		{
			UpdateDeltaDistance(delta);
			Transform.localRotation = Quaternion.Euler(ExitAxis * TotalDeltaDistance);
			if (Input.GetMouseButtonUp(0))
			{
				FinishChanging();
			}
		}
	}
}
