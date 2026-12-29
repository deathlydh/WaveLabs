using UnityEngine;

namespace WaveProject.Interaction
{
	public class PlateMovementInteractable : MoveBetweenPointsInteractable
	{
		[SerializeField]
		private Transform _correctPoint;

		[SerializeField]
		private float _correctBuffer = 1f;

		private Color _currentColor;

		public Transform StartPoint => _leftPoint;

		public override void CustomUpdate(Vector2 delta)
		{
			if (Input.GetMouseButton(0))
			{
				UpdateDeltaDistance(delta);
				SetPosition(TotalDeltaDistance * Sensitivity);
				SetColor();

				if (IsCorrectPlace())
				{
					FinishChanging();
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
			if (color != _currentColor)
			{
				_currentColor = color;
				Outline.OutlineColor = _currentColor;
			}
		}

		private bool IsCorrectPlace()
		{
			return Mathf.Abs(_correctPoint.position.z - transform.position.z) <= _correctBuffer;
		}
	}
}
