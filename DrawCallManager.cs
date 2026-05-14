using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ConVar;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001463 RID: 5219
	public class DrawCallManager
	{
		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060076AD RID: 30381 RVA: 0x0029BCA4 File Offset: 0x00299EA4
		// (set) Token: 0x060076AE RID: 30382 RVA: 0x0029BCAC File Offset: 0x00299EAC
		public int DrawCallsLastFrame { get; private set; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060076AF RID: 30383 RVA: 0x0029BCB8 File Offset: 0x00299EB8
		public int DrawCallCount
		{
			get
			{
				return this.DrawCalls.Count;
			}
		}

		// Token: 0x060076B0 RID: 30384 RVA: 0x0029BCC8 File Offset: 0x00299EC8
		public DrawCallManager(CellMeshAllocator cellAllocator, GeometryBuffers geometryBuffers)
		{
			this.cellAllocator = cellAllocator;
			this.GeometryBuffers = geometryBuffers;
		}

		// Token: 0x060076B1 RID: 30385 RVA: 0x0029BD08 File Offset: 0x00299F08
		public void Initialize()
		{
			this.DrawCalls = new List<DrawCallManager.DrawCall>();
			this.AllocateNativeMemory();
		}

		// Token: 0x060076B2 RID: 30386 RVA: 0x0029BD1C File Offset: 0x00299F1C
		public void OnDestroy()
		{
			this.FreeNativeMemory();
		}

		// Token: 0x060076B3 RID: 30387 RVA: 0x0029BD24 File Offset: 0x00299F24
		private void AllocateNativeMemory()
		{
			this.IndirectArgCapacity = 1024;
			this.DrawCallArray = new NativeArray<DrawCallJobData>(this.IndirectArgCapacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this.DrawCallBuffer = new GPUBuffer<DrawCallJobData>(this.IndirectArgCapacity, GPUBuffer.Target.Structured);
			this.IndirectArgsBuffer = new GPUBuffer<uint>(this.IndirectArgCapacity * 5, GPUBuffer.Target.IndirectArgs);
			this.IndirectExtraArgBuffer = new GPUBuffer<uint>(this.IndirectArgCapacity, GPUBuffer.Target.Structured);
			this.RenderBuffer = new GPUBuffer<uint>(32000, GPUBuffer.Target.Structured);
		}

		// Token: 0x060076B4 RID: 30388 RVA: 0x0029BD98 File Offset: 0x00299F98
		private void FreeNativeMemory()
		{
			ref this.DrawCallArray.SafeDispose<DrawCallJobData>();
			GPUBuffer<DrawCallJobData> drawCallBuffer = this.DrawCallBuffer;
			if (drawCallBuffer != null)
			{
				drawCallBuffer.Dispose();
			}
			this.DrawCallBuffer = null;
			GPUBuffer<uint> indirectArgsBuffer = this.IndirectArgsBuffer;
			if (indirectArgsBuffer != null)
			{
				indirectArgsBuffer.Dispose();
			}
			this.IndirectArgsBuffer = null;
			GPUBuffer<uint> indirectExtraArgBuffer = this.IndirectExtraArgBuffer;
			if (indirectExtraArgBuffer != null)
			{
				indirectExtraArgBuffer.Dispose();
			}
			this.IndirectExtraArgBuffer = null;
			GPUBuffer<uint> renderBuffer = this.RenderBuffer;
			if (renderBuffer != null)
			{
				renderBuffer.Dispose();
			}
			this.RenderBuffer = null;
		}

		// Token: 0x060076B5 RID: 30389 RVA: 0x0029BE10 File Offset: 0x0029A010
		public void AddDrawCall(InstancedMeshRenderer renderer, int submeshIndex, uint indicies, uint indiciesIndex, uint vertexIndex, MultidrawMeshInfo multidraw)
		{
			int count = this.DrawCalls.Count;
			int num = Math.Min(renderer.Materials.Length - 1, submeshIndex);
			DrawCallManager.DrawCall drawCall = new DrawCallManager.DrawCall
			{
				DrawCallIndex = count,
				LightProbes = renderer.LightProbes,
				Material = renderer.Materials[num],
				MultidrawMaterial = renderer.MultidrawMaterials[num],
				Mesh = renderer.Mesh,
				ReceiveShadows = renderer.RecieveShadows,
				RendererId = renderer.RendererId,
				ShadowMode = renderer.CastShadows,
				MeshCategory = renderer.MeshCategory,
				SubmeshIndex = submeshIndex
			};
			drawCall.JobData = new DrawCallJobData
			{
				IndexCount = indicies,
				IndexStart = indiciesIndex,
				VertexStart = vertexIndex,
				MultidrawIndexStart = (uint)multidraw.IndexStart,
				MultidrawVertexStart = (uint)multidraw.VertexStart,
				DrawCallIndex = count,
				RendererIndex = renderer.RendererId
			};
			this.DrawCalls.Add(drawCall);
			this._needsDrawCallRebuild = true;
			this.EnsureDrawCallCapcity();
			this.DrawCallArray[count] = drawCall.JobData;
			if (!this.NeedsToRebuildMaterialBlocks())
			{
				this.RebuildAllMaterialBlocks();
				return;
			}
			this.UpdateMaterialBlock(drawCall);
		}

		// Token: 0x060076B6 RID: 30390 RVA: 0x0029BF50 File Offset: 0x0029A150
		private bool NeedsToRebuildMaterialBlocks()
		{
			return this.cellAllocator.PositionBuffer.BufferVersion != this._positionBufferVersion || this.cellAllocator.OverrideBuffer.BufferVersion != this._overrideBufferVersion;
		}

		// Token: 0x060076B7 RID: 30391 RVA: 0x0029BF88 File Offset: 0x0029A188
		private void RebuildAllMaterialBlocks()
		{
			this._overrideBufferVersion = this.cellAllocator.OverrideBuffer.BufferVersion;
			this._positionBufferVersion = this.cellAllocator.PositionBuffer.BufferVersion;
			for (int i = 0; i < this.DrawCalls.Count; i++)
			{
				this.UpdateMaterialBlock(this.DrawCalls[i]);
			}
		}

		// Token: 0x060076B8 RID: 30392 RVA: 0x0029BFEC File Offset: 0x0029A1EC
		private void UpdateMaterialBlock(DrawCallManager.DrawCall drawCall)
		{
			MaterialPropertyBlock materialBlock = drawCall.MaterialBlock;
			materialBlock.SetBuffer(InstancingUtil.PositionBufferProperty, this.cellAllocator.PositionBuffer.Buffer);
			materialBlock.SetBuffer(InstancingUtil.RenderBufferProperty, this.RenderBuffer.Buffer);
			materialBlock.SetBuffer(InstancingUtil.IndirectExtraArgProperty, this.IndirectExtraArgBuffer.Buffer);
			materialBlock.SetBuffer(InstancingUtil.Param_MeshOverrideBuffer, this.cellAllocator.OverrideBuffer.Buffer);
			materialBlock.SetBuffer(InstancingUtil.Param_Verticies, this.GeometryBuffers.VertexBuffer.Buffer);
			materialBlock.SetBuffer(InstancingUtil.Param_Triangles, this.GeometryBuffers.TriangleBuffer.Buffer);
			materialBlock.SetInt(InstancingUtil.DrawCallIndexProperty, drawCall.DrawCallIndex);
		}

		// Token: 0x060076B9 RID: 30393 RVA: 0x0029C0A8 File Offset: 0x0029A2A8
		public void EnsureCapacity(int totalMeshCount)
		{
			bool flag = false;
			if (totalMeshCount > this.RenderBuffer.count)
			{
				int newCapacity = Mathf.ClosestPowerOfTwo(totalMeshCount) * 2;
				this.RenderBuffer.Expand(newCapacity, false);
				flag = true;
			}
			if (this.NeedsToRebuildMaterialBlocks())
			{
				flag = true;
			}
			if (this.GeometryBuffers.IsDirty)
			{
				flag = true;
				this.GeometryBuffers.IsDirty = false;
			}
			if (this._needsDrawCallRebuild)
			{
				this.SortAndBatchDrawCalls();
				this._needsDrawCallRebuild = false;
			}
			if (flag)
			{
				this.RebuildAllMaterialBlocks();
			}
		}

		// Token: 0x060076BA RID: 30394 RVA: 0x0029C120 File Offset: 0x0029A320
		private void EnsureDrawCallCapcity()
		{
			if (this.DrawCalls.Count > this.IndirectArgCapacity)
			{
				this.IndirectArgCapacity = Mathf.ClosestPowerOfTwo(this.DrawCalls.Count) * 2;
				ref this.DrawCallArray.Expand(this.IndirectArgCapacity, NativeArrayOptions.ClearMemory, true, false);
				this.DrawCallBuffer.Expand(this.IndirectArgCapacity, false);
				this.DrawCallBuffer.SetData(this.DrawCallArray);
				this.IndirectArgsBuffer.Expand(this.IndirectArgCapacity * 5, false);
				this.IndirectExtraArgBuffer.Expand(this.IndirectArgCapacity, false);
			}
		}

		// Token: 0x060076BB RID: 30395 RVA: 0x0029C1B8 File Offset: 0x0029A3B8
		public void UpdateComputeBuffers()
		{
			this.DrawCallBuffer.SetData(this.DrawCallArray);
		}

		// Token: 0x060076BC RID: 30396 RVA: 0x0029C1CC File Offset: 0x0029A3CC
		private void SortAndBatchDrawCalls()
		{
			this.DrawCalls = (from x in this.DrawCalls
			orderby x.CalculateKey().GetHashCode()
			select x).ToList<DrawCallManager.DrawCall>();
			foreach (DrawCallManager.DrawCall drawCall in this.DrawCalls)
			{
				drawCall.MultiDrawExtraCount = 0;
			}
			for (int i = 0; i < this.DrawCalls.Count; i++)
			{
				DrawCallManager.DrawCall drawCall2 = this.DrawCalls[i];
				int num = i + 1;
				while (num < this.DrawCalls.Count && this.DrawCalls[num].CalculateKey() == drawCall2.CalculateKey())
				{
					drawCall2.MultiDrawExtraCount++;
					num++;
				}
				i += drawCall2.MultiDrawExtraCount;
			}
			for (int j = 0; j < this.DrawCalls.Count; j++)
			{
				DrawCallManager.DrawCall drawCall3 = this.DrawCalls[j];
				drawCall3.DrawCallIndex = j;
				drawCall3.JobData.DrawCallIndex = drawCall3.DrawCallIndex;
				this.DrawCallArray[j] = drawCall3.JobData;
			}
			this.DrawCallBuffer.SetData(this.DrawCallArray);
		}

		// Token: 0x060076BD RID: 30397 RVA: 0x0029C32C File Offset: 0x0029A52C
		public void SubmitDrawCalls()
		{
			this.DrawCallsLastFrame = 0;
			this.SubmitDrawCallsInternal(global::MainCamera.mainCamera);
		}

		// Token: 0x060076BE RID: 30398 RVA: 0x0029C340 File Offset: 0x0029A540
		private void SubmitDrawCallsInternal(Camera camera)
		{
			if (camera == null || !camera.enabled)
			{
				return;
			}
			if (ConVar.Render.IsMultidrawEnabled)
			{
				Shader.EnableKeyword(InstancingUtil.Keyword_Rust_Procedural_Rendering);
			}
			int i = 0;
			while (i < this.DrawCalls.Count)
			{
				DrawCallManager.DrawCall drawCall = this.DrawCalls[i];
				switch (drawCall.MeshCategory)
				{
				case InstancedMeshCategory.BuildingBlock:
					if (ConVar.Render.instanced_toggle_buildings)
					{
						goto IL_74;
					}
					break;
				case InstancedMeshCategory.Cliff:
					if (ConVar.Render.instanced_toggle_cliffs)
					{
						goto IL_74;
					}
					break;
				case InstancedMeshCategory.Other:
					if (ConVar.Render.instanced_toggle_other)
					{
						goto IL_74;
					}
					break;
				default:
					goto IL_74;
				}
				IL_1A7:
				i++;
				continue;
				IL_74:
				int drawCallsLastFrame = this.DrawCallsLastFrame;
				this.DrawCallsLastFrame = drawCallsLastFrame + 1;
				if (ConVar.Render.IsMultidrawEnabled)
				{
					RenderParams renderParams = new RenderParams
					{
						camera = camera,
						layer = 2097152,
						lightProbeUsage = drawCall.LightProbes,
						material = drawCall.MultidrawMaterial,
						worldBounds = this.cullingBounds,
						shadowCastingMode = drawCall.ShadowMode,
						receiveShadows = drawCall.ReceiveShadows,
						matProps = drawCall.MaterialBlock
					};
					if ((renderParams.shadowCastingMode != ShadowCastingMode.On && renderParams.shadowCastingMode != ShadowCastingMode.ShadowsOnly) || ConVar.Render.render_shadows)
					{
						UnityEngine.Graphics.RenderPrimitivesIndexedIndirect(renderParams, MeshTopology.Triangles, this.GeometryBuffers.TriangleBuffer.Buffer, this.IndirectArgsBuffer.Buffer, 1 + drawCall.MultiDrawExtraCount, i);
					}
					i += drawCall.MultiDrawExtraCount;
					goto IL_1A7;
				}
				int argsOffset = drawCall.DrawCallIndex * 5 * 4;
				UnityEngine.Graphics.DrawMeshInstancedIndirect(drawCall.Mesh, drawCall.SubmeshIndex, drawCall.Material, this.cullingBounds, this.IndirectArgsBuffer.Buffer, argsOffset, drawCall.MaterialBlock, drawCall.ShadowMode, drawCall.ReceiveShadows, 2097152, camera, drawCall.LightProbes);
				goto IL_1A7;
			}
			Shader.DisableKeyword(InstancingUtil.Keyword_Rust_Procedural_Rendering);
		}

		// Token: 0x060076BF RID: 30399 RVA: 0x0029C514 File Offset: 0x0029A714
		public void PrintMemoryUsage(StringBuilder builder)
		{
			builder.AppendLine("### DrawCallManager ###");
			builder.MemoryUsage("RenderBuffer", this.RenderBuffer.Buffer);
			builder.MemoryUsage("IndirectArgsBuffer", this.IndirectArgsBuffer.Buffer);
			builder.MemoryUsage("IndirectExtraArgsBuffer", this.IndirectExtraArgBuffer.Buffer);
			builder.MemoryUsage("DrawCallArray", this.DrawCallArray, this.DrawCalls.Count);
			builder.MemoryUsage("DrawCalls", this.DrawCalls);
		}

		// Token: 0x0400702E RID: 28718
		private readonly CellMeshAllocator cellAllocator;

		// Token: 0x0400702F RID: 28719
		private readonly GeometryBuffers GeometryBuffers;

		// Token: 0x04007030 RID: 28720
		public NativeArray<DrawCallJobData> DrawCallArray;

		// Token: 0x04007031 RID: 28721
		public GPUBuffer<DrawCallJobData> DrawCallBuffer;

		// Token: 0x04007032 RID: 28722
		public GPUBuffer<uint> IndirectArgsBuffer;

		// Token: 0x04007033 RID: 28723
		public GPUBuffer<uint> IndirectExtraArgBuffer;

		// Token: 0x04007034 RID: 28724
		public GPUBuffer<uint> RenderBuffer;

		// Token: 0x04007035 RID: 28725
		private int _overrideBufferVersion;

		// Token: 0x04007036 RID: 28726
		private int _positionBufferVersion;

		// Token: 0x04007037 RID: 28727
		private List<DrawCallManager.DrawCall> DrawCalls = new List<DrawCallManager.DrawCall>();

		// Token: 0x04007038 RID: 28728
		private bool _needsDrawCallRebuild;

		// Token: 0x04007039 RID: 28729
		private int IndirectArgCapacity;

		// Token: 0x0400703B RID: 28731
		private const int renderLayer = 2097152;

		// Token: 0x0400703C RID: 28732
		private const int initialCapacity = 1024;

		// Token: 0x0400703D RID: 28733
		private Bounds cullingBounds = new Bounds(Vector3.zero, Vector3.one * 30000f);

		// Token: 0x02001464 RID: 5220
		private class DrawCall
		{
			// Token: 0x060076C0 RID: 30400 RVA: 0x0029C5A4 File Offset: 0x0029A7A4
			public DrawCallKey CalculateKey()
			{
				if (this._key == default(DrawCallKey))
				{
					this._key = new DrawCallKey(this.Material, this.ShadowMode, this.ReceiveShadows, this.LightProbes);
				}
				return this._key;
			}

			// Token: 0x0400703E RID: 28734
			public int DrawCallIndex;

			// Token: 0x0400703F RID: 28735
			public int RendererId;

			// Token: 0x04007040 RID: 28736
			public UnityEngine.Mesh Mesh;

			// Token: 0x04007041 RID: 28737
			public int SubmeshIndex;

			// Token: 0x04007042 RID: 28738
			public Material Material;

			// Token: 0x04007043 RID: 28739
			public Material MultidrawMaterial;

			// Token: 0x04007044 RID: 28740
			public ShadowCastingMode ShadowMode;

			// Token: 0x04007045 RID: 28741
			public bool ReceiveShadows;

			// Token: 0x04007046 RID: 28742
			public LightProbeUsage LightProbes;

			// Token: 0x04007047 RID: 28743
			public InstancedMeshCategory MeshCategory;

			// Token: 0x04007048 RID: 28744
			public int MultiDrawExtraCount;

			// Token: 0x04007049 RID: 28745
			private DrawCallKey _key;

			// Token: 0x0400704A RID: 28746
			public DrawCallJobData JobData;

			// Token: 0x0400704B RID: 28747
			public MaterialPropertyBlock MaterialBlock = new MaterialPropertyBlock();
		}
	}
}
