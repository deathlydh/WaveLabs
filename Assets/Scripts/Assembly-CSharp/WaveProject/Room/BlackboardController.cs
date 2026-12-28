using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.UserInput;

namespace WaveProject.Room
{
	[Token(Token = "0x200005D")]
	public class BlackboardController : MonoBehaviour
	{
		[Token(Token = "0x40001FE")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private TMP_InputField _boardText;

		[Token(Token = "0x40001FF")]
		[FieldOffset(Offset = "0x14")]
		private InputController _inputController;

		[Token(Token = "0x6000258")]
		[Address(RVA = "0xB1BA", Offset = "0xB1BA", VA = "0xB1BA")]
		private void OnEnable()
		{
		}

		[Token(Token = "0x6000259")]
		[Address(RVA = "0xB1BB", Offset = "0xB1BB", VA = "0xB1BB")]
		private void OnDisable()
		{
		}

		[Token(Token = "0x600025A")]
		[Address(RVA = "0xB1BC", Offset = "0xB1BC", VA = "0xB1BC")]
		private void Start()
		{
		}

		[Token(Token = "0x600025B")]
		[Address(RVA = "0xAF53", Offset = "0xAF53", VA = "0xAF53")]
		private void LoadText()
		{
		}

		[Token(Token = "0x600025C")]
		[Address(RVA = "0xB1BD", Offset = "0xB1BD", VA = "0xB1BD")]
		private void OnTextSelected(string _)
		{
		}

		[Token(Token = "0x600025D")]
		[Address(RVA = "0xB1BE", Offset = "0xB1BE", VA = "0xB1BE")]
		private void OnTextDeselected(string _)
		{
		}

		[Token(Token = "0x600025E")]
		[Address(RVA = "0xAF54", Offset = "0xAF54", VA = "0xAF54")]
		private static string ReadString()
		{
			return null;
		}

		[Token(Token = "0x600025F")]
		[Address(RVA = "0xB1BF", Offset = "0xB1BF", VA = "0xB1BF")]
		public BlackboardController()
		{
		}
	}
}
