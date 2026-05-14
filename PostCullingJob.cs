using System;
using Instancing;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

// Token: 0x02000F04 RID: 3844
[BurstCompile]
public struct PostCullingJob : IJob
{
	// Token: 0x060065FF RID: 26111 RVA: 0x0024ABEC File Offset: 0x00248DEC
	public void Execute()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < this.RendererCount; i++)
		{
			Instancing.InstancedRendererJobData instancedRendererJobData = this.Renderers[i];
			int num3 = this.CountPerMesh[i];
			if (instancedRendererJobData.HasShadow)
			{
				num2 += num3;
			}
			if (instancedRendererJobData.HasMesh)
			{
				num += num3;
			}
		}
		this.PostCullMeshCount.Value = num;
		this.PostCullShadowCount.Value = num2;
	}

	// Token: 0x04005550 RID: 21840
	[global::ReadOnly]
	public NativeArray<int> CountPerMesh;

	// Token: 0x04005551 RID: 21841
	[global::ReadOnly]
	public int RendererCount;

	// Token: 0x04005552 RID: 21842
	[global::ReadOnly]
	public NativeArray<Instancing.InstancedRendererJobData> Renderers;

	// Token: 0x04005553 RID: 21843
	[WriteOnly]
	public Instancing.JobInt PostCullMeshCount;

	// Token: 0x04005554 RID: 21844
	[WriteOnly]
	public Instancing.JobInt PostCullShadowCount;
}
