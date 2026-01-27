using System;
using System.IO;
using UnityEngine;

namespace Utils.Memory
{
	public class UnsafeMemoryWriter : IDisposable
	{
		private byte[] _memStreamWriter;
		public int Length { get; private set; }
		public int Position { get; private set; }

		private long _lastWrittenLength = 0;
		private bool _startCalled = false;
		private bool _endCalled = true;

		public UnsafeMemoryWriter(int allocateMemory)
		{
			if (allocateMemory <= 0)
				throw new ArgumentOutOfRangeException(nameof(allocateMemory), "Memory allocation size must be greater than zero.");
			_memStreamWriter = new byte[allocateMemory];
		}

		public void Reset()
		{
			Position = 0;
			Length = 0;
			_lastWrittenLength = 0;
			_startCalled = false;
			_endCalled = true;
		}

		public void Dispose()
		{
			_memStreamWriter = null;
		}

		public byte[] GetBuffer()
		{
			return _memStreamWriter;
		}

		public void EndWrite()
		{
			Position = 0;
		}

		public void EndRead()
		{
			Position = 0;
		}

		public ReadOnlySpan<byte> ReadonlySpan()
		{
			return new ReadOnlySpan<byte>(_memStreamWriter, 0, Length);
		}

		public void SetCurrentLength(int length)
		{
			Length = length;
			Position = length;
		}


		public unsafe T Read<T>() where T : unmanaged
		{
			var futurePosition = Position + sizeof(T);
			if (futurePosition > Length)
			{
				throw new InvalidOperationException($"Not enough data to read. length: {Length} pos: {futurePosition}");
			}

			fixed (byte* ptr = _memStreamWriter)
			{
				T result = *(T*)(ptr + Position);
				Position = futurePosition;
				return result;
			}
		}

		public ReadOnlySpan<byte> Read(int length)
		{
			var futurePosition = Position + length;
			if (futurePosition > Length)
			{
				throw new InvalidOperationException("Not enough data to read.");
			}

			var span = new ReadOnlySpan<byte>(_memStreamWriter, Position, length);
			Position = futurePosition;
			return span;
		}

		public void Write<T>(T value) where T : unmanaged
		{
			var span = SpanUtils.UnsafeAsSpan(in value);
			Write(in span);
		}


		public void Write(in ReadOnlySpan<byte> span)
		{
			if (Position + span.Length > _memStreamWriter.Length)
			{
				throw new InvalidOperationException("Not enough data to write.");
			}

			unsafe
			{
				fixed (byte* ptr = _memStreamWriter)
				{
					for (int i = 0; i < span.Length; i++)
					{
						ptr[Position] = span[i];
						Length++;
						Position++;
					}
				}
			}
		}

		public void StartCaptureSegmentLength()
		{
			if (!_endCalled) Debug.LogError("End writing wasn't called, length of last segment wont be accurate");
			_lastWrittenLength = Position;
			_startCalled = true;
			_endCalled = false;
		}

		public void EndCaptureSegmentLength()
		{
			if (!_startCalled) Debug.LogError("Start writing wasn't called, length of last segment wont be accurate");
			_lastWrittenLength = Position - _lastWrittenLength;
			_startCalled = false;
			_endCalled = true;
		}

		public long GetLastWrittenSegmentSize()
		{
			return _lastWrittenLength;
		}
	}

	public class SafeMemioryWriter : IDisposable
	{
		private MemoryStream _memStreamWriter;
		private long _lastWrittenLength = 0;
		private bool _startCalled = false;
		private bool _endCalled = true;

		public SafeMemioryWriter(int allocateMemory)
		{
			_memStreamWriter = new MemoryStream(allocateMemory);
		}

		public byte[] GetBuffer()
		{
			return _memStreamWriter.GetBuffer();
		}

		public void Write<T>(T value) where T : unmanaged
		{
			var span = SpanUtils.AsSpan(ref value);
			_memStreamWriter.Write(span);
		}

		public void Write(ref ReadOnlySpan<byte> span)
		{
			_memStreamWriter.Write(span);
		}

		public void Reset()
		{
			_memStreamWriter.SetLength(0);
			_memStreamWriter.Position = 0;
			_lastWrittenLength = 0;
			_startCalled = false;
			_endCalled = true;
		}

		public long Length()
		{
			return _memStreamWriter.Length;
		}

		public long Position()
		{
			return _memStreamWriter.Position;
		}

		public void StartCaptureSegmentLength()
		{
			if (!_endCalled) Debug.LogError("End writing wasn't called, length of last segment wont be accurate");
			_lastWrittenLength = _memStreamWriter.Position;
			_startCalled = true;
			_endCalled = false;
		}

		public void EndCaptureSegmentLength()
		{
			if (!_startCalled) Debug.LogError("Start writing wasn't called, length of last segment wont be accurate");
			_lastWrittenLength = _memStreamWriter.Position - _lastWrittenLength;
			_startCalled = false;
			_endCalled = true;
		}

		public long GetLastWrittenSegmentSize()
		{
			return _lastWrittenLength;
		}

		public void Dispose()
		{
			_memStreamWriter.Dispose();
			_memStreamWriter = null;
		}
	}
}