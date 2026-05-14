using System;
using UnityEngine;

// Token: 0x020012E5 RID: 4837
public static class PorabolaUtils
{
	// Token: 0x060070DB RID: 28891 RVA: 0x0027F578 File Offset: 0x0027D778
	public static Vector3 SampleParabola(Vector3 start, Vector3 end, float height, float t, bool useLevelDirection = false)
	{
		float num = t * 2f - 1f;
		if (Mathf.Abs(start.y - end.y) < 0.1f)
		{
			Vector3 a = end - start;
			Vector3 result = start + t * a;
			result.y += (-num * num + 1f) * height;
			return result;
		}
		Vector3 vector = end - start;
		Vector3 rhs = end - new Vector3(start.x, end.y, start.z);
		Vector3 lhs = Vector3.Cross(vector, rhs);
		Vector3 a2;
		if (useLevelDirection)
		{
			a2 = Vector3.Cross(lhs, rhs);
		}
		else
		{
			a2 = Vector3.Cross(lhs, vector);
		}
		if (end.y > start.y)
		{
			a2 = -a2;
		}
		return start + t * vector + (-num * num + 1f) * height * a2.normalized;
	}

	// Token: 0x060070DC RID: 28892 RVA: 0x0027F668 File Offset: 0x0027D868
	public static float FindT(Vector3 start, Vector3 end, float height, Vector3 targetPosition, bool useLevelDirection = false)
	{
		float num = 0.01f;
		for (float num2 = 0f; num2 <= 1f; num2 += num)
		{
			if (Vector3.Distance(global::PorabolaUtils.SampleParabola(start, end, height, num2, useLevelDirection), targetPosition) < 0.01f)
			{
				return num2;
			}
		}
		return -1f;
	}

	// Token: 0x060070DD RID: 28893 RVA: 0x0027F6B4 File Offset: 0x0027D8B4
	public static Vector3 RotateAroundWorldAxis(Vector3 point, Vector3 pivot, Vector3 axis, float angle)
	{
		Quaternion rotation = Quaternion.AngleAxis(angle, axis);
		Vector3 point2 = point - pivot;
		Vector3 b = rotation * point2;
		return pivot + b;
	}
}
