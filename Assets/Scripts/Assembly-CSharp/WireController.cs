using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000009")]
public class WireController : MonoBehaviour
{
	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0x10")]
	[Tooltip("Dont remove Notes variable.")]
	[TextArea]
	public string Notes;

	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0x14")]
	[Tooltip("Dont remove Notes2 variable.")]
	[TextArea]
	public string Notes2;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x18")]
	[Header("SETTINGS")]
	[Tooltip("Disabling it removes the wire physics, for use as a prop (Only change after clearing).")]
	public bool usePhysics;

	[Token(Token = "0x4000029")]
	[FieldOffset(Offset = "0x1C")]
	[Tooltip("Distance between segments and position selected with the mouse. Lowering it allows more precision. Increase it when you want to set the end anchor point. Dont go below than 0.01")]
	public float maxDistanceWithSelectedPos;

	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("Separation between segments, lower it instance less segments. Dont go below than 0.01")]
	public float segmentsSeparation;

	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x24")]
	[Tooltip("Prevents infinite segments from being instantiated in case of an error in the code.")]
	public int limitMax;

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x28")]
	private int limit;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x2C")]
	[Tooltip("A higher value improves the stability of the physics.")]
	public float segmentsRadius;

	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x30")]
	public float currentDistanceToStartAnchor;

	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x34")]
	[Tooltip("Sets the maximum distance from the start anchor point to the end anchor point, based on the number of segments and the separation between them.")]
	public float maxDistanceToStarAnchor;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x38")]
	[Header("SPAWNED SEGMENTS")]
	public List<Transform> segments;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x3C")]
	[HideInInspector]
	[Tooltip("You can delete these references when you are no longer modifying the wire.")]
	public List<int> undoSegments;

	[Token(Token = "0x4000032")]
	[FieldOffset(Offset = "0x40")]
	private int undoCount;

	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x44")]
	[Header("REFERENCES")]
	public TubeRenderer ropeMesh;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x48")]
	public Transform starAnchorTemp;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x4C")]
	public Transform firstSegment;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x50")]
	public Transform endAnchorTemp;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x54")]
	public Transform plugTemp;

	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x58")]
	[Header("PREFABS")]
	public Transform startAnchorPoint;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x5C")]
	public Transform segment;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x60")]
	public Transform segmentNoPhysics;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x64")]
	public Transform endAnchorPoint;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x68")]
	public Transform plugObjt;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x6C")]
	[Header("MOUSE POSS")]
	public Vector3 selectPosition;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x78")]
	public Transform mousePossHelper;

	[Token(Token = "0x600005A")]
	[Address(RVA = "0xB057", Offset = "0xB057", VA = "0xB057")]
	private void Update()
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0xAF9D", Offset = "0xAF9D", VA = "0xAF9D")]
	public void DistanceBetweenStartAndEnd()
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0xAF9C", Offset = "0xAF9C", VA = "0xAF9C")]
	public void RenderWireMesh()
	{
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0xB058", Offset = "0xB058", VA = "0xB058")]
	public WireController()
	{
	}
}
