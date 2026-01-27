namespace Utils
{
	public static class DataConvertors
	{
		public static void ConvertUshortToBytes(ushort number, out byte lowerByte, out byte upperByte)
		{
			lowerByte = (byte)(number & 0xFF); // Lower byte
			upperByte = (byte)((number >> 8) & 0xFF); // Upper byte
		}
		
		public static void ConvertShortToBytes(short number, out byte lowerByte, out byte upperByte)
		{
			lowerByte = (byte)(number & 0xFF); // Lower byte
			upperByte = (byte)((number >> 8) & 0xFF); // Upper byte
		}
		public static void ConvertIntToBytes(int number, out byte byte1, out byte byte2, out byte byte3, out byte byte4)
		{
			byte1 = (byte)(number & 0xFF); // 1st byte
			byte2 = (byte)((number >> 8) & 0xFF); // 2nd byte
			byte3 = (byte)((number >> 16) & 0xFF); // 3rd byte
			byte4 = (byte)((number >> 24) & 0xFF); // 4th byte
		}
		
		public static short GetShort(byte firstByte, byte secondByte)
		{
			// Combine the bytes into a short
			short result = (short)((secondByte << 8) | firstByte);
			return result;
		}
		
	}
}