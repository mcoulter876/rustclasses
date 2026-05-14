using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace ProjectileJobs
{
	// Token: 0x020015BC RID: 5564
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct BatchUpdateVelocityEndJob : IJobParallelForTransform
	{
		// Token: 0x06007BF8 RID: 31736 RVA: 0x002BBF74 File Offset: 0x002BA174
		public void Execute(int index, TransformAccess transform)
		{
			if (!transform.isValid)
			{
				return;
			}
			if (!this.BatchedIndices.Contains(index))
			{
				return;
			}
			BatchUpdateVelocityEndJob.BatchData batchData = this.BatchedData[index];
			if (index != batchData.DebugStableIndex)
			{
				throw new Exception(string.Format("{0} {1}", batchData.DebugStableIndex, index));
			}
			Quaternion rotation;
			if (batchData.TumbleSpeed > 0f)
			{
				rotation = transform.rotation * Quaternion.AngleAxis(batchData.TumbleSpeed * this.DeltaTime, batchData.TumbleAxis);
			}
			else
			{
				rotation = Quaternion.LookRotation(batchData.CurrentVelocity);
			}
			transform.SetPositionAndRotation(batchData.CurrentPosition, rotation);
		}

		// Token: 0x040076CF RID: 30415
		public NativeHashSet<int>.ReadOnly BatchedIndices;

		// Token: 0x040076D0 RID: 30416
		public NativeArray<BatchUpdateVelocityEndJob.BatchData>.ReadOnly BatchedData;

		// Token: 0x040076D1 RID: 30417
		public float DeltaTime;

		// Token: 0x020015BD RID: 5565
		public struct BatchData
		{
			// Token: 0x040076D2 RID: 30418
			public int DebugStableIndex;

			// Token: 0x040076D3 RID: 30419
			public Vector3 CurrentPosition;

			// Token: 0x040076D4 RID: 30420
			public Vector3 CurrentVelocity;

			// Token: 0x040076D5 RID: 30421
			public float TumbleSpeed;

			// Token: 0x040076D6 RID: 30422
			public Vector3 TumbleAxis;
		}
	}
}
