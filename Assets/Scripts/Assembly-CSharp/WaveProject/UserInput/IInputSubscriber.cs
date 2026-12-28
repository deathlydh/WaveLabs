using System;
using UnityEngine;

namespace WaveProject.UserInput
{
	public interface IInputSubscriber
	{
		const string LAYER = "Interactable";

		static LayerMask LayerMask
		{
			get
			{
				return default;
			}
		}

		event Action ChangingFinished;

		void Enable();

		void Disable();

		void CustomUpdate(Vector2 delta);
	}
}
