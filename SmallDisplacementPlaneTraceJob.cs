using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace OceanSimulationJobs
{
	// Token: 0x0200147C RID: 5244
	[BurstCompile(FloatMode = FloatMode.Fast)]
	internal struct SmallDisplacementPlaneTraceJob : IJobParallelForDefer
	{
		// Token: 0x0600771C RID: 30492 RVA: 0x0029D928 File Offset: 0x0029BB28
		public void Execute(int indicesIndex)
		{
			int index = this.Indices[indicesIndex];
			Ray ray = this.Rays[index];
			float num = this.MaxDists[index];
			bool value = false;
			Vector3 value2 = Vector3.zero;
			float num2;
			if (this.SeaPlane.Raycast(ray, out num2) && num2 < num)
			{
				value = true;
				value2 = ray.GetPoint(num2);
			}
			this.HitResults[index] = value;
			this.HitPositions[index] = value2;
		}

		// Token: 0x040070AB RID: 28843
		public Plane SeaPlane;

		// Token: 0x040070AC RID: 28844
		[Unity.Collections.ReadOnly]
		public NativeList<int> Indices;

		// Token: 0x040070AD RID: 28845
		[Unity.Collections.ReadOnly]
		public NativeArray<Ray> Rays;

		// Token: 0x040070AE RID: 28846
		public NativeArray<float>.ReadOnly MaxDists;

		// Token: 0x040070AF RID: 28847
		[WriteOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<bool> HitResults;

		// Token: 0x040070B0 RID: 28848
		[WriteOnly]
		[NativeDisableParallelForRestriction]
		public NativeArray<Vector3> HitPositions;
	}
}
