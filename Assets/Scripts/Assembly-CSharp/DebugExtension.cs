using System;
using System.Reflection;
using UnityEngine;

public static class DebugExtension
{
	public static void DebugPoint(Vector3 position, Color color, float scale = 1f, float duration = 0f, bool depthTest = true)
	{
		color = (color == default(Color)) ? Color.white : color;

		Debug.DrawRay(position + (Vector3.up * (scale * 0.5f)), -Vector3.up * scale, color, duration, depthTest);
		Debug.DrawRay(position + (Vector3.right * (scale * 0.5f)), -Vector3.right * scale, color, duration, depthTest);
		Debug.DrawRay(position + (Vector3.forward * (scale * 0.5f)), -Vector3.forward * scale, color, duration, depthTest);
	}

	public static void DebugPoint(Vector3 position, float scale = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugPoint(position, Color.white, scale, duration, depthTest);
	}

	public static void DebugBounds(Bounds bounds, Color color, float duration = 0f, bool depthTest = true)
	{
		Vector3 center = bounds.center;

		float x = bounds.extents.x;
		float y = bounds.extents.y;
		float z = bounds.extents.z;

		Vector3 ruf = center + new Vector3(x, y, z);
		Vector3 rub = center + new Vector3(x, y, -z);
		Vector3 luf = center + new Vector3(-x, y, z);
		Vector3 lub = center + new Vector3(-x, y, -z);

		Vector3 rdf = center + new Vector3(x, -y, z);
		Vector3 rdb = center + new Vector3(x, -y, -z);
		Vector3 lfd = center + new Vector3(-x, -y, z);
		Vector3 lbd = center + new Vector3(-x, -y, -z);

		Debug.DrawLine(ruf, luf, color, duration, depthTest);
		Debug.DrawLine(ruf, rub, color, duration, depthTest);
		Debug.DrawLine(luf, lub, color, duration, depthTest);
		Debug.DrawLine(rub, lub, color, duration, depthTest);

		Debug.DrawLine(ruf, rdf, color, duration, depthTest);
		Debug.DrawLine(rub, rdb, color, duration, depthTest);
		Debug.DrawLine(luf, lfd, color, duration, depthTest);
		Debug.DrawLine(lub, lbd, color, duration, depthTest);

		Debug.DrawLine(rdf, lfd, color, duration, depthTest);
		Debug.DrawLine(rdf, rdb, color, duration, depthTest);
		Debug.DrawLine(lfd, lbd, color, duration, depthTest);
		Debug.DrawLine(lbd, rdb, color, duration, depthTest);
	}

	public static void DebugBounds(Bounds bounds, float duration = 0f, bool depthTest = true)
	{
		DebugBounds(bounds, Color.white, duration, depthTest);
	}

	public static void DebugLocalCube(Transform transform, Vector3 size, Color color, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		Vector3 lbb = transform.TransformPoint(center + ((-size) * 0.5f));
		Vector3 rbb = transform.TransformPoint(center + (new Vector3(size.x, -size.y, -size.z) * 0.5f));

		Vector3 lbf = transform.TransformPoint(center + (new Vector3(size.x, -size.y, size.z) * 0.5f));
		Vector3 rbf = transform.TransformPoint(center + (new Vector3(-size.x, -size.y, size.z) * 0.5f));

		Vector3 lub = transform.TransformPoint(center + (new Vector3(-size.x, size.y, -size.z) * 0.5f));
		Vector3 rub = transform.TransformPoint(center + (new Vector3(size.x, size.y, -size.z) * 0.5f));

		Vector3 luf = transform.TransformPoint(center + ((size) * 0.5f));
		Vector3 ruf = transform.TransformPoint(center + (new Vector3(-size.x, size.y, size.z) * 0.5f));

		Debug.DrawLine(lbb, rbb, color, duration, depthTest);
		Debug.DrawLine(rbb, lbf, color, duration, depthTest);
		Debug.DrawLine(lbf, rbf, color, duration, depthTest);
		Debug.DrawLine(rbf, lbb, color, duration, depthTest);

		Debug.DrawLine(lub, rub, color, duration, depthTest);
		Debug.DrawLine(rub, luf, color, duration, depthTest);
		Debug.DrawLine(luf, ruf, color, duration, depthTest);
		Debug.DrawLine(ruf, lub, color, duration, depthTest);

		Debug.DrawLine(lbb, lub, color, duration, depthTest);
		Debug.DrawLine(rbb, rub, color, duration, depthTest);
		Debug.DrawLine(lbf, luf, color, duration, depthTest);
		Debug.DrawLine(rbf, ruf, color, duration, depthTest);
	}

	public static void DebugLocalCube(Transform transform, Vector3 size, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		DebugLocalCube(transform, size, Color.white, center, duration, depthTest);
	}

	public static void DebugLocalCube(Matrix4x4 space, Vector3 size, Color color, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		color = (color == default(Color)) ? Color.white : color;

		Vector3 lbb = space.MultiplyPoint3x4(center + ((-size) * 0.5f));
		Vector3 rbb = space.MultiplyPoint3x4(center + (new Vector3(size.x, -size.y, -size.z) * 0.5f));

		Vector3 lbf = space.MultiplyPoint3x4(center + (new Vector3(size.x, -size.y, size.z) * 0.5f));
		Vector3 rbf = space.MultiplyPoint3x4(center + (new Vector3(-size.x, -size.y, size.z) * 0.5f));

		Vector3 lub = space.MultiplyPoint3x4(center + (new Vector3(-size.x, size.y, -size.z) * 0.5f));
		Vector3 rub = space.MultiplyPoint3x4(center + (new Vector3(size.x, size.y, -size.z) * 0.5f));

		Vector3 luf = space.MultiplyPoint3x4(center + ((size) * 0.5f));
		Vector3 ruf = space.MultiplyPoint3x4(center + (new Vector3(-size.x, size.y, size.z) * 0.5f));

		Debug.DrawLine(lbb, rbb, color, duration, depthTest);
		Debug.DrawLine(rbb, lbf, color, duration, depthTest);
		Debug.DrawLine(lbf, rbf, color, duration, depthTest);
		Debug.DrawLine(rbf, lbb, color, duration, depthTest);

		Debug.DrawLine(lub, rub, color, duration, depthTest);
		Debug.DrawLine(rub, luf, color, duration, depthTest);
		Debug.DrawLine(luf, ruf, color, duration, depthTest);
		Debug.DrawLine(ruf, lub, color, duration, depthTest);

		Debug.DrawLine(lbb, lub, color, duration, depthTest);
		Debug.DrawLine(rbb, rub, color, duration, depthTest);
		Debug.DrawLine(lbf, luf, color, duration, depthTest);
		Debug.DrawLine(rbf, ruf, color, duration, depthTest);
	}

	public static void DebugLocalCube(Matrix4x4 space, Vector3 size, Vector3 center = default(Vector3), float duration = 0f, bool depthTest = true)
	{
		DebugLocalCube(space, size, Color.white, center, duration, depthTest);
	}

	public static void DebugCircle(Vector3 position, Vector3 up, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		Vector3 _up = up.normalized * radius;
		Vector3 _forward = Vector3.Slerp(_up, -_up, 0.5f);
		Vector3 _right = Vector3.Cross(_up, _forward).normalized * radius;

		Matrix4x4 matrix = new Matrix4x4();

		matrix[0] = _right.x;
		matrix[1] = _right.y;
		matrix[2] = _right.z;

		matrix[4] = _up.x;
		matrix[5] = _up.y;
		matrix[6] = _up.z;

		matrix[8] = _forward.x;
		matrix[9] = _forward.y;
		matrix[10] = _forward.z;

		Vector3 _lastPoint = position + matrix.MultiplyPoint3x4(new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)));
		Vector3 _nextPoint = Vector3.zero;

		color = (color == default(Color)) ? Color.white : color;

		for (int i = 0; i < 91; i++)
		{
			_nextPoint.x = Mathf.Cos((i * 4) * Mathf.Deg2Rad);
			_nextPoint.z = Mathf.Sin((i * 4) * Mathf.Deg2Rad);
			_nextPoint.y = 0;

			_nextPoint = position + matrix.MultiplyPoint3x4(_nextPoint);

			Debug.DrawLine(_lastPoint, _nextPoint, color, duration, depthTest);
			_lastPoint = _nextPoint;
		}
	}

	public static void DebugCircle(Vector3 position, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugCircle(position, Vector3.up, color, radius, duration, depthTest);
	}

	public static void DebugCircle(Vector3 position, Vector3 up, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugCircle(position, up, Color.white, radius, duration, depthTest);
	}

	public static void DebugCircle(Vector3 position, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugCircle(position, Vector3.up, Color.white, radius, duration, depthTest);
	}

	public static void DebugWireSphere(Vector3 position, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		float angle = 10.0f;

		Vector3 x = new Vector3(position.x, position.y + radius * Mathf.Sin(0), position.z + radius * Mathf.Cos(0));
		Vector3 y = new Vector3(position.x + radius * Mathf.Cos(0), position.y, position.z + radius * Mathf.Sin(0));
		Vector3 z = new Vector3(position.x + radius * Mathf.Cos(0), position.y + radius * Mathf.Sin(0), position.z);

		Vector3 new_x;
		Vector3 new_y;
		Vector3 new_z;

		for (int i = 1; i < 37; i++)
		{
			new_x = new Vector3(position.x, position.y + radius * Mathf.Sin(angle * i * Mathf.Deg2Rad), position.z + radius * Mathf.Cos(angle * i * Mathf.Deg2Rad));
			new_y = new Vector3(position.x + radius * Mathf.Cos(angle * i * Mathf.Deg2Rad), position.y, position.z + radius * Mathf.Sin(angle * i * Mathf.Deg2Rad));
			new_z = new Vector3(position.x + radius * Mathf.Cos(angle * i * Mathf.Deg2Rad), position.y + radius * Mathf.Sin(angle * i * Mathf.Deg2Rad), position.z);

			Debug.DrawLine(x, new_x, color, duration, depthTest);
			Debug.DrawLine(y, new_y, color, duration, depthTest);
			Debug.DrawLine(z, new_z, color, duration, depthTest);

			x = new_x;
			y = new_y;
			z = new_z;
		}
	}

	public static void DebugWireSphere(Vector3 position, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugWireSphere(position, Color.white, radius, duration, depthTest);
	}

	public static void DebugCylinder(Vector3 start, Vector3 end, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		Vector3 up = (end - start).normalized * radius;
		Vector3 forward = Vector3.Slerp(up, -up, 0.5f);
		Vector3 right = Vector3.Cross(up, forward).normalized * radius;

		DebugCircle(start, up, color, radius, duration, depthTest);
		DebugCircle(end, -up, color, radius, duration, depthTest);
		DebugCircle((start + end) * 0.5f, up, color, radius, duration, depthTest);

		Debug.DrawLine(start + right, end + right, color, duration, depthTest);
		Debug.DrawLine(start - right, end - right, color, duration, depthTest);

		Debug.DrawLine(start + forward, end + forward, color, duration, depthTest);
		Debug.DrawLine(start - forward, end - forward, color, duration, depthTest);

		Debug.DrawLine(start - right, start + right, color, duration, depthTest);
		Debug.DrawLine(start - forward, start + forward, color, duration, depthTest);

		Debug.DrawLine(end - right, end + right, color, duration, depthTest);
		Debug.DrawLine(end - forward, end + forward, color, duration, depthTest);
	}

	public static void DebugCylinder(Vector3 start, Vector3 end, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugCylinder(start, end, Color.white, radius, duration, depthTest);
	}

	public static void DebugCone(Vector3 position, Vector3 direction, Color color, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		float length = direction.magnitude;

		Vector3 _forwardDirection = direction;
		Vector3 _upDirection = Vector3.Slerp(_forwardDirection, -_forwardDirection, 0.5f);
		Vector3 _rightDirection = Vector3.Cross(_forwardDirection, _upDirection).normalized * length;

		direction = direction.normalized;

		Vector3 slerpedVector = Vector3.Slerp(_forwardDirection, _upDirection, angle / 90.0f);

		float dist;
		Plane farPlane = new Plane(-direction, position + _forwardDirection);
		Ray distRay = new Ray(position, slerpedVector);

		farPlane.Raycast(distRay, out dist);

		Debug.DrawRay(position, slerpedVector.normalized * dist, color, duration, depthTest);
		Debug.DrawRay(position, Vector3.Slerp(_forwardDirection, -_upDirection, angle / 90.0f).normalized * dist, color, duration, depthTest);
		Debug.DrawRay(position, Vector3.Slerp(_forwardDirection, _rightDirection, angle / 90.0f).normalized * dist, color, duration, depthTest);
		Debug.DrawRay(position, Vector3.Slerp(_forwardDirection, -_rightDirection, angle / 90.0f).normalized * dist, color, duration, depthTest);

		DebugCircle(position + _forwardDirection, direction, color, (_forwardDirection - (slerpedVector.normalized * dist)).magnitude, duration, depthTest);
		DebugCircle(position + (_forwardDirection * 0.5f), direction, color, ((_forwardDirection * 0.5f) - (slerpedVector.normalized * (dist * 0.5f))).magnitude, duration, depthTest);
	}

	public static void DebugCone(Vector3 position, Vector3 direction, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		DebugCone(position, direction, Color.white, angle, duration, depthTest);
	}

	public static void DebugCone(Vector3 position, Color color, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		DebugCone(position, Vector3.up, color, angle, duration, depthTest);
	}

	public static void DebugCone(Vector3 position, float angle = 45f, float duration = 0f, bool depthTest = true)
	{
		DebugCone(position, Vector3.up, Color.white, angle, duration, depthTest);
	}

	public static void DebugArrow(Vector3 position, Vector3 direction, Color color, float duration = 0f, bool depthTest = true)
	{
		Debug.DrawRay(position, direction, color, duration, depthTest);
		DebugCone(position + direction, -direction * 0.333f, color, 15, duration, depthTest);
	}

	public static void DebugArrow(Vector3 position, Vector3 direction, float duration = 0f, bool depthTest = true)
	{
		DebugArrow(position, direction, Color.white, duration, depthTest);
	}

	public static void DebugCapsule(Vector3 start, Vector3 end, Color color, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		Vector3 up = (end - start).normalized * radius;
		Vector3 forward = Vector3.Slerp(up, -up, 0.5f);
		Vector3 right = Vector3.Cross(up, forward).normalized * radius;

		float height = (start - end).magnitude;
		float sideLength = Mathf.Max(0, (height * 0.5f) - radius);
		Vector3 middle = (end + start) * 0.5f;

		start = middle + ((start - middle).normalized * sideLength);
		end = middle + ((end - middle).normalized * sideLength);

		DebugCircle(start, up, color, radius, duration, depthTest);
		DebugCircle(end, -up, color, radius, duration, depthTest);

		Debug.DrawLine(start + right, end + right, color, duration, depthTest);
		Debug.DrawLine(start - right, end - right, color, duration, depthTest);

		Debug.DrawLine(start + forward, end + forward, color, duration, depthTest);
		Debug.DrawLine(start - forward, end - forward, color, duration, depthTest);

		for (int i = 1; i < 26; i++)
		{
			Debug.DrawLine(Vector3.Slerp(right, -up, i / 25.0f) + start, Vector3.Slerp(right, -up, (i - 1) / 25.0f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-right, -up, i / 25.0f) + start, Vector3.Slerp(-right, -up, (i - 1) / 25.0f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(forward, -up, i / 25.0f) + start, Vector3.Slerp(forward, -up, (i - 1) / 25.0f) + start, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-forward, -up, i / 25.0f) + start, Vector3.Slerp(-forward, -up, (i - 1) / 25.0f) + start, color, duration, depthTest);

			Debug.DrawLine(Vector3.Slerp(right, up, i / 25.0f) + end, Vector3.Slerp(right, up, (i - 1) / 25.0f) + end, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-right, up, i / 25.0f) + end, Vector3.Slerp(-right, up, (i - 1) / 25.0f) + end, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(forward, up, i / 25.0f) + end, Vector3.Slerp(forward, up, (i - 1) / 25.0f) + end, color, duration, depthTest);
			Debug.DrawLine(Vector3.Slerp(-forward, up, i / 25.0f) + end, Vector3.Slerp(-forward, up, (i - 1) / 25.0f) + end, color, duration, depthTest);
		}
	}

	public static void DebugCapsule(Vector3 start, Vector3 end, float radius = 1f, float duration = 0f, bool depthTest = true)
	{
		DebugCapsule(start, end, Color.white, radius, duration, depthTest);
	}

	public static void DrawPoint(Vector3 position, Color color, float scale = 1f)
	{
		Color oldColor = Gizmos.color;

		Gizmos.color = color;
		Gizmos.DrawRay(position + (Vector3.up * (scale * 0.5f)), -Vector3.up * scale);
		Gizmos.DrawRay(position + (Vector3.right * (scale * 0.5f)), -Vector3.right * scale);
		Gizmos.DrawRay(position + (Vector3.forward * (scale * 0.5f)), -Vector3.forward * scale);

		Gizmos.color = oldColor;
	}

	public static void DrawPoint(Vector3 position, float scale = 1f)
	{
		DrawPoint(position, Color.white, scale);
	}

	public static void DrawBounds(Bounds bounds, Color color)
	{
		Vector3 center = bounds.center;

		float x = bounds.extents.x;
		float y = bounds.extents.y;
		float z = bounds.extents.z;

		Vector3 ruf = center + new Vector3(x, y, z);
		Vector3 rub = center + new Vector3(x, y, -z);
		Vector3 luf = center + new Vector3(-x, y, z);
		Vector3 lub = center + new Vector3(-x, y, -z);

		Vector3 rdf = center + new Vector3(x, -y, z);
		Vector3 rdb = center + new Vector3(x, -y, -z);
		Vector3 lfd = center + new Vector3(-x, -y, z);
		Vector3 lbd = center + new Vector3(-x, -y, -z);

		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		Gizmos.DrawLine(ruf, luf);
		Gizmos.DrawLine(ruf, rub);
		Gizmos.DrawLine(luf, lub);
		Gizmos.DrawLine(rub, lub);

		Gizmos.DrawLine(ruf, rdf);
		Gizmos.DrawLine(rub, rdb);
		Gizmos.DrawLine(luf, lfd);
		Gizmos.DrawLine(lub, lbd);

		Gizmos.DrawLine(rdf, lfd);
		Gizmos.DrawLine(rdf, rdb);
		Gizmos.DrawLine(lfd, lbd);
		Gizmos.DrawLine(lbd, rdb);

		Gizmos.color = oldColor;
	}

	public static void DrawBounds(Bounds bounds)
	{
		DrawBounds(bounds, Color.white);
	}

	public static void DrawLocalCube(Transform transform, Vector3 size, Color color, Vector3 center = default(Vector3))
	{
		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		Vector3 lbb = transform.TransformPoint(center + ((-size) * 0.5f));
		Vector3 rbb = transform.TransformPoint(center + (new Vector3(size.x, -size.y, -size.z) * 0.5f));

		Vector3 lbf = transform.TransformPoint(center + (new Vector3(size.x, -size.y, size.z) * 0.5f));
		Vector3 rbf = transform.TransformPoint(center + (new Vector3(-size.x, -size.y, size.z) * 0.5f));

		Vector3 lub = transform.TransformPoint(center + (new Vector3(-size.x, size.y, -size.z) * 0.5f));
		Vector3 rub = transform.TransformPoint(center + (new Vector3(size.x, size.y, -size.z) * 0.5f));

		Vector3 luf = transform.TransformPoint(center + ((size) * 0.5f));
		Vector3 ruf = transform.TransformPoint(center + (new Vector3(-size.x, size.y, size.z) * 0.5f));

		Gizmos.DrawLine(lbb, rbb);
		Gizmos.DrawLine(rbb, lbf);
		Gizmos.DrawLine(lbf, rbf);
		Gizmos.DrawLine(rbf, lbb);

		Gizmos.DrawLine(lub, rub);
		Gizmos.DrawLine(rub, luf);
		Gizmos.DrawLine(luf, ruf);
		Gizmos.DrawLine(ruf, lub);

		Gizmos.DrawLine(lbb, lub);
		Gizmos.DrawLine(rbb, rub);
		Gizmos.DrawLine(lbf, luf);
		Gizmos.DrawLine(rbf, ruf);

		Gizmos.color = oldColor;
	}

	public static void DrawLocalCube(Transform transform, Vector3 size, Vector3 center = default(Vector3))
	{
		DrawLocalCube(transform, size, Color.white, center);
	}

	public static void DrawLocalCube(Matrix4x4 space, Vector3 size, Color color, Vector3 center = default(Vector3))
	{
		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		Vector3 lbb = space.MultiplyPoint3x4(center + ((-size) * 0.5f));
		Vector3 rbb = space.MultiplyPoint3x4(center + (new Vector3(size.x, -size.y, -size.z) * 0.5f));

		Vector3 lbf = space.MultiplyPoint3x4(center + (new Vector3(size.x, -size.y, size.z) * 0.5f));
		Vector3 rbf = space.MultiplyPoint3x4(center + (new Vector3(-size.x, -size.y, size.z) * 0.5f));

		Vector3 lub = space.MultiplyPoint3x4(center + (new Vector3(-size.x, size.y, -size.z) * 0.5f));
		Vector3 rub = space.MultiplyPoint3x4(center + (new Vector3(size.x, size.y, -size.z) * 0.5f));

		Vector3 luf = space.MultiplyPoint3x4(center + ((size) * 0.5f));
		Vector3 ruf = space.MultiplyPoint3x4(center + (new Vector3(-size.x, size.y, size.z) * 0.5f));

		Gizmos.DrawLine(lbb, rbb);
		Gizmos.DrawLine(rbb, lbf);
		Gizmos.DrawLine(lbf, rbf);
		Gizmos.DrawLine(rbf, lbb);

		Gizmos.DrawLine(lub, rub);
		Gizmos.DrawLine(rub, luf);
		Gizmos.DrawLine(luf, ruf);
		Gizmos.DrawLine(ruf, lub);

		Gizmos.DrawLine(lbb, lub);
		Gizmos.DrawLine(rbb, rub);
		Gizmos.DrawLine(lbf, luf);
		Gizmos.DrawLine(rbf, ruf);

		Gizmos.color = oldColor;
	}

	public static void DrawLocalCube(Matrix4x4 space, Vector3 size, Vector3 center = default(Vector3))
	{
		DrawLocalCube(space, size, Color.white, center);
	}

	public static void DrawCircle(Vector3 position, Vector3 up, Color color, float radius = 1f)
	{
		Vector3 _up = up.normalized * radius;
		Vector3 _forward = Vector3.Slerp(_up, -_up, 0.5f);
		Vector3 _right = Vector3.Cross(_up, _forward).normalized * radius;

		Matrix4x4 matrix = new Matrix4x4();

		matrix[0] = _right.x;
		matrix[1] = _right.y;
		matrix[2] = _right.z;

		matrix[4] = _up.x;
		matrix[5] = _up.y;
		matrix[6] = _up.z;

		matrix[8] = _forward.x;
		matrix[9] = _forward.y;
		matrix[10] = _forward.z;

		Vector3 _lastPoint = position + matrix.MultiplyPoint3x4(new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)));
		Vector3 _nextPoint = Vector3.zero;

		color = (color == default(Color)) ? Color.white : color;

		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		for (int i = 0; i < 91; i++)
		{
			_nextPoint.x = Mathf.Cos((i * 4) * Mathf.Deg2Rad);
			_nextPoint.z = Mathf.Sin((i * 4) * Mathf.Deg2Rad);
			_nextPoint.y = 0;

			_nextPoint = position + matrix.MultiplyPoint3x4(_nextPoint);

			Gizmos.DrawLine(_lastPoint, _nextPoint);
			_lastPoint = _nextPoint;
		}

		Gizmos.color = oldColor;
	}

	public static void DrawCircle(Vector3 position, Color color, float radius = 1f)
	{
		DrawCircle(position, Vector3.up, color, radius);
	}

	public static void DrawCircle(Vector3 position, Vector3 up, float radius = 1f)
	{
		DrawCircle(position, up, Color.white, radius);
	}

	public static void DrawCircle(Vector3 position, float radius = 1f)
	{
		DrawCircle(position, Vector3.up, Color.white, radius);
	}

	public static void DrawCylinder(Vector3 start, Vector3 end, Color color, float radius = 1f)
	{
		Vector3 up = (end - start).normalized * radius;
		Vector3 forward = Vector3.Slerp(up, -up, 0.5f);
		Vector3 right = Vector3.Cross(up, forward).normalized * radius;

		DrawCircle(start, up, color, radius);
		DrawCircle(end, -up, color, radius);
		DrawCircle((start + end) * 0.5f, up, color, radius);

		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		Gizmos.DrawLine(start + right, end + right);
		Gizmos.DrawLine(start - right, end - right);

		Gizmos.DrawLine(start + forward, end + forward);
		Gizmos.DrawLine(start - forward, end - forward);

		Gizmos.DrawLine(start - right, start + right);
		Gizmos.DrawLine(start - forward, start + forward);

		Gizmos.DrawLine(end - right, end + right);
		Gizmos.DrawLine(end - forward, end + forward);

		Gizmos.color = oldColor;
	}

	public static void DrawCylinder(Vector3 start, Vector3 end, float radius = 1f)
	{
		DrawCylinder(start, end, Color.white, radius);
	}

	public static void DrawCone(Vector3 position, Vector3 direction, Color color, float angle = 45f)
	{
		float length = direction.magnitude;

		Vector3 _forwardDirection = direction;
		Vector3 _upDirection = Vector3.Slerp(_forwardDirection, -_forwardDirection, 0.5f);
		Vector3 _rightDirection = Vector3.Cross(_forwardDirection, _upDirection).normalized * length;

		direction = direction.normalized;

		Vector3 slerpedVector = Vector3.Slerp(_forwardDirection, _upDirection, angle / 90.0f);

		float dist;
		Plane farPlane = new Plane(-direction, position + _forwardDirection);
		Ray distRay = new Ray(position, slerpedVector);

		farPlane.Raycast(distRay, out dist);

		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		Gizmos.DrawRay(position, slerpedVector.normalized * dist);
		Gizmos.DrawRay(position, Vector3.Slerp(_forwardDirection, -_upDirection, angle / 90.0f).normalized * dist);
		Gizmos.DrawRay(position, Vector3.Slerp(_forwardDirection, _rightDirection, angle / 90.0f).normalized * dist);
		Gizmos.DrawRay(position, Vector3.Slerp(_forwardDirection, -_rightDirection, angle / 90.0f).normalized * dist);

		DrawCircle(position + _forwardDirection, direction, color, (_forwardDirection - (slerpedVector.normalized * dist)).magnitude);
		DrawCircle(position + (_forwardDirection * 0.5f), direction, color, ((_forwardDirection * 0.5f) - (slerpedVector.normalized * (dist * 0.5f))).magnitude);

		Gizmos.color = oldColor;
	}

	public static void DrawCone(Vector3 position, Vector3 direction, float angle = 45f)
	{
		DrawCone(position, direction, Color.white, angle);
	}

	public static void DrawCone(Vector3 position, Color color, float angle = 45f)
	{
		DrawCone(position, Vector3.up, color, angle);
	}

	public static void DrawCone(Vector3 position, float angle = 45f)
	{
		DrawCone(position, Vector3.up, Color.white, angle);
	}

	public static void DrawArrow(Vector3 position, Vector3 direction, Color color)
	{
		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		Gizmos.DrawRay(position, direction);
		DrawCone(position + direction, -direction * 0.333f, color, 15);

		Gizmos.color = oldColor;
	}

	public static void DrawArrow(Vector3 position, Vector3 direction)
	{
		DrawArrow(position, direction, Color.white);
	}

	public static void DrawCapsule(Vector3 start, Vector3 end, Color color, float radius = 1f)
	{
		Vector3 up = (end - start).normalized * radius;
		Vector3 forward = Vector3.Slerp(up, -up, 0.5f);
		Vector3 right = Vector3.Cross(up, forward).normalized * radius;

		Color oldColor = Gizmos.color;
		Gizmos.color = color;

		float height = (start - end).magnitude;
		float sideLength = Mathf.Max(0, (height * 0.5f) - radius);
		Vector3 middle = (end + start) * 0.5f;

		start = middle + ((start - middle).normalized * sideLength);
		end = middle + ((end - middle).normalized * sideLength);

		DrawCircle(start, up, color, radius);
		DrawCircle(end, -up, color, radius);

		Gizmos.DrawLine(start + right, end + right);
		Gizmos.DrawLine(start - right, end - right);

		Gizmos.DrawLine(start + forward, end + forward);
		Gizmos.DrawLine(start - forward, end - forward);

		for (int i = 1; i < 26; i++)
		{
			Gizmos.DrawLine(Vector3.Slerp(right, -up, i / 25.0f) + start, Vector3.Slerp(right, -up, (i - 1) / 25.0f) + start);
			Gizmos.DrawLine(Vector3.Slerp(-right, -up, i / 25.0f) + start, Vector3.Slerp(-right, -up, (i - 1) / 25.0f) + start);
			Gizmos.DrawLine(Vector3.Slerp(forward, -up, i / 25.0f) + start, Vector3.Slerp(forward, -up, (i - 1) / 25.0f) + start);
			Gizmos.DrawLine(Vector3.Slerp(-forward, -up, i / 25.0f) + start, Vector3.Slerp(-forward, -up, (i - 1) / 25.0f) + start);

			Gizmos.DrawLine(Vector3.Slerp(right, up, i / 25.0f) + end, Vector3.Slerp(right, up, (i - 1) / 25.0f) + end);
			Gizmos.DrawLine(Vector3.Slerp(-right, up, i / 25.0f) + end, Vector3.Slerp(-right, up, (i - 1) / 25.0f) + end);
			Gizmos.DrawLine(Vector3.Slerp(forward, up, i / 25.0f) + end, Vector3.Slerp(forward, up, (i - 1) / 25.0f) + end);
			Gizmos.DrawLine(Vector3.Slerp(-forward, up, i / 25.0f) + end, Vector3.Slerp(-forward, up, (i - 1) / 25.0f) + end);
		}

		Gizmos.color = oldColor;
	}

	public static void DrawCapsule(Vector3 start, Vector3 end, float radius = 1f)
	{
		DrawCapsule(start, end, Color.white, radius);
	}

	public static string MethodsOfObject(object obj, bool includeInfo = false)
	{
		string methods = "";
		MethodInfo[] methodInfos = obj.GetType().GetMethods();
		if (includeInfo)
		{
			for (int i = 0; i < methodInfos.Length; i++)
			{
				methods += methodInfos[i] + "\n";
			}
		}
		else
		{
			for (int i = 0; i < methodInfos.Length; i++)
			{
				methods += methodInfos[i].Name + "\n";
			}
		}

		return methods;
	}

	public static string MethodsOfType(Type type, bool includeInfo = false)
	{
		string methods = "";
		MethodInfo[] methodInfos = type.GetMethods();
		if (includeInfo)
		{
			for (int i = 0; i < methodInfos.Length; i++)
			{
				methods += methodInfos[i] + "\n";
			}
		}
		else
		{
			for (int i = 0; i < methodInfos.Length; i++)
			{
				methods += methodInfos[i].Name + "\n";
			}
		}

		return methods;
	}
}
