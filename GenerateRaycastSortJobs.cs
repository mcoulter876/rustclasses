using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace GamePhysicsJobs
{
	// Token: 0x020015B8 RID: 5560
	[BurstCompile]
	public struct GenerateRaycastSortJobs<[IsUnmanaged] T, [IsUnmanaged] U> : IJob where T : struct, ValueType where U : struct, ValueType, IComparer<T>
	{
		// Token: 0x06007BF4 RID: 31732 RVA: 0x002BBD3C File Offset: 0x002B9F3C
		public unsafe void Execute()
		{
			if (this.Counts.Length == 0)
			{
				return;
			}
			int num = this.Data.Length / this.Counts.Length;
			for (int i = 0; i < this.Counts.Length; i++)
			{
				int num2 = this.Counts[i];
				if (num2 > 1)
				{
					NativeArray<T> subArray = this.Data.GetSubArray(i * num, num2);
					this.Results.AddNoResize(new SortJob<T, U>
					{
						Data = (T*)NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks<T>(subArray),
						Length = subArray.Length,
						Comp = this.Comp
					});
				}
			}
		}

		// Token: 0x040076C1 RID: 30401
		[WriteOnly]
		public NativeList<SortJob<T, U>> Results;

		// Token: 0x040076C2 RID: 30402
		[Unity.Collections.ReadOnly]
		public NativeArray<T> Data;

		// Token: 0x040076C3 RID: 30403
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Counts;

		// Token: 0x040076C4 RID: 30404
		[Unity.Collections.ReadOnly]
		public U Comp;
	}
}
