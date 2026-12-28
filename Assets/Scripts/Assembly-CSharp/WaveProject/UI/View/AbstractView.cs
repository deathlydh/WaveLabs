using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.UI.View
{
	[Token(Token = "0x2000045")]
	public abstract class AbstractView : MonoBehaviour, IView
	{
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0xB01B", Offset = "0xB01B", VA = "0xB01B", Slot = "4")]
		public void Close([Optional] Action callback)
		{
		}

		[Token(Token = "0x60001B7")]
		[Address(RVA = "0xB019", Offset = "0xB019", VA = "0xB019", Slot = "5")]
		public void Open([Optional] Action callback)
		{
		}

		[Token(Token = "0x60001B8")]
		[Address(RVA = "0xB150", Offset = "0xB150", VA = "0xB150", Slot = "7")]
		public virtual void Init()
		{
		}

		[Token(Token = "0x60001B9")]
		[Address(RVA = "0xB151", Offset = "0xB151", VA = "0xB151")]
		protected AbstractView()
		{
		}
	}
}
