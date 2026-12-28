using System.Collections.Generic;
using UnityEngine;

public class WireController : MonoBehaviour
{
	[Tooltip("Dont remove Notes variable.")]
	[TextArea]
	public string Notes;

	[Tooltip("Dont remove Notes2 variable.")]
	[TextArea]
	public string Notes2;

	[Header("SETTINGS")]
	[Tooltip("Disabling it removes the wire physics, for use as a prop (Only change after clearing).")]
	public bool usePhysics;

	[Tooltip("Distance between segments and position selected with the mouse. Lowering it allows more precision. Increase it when you want to set the end anchor point. Dont go below than 0.01")]
	public float maxDistanceWithSelectedPos;

	[Tooltip("Separation between segments, lower it instance less segments. Dont go below than 0.01")]
	public float segmentsSeparation;

	[Tooltip("Prevents infinite segments from being instantiated in case of an error in the code.")]
	public int limitMax;

	private int limit;

	[Tooltip("A higher value improves the stability of the physics.")]
	public float segmentsRadius;

	public float currentDistanceToStartAnchor;

	[Tooltip("Sets the maximum distance from the start anchor point to the end anchor point, based on the number of segments and the separation between them.")]
	public float maxDistanceToStarAnchor;

	[Header("SPAWNED SEGMENTS")]
	public List<Transform> segments;

	[HideInInspector]
	[Tooltip("You can delete these references when you are no longer modifying the wire.")]
	public List<int> undoSegments;

	private int undoCount;

	[Header("REFERENCES")]
	public TubeRenderer ropeMesh;

	public Transform starAnchorTemp;

	public Transform firstSegment;

	public Transform endAnchorTemp;

	public Transform plugTemp;

	[Header("PREFABS")]
	public Transform startAnchorPoint;

	public Transform segment;

	public Transform segmentNoPhysics;

	public Transform endAnchorPoint;

	public Transform plugObjt;

	[Header("MOUSE POSS")]
	public Vector3 selectPosition;

	public Transform mousePossHelper;

	private void Update()
	{
	}

	public void DistanceBetweenStartAndEnd()
	{
	}

	public void RenderWireMesh()
	{
	}

	public WireController()
	{
	}
}
