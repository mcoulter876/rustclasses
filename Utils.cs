using System;
using Unity.Mathematics;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200139E RID: 5022
	public static class Utils
	{
		// Token: 0x0600734A RID: 29514 RVA: 0x0028BF24 File Offset: 0x0028A124
		public static string GetPath(Transform current)
		{
			if (current.parent == null)
			{
				return "/" + current.name;
			}
			return Utils.GetPath(current.parent) + "/" + current.name;
		}

		// Token: 0x0600734B RID: 29515 RVA: 0x0028BF60 File Offset: 0x0028A160
		public static T NewWithComponent<T>(string name) where T : Component
		{
			return new GameObject(name, new Type[]
			{
				typeof(T)
			}).GetComponent<T>();
		}

		// Token: 0x0600734C RID: 29516 RVA: 0x0028BF80 File Offset: 0x0028A180
		public static T GetOrAddComponent<T>(this GameObject self) where T : Component
		{
			T t = self.GetComponent<T>();
			if (t == null)
			{
				t = self.AddComponent<T>();
			}
			return t;
		}

		// Token: 0x0600734D RID: 29517 RVA: 0x0028BFAC File Offset: 0x0028A1AC
		public static T GetOrAddComponent<T>(this MonoBehaviour self) where T : Component
		{
			return self.gameObject.GetOrAddComponent<T>();
		}

		// Token: 0x0600734E RID: 29518 RVA: 0x0028BFBC File Offset: 0x0028A1BC
		public static bool HasFlag(this Enum mask, Enum flags)
		{
			return ((int)mask & (int)flags) == (int)flags;
		}

		// Token: 0x0600734F RID: 29519 RVA: 0x0028BFD4 File Offset: 0x0028A1D4
		public static Vector2 xy(this Vector3 aVector)
		{
			return new Vector2(aVector.x, aVector.y);
		}

		// Token: 0x06007350 RID: 29520 RVA: 0x0028BFE8 File Offset: 0x0028A1E8
		public static Vector2 xz(this Vector3 aVector)
		{
			return new Vector2(aVector.x, aVector.z);
		}

		// Token: 0x06007351 RID: 29521 RVA: 0x0028BFFC File Offset: 0x0028A1FC
		public static Vector2 yz(this Vector3 aVector)
		{
			return new Vector2(aVector.y, aVector.z);
		}

		// Token: 0x06007352 RID: 29522 RVA: 0x0028C010 File Offset: 0x0028A210
		public static Vector2 yx(this Vector3 aVector)
		{
			return new Vector2(aVector.y, aVector.x);
		}

		// Token: 0x06007353 RID: 29523 RVA: 0x0028C024 File Offset: 0x0028A224
		public static Vector2 zx(this Vector3 aVector)
		{
			return new Vector2(aVector.z, aVector.x);
		}

		// Token: 0x06007354 RID: 29524 RVA: 0x0028C038 File Offset: 0x0028A238
		public static Vector2 zy(this Vector3 aVector)
		{
			return new Vector2(aVector.z, aVector.y);
		}

		// Token: 0x06007355 RID: 29525 RVA: 0x0028C04C File Offset: 0x0028A24C
		public static float GetVolumeCubic(this Bounds self)
		{
			return self.size.x * self.size.y * self.size.z;
		}

		// Token: 0x06007356 RID: 29526 RVA: 0x0028C074 File Offset: 0x0028A274
		public static float GetMaxArea2D(this Bounds self)
		{
			return Mathf.Max(Mathf.Max(self.size.x * self.size.y, self.size.y * self.size.z), self.size.x * self.size.z);
		}

		// Token: 0x06007357 RID: 29527 RVA: 0x0028C0D8 File Offset: 0x0028A2D8
		public static Color Opaque(this Color self)
		{
			return new Color(self.r, self.g, self.b, 1f);
		}

		// Token: 0x06007358 RID: 29528 RVA: 0x0028C0F8 File Offset: 0x0028A2F8
		public static void GizmosDrawPlane(Vector3 normal, Vector3 position, Color color, float size = 1f)
		{
			Vector3 vector = Vector3.Cross(normal, (Mathf.Abs(Vector3.Dot(normal, Vector3.forward)) < 0.999f) ? Vector3.forward : Vector3.up).normalized * size;
			Vector3 vector2 = position + vector;
			Vector3 vector3 = position - vector;
			vector = Quaternion.AngleAxis(90f, normal) * vector;
			Vector3 vector4 = position + vector;
			Vector3 vector5 = position - vector;
			Gizmos.matrix = Matrix4x4.identity;
			Gizmos.color = color;
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector4, vector5);
			Gizmos.DrawLine(vector2, vector4);
			Gizmos.DrawLine(vector4, vector3);
			Gizmos.DrawLine(vector3, vector5);
			Gizmos.DrawLine(vector5, vector2);
		}

		// Token: 0x06007359 RID: 29529 RVA: 0x0028C1B0 File Offset: 0x0028A3B0
		public static Plane TranslateCustom(this Plane plane, Vector3 translation)
		{
			plane.distance += Vector3.Dot(translation.normalized, plane.normal) * translation.magnitude;
			return plane;
		}

		// Token: 0x0600735A RID: 29530 RVA: 0x0028C1DC File Offset: 0x0028A3DC
		public static bool IsValid(this Plane plane)
		{
			return plane.normal.sqrMagnitude > 0.5f;
		}

		// Token: 0x0600735B RID: 29531 RVA: 0x0028C200 File Offset: 0x0028A400
		public static Matrix4x4 SampleInMatrix(this Gradient self, int floatPackingPrecision)
		{
			Matrix4x4 result = default(Matrix4x4);
			for (int i = 0; i < 16; i++)
			{
				Color color = self.Evaluate(Mathf.Clamp01((float)i / 15f));
				result[i] = color.PackToFloat(floatPackingPrecision);
			}
			return result;
		}

		// Token: 0x0600735C RID: 29532 RVA: 0x0028C248 File Offset: 0x0028A448
		public static Color[] SampleInArray(this Gradient self, int samplesCount)
		{
			Color[] array = new Color[samplesCount];
			for (int i = 0; i < samplesCount; i++)
			{
				array[i] = self.Evaluate(Mathf.Clamp01((float)i / (float)(samplesCount - 1)));
			}
			return array;
		}

		// Token: 0x0600735D RID: 29533 RVA: 0x0028C284 File Offset: 0x0028A484
		private static Vector4 Vector4_Floor(Vector4 vec)
		{
			return new Vector4(Mathf.Floor(vec.x), Mathf.Floor(vec.y), Mathf.Floor(vec.z), Mathf.Floor(vec.w));
		}

		// Token: 0x0600735E RID: 29534 RVA: 0x0028C2B8 File Offset: 0x0028A4B8
		public static float4 ToFloat4(this Color color)
		{
			return new float4(color.r, color.g, color.b, color.a);
		}

		// Token: 0x0600735F RID: 29535 RVA: 0x0028C2D8 File Offset: 0x0028A4D8
		public static float PackToFloat(this Color color, int floatPackingPrecision)
		{
			Vector4 vector = Utils.Vector4_Floor(color * (float)(floatPackingPrecision - 1));
			return 0f + vector.x * (float)floatPackingPrecision * (float)floatPackingPrecision * (float)floatPackingPrecision + vector.y * (float)floatPackingPrecision * (float)floatPackingPrecision + vector.z * (float)floatPackingPrecision + vector.w;
		}

		// Token: 0x06007360 RID: 29536 RVA: 0x0028C330 File Offset: 0x0028A530
		public static Utils.FloatPackingPrecision GetFloatPackingPrecision()
		{
			if (Utils.ms_FloatPackingPrecision == Utils.FloatPackingPrecision.Undef)
			{
				Utils.ms_FloatPackingPrecision = ((SystemInfo.graphicsShaderLevel >= 35) ? Utils.FloatPackingPrecision.High : Utils.FloatPackingPrecision.Low);
			}
			return Utils.ms_FloatPackingPrecision;
		}

		// Token: 0x06007361 RID: 29537 RVA: 0x0028C354 File Offset: 0x0028A554
		public static void MarkCurrentSceneDirty()
		{
		}

		// Token: 0x04006D24 RID: 27940
		private static Utils.FloatPackingPrecision ms_FloatPackingPrecision;

		// Token: 0x04006D25 RID: 27941
		private const int kFloatPackingHighMinShaderLevel = 35;

		// Token: 0x0200139F RID: 5023
		public enum FloatPackingPrecision
		{
			// Token: 0x04006D27 RID: 27943
			High = 64,
			// Token: 0x04006D28 RID: 27944
			Low = 8,
			// Token: 0x04006D29 RID: 27945
			Undef = 0
		}
	}
}
