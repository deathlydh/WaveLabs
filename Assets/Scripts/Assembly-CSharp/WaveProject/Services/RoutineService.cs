using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace WaveProject.Services
{
	public class RoutineService : MonoBehaviour, IService
	{
		private void Awake()
		{
		}

		public void WaitTime(float time, [Optional] MonoBehaviour owner, [Optional] Action callback)
		{
		}

		private IEnumerator WaitForTime(float time, [Optional] Action callback)
		{
			return null;
		}

		public RoutineService()
		{
		}
	}
}
