using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace CompanionServer.Cameras
{
	// Token: 0x02001423 RID: 5155
	public struct RaycastRaySetupJob : IJobParallelFor
	{
		// Token: 0x060075CA RID: 30154 RVA: 0x00297A00 File Offset: 0x00295C00
		public void Execute(int index)
		{
			int i;
			for (i = this.sampleOffset + index; i >= this.samplePositions.Length; i -= this.samplePositions.Length)
			{
			}
			float2 @float = (this.samplePositions[i] - this.halfRes) / this.res;
			float3 v = new float3(@float.x * this.worldHeight * this.aspectRatio, @float.y * this.worldHeight, 1f);
			float3 float2 = math.mul(this.cameraRot, v);
			float3 v2 = this.cameraPos + float2 * this.nearPlane;
			this.raycastCommands[index] = new RaycastCommand(v2, float2, this.farPlane, this.layerMask, 1);
		}

		// Token: 0x04006F08 RID: 28424
		public float2 res;

		// Token: 0x04006F09 RID: 28425
		public float2 halfRes;

		// Token: 0x04006F0A RID: 28426
		public float aspectRatio;

		// Token: 0x04006F0B RID: 28427
		public float worldHeight;

		// Token: 0x04006F0C RID: 28428
		public float3 cameraPos;

		// Token: 0x04006F0D RID: 28429
		public quaternion cameraRot;

		// Token: 0x04006F0E RID: 28430
		public float nearPlane;

		// Token: 0x04006F0F RID: 28431
		public float farPlane;

		// Token: 0x04006F10 RID: 28432
		public int layerMask;

		// Token: 0x04006F11 RID: 28433
		public int sampleOffset;

		// Token: 0x04006F12 RID: 28434
		[Unity.Collections.ReadOnly]
		public NativeArray<int2> samplePositions;

		// Token: 0x04006F13 RID: 28435
		[WriteOnly]
		[NativeMatchesParallelForLength]
		public NativeArray<RaycastCommand> raycastCommands;
	}
}
