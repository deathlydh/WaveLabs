using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject
{
	[Token(Token = "0x2000015")]
	public class XR_InsertableController : ConnectableObject
	{
		[Token(Token = "0x400008D")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private bool loopInsert;

		[Token(Token = "0x400008E")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private CarriageStation station;

		[Token(Token = "0x6000094")]
		[Address(RVA = "0xB080", Offset = "0xB080", VA = "0xB080", Slot = "4")]
		public override void Connect()
		{
		}

		[Token(Token = "0x6000095")]
		[Address(RVA = "0xB081", Offset = "0xB081", VA = "0xB081", Slot = "5")]
		public override void Disconnect()
		{
		}

		[Token(Token = "0x6000096")]
		[Address(RVA = "0xB082", Offset = "0xB082", VA = "0xB082")]
		public XR_InsertableController()
		{
		}
	}
}
