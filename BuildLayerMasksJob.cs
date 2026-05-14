using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace AntiHackJobs
{
	// Token: 0x0200142B RID: 5163
	[BurstCompile]
	public struct BuildLayerMasksJob : IJob
	{
		// Token: 0x060075E2 RID: 30178 RVA: 0x002989EC File Offset: 0x00296BEC
		public void Execute()
		{
			foreach (global::AntiHack.Batch batch in this.Batches)
			{
				int value = batch.VehicleLayer ? this.DefaultMask : this.NoVehiclesMask;
				for (int i = 0; i < batch.Count; i++)
				{
					this.LayerMasks.AddNoResize(value);
				}
			}
		}

		// Token: 0x04006F3B RID: 28475
		[WriteOnly]
		public NativeList<int> LayerMasks;

		// Token: 0x04006F3C RID: 28476
		[Unity.Collections.ReadOnly]
		internal NativeArray<global::AntiHack.Batch>.ReadOnly Batches;

		// Token: 0x04006F3D RID: 28477
		[Unity.Collections.ReadOnly]
		public int DefaultMask;

		// Token: 0x04006F3E RID: 28478
		[Unity.Collections.ReadOnly]
		public int NoVehiclesMask;
	}
}
