using UnityEngine;
using UnityEngine.Animations;

namespace WaveProject
{
	public abstract class ConnectableObject : MonoBehaviour
	{
		public Collider connectorPoint;

		public ParentConstraint parentConstraint;

		public bool connected;

		private bool canBeConnected;

		public ConstraintSource newConstraint;

		private void Awake()
		{
			connected = false;
			canBeConnected = false;
			connectorPoint = null;
			parentConstraint = GetComponent<ParentConstraint>();
		}

		public void InvokeConnection()
		{
			if (connected)
			{
				Disconnect();
			}
			else if (canBeConnected)
			{
				Connect();
			}
		}

		public virtual void Connect()
		{
			if (connectorPoint == null || parentConstraint == null)
			{
				return;
			}

			newConstraint.sourceTransform = connectorPoint.gameObject.transform;
			parentConstraint.AddSource(newConstraint);
		}

		public virtual void Disconnect()
		{
			if (parentConstraint == null)
			{
				return;
			}

			parentConstraint.RemoveSource(0);
		}

		private void OnTriggerEnter(Collider other)
		{
			if (other.includeLayers == LayerMask.GetMask("Connectable") && other.isTrigger)
			{
				connectorPoint = other;
				canBeConnected = true;
			}
		}

		private void OnTriggerExit(Collider other)
		{
			if (other.includeLayers == LayerMask.GetMask("Connectable") && other.isTrigger)
			{
				connectorPoint = null;
				canBeConnected = false;
			}
		}
	}
}
