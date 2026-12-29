using UnityEngine;
using WaveProject.Configs;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	public abstract class DirectionInteractable : Interactable
	{
		public const float DefaultFineAdjustmentMultiplier = 0.12f;

		protected float FineAdjustmentMultiplier = DefaultFineAdjustmentMultiplier;

		[field: SerializeField]
		public InputAxis InputAxis { get; private set; }

		[field: SerializeField]
		public Vector3 ExitAxis { get; private set; } = Vector3.right;

		public override void Init()
		{
			base.Init();
			FineAdjustmentMultiplier = InteractionSettings.Data != null
				? Mathf.Clamp(InteractionSettings.Data.FineAdjustmentMultiplier, 0.01f, 1f)
				: DefaultFineAdjustmentMultiplier;
		}

		protected virtual bool IsFineAdjustmentHeld =>
			Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

		public virtual float GetPrecisionScale(bool fineAdjustment)
		{
			return fineAdjustment ? FineAdjustmentMultiplier : 1f;
		}

		protected float GetScaledAxisDelta(Vector2 delta, bool fineAdjustment)
		{
			float rawDelta = InputAxis == InputAxis.Horizontal ? delta.x : delta.y;
			return rawDelta * GetPrecisionScale(fineAdjustment);
		}

		protected override void UpdateDeltaDistance(Vector2 delta)
		{
			UpdateDeltaDistance(delta, IsFineAdjustmentHeld);
		}

		protected virtual void UpdateDeltaDistance(Vector2 delta, bool fineAdjustment)
		{
			TotalDeltaDistance += GetScaledAxisDelta(delta, fineAdjustment);
			TotalDeltaDistance = Mathf.Clamp(TotalDeltaDistance, 0f, MaxTotalDeltaDistance);
		}
	}
}
