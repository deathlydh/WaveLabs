using System;
using System.Runtime.InteropServices;

namespace WaveProject.UI.View
{
	internal interface IView
	{
		void Close([Optional] Action callback);

		void Open([Optional] Action callback);

		void Init();
	}
}
