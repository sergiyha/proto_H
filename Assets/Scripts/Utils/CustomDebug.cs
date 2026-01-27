using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
	/// <summary>
	/// Generated with chat GPT
	/// </summary>
	public static partial class CustomDebug
	{
		static readonly Vector2[,] segments =
		{
			{ new(0, 0), new(1, 0) }, // A: bottom
			{ new(1, 0), new(1, 1) }, // B: bottom right
			{ new(1, 1), new(1, 2) }, // C: top right
			{ new(1, 2), new(0, 2) }, // D: top
			{ new(0, 2), new(0, 1) }, // E: top left
			{ new(0, 1), new(0, 0) }, // F: bottom left
			{ new(0, 1), new(1, 1) }, // G: middle
		};

		static readonly int[][] digitSegments =
		{
			new[] { 0, 1, 2, 3, 4, 5 }, // 0
			new[] { 1, 2 }, // 1
			new[] { 0, 1, 6, 4, 3 }, // 2
			new[] { 0, 1, 6, 2, 3 }, // 3
			new[] { 5, 6, 1, 2 }, // 4
			new[] { 0, 5, 6, 2, 3 }, // 5
			new[] { 0, 5, 4, 3, 2, 6 }, // 6
			new[] { 0, 1, 2 }, // 7
			new[] { 0, 1, 2, 3, 4, 5, 6 }, // 8
			new[] { 0, 1, 2, 3, 5, 6 } // 9
		};

		private static Dictionary<int, string> INTSTRING = new Dictionary<int, string>();

		public static void DrawNumber(int number, Vector3 position, float scale, Vector3 forward, Vector3 up, Color color)
		{
			if (number < 0) number = -number;

			if (!INTSTRING.TryGetValue(number, out var digits))
			{
				digits = number.ToString();
				INTSTRING[number] = digits;
			}


			float digitSpacing = 1.2f * scale;

			forward = forward.normalized;
			up = up.normalized;

			// ✅ FIX: right-handed coordinate system
			Vector3 right = Vector3.Cross(forward, up).normalized;
			up = Vector3.Cross(right, forward).normalized;

			float totalWidth = digits.Length * digitSpacing - (digitSpacing - scale);
			Vector3 startPosition = position - right * (totalWidth / 2f);

			for (int i = 0; i < digits.Length; i++)
			{
				int digit = digits[i] - '0';
				Vector3 digitPos = startPosition + right * (i * digitSpacing);
				DrawDigit(digit, digitPos, scale, right, up, color);
			}
		}

		private static void DrawDigit(int digit, Vector3 position, float scale, Vector3 right, Vector3 up, Color color)
		{
			if (digit < 0 || digit > 9) return;

			float digitHeight = 2f;

			foreach (int segIndex in digitSegments[digit])
			{
				Vector2 p1 = segments[segIndex, 0];
				Vector2 p2 = segments[segIndex, 1];

				// Center vertically and flip Y
				Vector2 offsetP1 = new Vector2(p1.x, -(p1.y - digitHeight / 2f));
				Vector2 offsetP2 = new Vector2(p2.x, -(p2.y - digitHeight / 2f));

				Vector3 worldP1 = position + (right * offsetP1.x + up * offsetP1.y) * scale;
				Vector3 worldP2 = position + (right * offsetP2.x + up * offsetP2.y) * scale;

				Debug.DrawLine(worldP1, worldP2, color, 0, false);
			}
		}
	}

	public static partial class CustomDebug
	{
		/// <summary>
		/// Generated with chat GPT
		/// </summary>
		/// <param name="radius"></param>
		/// <param name="center"></param>
		/// <param name="upDirection"></param>
		/// <param name="color"></param>
		/// <param name="time"></param>
		public static void DrawCircle(float radius, Vector3 center, Vector3 upDirection, Color color, float time = 0f)
		{
			int segments = 36; // Number of segments used to draw the circle
			float angleStep = 360f / segments;

			// Calculate the orthogonal right and forward vectors for the circle's plane
			Vector3 forward = Vector3.Cross(upDirection, Vector3.right);
			if (forward.sqrMagnitude < 0.01f) // Handle case where upDirection is (approximately) Vector3.right
				forward = Vector3.Cross(upDirection, Vector3.forward);
			forward.Normalize();
			Vector3 right = Vector3.Cross(upDirection, forward).normalized;

			Vector3 lastPoint = center + (right * radius);
			for (int i = 1; i <= segments; i++)
			{
				float angle = angleStep * i * Mathf.Deg2Rad;
				Vector3 nextPoint = center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * radius;
				Debug.DrawLine(lastPoint, nextPoint, color, time);
				lastPoint = nextPoint;
			}
		}

		/// <summary>
		/// Generated with chat GPT
		/// </summary>
		/// <param name="radius"></param>
		/// <param name="center"></param>
		/// <param name="color"></param>
		/// <param name="time"></param>
		public static void DrawSphere(float radius, Vector3 center, Color color, float time = 0f)
		{
			// Draw circles in 3 planes to form a wireframe sphere
			DrawCircle(radius, center, Vector3.up, color, time); // XZ plane
			DrawCircle(radius, center, Vector3.forward, color, time); // XY plane
			DrawCircle(radius, center, Vector3.right, color, time); // YZ plane
		}

		public static void DrawCube(Vector3 center, Vector3 size, Color color, float duration = 0f)
		{
			// Half extents
			Vector3 half = size * 0.5f;

			// 8 corners of the cube
			Vector3 p0 = center + new Vector3(-half.x, -half.y, -half.z);
			Vector3 p1 = center + new Vector3(half.x, -half.y, -half.z);
			Vector3 p2 = center + new Vector3(half.x, -half.y, half.z);
			Vector3 p3 = center + new Vector3(-half.x, -half.y, half.z);

			Vector3 p4 = center + new Vector3(-half.x, half.y, -half.z);
			Vector3 p5 = center + new Vector3(half.x, half.y, -half.z);
			Vector3 p6 = center + new Vector3(half.x, half.y, half.z);
			Vector3 p7 = center + new Vector3(-half.x, half.y, half.z);

			// Bottom square
			Debug.DrawLine(p0, p1, color, duration);
			Debug.DrawLine(p1, p2, color, duration);
			Debug.DrawLine(p2, p3, color, duration);
			Debug.DrawLine(p3, p0, color, duration);

			// Top square
			Debug.DrawLine(p4, p5, color, duration);
			Debug.DrawLine(p5, p6, color, duration);
			Debug.DrawLine(p6, p7, color, duration);
			Debug.DrawLine(p7, p4, color, duration);

			// Vertical edges
			Debug.DrawLine(p0, p4, color, duration);
			Debug.DrawLine(p1, p5, color, duration);
			Debug.DrawLine(p2, p6, color, duration);
			Debug.DrawLine(p3, p7, color, duration);
		}
		
		public static void DrawCapsule(Vector3 start, Vector3 end, float radius, Color color, float duration = 0)
		{
			Vector3 up = (end - start).normalized;
			float height = Vector3.Distance(start, end);
			Vector3 forward = Vector3.Slerp(up, -up, 0.5f);
			Vector3 right = Vector3.Cross(up, forward).normalized * radius;

			// Four directions around the capsule
			Vector3[] directions = new Vector3[4];
			directions[0] = right;
			directions[1] = Quaternion.AngleAxis(90, up) * right;
			directions[2] = Quaternion.AngleAxis(180, up) * right;
			directions[3] = Quaternion.AngleAxis(270, up) * right;

			// Draw cylindrical body lines
			for (int i = 0; i < 4; i++)
			{
				Debug.DrawLine(start + directions[i], end + directions[i], color, duration);
			}

			// Draw rings at both ends (approximate spheres)
			const int segments = 16;
			for (int i = 0; i < segments; i++)
			{
				float angle0 = (i / (float)segments) * 360f;
				float angle1 = ((i + 1) / (float)segments) * 360f;
				Quaternion rot0 = Quaternion.AngleAxis(angle0, up);
				Quaternion rot1 = Quaternion.AngleAxis(angle1, up);

				Vector3 dir0 = rot0 * right;
				Vector3 dir1 = rot1 * right;

				// Top ring
				Debug.DrawLine(end + dir0, end + dir1, color, duration);
				// Bottom ring
				Debug.DrawLine(start + dir0, start + dir1, color, duration);
			}

			// Approximate hemispherical caps
			for (int i = 0; i < 4; i++)
			{
				Vector3 dir = directions[i];
				Debug.DrawLine(start, start + dir, color, duration);
				Debug.DrawLine(end, end + dir, color, duration);
			}
		}
	}
}