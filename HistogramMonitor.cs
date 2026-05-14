using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001562 RID: 5474
	[Serializable]
	public sealed class HistogramMonitor : Monitor
	{
		// Token: 0x06007A79 RID: 31353 RVA: 0x002B4BFC File Offset: 0x002B2DFC
		internal override void OnDisable()
		{
			base.OnDisable();
			if (this.m_Data != null)
			{
				this.m_Data.Release();
			}
			this.m_Data = null;
		}

		// Token: 0x06007A7A RID: 31354 RVA: 0x002B4C20 File Offset: 0x002B2E20
		internal override bool NeedsHalfRes()
		{
			return true;
		}

		// Token: 0x06007A7B RID: 31355 RVA: 0x002B4C24 File Offset: 0x002B2E24
		internal override bool ShaderResourcesAvailable(PostProcessRenderContext context)
		{
			return context.resources.computeShaders.gammaHistogram;
		}

		// Token: 0x06007A7C RID: 31356 RVA: 0x002B4C3C File Offset: 0x002B2E3C
		internal override void Render(PostProcessRenderContext context)
		{
			base.CheckOutput(this.width, this.height);
			if (this.m_Data == null)
			{
				this.m_Data = new ComputeBuffer(256, 4);
			}
			ComputeShader gammaHistogram = context.resources.computeShaders.gammaHistogram;
			CommandBuffer command = context.command;
			command.BeginSample("GammaHistogram");
			int kernelIndex = gammaHistogram.FindKernel("KHistogramClear");
			command.SetComputeBufferParam(gammaHistogram, kernelIndex, "_HistogramBuffer", this.m_Data);
			command.DispatchCompute(gammaHistogram, kernelIndex, Mathf.CeilToInt(16f), 1, 1);
			kernelIndex = gammaHistogram.FindKernel("KHistogramGather");
			Vector4 vector = new Vector4((float)(context.width / 2), (float)(context.height / 2), (float)(RuntimeUtilities.isLinearColorSpace ? 1 : 0), (float)this.channel);
			command.SetComputeVectorParam(gammaHistogram, "_Params", vector);
			command.SetComputeTextureParam(gammaHistogram, kernelIndex, "_Source", ShaderIDs.HalfResFinalCopy);
			command.SetComputeBufferParam(gammaHistogram, kernelIndex, "_HistogramBuffer", this.m_Data);
			command.DispatchCompute(gammaHistogram, kernelIndex, Mathf.CeilToInt(vector.x / 16f), Mathf.CeilToInt(vector.y / 16f), 1);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.gammaHistogram);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4((float)this.width, (float)this.height, 0f, 0f));
			propertySheet.properties.SetBuffer(ShaderIDs.HistogramBuffer, this.m_Data);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, base.output, propertySheet, 0, false, null);
			command.EndSample("GammaHistogram");
		}

		// Token: 0x040074E3 RID: 29923
		public int width = 512;

		// Token: 0x040074E4 RID: 29924
		public int height = 256;

		// Token: 0x040074E5 RID: 29925
		public HistogramMonitor.Channel channel = HistogramMonitor.Channel.Master;

		// Token: 0x040074E6 RID: 29926
		private ComputeBuffer m_Data;

		// Token: 0x040074E7 RID: 29927
		private const int k_NumBins = 256;

		// Token: 0x040074E8 RID: 29928
		private const int k_ThreadGroupSizeX = 16;

		// Token: 0x040074E9 RID: 29929
		private const int k_ThreadGroupSizeY = 16;

		// Token: 0x02001563 RID: 5475
		public enum Channel
		{
			// Token: 0x040074EB RID: 29931
			Red,
			// Token: 0x040074EC RID: 29932
			Green,
			// Token: 0x040074ED RID: 29933
			Blue,
			// Token: 0x040074EE RID: 29934
			Master
		}
	}
}
