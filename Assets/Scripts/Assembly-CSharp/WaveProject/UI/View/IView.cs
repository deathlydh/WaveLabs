using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace WaveProject.UI.View
{
	[Token(Token = "0x2000047")]
	internal interface IView
	{
		[Token(Token = "0x60001BB")]
		void Close([Optional] Action callback);

		[Token(Token = "0x60001BC")]
		void Open([Optional] Action callback);

		[Token(Token = "0x60001BD")]
		void Init();
	}
}
