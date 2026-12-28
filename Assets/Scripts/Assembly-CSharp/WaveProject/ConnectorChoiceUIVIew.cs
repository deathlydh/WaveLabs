using System;
using UnityEngine;
using UnityEngine.UI;

namespace WaveProject
{
	public class ConnectorChoiceUIVIew : MonoBehaviour
	{
		[SerializeField]
		private Button _backButton;

		[SerializeField]
		private Button _smoothButton;

		[SerializeField]
		private Button _steppedButton;

		public void Init(Action chooseSmoothConnector, Action chooseSteppedConnector, Action back)
		{
		}

		public ConnectorChoiceUIVIew()
		{
		}
	}
}
