using System.Collections;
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
#if ENABLE_VR && WAVELABS_XR
				return enableVR;
#else
				return false;
#endif
			}
		}

		public static VR_ModeManager Instance
		{
			get
			{
				if (instance == null)
				{
					instance = FindFirstObjectByType<VR_ModeManager>();
				}

				return instance;
			}
		}

		private void Awake()
		{
			if (IsSessionExist() != null)
			{
				Destroy(gameObject);
			}
			else
			{
				DontDestroyOnLoad(this);
			}
		}

		public VR_ModeManager IsSessionExist()
		{
			VR_ModeManager[] managers = FindObjectsByType<VR_ModeManager>(FindObjectsSortMode.None);
			for (int i = 0; i < managers.Length; i++)
			{
				if (managers[i] != this)
				{
					return managers[i];
				}
			}

			return null;
		}

		private void Start()
		{
			if (!EnableVR)
			{
				StopXR();
			}

			if (cameraOffset != null)
			{
				cameraOffset.localPosition = Vector3.zero;
			}
		}

		public void SwitchMode()
		{
			if (!EnableVR)
			{
				StartXR(0);
			}
			else
			{
				StopXR();
			}
		}

		public void StartXR(int loaderIndex)
		{
#if ENABLE_VR && WAVELABS_XR
			if (SelectedXRLoader == null)
			{
				SelectedXRLoader = XRGeneralSettings.Instance.Manager.activeLoaders[loaderIndex];
			}

			StartCoroutine(StartXRCoroutine());
#else
			enableVR = false;
			vrOff?.Invoke();
#endif
		}

		private IEnumerator StartXRCoroutine()
		{
#if ENABLE_VR && WAVELABS_XR
			if (!SelectedXRLoader.Initialize())
			{
				Debug.LogError("Error initializing selected loader");
				yield break;
			}

			yield return null;

			Debug.Log("Start XR Loader");
			if (!SelectedXRLoader.Start())
			{
				yield return null;
				Debug.LogError("Error starting selected loader");
				SelectedXRLoader.Deinitialize();
				yield break;
			}

			enableVR = true;
			vrOn?.Invoke();
#else
			yield break;
#endif
		}

		public void StopXR()
		{
#if ENABLE_VR && WAVELABS_XR
			if (SelectedXRLoader == null)
			{
				SelectedXRLoader = XRGeneralSettings.Instance.Manager.activeLoaders[0];
			}

			SelectedXRLoader.Stop();
			SelectedXRLoader.Deinitialize();
			enableVR = false;
			SelectedXRLoader = null;
			vrOff?.Invoke();
#else
			enableVR = false;
			vrOff?.Invoke();
#endif
		}
	}
}
