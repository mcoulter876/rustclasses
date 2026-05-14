using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014C4 RID: 5316
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GatherWavesIndicesJobIndirect : IJob
	{
		// Token: 0x0600779A RID: 30618 RVA: 0x002A1E84 File Offset: 0x002A0084
		public void Execute()
		{
			int value = 0;
			int value2 = 0;
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				bool flag = this.Heights[num] < this.WaterLevels[num];
				bool flag2 = (this.Topologies[num] & 384) != 0;
				if (flag && flag2)
				{
					if (this.deepSeaBounds.Contains(this.Positions[num]))
					{
						this.DeepWaveIndices[value2++] = num;
					}
					else
					{
						this.WaveIndices[value++] = num;
					}
				}
			}
			this.WaveIndexCount.Value = value;
			this.DeepWaveIndexCount.Value = value2;
		}

		// Token: 0x040071FB RID: 29179
		[WriteOnly]
		public NativeArray<int> WaveIndices;

		// Token: 0x040071FC RID: 29180
		[WriteOnly]
		public NativeReference<int> WaveIndexCount;

		// Token: 0x040071FD RID: 29181
		[WriteOnly]
		public NativeArray<int> DeepWaveIndices;

		// Token: 0x040071FE RID: 29182
		[WriteOnly]
		public NativeReference<int> DeepWaveIndexCount;

		// Token: 0x040071FF RID: 29183
		public NativeArray<Vector3>.ReadOnly Positions;

		// Token: 0x04007200 RID: 29184
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Topologies;

		// Token: 0x04007201 RID: 29185
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Heights;

		// Token: 0x04007202 RID: 29186
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04007203 RID: 29187
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly WaterLevels;

		// Token: 0x04007204 RID: 29188
		public Bounds deepSeaBounds;
	}
}
