using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI.ExtendedButton
{
	[RequireComponent(typeof(ExtendedButtonData))]
	public class ExtendedButton : Button
	{
		private ExtendedButtonData _data;

		protected override void Awake()
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		public ExtendedButton()
		{
		}
	}
}
