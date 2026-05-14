using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace CompanionServer.Cameras
{
	// Token: 0x02001426 RID: 5158
	public struct RaycastColliderProcessingJob : IJob
	{
		// Token: 0x060075D2 RID: 30162 RVA: 0x00297EEC File Offset: 0x002960EC
		public void Execute()
		{
			int num = math.min(this.foundCollidersLength[0], this.foundColliders.Length);
			if (num <= 1)
			{
				return;
			}
			RaycastColliderProcessingJob.SortAscending(ref this.foundColliders, 0, num - 1);
			NativeArray<int> nativeArray = new NativeArray<int>(num, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
			int num2 = 0;
			int i = 0;
			while (i < num)
			{
				int num3 = this.foundColliders[i];
				int num4 = 1;
				while (i < num && this.foundColliders[i] == num3)
				{
					num4++;
					i++;
				}
				this.foundColliders[num2] = num3;
				nativeArray[num2] = num4;
				num2++;
			}
			RaycastColliderProcessingJob.SortByDescending(ref this.foundColliders, ref nativeArray, 0, num2 - 1);
			nativeArray.Dispose();
			int value = math.min(num2, 512);
			this.foundCollidersLength[0] = value;
		}

		// Token: 0x060075D3 RID: 30163 RVA: 0x00297FC4 File Offset: 0x002961C4
		private static void SortByDescending(ref NativeArray<int> colliders, ref NativeArray<int> counts, int leftIndex, int rightIndex)
		{
			int i = leftIndex;
			int num = rightIndex;
			int num2 = counts[leftIndex];
			while (i <= num)
			{
				while (counts[i] > num2)
				{
					i++;
				}
				while (counts[num] < num2)
				{
					num--;
				}
				if (i <= num)
				{
					int index = i;
					ref NativeArray<int> ptr = ref colliders;
					int index2 = num;
					int value = colliders[num];
					int value2 = colliders[i];
					colliders[index] = value;
					ptr[index2] = value2;
					index2 = i;
					ptr = ref counts;
					index = num;
					value2 = counts[num];
					value = counts[i];
					counts[index2] = value2;
					ptr[index] = value;
					i++;
					num--;
				}
			}
			if (leftIndex < num)
			{
				RaycastColliderProcessingJob.SortByDescending(ref colliders, ref counts, leftIndex, num);
			}
			if (i < rightIndex)
			{
				RaycastColliderProcessingJob.SortByDescending(ref colliders, ref counts, i, rightIndex);
			}
		}

		// Token: 0x060075D4 RID: 30164 RVA: 0x00298098 File Offset: 0x00296298
		private static void SortAscending(ref NativeArray<int> array, int leftIndex, int rightIndex)
		{
			int i = leftIndex;
			int num = rightIndex;
			int num2 = array[leftIndex];
			while (i <= num)
			{
				while (array[i] < num2)
				{
					i++;
				}
				while (array[num] > num2)
				{
					num--;
				}
				if (i <= num)
				{
					int index = i;
					ref NativeArray<int> ptr = ref array;
					int index2 = num;
					int value = array[num];
					int value2 = array[i];
					array[index] = value;
					ptr[index2] = value2;
					i++;
					num--;
				}
			}
			if (leftIndex < num)
			{
				RaycastColliderProcessingJob.SortAscending(ref array, leftIndex, num);
			}
			if (i < rightIndex)
			{
				RaycastColliderProcessingJob.SortAscending(ref array, i, rightIndex);
			}
		}

		// Token: 0x04006F20 RID: 28448
		public NativeArray<int> foundCollidersLength;

		// Token: 0x04006F21 RID: 28449
		public NativeArray<int> foundColliders;
	}
}
