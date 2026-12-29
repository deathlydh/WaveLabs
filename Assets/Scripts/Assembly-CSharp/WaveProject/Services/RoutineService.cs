using System;
using System.Collections;
using UnityEngine;

namespace WaveProject.Services
{
	public class RoutineService : MonoBehaviour, IService
	{
		private void Awake()
		{
		}

		public void WaitTime(float time, MonoBehaviour owner = null, Action callback = null)
		{
			MonoBehaviour target = owner == null ? this : owner;
			target.StartCoroutine(WaitForTime(time, callback));
		}

		private IEnumerator WaitForTime(float time, Action callback = null)
		{
			yield return new WaitForSeconds(time);
			callback?.Invoke();
		}
	}
}
