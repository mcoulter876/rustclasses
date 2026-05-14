using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Instancing
{
	// Token: 0x0200144A RID: 5194
	[BurstCompile]
	public struct PreCullingJob : IJob
	{
		// Token: 0x0600761C RID: 30236 RVA: 0x0029977C File Offset: 0x0029797C
		public void Execute()
		{
			this.CalculateRenderSlices();
		}

		// Token: 0x0600761D RID: 30237 RVA: 0x00299784 File Offset: 0x00297984
		private void CalculateRenderSlices()
		{
			uint num = 0U;
			for (int i = 0; i < this.RendererCount; i++)
			{
				uint num2 = this.CountPerMesh[i];
				uint num3 = num2;
				if (num3 > 0U)
				{
					this.RenderSlices[i] = new RenderSlice
					{
						StartIndex = num,
						Length = num2
					};
					num += num3;
				}
				else
				{
					this.RenderSlices[i] = default(RenderSlice);
				}
			}
		}

		// Token: 0x04006FAB RID: 28587
		[global::ReadOnly]
		public NativeArray<InstancedRendererJobData> Meshes;

		// Token: 0x04006FAC RID: 28588
		[global::ReadOnly]
		public int RendererCount;

		// Token: 0x04006FAD RID: 28589
		[global::ReadOnly]
		public NativeArray<uint> CountPerMesh;

		// Token: 0x04006FAE RID: 28590
		[global::ReadOnly]
		public NativeArray<DrawCallJobData> DrawCalls;

		// Token: 0x04006FAF RID: 28591
		[global::ReadOnly]
		public int DrawCallCount;

		// Token: 0x04006FB0 RID: 28592
		[WriteOnly]
		public NativeArray<RenderSlice> RenderSlices;
	}
}
