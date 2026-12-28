using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using WaveProject.UserInput;

namespace WaveProject
{
	public class HelpUIView : MonoBehaviour
	{
		[SerializeField]
		private Button _helpButton;

		[SerializeField]
		private Button _helpHideMenu;

		[SerializeField]
		private RectTransform _menu;

		[SerializeField]
		private float _xOpenedPosition;

		[SerializeField]
		private float _animationDuration;

		[SerializeField]
		private Ease _animationEase;

		private InputController _inputController;

		private float _xHidedPosition;

		private bool _opened;

		private bool _inProcess;

		private Sequence _animationSequence;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private IEnumerator Start()
		{
			return null;
		}

		private void exitButton()
		{
		}

		private void ToggleShowMenu()
		{
		}

		public HelpUIView()
		{
		}
	}
}
