using System;
using UnityEngine;

// Token: 0x02000AF3 RID: 2803
public static class LODUtil
{
	// Token: 0x060055C9 RID: 21961 RVA: 0x001E8534 File Offset: 0x001E6734
	public static float GetDistance(Transform transform, global::LODDistanceMode mode = global::LODDistanceMode.XYZ)
	{
		return global::LODUtil.GetDistance(transform.position, mode);
	}

	// Token: 0x060055CA RID: 21962 RVA: 0x001E8544 File Offset: 0x001E6744
	public static float GetDistance(Vector3 meshPos, global::LODDistanceMode mode = global::LODDistanceMode.XYZ)
	{
		return 1000f;
	}

	// Token: 0x060055CB RID: 21963 RVA: 0x001E854C File Offset: 0x001E674C
	private static float GetDistanceInternal(Vector3 cameraPos, Vector3 worldPos, global::LODDistanceMode mode)
	{
		switch (mode)
		{
		case global::LODDistanceMode.XYZ:
			return Vector3.Distance(cameraPos, worldPos);
		case global::LODDistanceMode.XZ:
			return Vector3Ex.Distance2D(cameraPos, worldPos);
		case global::LODDistanceMode.Y:
			return Mathf.Abs(cameraPos.y - worldPos.y);
		default:
			return 1000f;
		}
	}

	// Token: 0x060055CC RID: 21964 RVA: 0x001E858C File Offset: 0x001E678C
	public static float VerifyDistance(float distance)
	{
		return Mathf.Min(500f, distance);
	}

	// Token: 0x060055CD RID: 21965 RVA: 0x001E859C File Offset: 0x001E679C
	public static global::LODEnvironmentMode DetermineEnvironmentMode(Transform transform)
	{
		if (transform.CompareTag("OnlyVisibleUnderground") || transform.root.CompareTag("OnlyVisibleUnderground"))
		{
			return global::LODEnvironmentMode.Underground;
		}
		return global::LODEnvironmentMode.Default;
	}

	// Token: 0x040043ED RID: 17389
	public const float DefaultDistance = 1000f;

	// Token: 0x040043EE RID: 17390
	public const float FarCameraDistance = 30f;
}
