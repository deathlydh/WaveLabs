using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	public class Slider3D : MoveBetweenPointsInteractable
	{
		[field: SerializeField]
		public UnityEvent<float> OnValueChanged { get; protected set; } = new UnityEvent<float>();

		public override void Init()
		{
			base.Init();
			SetPosition(0f);
		}

		protected override void SetPosition(float time)
		{
			base.SetPosition(time);
			OnValueChanged?.Invoke(time);
		}

		public void Show()
		{
			transform.parent.gameObject.SetActive(true);
		}

		public void Hide()
		{
			transform.parent.gameObject.SetActive(false);
		}
	}
}
