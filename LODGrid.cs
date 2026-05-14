using System;

// Token: 0x02000AF0 RID: 2800
public class LODGrid : SingletonComponent<global::LODGrid>, IClientComponent
{
	// Token: 0x040043E1 RID: 17377
	public static bool Paused = false;

	// Token: 0x040043E2 RID: 17378
	public static bool RefreshDisabled = false;

	// Token: 0x040043E3 RID: 17379
	public float CellSize = 50f;

	// Token: 0x040043E4 RID: 17380
	public const float MaxRefreshDistance = 500f;

	// Token: 0x040043E5 RID: 17381
	public static float TreeMeshDistance = 500f;

	// Token: 0x040043E6 RID: 17382
	public const float MinTimeBetweenRefreshes = 1f;
}
