using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using WaveProject.Interaction;

namespace WaveProject.Station
{
	public class Receiver : MonoBehaviour
	{
		[SerializeField]
		[Min(0f)]
		public float _defaultScaleFactor;

		[Min(0f)]
		[SerializeField]
		private float _defaultMultiplierFactor;

		[SerializeField]
		private StateRotateInteractable _scaleMultiplierHandle;

		[SerializeField]
		private RotateInteractable _scaleFactorHandle;

		[SerializeField]
		private RotateInteractable _zeroOffsetHandle;

		[SerializeField]
		private Switcher _zeroSwitcher;

		[SerializeField]
		private Switcher _powerSwitcher;

		[SerializeField]
		private MeshRenderer _powerMeshRenderer;

		[SerializeField]
		private MeshRenderer _powerZeroOffsetMeshRenderer;

		[Space]
		[SerializeField]
		private TMP_Text _text;

		[SerializeField]
		private float _arrowAngleRange;

		[SerializeField]
		private Transform _arrow;

		[Space]
		[SerializeField]
		private Calculator calculator;

		private int _speedFactor;

		private float _speedToTarget;

		private float _maxScaleFactor;

		private float _maxMultiplierFactor;

		private float _startZeroOffsetFactor;

		private float _minZeroOffsetFactor;

		private float _maxZeroOffsetFactor;

		private bool _isEnable;

		private bool _multiplierIsEnabled;

		private bool _isZeroOffset;

		private float _zeroOffset;

		private float _result;

		public float PowerFactor
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float Frequency
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		private float CurrentTarget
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

		public void TogglePower(bool value)
		{
		}

		public void ToggleZeroSetter(bool value)
		{
		}

		public void SendPowerFactor(float power)
		{
		}

		public void SendFrequency(float frequency)
		{
		}

		private void Update()
		{
		}

		private IEnumerator AimForResultValue()
		{
			return null;
		}

		public Receiver()
		{
		}
	}
}
