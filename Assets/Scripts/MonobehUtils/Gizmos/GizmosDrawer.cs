using System;
using System.Linq.Expressions;
using UnityEngine;

public enum GizmosDrawType
{
	None = 0,
	Cube = 1,
	Sphere = 2,
}

public class GizmosDrawer : MonoBehaviour
{
	public GizmosDrawType gizmosDrawType = GizmosDrawType.None;
	public Color color = Color.white;
	public float Scale = 1;
	public float Forward = 1;

	public void OnDrawGizmos()
	{
		Gizmos.matrix = transform.localToWorldMatrix;
		Gizmos.color = color;
		switch (gizmosDrawType)
		{
			case GizmosDrawType.None:
				break;
			case GizmosDrawType.Cube:
				Gizmos.DrawCube(Vector3.zero, new Vector3(Scale, Scale, Scale));
				break;
			case GizmosDrawType.Sphere:
				Gizmos.DrawSphere(Vector3.zero, Scale);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			
		}
		Gizmos.color = Color.cyan;
		Gizmos.DrawLine(Vector3.zero,Vector3.forward*Forward);
	}
}