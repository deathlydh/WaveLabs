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
		}

		public void InvokeConnection()
		{
		}

		public virtual void Connect()
		{
		}

		public virtual void Disconnect()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		protected ConnectableObject()
		{
		}
	}
}
