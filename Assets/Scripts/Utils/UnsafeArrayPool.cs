using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Modules.PoolModule.ArrayPool
{
	public static class UnsafeArrayPool<T>
	{
		public static T[] Rent(int arraySize)
		{
			T[] array;
			if (!_arrays.TryGetValue(arraySize, out var arraysStack))
			{
				arraysStack = new Stack<T[]>();
				_arrays.Add(arraySize, arraysStack);
				array = new T[arraySize];
				return array;
			}

			if (!arraysStack.TryPop(out array))
			{
				array = new T[arraySize];
			}

			return array;
		}

		public static void Return(T[] array)
		{
			if (array == null)
			{
				Debug.LogError("cannot return null array");
				return;
			}

			_arrays[array.Length].Push(array);
		}

		private static Dictionary<int, Stack<T[]>> _arrays = new();

		public static void Warmup(int arraySize, int count)
		{
			if (!_arrays.TryGetValue(arraySize, out var arraysStack))
			{
				arraysStack = new Stack<T[]>();
				_arrays.Add(arraySize, arraysStack);
			}

			for (int i = 0; i < count; i++)
			{
				arraysStack.Push(new T[arraySize]);
			}
		}
	}
	

	public class UnsafeDictionaryPool<TKey, TValue> :
		UnsafeCollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>
	{
	}
	
	public class UnsafeListPool<TItem> :
		UnsafeCollectionPool<List<TItem>,TItem>
	{
	}

	public class UnsafeCollectionPool<TCollection, TItem> where TCollection : class, ICollection<TItem>, new()
	{
		internal static readonly ObjectPool<TCollection> s_Pool = new(() => new TCollection(), actionOnRelease: l => l.Clear(), collectionCheck: false,
			maxSize: 100000);

		public static TCollection Get() => s_Pool.Get();

		public static PooledObject<TCollection> Get(out TCollection value)
		{
			return s_Pool.Get(out value);
		}

		public static void Release(TCollection toRelease)
		{
			s_Pool.Release(toRelease);
		}
	}
	
	public class FastSortedSet<T> where T : IComparable<T>
    {
    	private T[] _items;
    	private int _count;
    
    	public void Init()
    	{
    		_items = UnsafeArrayPool<T>.Rent(16);
    		_count = 0;
    	}
    
    	public int Count => _count;
    
    	public bool Add(T item)
    	{
    		// Binary search to find insertion point
    		int index = Array.BinarySearch(_items, 0, _count, item);
    		if (index >= 0)
    			return false; // Already exists
    
    		index = ~index; // Convert to insertion index
    
    		// Ensure capacity
    		if (_count == _items.Length)
    		{
    			var newArray = UnsafeArrayPool<T>.Rent(_items.Length * 2);
    			Array.Copy(_items, newArray, _items.Length);
    			UnsafeArrayPool<T>.Return(_items);
    			_items = newArray;
    		}
    
    
    		// Shift elements to make room
    		Array.Copy(_items, index, _items, index + 1, _count - index);
    		_items[index] = item;
    		_count++;
    		return true;
    	}
    
    	public bool Contains(T item)
    	{
    		return Array.BinarySearch(_items, 0, _count, item) >= 0;
    	}
    
    	public bool Remove(T item)
    	{
    		int index = Array.BinarySearch(_items, 0, _count, item);
    		if (index < 0)
    			return false;
    
    		// Shift elements to fill gap
    		Array.Copy(_items, index + 1, _items, index, _count - index - 1);
    		_count--;
    		_items[_count] = default!; // Avoid memory leak for reference types
    		return true;
    	}
    
    	public T this[int index] => _items[index];
    
    	public void Clear()
    	{
    		UnsafeArrayPool<T>.Return(_items);
    		_items = null;
    		_count = 0;
    	}
    }
}