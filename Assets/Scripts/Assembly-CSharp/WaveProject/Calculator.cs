using UnityEngine;

namespace WaveProject
{
	public abstract class Calculator : MonoBehaviour
	{
		public abstract void Init();

		public abstract float CalculateValue(float PowerFactor, float Frequency);

		protected Calculator()
		{
		}
	}
}
