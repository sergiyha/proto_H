using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
	public static class TransformUtils
	{
		public static List<T> GetNestedComponent<T>(this Transform transform, params Type[] excludeTypes)
			where T : Component
		{
			List<T> components = new List<T>();

			foreach (var component in transform.GetComponents<T>())
			{
				bool excluded = false;
				foreach (var excludeComponent in excludeTypes)
				{
					if (component.GetType() == excludeComponent)
					{
						excluded = true;
						break;
					}
				}

				if (!excluded)
				{
					components.Add(component);
				}
			}

			// Recursively get all components from children
			foreach (Transform child in transform)
			{
				components.AddRange(child.GetNestedComponent<T>());
			}

			return components;
		}
	}
}