using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	[Token(Token = "0x2000050")]
	public class Receiver : MonoBehaviour
	{
		[Token(Token = "0x2000051")]
		[CompilerGenerated]
		private sealed class _003CAimForResultValue_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x40001D1")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x40001D2")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x40001D3")]
			[FieldOffset(Offset = "0x10")]
			public Receiver _003C_003E4__this;

			[Token(Token = "0x40001D4")]
			[FieldOffset(Offset = "0x14")]
			private float _003CcurrentValue_003E5__2;

			[Token(Token = "0x40001D5")]
			[FieldOffset(Offset = "0x18")]
			private float _003CminValue_003E5__3;

			[Token(Token = "0x17000039")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x6000213")]
				[Address(RVA = "0xB197", Offset = "0xB197", VA = "0xB197", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x1700003A")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000215")]
				[Address(RVA = "0xB199", Offset = "0xB199", VA = "0xB199", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x6000210")]
			[Address(RVA = "0xB194", Offset = "0xB194", VA = "0xB194")]
			[DebuggerHidden]
			public _003CAimForResultValue_003Ed__43(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x6000211")]
			[Address(RVA = "0xB195", Offset = "0xB195", VA = "0xB195", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x6000212")]
			[Address(RVA = "0xB196", Offset = "0xB196", VA = "0xB196", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6000213")]
			[Address(RVA = "0xB197", Offset = "0xB197", VA = "0xB197", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x6000214")]
			[Address(RVA = "0xB198", Offset = "0xB198", VA = "0xB198", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000215")]
			[Address(RVA = "0xB199", Offset = "0xB199", VA = "0xB199", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x40001B6")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Min(0f)]
		public float _defaultScaleFactor;

		[Token(Token = "0x40001B7")]
		[FieldOffset(Offset = "0x14")]
		[Min(0f)]
		[SerializeField]
		private float _defaultMultiplierFactor;

		[Token(Token = "0x40001B8")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private StateRotateInteractable _scaleMultiplierHandle;

		[Token(Token = "0x40001B9")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private RotateInteractable _scaleFactorHandle;

		[Token(Token = "0x40001BA")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private RotateInteractable _zeroOffsetHandle;

		[Token(Token = "0x40001BB")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private Switcher _zeroSwitcher;

		[Token(Token = "0x40001BC")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private Switcher _powerSwitcher;

		[Token(Token = "0x40001BD")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[Token(Token = "0x40001BE")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private MeshRenderer _powerZeroOffsetMeshRenderer;

		[Token(Token = "0x40001BF")]
		[FieldOffset(Offset = "0x34")]
		[Space]
		[SerializeField]
		private TMP_Text _text;

		[Token(Token = "0x40001C0")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		private float _arrowAngleRange;

		[Token(Token = "0x40001C1")]
		[FieldOffset(Offset = "0x3C")]
		[SerializeField]
		private Transform _arrow;

		[Token(Token = "0x40001C2")]
		[FieldOffset(Offset = "0x40")]
		[Space]
		[SerializeField]
		private Calculator calculator;

		[Token(Token = "0x40001C3")]
		[FieldOffset(Offset = "0x44")]
		private int _speedFactor;

		[Token(Token = "0x40001C4")]
		[FieldOffset(Offset = "0x48")]
		private float _speedToTarget;

		[Token(Token = "0x40001C5")]
		[FieldOffset(Offset = "0x4C")]
		private float _maxScaleFactor;

		[Token(Token = "0x40001C6")]
		[FieldOffset(Offset = "0x50")]
		private float _maxMultiplierFactor;

		[Token(Token = "0x40001C9")]
		[FieldOffset(Offset = "0x5C")]
		private float _startZeroOffsetFactor;

		[Token(Token = "0x40001CA")]
		[FieldOffset(Offset = "0x60")]
		private float _minZeroOffsetFactor;

		[Token(Token = "0x40001CB")]
		[FieldOffset(Offset = "0x64")]
		private float _maxZeroOffsetFactor;

		[Token(Token = "0x40001CC")]
		[FieldOffset(Offset = "0x68")]
		private bool _isEnable;

		[Token(Token = "0x40001CD")]
		[FieldOffset(Offset = "0x69")]
		private bool _multiplierIsEnabled;

		[Token(Token = "0x40001CE")]
		[FieldOffset(Offset = "0x6A")]
		private bool _isZeroOffset;

		[Token(Token = "0x40001CF")]
		[FieldOffset(Offset = "0x6C")]
		private float _zeroOffset;

		[Token(Token = "0x40001D0")]
		[FieldOffset(Offset = "0x70")]
		private float _result;

		[Token(Token = "0x17000036")]
		public float PowerFactor
		{
			[Token(Token = "0x6000201")]
			[Address(RVA = "0xB18B", Offset = "0xB18B", VA = "0xB18B")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000202")]
			[Address(RVA = "0xB18C", Offset = "0xB18C", VA = "0xB18C")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000037")]
		public float Frequency
		{
			[Token(Token = "0x6000203")]
			[Address(RVA = "0xB18D", Offset = "0xB18D", VA = "0xB18D")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000204")]
			[Address(RVA = "0xB18E", Offset = "0xB18E", VA = "0xB18E")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000038")]
		private float CurrentTarget
		{
			[Token(Token = "0x6000205")]
			[Address(RVA = "0xAF1E", Offset = "0xAF1E", VA = "0xAF1E")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000206")]
		[Address(RVA = "0xB18F", Offset = "0xB18F", VA = "0xB18F")]
		private void OnValidate()
		{
		}

		[Token(Token = "0x6000207")]
		[Address(RVA = "0xAFA7", Offset = "0xAFA7", VA = "0xAFA7")]
		public void Init(bool useExtraHandles)
		{
		}

		[Token(Token = "0x6000208")]
		[Address(RVA = "0xAF19", Offset = "0xAF19", VA = "0xAF19")]
		private void LoadData()
		{
		}

		[Token(Token = "0x6000209")]
		[Address(RVA = "0xAF1C", Offset = "0xAF1C", VA = "0xAF1C")]
		public void TogglePower(bool value)
		{
		}

		[Token(Token = "0x600020A")]
		[Address(RVA = "0xAF1B", Offset = "0xAF1B", VA = "0xAF1B")]
		public void ToggleZeroSetter(bool value)
		{
		}

		[Token(Token = "0x600020B")]
		[Address(RVA = "0xB190", Offset = "0xB190", VA = "0xB190")]
		public void SendPowerFactor(float power)
		{
		}

		[Token(Token = "0x600020C")]
		[Address(RVA = "0xB191", Offset = "0xB191", VA = "0xB191")]
		public void SendFrequency(float frequency)
		{
		}

		[Token(Token = "0x600020D")]
		[Address(RVA = "0xB192", Offset = "0xB192", VA = "0xB192")]
		private void Update()
		{
		}

		[Token(Token = "0x600020E")]
		[Address(RVA = "0xAF1A", Offset = "0xAF1A", VA = "0xAF1A")]
		[IteratorStateMachine(typeof(_003CAimForResultValue_003Ed__43))]
		private IEnumerator AimForResultValue()
		{
			return null;
		}

		[Token(Token = "0x600020F")]
		[Address(RVA = "0xB193", Offset = "0xB193", VA = "0xB193")]
		public Receiver()
		{
		}
	}
}
