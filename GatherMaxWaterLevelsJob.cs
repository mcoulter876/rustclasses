using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014C2 RID: 5314
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GatherMaxWaterLevelsJob : IJob
	{
		// Token: 0x06007798 RID: 30616 RVA: 0x002A1DB8 File Offset: 0x0029FFB8
		public void Execute()
		{
			for (int i = 0; i < this.Positions.Length; i++)
			{
				this.WaterLevels[i] = (this.DeepSeaBounds.Contains(this.Positions[i]) ? this.waterLevelDeep : this.waterLevelMain);
			}
		}

		// Token: 0x040071F1 RID: 29169
		[WriteOnly]
		public NativeArray<float> WaterLevels;

		// Token: 0x040071F2 RID: 29170
		public NativeArray<Vector3>.ReadOnly Positions;

		// Token: 0x040071F3 RID: 29171
		public Bounds DeepSeaBounds;

		// Token: 0x040071F4 RID: 29172
		public float waterLevelMain;

		// Token: 0x040071F5 RID: 29173
		public float waterLevelDeep;
	}
}
