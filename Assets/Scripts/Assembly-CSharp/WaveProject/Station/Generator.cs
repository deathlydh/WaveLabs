using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	public class Generator : MonoBehaviour
	{
		[SerializeField]
		[Min(0f)]
		[Header("Frequency settings")]
		private float _defaultFrequency;

		[SerializeField]
		private RotateInteractable _frequencyHandle;

		[SerializeField]
		private TMP_Text _textFrequency;

		[Header("DB weakening settings")]
		[Min(0f)]
		[SerializeField]
		private float _defaultDBWeakening;

		[SerializeField]
		private RotateInteractable _DBWeakeningHandle;

		[SerializeField]
		private TMP_Text _textDBWeakening;

		[Header("Power settings")]
		[Min(0f)]
		[SerializeField]
		private float _defaultPower;

		[SerializeField]
		private Toggle _powerToggle;

		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[SerializeField]
		private RotateInteractable _powerHandle;

		[SerializeField]
		[Space]
		private Receiver _receiver;

		private float _minFrequency;

		private float _maxFrequency;

		private float _frequencyStep;

		private float _currentFrequency;

		private float _minDBWeakening;

		private float _maxDBWeakening;

		private float _DBWeakeningStep;

		private float _currentDBWeakening;

		private float _maxPower;

		private float _powerStep;

		private float _currentPower;

		private bool _isEnable;

		private bool DBhandleIsActive;

		public bool IsEnable
		{
			get
			{
				return default;
			}
		}

		private void OnValidate()
		{
		}

		public void Init(bool useExtraHandles)
		{
		}

		private void LoadData()
		{
		}

		private void Update()
		{
		}

		public void ToggleEnabling(bool value)
		{
		}

		private void SendData()
		{
		}

		public Generator()
		{
		}
	}
}
