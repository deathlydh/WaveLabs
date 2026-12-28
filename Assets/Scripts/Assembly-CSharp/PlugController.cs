using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000007")]
public class PlugController : MonoBehaviour
{
	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x10")]
	public bool isConected;

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x14")]
	public UnityEvent OnWirePlugged;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x18")]
	public Transform plugPosition;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x1C")]
	[HideInInspector]
	public Transform endAnchor;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public Rigidbody endAnchorRB;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x24")]
	[HideInInspector]
	public WireController wireController;

	[Token(Token = "0x6000049")]
	[Address(RVA = "0xAF94", Offset = "0xAF94", VA = "0xAF94")]
	public void OnPlugged()
	{
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0xB04B", Offset = "0xB04B", VA = "0xB04B")]
	private void OnTriggerEnter(Collider other)
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0xB04C", Offset = "0xB04C", VA = "0xB04C")]
	private void Update()
	{
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0xB04D", Offset = "0xB04D", VA = "0xB04D")]
	public PlugController()
	{
	}
}
