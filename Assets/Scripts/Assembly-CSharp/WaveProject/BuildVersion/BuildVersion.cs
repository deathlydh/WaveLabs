using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace WaveProject.BuildVersion
{
	[Token(Token = "0x200006F")]
	public class BuildVersion : MonoBehaviour
	{
		[Token(Token = "0x400023A")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private TMP_Text _text;

		[Token(Token = "0x60002DB")]
		[Address(RVA = "0xB223", Offset = "0xB223", VA = "0xB223")]
		private void OnValidate()
		{
		}

		[Token(Token = "0x60002DC")]
		[Address(RVA = "0xB224", Offset = "0xB224", VA = "0xB224")]
		private void Awake()
		{
		}

		[Token(Token = "0x60002DD")]
		[Address(RVA = "0xB225", Offset = "0xB225", VA = "0xB225")]
		public BuildVersion()
		{
		}
	}
}
