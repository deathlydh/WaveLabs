using UnityEngine;

namespace WaveProject
{
	public class XR_InsertableController : ConnectableObject
	{
		[SerializeField]
		private bool loopInsert;

		[SerializeField]
		private CarriageStation station;

		public override void Connect()
		{
		}

		public override void Disconnect()
		{
		}

		public XR_InsertableController()
		{
		}
	}
}
