using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Facepunch.MarchingCubes
{
	// Token: 0x020015EB RID: 5611
	[BurstCompile]
	internal struct CleanupDuplicateVerticesJob : IJob
	{
		// Token: 0x06007C8F RID: 31887 RVA: 0x002C0420 File Offset: 0x002BE620
		public void Execute()
		{
			this.indexToIndices.Clear();
			this.outputVertices.Clear();
			this.outputIndices.Clear();
			int num = 0;
			for (int i = 0; i < this.inputVertices.Length; i++)
			{
				int3 @int = (int3)(this.inputVertices[i] * this.invScale + this.vertexOffset);
				int num2 = this.inputIndices[i];
				int key = @int.x + @int.y * this.width + @int.z * this.widthHeight;
				if (this.indexToIndices.TryGetValue(key, out num2))
				{
					this.outputIndices.Add(num2);
				}
				else
				{
					this.indexToIndices.Add(key, num);
					float3 @float = this.inputVertices[i];
					this.outputVertices.Add(@float);
					this.outputIndices.Add(num);
					num++;
				}
			}
		}

		// Token: 0x04007795 RID: 30613
		[Unity.Collections.ReadOnly]
		public NativeList<float3> inputVertices;

		// Token: 0x04007796 RID: 30614
		[Unity.Collections.ReadOnly]
		public NativeList<int> inputIndices;

		// Token: 0x04007797 RID: 30615
		[WriteOnly]
		public NativeList<float3> outputVertices;

		// Token: 0x04007798 RID: 30616
		[WriteOnly]
		public NativeList<int> outputIndices;

		// Token: 0x04007799 RID: 30617
		public NativeHashMap<int, int> indexToIndices;

		// Token: 0x0400779A RID: 30618
		public float3 vertexOffset;

		// Token: 0x0400779B RID: 30619
		public float invScale;

		// Token: 0x0400779C RID: 30620
		public int width;

		// Token: 0x0400779D RID: 30621
		public int widthHeight;
	}
}
