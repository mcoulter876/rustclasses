using System;
using System.Diagnostics;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200165F RID: 5727
	public static class FDebug
	{
		// Token: 0x06008039 RID: 32825 RVA: 0x002D3EC0 File Offset: 0x002D20C0
		public static void Log(string log)
		{
			UnityEngine.Debug.Log("LOG: " + log);
		}

		// Token: 0x0600803A RID: 32826 RVA: 0x002D3ED4 File Offset: 0x002D20D4
		public static void Log(string log, string category)
		{
			UnityEngine.Debug.Log(string.Concat(new string[]
			{
				FDebug.MarkerColor("#1A6600"),
				"[",
				category,
				"]",
				FDebug.EndColorMarker(),
				" ",
				log
			}));
		}

		// Token: 0x0600803B RID: 32827 RVA: 0x002D3F28 File Offset: 0x002D2128
		public static void LogRed(string log)
		{
			UnityEngine.Debug.Log(FDebug.MarkerColor("red") + log + FDebug.EndColorMarker());
		}

		// Token: 0x0600803C RID: 32828 RVA: 0x002D3F44 File Offset: 0x002D2144
		public static void LogOrange(string log)
		{
			UnityEngine.Debug.Log(FDebug.MarkerColor("#D1681D") + log + FDebug.EndColorMarker());
		}

		// Token: 0x0600803D RID: 32829 RVA: 0x002D3F60 File Offset: 0x002D2160
		public static void LogYellow(string log)
		{
			UnityEngine.Debug.Log(FDebug.MarkerColor("#E0D300") + log + FDebug.EndColorMarker());
		}

		// Token: 0x0600803E RID: 32830 RVA: 0x002D3F7C File Offset: 0x002D217C
		public static void StartMeasure()
		{
			FDebug._debugWatch.Reset();
			FDebug._debugWatch.Start();
		}

		// Token: 0x0600803F RID: 32831 RVA: 0x002D3F94 File Offset: 0x002D2194
		public static void PauseMeasure()
		{
			FDebug._debugWatch.Stop();
		}

		// Token: 0x06008040 RID: 32832 RVA: 0x002D3FA0 File Offset: 0x002D21A0
		public static void ResumeMeasure()
		{
			FDebug._debugWatch.Start();
		}

		// Token: 0x06008041 RID: 32833 RVA: 0x002D3FAC File Offset: 0x002D21AC
		public static void EndMeasureAndLog(string v)
		{
			FDebug._debugWatch.Stop();
			FDebug._LastMeasureMilliseconds = FDebug._debugWatch.ElapsedMilliseconds;
			FDebug._LastMeasureTicks = FDebug._debugWatch.ElapsedTicks;
			UnityEngine.Debug.Log(string.Concat(new string[]
			{
				"Measure ",
				v,
				": ",
				FDebug._debugWatch.ElapsedTicks.ToString(),
				" ticks   ",
				FDebug._debugWatch.ElapsedMilliseconds.ToString(),
				"ms"
			}));
		}

		// Token: 0x06008042 RID: 32834 RVA: 0x002D4040 File Offset: 0x002D2240
		public static long EndMeasureAndGetTicks()
		{
			FDebug._debugWatch.Stop();
			FDebug._LastMeasureMilliseconds = FDebug._debugWatch.ElapsedMilliseconds;
			FDebug._LastMeasureTicks = FDebug._debugWatch.ElapsedTicks;
			return FDebug._debugWatch.ElapsedTicks;
		}

		// Token: 0x06008043 RID: 32835 RVA: 0x002D4074 File Offset: 0x002D2274
		public static string MarkerColor(string color)
		{
			return "<color='" + color + "'>";
		}

		// Token: 0x06008044 RID: 32836 RVA: 0x002D4088 File Offset: 0x002D2288
		public static string EndColorMarker()
		{
			return "</color>";
		}

		// Token: 0x06008045 RID: 32837 RVA: 0x002D4090 File Offset: 0x002D2290
		public static void DrawBounds2D(this Bounds b, Color c, float y = 0f, float scale = 1f, float duration = 1.1f)
		{
			Vector3 vector = new Vector3(b.max.x, y, b.max.z) * scale;
			Vector3 vector2 = new Vector3(b.max.x, y, b.min.z) * scale;
			Vector3 vector3 = new Vector3(b.min.x, y, b.min.z) * scale;
			Vector3 vector4 = new Vector3(b.min.x, y, b.max.z) * scale;
			UnityEngine.Debug.DrawLine(vector, vector2, c, duration);
			UnityEngine.Debug.DrawLine(vector2, vector3, c, duration);
			UnityEngine.Debug.DrawLine(vector2, vector3, c, duration);
			UnityEngine.Debug.DrawLine(vector3, vector4, c, duration);
			UnityEngine.Debug.DrawLine(vector4, vector, c, duration);
		}

		// Token: 0x06008046 RID: 32838 RVA: 0x002D4164 File Offset: 0x002D2364
		public static void DrawBounds3D(this Bounds b, Color c, float scale = 1f, float time = 1.01f)
		{
			Vector3 vector = new Vector3(b.max.x, b.min.y, b.max.z) * scale;
			Vector3 vector2 = new Vector3(b.max.x, b.min.y, b.min.z) * scale;
			Vector3 vector3 = new Vector3(b.min.x, b.min.y, b.min.z) * scale;
			Vector3 vector4 = new Vector3(b.min.x, b.min.y, b.max.z) * scale;
			UnityEngine.Debug.DrawLine(vector, vector2, c, time);
			UnityEngine.Debug.DrawLine(vector2, vector3, c, time);
			UnityEngine.Debug.DrawLine(vector2, vector3, c, time);
			UnityEngine.Debug.DrawLine(vector3, vector4, c, time);
			UnityEngine.Debug.DrawLine(vector4, vector, c, time);
			Vector3 vector5 = new Vector3(b.max.x, b.max.y, b.max.z) * scale;
			Vector3 vector6 = new Vector3(b.max.x, b.max.y, b.min.z) * scale;
			Vector3 vector7 = new Vector3(b.min.x, b.max.y, b.min.z) * scale;
			Vector3 vector8 = new Vector3(b.min.x, b.max.y, b.max.z) * scale;
			UnityEngine.Debug.DrawLine(vector5, vector6, c, time);
			UnityEngine.Debug.DrawLine(vector6, vector7, c, time);
			UnityEngine.Debug.DrawLine(vector6, vector7, c, time);
			UnityEngine.Debug.DrawLine(vector7, vector8, c, time);
			UnityEngine.Debug.DrawLine(vector8, vector5, c, time);
			UnityEngine.Debug.DrawLine(vector, vector, c, time);
			UnityEngine.Debug.DrawLine(vector6, vector2, c, time);
			UnityEngine.Debug.DrawLine(vector3, vector7, c, time);
			UnityEngine.Debug.DrawLine(vector4, vector8, c, time);
		}

		// Token: 0x04007AEC RID: 31468
		private static readonly Stopwatch _debugWatch = new Stopwatch();

		// Token: 0x04007AED RID: 31469
		public static long _LastMeasureMilliseconds = 0L;

		// Token: 0x04007AEE RID: 31470
		public static long _LastMeasureTicks = 0L;
	}
}
