using System;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class BiomeBenchmarkScene : global::BenchmarkScene
{
	// Token: 0x0400005C RID: 92
	[Header("Biome Benchmark")]
	public uint IslandWidth = 300U;

	// Token: 0x0400005D RID: 93
	public uint IslandHeight = 1000U;

	// Token: 0x0400005E RID: 94
	public uint IslandGap = 50U;

	// Token: 0x0400005F RID: 95
	public float FlyingSpeed = 16f;

	// Token: 0x04000060 RID: 96
	public GameObject WorldSetupPrefab;

	// Token: 0x04000061 RID: 97
	public global::TerrainConfig TerrainConfig;

	// Token: 0x04000062 RID: 98
	public TerrainBiome.Enum BiomesToTest = (TerrainBiome.Enum)(-1);

	// Token: 0x04000063 RID: 99
	public float StreamingPause = 4f;

	// Token: 0x04000064 RID: 100
	[Header("Biome Benchmark - Debug")]
	public bool DebugMode;

	// Token: 0x04000065 RID: 101
	[Range(0f, 4f)]
	public int DebugIslandNum;

	// Token: 0x04000066 RID: 102
	[Range(0f, 1f)]
	public float DebugProgress;
}
