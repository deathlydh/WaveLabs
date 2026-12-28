using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace WaveProject.UI.View
{
	public abstract class AbstractView : MonoBehaviour, IView
	{
		public void Close([Optional] Action callback)
		{
		}

		public void Open([Optional] Action callback)
		{
		}

		public virtual void Init()
		{
		}

		protected AbstractView()
		{
		}
	}
}
