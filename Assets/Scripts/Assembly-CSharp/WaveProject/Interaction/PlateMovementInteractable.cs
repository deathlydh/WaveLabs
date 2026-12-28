using UnityEngine;

namespace WaveProject.Interaction
{
	public class PlateMovementInteractable : MoveBetweenPointsInteractable
	{
		[SerializeField]
		private Transform _correctPoint;

		[SerializeField]
		private float _correctBuffer;

		private Color _currentColor;

		public Transform StartPoint
		{
			get
			{
				return null;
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

		public PlateMovementInteractable()
		{
		}
	}
}
