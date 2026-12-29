using System;
using NUnit.Framework;
using UnityEngine;
using WaveProject.Configs;
using WaveProject.Extensions;
using WaveProject.Services;
using WaveProject.Utility;

namespace WaveProject.Tests.EditMode
{
	[TestFixture]
	public class CoreAndUtilsTests
	{
		private class DummyServiceA : IService
		{
			public int Tag { get; }

			public DummyServiceA(int tag = 0)
			{
				Tag = tag;
			}
		}

		private class DummyServiceB : IService
		{
		}

		[Flags]
		private enum SampleFlags
		{
			None = 0,
			First = 1 << 0,
			Second = 1 << 1,
			Third = 1 << 2
		}

		[SetUp]
		public void SetUp()
		{
			ServiceManager.ClearServices();
		}

		[TearDown]
		public void TearDown()
		{
			ServiceManager.ClearServices();
		}

		#region ServiceManager

		[Test]
		public void ServiceManager_TryAddAndTryGetService_Succeeds()
		{
			var service = new DummyServiceA(42);

			bool added = ServiceManager.TryAddService(service);
			bool found = ServiceManager.TryGetService<DummyServiceA>(out var resolved);

			Assert.IsTrue(added);
			Assert.IsTrue(found);
			Assert.AreSame(service, resolved);
			Assert.AreEqual(42, resolved.Tag);
		}

		[Test]
		public void ServiceManager_TryAddDuplicateType_ReturnsFalseAndPreservesOriginal()
		{
			var first = new DummyServiceA(1);
			var duplicate = new DummyServiceA(2);

			Assert.IsTrue(ServiceManager.TryAddService(first));
			Assert.IsFalse(ServiceManager.TryAddService(duplicate));

			Assert.IsTrue(ServiceManager.TryGetService<DummyServiceA>(out var resolved));
			Assert.AreSame(first, resolved);
		}

		[Test]
		public void ServiceManager_TryAddMultipleDistinctTypes_BothRetrievable()
		{
			var serviceA = new DummyServiceA(7);
			var serviceB = new DummyServiceB();

			Assert.IsTrue(ServiceManager.TryAddService(serviceA));
			Assert.IsTrue(ServiceManager.TryAddService(serviceB));

			Assert.IsTrue(ServiceManager.TryGetService<DummyServiceA>(out var resolvedA));
			Assert.IsTrue(ServiceManager.TryGetService<DummyServiceB>(out var resolvedB));
			Assert.AreSame(serviceA, resolvedA);
			Assert.AreSame(serviceB, resolvedB);
		}

		[Test]
		public void ServiceManager_TryGetMissingService_ReturnsFalseAndDefault()
		{
			bool found = ServiceManager.TryGetService<DummyServiceA>(out var resolved);

			Assert.IsFalse(found);
			Assert.IsNull(resolved);
		}

		[Test]
		public void ServiceManager_ClearServices_RemovesAllRegisteredServices()
		{
			Assert.IsTrue(ServiceManager.TryAddService(new DummyServiceA(1)));
			Assert.IsTrue(ServiceManager.TryAddService(new DummyServiceB()));

			ServiceManager.ClearServices();

			Assert.IsFalse(ServiceManager.TryGetService<DummyServiceA>(out var resolvedA));
			Assert.IsFalse(ServiceManager.TryGetService<DummyServiceB>(out var resolvedB));
			Assert.IsNull(resolvedA);
			Assert.IsNull(resolvedB);

			// Can re-register cleanly after clearing
			var replacement = new DummyServiceA(99);
			Assert.IsTrue(ServiceManager.TryAddService(replacement));
			Assert.IsTrue(ServiceManager.TryGetService<DummyServiceA>(out var resolvedAfter));
			Assert.AreSame(replacement, resolvedAfter);
		}

		#endregion

		#region Easings

		[Test]
		public void Easings_OutCirc_BoundaryValues()
		{
			Assert.AreEqual(0f, Easings.OutCirc(0f), 1e-5f);
			Assert.AreEqual(1f, Easings.OutCirc(1f), 1e-5f);
			Assert.AreEqual(Mathf.Sqrt(0.75f), Easings.OutCirc(0.5f), 1e-5f);
		}

		[Test]
		public void Easings_OutCirc_ClampsOutOfRangeInputs()
		{
			Assert.AreEqual(0f, Easings.OutCirc(-0.01f), 1e-5f);
			Assert.AreEqual(0f, Easings.OutCirc(-100f), 1e-5f);
			Assert.AreEqual(1f, Easings.OutCirc(1.01f), 1e-5f);
			Assert.AreEqual(1f, Easings.OutCirc(100f), 1e-5f);
		}

		[Test]
		public void Easings_OutCirc_IsStrictlyMonotonicOnUnitInterval()
		{
			const int steps = 20;
			float previous = Easings.OutCirc(0f);

			for (int i = 1; i <= steps; i++)
			{
				float x = i / (float)steps;
				float current = Easings.OutCirc(x);
				Assert.Greater(current, previous, $"Expected OutCirc({x}) > OutCirc({(i - 1) / (float)steps})");
				Assert.LessOrEqual(current, 1f);
				previous = current;
			}
		}

		#endregion

		#region Utils

		[Test]
		public void Utils_Remap_LinearAndInvertedAndExtrapolated()
		{
			Assert.AreEqual(50f, Utils.Remap(5f, 0f, 10f, 0f, 100f), 1e-5f);
			Assert.AreEqual(-90f, Utils.Remap(0f, 0f, 10f, -90f, 90f), 1e-5f);
			Assert.AreEqual(90f, Utils.Remap(10f, 0f, 10f, -90f, 90f), 1e-5f);
			Assert.AreEqual(75f, Utils.Remap(2.5f, 0f, 10f, 100f, 0f), 1e-5f);
			Assert.AreEqual(150f, Utils.Remap(15f, 0f, 10f, 0f, 100f), 1e-5f);
		}

		[Test]
		public void Utils_RoundToIncrement_RoundsToNearestStep()
		{
			Assert.AreEqual(7.5f, Utils.RoundToIncrement(7.3f, 0.5f), 1e-5f);
			Assert.AreEqual(7.0f, Utils.RoundToIncrement(7.2f, 0.5f), 1e-5f);
			Assert.AreEqual(15f, Utils.RoundToIncrement(14f, 5f), 1e-5f);
			Assert.AreEqual(-3.5f, Utils.RoundToIncrement(-3.7f, 0.5f), 1e-5f);
			Assert.AreEqual(10f, Utils.RoundToIncrement(10f, 10f), 1e-5f);
		}

		[Test]
		public void Utils_GetRotationInRange_MapsAndClampsAngles()
		{
			Quaternion mid = Utils.GetRotationInRange(0.5f, 0f, 1f, -90f, 90f, Vector3.right);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, mid), 1e-3f);

			Quaternion min = Utils.GetRotationInRange(0f, 0f, 1f, -90f, 90f, Vector3.right);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(-90f, 0f, 0f), min), 1e-3f);

			Quaternion max = Utils.GetRotationInRange(1f, 0f, 1f, -90f, 90f, Vector3.right);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(90f, 0f, 0f), max), 1e-3f);

			Quaternion clampedLow = Utils.GetRotationInRange(-5f, 0f, 1f, -90f, 90f, Vector3.right);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(-90f, 0f, 0f), clampedLow), 1e-3f);

			Quaternion clampedHigh = Utils.GetRotationInRange(5f, 0f, 1f, -90f, 90f, Vector3.right);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(90f, 0f, 0f), clampedHigh), 1e-3f);
		}

		[Test]
		public void Utils_GetRotationForState_ComputesExpectedStateAngles()
		{
			// 3 states across [-90, 90]: stateAngle = 90 / 3 = 30 -> angles -60, 0, +60
			Quaternion s0 = Utils.GetRotationForState(0f, 30f, Vector3.up);
			Quaternion s1 = Utils.GetRotationForState(1f, 30f, Vector3.up);
			Quaternion s2 = Utils.GetRotationForState(2f, 30f, Vector3.up);

			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(0f, -60f, 0f), s0), 1e-3f);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, s1), 1e-3f);
			Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(0f, 60f, 0f), s2), 1e-3f);
		}

		[Test]
		public void Utils_GetValueByRotationInRange_WrapsOver180AndClamps()
		{
			Assert.AreEqual(50f, Utils.GetValueByRotationInRange(Quaternion.identity, -90f, 90f, 0f, 100f, Vector3.up), 1e-3f);
			Assert.AreEqual(75f, Utils.GetValueByRotationInRange(Quaternion.Euler(0f, 45f, 0f), -90f, 90f, 0f, 100f, Vector3.up), 1e-3f);
			Assert.AreEqual(25f, Utils.GetValueByRotationInRange(Quaternion.Euler(0f, -45f, 0f), -90f, 90f, 0f, 100f, Vector3.up), 1e-3f);
			Assert.AreEqual(100f, Utils.GetValueByRotationInRange(Quaternion.Euler(0f, 120f, 0f), -90f, 90f, 0f, 100f, Vector3.up), 1e-3f);
			Assert.AreEqual(0f, Utils.GetValueByRotationInRange(Quaternion.Euler(0f, -120f, 0f), -90f, 90f, 0f, 100f, Vector3.up), 1e-3f);
		}

		[Test]
		public void Utils_GetSignedAngleAroundAxis_AllAxesFullRangeAndDoubleCover()
		{
			Vector3[] axes =
			{
				Vector3.right,
				Vector3.up,
				Vector3.forward,
				Vector3.left,
				Vector3.down,
				Vector3.back
			};
			float[] angles = { -179f, -150f, -120f, -90f, -45f, -1f, 0f, 1f, 45f, 90f, 120f, 150f, 179f, 180f };

			foreach (Vector3 axis in axes)
			{
				foreach (float expected in angles)
				{
					Quaternion q = Quaternion.AngleAxis(expected, axis);
					float extracted = Utils.GetSignedAngleAroundAxis(q, axis);
					Assert.AreEqual(expected, extracted, 1e-2f, $"Axis {axis}, angle {expected}");

					// Quaternion double-cover (-q represents the same 3D orientation as q).
					// At +/-180 deg, +180 and -180 represent the identical half-turn.
					Quaternion negated = new Quaternion(-q.x, -q.y, -q.z, -q.w);
					float extractedNeg = Utils.GetSignedAngleAroundAxis(negated, axis);
					if (Mathf.Approximately(Mathf.Abs(expected), 180f))
					{
						Assert.AreEqual(180f, Mathf.Abs(extractedNeg), 1e-2f, $"Axis {axis}, negated half-turn");
					}
					else
					{
						Assert.AreEqual(expected, extractedNeg, 1e-2f, $"Axis {axis}, negated angle {expected}");
					}
				}
			}

			// Degenerate zero axis or zero quaternion must return 0 without NaN
			Assert.AreEqual(0f, Utils.GetSignedAngleAroundAxis(Quaternion.Euler(45f, 0f, 0f), Vector3.zero), 1e-5f);
			Assert.AreEqual(0f, Utils.GetSignedAngleAroundAxis(new Quaternion(0f, 0f, 0f, 0f), Vector3.right), 1e-5f);
		}

		[Test]
		public void Utils_GetValueByRotationInRange_AllAxesAndFullSignedRange()
		{
			Vector3[] axes = { Vector3.right, Vector3.up, Vector3.forward };
			float[] testAngles = { -175f, -120f, -90f, -45f, 0f, 45f, 90f, 120f, 175f };

			foreach (Vector3 axis in axes)
			{
				// Full [-180, 180] range
				foreach (float angle in testAngles)
				{
					Quaternion q = Quaternion.AngleAxis(angle, axis);
					float expected = Utils.Remap(angle, -180f, 180f, -10f, 10f);
					float actual = Utils.GetValueByRotationInRange(q, -180f, 180f, -10f, 10f, axis);
					Assert.AreEqual(expected, actual, 1e-2f, $"Axis {axis}, angle {angle}");
				}

				// Round-trip with GetRotationInRange for Generator frequency [7500, 10500]
				foreach (float freq in new[] { 7500f, 8000f, 9000f, 9750f, 10500f })
				{
					Quaternion q = Utils.GetRotationInRange(freq, 7500f, 10500f, -90f, 90f, axis);
					float roundTrip = Utils.GetValueByRotationInRange(q, -90f, 90f, 7500f, 10500f, axis);
					Assert.AreEqual(freq, roundTrip, 1e-1f, $"Frequency round-trip on axis {axis} for {freq}");
				}
			}
		}

		[Test]
		public void Utils_GetValueByRotationInRange_IgnoresOrthogonalAxesAndWorksUnderRotatedParents()
		{
			// Pure rotation on an orthogonal axis must yield 0 deg (midpoint = 50), not eulerAngles.magnitude!
			Assert.AreEqual(50f, Utils.GetValueByRotationInRange(Quaternion.Euler(0f, 90f, 0f), -90f, 90f, 0f, 100f, Vector3.right), 1e-3f);
			Assert.AreEqual(50f, Utils.GetValueByRotationInRange(Quaternion.Euler(0f, 0f, 90f), -90f, 90f, 0f, 100f, Vector3.right), 1e-3f);
			Assert.AreEqual(50f, Utils.GetValueByRotationInRange(Quaternion.Euler(90f, 0f, 0f), -90f, 90f, 0f, 100f, Vector3.up), 1e-3f);
			Assert.AreEqual(50f, Utils.GetValueByRotationInRange(Quaternion.Euler(90f, 0f, 0f), -90f, 90f, 0f, 100f, Vector3.forward), 1e-3f);

			// Twist around X composed with orthogonal Y swing extracts the X twist accurately
			Quaternion swingY90 = Quaternion.AngleAxis(90f, Vector3.up);
			Quaternion twistX45 = Quaternion.AngleAxis(45f, Vector3.right);
			Quaternion twistXNeg60 = Quaternion.AngleAxis(-60f, Vector3.right);
			Assert.AreEqual(75f, Utils.GetValueByRotationInRange(swingY90 * twistX45, -90f, 90f, 0f, 100f, Vector3.right), 1e-2f);
			Assert.AreEqual(75f, Utils.GetValueByRotationInRange(twistX45 * swingY90, -90f, 90f, 0f, 100f, Vector3.right), 1e-2f);
			Assert.AreEqual(Utils.Remap(-60f, -90f, 90f, 0f, 100f), Utils.GetValueByRotationInRange(swingY90 * twistXNeg60, -90f, 90f, 0f, 100f, Vector3.right), 1e-2f);

			// Hierarchy check with rotated parents (90 deg, 180 deg, arbitrary) using localRotation
			GameObject parent = new GameObject("RotatedParentTest");
			GameObject child = new GameObject("KnobChildTest");
			try
			{
				child.transform.SetParent(parent.transform, false);
				Quaternion[] parentRotations =
				{
					Quaternion.Euler(0f, 90f, 0f),
					Quaternion.Euler(0f, 180f, 0f),
					Quaternion.Euler(90f, 0f, 0f),
					Quaternion.Euler(180f, 0f, 0f),
					Quaternion.Euler(35f, 135f, -60f)
				};
				Vector3[] axes = { Vector3.right, Vector3.up, Vector3.forward };

				foreach (Quaternion pRot in parentRotations)
				{
					parent.transform.rotation = pRot;
					foreach (Vector3 axis in axes)
					{
						child.transform.localRotation = Utils.GetRotationInRange(8250f, 7500f, 10500f, -90f, 90f, axis);
						float value = Utils.GetValueByRotationInRange(child.transform.localRotation, -90f, 90f, 7500f, 10500f, axis);
						Assert.AreEqual(8250f, value, 1e-1f, $"Parent {pRot.eulerAngles}, axis {axis}");
					}
				}
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(parent);
			}
		}

		[Test]
		public void Utils_UnitConversions_ExactFactors()
		{
			Assert.AreEqual(0f, Utils.DegreeToRadians(0f), 1e-6f);
			Assert.AreEqual(Mathf.PI * 0.5f, Utils.DegreeToRadians(90f), 1e-6f);
			Assert.AreEqual(Mathf.PI, Utils.DegreeToRadians(180f), 1e-6f);
			Assert.AreEqual(-Mathf.PI, Utils.DegreeToRadians(-180f), 1e-6f);

			Assert.AreEqual(0f, Utils.MHzToHz(0f), 1e-5f);
			Assert.AreEqual(1000000f, Utils.MHzToHz(1f), 1e-5f);
			Assert.AreEqual(7500000000f, Utils.MHzToHz(7500f), 1f);

			Assert.AreEqual(0f, Utils.MillimetersToMeters(0f), 1e-6f);
			Assert.AreEqual(1f, Utils.MillimetersToMeters(1000f), 1e-6f);
			Assert.AreEqual(0.023f, Utils.MillimetersToMeters(23f), 1e-6f);
			Assert.AreEqual(-0.05f, Utils.MillimetersToMeters(-50f), 1e-6f);
		}

		[Test]
		public void Utils_IsAlmostEqual_UsesStrictLessThan()
		{
			Assert.IsTrue(Utils.IsAlmostEqual(1.0f, 1.005f, 0.01));
			Assert.IsTrue(Utils.IsAlmostEqual(1.005f, 1.0f, 0.01));
			Assert.IsFalse(Utils.IsAlmostEqual(1.0f, 1.02f, 0.01));
			Assert.IsFalse(Utils.IsAlmostEqual(1.0f, 2.0f, 1.0));
			Assert.IsTrue(Utils.IsAlmostEqual(2.0f, 1.0f, 1.01));
		}

		[Test]
		public void Utils_InverseLerp_UnclampedProjectionOn3DSegment()
		{
			Vector3 a = Vector3.zero;
			Vector3 b = new Vector3(10f, 0f, 0f);

			Assert.AreEqual(0f, Utils.InverseLerp(a, b, Vector3.zero), 1e-5f);
			Assert.AreEqual(0.5f, Utils.InverseLerp(a, b, new Vector3(5f, 0f, 0f)), 1e-5f);
			Assert.AreEqual(1f, Utils.InverseLerp(a, b, new Vector3(10f, 0f, 0f)), 1e-5f);
			Assert.AreEqual(1.5f, Utils.InverseLerp(a, b, new Vector3(15f, 0f, 0f)), 1e-5f);
			Assert.AreEqual(-0.5f, Utils.InverseLerp(a, b, new Vector3(-5f, 0f, 0f)), 1e-5f);

			Vector3 dA = new Vector3(1f, 2f, 3f);
			Vector3 dB = new Vector3(5f, 6f, 7f);
			Assert.AreEqual(0.5f, Utils.InverseLerp(dA, dB, new Vector3(3f, 4f, 5f)), 1e-5f);
			Assert.AreEqual(1f, Utils.InverseLerp(dA, dB, new Vector3(3f, 10f, 5f)), 1e-5f);
		}

		#endregion

		#region EnumExtension & Vector3Extensions

		[Test]
		public void EnumExtension_HasFlagExcludingZero_MatchesOriginalWasmBehavior()
		{
			// Verified against game.wasm func[32731]:
			// currentEnum.Equals(Enum.Parse(flag.GetType(), "0")) && currentEnum.HasFlag(flag)
			Assert.IsTrue(SampleFlags.None.HasFlagExcludingZero(SampleFlags.None));
			Assert.IsFalse(SampleFlags.None.HasFlagExcludingZero(SampleFlags.First));
			Assert.IsFalse(SampleFlags.First.HasFlagExcludingZero(SampleFlags.First));
			Assert.IsFalse((SampleFlags.First | SampleFlags.Second).HasFlagExcludingZero(SampleFlags.First));
			Assert.IsFalse(SampleFlags.First.HasFlagExcludingZero(SampleFlags.None));
		}

		[Test]
		public void Vector3Extensions_Multiply_ComponentWise()
		{
			Vector3 result = new Vector3(2f, -3f, 4f).Multiply(new Vector3(5f, 2f, -0.5f));
			Assert.AreEqual(10f, result.x, 1e-5f);
			Assert.AreEqual(-6f, result.y, 1e-5f);
			Assert.AreEqual(-2f, result.z, 1e-5f);

			Assert.AreEqual(Vector3.zero, new Vector3(3f, 4f, 5f).Multiply(Vector3.zero));
			Assert.AreEqual(new Vector3(3f, 4f, 5f), new Vector3(3f, 4f, 5f).Multiply(Vector3.one));
		}

		#endregion

		#region Resources & Serialization Smoke Checks

		[Test]
		public void InteractionSettings_LoadsFromResourcesAndDeserializesAssetBackingFields()
		{
			InteractionSettings data = InteractionSettings.Data;

			Assert.IsNotNull(data, "Resources.Load<InteractionSettings>(\"Configs/InteractionSettings\") returned null");
			// Values in Assets/Resources/configs/InteractionSettings.asset differ from .ctor defaults,
			// confirming [field: SerializeField] backing field deserialization works.
			Assert.AreEqual(0.015f, data.Sensitivity, 1e-6f);
			Assert.AreEqual(20f, data.FovMinValue, 1e-5f);
			Assert.AreEqual(60f, data.FovDefaultValue, 1e-5f);
			Assert.AreEqual(25f, data.FovChangingSpeed, 1e-5f);
			Assert.AreEqual(3f, data.FovSensitivity, 1e-5f);
			Assert.AreEqual(2f, data.CameraMoveSpeed, 1e-5f);
			Assert.AreEqual(100f, data.MaxPower, 1e-5f);
			Assert.AreEqual(5f, data.PowerStep, 1e-5f);
			Assert.AreEqual(10f, data.FrequencyStep, 1e-5f);
			Assert.AreEqual(0.1f, data.WeakeningStep, 1e-5f);
			Assert.AreEqual(0.12f, data.FineAdjustmentMultiplier, 1e-5f);
			Assert.AreEqual(2f, data.MaxReceiverScaleFactor, 1e-5f);
		}

		[Test]
		public void Utils_HasNoManualUrlMembers()
		{
			Assert.IsNull(typeof(Utils).GetField("DefaultManualUrl"));
			Assert.IsNull(typeof(Utils).GetMethod("ResolveManualUrl"));
		}

		[Test]
		public void OutlineResources_LoadMaskAndFillMaterials()
		{
			Material mask = Resources.Load<Material>(@"Materials/OutlineMask");
			Material fill = Resources.Load<Material>(@"Materials/OutlineFill");

			Assert.IsNotNull(mask, "Resources.Load<Material>(\"Materials/OutlineMask\") returned null");
			Assert.IsNotNull(fill, "Resources.Load<Material>(\"Materials/OutlineFill\") returned null");
		}

		#endregion
	}
}
