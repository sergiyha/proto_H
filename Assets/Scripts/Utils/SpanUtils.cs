using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Utils
{
	public static class SpanUtils
	{
		public static ReadOnlySpan<byte> AsSpan<T>(ref T val) where T : unmanaged
		{
			ReadOnlySpan<T> valSpan = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(val), 1);
			ReadOnlySpan<byte> span = MemoryMarshal.AsBytes(valSpan);
			return span;
		}

		public static void CopyTo(this ref ReadOnlySpan<byte> span, byte[] array)
		{
			span.CopyTo(new Span<byte>(array));
		}
		
		public static unsafe bool UnsafeEqualsSpan<T>(ReadOnlySpan<T> x, ReadOnlySpan<T> y) where T : unmanaged
		{
			
			// If either array is null or they have different lengths, they are not equal
			if (x == null || y == null || x.Length != y.Length)
				return false;

			// Pin the arrays in memory and get pointers to their first elements
			fixed (T* px = x, py = y)
			{
				byte* bx = (byte*)px, by = (byte*)py;
				int size = x.Length * sizeof(T);

				// Compare the arrays byte-by-byte
				for (int i = 0; i < size; i++)
				{
					if (*bx != *by)
						return false;
					bx++;
					by++;
				}
			}

			// If all bytes are equal, the arrays are equal
			return true;
		}

		public static void UnsafeCopyTo(this ref ReadOnlySpan<byte> span, byte[] array)
		{
			unsafe
			{
				fixed (byte* source = span)
				fixed (byte* destination = array)
				{
					Buffer.MemoryCopy(source, destination, array.Length, span.Length);
				}
			}
		}

		public static unsafe ReadOnlySpan<byte> UnsafeAsSpan<T>(in T val) where T : unmanaged
		{
			void* valPtr = Unsafe.AsPointer(ref Unsafe.AsRef(val));
			return new ReadOnlySpan<byte>(valPtr, sizeof(T));
		}

		public static unsafe T UnsafeFromSpan<T>(in ReadOnlySpan<byte> span) where T : unmanaged
		{
			fixed (byte* p = span)
			{
				return *(T*)p;
			}
		}

		public static void AsSpan<T>(ref T val, out ReadOnlySpan<byte> span) where T : unmanaged
		{
			span = MemoryMarshal.Cast<T, byte>(MemoryMarshal.CreateReadOnlySpan(ref val, 1));
		}

		public static T FromSpan<T>(ref ReadOnlySpan<byte> span) where T : unmanaged
		{
			return MemoryMarshal.Read<T>(span);
		}


		public struct SpanReader
		{
			private int _pos;

			public int Pos() => _pos;

			public void Reset()
			{
				_pos = 0;
			}

			public void Shift(int length)
			{
				_pos += length;
			}

			public unsafe T UnsafeReadSpan<T>(ref ReadOnlySpan<byte> span) where T : unmanaged
			{
				var futurePosition = _pos + sizeof(T);
				if (futurePosition > span.Length)
				{
					throw new InvalidOperationException($"Not enough data to read. length: {span.Length} pos: {futurePosition}");
				}
			
				fixed (byte* ptr = span)
				{
					T result = *(T*)(ptr + _pos);
					_pos = futurePosition;
					return result;
				}
			}

			public unsafe ReadOnlySpan<byte> UnsafeReadRawBytes(ref ReadOnlySpan<byte> span, int length)
			{
				fixed (byte* spanPtr = span)
				{
					if (_pos + length > span.Length)
					{
						Debug.LogError($"Something went wrong: {span.Length} {_pos + length}");
						return ReadOnlySpan<byte>.Empty; // Return an empty span if out of bounds.
					}

					byte* startPtr = spanPtr + _pos;
					_pos += length;
					return new ReadOnlySpan<byte>(startPtr, length);
				}
			}

			public ReadOnlySpan<byte> ReadRawBytes(ref ReadOnlySpan<byte> span, int length)
			{
				if (_pos + length > span.Length)
				{
					Debug.LogError($"Some goes wrong:  {span.Length} {_pos + length}");
				}

				var spanBytes = span.Slice(_pos, length);
				_pos += length;
				return spanBytes;
			}

			// replate with unsafe to be faster
			public T ReadSpan<T>(ref ReadOnlySpan<byte> span) where T : unmanaged
			{
				var valueSize = 0;

				unsafe
				{
					valueSize = sizeof(T);
				}

				if (_pos + valueSize > span.Length)
				{
					Debug.LogError($"Some goes wrong: {typeof(T)} {span.Length} {_pos + valueSize}");
				}

				var valueSpan = span.Slice(_pos, valueSize);
				_pos += valueSize;
				return FromSpan<T>(ref valueSpan);
			}
		}
	}
}