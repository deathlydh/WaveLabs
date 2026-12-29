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

		[field: SerializeField]
		public PlateMovementInteractable MovementInteractable { get; private set; }

		private void Start()
		{
			_defaultPosition = transform.position;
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
			gameObject.SetActive(false);
		}

		public void MoveToAntenna(float moveDuration, TweenCallback callback)
		{
			transform.DOMoveZ(MovementInteractable.StartPoint.position.z, moveDuration)
				.SetEase(Ease.InOutExpo)
				.OnComplete(callback);
		}
	}
}
