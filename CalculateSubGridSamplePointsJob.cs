using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace ServerOcclusionJobs
{
	// Token: 0x020014A6 RID: 5286
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct CalculateSubGridSamplePointsJob : IJobFor
	{
		// Token: 0x06007761 RID: 30561 RVA: 0x002A1278 File Offset: 0x0029F478
		public void Execute(int index)
		{
			int length = this.GridOffsets.Length;
			global::ServerOcclusion.SubGrid subGrid = this.SubGridCells[index];
			Vector3 a = new Vector3((float)subGrid.x - this.CellOffset.x, (float)subGrid.y - this.CellOffset.y, (float)subGrid.z - this.CellOffset.z) * 2f;
			for (int i = 0; i < length; i++)
			{
				this.Posi[index * length + i] = a + this.GridOffsets[i];
			}
		}

		// Token: 0x040071A2 RID: 29090
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Vector3> Posi;

		// Token: 0x040071A3 RID: 29091
		[Unity.Collections.ReadOnly]
		public NativeArray<global::ServerOcclusion.SubGrid>.ReadOnly SubGridCells;

		// Token: 0x040071A4 RID: 29092
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly GridOffsets;

		// Token: 0x040071A5 RID: 29093
		[Unity.Collections.ReadOnly]
		public Vector3 CellOffset;
	}
}
