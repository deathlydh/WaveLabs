using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	internal class Toggle : Interactable
	{
		[SerializeField]
		private UnityEvent<bool> _toggled;

		protected bool TurnOn;

		public override bool OneClickInteracting => true;

		public UnityEvent<bool> Toggled => _toggled;

		public virtual void SetDefaultToggledState(bool value)
		{
			TurnOn = value;
		}

		public override void CustomUpdate(Vector2 delta)
		{
			TurnOn = !TurnOn;
			_toggled?.Invoke(TurnOn);
			FinishChanging();
		}
	}
}
