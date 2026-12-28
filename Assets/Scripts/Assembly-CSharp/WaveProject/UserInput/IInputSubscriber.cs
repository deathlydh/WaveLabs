using System;
using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.UserInput
{
	[Token(Token = "0x2000031")]
	public interface IInputSubscriber
	{
		[Token(Token = "0x4000118")]
		const string LAYER = "Interactable";

		[Token(Token = "0x17000014")]
		static LayerMask LayerMask
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0xAFF0", Offset = "0xAFF0", VA = "0xAFF0")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x14000004")]
		event Action ChangingFinished;

		[Token(Token = "0x600012E")]
		void Enable();

		[Token(Token = "0x600012F")]
		void Disable();

		[Token(Token = "0x6000130")]
		void CustomUpdate(Vector2 delta);
	}
}
