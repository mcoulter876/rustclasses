using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace BasePlayerJobs
{
	// Token: 0x020014D5 RID: 5333
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct UpdateWaterCache : IJob
	{
		// Token: 0x060077BA RID: 30650 RVA: 0x002A28D0 File Offset: 0x002A0AD0
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				ref global::BasePlayer.CachedState ptr = ref UnsafeUtility.ArrayElementAsRef<global::BasePlayer.CachedState>(this.States.GetUnsafePtr<global::BasePlayer.CachedState>(), index);
				ptr.WaterFactor = this.Factors[index];
				ptr.WaterInfo = this.Infos[index];
				ptr.IsSwimming = global::BasePlayer.IsSwimming(ptr.WaterFactor);
			}
		}

		// Token: 0x04007259 RID: 29273
		[WriteOnly]
		public NativeArray<global::BasePlayer.CachedState> States;

		// Token: 0x0400725A RID: 29274
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly Factors;

		// Token: 0x0400725B RID: 29275
		[Unity.Collections.ReadOnly]
		public NativeArray<global::WaterLevel.WaterInfo>.ReadOnly Infos;

		// Token: 0x0400725C RID: 29276
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
