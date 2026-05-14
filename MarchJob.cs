using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Facepunch.MarchingCubes
{
	// Token: 0x020015EC RID: 5612
	[BurstCompile]
	internal struct MarchJob : IJob
	{
		// Token: 0x06007C90 RID: 31888 RVA: 0x002C0520 File Offset: 0x002BE720
		public void Execute()
		{
			int width = this.sampler.Width;
			int height = this.sampler.Height;
			int depth = this.sampler.Depth;
			this.vertices.Clear();
			this.indices.Clear();
			NativeArray<int3> corners = new NativeArray<int3>(8, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
			NativeArray<float> cornerSamples = new NativeArray<float>(8, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < width - 1; i++)
			{
				for (int j = 0; j < height - 1; j++)
				{
					for (int k = 0; k < depth - 1; k++)
					{
						MarchJob.ProcessCube(new int3(i, j, k), corners, cornerSamples, this.vertices, this.indices, this.sampler, this.vertexOffset, this.scale);
					}
				}
			}
		}

		// Token: 0x06007C91 RID: 31889 RVA: 0x002C05E4 File Offset: 0x002BE7E4
		private static void ProcessCube(int3 cubeStart, NativeArray<int3> corners, NativeArray<float> cornerSamples, NativeList<float3> vertices, NativeList<int> indices, Point3DGrid sampler, float3 vertexOffset, float scale)
		{
			corners[0] = cubeStart + new int3(0, 0, 0);
			corners[1] = cubeStart + new int3(1, 0, 0);
			corners[2] = cubeStart + new int3(1, 0, 1);
			corners[3] = cubeStart + new int3(0, 0, 1);
			corners[4] = cubeStart + new int3(0, 1, 0);
			corners[5] = cubeStart + new int3(1, 1, 0);
			corners[6] = cubeStart + new int3(1, 1, 1);
			corners[7] = cubeStart + new int3(0, 1, 1);
			int num = 0;
			for (int i = 0; i < corners.Length; i++)
			{
				float num2 = sampler.Sample(corners[i]);
				cornerSamples[i] = num2;
				if (num2 > 0f)
				{
					num |= 1 << i;
				}
			}
			int num3 = num * 16;
			for (int j = 0; j < 16; j += 3)
			{
				int num4 = MarchingCubeLookup.triTableFlat[num3 + j];
				if (num4 == -1)
				{
					break;
				}
				int num5 = MarchingCubeLookup.triTableFlat[num3 + j + 1];
				int num6 = MarchingCubeLookup.triTableFlat[num3 + j + 2];
				float3 lhs = MarchJob.<ProcessCube>g__GetVertex|6_0(corners[MarchingCubeLookup.cornerIndexAFromEdge[num4]], cornerSamples[MarchingCubeLookup.cornerIndexAFromEdge[num4]], corners[MarchingCubeLookup.cornerIndexBFromEdge[num4]], cornerSamples[MarchingCubeLookup.cornerIndexBFromEdge[num4]]);
				float3 lhs2 = MarchJob.<ProcessCube>g__GetVertex|6_0(corners[MarchingCubeLookup.cornerIndexAFromEdge[num5]], cornerSamples[MarchingCubeLookup.cornerIndexAFromEdge[num5]], corners[MarchingCubeLookup.cornerIndexBFromEdge[num5]], cornerSamples[MarchingCubeLookup.cornerIndexBFromEdge[num5]]);
				float3 lhs3 = MarchJob.<ProcessCube>g__GetVertex|6_0(corners[MarchingCubeLookup.cornerIndexAFromEdge[num6]], cornerSamples[MarchingCubeLookup.cornerIndexAFromEdge[num6]], corners[MarchingCubeLookup.cornerIndexBFromEdge[num6]], cornerSamples[MarchingCubeLookup.cornerIndexBFromEdge[num6]]);
				int length = vertices.Length;
				float3 @float = (lhs - vertexOffset) * scale;
				vertices.Add(@float);
				@float = (lhs2 - vertexOffset) * scale;
				vertices.Add(@float);
				@float = (lhs3 - vertexOffset) * scale;
				vertices.Add(@float);
				indices.Add(length);
				int num7 = length + 1;
				indices.Add(num7);
				num7 = length + 2;
				indices.Add(num7);
			}
		}

		// Token: 0x06007C92 RID: 31890 RVA: 0x002C0894 File Offset: 0x002BEA94
		[CompilerGenerated]
		internal static float3 <ProcessCube>g__GetVertex|6_0(float3 v0, float s0, float3 v1, float s1)
		{
			float s2 = (0f - s0) / (s1 - s0);
			return math.lerp(v0, v1, s2);
		}

		// Token: 0x0400779E RID: 30622
		[Unity.Collections.ReadOnly]
		public Point3DGrid sampler;

		// Token: 0x0400779F RID: 30623
		public NativeList<float3> vertices;

		// Token: 0x040077A0 RID: 30624
		[WriteOnly]
		public NativeList<int> indices;

		// Token: 0x040077A1 RID: 30625
		public float3 vertexOffset;

		// Token: 0x040077A2 RID: 30626
		public float scale;
	}
}
