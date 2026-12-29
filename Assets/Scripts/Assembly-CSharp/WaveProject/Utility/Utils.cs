using System;
using System.IO;
using UnityEngine;

namespace WaveProject.Utility
{
	public static class Utils
	{
		public const string DefaultManualUrl = "https://disk.yandex.ru/i/9ZImFJTUBJf56Q";

		public static string ResolveManualUrl(string streamingAssetsPath = null)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return DefaultManualUrl;
#else
			string basePath = string.IsNullOrEmpty(streamingAssetsPath)
				? Application.streamingAssetsPath
				: streamingAssetsPath;

			if (!string.IsNullOrEmpty(basePath) && !basePath.Contains("://"))
			{
				try
				{
					string localManualPath = Path.Combine(basePath, "manual.pdf");
					if (File.Exists(localManualPath))
					{
						return localManualPath;
					}
				}
				catch (Exception)
				{
					// Fall back to online manual URL if local filesystem probing is unavailable.
				}
			}

			return DefaultManualUrl;
#endif
		}

		public static float Remap(float val, float in1, float in2, float out1, float out2)
		{
			return (val - in1) * (out2 - out1) / (in2 - in1) + out1;
		}

		public static float RoundToIncrement(float x, float m)
		{
			return Mathf.Round(x / m) * m;
		}

		public static Quaternion GetRotationInRange(float currentValue, float in1, float in2, float minAngleRange, float maxAngleRange, Vector3 rotationAxis)
		{
			if (rotationAxis.sqrMagnitude < 1e-12f)
			{
				return Quaternion.identity;
			}

			float angle = Mathf.Clamp(Remap(currentValue, in1, in2, minAngleRange, maxAngleRange), minAngleRange, maxAngleRange);
			return Quaternion.AngleAxis(angle, rotationAxis.normalized);
		}

		public static Quaternion GetRotationForState(float currentState, float stateAngle, Vector3 rotationAxis)
		{
			if (rotationAxis.sqrMagnitude < 1e-12f)
			{
				return Quaternion.identity;
			}

			float angle = stateAngle * 2f * currentState + stateAngle - 90f;
			return Quaternion.AngleAxis(angle, rotationAxis.normalized);
		}

		public static float GetSignedAngleAroundAxis(Quaternion rotation, Vector3 rotationAxis)
		{
			if (rotationAxis.sqrMagnitude < 1e-12f)
			{
				return 0f;
			}

			Vector3 axis = rotationAxis.normalized;
			float projectedSin = rotation.x * axis.x + rotation.y * axis.y + rotation.z * axis.z;
			float w = rotation.w;

			if (projectedSin * projectedSin + w * w < 1e-12f)
			{
				return 0f;
			}

			if (w < -1e-6f)
			{
				projectedSin = -projectedSin;
				w = -w;
			}

			float angle = 2f * Mathf.Atan2(projectedSin, w) * Mathf.Rad2Deg;
			return Mathf.Clamp(angle, -180f, 180f);
		}

		public static float GetValueByRotationInRange(Quaternion rotation, float minAngleRange, float maxAngleRange, float to1, float to2, Vector3 rotationAxis)
		{
			float angle = GetSignedAngleAroundAxis(rotation, rotationAxis);
			angle = Mathf.Clamp(angle, minAngleRange, maxAngleRange);
			return Remap(angle, minAngleRange, maxAngleRange, to1, to2);
		}

		public static float DegreeToRadians(float angleInDegree)
		{
			return angleInDegree * Mathf.PI / 180f;
		}

		public static float MHzToHz(float hz)
		{
			return hz * 1000000f;
		}

		public static float MillimetersToMeters(float mm)
		{
			return mm * 0.001f;
		}

		public static bool IsAlmostEqual(float firstValue, float secondValue, double deviation)
		{
			return Math.Abs(firstValue - secondValue) < deviation;
		}

		public static float InverseLerp(Vector3 a, Vector3 b, Vector3 value)
		{
			Vector3 ab = b - a;
			Vector3 av = value - a;
			return Vector3.Dot(av, ab) / Vector3.Dot(ab, ab);
		}
	}
}
