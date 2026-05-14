using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001567 RID: 5479
	[Serializable]
	public sealed class VectorscopeMonitor : Monitor
	{
		// Token: 0x06007A8B RID: 31371 RVA: 0x002B5110 File Offset: 0x002B3310
		internal override void OnDisable()
		{
			base.OnDisable();
			if (this.m_Data != null)
			{
				this.m_Data.Release();
			}
			this.m_Data = null;
		}

		// Token: 0x06007A8C RID: 31372 RVA: 0x002B5134 File Offset: 0x002B3334
		internal override bool NeedsHalfRes()
		{
			return true;
		}

		// Token: 0x06007A8D RID: 31373 RVA: 0x002B5138 File Offset: 0x002B3338
		internal override bool ShaderResourcesAvailable(PostProcessRenderContext context)
		{
			return context.resources.computeShaders.vectorscope;
		}

		// Token: 0x06007A8E RID: 31374 RVA: 0x002B5150 File Offset: 0x002B3350
		internal override void Render(PostProcessRenderContext context)
		{
			base.CheckOutput(this.size, this.size);
			this.exposure = Mathf.Max(0f, this.exposure);
			int num = this.size * this.size;
			if (this.m_Data == null)
			{
				this.m_Data = new ComputeBuffer(num, 4);
			}
			else if (this.m_Data.count != num)
			{
				this.m_Data.Release();
				this.m_Data = new ComputeBuffer(num, 4);
			}
			ComputeShader vectorscope = context.resources.computeShaders.vectorscope;
			CommandBuffer command = context.command;
			command.BeginSample("Vectorscope");
			Vector4 vector = new Vector4((float)(context.width / 2), (float)(context.height / 2), (float)this.size, (float)(RuntimeUtilities.isLinearColorSpace ? 1 : 0));
			int kernelIndex = vectorscope.FindKernel("KVectorscopeClear");
			command.SetComputeBufferParam(vectorscope, kernelIndex, "_VectorscopeBuffer", this.m_Data);
			command.SetComputeVectorParam(vectorscope, "_Params", vector);
			command.DispatchCompute(vectorscope, kernelIndex, Mathf.CeilToInt((float)this.size / 16f), Mathf.CeilToInt((float)this.size / 16f), 1);
			kernelIndex = vectorscope.FindKernel("KVectorscopeGather");
			command.SetComputeBufferParam(vectorscope, kernelIndex, "_VectorscopeBuffer", this.m_Data);
			command.SetComputeTextureParam(vectorscope, kernelIndex, "_Source", ShaderIDs.HalfResFinalCopy);
			command.DispatchCompute(vectorscope, kernelIndex, Mathf.CeilToInt(vector.x / 16f), Mathf.CeilToInt(vector.y / 16f), 1);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.vectorscope);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4((float)this.size, (float)this.size, this.exposure, 0f));
			propertySheet.properties.SetBuffer(ShaderIDs.VectorscopeBuffer, this.m_Data);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, base.output, propertySheet, 0, false, null);
			command.EndSample("Vectorscope");
		}

		// Token: 0x040074F9 RID: 29945
		public int size = 256;

		// Token: 0x040074FA RID: 29946
		public float exposure = 0.12f;

		// Token: 0x040074FB RID: 29947
		private ComputeBuffer m_Data;

		// Token: 0x040074FC RID: 29948
		private const int k_ThreadGroupSizeX = 16;

		// Token: 0x040074FD RID: 29949
		private const int k_ThreadGroupSizeY = 16;
	}
}
