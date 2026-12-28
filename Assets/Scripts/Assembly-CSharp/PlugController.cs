using UnityEngine;
using UnityEngine.Events;

public class PlugController : MonoBehaviour
{
	public bool isConected;

	public UnityEvent OnWirePlugged;

	public Transform plugPosition;

	[HideInInspector]
	public Transform endAnchor;

	[HideInInspector]
	public Rigidbody endAnchorRB;

	[HideInInspector]
	public WireController wireController;

	public void OnPlugged()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void Update()
	{
	}

	public PlugController()
	{
	}
}
