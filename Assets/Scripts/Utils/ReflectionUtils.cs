using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Utils
{
	public static class ReflectionUtils
	{
		public static IEnumerable<Type> GetTypesAssignableFrom(Type type, bool valueType = false, bool classes = false)
		{
			foreach (Type t in Assembly.GetExecutingAssembly().GetTypes())
			{
				if
				(
					!t.IsInterface &&
					(t.IsValueType == valueType || t.IsClass == classes) &&
					!t.IsAbstract &&
					type.IsAssignableFrom(t)
				)
				{
					yield return t;
				}
			}
		}

		public static void GetTypesAssignableFrom<T>(List<Type> buffer, bool valueType = false, bool classes = false)
		{
			var type = typeof(T);
			buffer.Clear();
			foreach (Type t in Assembly.GetExecutingAssembly().GetTypes())
			{
				if
				(
					!t.IsInterface &&
					(t.IsValueType == valueType || t.IsClass == classes) &&
					!t.IsAbstract &&
					type.IsAssignableFrom(t)
				)
				{
					buffer.Add(t);
				}
			}
		}

		public static bool TryGetTypesAssignableFromSingle(out Type result, Type type, bool valueType = false, bool classes = false)
		{
			var types = GetTypesAssignableFrom(type, valueType, classes).ToList();
			if (types.Count == 0)
			{
				result = null;
				return false;
			}

			if (types.Count > 1)
			{
				Debug.LogError("There are more types then one");
				for (int i = 0; i < types.Count; i++)
				{
					Debug.LogError($"{i}: {types[i]} ");
				}
			}

			result = types[0];
			return true;
		}

		public static bool IsTypeOf(this Type type, Type fromType)
		{
			return fromType.IsAssignableFrom(type);
		}

		public static bool IsTypeOf<T>(this Type type)
		{
			return typeof(T).IsAssignableFrom(type);
		}

		public static bool IsTypeOf<T>(this object @object)
		{
			return typeof(T).IsAssignableFrom(@object.GetType());
		}

		private static List<Type> _buffer = new List<Type>();

		public static List<Type> GetInterfaceGenerics(Type originType, Type interfaceType)
		{
			_buffer.Clear();
			var interfaces = originType.GetInterfaces();
			foreach (var @interface in interfaces)
			{
				if (@interface.IsGenericType && @interface.GetGenericTypeDefinition() == interfaceType)
				{
					Type[] genericArgs = @interface.GetGenericArguments();
					foreach (var arg in genericArgs)
					{
						_buffer.Add(arg);
					}
				}
			}

			return _buffer;
		}
	}
}