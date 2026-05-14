using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Facepunch.NativeMeshSimplification
{
	// Token: 0x020015E2 RID: 5602
	[BurstCompile]
	internal struct SimplifyMeshJob : IJob
	{
		// Token: 0x06007C7A RID: 31866 RVA: 0x002BF094 File Offset: 0x002BD294
		public void Execute()
		{
			this.Refs.Clear();
			NativeList<int> nativeList = new NativeList<int>(Allocator.Temp);
			NativeList<int> nativeList2 = new NativeList<int>(Allocator.Temp);
			int num = 0;
			int length = this.Triangles.Length;
			int num2 = (int)((float)length * this.ReductionTarget);
			for (int i = 0; i < this.MaxIterations; i++)
			{
				SimplifyMeshJob.k_Iteration.Begin();
				if (length - num <= num2)
				{
					SimplifyMeshJob.k_Iteration.End();
					break;
				}
				if (i % 5 == 0)
				{
					SimplifyMeshJob.k_UpdateMesh.Begin();
					this.UpdateMesh(i);
					SimplifyMeshJob.k_UpdateMesh.End();
				}
				for (int j = 0; j < this.Triangles.Length; j++)
				{
					this.Triangles.Get(j).dirty = false;
				}
				float num3 = 1E-09f * math.pow((float)i + 3f, (float)this.Aggressiveness);
				for (int k = 0; k < this.Triangles.Length; k++)
				{
					ref readonly NativeMeshSimplifier.Triangle @readonly = ref this.Triangles.GetReadonly(k);
					float4 err = @readonly.err;
					if (!math.any(new bool3(err[3] > num3, @readonly.deleted, @readonly.dirty)))
					{
						for (int l = 0; l < 3; l++)
						{
							err = @readonly.err;
							if (err[l] <= num3)
							{
								int3 vIndex = @readonly.vIndex;
								int num4 = vIndex[l];
								vIndex = @readonly.vIndex;
								int num5 = vIndex[(l + 1) % 3];
								ref NativeMeshSimplifier.Vertex ptr = ref this.Vertices.Get(num4);
								ref readonly NativeMeshSimplifier.Vertex readonly2 = ref this.Vertices.GetReadonly(num5);
								if (ptr.border == readonly2.border)
								{
									float3 p;
									this.CalculateError(ptr, readonly2, out p);
									nativeList.Length = ptr.tCount;
									nativeList2.Length = readonly2.tCount;
									if (!this.Flipped(p, num5, ptr, ref nativeList) && !this.Flipped(p, num4, readonly2, ref nativeList2))
									{
										ptr.p = p;
										ptr.q = readonly2.q + ptr.q;
										int length2 = this.Refs.Length;
										SimplifyMeshJob.k_UpdateTriangles.Begin();
										this.UpdateTriangles(num4, ptr, nativeList, ref num);
										this.UpdateTriangles(num4, readonly2, nativeList2, ref num);
										SimplifyMeshJob.k_UpdateTriangles.End();
										int num6 = this.Refs.Length - length2;
										if (num6 <= ptr.tCount)
										{
											if (num6 > 0)
											{
												SimplifyMeshJob.k_MemCpy.Begin();
												NativeArray<NativeMeshSimplifier.Ref> array = this.Refs.AsArray();
												NativeSlice<NativeMeshSimplifier.Ref> nativeSlice = new NativeSlice<NativeMeshSimplifier.Ref>(array, ptr.tStart, num6);
												NativeSlice<NativeMeshSimplifier.Ref> slice = new NativeSlice<NativeMeshSimplifier.Ref>(array, length2, num6);
												nativeSlice.CopyFrom(slice);
												SimplifyMeshJob.k_MemCpy.End();
											}
										}
										else
										{
											ptr.tStart = length2;
										}
										ptr.tCount = num6;
										break;
									}
								}
							}
						}
						if (length - num <= num2)
						{
							break;
						}
					}
				}
				SimplifyMeshJob.k_Iteration.End();
			}
			SimplifyMeshJob.k_CompactMesh.Begin();
			this.CompactMesh();
			SimplifyMeshJob.k_CompactMesh.End();
			nativeList.Dispose();
			nativeList2.Dispose();
		}

		// Token: 0x06007C7B RID: 31867 RVA: 0x002BF408 File Offset: 0x002BD608
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float VertexError(in NativeMeshSimplifier.SymmetricMatrix q, in float3 v)
		{
			float x = v.x;
			float y = v.y;
			float z = v.z;
			NativeMeshSimplifier.SymmetricMatrix symmetricMatrix = q;
			float num = symmetricMatrix[0] * x * x;
			float num2 = 2f;
			symmetricMatrix = q;
			float num3 = num + num2 * symmetricMatrix[1] * x * y;
			float num4 = 2f;
			symmetricMatrix = q;
			float num5 = num3 + num4 * symmetricMatrix[2] * x * z;
			float num6 = 2f;
			symmetricMatrix = q;
			float num7 = num5 + num6 * symmetricMatrix[3] * x;
			symmetricMatrix = q;
			float num8 = num7 + symmetricMatrix[4] * y * y;
			float num9 = 2f;
			symmetricMatrix = q;
			float num10 = num8 + num9 * symmetricMatrix[5] * y * z;
			float num11 = 2f;
			symmetricMatrix = q;
			float num12 = num10 + num11 * symmetricMatrix[6] * y;
			symmetricMatrix = q;
			float num13 = num12 + symmetricMatrix[7] * z * z;
			float num14 = 2f;
			symmetricMatrix = q;
			float num15 = num13 + num14 * symmetricMatrix[8] * z;
			symmetricMatrix = q;
			return num15 + symmetricMatrix[9];
		}

		// Token: 0x06007C7C RID: 31868 RVA: 0x002BF50C File Offset: 0x002BD70C
		private float CalculateError(int idV1, int idV2)
		{
			ref NativeMeshSimplifier.Vertex v = ref this.Vertices.Get(idV1);
			ref NativeMeshSimplifier.Vertex v2 = ref this.Vertices.Get(idV2);
			float3 @float;
			return this.CalculateError(v, v2, out @float);
		}

		// Token: 0x06007C7D RID: 31869 RVA: 0x002BF540 File Offset: 0x002BD740
		private float CalculateError(in NativeMeshSimplifier.Vertex v1, in NativeMeshSimplifier.Vertex v2, out float3 pResult)
		{
			pResult = default(float3);
			NativeMeshSimplifier.SymmetricMatrix symmetricMatrix = v1.q + v2.q;
			bool flag = v1.border & v2.border;
			float num = symmetricMatrix.Det(0, 1, 2, 1, 4, 5, 2, 5, 7);
			float num3;
			if (num != 0f && !flag)
			{
				float num2 = math.rcp(num);
				pResult.x = -num2 * symmetricMatrix.Det(1, 2, 3, 4, 5, 6, 5, 7, 8);
				pResult.y = num2 * symmetricMatrix.Det(0, 2, 3, 1, 5, 6, 2, 7, 8);
				pResult.z = -num2 * symmetricMatrix.Det(0, 1, 3, 1, 4, 6, 2, 5, 8);
				num3 = SimplifyMeshJob.VertexError(symmetricMatrix, pResult);
			}
			else
			{
				float3 p = v1.p;
				float3 p2 = v2.p;
				float3 @float = (p + p2) * 0.5f;
				float num4 = SimplifyMeshJob.VertexError(symmetricMatrix, p);
				float num5 = SimplifyMeshJob.VertexError(symmetricMatrix, p2);
				float num6 = SimplifyMeshJob.VertexError(symmetricMatrix, @float);
				num3 = math.min(num4, math.min(num5, num6));
				if (num4 == num3)
				{
					pResult = p;
				}
				if (num5 == num3)
				{
					pResult = p2;
				}
				if (num6 == num3)
				{
					pResult = @float;
				}
			}
			return num3;
		}

		// Token: 0x06007C7E RID: 31870 RVA: 0x002BF670 File Offset: 0x002BD870
		private bool Flipped(float3 p, int i1, in NativeMeshSimplifier.Vertex v0, ref NativeList<int> deleted)
		{
			SimplifyMeshJob.k_Flipped.Begin();
			for (int j = 0; j < v0.tCount; j++)
			{
				ref readonly NativeMeshSimplifier.Ref @readonly = ref this.Refs.GetReadonly(v0.tStart + j);
				ref readonly NativeMeshSimplifier.Triangle readonly2 = ref this.Triangles.GetReadonly(@readonly.tId);
				if (!readonly2.deleted)
				{
					int tVertex = @readonly.tVertex;
					int3 vIndex = readonly2.vIndex;
					int num = vIndex[(tVertex + 1) % 3];
					vIndex = readonly2.vIndex;
					int num2 = vIndex[(tVertex + 2) % 3];
					if (num == i1 || num2 == i1)
					{
						deleted[j] = 1;
					}
					else
					{
						float3 x = this.Vertices[num].p - p;
						float3 y = this.Vertices[num2].p - p;
						float3 x2 = math.cross(x, y);
						if (math.lengthsq(x2) == 0f)
						{
							SimplifyMeshJob.k_Flipped.End();
							return true;
						}
						float3 x3 = math.normalize(x2);
						deleted[j] = 0;
						if (math.dot(x3, readonly2.n) < 0.2f)
						{
							SimplifyMeshJob.k_Flipped.End();
							return true;
						}
					}
				}
			}
			SimplifyMeshJob.k_Flipped.End();
			return false;
		}

		// Token: 0x06007C7F RID: 31871 RVA: 0x002BF7B8 File Offset: 0x002BD9B8
		private void UpdateTriangles(int i0, in NativeMeshSimplifier.Vertex v, in NativeList<int> deleted, ref int deletedTriangles)
		{
			for (int j = 0; j < v.tCount; j++)
			{
				ref readonly NativeMeshSimplifier.Ref @readonly = ref this.Refs.GetReadonly(v.tStart + j);
				ref NativeMeshSimplifier.Triangle ptr = ref this.Triangles.Get(@readonly.tId);
				if (!ptr.deleted)
				{
					NativeList<int> nativeList = deleted;
					if (nativeList[j] > 0)
					{
						ptr.deleted = true;
						deletedTriangles++;
					}
					else
					{
						ref readonly NativeMeshSimplifier.Vertex readonly2 = ref this.Vertices.GetReadonly(ptr.vIndex[0]);
						ref readonly NativeMeshSimplifier.Vertex readonly3 = ref this.Vertices.GetReadonly(ptr.vIndex[1]);
						ref readonly NativeMeshSimplifier.Vertex readonly4 = ref this.Vertices.GetReadonly(ptr.vIndex[2]);
						ptr.vIndex[@readonly.tVertex] = i0;
						ptr.dirty = true;
						float3 @float;
						ptr.err[0] = this.CalculateError(readonly2, readonly3, out @float);
						ptr.err[1] = this.CalculateError(readonly3, readonly4, out @float);
						ptr.err[2] = this.CalculateError(readonly4, readonly2, out @float);
						ptr.err[3] = math.cmin(ptr.err.xyz);
						this.Refs.Add(@readonly);
					}
				}
			}
		}

		// Token: 0x06007C80 RID: 31872 RVA: 0x002BF908 File Offset: 0x002BDB08
		private unsafe void UpdateMesh(int iteration)
		{
			bool flag = iteration == 0;
			if (!flag)
			{
				int length = 0;
				for (int i = 0; i < this.Triangles.Length; i++)
				{
					ref readonly NativeMeshSimplifier.Triangle @readonly = ref this.Triangles.GetReadonly(i);
					if (!@readonly.deleted)
					{
						this.Triangles[length++] = @readonly;
					}
				}
				this.Triangles.Length = length;
			}
			for (int j = 0; j < this.Vertices.Length; j++)
			{
				ref NativeMeshSimplifier.Vertex ptr = ref this.Vertices.Get(j);
				ptr.tStart = 0;
				ptr.tCount = 0;
			}
			for (int k = 0; k < this.Triangles.Length; k++)
			{
				ref readonly NativeMeshSimplifier.Triangle readonly2 = ref this.Triangles.GetReadonly(k);
				for (int l = 0; l < 3; l++)
				{
					int3 vIndex = readonly2.vIndex;
					this.Vertices.Get(vIndex[l]).tCount++;
				}
			}
			int num = 0;
			for (int m = 0; m < this.Vertices.Length; m++)
			{
				ref NativeMeshSimplifier.Vertex ptr2 = ref this.Vertices.Get(m);
				ptr2.tStart = num;
				num += ptr2.tCount;
				ptr2.tCount = 0;
			}
			this.Refs.Length = this.Triangles.Length * 3;
			for (int n = 0; n < this.Triangles.Length; n++)
			{
				ref readonly NativeMeshSimplifier.Triangle readonly3 = ref this.Triangles.GetReadonly(n);
				for (int num2 = 0; num2 < 3; num2++)
				{
					int3 vIndex = readonly3.vIndex;
					ref NativeMeshSimplifier.Vertex ptr3 = ref this.Vertices.Get(vIndex[num2]);
					ref NativeMeshSimplifier.Ref ptr4 = ref this.Refs.Get(ptr3.tStart + ptr3.tCount);
					ptr4.tId = n;
					ptr4.tVertex = num2;
					ptr3.tCount++;
				}
			}
			if (!flag)
			{
				return;
			}
			SimplifyMeshJob.k_FirstUpdate.Begin();
			NativeList<int> nativeList = new NativeList<int>(Allocator.Temp);
			NativeList<int> nativeList2 = new NativeList<int>(Allocator.Temp);
			for (int num3 = 0; num3 < this.Vertices.Length; num3++)
			{
				ref readonly NativeMeshSimplifier.Vertex readonly4 = ref this.Vertices.GetReadonly(num3);
				nativeList.Clear();
				nativeList2.Clear();
				for (int num4 = 0; num4 < readonly4.tCount; num4++)
				{
					ref readonly NativeMeshSimplifier.Triangle readonly5 = ref this.Triangles.GetReadonly(this.Refs[readonly4.tStart + num4].tId);
					for (int num5 = 0; num5 < 3; num5++)
					{
						int num6 = 0;
						int3 vIndex = readonly5.vIndex;
						int num7 = vIndex[num5];
						while (num6 < nativeList.Length && nativeList2[num6] != num7)
						{
							num6++;
						}
						if (num6 == nativeList.Length)
						{
							int num8 = 1;
							nativeList.Add(num8);
							nativeList2.Add(num7);
						}
						else
						{
							(*nativeList.Get(num6))++;
						}
					}
				}
				for (int num9 = 0; num9 < nativeList.Length; num9++)
				{
					if (nativeList[num9] == 1)
					{
						this.Vertices.Get(nativeList2[num9]).border = true;
					}
				}
			}
			nativeList.Dispose();
			nativeList2.Dispose();
			float3 @float = default(float3);
			float3x3 float3x = default(float3x3);
			for (int num10 = 0; num10 < this.Triangles.Length; num10++)
			{
				ref NativeMeshSimplifier.Triangle ptr5 = ref this.Triangles.Get(num10);
				for (int num11 = 0; num11 < 3; num11++)
				{
					ref readonly NativeMeshSimplifier.Vertex readonly6 = ref this.Vertices.GetReadonly(ptr5.vIndex[num11]);
					*float3x[num11] = readonly6.p;
				}
				@float = math.normalizesafe(math.cross(*float3x[1] - *float3x[0], *float3x[2] - *float3x[0]), math.right());
				ptr5.n = @float;
				for (int num12 = 0; num12 < 3; num12++)
				{
					this.Vertices.Get(ptr5.vIndex[num12]).q += NativeMeshSimplifier.SymmetricMatrix.Plane(@float.x, @float.y, @float.z, -math.dot(@float, *float3x[0]));
				}
			}
			for (int num13 = 0; num13 < this.Triangles.Length; num13++)
			{
				ref NativeMeshSimplifier.Triangle ptr6 = ref this.Triangles.Get(num13);
				for (int num14 = 0; num14 < 3; num14++)
				{
					ptr6.err[num14] = this.CalculateError(ptr6.vIndex[num14], ptr6.vIndex[(num14 + 1) % 3]);
				}
				ptr6.err[3] = math.cmin(ptr6.err.xyz);
			}
			SimplifyMeshJob.k_FirstUpdate.End();
		}

		// Token: 0x06007C81 RID: 31873 RVA: 0x002BFE44 File Offset: 0x002BE044
		private void CompactMesh()
		{
			for (int i = 0; i < this.Vertices.Length; i++)
			{
				this.Vertices.Get(i).tCount = 0;
			}
			int num = 0;
			for (int j = 0; j < this.Triangles.Length; j++)
			{
				ref readonly NativeMeshSimplifier.Triangle @readonly = ref this.Triangles.GetReadonly(j);
				if (!@readonly.deleted)
				{
					this.Triangles[num++] = @readonly;
					for (int k = 0; k < 3; k++)
					{
						int3 vIndex = @readonly.vIndex;
						this.Vertices.Get(vIndex[k]).tCount = 1;
					}
				}
			}
			this.Triangles.Length = num;
			num = 0;
			for (int l = 0; l < this.Vertices.Length; l++)
			{
				ref NativeMeshSimplifier.Vertex ptr = ref this.Vertices.Get(l);
				if (ptr.tCount != 0)
				{
					ptr.tStart = num;
					this.Vertices.Get(num).p = ptr.p;
					num++;
				}
			}
			for (int m = 0; m < this.Triangles.Length; m++)
			{
				ref NativeMeshSimplifier.Triangle ptr2 = ref this.Triangles.Get(m);
				for (int n = 0; n < 3; n++)
				{
					ptr2.vIndex[n] = this.Vertices[ptr2.vIndex[n]].tStart;
				}
			}
			this.Vertices.Length = num;
		}

		// Token: 0x04007776 RID: 30582
		public int MaxIterations;

		// Token: 0x04007777 RID: 30583
		public float ReductionTarget;

		// Token: 0x04007778 RID: 30584
		public int Aggressiveness;

		// Token: 0x04007779 RID: 30585
		public NativeList<NativeMeshSimplifier.Triangle> Triangles;

		// Token: 0x0400777A RID: 30586
		public NativeList<NativeMeshSimplifier.Vertex> Vertices;

		// Token: 0x0400777B RID: 30587
		public NativeList<NativeMeshSimplifier.Ref> Refs;

		// Token: 0x0400777C RID: 30588
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_Iteration;

		// Token: 0x0400777D RID: 30589
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_UpdateMesh;

		// Token: 0x0400777E RID: 30590
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_FirstUpdate;

		// Token: 0x0400777F RID: 30591
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_CompactMesh;

		// Token: 0x04007780 RID: 30592
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_Flipped;

		// Token: 0x04007781 RID: 30593
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_UpdateTriangles;

		// Token: 0x04007782 RID: 30594
		private static readonly SimplifyMeshJob.ProfilerMarkerStub k_MemCpy;

		// Token: 0x020015E3 RID: 5603
		private struct ProfilerMarkerStub
		{
			// Token: 0x06007C82 RID: 31874 RVA: 0x002BFFC4 File Offset: 0x002BE1C4
			[BurstDiscard]
			public void Begin()
			{
			}

			// Token: 0x06007C83 RID: 31875 RVA: 0x002BFFC8 File Offset: 0x002BE1C8
			[BurstDiscard]
			public void End()
			{
			}
		}
	}
}
