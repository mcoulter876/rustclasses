using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Collections;
using UnityEngine;

namespace Instancing
{
	// Token: 0x0200146C RID: 5228
	public class RenderManager
	{
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060076DC RID: 30428 RVA: 0x0029CA94 File Offset: 0x0029AC94
		// (set) Token: 0x060076DD RID: 30429 RVA: 0x0029CA9C File Offset: 0x0029AC9C
		public int TotalMeshCount { get; private set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060076DE RID: 30430 RVA: 0x0029CAA8 File Offset: 0x0029ACA8
		// (set) Token: 0x060076DF RID: 30431 RVA: 0x0029CAB0 File Offset: 0x0029ACB0
		public int TotalDrawCallCount { get; private set; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060076E0 RID: 30432 RVA: 0x0029CABC File Offset: 0x0029ACBC
		public int RendererCount
		{
			get
			{
				return this.Renderers.Count;
			}
		}

		// Token: 0x060076E1 RID: 30433 RVA: 0x0029CACC File Offset: 0x0029ACCC
		public RenderManager(DrawCallManager drawCalls, GeometryBuffers geometryBuffers, MaterialCache materialCache)
		{
			this.drawCallManager = drawCalls;
			this.GeometryBuffers = geometryBuffers;
			this._materialCache = materialCache;
		}

		// Token: 0x060076E2 RID: 30434 RVA: 0x0029CB00 File Offset: 0x0029AD00
		public void Initialize()
		{
			this.Renderers = new List<InstancedMeshRenderer>();
			this.rendererLookup = new Dictionary<MeshRenderKey, InstancedMeshRenderer>();
			this.TotalMeshCount = 0;
			this.TotalDrawCallCount = 0;
			this.AllocateNativeMemory();
		}

		// Token: 0x060076E3 RID: 30435 RVA: 0x0029CB2C File Offset: 0x0029AD2C
		public void OnDestroy()
		{
			this.FreeNativeMemory();
		}

		// Token: 0x060076E4 RID: 30436 RVA: 0x0029CB34 File Offset: 0x0029AD34
		private void AllocateNativeMemory()
		{
			this.RendererArray = new NativeArray<InstancedRendererJobData>(512, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.MeshCountArray = new NativeArray<uint>(512, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		}

		// Token: 0x060076E5 RID: 30437 RVA: 0x0029CB5C File Offset: 0x0029AD5C
		private void FreeNativeMemory()
		{
			ref this.RendererArray.SafeDispose<InstancedRendererJobData>();
			ref this.MeshCountArray.SafeDispose<uint>();
		}

		// Token: 0x060076E6 RID: 30438 RVA: 0x0029CB74 File Offset: 0x0029AD74
		public void OnMeshAdded(int rendererId)
		{
			this.MeshCountArray[rendererId] = this.MeshCountArray[rendererId] + 1U;
			int totalMeshCount = this.TotalMeshCount;
			this.TotalMeshCount = totalMeshCount + 1;
		}

		// Token: 0x060076E7 RID: 30439 RVA: 0x0029CBAC File Offset: 0x0029ADAC
		public void OnMeshRemoved(int rendererId)
		{
			this.MeshCountArray[rendererId] = this.MeshCountArray[rendererId] - 1U;
			int totalMeshCount = this.TotalMeshCount;
			this.TotalMeshCount = totalMeshCount - 1;
		}

		// Token: 0x060076E8 RID: 30440 RVA: 0x0029CBE4 File Offset: 0x0029ADE4
		public Bounds CalculateMeshBounds(int meshId, Matrix4x4 localToWorld)
		{
			return GeometryUtility.CalculateBounds(this.Renderers[meshId].BoundsPoints, localToWorld);
		}

		// Token: 0x060076E9 RID: 30441 RVA: 0x0029CC00 File Offset: 0x0029AE00
		public bool DoesRendererHaveShadow(int meshId)
		{
			return this.Renderers[meshId].HasShadow;
		}

		// Token: 0x060076EA RID: 30442 RVA: 0x0029CC14 File Offset: 0x0029AE14
		public bool DoesRendererHaveMesh(int rendererId)
		{
			return this.Renderers[rendererId].HasMesh;
		}

		// Token: 0x060076EB RID: 30443 RVA: 0x0029CC28 File Offset: 0x0029AE28
		public bool IsLastLOD(int rendererId)
		{
			return this.Renderers[rendererId].IsLastLod;
		}

		// Token: 0x060076EC RID: 30444 RVA: 0x0029CC3C File Offset: 0x0029AE3C
		public int GetRendererId(InstancedLODState lod)
		{
			InstancedMeshRenderer instancedMeshRenderer = this.GetRenderer(lod);
			if (instancedMeshRenderer == null)
			{
				instancedMeshRenderer = this.RegisterRenderer(lod);
			}
			return instancedMeshRenderer.RendererId;
		}

		// Token: 0x060076ED RID: 30445 RVA: 0x0029CC64 File Offset: 0x0029AE64
		public float GetMinDistance(int rendererId)
		{
			return this.RendererArray[rendererId].MinDistance;
		}

		// Token: 0x060076EE RID: 30446 RVA: 0x0029CC78 File Offset: 0x0029AE78
		public float GetMaxDistance(int rendererId)
		{
			return this.RendererArray[rendererId].MaxDistance;
		}

		// Token: 0x060076EF RID: 30447 RVA: 0x0029CC8C File Offset: 0x0029AE8C
		public Mesh GetMeshForRenderer(int rendererId)
		{
			return this.Renderers[rendererId].Mesh;
		}

		// Token: 0x060076F0 RID: 30448 RVA: 0x0029CCA0 File Offset: 0x0029AEA0
		private InstancedMeshRenderer GetRenderer(InstancedLODState lod)
		{
			MeshRenderKey key = new MeshRenderKey(lod.Mesh, lod.Materials, lod.CastShadows, lod.RecieveShadows, lod.LightProbes);
			InstancedMeshRenderer result;
			this.rendererLookup.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x060076F1 RID: 30449 RVA: 0x0029CCE4 File Offset: 0x0029AEE4
		private InstancedMeshRenderer RegisterRenderer(InstancedLODState lod)
		{
			MeshRenderKey meshRenderKey = new MeshRenderKey(lod.Mesh, lod.Materials, lod.CastShadows, lod.RecieveShadows, lod.LightProbes);
			InstancedMeshRenderer result;
			if (this.rendererLookup.TryGetValue(meshRenderKey, out result))
			{
				Debug.LogWarning("Tried to register a renderer that already exists: skipping");
				return result;
			}
			int count = this.Renderers.Count;
			int drawCallCount = this.drawCallManager.DrawCallCount;
			Material[] multidrawMaterials = (from x in meshRenderKey.Materials
			select this._materialCache.EnableProceduralInstancing(x)).ToArray<Material>();
			InstancedMeshRenderer instancedMeshRenderer = new InstancedMeshRenderer(count, drawCallCount, meshRenderKey, multidrawMaterials, lod.LodLevel, lod.TotalLodLevels, lod.MeshCategory, this.GeometryBuffers);
			for (int i = 0; i < instancedMeshRenderer.DrawCallCount; i++)
			{
				Mesh mesh = instancedMeshRenderer.Mesh;
				this.drawCallManager.AddDrawCall(instancedMeshRenderer, i, mesh.GetIndexCount(i), mesh.GetIndexStart(i), mesh.GetBaseVertex(i), instancedMeshRenderer.MultidrawSubmeshes[i]);
			}
			this.rendererLookup[meshRenderKey] = instancedMeshRenderer;
			this.Renderers.Add(instancedMeshRenderer);
			InstancedRendererJobData value = new InstancedRendererJobData
			{
				Id = count,
				MinDistance = lod.MinimumDistance,
				MaxDistance = lod.MaximumDistance,
				ShadowMode = instancedMeshRenderer.CastShadows,
				DrawCallCount = instancedMeshRenderer.DrawCallCount
			};
			this.EnsureJobDataCapacity();
			this.RendererArray[count] = value;
			this.TotalDrawCallCount += instancedMeshRenderer.DrawCallCount;
			return instancedMeshRenderer;
		}

		// Token: 0x060076F2 RID: 30450 RVA: 0x0029CE74 File Offset: 0x0029B074
		private void EnsureJobDataCapacity()
		{
			if (this.RendererArray.Length <= this.Renderers.Count)
			{
				int newCapacity = Mathf.ClosestPowerOfTwo(this.Renderers.Count) * 2;
				ref this.RendererArray.Expand(newCapacity, NativeArrayOptions.ClearMemory, true, false);
				ref this.MeshCountArray.Expand(newCapacity, NativeArrayOptions.ClearMemory, true, false);
			}
		}

		// Token: 0x060076F3 RID: 30451 RVA: 0x0029CECC File Offset: 0x0029B0CC
		public void PrintMemoryUsage(StringBuilder builder)
		{
			builder.AppendLine("### RenderManager ###");
			builder.MemoryUsage("Renderers", this.Renderers);
			builder.MemoryUsage("RendererArray", this.RendererArray, -1);
			builder.MemoryUsage("MeshCountArray", this.MeshCountArray, -1);
		}

		// Token: 0x0400705E RID: 28766
		public NativeArray<InstancedRendererJobData> RendererArray;

		// Token: 0x0400705F RID: 28767
		public NativeArray<uint> MeshCountArray;

		// Token: 0x04007060 RID: 28768
		private Dictionary<MeshRenderKey, InstancedMeshRenderer> rendererLookup = new Dictionary<MeshRenderKey, InstancedMeshRenderer>();

		// Token: 0x04007061 RID: 28769
		public List<InstancedMeshRenderer> Renderers = new List<InstancedMeshRenderer>();

		// Token: 0x04007062 RID: 28770
		public GeometryBuffers GeometryBuffers;

		// Token: 0x04007065 RID: 28773
		private const int initialRendererCapacity = 512;

		// Token: 0x04007066 RID: 28774
		private readonly DrawCallManager drawCallManager;

		// Token: 0x04007067 RID: 28775
		private readonly MaterialCache _materialCache;
	}
}
