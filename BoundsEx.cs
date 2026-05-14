using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001286 RID: 4742
public static class BoundsEx
{
	// Token: 0x06006EFF RID: 28415 RVA: 0x00275F20 File Offset: 0x00274120
	public static Bounds XZ3D(this Bounds bounds)
	{
		return new Bounds(bounds.center.XZ3D(), bounds.size.XZ3D());
	}

	// Token: 0x06006F00 RID: 28416 RVA: 0x00275F40 File Offset: 0x00274140
	public static Bounds Transform(this Bounds bounds, Matrix4x4 matrix)
	{
		Vector3 center = matrix.MultiplyPoint3x4(bounds.center);
		Vector3 extents = bounds.extents;
		Vector3 vector = matrix.MultiplyVector(new Vector3(extents.x, 0f, 0f));
		Vector3 vector2 = matrix.MultiplyVector(new Vector3(0f, extents.y, 0f));
		Vector3 vector3 = matrix.MultiplyVector(new Vector3(0f, 0f, extents.z));
		extents.x = Mathf.Abs(vector.x) + Mathf.Abs(vector2.x) + Mathf.Abs(vector3.x);
		extents.y = Mathf.Abs(vector.y) + Mathf.Abs(vector2.y) + Mathf.Abs(vector3.y);
		extents.z = Mathf.Abs(vector.z) + Mathf.Abs(vector2.z) + Mathf.Abs(vector3.z);
		return new Bounds
		{
			center = center,
			extents = extents
		};
	}

	// Token: 0x06006F01 RID: 28417 RVA: 0x00276058 File Offset: 0x00274258
	public static Rect ToScreenRect(this Bounds b, Camera cam)
	{
		Rect result;
		using (TimeWarning.New("Bounds.ToScreenRect", 0))
		{
			global::BoundsEx.pts[0] = cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y + b.extents.y, b.center.z + b.extents.z));
			global::BoundsEx.pts[1] = cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y + b.extents.y, b.center.z - b.extents.z));
			global::BoundsEx.pts[2] = cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y - b.extents.y, b.center.z + b.extents.z));
			global::BoundsEx.pts[3] = cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y - b.extents.y, b.center.z - b.extents.z));
			global::BoundsEx.pts[4] = cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y + b.extents.y, b.center.z + b.extents.z));
			global::BoundsEx.pts[5] = cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y + b.extents.y, b.center.z - b.extents.z));
			global::BoundsEx.pts[6] = cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y - b.extents.y, b.center.z + b.extents.z));
			global::BoundsEx.pts[7] = cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y - b.extents.y, b.center.z - b.extents.z));
			Vector3 vector = global::BoundsEx.pts[0];
			Vector3 vector2 = global::BoundsEx.pts[0];
			for (int i = 1; i < global::BoundsEx.pts.Length; i++)
			{
				vector = Vector3.Min(vector, global::BoundsEx.pts[i]);
				vector2 = Vector3.Max(vector2, global::BoundsEx.pts[i]);
			}
			result = Rect.MinMaxRect(vector.x, vector.y, vector2.x, vector2.y);
		}
		return result;
	}

	// Token: 0x06006F02 RID: 28418 RVA: 0x00276410 File Offset: 0x00274610
	public static Rect ToCanvasRect(this Bounds b, RectTransform target, Camera cam)
	{
		Rect result = b.ToScreenRect(cam);
		result.min = result.min.ToCanvas(target, null);
		result.max = result.max.ToCanvas(target, null);
		return result;
	}

	// Token: 0x06006F03 RID: 28419 RVA: 0x00276450 File Offset: 0x00274650
	public static float InnerDistToEdge2D(this Bounds b, Vector3 point)
	{
		float a = Mathf.Abs(point.x - b.min.x);
		float a2 = Mathf.Abs(point.x - b.max.x);
		float a3 = Mathf.Abs(point.z - b.min.z);
		float b2 = Mathf.Abs(point.z - b.max.z);
		return Mathf.Min(a, Mathf.Min(a2, Mathf.Min(a3, b2)));
	}

	// Token: 0x06006F04 RID: 28420 RVA: 0x002764D4 File Offset: 0x002746D4
	public static float MaxExtent(this Bounds b)
	{
		return Mathf.Max(b.extents.x, Mathf.Max(b.extents.y, b.extents.z));
	}

	// Token: 0x06006F05 RID: 28421 RVA: 0x00276504 File Offset: 0x00274704
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 Top(this Bounds b)
	{
		return b.center + Vector3.up * b.extents.y;
	}

	// Token: 0x06006F06 RID: 28422 RVA: 0x00276528 File Offset: 0x00274728
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNonZero(this Bounds b)
	{
		return b.extents != Vector3.zero;
	}

	// Token: 0x04006858 RID: 26712
	private static Vector3[] pts = new Vector3[8];
}
