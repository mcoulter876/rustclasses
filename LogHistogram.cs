using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001590 RID: 5520
	internal sealed class LogHistogram
	{
		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06007B54 RID: 31572 RVA: 0x002B8404 File Offset: 0x002B6604
		// (set) Token: 0x06007B55 RID: 31573 RVA: 0x002B840C File Offset: 0x002B660C
		public ComputeBuffer data { get; private set; }

		// Token: 0x06007B56 RID: 31574 RVA: 0x002B8418 File Offset: 0x002B6618
		public void Generate(PostProcessRenderContext context)
		{
			if (this.data == null)
			{
				this.data = new ComputeBuffer(128, 4);
			}
			Vector4 histogramScaleOffsetRes = this.GetHistogramScaleOffsetRes(context);
			ComputeShader exposureHistogram = context.resources.computeShaders.exposureHistogram;
			CommandBuffer command = context.command;
			command.BeginSample("LogHistogram");
			int kernelIndex = exposureHistogram.FindKernel("KEyeHistogramClear");
			command.SetComputeBufferParam(exposureHistogram, kernelIndex, "_HistogramBuffer", this.data);
			uint num;
			uint num2;
			uint num3;
			exposureHistogram.GetKernelThreadGroupSizes(kernelIndex, out num, out num2, out num3);
			command.DispatchCompute(exposureHistogram, kernelIndex, Mathf.CeilToInt(128f / num), 1, 1);
			kernelIndex = exposureHistogram.FindKernel("KEyeHistogram");
			command.SetComputeBufferParam(exposureHistogram, kernelIndex, "_HistogramBuffer", this.data);
			command.SetComputeTextureParam(exposureHistogram, kernelIndex, "_Source", context.source);
			command.SetComputeVectorParam(exposureHistogram, "_ScaleOffsetRes", histogramScaleOffsetRes);
			exposureHistogram.GetKernelThreadGroupSizes(kernelIndex, out num, out num2, out num3);
			command.DispatchCompute(exposureHistogram, kernelIndex, Mathf.CeilToInt(histogramScaleOffsetRes.z / 2f / num), Mathf.CeilToInt(histogramScaleOffsetRes.w / 2f / num2), 1);
			command.EndSample("LogHistogram");
		}

		// Token: 0x06007B57 RID: 31575 RVA: 0x002B854C File Offset: 0x002B674C
		public Vector4 GetHistogramScaleOffsetRes(PostProcessRenderContext context)
		{
			float num = 18f;
			float num2 = 1f / num;
			float y = 9f * num2;
			return new Vector4(num2, y, (float)context.width, (float)context.height);
		}

		// Token: 0x06007B58 RID: 31576 RVA: 0x002B8584 File Offset: 0x002B6784
		public void Release()
		{
			if (this.data != null)
			{
				this.data.Release();
			}
			this.data = null;
		}

		// Token: 0x040075A2 RID: 30114
		public const int rangeMin = -9;

		// Token: 0x040075A3 RID: 30115
		public const int rangeMax = 9;

		// Token: 0x040075A4 RID: 30116
		private const int k_Bins = 128;
	}
}
