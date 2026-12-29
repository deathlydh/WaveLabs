using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace WaveProject.Interaction
{
	public class InsertInteractable : MoveBetweenPointsInteractable
	{
		public bool _removing;

		[field: SerializeField]
		public UnityEvent Clicked { get; protected set; }

		[SerializeField]
		public Transform _basePoint;

		public Transform _correctPoint;

		private Color _currentColor;

		private Tween _moveTween;

		public bool _buttonMode = true;

		public override void CustomUpdate(Vector2 delta)
		{
			if (_buttonMode)
			{
				Clicked?.Invoke();
				Debug.Log("I'm button");
				_buttonMode = false;
				return;
			}

			if (Input.GetMouseButton(0))
			{
				SetColor();
				UpdateDeltaDistance(delta);
				SetPosition(TotalDeltaDistance * Sensitivity);

				if (IsCorrectPlace())
				{
					FinishChanging();
					_buttonMode = true;
					SetColor();
				}
			}
		}

		public void ResetToDefault()
		{
			TotalDeltaDistance = 0f;
		}

		private void SetColor()
		{
			Color color = IsCorrectPlace() ? Color.green : Color.red;
			if (_buttonMode)
			{
				color = Color.cyan;
				color.a = 0.35f;
			}

			if (color != _currentColor)
			{
				_currentColor = color;
				if (Outline != null)
				{
					Outline.OutlineColor = _currentColor;
				}
			}
		}

		private bool IsCorrectPlace()
		{
			return _correctPoint != null && Mathf.Abs(_correctPoint.localPosition.z - transform.localPosition.z) <= 0.01f;
		}

		public void MoveUp(float moveDuration, TweenCallback callback)
		{
			_moveTween?.Kill();
			_moveTween = transform.DOMove(_rightPoint.position, moveDuration)
				.SetEase(Ease.InOutExpo)
				.OnComplete(callback);
		}

		public void MoveDown(float moveDuration)
		{
			MoveDown(moveDuration, null);
		}

		public void MoveDown(float moveDuration, TweenCallback callback)
		{
			_moveTween?.Kill();
			if (_basePoint == null)
			{
				callback?.Invoke();
				return;
			}

			_moveTween = transform.DOMove(_basePoint.position, moveDuration)
				.SetEase(Ease.InOutExpo)
				.OnComplete(callback);
		}

		private void OnDestroy()
		{
			_moveTween?.Kill();
			_moveTween = null;
		}
	}
}
