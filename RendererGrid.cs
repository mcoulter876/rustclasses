using System;

// Token: 0x02000AE0 RID: 2784
public class RendererGrid : SingletonComponent<global::RendererGrid>, IClientComponent
{
	// Token: 0x040043BF RID: 17343
	public static bool Paused;

	// Token: 0x040043C0 RID: 17344
	public global::GameObjectRef BatchPrefab;

	// Token: 0x040043C1 RID: 17345
	public float CellSize = 50f;

	// Token: 0x040043C2 RID: 17346
	public float MaxMilliseconds = 0.1f;

	// Token: 0x040043C3 RID: 17347
	public const float MinTimeBetweenRefreshes = 1f;
}
