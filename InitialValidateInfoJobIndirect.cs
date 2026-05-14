using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014C8 RID: 5320
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct InitialValidateInfoJobIndirect : IJob
	{
		// Token: 0x0600779E RID: 30622 RVA: 0x002A209C File Offset: 0x002A029C
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				Vector3 vector = this.Starts[index];
				Vector3 vector2 = this.Ends[index];
				float num = this.Radii[index];
				float minY = Mathf.Min(vector.y, vector2.y) - num;
				float maxY = Mathf.Max(vector.y, vector2.y) + num;
				this.Results[index] = global::WaterLevel.InitialValidate(minY, maxY, this.WaterHeights[index], this.TerrainHeights[index]);
			}
		}

		// Token: 0x04007212 RID: 29202
		[WriteOnly]
		public NativeArray<global::WaterLevel.WaterInfo> Results;

		// Token: 0x04007213 RID: 29203
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x04007214 RID: 29204
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Ends;

		// Token: 0x04007215 RID: 29205
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;

		// Token: 0x04007216 RID: 29206
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly WaterHeights;

		// Token: 0x04007217 RID: 29207
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly TerrainHeights;

		// Token: 0x04007218 RID: 29208
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
