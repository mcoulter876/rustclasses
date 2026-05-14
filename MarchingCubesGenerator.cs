using System;
using Facepunch.NativeMeshSimplification;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Facepunch.MarchingCubes
{
	// Token: 0x020015EF RID: 5615
	public class MarchingCubesGenerator : IDisposable
	{
		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06007C9D RID: 31901 RVA: 0x002C0B94 File Offset: 0x002BED94
		public Mesh Mesh
		{
			get
			{
				return this._meshToUpdate;
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06007C9E RID: 31902 RVA: 0x002C0B9C File Offset: 0x002BED9C
		public MeshCollider MeshCollider
		{
			get
			{
				return this._meshCollider;
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06007C9F RID: 31903 RVA: 0x002C0BA4 File Offset: 0x002BEDA4
		public int MeshInstanceId
		{
			get
			{
				return this._meshToUpdate.GetInstanceID();
			}
		}

		// Token: 0x06007CA0 RID: 31904 RVA: 0x002C0BB4 File Offset: 0x002BEDB4
		public MarchingCubesGenerator(Point3DGrid sampler, Mesh meshToUpdate, MeshCollider meshCollider, float3 offset, float scale)
		{
			this._sampler = sampler;
			this._meshToUpdate = meshToUpdate;
			this._meshCollider = meshCollider;
			this._simplifier = new Facepunch.NativeMeshSimplification.NativeMeshSimplifier();
			this._offset = offset;
			this._scale = scale;
			this.vertices0 = new NativeList<float3>(Allocator.Persistent);
			this.vertices1 = new NativeList<float3>(Allocator.Persistent);
			this.vertices2 = new NativeList<float3>(Allocator.Persistent);
			this.indices0 = new NativeList<int>(Allocator.Persistent);
			this.indices1 = new NativeList<int>(Allocator.Persistent);
			this.indices2 = new NativeList<int>(Allocator.Persistent);
			this.indexToIndices = new NativeHashMap<int, int>(0, Allocator.Persistent);
			MarchingCubeManager.Instance.Add(this);
		}

		// Token: 0x06007CA1 RID: 31905 RVA: 0x002C0C7C File Offset: 0x002BEE7C
		public JobHandle ScheduleMarch()
		{
			float3 vertexOffset = new float3((float)this._sampler.Width * 0.5f, (float)this._sampler.Height * 0.5f, (float)this._sampler.Depth * 0.5f) + this._offset;
			MarchJob jobData = new MarchJob
			{
				sampler = this._sampler,
				vertices = this.vertices0,
				indices = this.indices0,
				vertexOffset = vertexOffset,
				scale = this._scale
			};
			CleanupDuplicateVerticesJob jobData2 = new CleanupDuplicateVerticesJob
			{
				inputVertices = this.vertices0,
				inputIndices = this.indices0,
				outputVertices = this.vertices1,
				outputIndices = this.indices1,
				indexToIndices = this.indexToIndices,
				vertexOffset = vertexOffset,
				invScale = math.rcp(this._scale),
				width = this._sampler.Width,
				widthHeight = this._sampler.Height * this._sampler.Width
			};
			JobHandle dependsOn = jobData.Schedule(default(JobHandle));
			return jobData2.Schedule(dependsOn);
		}

		// Token: 0x06007CA2 RID: 31906 RVA: 0x002C0DD8 File Offset: 0x002BEFD8
		public JobHandle ScheduleSimplification(JobHandle inputDeps)
		{
			return this._simplifier.ScheduleMeshSimplify(0.4f, this.vertices1, this.indices1, this.vertices2, this.indices2, inputDeps);
		}

		// Token: 0x06007CA3 RID: 31907 RVA: 0x002C0E04 File Offset: 0x002BF004
		public void ApplyUpdate(bool fromSimplify = false)
		{
			using (MarchingCubesGenerator.p_ApplyUpdate.Auto())
			{
				this._meshToUpdate.Clear();
				NativeList<float3> nativeList = fromSimplify ? this.vertices2 : this.vertices1;
				NativeList<int> nativeList2 = fromSimplify ? this.indices2 : this.indices1;
				this._meshToUpdate.SetVertices<float3>(nativeList.AsArray(), 0, nativeList.Length);
				this._meshToUpdate.SetIndices<int>(nativeList2.AsArray(), 0, nativeList2.Length, MeshTopology.Triangles, 0, true, 0);
				this._meshToUpdate.RecalculateBounds();
				this._meshToUpdate.RecalculateNormals();
				if (global::BaseSculpture.LogMeshStats)
				{
					Debug.Log(string.Format("{0} : tris({1}) verts({2})", this._meshToUpdate.name, nativeList2.Length / 3, nativeList.Length));
				}
			}
		}

		// Token: 0x06007CA4 RID: 31908 RVA: 0x002C0EF8 File Offset: 0x002BF0F8
		public void EnqueueUpdate()
		{
			MarchingCubeManager.Instance.EnqueueUpdate(this);
		}

		// Token: 0x06007CA5 RID: 31909 RVA: 0x002C0F08 File Offset: 0x002BF108
		public void Dispose()
		{
			this.vertices0.Dispose();
			this.vertices1.Dispose();
			this.vertices2.Dispose();
			this.indices0.Dispose();
			this.indices1.Dispose();
			this.indices2.Dispose();
			this.indexToIndices.Dispose();
			this._simplifier.Dispose();
			MarchingCubeManager.Instance.Remove(this);
		}

		// Token: 0x040077AC RID: 30636
		private readonly Point3DGrid _sampler;

		// Token: 0x040077AD RID: 30637
		private readonly Mesh _meshToUpdate;

		// Token: 0x040077AE RID: 30638
		private readonly MeshCollider _meshCollider;

		// Token: 0x040077AF RID: 30639
		private readonly Facepunch.NativeMeshSimplification.NativeMeshSimplifier _simplifier;

		// Token: 0x040077B0 RID: 30640
		private readonly float3 _offset;

		// Token: 0x040077B1 RID: 30641
		private readonly float _scale;

		// Token: 0x040077B2 RID: 30642
		private NativeList<float3> vertices0;

		// Token: 0x040077B3 RID: 30643
		private NativeList<float3> vertices1;

		// Token: 0x040077B4 RID: 30644
		private NativeList<float3> vertices2;

		// Token: 0x040077B5 RID: 30645
		private NativeList<int> indices0;

		// Token: 0x040077B6 RID: 30646
		private NativeList<int> indices1;

		// Token: 0x040077B7 RID: 30647
		private NativeList<int> indices2;

		// Token: 0x040077B8 RID: 30648
		private NativeHashMap<int, int> indexToIndices;

		// Token: 0x040077B9 RID: 30649
		private float4x4 _transform;

		// Token: 0x040077BA RID: 30650
		private static readonly ProfilerMarker p_ApplyUpdate = new ProfilerMarker("MarchingCubes.ApplyUpdate");
	}
}
