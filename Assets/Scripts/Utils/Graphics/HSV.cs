using UnityEngine;

namespace Utils.Graphics
{
	public struct HSV
	{
		public float H;
		public float S;
		public float V;

		public HSV(float h, float s, float v)
		{
			H = h;
			S = s;
			V = v;
		}

		public HSV(Color color)
		{
			Color.RGBToHSV(color, out H, out S, out V);
		}

		public Color ToColor()
		{
			return Color.HSVToRGB(H, S, V);
		}

		public static HSV LerpH(HSV hsvStart, HSV hsvEnd, float value)
		{
			var lerp = Mathf.Lerp(hsvStart.H, hsvEnd.H, value);
			hsvStart.H = lerp;
			return hsvStart;
		}
	}
}