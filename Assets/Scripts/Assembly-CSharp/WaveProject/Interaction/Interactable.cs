using System;
using UnityEngine;
using WaveProject.Configs;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	[RequireComponent(typeof(Outline), typeof(Collider))]
	public abstract class Interactable : MonoBehaviour, IInputSubscriber, ISelectable
	{
		protected float Sensitivity;

		protected float TotalDeltaDistance;

		[field: SerializeField]
		public Outline Outline { get; private set; }

		protected float MaxTotalDeltaDistance => 1f / Sensitivity;

		public Transform Transform => transform;

		public virtual bool OneClickInteracting => false;

		public event Action ChangingFinished;

		protected void OnValidate()
		{
			Outline ??= GetComponent<Outline>();

			if (!enabled)
			{
				return;
			}

			Collider col = GetComponent<Collider>();
			if (col != null && !col.enabled)
			{
				return;
			}

			int layer = LayerMask.NameToLayer(IInputSubscriber.LAYER);
			if (gameObject.layer != layer)
			{
				gameObject.layer = layer;
			}
		}

		public virtual void Init()
		{
			LoadData();
			Deselect();
		}

		private void LoadData()
		{
			Sensitivity = InteractionSettings.Data.Sensitivity;
		}

		public virtual void Enable()
		{
		}

		public virtual void Disable()
		{
		}

		public abstract void CustomUpdate(Vector2 delta);

		public virtual void Select()
		{
			Color color = Outline.OutlineColor;
			color.a = 1f;
			Outline.OutlineColor = color;
		}

		public virtual void Deselect()
		{
			Color color = Outline.OutlineColor;
			color.a = 0.35f;
			Outline.OutlineColor = color;
		}

		protected virtual void UpdateDeltaDistance(Vector2 delta)
		{
			TotalDeltaDistance += delta.x + delta.y;
			TotalDeltaDistance = Mathf.Clamp(TotalDeltaDistance, 0f, MaxTotalDeltaDistance);
		}

		protected void FinishChanging()
		{
			ChangingFinished?.Invoke();
		}
	}
}
