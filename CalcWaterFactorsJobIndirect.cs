using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace BasePlayerJobs
{
	// Token: 0x020014D8 RID: 5336
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct CalcWaterFactorsJobIndirect : IJob
	{
		// Token: 0x060077BD RID: 30653 RVA: 0x002A2A18 File Offset: 0x002A0C18
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				int index = num;
				global::WaterLevel.WaterInfo waterInfo = this.Infos[num];
				this.Factors[index] = global::WaterLevel.Factor(waterInfo, this.Starts[num], this.Ends[num], this.Radii[num]);
			}
		}

		// Token: 0x04007265 RID: 29285
		[WriteOnly]
		public NativeArray<float> Factors;

		// Token: 0x04007266 RID: 29286
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04007267 RID: 29287
		[Unity.Collections.ReadOnly]
		public NativeArray<global::WaterLevel.WaterInfo>.ReadOnly Infos;

		// Token: 0x04007268 RID: 29288
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Starts;

		// Token: 0x04007269 RID: 29289
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Ends;

		// Token: 0x0400726A RID: 29290
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Radii;
	}
}
