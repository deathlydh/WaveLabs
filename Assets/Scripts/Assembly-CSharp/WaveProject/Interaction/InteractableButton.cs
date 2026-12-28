using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	internal class InteractableButton : Interactable
	{
		public UnityEvent Clicked
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		public InteractableButton()
		{
		}
	}
}
