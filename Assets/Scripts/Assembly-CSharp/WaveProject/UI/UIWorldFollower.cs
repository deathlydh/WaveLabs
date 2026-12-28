using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.UI
{
	[Token(Token = "0x2000044")]
	public class UIWorldFollower : MonoBehaviour
	{
		[Token(Token = "0x4000176")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Transform _followPoint;

		[Token(Token = "0x4000177")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Vector3 _offset;

		[Token(Token = "0x4000178")]
		[FieldOffset(Offset = "0x20")]
		private Camera _camera;

		[Token(Token = "0x60001B3")]
		[Address(RVA = "0xB14D", Offset = "0xB14D", VA = "0xB14D")]
		public void Start()
		{
		}

		[Token(Token = "0x60001B4")]
		[Address(RVA = "0xB14E", Offset = "0xB14E", VA = "0xB14E")]
		private void Update()
		{
		}

		[Token(Token = "0x60001B5")]
		[Address(RVA = "0xB14F", Offset = "0xB14F", VA = "0xB14F")]
		public UIWorldFollower()
		{
		}
	}
}
