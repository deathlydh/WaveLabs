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
			if (_backButton != null)
			{
				_backButton.onClick.AddListener(() => back?.Invoke());
			}

			if (_smoothButton != null)
			{
				_smoothButton.onClick.AddListener(() => chooseSmoothConnector?.Invoke());
			}

			if (_steppedButton != null)
			{
				_steppedButton.onClick.AddListener(() => chooseSteppedConnector?.Invoke());
			}
		}
	}
}
