using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject.UI
{
	[Token(Token = "0x200003D")]
	public class PlateUiView : MonoBehaviour
	{
		[Token(Token = "0x200003F")]
		[CompilerGenerated]
		private sealed class _003CWaitAllConfigured_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[Token(Token = "0x4000168")]
			[FieldOffset(Offset = "0x8")]
			private int _003C_003E1__state;

			[Token(Token = "0x4000169")]
			[FieldOffset(Offset = "0xC")]
			private object _003C_003E2__current;

			[Token(Token = "0x400016A")]
			[FieldOffset(Offset = "0x10")]
			public bool isMetal;

			[Token(Token = "0x400016B")]
			[FieldOffset(Offset = "0x14")]
			public PlateUiView _003C_003E4__this;

			[Token(Token = "0x17000021")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[Token(Token = "0x60001A1")]
				[Address(RVA = "0xB13E", Offset = "0xB13E", VA = "0xB13E", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current();
				}
			}

			[Token(Token = "0x17000022")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60001A3")]
				[Address(RVA = "0xB140", Offset = "0xB140", VA = "0xB140", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EIEnumerator_002Eget_Current();
				}
			}

			[Token(Token = "0x600019E")]
			[Address(RVA = "0xB13B", Offset = "0xB13B", VA = "0xB13B")]
			[DebuggerHidden]
			public _003CWaitAllConfigured_003Ed__29(int _003C_003E1__state)
			{
			}

			[Token(Token = "0x600019F")]
			[Address(RVA = "0xB13C", Offset = "0xB13C", VA = "0xB13C", Slot = "5")]
			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			[Token(Token = "0x60001A0")]
			[Address(RVA = "0xB13D", Offset = "0xB13D", VA = "0xB13D", Slot = "6")]
			private bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60001A1")]
			[Address(RVA = "0xB13E", Offset = "0xB13E", VA = "0xB13E", Slot = "4")]
			[DebuggerHidden]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002Eget_Current()
			{
				return null;
			}

			[Token(Token = "0x60001A2")]
			[Address(RVA = "0xB13F", Offset = "0xB13F", VA = "0xB13F", Slot = "8")]
			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}

			[Token(Token = "0x60001A3")]
			[Address(RVA = "0xB140", Offset = "0xB140", VA = "0xB140", Slot = "7")]
			[DebuggerHidden]
			private object System_002ECollections_002EIEnumerator_002Eget_Current()
			{
				return null;
			}
		}

		[Token(Token = "0x4000155")]
		[FieldOffset(Offset = "0x10")]
		[Space]
		[SerializeField]
		private Slider _lengthSlider;

		[Token(Token = "0x4000156")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private Slider _thicknessSlider;

		[Token(Token = "0x4000157")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private Slider _resistanceSlider;

		[Token(Token = "0x4000158")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		[Space]
		private TextMeshProUGUI _titleText;

		[Token(Token = "0x4000159")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		[Space]
		private TMP_InputField _lengthText;

		[Token(Token = "0x400015A")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private TMP_InputField _thicknessText;

		[Token(Token = "0x400015B")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private TMP_InputField _resistanceText;

		[Token(Token = "0x400015C")]
		[FieldOffset(Offset = "0x2C")]
		[Space]
		[SerializeField]
		private GameObject _resistance;

		[Token(Token = "0x400015D")]
		[FieldOffset(Offset = "0x30")]
		[Space]
		[SerializeField]
		private Button _backButton;

		[Token(Token = "0x400015E")]
		[FieldOffset(Offset = "0x34")]
		[SerializeField]
		private Button _createButton;

		[Token(Token = "0x400015F")]
		[FieldOffset(Offset = "0x38")]
		private bool _lengthConfigured;

		[Token(Token = "0x4000160")]
		[FieldOffset(Offset = "0x39")]
		private bool _thicknessConfigured;

		[Token(Token = "0x4000161")]
		[FieldOffset(Offset = "0x3A")]
		private bool _resistanceConfigured;

		[Token(Token = "0x4000162")]
		[FieldOffset(Offset = "0x3C")]
		[CompilerGenerated]
		private Action<float> m_LengthChanged;

		[Token(Token = "0x4000163")]
		[FieldOffset(Offset = "0x40")]
		[CompilerGenerated]
		private Action<float> m_ThicknessChanged;

		[Token(Token = "0x4000164")]
		[FieldOffset(Offset = "0x44")]
		[CompilerGenerated]
		private Action<float> m_ResistanceChanged;

		[Token(Token = "0x14000005")]
		public event Action<float> LengthChanged
		{
			[Token(Token = "0x6000187")]
			[Address(RVA = "0xAF26", Offset = "0xAF26", VA = "0xAF26")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000188")]
			[Address(RVA = "0xAF2C", Offset = "0xAF2C", VA = "0xAF2C")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x14000006")]
		public event Action<float> ThicknessChanged
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0xAF27", Offset = "0xAF27", VA = "0xAF27")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600018A")]
			[Address(RVA = "0xAF2D", Offset = "0xAF2D", VA = "0xAF2D")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x14000007")]
		public event Action<float> ResistanceChanged
		{
			[Token(Token = "0x600018B")]
			[Address(RVA = "0xAF28", Offset = "0xAF28", VA = "0xAF28")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600018C")]
			[Address(RVA = "0xAF2E", Offset = "0xAF2E", VA = "0xAF2E")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x600018D")]
		[Address(RVA = "0xAF23", Offset = "0xAF23", VA = "0xAF23")]
		public void Init(Action create, Action back, float lengthMinValue, float lengthMaxValue, float thicknessMinValue, float thicknessMaxValue, float resistanceMinValue, float resistanceMaxValue)
		{
		}

		[Token(Token = "0x600018E")]
		[Address(RVA = "0xB014", Offset = "0xB014", VA = "0xB014")]
		private void ChangeLength(float value)
		{
		}

		[Token(Token = "0x600018F")]
		[Address(RVA = "0xB015", Offset = "0xB015", VA = "0xB015")]
		private void ChangeThickness(float time)
		{
		}

		[Token(Token = "0x6000190")]
		[Address(RVA = "0xB016", Offset = "0xB016", VA = "0xB016")]
		private void ChangeResistance(float time)
		{
		}

		[Token(Token = "0x6000191")]
		[Address(RVA = "0xB011", Offset = "0xB011", VA = "0xB011")]
		private static float ChangeParameter(TMP_InputField text, float value)
		{
			return default;
		}

		[Token(Token = "0x6000192")]
		[Address(RVA = "0xAF37", Offset = "0xAF37", VA = "0xAF37")]
		public void SelectMetalPlate()
		{
		}

		[Token(Token = "0x6000193")]
		[Address(RVA = "0xAF38", Offset = "0xAF38", VA = "0xAF38")]
		public void SelectDielectricPlate()
		{
		}

		[Token(Token = "0x6000194")]
		[Address(RVA = "0xB012", Offset = "0xB012", VA = "0xB012")]
		[IteratorStateMachine(typeof(_003CWaitAllConfigured_003Ed__29))]
		private IEnumerator WaitAllConfigured(bool isMetal)
		{
			return null;
		}

		[Token(Token = "0x6000195")]
		[Address(RVA = "0xB132", Offset = "0xB132", VA = "0xB132")]
		public PlateUiView()
		{
		}
	}
}
