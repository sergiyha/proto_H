using UnityEngine;

namespace Utils
{
	public static class GeometryUtils
	{
		/// <summary>
		/// Generated with ChatGPT
		/// </summary>
		/// <param name="radius"></param>
		/// <param name="center"></param>
		/// <param name="upDirection"></param>
		/// <returns></returns>
		public static Vector3 GetRandomPointOnCircle(float radius, Vector3 center, Vector3 upDirection)
		{
			// Get a random point inside the unit circle
			Vector2 random2D = Random.insideUnitCircle;

			// Scale it to the desired radius
			Vector3 localPoint = new Vector3(random2D.x, 0f, random2D.y) * radius;

			// Rotate the point from the XZ plane to align with upDirection
			Quaternion rotation = Quaternion.FromToRotation(Vector3.up, upDirection.normalized);
			Vector3 rotatedPoint = rotation * localPoint;

			// Offset by the center to get world position
			return center + rotatedPoint;
		}

		public static Vector3 TransformPositionToNewNormal(
			Vector3 oldCenter,
			Vector3 oldUpDirection,
			Vector3 oldPosition,
			Vector3 newCenter,
			Vector3 newUpDirection)
		{
			Quaternion newRotation = Quaternion.FromToRotation(oldUpDirection, newUpDirection);
			var localPoint = oldPosition - oldCenter;
			Vector3 rotatedPoint = newRotation * localPoint;
			return rotatedPoint + newCenter;
		}

		public static void GetCircleWithPoints(int segmentsCount, Vector3 center, float radius, Vector3 upDirection, Vector3[] buffer)
		{
			int segments = segmentsCount; // Number of segments used to draw the circle
			float angleStep = 360f / segments;

			// Calculate the orthogonal right and forward vectors for the circle's plane
			Vector3 forward = Vector3.Cross(upDirection, Vector3.right);
			if (forward.sqrMagnitude < 0.01f) // Handle case where upDirection is (approximately) Vector3.right
				forward = Vector3.Cross(upDirection, Vector3.forward);
			forward.Normalize();
			Vector3 right = Vector3.Cross(upDirection, forward).normalized;

			Vector3 firstPoint = center + (right * radius);
			buffer[0] = firstPoint;
			for (int i = 1; i < segments; i++)
			{
				float angle = angleStep * i * Mathf.Deg2Rad;
				Vector3 nextPoint = center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * radius;
				//Debug.DrawLine(lastPoint, nextPoint, color, time);
				buffer[i] = nextPoint;
			}
		}

		public static Vector3 ProjectOnPlane(Vector3 planeNormal, Vector3 vectorToProject)
		{
			Vector3 flatForward = new Vector3(vectorToProject.x, 0f, vectorToProject.z).normalized;

			Vector3 viewAlignedDirection = flatForward;
			if (Mathf.Abs(planeNormal.y) > 1e-5f)
			{
				viewAlignedDirection.y = -(planeNormal.x * flatForward.x + planeNormal.z * flatForward.z) / planeNormal.y;
			}

			viewAlignedDirection.Normalize();

			return viewAlignedDirection;
		}
	}
}