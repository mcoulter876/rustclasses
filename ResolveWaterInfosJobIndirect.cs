using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014CE RID: 5326
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ResolveWaterInfosJobIndirect : IJob
	{
		// Token: 0x060077A4 RID: 30628 RVA: 0x002A2408 File Offset: 0x002A0608
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				ref Vector3 ptr = this.Starts[index];
				Vector3 vector = this.Ends[index];
				float num = this.Radii[index];
				float num2 = Mathf.Min(ptr.y, vector.y) - num;
				float num3 = this.WaterHeights[index];
				float num4 = this.TerrainHeights[index];
				ref global::WaterLevel.WaterInfo ptr2 = ref UnsafeUtility.ArrayElementAsRef<global::WaterLevel.WaterInfo>(this.Infos.GetUnsafePtr<global::WaterLevel.WaterInfo>(), index);
				ptr2.currentDepth = Mathf.Max(0f, num3 - num2);
				ptr2.overallDepth = Mathf.Max(0f, num3 - num4);
				ptr2.surfaceLevel = num3;
				ptr2.terrainHeight = num4;
			}
		}

		// Token: 0x04007231 RID: 29233
		public NativeArray<global::WaterLevel.WaterInfo> Infos;

		// Token: 0x04007232 RID: 29234
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x04007233 RID: 29235
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Ends;

		// Token: 0x04007234 RID: 29236
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;

		// Token: 0x04007235 RID: 29237
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly WaterHeights;

		// Token: 0x04007236 RID: 29238
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly TerrainHeights;

		// Token: 0x04007237 RID: 29239
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
