using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Facepunch.NativeMeshSimplification
{
	// Token: 0x020015E1 RID: 5601
	[BurstCompile]
	internal struct PopulateArraysJob : IJob
	{
		// Token: 0x06007C79 RID: 31865 RVA: 0x002BEF74 File Offset: 0x002BD174
		public void Execute()
		{
			if (this.VerticesOut.Capacity < this.VerticesIn.Length)
			{
				this.VerticesOut.SetCapacity(this.VerticesIn.Length);
			}
			this.VerticesOut.Clear();
			for (int i = 0; i < this.VerticesIn.Length; i++)
			{
				NativeMeshSimplifier.Vertex vertex = default(NativeMeshSimplifier.Vertex);
				vertex.p = this.VerticesIn[i];
				this.VerticesOut.Add(vertex);
			}
			if (this.TrianglesOut.Capacity < this.IndicesIn.Length / 3)
			{
				this.TrianglesOut.SetCapacity(this.IndicesIn.Length / 3);
			}
			this.TrianglesOut.Clear();
			for (int j = 0; j < this.IndicesIn.Length; j += 3)
			{
				NativeMeshSimplifier.Triangle triangle = default(NativeMeshSimplifier.Triangle);
				triangle.vIndex = new int3(this.IndicesIn[j], this.IndicesIn[j + 1], this.IndicesIn[j + 2]);
				this.TrianglesOut.Add(triangle);
			}
		}

		// Token: 0x04007772 RID: 30578
		[Unity.Collections.ReadOnly]
		public NativeList<float3> VerticesIn;

		// Token: 0x04007773 RID: 30579
		[Unity.Collections.ReadOnly]
		public NativeList<int> IndicesIn;

		// Token: 0x04007774 RID: 30580
		public NativeList<NativeMeshSimplifier.Triangle> TrianglesOut;

		// Token: 0x04007775 RID: 30581
		public NativeList<NativeMeshSimplifier.Vertex> VerticesOut;
	}
}
