using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Facepunch.MarchingCubes
{
	// Token: 0x020015EA RID: 5610
	[BurstCompile]
	internal struct BakePhysicsMeshesJob : IJobParallelFor
	{
		// Token: 0x06007C8E RID: 31886 RVA: 0x002C040C File Offset: 0x002BE60C
		public void Execute(int index)
		{
			Physics.BakeMesh(this.MeshIds[index], false);
		}

		// Token: 0x04007794 RID: 30612
		[Unity.Collections.ReadOnly]
		public NativeArray<int> MeshIds;
	}
}
