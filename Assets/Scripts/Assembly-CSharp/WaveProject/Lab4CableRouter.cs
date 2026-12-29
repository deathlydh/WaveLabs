using System.Collections.Generic;
using UnityEngine;

namespace WaveProject
{
	/// <summary>
	/// Dynamically routes Lab 4 RF and solenoid cables (GeneratorWire, ReceiverWire, ElGenWire)
	/// along the rear corridor behind PowerUnit and TableMiddle so cables remain cleanly attached
	/// to both waveguide sections across forward/reversed swaps and 0..360 deg horn rotation,
	/// never crossing in front of the PowerUnit display or ammeter (P6, P7).
	/// </summary>
	[ExecuteAlways]
	public class Lab4CableRouter : MonoBehaviour
	{
		[Header("Tube Renderers")]
		[SerializeField]
		private TubeRenderer _generatorTube;

		[SerializeField]
		private TubeRenderer _receiverTube;

		[SerializeField]
		private TubeRenderer _coilTube;

		[Header("Fixed Instrument Ports")]
		[SerializeField]
		private Transform _generatorPort;

		[SerializeField]
		private Transform _receiverPort;

		[SerializeField]
		private Transform _powerUnitCoilPort;

		[SerializeField]
		private Transform _ferriteCoilPort;

		[Header("Moving Waveguide Section Connectors")]
		[SerializeField]
		private Transform _generatorSectionConnector;

		[SerializeField]
		private Transform _receiverSectionConnector;

		[Header("Bench Routing Coordinates (World Space)")]
		[SerializeField]
		private float _deskSurfaceY = 1.498f;

		[SerializeField]
		private float _shelfSurfaceY = 2.578f;

		[SerializeField]
		private float _genRearChannelX = -10.64f;

		[SerializeField]
		private float _recRearChannelX = -10.72f;

		[SerializeField]
		private float _leftDropZ = -1.68f;

		[SerializeField]
		private float _rightDropZ = 2.24f;

		[SerializeField]
		private float _powerUnitCenterZ = 0.20f;

		[SerializeField]
		private float _leftOuterClearZ = -2.02f;

		[SerializeField]
		private float _rightOuterClearZ = 2.30f;

		[SerializeField]
		[Range(2, 16)]
		private int _samplesPerSegment = 8;

		private readonly List<Vector3> _controlPoints = new List<Vector3>(16);
		private readonly List<Vector3> _sampledPoints = new List<Vector3>(128);

		public TubeRenderer GeneratorTube => _generatorTube;
		public TubeRenderer ReceiverTube => _receiverTube;
		public TubeRenderer CoilTube => _coilTube;

		private void OnEnable()
		{
			if (Application.isPlaying)
			{
				UpdateAllCables();
			}
		}

		private void LateUpdate()
		{
			if (Application.isPlaying)
			{
				UpdateAllCables();
			}
		}

		public void UpdateAllCables()
		{
			UpdateRfCable(_generatorTube, _generatorPort, _generatorSectionConnector, isGenerator: true);
			UpdateRfCable(_receiverTube, _receiverPort, _receiverSectionConnector, isGenerator: false);
			UpdateCoilCable();
		}

		private void UpdateRfCable(TubeRenderer tube, Transform startPort, Transform endConnector, bool isGenerator)
		{
			if (tube == null || startPort == null || endConnector == null)
			{
				return;
			}

			_controlPoints.Clear();

			Vector3 startPos = startPort.position;
			Vector3 endPos = endConnector.position;
			Vector3 endOut = endConnector.forward.sqrMagnitude > 1e-6f ? endConnector.forward.normalized : Vector3.down;

			float rearX = isGenerator ? _genRearChannelX : _recRearChannelX;
			float dropZ = isGenerator ? _leftDropZ : _rightDropZ;

			// 1. Instrument front port -> cleanly across upper shelf -> down behind TableTop to rear desk channel
			_controlPoints.Add(startPos);
			if (isGenerator)
			{
				// Generator RF jack (-10.427, 2.685, -0.830) -> left along TableTop -> drop behind left leg
				_controlPoints.Add(new Vector3(startPos.x + 0.06f, startPos.y - 0.065f, startPos.z - 0.07f));
				_controlPoints.Add(new Vector3(-10.46f, _shelfSurfaceY, -1.30f));
				_controlPoints.Add(new Vector3(rearX + 0.02f, _shelfSurfaceY, dropZ + 0.05f));
				_controlPoints.Add(new Vector3(rearX, 1.98f, dropZ));
				_controlPoints.Add(new Vector3(rearX, _deskSurfaceY, dropZ));
			}
			else
			{
				// Receiver RF jack (-10.727, 2.699, +0.884) -> right along TableTop -> drop behind right edge
				_controlPoints.Add(new Vector3(startPos.x + 0.08f, startPos.y - 0.075f, startPos.z + 0.08f));
				_controlPoints.Add(new Vector3(-10.56f, _shelfSurfaceY, 1.56f));
				_controlPoints.Add(new Vector3(rearX + 0.04f, _shelfSurfaceY, dropZ - 0.06f));
				_controlPoints.Add(new Vector3(rearX, 1.98f, dropZ));
				_controlPoints.Add(new Vector3(rearX, _deskSurfaceY, dropZ));
			}

			// 2. Determine whether the moving section is near left horn, right horn, or mid-transit behind PowerUnit
			bool isMidTransit = endPos.z > -1.35f && endPos.z < 1.55f;

			if (isMidTransit)
			{
				// Keep the cable strictly in the rear channel (X <= -10.50) behind PowerUnit throughout swap animation
				float targetRearZ = Mathf.Clamp(endPos.z, _leftDropZ, _rightDropZ);
				AppendRearDeskRun(rearX, dropZ, targetRearZ);

				// Rise straight up behind PowerUnit toward the transiting section
				float riseX = Mathf.Min(rearX + 0.14f, endPos.x - 0.12f);
				_controlPoints.Add(new Vector3(riseX, Mathf.Max(_deskSurfaceY + 0.35f, endPos.y - 0.35f), targetRearZ));
				_controlPoints.Add(endPos + endOut * 0.07f);
				_controlPoints.Add(endPos);
			}
			else
			{
				bool onLeft = endPos.z < _powerUnitCenterZ;
				float targetSideZ = onLeft
					? Mathf.Min(endPos.z - 0.06f, _leftOuterClearZ)
					: Mathf.Max(endPos.z + 0.06f, _rightOuterClearZ);

				// Run along rear desk channel strictly behind PowerUnit & TableMiddle
				AppendRearDeskRun(rearX, dropZ, targetSideZ);

				// Curve forward around the outer side of the bench to approach the waveguide section connector
				_controlPoints.Add(new Vector3(-10.16f, _deskSurfaceY, targetSideZ));
				_controlPoints.Add(new Vector3(-9.82f, _deskSurfaceY + 0.02f, targetSideZ));

				Vector3 plugOut = endPos + endOut * 0.055f;

				// Smooth rising shoulder above the desk so Catmull-Rom never kinks or dips into TableBig
				float loopX = Mathf.Min(plugOut.x - 0.16f, -9.62f);
				float loopY = Mathf.Clamp(plugOut.y - 0.18f, _deskSurfaceY + 0.22f, 2.55f);
				Vector3 deskRisePt = new Vector3(
					Mathf.Lerp(-9.82f, loopX, 0.5f),
					Mathf.Lerp(_deskSurfaceY + 0.04f, loopY, 0.42f),
					targetSideZ);
				_controlPoints.Add(deskRisePt);

				Vector3 loopPt = new Vector3(loopX, loopY, targetSideZ);
				_controlPoints.Add(loopPt);

				// Extra outer-end bend when the connector swings toward the camera (+X side of horn)
				if (plugOut.x > -9.32f)
				{
					Vector3 frontWrap = new Vector3(
						Mathf.Lerp(loopPt.x, plugOut.x, 0.55f),
						Mathf.Lerp(loopPt.y, plugOut.y, 0.65f),
						onLeft ? Mathf.Min(plugOut.z - 0.10f, targetSideZ + 0.03f) : Mathf.Max(plugOut.z + 0.10f, targetSideZ - 0.03f));
					_controlPoints.Add(frontWrap);
				}

				_controlPoints.Add(plugOut);
				_controlPoints.Add(endPos);
			}

			SampleCatmullRom(_controlPoints, _samplesPerSegment, _sampledPoints);
			ClampAboveDeskSurface(_sampledPoints, _deskSurfaceY);
			ApplyPositionsToTube(tube, _sampledPoints);
		}

		private void AppendRearDeskRun(float rearX, float fromZ, float toZ)
		{
			float dist = Mathf.Abs(toZ - fromZ);
			if (dist < 0.08f)
			{
				return;
			}

			int steps = Mathf.Clamp(Mathf.CeilToInt(dist / 0.85f), 1, 5);
			for (int i = 1; i <= steps; i++)
			{
				float t = i / (float)steps;
				float z = Mathf.Lerp(fromZ, toZ, t);
				_controlPoints.Add(new Vector3(rearX, _deskSurfaceY, z));
			}
		}

		private void UpdateCoilCable()
		{
			if (_coilTube == null || _powerUnitCoilPort == null || _ferriteCoilPort == null)
			{
				return;
			}

			_controlPoints.Clear();
			Vector3 p0 = _powerUnitCoilPort.position;
			Vector3 pEnd = _ferriteCoilPort.position;

			// Route strictly from back-right side of PowerUnit -> behind TableMiddle -> back of right ferrite solenoid
			_controlPoints.Add(p0);
			_controlPoints.Add(new Vector3(p0.x - 0.03f, p0.y - 0.05f, p0.z + 0.14f));
			_controlPoints.Add(new Vector3(Mathf.Lerp(p0.x, pEnd.x, 0.25f) - 0.06f, _deskSurfaceY + 0.14f, Mathf.Lerp(p0.z, pEnd.z, 0.42f)));
			_controlPoints.Add(new Vector3(Mathf.Lerp(p0.x, pEnd.x, 0.62f) - 0.05f, _deskSurfaceY + 0.18f, Mathf.Lerp(p0.z, pEnd.z, 0.72f)));
			_controlPoints.Add(new Vector3(pEnd.x - 0.12f, pEnd.y - 0.22f, pEnd.z - 0.06f));
			_controlPoints.Add(pEnd);

			SampleCatmullRom(_controlPoints, _samplesPerSegment, _sampledPoints);
			ClampAboveDeskSurface(_sampledPoints, _deskSurfaceY);
			ApplyPositionsToTube(_coilTube, _sampledPoints);
		}

		private static void ClampAboveDeskSurface(List<Vector3> worldPoints, float minY)
		{
			for (int i = 0; i < worldPoints.Count; i++)
			{
				Vector3 p = worldPoints[i];
				if (p.y < minY)
				{
					p.y = minY;
					worldPoints[i] = p;
				}
			}
		}

		private static void ApplyPositionsToTube(TubeRenderer tube, List<Vector3> worldPoints)
		{
			int count = worldPoints.Count;
			if (count < 2)
			{
				return;
			}

			Vector3[] output = new Vector3[count];
			if (tube.UseWorldSpace)
			{
				for (int i = 0; i < count; i++)
				{
					output[i] = worldPoints[i];
				}
			}
			else
			{
				Transform t = tube.transform;
				for (int i = 0; i < count; i++)
				{
					output[i] = t.InverseTransformPoint(worldPoints[i]);
				}
			}

			tube.SetPositions(output);
		}

		private static void SampleCatmullRom(List<Vector3> pts, int samplesPerSeg, List<Vector3> result)
		{
			result.Clear();
			int n = pts.Count;
			if (n == 0)
			{
				return;
			}

			if (n == 1)
			{
				result.Add(pts[0]);
				return;
			}

			for (int i = 0; i < n - 1; i++)
			{
				Vector3 p0 = i > 0 ? pts[i - 1] : pts[0] + (pts[0] - pts[1]);
				Vector3 p1 = pts[i];
				Vector3 p2 = pts[i + 1];
				Vector3 p3 = i + 2 < n ? pts[i + 2] : pts[n - 1] + (pts[n - 1] - pts[n - 2]);

				for (int s = 0; s < samplesPerSeg; s++)
				{
					float t = s / (float)samplesPerSeg;
					result.Add(EvalCatmullRom(p0, p1, p2, p3, t));
				}
			}

			result.Add(pts[n - 1]);
		}

		private static Vector3 EvalCatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
		{
			float t2 = t * t;
			float t3 = t2 * t;
			return 0.5f * (
				(2f * p1) +
				(-p0 + p2) * t +
				(2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
				(-p0 + 3f * p1 - 3f * p2 + p3) * t3);
		}
	}
}
