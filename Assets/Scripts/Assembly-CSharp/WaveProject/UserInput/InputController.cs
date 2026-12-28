using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;

namespace WaveProject.UserInput
{
	[Token(Token = "0x2000033")]
	public class InputController : MonoBehaviour, IService
	{
		[Token(Token = "0x400011C")]
		[FieldOffset(Offset = "0x10")]
		private readonly List<IInputSubscriber> _infiniteSubscribers;

		[Token(Token = "0x400011D")]
		[FieldOffset(Offset = "0x14")]
		private CameraDirectionSetter _cameraDirectionSetter;

		[Token(Token = "0x400011E")]
		[FieldOffset(Offset = "0x18")]
		private IInputSubscriber _currentSubscriber;

		[Token(Token = "0x400011F")]
		[FieldOffset(Offset = "0x1C")]
		private ISelectable _currentPotentialSubscriber;

		[Token(Token = "0x4000120")]
		[FieldOffset(Offset = "0x20")]
		private Vector2 _previousMousePosition;

		[Token(Token = "0x4000121")]
		[FieldOffset(Offset = "0x28")]
		private Camera _camera;

		[Token(Token = "0x4000122")]
		private const float _RAYCAST_DISTANCE = 1000f;

		[Token(Token = "0x17000015")]
		private static Vector2 CurrentMousePosition
		{
			[Token(Token = "0x6000131")]
			[Address(RVA = "0xAFEF", Offset = "0xAFEF", VA = "0xAFEF")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000016")]
		private static Vector2 Delta
		{
			[Token(Token = "0x6000132")]
			[Address(RVA = "0xAFEE", Offset = "0xAFEE", VA = "0xAFEE")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000017")]
		public bool IsUserInputBlocked
		{
			[Token(Token = "0x6000133")]
			[Address(RVA = "0xB0F5", Offset = "0xB0F5", VA = "0xB0F5")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000134")]
			[Address(RVA = "0xB0F6", Offset = "0xB0F6", VA = "0xB0F6")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000018")]
		public bool IsMovementBlocked
		{
			[Token(Token = "0x6000135")]
			[Address(RVA = "0xB0F7", Offset = "0xB0F7", VA = "0xB0F7")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6000136")]
			[Address(RVA = "0xB0F8", Offset = "0xB0F8", VA = "0xB0F8")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x6000137")]
		[Address(RVA = "0xB0F9", Offset = "0xB0F9", VA = "0xB0F9")]
		private void Update()
		{
		}

		[Token(Token = "0x6000138")]
		[Address(RVA = "0xAFA1", Offset = "0xAFA1", VA = "0xAFA1")]
		public void SetCamera(Camera cam)
		{
		}

		[Token(Token = "0x6000139")]
		[Address(RVA = "0xAFA2", Offset = "0xAFA2", VA = "0xAFA2")]
		public void SetCameraDirectionMover(CameraDirectionSetter cameraDirectionSetter)
		{
		}

		[Token(Token = "0x600013A")]
		[Address(RVA = "0xAFA3", Offset = "0xAFA3", VA = "0xAFA3")]
		public void SetFovChanger(FovChanger fovChanger)
		{
		}

		[Token(Token = "0x600013B")]
		[Address(RVA = "0xAFA4", Offset = "0xAFA4", VA = "0xAFA4")]
		public void SetCameraMover(CameraMover cameraMover)
		{
		}

		[Token(Token = "0x600013C")]
		[Address(RVA = "0xAF34", Offset = "0xAF34", VA = "0xAF34")]
		public void ExternSubscribe(IInputSubscriber externSubscriber)
		{
		}

		[Token(Token = "0x600013D")]
		[Address(RVA = "0xAF2F", Offset = "0xAF2F", VA = "0xAF2F")]
		public void BlockUserInput(bool value)
		{
		}

		[Token(Token = "0x600013E")]
		[Address(RVA = "0xAF57", Offset = "0xAF57", VA = "0xAF57")]
		public void BlockMovement(bool value)
		{
		}

		[Token(Token = "0x600013F")]
		[Address(RVA = "0xAFEB", Offset = "0xAFEB", VA = "0xAFEB")]
		private void CustomUpdate()
		{
		}

		[Token(Token = "0x6000140")]
		[Address(RVA = "0xAFEC", Offset = "0xAFEC", VA = "0xAFEC")]
		private void FindOutliner()
		{
		}

		[Token(Token = "0x6000141")]
		[Address(RVA = "0xAFC5", Offset = "0xAFC5", VA = "0xAFC5")]
		private void ClearOutline()
		{
		}

		[Token(Token = "0x6000142")]
		[Address(RVA = "0xAFCE", Offset = "0xAFCE", VA = "0xAFCE")]
		private void SetOutline(ISelectable selectable)
		{
		}

		[Token(Token = "0x6000143")]
		[Address(RVA = "0xAFED", Offset = "0xAFED", VA = "0xAFED")]
		private void TrySubscribe()
		{
		}

		[Token(Token = "0x6000144")]
		[Address(RVA = "0xAFAD", Offset = "0xAFAD", VA = "0xAFAD")]
		private void Subscribe(IInputSubscriber subscriber)
		{
		}

		[Token(Token = "0x6000145")]
		[Address(RVA = "0xAFC4", Offset = "0xAFC4", VA = "0xAFC4")]
		private void ReturnToCameraHandler()
		{
		}

		[Token(Token = "0x6000146")]
		[Address(RVA = "0xB0FA", Offset = "0xB0FA", VA = "0xB0FA")]
		public InputController()
		{
		}
	}
}
