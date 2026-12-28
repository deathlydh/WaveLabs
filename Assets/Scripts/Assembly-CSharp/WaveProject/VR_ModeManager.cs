using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
// Note: Unity's built-in com.unity.modules.vr auto-defines ENABLE_VR;
// WAVELABS_XR guards Unity.XR.Management until XR packages are re-enabled.
#if ENABLE_VR && WAVELABS_XR
using UnityEngine.XR.Management;
#endif

namespace WaveProject
{
	public class VR_ModeManager : MonoBehaviour
	{
		[SerializeField]
		private bool enableVR;

		[SerializeField]
		private Transform cameraOffset;

		[SerializeField]
		private UnityEvent vrOn;

		[SerializeField]
		private UnityEvent vrOff;

#if ENABLE_VR && WAVELABS_XR
		private XRLoader SelectedXRLoader;
#endif

		private static VR_ModeManager instance;

		public bool EnableVR
		{
			get
			{
				return default;
			}
		}

		public static VR_ModeManager Instance
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		public VR_ModeManager IsSessionExist()
		{
			return null;
		}

		private void Start()
		{
		}

		public void SwitchMode()
		{
		}

		public void StartXR(int loaderIndex)
		{
		}

		private IEnumerator StartXRCoroutine()
		{
			return null;
		}

		public void StopXR()
		{
		}

		public VR_ModeManager()
		{
		}
	}
}
