using DG.Tweening;
using UnityEngine;
using WaveProject.Interaction;
using WaveProject.Utility;

namespace WaveProject.Station.PlateLogic
{
	public class Plate : MonoBehaviour
	{
#pragma warning disable CS0414
		private Vector3 _defaultPosition;
#pragma warning restore CS0414

		private Vector3 _defaultLocalPosition;

		private Vector3 _defaultModelLocalPosition;

		private bool _defaultsCached;

		private Tween _moveTween;

		[field: SerializeField]
		public PlateMovementInteractable MovementInteractable { get; private set; }

		private void Awake()
		{
			EnsureDefaultsCached();
		}

		private void Start()
		{
			EnsureDefaultsCached();
		}

		private void EnsureDefaultsCached()
		{
			if (_defaultsCached)
			{
				return;
			}

			_defaultPosition = transform.position;
			_defaultLocalPosition = transform.localPosition;
			_defaultModelLocalPosition = (MovementInteractable != null && MovementInteractable.transform != transform)
				? MovementInteractable.transform.localPosition
				: Vector3.zero;
			_defaultsCached = true;
		}

		private void ResetToDefaultPose()
		{
			EnsureDefaultsCached();
			transform.localPosition = _defaultLocalPosition;
			if (MovementInteractable != null)
			{
				if (MovementInteractable.transform != transform)
				{
					MovementInteractable.transform.localPosition = _defaultModelLocalPosition;
				}
				MovementInteractable.ResetToDefault();
				if (MovementInteractable.Outline != null)
				{
					MovementInteractable.Deselect();
				}
			}
		}

		public void SetSize(float length, float thickness)
		{
			length = Utils.MillimetersToMeters(length);
			thickness = Utils.MillimetersToMeters(thickness);
			transform.localScale = new Vector3(1f, thickness, length);
		}

		public void Init()
		{
			MovementInteractable.Init();
			MovementInteractable.SetDefaultValue();
		}

		public void Hide()
		{
			_moveTween?.Kill();
			_moveTween = null;
			ResetToDefaultPose();
			gameObject.SetActive(false);
		}

		public void MoveToAntenna(float moveDuration, TweenCallback callback)
		{
			_moveTween?.Kill();
			ResetToDefaultPose();
			_moveTween = transform.DOMoveZ(MovementInteractable.StartPoint.position.z, moveDuration)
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
