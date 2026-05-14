using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001662 RID: 5730
	public static class FLogicMethods
	{
		// Token: 0x0600808D RID: 32909 RVA: 0x002D55FC File Offset: 0x002D37FC
		public static float Lerp(this float from, float to, float value)
		{
			if (to != from)
			{
				return Mathf.Clamp((value - from) / (to - from), -1f, 1f);
			}
			return 0f;
		}

		// Token: 0x0600808E RID: 32910 RVA: 0x002D5620 File Offset: 0x002D3820
		public static float InverseLerp(float from, float to, float value)
		{
			if (to != from)
			{
				return Mathf.Clamp((value - from) / (to - from), -1f, 1f);
			}
			return 0f;
		}

		// Token: 0x0600808F RID: 32911 RVA: 0x002D5644 File Offset: 0x002D3844
		public static float InverseLerpUnclamped(float xx, float yy, float value)
		{
			if (yy - xx == 0f)
			{
				return 0f;
			}
			return (value - xx) / (yy - xx);
		}

		// Token: 0x06008090 RID: 32912 RVA: 0x002D5660 File Offset: 0x002D3860
		public static float FLerp(float a, float b, float t, float factor = 0.01f)
		{
			float num = b;
			if (num > a)
			{
				b += factor;
			}
			else
			{
				b -= factor;
			}
			float num2 = Mathf.LerpUnclamped(a, b, t);
			if (num > a)
			{
				if (num2 >= num)
				{
					return num;
				}
			}
			else if (num2 <= num)
			{
				return num;
			}
			return num2;
		}

		// Token: 0x06008091 RID: 32913 RVA: 0x002D569C File Offset: 0x002D389C
		public static int IntLerp(int a, int b, float t)
		{
			int result = 0;
			FLogicMethods.IntLerp(ref result, a, b, t);
			return result;
		}

		// Token: 0x06008092 RID: 32914 RVA: 0x002D56B8 File Offset: 0x002D38B8
		public static void IntLerp(ref int source, int a, int b, float t)
		{
			source = Mathf.RoundToInt((float)a * (1f - t)) + Mathf.RoundToInt((float)b * t);
		}

		// Token: 0x06008093 RID: 32915 RVA: 0x002D56D8 File Offset: 0x002D38D8
		public static void IntLerp(ref int source, int b, float t)
		{
			FLogicMethods.IntLerp(ref source, source, b, t);
		}

		// Token: 0x06008094 RID: 32916 RVA: 0x002D56E4 File Offset: 0x002D38E4
		public static float FAbs(this float value)
		{
			if (value < 0f)
			{
				value = -value;
			}
			return value;
		}

		// Token: 0x06008095 RID: 32917 RVA: 0x002D56F4 File Offset: 0x002D38F4
		public static float HyperCurve(this float value)
		{
			return -(1f / (3.2f * value - 4f)) - 0.25f;
		}

		// Token: 0x06008096 RID: 32918 RVA: 0x002D5710 File Offset: 0x002D3910
		public static float TopDownDistanceManhattan(this Vector3 a, Vector3 b)
		{
			return 0f + (a.x - b.x).FAbs() + (a.z - b.z).FAbs();
		}

		// Token: 0x06008097 RID: 32919 RVA: 0x002D5740 File Offset: 0x002D3940
		public static float TopDownDistance(this Vector3 a, Vector3 b)
		{
			a.y = a.z;
			b.y = b.z;
			return Vector2.Distance(a, b);
		}

		// Token: 0x06008098 RID: 32920 RVA: 0x002D5770 File Offset: 0x002D3970
		public static float DistanceManhattan(this Vector3 a, Vector3 b)
		{
			return 0f + (a.x - b.x).FAbs() + (a.y - b.y).FAbs() + (a.z - b.z).FAbs();
		}

		// Token: 0x06008099 RID: 32921 RVA: 0x002D57B0 File Offset: 0x002D39B0
		public static float WrapAngle(float angle)
		{
			angle %= 360f;
			if (angle > 180f)
			{
				return angle - 360f;
			}
			return angle;
		}

		// Token: 0x0600809A RID: 32922 RVA: 0x002D57CC File Offset: 0x002D39CC
		public static Vector3 WrapVector(Vector3 angles)
		{
			return new Vector3(FLogicMethods.WrapAngle(angles.x), FLogicMethods.WrapAngle(angles.y), FLogicMethods.WrapAngle(angles.z));
		}

		// Token: 0x0600809B RID: 32923 RVA: 0x002D57F4 File Offset: 0x002D39F4
		public static float UnwrapAngle(float angle)
		{
			if (angle >= 0f)
			{
				return angle;
			}
			angle = -angle % 360f;
			return 360f - angle;
		}

		// Token: 0x0600809C RID: 32924 RVA: 0x002D5814 File Offset: 0x002D3A14
		public static Vector3 UnwrapVector(Vector3 angles)
		{
			return new Vector3(FLogicMethods.UnwrapAngle(angles.x), FLogicMethods.UnwrapAngle(angles.y), FLogicMethods.UnwrapAngle(angles.z));
		}

		// Token: 0x0600809D RID: 32925 RVA: 0x002D583C File Offset: 0x002D3A3C
		public static bool IsAlmostEqual(float val, float to, int afterComma = 2, float addRange = 0f)
		{
			float num = 1f / Mathf.Pow(10f, (float)afterComma) + addRange;
			return (val > to - num && val < to + num) || val == to;
		}

		// Token: 0x0600809E RID: 32926 RVA: 0x002D5874 File Offset: 0x002D3A74
		public static Quaternion TopDownAngle(Vector3 from, Vector3 to)
		{
			from.y = 0f;
			to.y = 0f;
			return Quaternion.LookRotation(to - from);
		}

		// Token: 0x0600809F RID: 32927 RVA: 0x002D589C File Offset: 0x002D3A9C
		public static Quaternion TopDownAnglePosition2D(Vector2 from, Vector2 to, float offset = 0f)
		{
			Vector2 vector = to - from;
			return Quaternion.AngleAxis(Mathf.Atan2(vector.y, vector.x) * 57.29578f + offset, Vector3.forward);
		}

		// Token: 0x060080A0 RID: 32928 RVA: 0x002D58D4 File Offset: 0x002D3AD4
		public static bool ContainsIndex<T>(this List<T> list, int i, bool falseIfNull = true) where T : class
		{
			return list != null && i >= 0 && i < list.Count && (!falseIfNull || list[i] != null);
		}

		// Token: 0x060080A1 RID: 32929 RVA: 0x002D5900 File Offset: 0x002D3B00
		public static bool ContainsIndex<T>(this List<T> list, int i) where T : struct
		{
			return list != null && i >= 0 && i < list.Count;
		}

		// Token: 0x060080A2 RID: 32930 RVA: 0x002D591C File Offset: 0x002D3B1C
		public static bool ContainsIndex<T>(this T[] list, int i, bool falseIfNull) where T : class
		{
			return list != null && i >= 0 && i < list.Length && (!falseIfNull || list[i] != null);
		}
	}
}
