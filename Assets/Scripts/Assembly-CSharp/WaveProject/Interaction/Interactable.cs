using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	[RequireComponent(typeof(Outline), typeof(Collider))]
	public abstract class Interactable : MonoBehaviour, IInputSubscriber, ISelectable
	{
		protected float Sensitivity;

		protected float TotalDeltaDistance;

		[CompilerGenerated]
		private Action m_ChangingFinished;

		public Outline Outline
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		protected float MaxTotalDeltaDistance
		{
			get
			{
				return default;
			}
		}

		public Transform Transform
		{
			get
			{
				return null;
			}
		}

		public virtual bool OneClickInteracting
		{
			get
			{
				return default;
			}
		}

		public event Action ChangingFinished
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected void OnValidate()
		{
		}

		public virtual void Init()
		{
		}

		private void LoadData()
		{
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
		}

		public virtual void Deselect()
		{
		}

		protected virtual void UpdateDeltaDistance(Vector2 delta)
		{
		}

		protected void FinishChanging()
		{
		}

		protected Interactable()
		{
		}
	}
}
