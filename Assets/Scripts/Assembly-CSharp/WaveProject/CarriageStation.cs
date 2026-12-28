using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject
{
	[Token(Token = "0x2000010")]
	public class CarriageStation : MonoBehaviour
	{
		[Token(Token = "0x4000055")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private MoveBetweenPointsInteractable _piston;

		[Token(Token = "0x4000056")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		public MoveBetweenPointsInteractable _longCarriage;

		[Token(Token = "0x4000057")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		public MoveBetweenPointsInteractable _crossCarriage;

		[Token(Token = "0x4000058")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private Lab1Calculation _calculator;

		[Token(Token = "0x4000059")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private float ConstDistFromLongToPiston;

		[Token(Token = "0x400005A")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private float ConstDistFromCrossToPiston;

		[Token(Token = "0x400005B")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		public float ConstStandWidth;

		[Token(Token = "0x400005C")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private TMP_Text crossOffsetText;

		[Token(Token = "0x400005D")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private TMP_Text longOffsetText;

		[Token(Token = "0x400005E")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private TMP_Text pistonOffsetText;

		[Token(Token = "0x400005F")]
		[FieldOffset(Offset = "0x38")]
		private float xDistance;

		[Token(Token = "0x4000060")]
		[FieldOffset(Offset = "0x3C")]
		private float zDistance;

		[Token(Token = "0x4000061")]
		[FieldOffset(Offset = "0x40")]
		public bool crossInsert;

		[Token(Token = "0x4000062")]
		[FieldOffset(Offset = "0x41")]
		public bool longInsert;

		[Token(Token = "0x4000063")]
		[FieldOffset(Offset = "0x42")]
		public bool loopInsert;

		[Token(Token = "0x600006E")]
		[Address(RVA = "0xAFAA", Offset = "0xAFAA", VA = "0xAFAA")]
		public void Init()
		{
		}

		[Token(Token = "0x600006F")]
		[Address(RVA = "0xB065", Offset = "0xB065", VA = "0xB065")]
		public void Update()
		{
		}

		[Token(Token = "0x6000070")]
		[Address(RVA = "0xAFBF", Offset = "0xAFBF", VA = "0xAFBF")]
		private float GetCrossDistanceToPiston()
		{
			return default;
		}

		[Token(Token = "0x6000071")]
		[Address(RVA = "0xAFC0", Offset = "0xAFC0", VA = "0xAFC0")]
		private float GetLongDistanceToPiston()
		{
			return default;
		}

		[Token(Token = "0x6000072")]
		[Address(RVA = "0xAFBE", Offset = "0xAFBE", VA = "0xAFBE")]
		private float GetPistonOffset()
		{
			return default;
		}

		[Token(Token = "0x6000073")]
		[Address(RVA = "0xAFBD", Offset = "0xAFBD", VA = "0xAFBD")]
		private float GetLongOffset()
		{
			return default;
		}

		[Token(Token = "0x6000074")]
		[Address(RVA = "0xAFBC", Offset = "0xAFBC", VA = "0xAFBC")]
		private float GetCrossOffset()
		{
			return default;
		}

		[Token(Token = "0x6000075")]
		[Address(RVA = "0xAFC1", Offset = "0xAFC1", VA = "0xAFC1")]
		private void SendData()
		{
		}

		[Token(Token = "0x6000076")]
		[Address(RVA = "0xB066", Offset = "0xB066", VA = "0xB066")]
		public CarriageStation()
		{
		}
	}
}
