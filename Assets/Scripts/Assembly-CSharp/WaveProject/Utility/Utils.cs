using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Utility
{
	[Token(Token = "0x200002B")]
	public static class Utils
	{
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0xAF64", Offset = "0xAF64", VA = "0xAF64")]
		public static float Remap(float val, float in1, float in2, float out1, float out2)
		{
			return default;
		}

		[Token(Token = "0x6000100")]
		[Address(RVA = "0xAF11", Offset = "0xAF11", VA = "0xAF11")]
		public static float RoundToIncrement(float x, float m)
		{
			return default;
		}

		[Token(Token = "0x6000101")]
		[Address(RVA = "0xAF1F", Offset = "0xAF1F", VA = "0xAF1F")]
		public static Quaternion GetRotationInRange(float currentValue, float in1, float in2, float minAngleRange, float maxAngleRange, Vector3 rotationAxis)
		{
			return default;
		}

		[Token(Token = "0x6000102")]
		[Address(RVA = "0xAF66", Offset = "0xAF66", VA = "0xAF66")]
		public static Quaternion GetRotationForState(float currentState, float stateAngle, Vector3 rotationAxis)
		{
			return default;
		}

		[Token(Token = "0x6000103")]
		[Address(RVA = "0xAF13", Offset = "0xAF13", VA = "0xAF13")]
		public static float GetValueByRotationInRange(Quaternion rotation, float minAngleRange, float maxAngleRange, float to1, float to2, Vector3 rotationAxis)
		{
			return default;
		}

		[Token(Token = "0x6000104")]
		[Address(RVA = "0xAF48", Offset = "0xAF48", VA = "0xAF48")]
		public static float DegreeToRadians(float angleInDegree)
		{
			return default;
		}

		[Token(Token = "0x6000105")]
		[Address(RVA = "0xB0D5", Offset = "0xB0D5", VA = "0xB0D5")]
		public static float MHzToHz(float hz)
		{
			return default;
		}

		[Token(Token = "0x6000106")]
		[Address(RVA = "0xAF20", Offset = "0xAF20", VA = "0xAF20")]
		public static float MillimetersToMeters(float mm)
		{
			return default;
		}

		[Token(Token = "0x6000107")]
		[Address(RVA = "0xAFE9", Offset = "0xAFE9", VA = "0xAFE9")]
		public static bool IsAlmostEqual(float firstValue, float secondValue, double deviation)
		{
			return default;
		}

		[Token(Token = "0x6000108")]
		[Address(RVA = "0xAF16", Offset = "0xAF16", VA = "0xAF16")]
		public static float InverseLerp(Vector3 a, Vector3 b, Vector3 value)
		{
			return default;
		}
	}
}
