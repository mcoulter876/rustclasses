using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001664 RID: 5732
	public static class FVectorMethods
	{
		// Token: 0x060080AB RID: 32939 RVA: 0x002D5C90 File Offset: 0x002D3E90
		public static Vector3 RandomVector(float rangeA, float rangeB)
		{
			return new Vector3(UnityEngine.Random.Range(rangeA, rangeB), UnityEngine.Random.Range(rangeA, rangeB), UnityEngine.Random.Range(rangeA, rangeB));
		}

		// Token: 0x060080AC RID: 32940 RVA: 0x002D5CAC File Offset: 0x002D3EAC
		public static float VectorSum(Vector3 vector)
		{
			return vector.x + vector.y + vector.z;
		}

		// Token: 0x060080AD RID: 32941 RVA: 0x002D5CC4 File Offset: 0x002D3EC4
		public static Vector3 RandomVectorNoY(float rangeA, float rangeB)
		{
			return new Vector3(UnityEngine.Random.Range(rangeA, rangeB), 0f, UnityEngine.Random.Range(rangeA, rangeB));
		}

		// Token: 0x060080AE RID: 32942 RVA: 0x002D5CE0 File Offset: 0x002D3EE0
		public static Vector3 RandomVectorMinMax(float min, float max)
		{
			float num = 1f;
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				num = -1f;
			}
			float num2 = 1f;
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				num2 = -1f;
			}
			float num3 = 1f;
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				num3 = -1f;
			}
			return new Vector3(UnityEngine.Random.Range(min, max) * num, UnityEngine.Random.Range(min, max) * num2, UnityEngine.Random.Range(min, max) * num3);
		}

		// Token: 0x060080AF RID: 32943 RVA: 0x002D5D50 File Offset: 0x002D3F50
		public static Vector3 RandomVectorNoYMinMax(float min, float max)
		{
			float num = 1f;
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				num = -1f;
			}
			float num2 = 1f;
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				num2 = -1f;
			}
			return new Vector3(UnityEngine.Random.Range(min, max) * num, 0f, UnityEngine.Random.Range(min, max) * num2);
		}

		// Token: 0x060080B0 RID: 32944 RVA: 0x002D5DA8 File Offset: 0x002D3FA8
		public static Vector3 GetUIPositionFromWorldPosition(Vector3 position, Camera camera, RectTransform canvas)
		{
			Vector3 result = camera.WorldToViewportPoint(position);
			result.x *= canvas.sizeDelta.x;
			result.y *= canvas.sizeDelta.y;
			result.x -= canvas.sizeDelta.x * canvas.pivot.x;
			result.y -= canvas.sizeDelta.y * canvas.pivot.y;
			return result;
		}

		// Token: 0x060080B1 RID: 32945 RVA: 0x002D5E30 File Offset: 0x002D4030
		public static Vector2 XOZ(this Vector3 toBeFlattened)
		{
			return new Vector2(toBeFlattened.x, toBeFlattened.z);
		}

		// Token: 0x060080B2 RID: 32946 RVA: 0x002D5E44 File Offset: 0x002D4044
		public static Vector3 XOZ(this Vector3 toBeFlattened, float yValue = 0f)
		{
			return new Vector3(toBeFlattened.x, yValue, toBeFlattened.z);
		}

		// Token: 0x060080B3 RID: 32947 RVA: 0x002D5E58 File Offset: 0x002D4058
		public static float DistanceTopDown(Vector3 from, Vector3 to)
		{
			return Vector2.Distance(from.XOZ(), to.XOZ());
		}

		// Token: 0x060080B4 RID: 32948 RVA: 0x002D5E6C File Offset: 0x002D406C
		public static float DistanceTopDownManhattan(Vector3 from, Vector3 to)
		{
			return Mathf.Abs(from.x - to.x) + Mathf.Abs(from.z - to.z);
		}

		// Token: 0x060080B5 RID: 32949 RVA: 0x002D5E94 File Offset: 0x002D4094
		public static float BoundsSizeOnAxis(this Bounds bounds, Vector3 normalized)
		{
			return Vector3.Scale(bounds.size, normalized).magnitude;
		}

		// Token: 0x060080B6 RID: 32950 RVA: 0x002D5EB8 File Offset: 0x002D40B8
		public static Vector3 ChooseDominantAxis(Vector3 axis)
		{
			Vector3 vector = new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z));
			if (vector.x > vector.y)
			{
				if (vector.z > vector.x)
				{
					return new Vector3(0f, 0f, (axis.z > 0f) ? 1f : -1f);
				}
				return new Vector3((axis.x > 0f) ? 1f : -1f, 0f, 0f);
			}
			else
			{
				if (vector.z > vector.y)
				{
					return new Vector3(0f, 0f, (axis.z > 0f) ? 1f : -1f);
				}
				return new Vector3(0f, (axis.y > 0f) ? 1f : -1f, 0f);
			}
		}

		// Token: 0x060080B7 RID: 32951 RVA: 0x002D5FBC File Offset: 0x002D41BC
		public static Vector3 GetRounded(Vector3 dir)
		{
			return new Vector3(Mathf.Round(dir.x), Mathf.Round(dir.y), Mathf.Round(dir.z));
		}

		// Token: 0x060080B8 RID: 32952 RVA: 0x002D5FE4 File Offset: 0x002D41E4
		public static Vector3 GetCounterAxis(Vector3 axis)
		{
			return new Vector3(axis.z, axis.x, axis.y);
		}

		// Token: 0x060080B9 RID: 32953 RVA: 0x002D6000 File Offset: 0x002D4200
		public static Color GetAxisColor(Vector3 axis, float alpha = 0.75f)
		{
			return new Color(axis.z, axis.x, axis.y, alpha);
		}

		// Token: 0x060080BA RID: 32954 RVA: 0x002D601C File Offset: 0x002D421C
		public static Vector3 FlattenVector(Vector3 v, float to = 90f)
		{
			v.x = Mathf.Round(v.x / to) * to;
			v.y = Mathf.Round(v.y / to) * to;
			v.z = Mathf.Round(v.z / to) * to;
			return v;
		}

		// Token: 0x060080BB RID: 32955 RVA: 0x002D606C File Offset: 0x002D426C
		public static Vector3 FlattenVectorFlr(Vector3 v, float to = 90f)
		{
			v.x = Mathf.Floor(v.x / to) * to;
			v.y = Mathf.Floor(v.y / to) * to;
			v.z = Mathf.Floor(v.z / to) * to;
			return v;
		}

		// Token: 0x060080BC RID: 32956 RVA: 0x002D60BC File Offset: 0x002D42BC
		public static Vector3 FlattenVectorCeil(Vector3 v, float to = 90f)
		{
			v.x = Mathf.Ceil(v.x / to) * to;
			v.y = Mathf.Ceil(v.y / to) * to;
			v.z = Mathf.Ceil(v.z / to) * to;
			return v;
		}

		// Token: 0x060080BD RID: 32957 RVA: 0x002D610C File Offset: 0x002D430C
		public static Vector3 FlattenVector(Vector3 v, Vector3 to)
		{
			v.x = Mathf.Round(v.x / to.x) * to.x;
			v.y = Mathf.Round(v.y / to.y) * to.y;
			v.z = Mathf.Round(v.z / to.z) * to.z;
			return v;
		}

		// Token: 0x060080BE RID: 32958 RVA: 0x002D617C File Offset: 0x002D437C
		public static Vector3Int V3toV3Int(Vector3 v)
		{
			return new Vector3Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y), Mathf.RoundToInt(v.z));
		}

		// Token: 0x060080BF RID: 32959 RVA: 0x002D61A4 File Offset: 0x002D43A4
		public static Vector3 FlattenNormal(Quaternion orientation, Vector3? forward = null, float to = 90f)
		{
			Vector3 point = (forward == null) ? Vector3.forward : forward.Value;
			return Quaternion.Euler(FVectorMethods.FlattenVector(orientation.eulerAngles, to)) * point;
		}

		// Token: 0x060080C0 RID: 32960 RVA: 0x002D61E4 File Offset: 0x002D43E4
		public static Vector3 EqualVector(float valueAll)
		{
			return new Vector3(valueAll, valueAll, valueAll);
		}

		// Token: 0x060080C1 RID: 32961 RVA: 0x002D61F0 File Offset: 0x002D43F0
		public static Quaternion FlattenRotation(Quaternion orientation, float to = 90f)
		{
			return Quaternion.Euler(FVectorMethods.FlattenVector(orientation.eulerAngles, to));
		}
	}
}
