using System.Runtime.CompilerServices;
using UnityEngine;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	public abstract class DirectionInteractable : Interactable
	{
		public InputAxis InputAxis
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public Vector3 ExitAxis
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		protected override void UpdateDeltaDistance(Vector2 delta)
		{
		}

		protected DirectionInteractable()
		{
		}
	}
}
