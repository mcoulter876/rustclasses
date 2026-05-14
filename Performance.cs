using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using Rust.Workshop;
using UnityEngine;

// Token: 0x020006F2 RID: 1778
public class Performance : SingletonComponent<global::Performance>
{
	// Token: 0x0600432E RID: 17198 RVA: 0x00193E88 File Offset: 0x00192088
	private void Update()
	{
		global::Performance.frameTimes[Time.frameCount % 1000] = (int)(1000f * Time.deltaTime);
		using (TimeWarning.New("FPSTimer", 0))
		{
			this.FPSTimer();
		}
	}

	// Token: 0x0600432F RID: 17199 RVA: 0x00193EE0 File Offset: 0x001920E0
	public List<int> GetFrameTimes(int requestedStart, int maxCount, out int startIndex)
	{
		startIndex = Math.Max(requestedStart, Math.Max(Time.frameCount - 1000 - 1, 0));
		int num = Math.Min(Math.Min(1000, maxCount), Time.frameCount);
		List<int> list = Pool.Get<List<int>>();
		for (int i = 0; i < num; i++)
		{
			int num2 = (startIndex + i) % 1000;
			list.Add(global::Performance.frameTimes[num2]);
		}
		return list;
	}

	// Token: 0x06004330 RID: 17200 RVA: 0x00193F4C File Offset: 0x0019214C
	private void FPSTimer()
	{
		this.frames++;
		this.time += Time.unscaledDeltaTime;
		if (this.time < 1f)
		{
			return;
		}
		long memoryCollections = global::Performance.current.memoryCollections;
		global::Performance.current.frameID = Time.frameCount;
		global::Performance.current.frameRate = this.frames;
		global::Performance.current.frameTime = this.time / (float)this.frames * 1000f;
		checked
		{
			global::Performance.frameRateHistory[(int)((IntPtr)(global::Performance.cycles % unchecked((long)global::Performance.frameRateHistory.Length)))] = global::Performance.current.frameRate;
			global::Performance.frameTimeHistory[(int)((IntPtr)(global::Performance.cycles % unchecked((long)global::Performance.frameTimeHistory.Length)))] = global::Performance.current.frameTime;
			global::Performance.current.frameRateAverage = this.AverageFrameRate();
			global::Performance.current.frameTimeAverage = this.AverageFrameTime();
		}
		global::Performance.current.memoryUsageSystem = (long)global::SystemInfoEx.systemMemoryUsed;
		global::Performance.current.memoryAllocations = Rust.GC.GetTotalMemory();
		global::Performance.current.memoryCollections = (long)Rust.GC.CollectionCount();
		global::Performance.current.loadBalancerTasks = (long)global::LoadBalancer.Count();
		global::Performance.current.invokeHandlerTasks = (long)InvokeHandler.Count();
		global::Performance.current.workshopSkinsQueued = (long)Rust.Workshop.WorkshopSkin.QueuedCount;
		global::Performance.current.performanceSample = global::PerformanceMetrics.PerformancePerSecond;
		global::PerformanceMetrics.PerformancePerSecond = default(global::PerformanceSamplePoint);
		global::Performance.current.gcTriggered = (memoryCollections != global::Performance.current.memoryCollections);
		this.frames = 0;
		this.time = 0f;
		global::Performance.cycles += 1L;
		global::Performance.report = global::Performance.current;
	}

	// Token: 0x06004331 RID: 17201 RVA: 0x001940EC File Offset: 0x001922EC
	private float AverageFrameRate()
	{
		float num = 0f;
		int num2 = Math.Min(global::Performance.frameRateHistory.Length, (int)global::Performance.cycles);
		for (int i = 0; i < num2; i++)
		{
			num += (float)global::Performance.frameRateHistory[i];
		}
		return num / (float)num2;
	}

	// Token: 0x06004332 RID: 17202 RVA: 0x00194130 File Offset: 0x00192330
	private float AverageFrameTime()
	{
		float num = 0f;
		int num2 = Math.Min(global::Performance.frameTimeHistory.Length, (int)global::Performance.cycles);
		for (int i = 0; i < global::Performance.frameTimeHistory.Length; i++)
		{
			num += global::Performance.frameTimeHistory[i];
		}
		return num / (float)num2;
	}

	// Token: 0x0400302A RID: 12330
	public static global::Performance.Tick current;

	// Token: 0x0400302B RID: 12331
	public static global::Performance.Tick report;

	// Token: 0x0400302C RID: 12332
	public const int FrameHistoryCount = 1000;

	// Token: 0x0400302D RID: 12333
	private const int HistoryLength = 60;

	// Token: 0x0400302E RID: 12334
	private static long cycles = 0L;

	// Token: 0x0400302F RID: 12335
	private static int[] frameRateHistory = new int[60];

	// Token: 0x04003030 RID: 12336
	private static float[] frameTimeHistory = new float[60];

	// Token: 0x04003031 RID: 12337
	private static int[] frameTimes = new int[1000];

	// Token: 0x04003032 RID: 12338
	private int frames;

	// Token: 0x04003033 RID: 12339
	private float time;

	// Token: 0x020006F3 RID: 1779
	public struct Tick
	{
		// Token: 0x04003034 RID: 12340
		public int frameID;

		// Token: 0x04003035 RID: 12341
		public int frameRate;

		// Token: 0x04003036 RID: 12342
		public float frameTime;

		// Token: 0x04003037 RID: 12343
		public float frameRateAverage;

		// Token: 0x04003038 RID: 12344
		public float frameTimeAverage;

		// Token: 0x04003039 RID: 12345
		public long memoryUsageSystem;

		// Token: 0x0400303A RID: 12346
		public long memoryAllocations;

		// Token: 0x0400303B RID: 12347
		public long memoryCollections;

		// Token: 0x0400303C RID: 12348
		public long loadBalancerTasks;

		// Token: 0x0400303D RID: 12349
		public long invokeHandlerTasks;

		// Token: 0x0400303E RID: 12350
		public long workshopSkinsQueued;

		// Token: 0x0400303F RID: 12351
		public int ping;

		// Token: 0x04003040 RID: 12352
		public bool gcTriggered;

		// Token: 0x04003041 RID: 12353
		public global::PerformanceSamplePoint performanceSample;
	}

	// Token: 0x020006F4 RID: 1780
	private struct LagSpike
	{
		// Token: 0x04003042 RID: 12354
		public int Index;

		// Token: 0x04003043 RID: 12355
		public int Time;
	}
}
