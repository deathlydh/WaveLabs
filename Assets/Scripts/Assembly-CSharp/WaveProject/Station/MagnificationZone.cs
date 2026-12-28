using Il2CppDummyDll;
using UnityEngine;

namespace WaveProject.Station
{
	[Token(Token = "0x200004F")]
	public class MagnificationZone : MonoBehaviour
	{
		[Token(Token = "0x40001B0")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Transform _magnificationObject;

		[Token(Token = "0x40001B1")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Material _material;

		[Token(Token = "0x40001B2")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private Camera _camera;

		[Token(Token = "0x40001B3")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private float _magnificationFactor;

		[Token(Token = "0x40001B4")]
		[FieldOffset(Offset = "0x0")]
		private static readonly int ObjectScreenPosition;

		[Token(Token = "0x40001B5")]
		[FieldOffset(Offset = "0x4")]
		private static readonly int ZoomFactor;

		[Token(Token = "0x60001FC")]
		[Address(RVA = "0xB186", Offset = "0xB186", VA = "0xB186")]
		private void OnValidate()
		{
		}

		[Token(Token = "0x60001FD")]
		[Address(RVA = "0xB187", Offset = "0xB187", VA = "0xB187")]
		private void Start()
		{
		}

		[Token(Token = "0x60001FE")]
		[Address(RVA = "0xB188", Offset = "0xB188", VA = "0xB188")]
		private void LateUpdate()
		{
		}

		[Token(Token = "0x60001FF")]
		[Address(RVA = "0xB189", Offset = "0xB189", VA = "0xB189")]
		public MagnificationZone()
		{
		}
	}
}
