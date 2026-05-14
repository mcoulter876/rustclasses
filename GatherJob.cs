using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace UtilityJobs
{
	// Token: 0x020013CB RID: 5067
	[BurstCompile]
	public struct GatherJob<[IsUnmanaged] T> : IJob where T : struct, ValueType
	{
		// Token: 0x06007467 RID: 29799 RVA: 0x00290398 File Offset: 0x0028E598
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				this.Results[i] = this.Source[this.Indices[i]];
			}
		}

		// Token: 0x04006DDD RID: 28125
		[WriteOnly]
		public NativeArray<T> Results;

		// Token: 0x04006DDE RID: 28126
		[Unity.Collections.ReadOnly]
		public NativeArray<T>.ReadOnly Source;

		// Token: 0x04006DDF RID: 28127
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
