using System;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace BasePlayerJobs
{
	// Token: 0x020014D7 RID: 5335
	[BurstCompile]
	public struct RecacheTransforms : IJobParallelForTransform
	{
		// Token: 0x060077BC RID: 30652 RVA: 0x002A29B4 File Offset: 0x002A0BB4
		public void Execute(int index, TransformAccess transf)
		{
			if (transf.isValid)
			{
				this.LocalPos[index] = transf.localPosition;
				this.Pos[index] = transf.position;
				this.LocalRots[index] = transf.localRotation;
				this.Rots[index] = transf.rotation;
			}
		}

		// Token: 0x04007261 RID: 29281
		[WriteOnly]
		public NativeArray<Vector3> LocalPos;

		// Token: 0x04007262 RID: 29282
		[WriteOnly]
		public NativeArray<Vector3> Pos;

		// Token: 0x04007263 RID: 29283
		[WriteOnly]
		public NativeArray<Quaternion> LocalRots;

		// Token: 0x04007264 RID: 29284
		[WriteOnly]
		public NativeArray<Quaternion> Rots;
	}
}
