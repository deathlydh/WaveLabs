using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	internal class Toggle : Interactable
	{
		[SerializeField]
		private UnityEvent<bool> _toggled;

		protected bool TurnOn;

		public override bool OneClickInteracting
		{
			get
			{
				return default;
			}
		}

		public UnityEvent<bool> Toggled
		{
			get
			{
				return null;
			}
		}

		public virtual void SetDefaultToggledState(bool value)
		{
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		public Toggle()
		{
		}
	}
}
