using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	[Token(Token = "0x200004E")]
	public class ReceivingAntenna : MonoBehaviour
	{
		[Token(Token = "0x40001A8")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private float _baseDistance;

		[Token(Token = "0x40001A9")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private MoveBetweenPointsInteractable _secondAntenna;

		[Token(Token = "0x40001AA")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private Transform _thisAntennaDistancePoint;

		[Token(Token = "0x40001AB")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private Transform _secondAntennaDistancePoint;

		[Token(Token = "0x40001AC")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private InfiniteRotateInteractable _rotatePart;

		[Token(Token = "0x40001AD")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private TMP_Text _rotationText;

		[Token(Token = "0x17000033")]
		public float PowerFactor
		{
			[Token(Token = "0x60001EE")]
			[Address(RVA = "0xB17E", Offset = "0xB17E", VA = "0xB17E")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60001EF")]
			[Address(RVA = "0xB17F", Offset = "0xB17F", VA = "0xB17F")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000034")]
		public float Frequency
		{
			[Token(Token = "0x60001F0")]
			[Address(RVA = "0xB180", Offset = "0xB180", VA = "0xB180")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x60001F1")]
			[Address(RVA = "0xB181", Offset = "0xB181", VA = "0xB181")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000035")]
		public bool GeneratorEnabled
		{
			[Token(Token = "0x60001F2")]
			[Address(RVA = "0xB182", Offset = "0xB182", VA = "0xB182")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x60001F3")]
		[Address(RVA = "0xB183", Offset = "0xB183", VA = "0xB183")]
		private void OnValidate()
		{
		}

		[Token(Token = "0x60001F4")]
		[Address(RVA = "0xAFA8", Offset = "0xAFA8", VA = "0xAFA8")]
		public void Init()
		{
		}

		[Token(Token = "0x60001F5")]
		[Address(RVA = "0xB184", Offset = "0xB184", VA = "0xB184")]
		private void Update()
		{
		}

		[Token(Token = "0x60001F6")]
		[Address(RVA = "0xAFD1", Offset = "0xAFD1", VA = "0xAFD1")]
		public float GetAntennasDistanceFactor()
		{
			return default;
		}

		[Token(Token = "0x60001F7")]
		[Address(RVA = "0xAF14", Offset = "0xAF14", VA = "0xAF14")]
		private float GetPointsDistance()
		{
			return default;
		}

		[Token(Token = "0x60001F8")]
		[Address(RVA = "0xAF17", Offset = "0xAF17", VA = "0xAF17")]
		public float GetRotation()
		{
			return default;
		}

		[Token(Token = "0x60001F9")]
		[Address(RVA = "0xAFD4", Offset = "0xAFD4", VA = "0xAFD4")]
		public void SendPowerFactor(float power)
		{
		}

		[Token(Token = "0x60001FA")]
		[Address(RVA = "0xAFD3", Offset = "0xAFD3", VA = "0xAFD3")]
		public void SendFrequency(float frequency)
		{
		}

		[Token(Token = "0x60001FB")]
		[Address(RVA = "0xB185", Offset = "0xB185", VA = "0xB185")]
		public ReceivingAntenna()
		{
		}
	}
}
