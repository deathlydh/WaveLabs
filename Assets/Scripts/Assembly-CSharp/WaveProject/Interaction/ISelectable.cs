using Il2CppDummyDll;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000063")]
	public interface ISelectable
	{
		[Token(Token = "0x600028A")]
		void Select();

		[Token(Token = "0x600028B")]
		void Deselect();
	}
}
