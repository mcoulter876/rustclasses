using System;
using ConVar;
using Unity.Mathematics;
using UnityEngine;

namespace Instancing
{
	// Token: 0x02001478 RID: 5240
	public class GPUInstancedCulling
	{
		// Token: 0x0600770E RID: 30478 RVA: 0x0029D2B0 File Offset: 0x0029B4B0
		public void Initialize()
		{
			this.AllocateNativeMemory();
		}

		// Token: 0x0600770F RID: 30479 RVA: 0x0029D2B8 File Offset: 0x0029B4B8
		public void OnDestroy()
		{
			this.FreeNativeMemory();
		}

		// Token: 0x06007710 RID: 30480 RVA: 0x0029D2C0 File Offset: 0x0029B4C0
		private void AllocateNativeMemory()
		{
			this.tempBuffer = new GPUBuffer<uint>(1024, GPUBuffer.Target.Structured);
			this.postCullMeshCounts = new GPUBuffer<uint>(1024, GPUBuffer.Target.Structured);
		}

		// Token: 0x06007711 RID: 30481 RVA: 0x0029D2E4 File Offset: 0x0029B4E4
		private void FreeNativeMemory()
		{
			GPUBuffer<uint> gpubuffer = this.tempBuffer;
			if (gpubuffer != null)
			{
				gpubuffer.Dispose();
			}
			this.tempBuffer = null;
			GPUBuffer<uint> gpubuffer2 = this.postCullMeshCounts;
			if (gpubuffer2 != null)
			{
				gpubuffer2.Dispose();
			}
			this.postCullMeshCounts = null;
		}

		// Token: 0x06007712 RID: 30482 RVA: 0x0029D318 File Offset: 0x0029B518
		public void SimpleCulling(GPUInstancedCulling.CullingParameters options)
		{
			if (options.renderSlices.count < options.sliceCount + 1)
			{
				throw new ArgumentException("SliceIndexes must be at least as large as slice count + 1!");
			}
			if (this.tempBuffer.count < options.inputBuffer.count)
			{
				this.tempBuffer.Expand(options.inputBuffer.count, false);
			}
			if (this.postCullMeshCounts.count < options.renderSlices.count)
			{
				this.postCullMeshCounts.Expand(options.renderSlices.count, false);
			}
			GPUInstancedCulling.ClearBuffer(SingletonComponent<global::InstancedScheduler>.Instance.ClearBufferShader, this.tempBuffer);
			GPUInstancedCulling.ClearBuffer(SingletonComponent<global::InstancedScheduler>.Instance.ClearBufferShader, this.postCullMeshCounts);
			GPUInstancedCulling.ClearBuffer(SingletonComponent<global::InstancedScheduler>.Instance.ClearBufferShader, options.renderBuffer);
			GPUInstancedCulling.ClearBuffer(SingletonComponent<global::InstancedScheduler>.Instance.ClearBufferShader, options.indirectArgs);
			GPUInstancedCulling.ClearBuffer(SingletonComponent<global::InstancedScheduler>.Instance.ClearBufferShader, options.indirectExtraArgs);
			GPUInstancedCulling.CullingShader(options.cullShader, options.inputBuffer, options.inputLength, this.tempBuffer, options.renderSlices, options.frustumPlanes, options.shadowCameras, options.cameraPosition, options.maxDistance, options.distanceScale, options.frustumCulling);
			GPUInstancedCulling.SimplePostCull(options.postCullShader, this.tempBuffer, options.renderBuffer, options.renderSlices, options.sliceCount, this.postCullMeshCounts);
			GPUInstancedCulling.WriteIndirectArgs(SingletonComponent<global::InstancedScheduler>.Instance.WriteIndirectArgsShader, this.postCullMeshCounts, options.renderSlices, options.drawCalls, options.drawCallCount, options.indirectArgs, options.indirectExtraArgs);
		}

		// Token: 0x06007713 RID: 30483 RVA: 0x0029D4B0 File Offset: 0x0029B6B0
		private static void CullingShader(ComputeShader shader, GPUBuffer<InstancedCullData> inputBuffer, int inputLength, GPUBuffer<uint> outputBuffer, GPUBuffer<RenderSlice> renderSlices, GPUBuffer<float4> frustumPlanes, int shadowCameras, Vector3 cameraPosition, float maxDistance, float distanceScale, bool frustumCulling)
		{
			if (outputBuffer.stride != 4)
			{
				throw new ArgumentException(string.Format("Cull output buffer must have a stride of 4 ({0})!", outputBuffer.stride));
			}
			int iterationCount = GPUInstancedCulling.GetIterationCount(inputLength, 1024);
			if (iterationCount == 0)
			{
				return;
			}
			int num = shader.FindKernel("CullingKernel");
			shader.SetBuffer(num, GPUInstancedCulling.Param_InputBuffer, inputBuffer);
			shader.SetBuffer(num, GPUInstancedCulling.Param_OutputBuffer, outputBuffer);
			shader.SetBuffer(num, GPUInstancedCulling.Param_RenderSlices, renderSlices);
			shader.SetBuffer(num, GPUInstancedCulling.Param_FrustumPlanes, frustumPlanes);
			shader.SetVector(GPUInstancedCulling.Param_CameraPosition, cameraPosition);
			shader.SetFloat(GPUInstancedCulling.Param_MaxDistance, maxDistance);
			shader.SetFloat(GPUInstancedCulling.Param_DistanceScale, distanceScale);
			shader.SetFloat(GPUInstancedCulling.Param_FrustumCullingEnabled, frustumCulling ? 1f : 0f);
			shader.SetInt(GPUInstancedCulling.Param_ShadowFrustumCount, shadowCameras);
			shader.Dispatch(num, iterationCount, 1, 1);
		}

		// Token: 0x06007714 RID: 30484 RVA: 0x0029D594 File Offset: 0x0029B794
		private static void SimplePostCull(ComputeShader shader, GPUBuffer<uint> inputBuffer, GPUBuffer<uint> outputBuffer, GPUBuffer<RenderSlice> renderSlices, int sliceCount, GPUBuffer<uint> sliceCounts)
		{
			int iterationCount = GPUInstancedCulling.GetIterationCount(sliceCount, 1024);
			if (iterationCount == 0)
			{
				return;
			}
			int num = shader.FindKernel("SimplePostCull");
			shader.SetBuffer(num, GPUInstancedCulling.Param_InputBuffer, inputBuffer);
			shader.SetBuffer(num, GPUInstancedCulling.Param_OutputBuffer, outputBuffer);
			shader.SetBuffer(num, GPUInstancedCulling.Param_RenderSlices, renderSlices);
			shader.SetBuffer(num, GPUInstancedCulling.Param_SliceCounts, sliceCounts);
			shader.SetInt(GPUInstancedCulling.Param_SliceCount, (ConVar.Render.max_renderers > 0) ? ConVar.Render.max_renderers : sliceCount);
			shader.Dispatch(num, iterationCount, 1, 1);
		}

		// Token: 0x06007715 RID: 30485 RVA: 0x0029D61C File Offset: 0x0029B81C
		private static void WriteIndirectArgs(ComputeShader shader, GPUBuffer<uint> sliceCounts, GPUBuffer<RenderSlice> renderSlices, GPUBuffer<DrawCallJobData> drawCalls, int drawCallCount, GPUBuffer<uint> indirectArgs, GPUBuffer<uint> indirectExtraArgs)
		{
			int iterationCount = GPUInstancedCulling.GetIterationCount(drawCallCount, 1024);
			if (iterationCount == 0)
			{
				return;
			}
			int num = shader.FindKernel("WriteIndirectArgs");
			shader.SetBuffer(num, GPUInstancedCulling.Param_SliceCounts, sliceCounts);
			shader.SetBuffer(num, GPUInstancedCulling.Param_RenderSlices, renderSlices);
			shader.SetBuffer(num, GPUInstancedCulling.Param_DrawCalls, drawCalls);
			shader.SetInt(GPUInstancedCulling.Param_DrawCallCount, drawCallCount);
			shader.SetBuffer(num, GPUInstancedCulling.Param_IndirectArgs, indirectArgs);
			shader.SetBuffer(num, GPUInstancedCulling.Param_IndirectExtraArgs, indirectExtraArgs);
			shader.SetInt(GPUInstancedCulling.Param_Multidraw_Enabled, ConVar.Render.IsMultidrawEnabled ? 1 : 0);
			shader.Dispatch(num, iterationCount, 1, 1);
		}

		// Token: 0x06007716 RID: 30486 RVA: 0x0029D6B8 File Offset: 0x0029B8B8
		private static void ClearBuffer(ComputeShader shader, GPUBuffer<uint> buffer)
		{
			int count = buffer.count;
			int iterationCount = GPUInstancedCulling.GetIterationCount(count, 1024);
			int num = shader.FindKernel("ClearBufferKernel");
			shader.SetBuffer(num, GPUInstancedCulling.Param_ComputeBuffer, buffer);
			shader.SetInt(GPUInstancedCulling.Param_Length, count);
			shader.Dispatch(num, iterationCount, 1, 1);
		}

		// Token: 0x06007717 RID: 30487 RVA: 0x0029D708 File Offset: 0x0029B908
		private static int GetIterationCount(int count, int threads)
		{
			return count / threads + ((count % threads == 0) ? 0 : 1);
		}

		// Token: 0x0400707C RID: 28796
		private static readonly int Param_InputBuffer = Shader.PropertyToID("_InputBuffer");

		// Token: 0x0400707D RID: 28797
		private static readonly int Param_OutputBuffer = Shader.PropertyToID("_OutputBuffer");

		// Token: 0x0400707E RID: 28798
		private static readonly int Param_ComputeBuffer = Shader.PropertyToID("_ComputeBuffer");

		// Token: 0x0400707F RID: 28799
		private static readonly int Param_IndirectArgs = Shader.PropertyToID("_IndirectArgs");

		// Token: 0x04007080 RID: 28800
		private static readonly int Param_IndirectExtraArgs = Shader.PropertyToID("_IndirectExtraArgs");

		// Token: 0x04007081 RID: 28801
		private static readonly int Param_RenderSlices = Shader.PropertyToID("_RenderSlices");

		// Token: 0x04007082 RID: 28802
		private static readonly int Param_SliceCounts = Shader.PropertyToID("_SliceCounts");

		// Token: 0x04007083 RID: 28803
		private static readonly int Param_FrustumPlanes = Shader.PropertyToID("_FrustumPlanes");

		// Token: 0x04007084 RID: 28804
		private static readonly int Param_ShadowFrustumCount = Shader.PropertyToID("_ShadowFrustumCount");

		// Token: 0x04007085 RID: 28805
		private static readonly int Param_CameraPosition = Shader.PropertyToID("_CameraPosition");

		// Token: 0x04007086 RID: 28806
		private static readonly int Param_MaxDistance = Shader.PropertyToID("_MaxDistance");

		// Token: 0x04007087 RID: 28807
		private static readonly int Param_DistanceScale = Shader.PropertyToID("_DistanceScale");

		// Token: 0x04007088 RID: 28808
		private static readonly int Param_SliceCount = Shader.PropertyToID("_SliceCount");

		// Token: 0x04007089 RID: 28809
		private static readonly int Param_Length = Shader.PropertyToID("_Length");

		// Token: 0x0400708A RID: 28810
		private static readonly int Param_DrawCalls = Shader.PropertyToID("_DrawCalls");

		// Token: 0x0400708B RID: 28811
		private static readonly int Param_DrawCallCount = Shader.PropertyToID("_DrawCallCount");

		// Token: 0x0400708C RID: 28812
		private static readonly int Param_Multidraw_Enabled = Shader.PropertyToID("_Multidraw_Enabled");

		// Token: 0x0400708D RID: 28813
		private static readonly int Param_FrustumCullingEnabled = Shader.PropertyToID("_FrustumCullingEnabled");

		// Token: 0x0400708E RID: 28814
		private GPUBuffer<uint> tempBuffer;

		// Token: 0x0400708F RID: 28815
		private GPUBuffer<uint> postCullMeshCounts;

		// Token: 0x02001479 RID: 5241
		public struct CullingParameters
		{
			// Token: 0x04007090 RID: 28816
			public ComputeShader cullShader;

			// Token: 0x04007091 RID: 28817
			public ComputeShader postCullShader;

			// Token: 0x04007092 RID: 28818
			public int shadowCameras;

			// Token: 0x04007093 RID: 28819
			public Vector3 cameraPosition;

			// Token: 0x04007094 RID: 28820
			public float maxDistance;

			// Token: 0x04007095 RID: 28821
			public float distanceScale;

			// Token: 0x04007096 RID: 28822
			public GPUBuffer<float4> frustumPlanes;

			// Token: 0x04007097 RID: 28823
			public bool frustumCulling;

			// Token: 0x04007098 RID: 28824
			public GPUBuffer<InstancedCullData> inputBuffer;

			// Token: 0x04007099 RID: 28825
			public int inputLength;

			// Token: 0x0400709A RID: 28826
			public GPUBuffer<DrawCallJobData> drawCalls;

			// Token: 0x0400709B RID: 28827
			public int drawCallCount;

			// Token: 0x0400709C RID: 28828
			public GPUBuffer<RenderSlice> renderSlices;

			// Token: 0x0400709D RID: 28829
			public int sliceCount;

			// Token: 0x0400709E RID: 28830
			public GPUBuffer<uint> renderBuffer;

			// Token: 0x0400709F RID: 28831
			public GPUBuffer<uint> indirectArgs;

			// Token: 0x040070A0 RID: 28832
			public GPUBuffer<uint> indirectExtraArgs;
		}
	}
}
