using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.UserInput;

namespace WaveProject.Interaction
{
	[Token(Token = "0x2000061")]
	[RequireComponent(typeof(Outline), typeof(Collider))]
	public abstract class Interactable : MonoBehaviour, IInputSubscriber, ISelectable
	{
		[Token(Token = "0x4000209")]
		[FieldOffset(Offset = "0x14")]
		protected float Sensitivity;

		[Token(Token = "0x400020A")]
		[FieldOffset(Offset = "0x18")]
		protected float TotalDeltaDistance;

		[Token(Token = "0x400020B")]
		[FieldOffset(Offset = "0x1C")]
		[CompilerGenerated]
		private Action m_ChangingFinished;

		[Token(Token = "0x17000041")]
		public Outline Outline
		{
			[Token(Token = "0x6000274")]
			[Address(RVA = "0xB1CE", Offset = "0xB1CE", VA = "0xB1CE")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000275")]
			[Address(RVA = "0xB1CF", Offset = "0xB1CF", VA = "0xB1CF")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000042")]
		protected float MaxTotalDeltaDistance
		{
			[Token(Token = "0x6000276")]
			[Address(RVA = "0xB1D0", Offset = "0xB1D0", VA = "0xB1D0")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000043")]
		public Transform Transform
		{
			[Token(Token = "0x600027C")]
			[Address(RVA = "0xB1D2", Offset = "0xB1D2", VA = "0xB1D2")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000044")]
		public virtual bool OneClickInteracting
		{
			[Token(Token = "0x600027D")]
			[Address(RVA = "0xB1D3", Offset = "0xB1D3", VA = "0xB1D3", Slot = "12")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x14000008")]
		public event Action ChangingFinished
		{
			[Token(Token = "0x6000277")]
			[Address(RVA = "0xAF35", Offset = "0xAF35", VA = "0xAF35", Slot = "4")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000278")]
			[Address(RVA = "0xAF36", Offset = "0xAF36", VA = "0xAF36", Slot = "5")]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Token(Token = "0x6000279")]
		[Address(RVA = "0xB1D1", Offset = "0xB1D1", VA = "0xB1D1")]
		protected void OnValidate()
		{
		}

		[Token(Token = "0x600027A")]
		[Address(RVA = "0xAF65", Offset = "0xAF65", VA = "0xAF65", Slot = "11")]
		public virtual void Init()
		{
		}

		[Token(Token = "0x600027B")]
		[Address(RVA = "0xAF60", Offset = "0xAF60", VA = "0xAF60")]
		private void LoadData()
		{
		}

		[Token(Token = "0x600027E")]
		[Address(RVA = "0xB1D4", Offset = "0xB1D4", VA = "0xB1D4", Slot = "13")]
		public virtual void Enable()
		{
		}

		[Token(Token = "0x600027F")]
		[Address(RVA = "0xB1D5", Offset = "0xB1D5", VA = "0xB1D5", Slot = "14")]
		public virtual void Disable()
		{
		}

		[Token(Token = "0x6000280")]
		public abstract void CustomUpdate(Vector2 delta);

		[Token(Token = "0x6000281")]
		[Address(RVA = "0xB1D6", Offset = "0xB1D6", VA = "0xB1D6", Slot = "16")]
		public virtual void Select()
		{
		}

		[Token(Token = "0x6000282")]
		[Address(RVA = "0xB1D7", Offset = "0xB1D7", VA = "0xB1D7", Slot = "17")]
		public virtual void Deselect()
		{
		}

		[Token(Token = "0x6000283")]
		[Address(RVA = "0xB1D8", Offset = "0xB1D8", VA = "0xB1D8", Slot = "18")]
		protected virtual void UpdateDeltaDistance(Vector2 delta)
		{
		}

		[Token(Token = "0x6000284")]
		[Address(RVA = "0xAF58", Offset = "0xAF58", VA = "0xAF58")]
		protected void FinishChanging()
		{
		}

		[Token(Token = "0x6000285")]
		[Address(RVA = "0xB1D9", Offset = "0xB1D9", VA = "0xB1D9")]
		protected Interactable()
		{
		}
	}
}
