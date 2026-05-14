using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

// Token: 0x02000683 RID: 1667
[BurstCompile]
public static class QueryVisJobs
{
	// Token: 0x02000684 RID: 1668
	[BurstCompile]
	public struct ConstructCommandsJob : IJobParallelForTransform
	{
		// Token: 0x06004140 RID: 16704 RVA: 0x00189454 File Offset: 0x00187654
		public void Execute(int index, TransformAccess transform)
		{
			if (!transform.isValid)
			{
				return;
			}
			Vector3 vector = this.cameraPosition;
			Vector3 position = transform.position;
			Vector3 normalized = (position - vector).normalized;
			float distance = Vector3.Distance(vector, position);
			this.commands[index] = new RaycastCommand(vector, normalized, this.queryParameters, distance);
		}

		// Token: 0x04002E90 RID: 11920
		[NativeDisableParallelForRestriction]
		public Vector3 cameraPosition;

		// Token: 0x04002E91 RID: 11921
		[NativeDisableParallelForRestriction]
		public QueryParameters queryParameters;

		// Token: 0x04002E92 RID: 11922
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<RaycastCommand> commands;
	}

	// Token: 0x02000685 RID: 1669
	[BurstCompile]
	public struct CheckWaterLevelVisibilityJob : IJobParallelForTransform
	{
		// Token: 0x06004141 RID: 16705 RVA: 0x001894B0 File Offset: 0x001876B0
		public void Execute(int index, TransformAccess transform)
		{
			bool flag = transform.position.y >= this.waterLevelHeight;
			bool flag2 = transform.position.y < this.waterLevelHeight;
			this.blockedByWaterLevel[index] = ((flag2 && this.cameraAboveWater) || (flag && !this.cameraAboveWater));
		}

		// Token: 0x04002E93 RID: 11923
		[WriteOnly]
		public NativeArray<bool> blockedByWaterLevel;

		// Token: 0x04002E94 RID: 11924
		public float waterLevelHeight;

		// Token: 0x04002E95 RID: 11925
		public bool cameraAboveWater;
	}
}
