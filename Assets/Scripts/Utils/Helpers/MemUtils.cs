using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.Helpers
{
	public static class MemUtils
	{
		public static unsafe bool AreStructsEqual<T>(T s1, T s2) where T : unmanaged
		{
			int size = sizeof(T);
			byte* p1 = (byte*)Unsafe.AsPointer(ref s1);
			byte* p2 = (byte*)Unsafe.AsPointer(ref s2);

			for (int i = 0; i < size; i++)
			{
				if (p1[i] != p2[i])
					return false;
			}

			return true;
		}

		public static unsafe bool AreStructsEqualByte<T>(T s1, T s2) where T : unmanaged
		{
			int size = sizeof(T);

			byte* b1 = (byte*)&s1;
			byte* b2 = (byte*)&s2;

			for (int i = 0; i < size; i++)
			{
				if (b1[i] != b2[i])
					return false;
			}

			return true;
		}

		public static unsafe bool AreStructsEqualLong<T>(T s1, T s2) where T : unmanaged
		{
			int size = sizeof(T);

			long* l1 = (long*)&s1;
			long* l2 = (long*)&s2;
			int chunks = size / sizeof(long);
			int remainder = size % sizeof(long);

			for (int i = 0; i < chunks; i++)
			{
				if (l1[i] != l2[i])
					return false;
			}

			byte* b1 = (byte*)(l1 + chunks);
			byte* b2 = (byte*)(l2 + chunks);

			for (int i = 0; i < remainder; i++)
			{
				if (b1[i] != b2[i])
					return false;
			}

			return true;
		}
	}

	// any range 2 bytes
	public struct Float2BytesAny
	{
		public override string ToString()
		{
			return _fixedShortValue + "";
		}

		private short _fixedShortValue;

		public float Get(in float min, in float max)
		{
			return Mathf.Lerp(min, max, _fixedShortValue / (float)short.MaxValue);
		}

		public void Set(float value, in float min, in float max)
		{
			float normalized = Mathf.InverseLerp(min, max, value);
			_fixedShortValue = (short)(normalized * short.MaxValue);
		}
	}

	public struct Float1ByteAny
	{
		private byte _fixedByteValue;

		public void Set(float value, float min, float max)
		{
			// Normalize [min..max] → [0..1]
			float normalized = Mathf.InverseLerp(min, max, value);

			// Map [0..1] → [0..255]
			_fixedByteValue = (byte)Mathf.RoundToInt(normalized * 255f);
		}

		public float Get(float min, float max)
		{
			// Convert [0..255] → [0..1]
			float normalized = _fixedByteValue / 255f;

			// Map [0..1] → [min..max]
			return Mathf.Lerp(min, max, normalized);
		}
	}


	//[-1,1] range
	public struct Float1Byte
	{
		public override string ToString()
		{
			var value = Get();
			return value.ToString(CultureInfo.InvariantCulture);
		}

		private sbyte _fixedSbyteValue;

		public Float1Byte(float value)
		{
			_fixedSbyteValue = (sbyte)(Mathf.Clamp(value * 128, -128, 127));
		}

		public void Set(float value)
		{
			_fixedSbyteValue = (sbyte)(Mathf.Clamp(value * 128, -128, 127));
		}

		public float Get()
		{
			return _fixedSbyteValue / 128f;
		}
	}
}