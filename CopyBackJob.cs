using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Facepunch.NativeMeshSimplification
{
	// Token: 0x020015DF RID: 5599
	[BurstCompile]
	internal struct CopyBackJob : IJob
	{
		// Token: 0x06007C75 RID: 31861 RVA: 0x002BEE10 File Offset: 0x002BD010
		public void Execute()
		{
			this.DstVertices.Clear();
			this.DstVertices.SetCapacity(this.SrcVertices.Length);
			for (int i = 0; i < this.SrcVertices.Length; i++)
			{
				this.DstVertices.Add(this.SrcVertices[i].p);
			}
			this.DstIndices.Clear();
			this.DstIndices.SetCapacity(this.SrcTriangles.Length * 3);
			for (int j = 0; j < this.SrcTriangles.Length; j++)
			{
				NativeMeshSimplifier.Triangle triangle = this.SrcTriangles[j];
				int num = triangle.vIndex[0];
				this.DstIndices.Add(num);
				triangle = this.SrcTriangles[j];
				num = triangle.vIndex[1];
				this.DstIndices.Add(num);
				triangle = this.SrcTriangles[j];
				num = triangle.vIndex[2];
				this.DstIndices.Add(num);
			}
		}

		// Token: 0x0400776E RID: 30574
		[WriteOnly]
		public NativeList<float3> DstVertices;

		// Token: 0x0400776F RID: 30575
		[WriteOnly]
		public NativeList<int> DstIndices;

		// Token: 0x04007770 RID: 30576
		[Unity.Collections.ReadOnly]
		public NativeList<NativeMeshSimplifier.Triangle> SrcTriangles;

		// Token: 0x04007771 RID: 30577
		[Unity.Collections.ReadOnly]
		public NativeList<NativeMeshSimplifier.Vertex> SrcVertices;
	}
}
