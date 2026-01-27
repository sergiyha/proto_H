using System.Diagnostics;

namespace Utils
{
	public static  class Diagnostics
	{
		public static double ElapsedMS(this Stopwatch watch)
		{
			double ticks = watch.ElapsedTicks;
			double milliseconds = (ticks / Stopwatch.Frequency) * 1000;
			return milliseconds;
		}
		
	}
}