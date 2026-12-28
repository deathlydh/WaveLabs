using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Animations;

namespace WaveProject
{
	[Token(Token = "0x200000D")]
	public abstract class ConnectableObject : MonoBehaviour
	{
		[Token(Token = "0x4000050")]
		[FieldOffset(Offset = "0x10")]
		public Collider connectorPoint;

		[Token(Token = "0x4000051")]
		[FieldOffset(Offset = "0x14")]
		public ParentConstraint parentConstraint;

		[Token(Token = "0x4000052")]
		[FieldOffset(Offset = "0x18")]
		public bool connected;

		[Token(Token = "0x4000053")]
		[FieldOffset(Offset = "0x19")]
		private bool canBeConnected;

		[Token(Token = "0x4000054")]
		[FieldOffset(Offset = "0x1C")]
		public ConstraintSource newConstraint;

		[Token(Token = "0x6000063")]
		[Address(RVA = "0xB05E", Offset = "0xB05E", VA = "0xB05E")]
		private void Awake()
		{
		}

		[Token(Token = "0x6000064")]
		[Address(RVA = "0xB05F", Offset = "0xB05F", VA = "0xB05F")]
		public void InvokeConnection()
		{
		}

		[Token(Token = "0x6000065")]
		[Address(RVA = "0xAFC8", Offset = "0xAFC8", VA = "0xAFC8", Slot = "4")]
		public virtual void Connect()
		{
		}

		[Token(Token = "0x6000066")]
		[Address(RVA = "0xAFC9", Offset = "0xAFC9", VA = "0xAFC9", Slot = "5")]
		public virtual void Disconnect()
		{
		}

		[Token(Token = "0x6000067")]
		[Address(RVA = "0xB060", Offset = "0xB060", VA = "0xB060")]
		private void OnTriggerEnter(Collider other)
		{
		}

		[Token(Token = "0x6000068")]
		[Address(RVA = "0xB061", Offset = "0xB061", VA = "0xB061")]
		private void OnTriggerExit(Collider other)
		{
		}

		[Token(Token = "0x6000069")]
		[Address(RVA = "0xB062", Offset = "0xB062", VA = "0xB062")]
		protected ConnectableObject()
		{
		}
	}
}
