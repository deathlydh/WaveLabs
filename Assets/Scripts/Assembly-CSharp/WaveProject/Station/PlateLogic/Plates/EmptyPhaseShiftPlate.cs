
using WaveProject.PhysicsModels;

namespace WaveProject.Station.PlateLogic.Plates
{
	internal class EmptyPhaseShiftPlate : PhaseShiftPlate
	{
		public EmptyPhaseShiftPlate(float plateLength, float plateThickness)
			: base(plateLength, plateThickness)
		{
		}

		public override double GetReceiverSignalLevel(float angleInRadians, double variantWavelength)
		{
			return Lab3Math.ComputeEmptySignalLevel(angleInRadians);
		}
	}
}
