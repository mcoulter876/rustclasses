using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GamePhysicsJobs
{
	// Token: 0x020015A9 RID: 5545
	[BurstCompile]
	public struct RemoveLayerMaskJob : IJob
	{
		// Token: 0x06007BD2 RID: 31698 RVA: 0x002BB4B8 File Offset: 0x002B96B8
		public void Execute()
		{
			for (int i = 0; i < this.ShouldIgnore.Length; i++)
			{
				if (this.ShouldIgnore[i])
				{
					ref NativeArray<int> ptr = ref this.LayerMasks;
					int index = i;
					ptr[index] &= ~this.MaskToRemove;
				}
			}
		}

		// Token: 0x04007690 RID: 30352
		public NativeArray<int> LayerMasks;

		// Token: 0x04007691 RID: 30353
		[Unity.Collections.ReadOnly]
		public NativeArray<bool>.ReadOnly ShouldIgnore;

		// Token: 0x04007692 RID: 30354
		[Unity.Collections.ReadOnly]
		public int MaskToRemove;
	}
}
