using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace ServerOcclusionJobs
{
	// Token: 0x020014A4 RID: 5284
	[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
	public struct CalculatePathBetweenGridsJob : IJob
	{
		// Token: 0x0600775F RID: 30559 RVA: 0x002A1158 File Offset: 0x0029F358
		public void Execute()
		{
			int3 from = new int3(this.From.x, this.From.y, this.From.z);
			int3 to = new int3(this.To.x, this.To.y, this.To.z);
			this.PathBlocked.Value = Algorithm.Trace(from, to, this.Grid, this.BlockedGridThreshold, this.NeighbourThreshold, this.UseNeighbourThresholds);
		}

		// Token: 0x04007195 RID: 29077
		public global::ServerOcclusion.SubGrid From;

		// Token: 0x04007196 RID: 29078
		public global::ServerOcclusion.SubGrid To;

		// Token: 0x04007197 RID: 29079
		public NativeReference<bool> PathBlocked;

		// Token: 0x04007198 RID: 29080
		public GridDefinition Grid;

		// Token: 0x04007199 RID: 29081
		public int BlockedGridThreshold;

		// Token: 0x0400719A RID: 29082
		public int NeighbourThreshold;

		// Token: 0x0400719B RID: 29083
		public bool UseNeighbourThresholds;
	}
}
