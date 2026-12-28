using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.UserInput;

namespace WaveProject
{
	[Token(Token = "0x200001A")]
	public class PowerUnit : MonoBehaviour
	{
		[Token(Token = "0x200001C")]
		[CompilerGenerated]
		private sealed class _003CAimForResultValue_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x40000CC")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x40000CD")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x40000CE")]
			[FieldOffset(Offset = "0x10")]
			public PowerUnit _003C_003E4__this;

			[Token(Token = "0x40000CF")]
			[FieldOffset(Offset = "0x14")]
			private float _003CcurrentValue_003E5__2;

			[Token(Token = "0x1700000A")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x60000C4")]
				[Address(RVA = "0xB0A6", Offset = "0xB0A6", VA = "0xB0A6", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700000B")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60000C6")]
				[Address(RVA = "0xB0A8", Offset = "0xB0A8", VA = "0xB0A8", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x60000C1")]
			[Address(RVA = "0xB0A3", Offset = "0xB0A3", VA = "0xB0A3")]
			[DebuggerHidden]
			public _003CAimForResultValue_003Ed__35(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x60000C2")]
			[Address(RVA = "0xB0A4", Offset = "0xB0A4", VA = "0xB0A4", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x60000C3")]
			[Address(RVA = "0xB0A5", Offset = "0xB0A5", VA = "0xB0A5", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60000C4")]
			[Address(RVA = "0xB0A6", Offset = "0xB0A6", VA = "0xB0A6", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x60000C5")]
			[Address(RVA = "0xB0A7", Offset = "0xB0A7", VA = "0xB0A7", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x60000C6")]
			[Address(RVA = "0xB0A8", Offset = "0xB0A8", VA = "0xB0A8", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x40000AE")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private InfiniteRotateInteractable _rotatableAntenna;

		[Token(Token = "0x40000AF")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Toggle _powerToggle;

		[Token(Token = "0x40000B0")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[Token(Token = "0x40000B1")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private RotateInteractable _powerHandle;

		[Token(Token = "0x40000B2")]
		[FieldOffset(Offset = "0x20")]
		[Min(0f)]
		[SerializeField]
		private float _defaultPower;

		[Token(Token = "0x40000B3")]
		[FieldOffset(Offset = "0x24")]
		[Min(0f)]
		[SerializeField]
		private float _maxPower;

		[Token(Token = "0x40000B4")]
		[FieldOffset(Offset = "0x28")]
		[Min(0f)]
		[SerializeField]
		private float _minPower;

		[Token(Token = "0x40000B5")]
		[FieldOffset(Offset = "0x2C")]
		[Space]
		[SerializeField]
		private TMP_Text _powerText;

		[Token(Token = "0x40000B6")]
		[FieldOffset(Offset = "0x30")]
		[Space]
		[SerializeField]
		private float _arrowAngleRange;

		[Token(Token = "0x40000B7")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private Transform _arrow;

		[Token(Token = "0x40000B8")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		private int _arrowSpeedFactor;

		[Token(Token = "0x40000B9")]
		[FieldOffset(Offset = "0x3C")]
		[SerializeField]
		private float _arrowSpeedToTarget;

		[Token(Token = "0x40000BA")]
		[FieldOffset(Offset = "0x40")]
		[Space]
		[SerializeField]
		private InteractableButton _wireChanger;

		[Token(Token = "0x40000BB")]
		[FieldOffset(Offset = "0x44")]
		[SerializeField]
		private ChangeWiresUIView _changeWireUiView;

		[Token(Token = "0x40000BC")]
		[FieldOffset(Offset = "0x48")]
		[SerializeField]
		private Lab4Calculation calculator;

		[Token(Token = "0x40000BD")]
		[FieldOffset(Offset = "0x4C")]
		[SerializeField]
		[Space]
		public float animationTime;

		[Token(Token = "0x40000BE")]
		[FieldOffset(Offset = "0x50")]
		[SerializeField]
		public List<GameObject> GeneratorWirePath;

		[Token(Token = "0x40000BF")]
		[FieldOffset(Offset = "0x54")]
		[SerializeField]
		public List<GameObject> ReceiverWirePath;

		[Token(Token = "0x40000C0")]
		[FieldOffset(Offset = "0x58")]
		[SerializeField]
		public GameObject GeneratorWire;

		[Token(Token = "0x40000C1")]
		[FieldOffset(Offset = "0x5C")]
		[SerializeField]
		public GameObject ReceiverWire;

		[Token(Token = "0x40000C2")]
		[FieldOffset(Offset = "0x60")]
		private Sequence _animationSequence;

		[Token(Token = "0x40000C3")]
		[FieldOffset(Offset = "0x64")]
		private bool _inProcess;

		[Token(Token = "0x40000C4")]
		[FieldOffset(Offset = "0x68")]
		private float _currentPower;

		[Token(Token = "0x40000C5")]
		[FieldOffset(Offset = "0x6C")]
		private bool _isEnable;

		[Token(Token = "0x40000C6")]
		[FieldOffset(Offset = "0x70")]
		private float startPolarizationAngle;

		[Token(Token = "0x40000C7")]
		[FieldOffset(Offset = "0x74")]
		private float polarizationAngle;

		[Token(Token = "0x40000C8")]
		[FieldOffset(Offset = "0x78")]
		private InputController _inputController;

		[Token(Token = "0x17000009")]
		public bool IsEnable
		{
			[Token(Token = "0x60000B0")]
			[Address(RVA = "0xB097", Offset = "0xB097", VA = "0xB097")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x60000B1")]
		[Address(RVA = "0xAFA5", Offset = "0xAFA5", VA = "0xAFA5")]
		public void Init()
		{
		}

		[Token(Token = "0x60000B2")]
		[Address(RVA = "0xAFAE", Offset = "0xAFAE", VA = "0xAFAE")]
		private void LoadData()
		{
		}

		[Token(Token = "0x60000B3")]
		[Address(RVA = "0xB098", Offset = "0xB098", VA = "0xB098")]
		public void Update()
		{
		}

		[Token(Token = "0x60000B4")]
		[Address(RVA = "0xAFB0", Offset = "0xAFB0", VA = "0xAFB0")]
		public void ToggleEnabling(bool value)
		{
		}

		[Token(Token = "0x60000B5")]
		[Address(RVA = "0xAFD7", Offset = "0xAFD7", VA = "0xAFD7")]
		public float GetRotation()
		{
			return default;
		}

		[Token(Token = "0x60000B6")]
		[Address(RVA = "0xB099", Offset = "0xB099", VA = "0xB099")]
		public float GetPolarizationAngle()
		{
			return default;
		}

		[Token(Token = "0x60000B7")]
		[Address(RVA = "0xAFB1", Offset = "0xAFB1", VA = "0xAFB1")]
		[IteratorStateMachine(typeof(_003CAimForResultValue_003Ed__35))]
		private IEnumerator AimForResultValue()
		{
			return null;
		}

		[Token(Token = "0x60000B8")]
		[Address(RVA = "0xB09A", Offset = "0xB09A", VA = "0xB09A")]
		public void OpenChangeWiresMenu()
		{
		}

		[Token(Token = "0x60000B9")]
		[Address(RVA = "0xB09B", Offset = "0xB09B", VA = "0xB09B")]
		private void ChangeWires()
		{
		}

		[Token(Token = "0x60000BA")]
		[Address(RVA = "0xB09C", Offset = "0xB09C", VA = "0xB09C")]
		private void Cancel()
		{
		}

		[Token(Token = "0x60000BB")]
		[Address(RVA = "0xB09D", Offset = "0xB09D", VA = "0xB09D")]
		public PowerUnit()
		{
		}
	}
}
