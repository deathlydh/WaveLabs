using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	[Token(Token = "0x2000029")]
	public class VR_Switch : MonoBehaviour
	{
		[Token(Token = "0x40000FD")]
		[FieldOffset(Offset = "0x10")]
		private Toggle toggle;

		[Token(Token = "0x60000FA")]
		[Address(RVA = "0xB0D1", Offset = "0xB0D1", VA = "0xB0D1")]
		private void Awake()
		{
		}

		[Token(Token = "0x60000FB")]
		[Address(RVA = "0xB007", Offset = "0xB007", VA = "0xB007")]
		public void SwitchToMainMenu()
		{
		}

		[Token(Token = "0x60000FC")]
		[Address(RVA = "0xB0D2", Offset = "0xB0D2", VA = "0xB0D2")]
		public void SwitchMode()
		{
		}

		[Token(Token = "0x60000FD")]
		[Address(RVA = "0xB0D3", Offset = "0xB0D3", VA = "0xB0D3")]
		public VR_Switch()
		{
		}
	}
}
