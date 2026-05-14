using System;

// Token: 0x02000BD8 RID: 3032
public class WorldGrid : SingletonComponent<global::WorldGrid>, IClientComponent
{
	// Token: 0x0400479A RID: 18330
	public static bool Paused;

	// Token: 0x0400479B RID: 18331
	public float CellSize = 50f;

	// Token: 0x0400479C RID: 18332
	public float MaxMilliseconds = 0.1f;

	// Token: 0x0400479D RID: 18333
	public const float MaxRefreshDistance = 500f;

	// Token: 0x0400479E RID: 18334
	public const float MinTimeBetweenRefreshes = 1f;
}
