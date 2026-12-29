using UnityEngine;

namespace WaveProject.Interaction
{
	internal class Switcher : Toggle
	{
		private Vector3 _defaultScale;

		public override void SetDefaultToggledState(bool value)
		{
			base.SetDefaultToggledState(value);
			_defaultScale = transform.localScale;
		}

		public override void CustomUpdate(Vector2 delta)
		{
			TurnOn = !TurnOn;
			transform.localScale = new Vector3(_defaultScale.x, TurnOn ? -_defaultScale.y : _defaultScale.y, _defaultScale.z);
			Toggled?.Invoke(TurnOn);
			FinishChanging();
		}
	}
}
