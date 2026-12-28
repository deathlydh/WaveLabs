using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	public class InsertInteractable : MoveBetweenPointsInteractable
	{
		public bool _removing;

		[SerializeField]
		public Transform _basePoint;

		public Transform _correctPoint;

		private Color _currentColor;

		public bool _buttonMode;

		public UnityEvent Clicked
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public override void CustomUpdate(Vector2 delta)
		{
		}

		public void ResetToDefault()
		{
		}

		private void SetColor()
		{
		}

		private bool IsCorrectPlace()
		{
			return default;
		}

		public void MoveUp(float moveDuration, TweenCallback callback)
		{
		}

		public void MoveDown(float moveDuration)
		{
		}

		public InsertInteractable()
		{
		}
	}
}
