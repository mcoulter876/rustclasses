using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace UtilityJobs
{
	// Token: 0x020013CC RID: 5068
	[BurstCompile]
	public struct ScatterToJob<[IsUnmanaged] T> : IJob where T : struct, ValueType
	{
		// Token: 0x06007468 RID: 29800 RVA: 0x002903E0 File Offset: 0x0028E5E0
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				this.Results[this.Indices[i]] = this.Source[i];
			}
		}

		// Token: 0x04006DE0 RID: 28128
		[WriteOnly]
		public NativeArray<T> Results;

		// Token: 0x04006DE1 RID: 28129
		[Unity.Collections.ReadOnly]
		public NativeArray<T>.ReadOnly Source;

		// Token: 0x04006DE2 RID: 28130
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;
	}
}
