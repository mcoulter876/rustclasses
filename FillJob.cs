using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace UtilityJobs
{
	// Token: 0x020013C8 RID: 5064
	[BurstCompile]
	public struct FillJob<[IsUnmanaged] T> : IJob where T : struct, ValueType
	{
		// Token: 0x06007464 RID: 29796 RVA: 0x0029026C File Offset: 0x0028E46C
		public void Execute()
		{
			for (int i = 0; i < this.Values.Length; i++)
			{
				this.Values[i] = this.Value;
			}
		}

		// Token: 0x04006DD5 RID: 28117
		[WriteOnly]
		public NativeArray<T> Values;

		// Token: 0x04006DD6 RID: 28118
		[Unity.Collections.ReadOnly]
		public T Value;
	}
}
