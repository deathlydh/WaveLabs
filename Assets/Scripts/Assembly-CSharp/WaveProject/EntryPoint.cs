using UnityEngine;
using WaveProject.Station;
using WaveProject.Station.PlateLogic;
using WaveProject.UserInput;

namespace WaveProject
{
	public class EntryPoint : MonoBehaviour
	{
		[SerializeField]
		private CameraDirectionSetter _directionSetter;

		[SerializeField]
		private FovChanger _fovChanger;

		[SerializeField]
		private CameraMover _cameraMover;

		[SerializeField]
		private Generator _generator;

		[SerializeField]
		private Receiver _receiver;

		[SerializeField]
		private ReceivingAntenna _receivingAntenna;

		[SerializeField]
		private PlateGenerator _plateGenerator;

		[SerializeField]
		private CarriageStation _carriageStation;

		[SerializeField]
		private InsertableWaveguidesController _insertableWaveguidesController;

		[SerializeField]
		private RotatableStation _rotatableStation;

		[SerializeField]
		private PowerUnit _powerUnit;

		private bool useExtraHandles;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public EntryPoint()
		{
		}
	}
}
