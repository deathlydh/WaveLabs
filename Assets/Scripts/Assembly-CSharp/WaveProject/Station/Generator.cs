using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	[Token(Token = "0x200004D")]
	public class Generator : MonoBehaviour
	{
		[Token(Token = "0x4000190")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Min(0f)]
		[Header("Frequency settings")]
		private float _defaultFrequency;

		[Token(Token = "0x4000191")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private RotateInteractable _frequencyHandle;

		[Token(Token = "0x4000192")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private TMP_Text _textFrequency;

		[Token(Token = "0x4000193")]
		[FieldOffset(Offset = "0x1C")]
		[Header("DB weakening settings")]
		[Min(0f)]
		[SerializeField]
		private float _defaultDBWeakening;

		[Token(Token = "0x4000194")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private RotateInteractable _DBWeakeningHandle;

		[Token(Token = "0x4000195")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private TMP_Text _textDBWeakening;

		[Token(Token = "0x4000196")]
		[FieldOffset(Offset = "0x28")]
		[Header("Power settings")]
		[Min(0f)]
		[SerializeField]
		private float _defaultPower;

		[Token(Token = "0x4000197")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private Toggle _powerToggle;

		[Token(Token = "0x4000198")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[Token(Token = "0x4000199")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private RotateInteractable _powerHandle;

		[Token(Token = "0x400019A")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		[Space]
		private Receiver _receiver;

		[Token(Token = "0x400019B")]
		[FieldOffset(Offset = "0x3C")]
		private float _minFrequency;

		[Token(Token = "0x400019C")]
		[FieldOffset(Offset = "0x40")]
		private float _maxFrequency;

		[Token(Token = "0x400019D")]
		[FieldOffset(Offset = "0x44")]
		private float _frequencyStep;

		[Token(Token = "0x400019E")]
		[FieldOffset(Offset = "0x48")]
		private float _currentFrequency;

		[Token(Token = "0x400019F")]
		[FieldOffset(Offset = "0x4C")]
		private float _minDBWeakening;

		[Token(Token = "0x40001A0")]
		[FieldOffset(Offset = "0x50")]
		private float _maxDBWeakening;

		[Token(Token = "0x40001A1")]
		[FieldOffset(Offset = "0x54")]
		private float _DBWeakeningStep;

		[Token(Token = "0x40001A2")]
		[FieldOffset(Offset = "0x58")]
		private float _currentDBWeakening;

		[Token(Token = "0x40001A3")]
		[FieldOffset(Offset = "0x5C")]
		private float _maxPower;

		[Token(Token = "0x40001A4")]
		[FieldOffset(Offset = "0x60")]
		private float _powerStep;

		[Token(Token = "0x40001A5")]
		[FieldOffset(Offset = "0x64")]
		private float _currentPower;

		[Token(Token = "0x40001A6")]
		[FieldOffset(Offset = "0x68")]
		private bool _isEnable;

		[Token(Token = "0x40001A7")]
		[FieldOffset(Offset = "0x69")]
		private bool DBhandleIsActive;

		[Token(Token = "0x17000032")]
		public bool IsEnable
		{
			[Token(Token = "0x60001E6")]
			[Address(RVA = "0xB17A", Offset = "0xB17A", VA = "0xB17A")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x60001E7")]
		[Address(RVA = "0xB17B", Offset = "0xB17B", VA = "0xB17B")]
		private void OnValidate()
		{
		}

		[Token(Token = "0x60001E8")]
		[Address(RVA = "0xAFA6", Offset = "0xAFA6", VA = "0xAFA6")]
		public void Init(bool useExtraHandles)
		{
		}

		[Token(Token = "0x60001E9")]
		[Address(RVA = "0xAF0E", Offset = "0xAF0E", VA = "0xAF0E")]
		private void LoadData()
		{
		}

		[Token(Token = "0x60001EA")]
		[Address(RVA = "0xB17C", Offset = "0xB17C", VA = "0xB17C")]
		private void Update()
		{
		}

		[Token(Token = "0x60001EB")]
		[Address(RVA = "0xAF0F", Offset = "0xAF0F", VA = "0xAF0F")]
		public void ToggleEnabling(bool value)
		{
		}

		[Token(Token = "0x60001EC")]
		[Address(RVA = "0xAF12", Offset = "0xAF12", VA = "0xAF12")]
		private void SendData()
		{
		}

		[Token(Token = "0x60001ED")]
		[Address(RVA = "0xB17D", Offset = "0xB17D", VA = "0xB17D")]
		public Generator()
		{
		}
	}
}
