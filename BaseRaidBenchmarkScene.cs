using System;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class BaseRaidBenchmarkScene : global::BenchmarkScene
{
	// Token: 0x04000050 RID: 80
	[Header("Base Raid Benchmark")]
	public GameObject WorldSetupPrefab;

	// Token: 0x04000051 RID: 81
	public global::TerrainConfig TerrainConfig;

	// Token: 0x04000052 RID: 82
	public global::GameObjectRef PlayerPrefab;

	// Token: 0x04000053 RID: 83
	public global::GameObjectRef ClientPrefab;

	// Token: 0x04000054 RID: 84
	public global::GameObjectRef SoundManagerPrefab;

	// Token: 0x04000055 RID: 85
	public global::BaseRaidBenchmarkScene.RunConfig[] Runs;

	// Token: 0x02000022 RID: 34
	[Serializable]
	public struct RunConfig
	{
		// Token: 0x04000056 RID: 86
		public string Name;

		// Token: 0x04000057 RID: 87
		public int PlayerCount;

		// Token: 0x04000058 RID: 88
		public int BaseCount;

		// Token: 0x04000059 RID: 89
		public TextAsset[] BaseJsons;

		// Token: 0x0400005A RID: 90
		public bool SpawnBaseInMiddle;

		// Token: 0x0400005B RID: 91
		public TextAsset MiddleBase;
	}
}
