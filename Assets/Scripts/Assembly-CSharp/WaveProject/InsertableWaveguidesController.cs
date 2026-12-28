using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.Station;
using WaveProject.UserInput;

namespace WaveProject
{
	[Token(Token = "0x2000011")]
	public class InsertableWaveguidesController : MonoBehaviour
	{
		[Token(Token = "0x2000012")]
		[CompilerGenerated]
		private sealed class _003CCurvedMovementAnimation_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000074")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000075")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000076")]
			[FieldOffset(Offset = "0x10")]
			public bool inserting;

			[Token(Token = "0x4000077")]
			[FieldOffset(Offset = "0x14")]
			public InsertableWaveguidesController _003C_003E4__this;

			[Token(Token = "0x4000078")]
			[FieldOffset(Offset = "0x18")]
			public Vector3 Start;

			[Token(Token = "0x4000079")]
			[FieldOffset(Offset = "0x24")]
			public Vector3 midpointA;

			[Token(Token = "0x400007A")]
			[FieldOffset(Offset = "0x30")]
			public Vector3 midpointB;

			[Token(Token = "0x400007B")]
			[FieldOffset(Offset = "0x3C")]
			public Vector3 End;

			[Token(Token = "0x400007C")]
			[FieldOffset(Offset = "0x48")]
			public Transform newParent;

			[Token(Token = "0x400007D")]
			[FieldOffset(Offset = "0x4C")]
			public bool crossSection;

			[Token(Token = "0x400007E")]
			[FieldOffset(Offset = "0x50")]
			private float _003CelapsedTime_003E5__2;

			[Token(Token = "0x400007F")]
			[FieldOffset(Offset = "0x54")]
			private float _003Cprogress_003E5__3;

			[Token(Token = "0x17000005")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x6000086")]
				[Address(RVA = "0xB072", Offset = "0xB072", VA = "0xB072", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x17000006")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6000088")]
				[Address(RVA = "0xB074", Offset = "0xB074", VA = "0xB074", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x6000083")]
			[Address(RVA = "0xB06F", Offset = "0xB06F", VA = "0xB06F")]
			[DebuggerHidden]
			public _003CCurvedMovementAnimation_003Ed__25(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x6000084")]
			[Address(RVA = "0xB070", Offset = "0xB070", VA = "0xB070", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x6000085")]
			[Address(RVA = "0xB071", Offset = "0xB071", VA = "0xB071", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6000086")]
			[Address(RVA = "0xB072", Offset = "0xB072", VA = "0xB072", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x6000087")]
			[Address(RVA = "0xB073", Offset = "0xB073", VA = "0xB073", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x6000088")]
			[Address(RVA = "0xB074", Offset = "0xB074", VA = "0xB074", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x2000013")]
		[CompilerGenerated]
		private sealed class _003CRotateInsert_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000080")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000081")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x4000082")]
			[FieldOffset(Offset = "0x10")]
			public InsertableWaveguidesController _003C_003E4__this;

			[Token(Token = "0x4000083")]
			[FieldOffset(Offset = "0x14")]
			public float angle;

			[Token(Token = "0x4000084")]
			[FieldOffset(Offset = "0x18")]
			private Quaternion _003CstartRotation_003E5__2;

			[Token(Token = "0x4000085")]
			[FieldOffset(Offset = "0x28")]
			private float _003CelapsedTime_003E5__3;

			[Token(Token = "0x4000086")]
			[FieldOffset(Offset = "0x2C")]
			private float _003Cprogress_003E5__4;

			[Token(Token = "0x17000007")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x600008C")]
				[Address(RVA = "0xB078", Offset = "0xB078", VA = "0xB078", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x17000008")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x600008E")]
				[Address(RVA = "0xB07A", Offset = "0xB07A", VA = "0xB07A", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x6000089")]
			[Address(RVA = "0xB075", Offset = "0xB075", VA = "0xB075")]
			[DebuggerHidden]
			public _003CRotateInsert_003Ed__26(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x600008A")]
			[Address(RVA = "0xB076", Offset = "0xB076", VA = "0xB076", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x600008B")]
			[Address(RVA = "0xB077", Offset = "0xB077", VA = "0xB077", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x600008C")]
			[Address(RVA = "0xB078", Offset = "0xB078", VA = "0xB078", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x600008D")]
			[Address(RVA = "0xB079", Offset = "0xB079", VA = "0xB079", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x600008E")]
			[Address(RVA = "0xB07A", Offset = "0xB07A", VA = "0xB07A", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x4000064")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private Receiver _receiver;

		[Token(Token = "0x4000065")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private CarriageStation _carriageStation;

		[Token(Token = "0x4000066")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private InsertUIView _insertUiView;

		[Token(Token = "0x4000067")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private RemoveInsertUIView _removeInsertUIView;

		[Token(Token = "0x4000068")]
		[FieldOffset(Offset = "0x20")]
		[Space]
		[SerializeField]
		private Transform _insertPosition;

		[Token(Token = "0x4000069")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private GameObject _movingBody;

		[Token(Token = "0x400006A")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		[Space]
		private InteractableButton _selectWaveguidesButton;

		[Token(Token = "0x400006B")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		[Space]
		private float _moveDuration;

		[Token(Token = "0x400006C")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		private float _rotateDuration;

		[Token(Token = "0x400006D")]
		[FieldOffset(Offset = "0x34")]
		[Space]
		[SerializeField]
		private Transform _midpointA;

		[Token(Token = "0x400006E")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		private Transform _midpointB;

		[Token(Token = "0x400006F")]
		[FieldOffset(Offset = "0x3C")]
		private RoutineService _routines;

		[Token(Token = "0x4000070")]
		private const float _UI_SHOW_WAIT_TIME = 1f;

		[Token(Token = "0x4000071")]
		[FieldOffset(Offset = "0x40")]
		private InputController _inputController;

		[Token(Token = "0x4000072")]
		[FieldOffset(Offset = "0x44")]
		private Vector3 currentPosition;

		[Token(Token = "0x4000073")]
		[FieldOffset(Offset = "0x50")]
		private bool inserted;

		[Token(Token = "0x6000077")]
		[Address(RVA = "0xAFAB", Offset = "0xAFAB", VA = "0xAFAB")]
		public void Init()
		{
		}

		[Token(Token = "0x6000078")]
		[Address(RVA = "0xB067", Offset = "0xB067", VA = "0xB067")]
		private void RemoveInsert()
		{
		}

		[Token(Token = "0x6000079")]
		[Address(RVA = "0xB068", Offset = "0xB068", VA = "0xB068")]
		private void SelectInsert()
		{
		}

		[Token(Token = "0x600007A")]
		[Address(RVA = "0xB069", Offset = "0xB069", VA = "0xB069")]
		private void InsertIntoLong()
		{
		}

		[Token(Token = "0x600007B")]
		[Address(RVA = "0xB06A", Offset = "0xB06A", VA = "0xB06A")]
		private void InsertIntoCross()
		{
		}

		[Token(Token = "0x600007C")]
		[Address(RVA = "0xB06B", Offset = "0xB06B", VA = "0xB06B")]
		private void Back()
		{
		}

		[Token(Token = "0x600007D")]
		[Address(RVA = "0xB06C", Offset = "0xB06C", VA = "0xB06C", Slot = "4")]
		protected virtual void SetPosition(Vector3 start, Vector3 end)
		{
		}

		[Token(Token = "0x600007E")]
		[Address(RVA = "0xB06D", Offset = "0xB06D", VA = "0xB06D")]
		private Vector3 QuadraticLerp(Vector3 start, Vector3 midpoint, Vector3 end, float interpolation)
		{
			return default;
		}

		[Token(Token = "0x600007F")]
		[Address(RVA = "0xAFC7", Offset = "0xAFC7", VA = "0xAFC7")]
		private Vector3 CubicLerp(Vector3 start, Vector3 midpointA, Vector3 midpointB, Vector3 end, float interpolation)
		{
			return default;
		}

		[Token(Token = "0x6000080")]
		[Address(RVA = "0xAFC3", Offset = "0xAFC3", VA = "0xAFC3")]
		[IteratorStateMachine(typeof(_003CCurvedMovementAnimation_003Ed__25))]
		private IEnumerator CurvedMovementAnimation(Vector3 Start, Vector3 midpointA, Vector3 midpointB, Vector3 End, Transform newParent, bool inserting, bool crossSection)
		{
			return null;
		}

		[Token(Token = "0x6000081")]
		[Address(RVA = "0xAFC2", Offset = "0xAFC2", VA = "0xAFC2")]
		[IteratorStateMachine(typeof(_003CRotateInsert_003Ed__26))]
		private IEnumerator RotateInsert(float angle)
		{
			return null;
		}

		[Token(Token = "0x6000082")]
		[Address(RVA = "0xB06E", Offset = "0xB06E", VA = "0xB06E")]
		public InsertableWaveguidesController()
		{
		}
	}
}
