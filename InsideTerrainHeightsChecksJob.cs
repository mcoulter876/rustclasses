using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace AntiHackJobs
{
	// Token: 0x02001430 RID: 5168
	[BurstCompile]
	public struct InsideTerrainHeightsChecksJob : IJob
	{
		// Token: 0x060075E7 RID: 30183 RVA: 0x00298DC4 File Offset: 0x00296FC4
		public void Execute()
		{
			int num = 0;
			for (int i = 0; i < this.Posi.Length; i++)
			{
				Vector3 vector = this.Posi[i];
				float num2 = vector.y + this.TerrainPadding;
				float num3 = this.HeightMapHeights[i];
				float num4 = this.TerrainHeights[i];
				if (num2 > num3 || num2 > num4)
				{
					this.Results[i] = false;
				}
				else
				{
					this.IndicesToCheck.AddNoResize(i);
					this.PosiToCheck[num] = vector;
					this.RadiiToCheck[num] = this.RadiusToCheck;
					num++;
				}
			}
		}

		// Token: 0x04006F54 RID: 28500
		[WriteOnly]
		public NativeArray<bool> Results;

		// Token: 0x04006F55 RID: 28501
		[WriteOnly]
		public NativeList<int> IndicesToCheck;

		// Token: 0x04006F56 RID: 28502
		[WriteOnly]
		public NativeArray<Vector3> PosiToCheck;

		// Token: 0x04006F57 RID: 28503
		[WriteOnly]
		public NativeArray<float> RadiiToCheck;

		// Token: 0x04006F58 RID: 28504
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Posi;

		// Token: 0x04006F59 RID: 28505
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly HeightMapHeights;

		// Token: 0x04006F5A RID: 28506
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly TerrainHeights;

		// Token: 0x04006F5B RID: 28507
		[Unity.Collections.ReadOnly]
		public float TerrainPadding;

		// Token: 0x04006F5C RID: 28508
		[Unity.Collections.ReadOnly]
		public float RadiusToCheck;
	}
}
