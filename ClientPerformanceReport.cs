using System;

// Token: 0x020006DB RID: 1755
[JsonModel]
public struct ClientPerformanceReport
{
	// Token: 0x04002FF2 RID: 12274
	public int request_id;

	// Token: 0x04002FF3 RID: 12275
	public string user_id;

	// Token: 0x04002FF4 RID: 12276
	public float fps_average;

	// Token: 0x04002FF5 RID: 12277
	public int fps;

	// Token: 0x04002FF6 RID: 12278
	public int frame_id;

	// Token: 0x04002FF7 RID: 12279
	public float frame_time;

	// Token: 0x04002FF8 RID: 12280
	public float frame_time_average;

	// Token: 0x04002FF9 RID: 12281
	public long memory_system;

	// Token: 0x04002FFA RID: 12282
	public long memory_collections;

	// Token: 0x04002FFB RID: 12283
	public long memory_managed_heap;

	// Token: 0x04002FFC RID: 12284
	public float realtime_since_startup;

	// Token: 0x04002FFD RID: 12285
	public bool streamer_mode;

	// Token: 0x04002FFE RID: 12286
	public int ping;

	// Token: 0x04002FFF RID: 12287
	public int tasks_invokes;

	// Token: 0x04003000 RID: 12288
	public int tasks_load_balancer;

	// Token: 0x04003001 RID: 12289
	public int workshop_skins_queued;
}
