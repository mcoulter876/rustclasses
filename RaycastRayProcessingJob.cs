using System;
using System.Threading;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace CompanionServer.Cameras
{
	// Token: 0x02001424 RID: 5156
	public struct RaycastRayProcessingJob : IJobParallelFor
	{
		// Token: 0x060075CB RID: 30155 RVA: 0x00297ADC File Offset: 0x00295CDC
		public void Execute(int index)
		{
			ref readonly RaycastHit @readonly = ref this.raycastHits.GetReadonly(index);
			int colliderId = @readonly.GetColliderId();
			bool flag = colliderId != 0;
			byte b = 0;
			if (flag)
			{
				int num = Interlocked.Increment(this.foundCollidersIndex.Get(0));
				if (num <= this.foundColliders.Length)
				{
					this.foundColliders[num - 1] = colliderId;
				}
				int num2 = RaycastRayProcessingJob.BinarySearch(this.colliderIds, colliderId);
				if (num2 >= 0)
				{
					b = this.colliderMaterials[num2];
					Interlocked.Increment(this.colliderHits.Get(num2));
				}
			}
			float distance;
			RaycastHit raycastHit;
			if (!flag)
			{
				distance = this.farPlane;
			}
			else
			{
				raycastHit = @readonly;
				distance = raycastHit.distance;
			}
			float num3 = distance;
			if (b == 7)
			{
				b = 0;
				num3 *= 1.1f;
			}
			float num4 = math.clamp(num3 / this.farPlane, 0f, 1f);
			float3 x = this.cameraForward;
			raycastHit = @readonly;
			float num5 = math.max(math.dot(x, raycastHit.normal), 0f);
			ushort num6 = (ushort)(num4 * 1023f);
			byte b2 = (byte)(num5 * 63f);
			this.outputs[index] = (num6 >> 8 << 24 | (int)(num6 & 255) << 16 | (int)b2 << 8 | (int)b);
		}

		// Token: 0x060075CC RID: 30156 RVA: 0x00297C18 File Offset: 0x00295E18
		private static int BinarySearch(NativeArray<int> haystack, int needle)
		{
			int i = 0;
			int num = haystack.Length - 1;
			while (i <= num)
			{
				int num2 = i + (num - i / 2);
				int num3 = RaycastRayProcessingJob.Compare(haystack[num2], needle);
				if (num3 == 0)
				{
					return num2;
				}
				if (num3 < 0)
				{
					i = num2 + 1;
				}
				else
				{
					num = num2 - 1;
				}
			}
			return ~i;
		}

		// Token: 0x060075CD RID: 30157 RVA: 0x00297C64 File Offset: 0x00295E64
		private static int Compare(int x, int y)
		{
			if (x < y)
			{
				return -1;
			}
			if (x > y)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04006F14 RID: 28436
		public float3 cameraForward;

		// Token: 0x04006F15 RID: 28437
		public float farPlane;

		// Token: 0x04006F16 RID: 28438
		[Unity.Collections.ReadOnly]
		public NativeArray<RaycastHit> raycastHits;

		// Token: 0x04006F17 RID: 28439
		[Unity.Collections.ReadOnly]
		public NativeArray<int> colliderIds;

		// Token: 0x04006F18 RID: 28440
		[Unity.Collections.ReadOnly]
		public NativeArray<byte> colliderMaterials;

		// Token: 0x04006F19 RID: 28441
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<int> colliderHits;

		// Token: 0x04006F1A RID: 28442
		[NativeMatchesParallelForLength]
		[WriteOnly]
		public NativeArray<int> outputs;

		// Token: 0x04006F1B RID: 28443
		[NativeDisableParallelForRestriction]
		public NativeArray<int> foundCollidersIndex;

		// Token: 0x04006F1C RID: 28444
		[NativeDisableParallelForRestriction]
		public NativeArray<int> foundColliders;
	}
}
