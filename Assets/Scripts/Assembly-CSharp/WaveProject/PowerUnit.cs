using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.UserInput;

namespace WaveProject
{
	public class PowerUnit : MonoBehaviour
	{
		[SerializeField]
		private InfiniteRotateInteractable _rotatableAntenna;

		[SerializeField]
		private Toggle _powerToggle;

		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[SerializeField]
		private RotateInteractable _powerHandle;

		[Min(0f)]
		[SerializeField]
		private float _defaultPower;

		[Min(0f)]
		[SerializeField]
		private float _maxPower;

		[Min(0f)]
		[SerializeField]
		private float _minPower;

		[Space]
		[SerializeField]
		private TMP_Text _powerText;

		[Space]
		[SerializeField]
		private float _arrowAngleRange;

		[SerializeField]
		private Transform _arrow;

		[SerializeField]
		private int _arrowSpeedFactor;

		[SerializeField]
		private float _arrowSpeedToTarget;

		[Space]
		[SerializeField]
		private InteractableButton _wireChanger;

		[SerializeField]
		private ChangeWiresUIView _changeWireUiView;

		[SerializeField]
		private Lab4Calculation calculator;

		[SerializeField]
		[Space]
		public float animationTime;

		[SerializeField]
		public List<GameObject> GeneratorWirePath;

		[SerializeField]
		public List<GameObject> ReceiverWirePath;

		[SerializeField]
		public GameObject GeneratorWire;

		[SerializeField]
		public GameObject ReceiverWire;

		private Sequence _animationSequence;

		private bool _inProcess;

		private float _currentPower;

		private bool _isEnable;

		private float startPolarizationAngle;

		private float polarizationAngle;

		private InputController _inputController;

		public bool IsEnable
		{
			get
			{
				return default;
			}
		}

		public void Init()
		{
		}

		private void LoadData()
		{
		}

		public void Update()
		{
		}

		public void ToggleEnabling(bool value)
		{
		}

		public float GetRotation()
		{
			return default;
		}

		public float GetPolarizationAngle()
		{
			return default;
		}

		private IEnumerator AimForResultValue()
		{
			return null;
		}

		public void OpenChangeWiresMenu()
		{
		}

		private void ChangeWires()
		{
		}

		private void Cancel()
		{
		}

		public PowerUnit()
		{
		}
	}
}
