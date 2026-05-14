using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace ServerOcclusionJobs
{
	// Token: 0x020014A5 RID: 5285
	[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
	public struct CalculatePathsBetweenGridsJob : IJobParallelForBatch
	{
		// Token: 0x06007760 RID: 30560 RVA: 0x002A11E0 File Offset: 0x0029F3E0
		public void Execute(int startIndex, int count)
		{
			for (int i = startIndex; i < startIndex + count; i++)
			{
				ValueTuple<global::ServerOcclusion.SubGrid, global::ServerOcclusion.SubGrid> valueTuple = this.Paths[i];
				global::ServerOcclusion.SubGrid item = valueTuple.Item1;
				global::ServerOcclusion.SubGrid item2 = valueTuple.Item2;
				int3 from = new int3(item.x, item.y, item.z);
				int3 to = new int3(item2.x, item2.y, item2.z);
				this.PathsBlocked[i] = Algorithm.Trace(from, to, this.Grid, this.BlockedGridThreshold, this.NeighbourThreshold, this.UseNeighbourThresholds);
			}
		}

		// Token: 0x0400719C RID: 29084
		[TupleElementNames(new string[]
		{
			"from",
			"to"
		})]
		public NativeArray<ValueTuple<global::ServerOcclusion.SubGrid, global::ServerOcclusion.SubGrid>>.ReadOnly Paths;

		// Token: 0x0400719D RID: 29085
		public NativeArray<bool> PathsBlocked;

		// Token: 0x0400719E RID: 29086
		public GridDefinition Grid;

		// Token: 0x0400719F RID: 29087
		public int BlockedGridThreshold;

		// Token: 0x040071A0 RID: 29088
		public int NeighbourThreshold;

		// Token: 0x040071A1 RID: 29089
		public bool UseNeighbourThresholds;
	}
}
