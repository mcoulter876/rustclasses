using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace AntiHackJobs
{
	// Token: 0x02001432 RID: 5170
	[BurstCompile]
	public struct GenerateInsideMeshCommandsJob : IJobFor
	{
		// Token: 0x060075E9 RID: 30185 RVA: 0x00298EBC File Offset: 0x002970BC
		public void Execute(int index)
		{
			QueryParameters queryParameters = new QueryParameters(65536, false, QueryTriggerInteraction.UseGlobal, true);
			this.Commands[index] = new RaycastCommand(this.Posi[index], Vector3.up, queryParameters, this.Distance);
		}

		// Token: 0x04006F60 RID: 28512
		[WriteOnly]
		public NativeArray<RaycastCommand> Commands;

		// Token: 0x04006F61 RID: 28513
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Posi;

		// Token: 0x04006F62 RID: 28514
		[Unity.Collections.ReadOnly]
		public float Distance;
	}
}
