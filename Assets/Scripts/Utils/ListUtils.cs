using System;
using System.Collections.Generic;

namespace Utils
{
	public static class ListUtils
	{
		public static class QuickSorter
		{
			public static void InsertionSort<T>(List<T> list) where T : IComparable<T>
			{
				for (int i = 1; i < list.Count; i++)
				{
					var key = list[i];
					int j = i - 1;

					while (j >= 0 && list[j].CompareTo(key) > 0)
					{
						list[j + 1] = list[j];
						j--;
					}

					list[j + 1] = key;
				}
			}
			
			public static void Sort<T>(List<T> list) where T : IComparable<T>
			{
				if (list == null || list.Count <= 1)
					return;

				int count = list.Count;
				Span<(int low, int high)> stack = stackalloc (int low, int high)[64]; // up to 2^6 = 64 stack frames
				int top = 0;

				stack[top++] = (0, count - 1);

				while (top > 0)
				{
					var (low, high) = stack[--top];

					while (low < high)
					{
						int pivot = Partition(list, low, high);

						// Push larger half onto stack first
						if (pivot - 1 - low > high - (pivot + 1))
						{
							stack[top++] = (low, pivot - 1);
							low = pivot + 1;
						}
						else
						{
							stack[top++] = (pivot + 1, high);
							high = pivot - 1;
						}
					}
				}
			}

			private static int Partition<T>(List<T> list, int low, int high) where T : IComparable<T>
			{
				T pivot = list[high];
				int i = low - 1;

				for (int j = low; j < high; j++)
				{
					if (list[j].CompareTo(pivot) <= 0)
					{
						i++;
						Swap(list, i, j);
					}
				}

				Swap(list, i + 1, high);
				return i + 1;
			}

			private static void Swap<T>(List<T> list, int i, int j)
			{
				if (i == j) return;
				(list[i], list[j]) = (list[j], list[i]);
			}
		}
	}
}