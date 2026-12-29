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
		OnWirePlugged?.Invoke();
	}

	private void OnTriggerEnter(Collider other)
	{
		Debug.Log(other.name);
		if (endAnchor != null && other.gameObject == endAnchor.gameObject)
		{
			isConected = true;
			if (endAnchorRB != null)
			{
				endAnchorRB.isKinematic = true;
			}
			if (plugPosition != null)
			{
				endAnchor.transform.position = plugPosition.position;
			}
			endAnchor.transform.rotation = transform.rotation;
			OnPlugged();
		}
	}

	private void Update()
	{
		if (isConected)
		{
			if (endAnchorRB != null)
			{
				endAnchorRB.isKinematic = true;
			}
			if (endAnchor != null && plugPosition != null)
			{
				endAnchor.transform.position = plugPosition.position;
				endAnchor.transform.rotation = Quaternion.Euler(
					transform.eulerAngles.x + 90f,
					transform.eulerAngles.y,
					transform.eulerAngles.z);
			}
		}
	}
}
