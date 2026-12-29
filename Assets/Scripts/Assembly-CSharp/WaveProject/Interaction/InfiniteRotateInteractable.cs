using UnityEngine;
using WaveProject.UserInput;
using WaveProject.Utility;

namespace WaveProject.Interaction
{
	internal class InfiniteRotateInteractable : DirectionInteractable
	{
		public override void Init()
		{
			base.Init();
			TotalDeltaDistance = GetRotation();
		}

		public virtual void SetDefaultRotation(float rotationInDegree)
		{
			Transform.localRotation = CreateLocalRotation(rotationInDegree);
			TotalDeltaDistance = GetRotation();
		}

		protected override void UpdateDeltaDistance(Vector2 delta, bool fineAdjustment)
		{
			TotalDeltaDistance = Mathf.Repeat(TotalDeltaDistance + GetScaledAxisDelta(delta, fineAdjustment), 360f);
		}

		public float GetRotation()
		{
			float signedAngle = Utils.GetSignedAngleAroundAxis(Transform.localRotation, ExitAxis);
			float normalized = Mathf.Repeat(signedAngle, 360f);
			if (normalized >= 360f - 1e-4f || normalized < 0f)
			{
				normalized = 0f;
			}

			return normalized;
		}

		public override void CustomUpdate(Vector2 delta)
		{
			UpdateDeltaDistance(delta);
			Transform.localRotation = CreateLocalRotation(TotalDeltaDistance);
			if (Input.GetMouseButtonUp(0))
			{
				FinishChanging();
			}
		}

		private Quaternion CreateLocalRotation(float angleInDegree)
		{
			if (ExitAxis.sqrMagnitude < 1e-12f)
			{
				return Quaternion.identity;
			}

			return Quaternion.AngleAxis(angleInDegree, ExitAxis.normalized);
		}
	}
}
