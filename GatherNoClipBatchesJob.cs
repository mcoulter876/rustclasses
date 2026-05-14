using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace AntiHackJobs
{
	// Token: 0x0200142E RID: 5166
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct GatherNoClipBatchesJob : IJob
	{
		// Token: 0x060075E5 RID: 30181 RVA: 0x00298B0C File Offset: 0x00296D0C
		public void Execute()
		{
			Vector3 b = global::BasePlayer.NoClipOffset();
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int num = this.Indices[i];
				global::TickInterpolatorCache.PlayerTickIterator playerTickIterator = global::TickInterpolatorCache.GetPlayerTickIterator(this.TickCache, num);
				Matrix4x4 matrix4x = this.Matrices[i];
				bool flag = matrix4x[15] == 0f;
				Vector3 a = flag ? playerTickIterator.StartPoint : matrix4x.MultiplyPoint3x4(playerTickIterator.StartPoint);
				Vector3 vector = flag ? playerTickIterator.EndPoint : matrix4x.MultiplyPoint3x4(playerTickIterator.EndPoint);
				global::AntiHack.Batch batch = this.Batches[i];
				bool flag2 = this.DeltaTimes[num] < this.LagThreshold && this.TickBufferPrevention;
				int count = batch.Count;
				int num2 = this.DefaultProtection;
				if (flag2 && (float)count >= this.MaxTickCount)
				{
					num2 = Mathf.Min(2, num2);
				}
				if (num2 >= 3)
				{
					float distance = Mathf.Max(playerTickIterator.Length / (float)this.MaxSteps, this.DefaultStepSize);
					int num3 = 0;
					while (playerTickIterator.MoveNext(distance))
					{
						num3++;
						vector = (flag ? playerTickIterator.CurrentPoint : matrix4x.MultiplyPoint3x4(playerTickIterator.CurrentPoint));
						this.From.AddNoResize(a + b);
						this.To.AddNoResize(vector + b);
						a = vector;
					}
					batch.Count = num3;
				}
				else
				{
					this.From.AddNoResize(a + b);
					this.To.AddNoResize(vector + b);
					batch.Count = 1;
				}
				this.Batches[i] = batch;
			}
		}

		// Token: 0x04006F43 RID: 28483
		[WriteOnly]
		public NativeList<Vector3> From;

		// Token: 0x04006F44 RID: 28484
		[WriteOnly]
		public NativeList<Vector3> To;

		// Token: 0x04006F45 RID: 28485
		internal NativeArray<global::AntiHack.Batch> Batches;

		// Token: 0x04006F46 RID: 28486
		[Unity.Collections.ReadOnly]
		public global::TickInterpolatorCache.ReadOnlyState TickCache;

		// Token: 0x04006F47 RID: 28487
		[Unity.Collections.ReadOnly]
		public NativeArray<Matrix4x4>.ReadOnly Matrices;

		// Token: 0x04006F48 RID: 28488
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x04006F49 RID: 28489
		[Unity.Collections.ReadOnly]
		public NativeArray<float>.ReadOnly DeltaTimes;

		// Token: 0x04006F4A RID: 28490
		[Unity.Collections.ReadOnly]
		public int MaxSteps;

		// Token: 0x04006F4B RID: 28491
		[Unity.Collections.ReadOnly]
		public float DefaultStepSize;

		// Token: 0x04006F4C RID: 28492
		[Unity.Collections.ReadOnly]
		public float LagThreshold;

		// Token: 0x04006F4D RID: 28493
		[Unity.Collections.ReadOnly]
		public bool TickBufferPrevention;

		// Token: 0x04006F4E RID: 28494
		[Unity.Collections.ReadOnly]
		public float MaxTickCount;

		// Token: 0x04006F4F RID: 28495
		[Unity.Collections.ReadOnly]
		public int DefaultProtection;
	}
}
