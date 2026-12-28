using System.Runtime.CompilerServices;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	public class Slider3D : MoveBetweenPointsInteractable
	{
		public UnityEvent<float> OnValueChanged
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

		public override void Init()
		{
		}

		protected override void SetPosition(float time)
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public Slider3D()
		{
		}
	}
}
