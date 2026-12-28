using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Services;
using WaveProject.Station;
using WaveProject.UserInput;

namespace WaveProject
{
	public class InsertableWaveguidesController : MonoBehaviour
	{
		[SerializeField]
		private Receiver _receiver;

		[SerializeField]
		private CarriageStation _carriageStation;

		[SerializeField]
		private InsertUIView _insertUiView;

		[SerializeField]
		private RemoveInsertUIView _removeInsertUIView;

		[Space]
		[SerializeField]
		private Transform _insertPosition;

		[SerializeField]
		private GameObject _movingBody;

		[SerializeField]
		[Space]
		private InteractableButton _selectWaveguidesButton;

		[SerializeField]
		[Space]
		private float _moveDuration;

		[SerializeField]
		private float _rotateDuration;

		[Space]
		[SerializeField]
		private Transform _midpointA;

		[SerializeField]
		private Transform _midpointB;

		private RoutineService _routines;

		private const float _UI_SHOW_WAIT_TIME = 1f;

		private InputController _inputController;

		private Vector3 currentPosition;

		private bool inserted;

		public void Init()
		{
		}

		private void RemoveInsert()
		{
		}

		private void SelectInsert()
		{
		}

		private void InsertIntoLong()
		{
		}

		private void InsertIntoCross()
		{
		}

		private void Back()
		{
		}

		protected virtual void SetPosition(Vector3 start, Vector3 end)
		{
		}

		private Vector3 QuadraticLerp(Vector3 start, Vector3 midpoint, Vector3 end, float interpolation)
		{
			return default;
		}

		private Vector3 CubicLerp(Vector3 start, Vector3 midpointA, Vector3 midpointB, Vector3 end, float interpolation)
		{
			return default;
		}

		private IEnumerator CurvedMovementAnimation(Vector3 Start, Vector3 midpointA, Vector3 midpointB, Vector3 End, Transform newParent, bool inserting, bool crossSection)
		{
			return null;
		}

		private IEnumerator RotateInsert(float angle)
		{
			return null;
		}

		public InsertableWaveguidesController()
		{
		}
	}
}
