using System.Collections.Generic;
using UnityEngine;

public class WireController : MonoBehaviour
{
	[Tooltip("Dont remove Notes variable.")]
	[TextArea]
	public string Notes = "With the WireBuilder object selected use right click to select position. Have active Gizmos.";

	[Tooltip("Dont remove Notes2 variable.")]
	[TextArea]
	public string Notes2 = "Wire render settings in TubeRender.cs on WireRender object.";

	[Header("SETTINGS")]
	[Tooltip("Disabling it removes the wire physics, for use as a prop (Only change after clearing).")]
	public bool usePhysics = true;

	[Tooltip("Distance between segments and position selected with the mouse. Lowering it allows more precision. Increase it when you want to set the end anchor point. Dont go below than 0.01")]
	public float maxDistanceWithSelectedPos = 0.2f;

	[Tooltip("Separation between segments, lower it instance less segments. Dont go below than 0.01")]
	public float segmentsSeparation = 0.2f;

	[Tooltip("Prevents infinite segments from being instantiated in case of an error in the code.")]
	public int limitMax = 200;

#pragma warning disable CS0169
	private int limit;
#pragma warning restore CS0169

	[Tooltip("A higher value improves the stability of the physics.")]
	public float segmentsRadius = 1.5f;

	public float currentDistanceToStartAnchor;

	[Tooltip("Sets the maximum distance from the start anchor point to the end anchor point, based on the number of segments and the separation between them.")]
	public float maxDistanceToStarAnchor;

	[Header("SPAWNED SEGMENTS")]
	public List<Transform> segments;

	[HideInInspector]
	[Tooltip("You can delete these references when you are no longer modifying the wire.")]
	public List<int> undoSegments;

#pragma warning disable CS0169
	private int undoCount;
#pragma warning restore CS0169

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
		if (usePhysics)
		{
			RenderWireMesh();
			DistanceBetweenStartAndEnd();
		}
	}

	public void DistanceBetweenStartAndEnd()
	{
		if (endAnchorTemp == null || starAnchorTemp == null)
		{
			return;
		}

		currentDistanceToStartAnchor = Vector3.Distance(endAnchorTemp.position, starAnchorTemp.position);
	}

	public void RenderWireMesh()
	{
		if (segments == null || ropeMesh == null)
		{
			return;
		}

		List<Vector3> positions = new List<Vector3>();
		foreach (Transform segmentTransform in segments)
		{
			if (segmentTransform != null)
			{
				positions.Add(segmentTransform.localPosition);
			}
		}

		ropeMesh.SetPositions(positions.ToArray());
	}
}
