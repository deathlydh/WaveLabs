using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject
{
	[Token(Token = "0x200000F")]
	public abstract class Calculator : MonoBehaviour
	{
		[Token(Token = "0x600006B")]
		public abstract void Init();

		[Token(Token = "0x600006C")]
		public abstract float CalculateValue(float PowerFactor, float Frequency);

		[Token(Token = "0x600006D")]
		[Address(RVA = "0xB064", Offset = "0xB064", VA = "0xB064")]
		protected Calculator()
		{
		}
	}
}
