using System;
using Unity.Collections;
using Unity.Jobs;

namespace CompanionServer.Cameras
{
	// Token: 0x02001422 RID: 5154
	public struct RaycastBufferSetupJob : IJob
	{
		// Token: 0x060075C8 RID: 30152 RVA: 0x002978CC File Offset: 0x00295ACC
		public void Execute()
		{
			if (this.colliderIds.Length > 1)
			{
				RaycastBufferSetupJob.SortByAscending(ref this.colliderIds, ref this.colliderMaterials, 0, this.colliderIds.Length - 1);
			}
			for (int i = 0; i < this.colliderHits.Length; i++)
			{
				this.colliderHits[i] = 0;
			}
		}

		// Token: 0x060075C9 RID: 30153 RVA: 0x0029792C File Offset: 0x00295B2C
		private static void SortByAscending(ref NativeArray<int> colliderIds, ref NativeArray<byte> colliderMaterials, int leftIndex, int rightIndex)
		{
			int i = leftIndex;
			int num = rightIndex;
			int num2 = colliderIds[leftIndex];
			while (i <= num)
			{
				while (colliderIds[i] < num2)
				{
					i++;
				}
				while (colliderIds[num] > num2)
				{
					num--;
				}
				if (i <= num)
				{
					int index = i;
					ref NativeArray<int> ptr = ref colliderIds;
					int index2 = num;
					int value = colliderIds[num];
					int value2 = colliderIds[i];
					colliderIds[index] = value;
					ptr[index2] = value2;
					index2 = i;
					ref NativeArray<byte> ptr2 = ref colliderMaterials;
					index = num;
					byte value3 = colliderMaterials[num];
					byte value4 = colliderMaterials[i];
					colliderMaterials[index2] = value3;
					ptr2[index] = value4;
					i++;
					num--;
				}
			}
			if (leftIndex < num)
			{
				RaycastBufferSetupJob.SortByAscending(ref colliderIds, ref colliderMaterials, leftIndex, num);
			}
			if (i < rightIndex)
			{
				RaycastBufferSetupJob.SortByAscending(ref colliderIds, ref colliderMaterials, i, rightIndex);
			}
		}

		// Token: 0x04006F05 RID: 28421
		public NativeArray<int> colliderIds;

		// Token: 0x04006F06 RID: 28422
		public NativeArray<byte> colliderMaterials;

		// Token: 0x04006F07 RID: 28423
		[WriteOnly]
		public NativeArray<int> colliderHits;
	}
}
