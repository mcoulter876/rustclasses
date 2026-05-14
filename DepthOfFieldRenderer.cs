using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001540 RID: 5440
	[Preserve]
	internal sealed class DepthOfFieldRenderer : PostProcessEffectRenderer<DepthOfField>
	{
		// Token: 0x06007A17 RID: 31255 RVA: 0x002B10E8 File Offset: 0x002AF2E8
		public DepthOfFieldRenderer()
		{
			for (int i = 0; i < 2; i++)
			{
				this.m_CoCHistoryTextures[i] = new RenderTexture[2];
				this.m_HistoryPingPong[i] = 0;
			}
		}

		// Token: 0x06007A18 RID: 31256 RVA: 0x002B1138 File Offset: 0x002AF338
		public override DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth;
		}

		// Token: 0x06007A19 RID: 31257 RVA: 0x002B113C File Offset: 0x002AF33C
		private RenderTextureFormat SelectFormat(RenderTextureFormat primary, RenderTextureFormat secondary)
		{
			if (primary.IsSupported())
			{
				return primary;
			}
			if (secondary.IsSupported())
			{
				return secondary;
			}
			return RenderTextureFormat.Default;
		}

		// Token: 0x06007A1A RID: 31258 RVA: 0x002B1154 File Offset: 0x002AF354
		private float CalculateMaxCoCRadius(int screenHeight)
		{
			float num = (float)base.settings.kernelSize.value * 4f + 6f;
			return Mathf.Min(0.05f, num / (float)screenHeight);
		}

		// Token: 0x06007A1B RID: 31259 RVA: 0x002B1190 File Offset: 0x002AF390
		private RenderTexture CheckHistory(int eye, int id, PostProcessRenderContext context, RenderTextureFormat format)
		{
			RenderTexture renderTexture = this.m_CoCHistoryTextures[eye][id];
			if (this.m_ResetHistory || renderTexture == null || !renderTexture.IsCreated() || renderTexture.width != context.width || renderTexture.height != context.height)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
				renderTexture = context.GetScreenSpaceTemporaryRT(0, format, RenderTextureReadWrite.Linear, 0, 0);
				renderTexture.name = "CoC History, Eye: " + eye.ToString() + ", ID: " + id.ToString();
				renderTexture.filterMode = FilterMode.Bilinear;
				renderTexture.Create();
				this.m_CoCHistoryTextures[eye][id] = renderTexture;
			}
			return renderTexture;
		}

		// Token: 0x06007A1C RID: 31260 RVA: 0x002B1230 File Offset: 0x002AF430
		public override void Render(PostProcessRenderContext context)
		{
			RenderTextureFormat sourceFormat = context.sourceFormat;
			RenderTextureFormat renderTextureFormat = this.SelectFormat(RenderTextureFormat.R8, RenderTextureFormat.RHalf);
			float num = 0.024f * ((float)context.height / 1080f);
			float num2 = base.settings.focalLength.value / 1000f;
			float num3 = Mathf.Max(base.settings.focusDistance.value, num2);
			float num4 = (float)context.screenWidth / (float)context.screenHeight;
			float value = num2 * num2 / (base.settings.aperture.value * (num3 - num2) * num * 2f);
			float num5 = this.CalculateMaxCoCRadius(context.screenHeight);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.depthOfField);
			propertySheet.properties.Clear();
			propertySheet.properties.SetFloat(ShaderIDs.Distance, num3);
			propertySheet.properties.SetFloat(ShaderIDs.LensCoeff, value);
			propertySheet.properties.SetFloat(ShaderIDs.MaxCoC, num5);
			propertySheet.properties.SetFloat(ShaderIDs.RcpMaxCoC, 1f / num5);
			propertySheet.properties.SetFloat(ShaderIDs.RcpAspect, 1f / num4);
			CommandBuffer command = context.command;
			command.BeginSample("DepthOfField");
			context.GetScreenSpaceTemporaryRT(command, ShaderIDs.CoCTex, 0, renderTextureFormat, RenderTextureReadWrite.Linear, FilterMode.Bilinear, 0, 0);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, ShaderIDs.CoCTex, propertySheet, 0, false, null);
			if (context.IsTemporalAntialiasingActive() || context.dlssEnabled)
			{
				float motionBlending = context.temporalAntialiasing.motionBlending;
				float z = this.m_ResetHistory ? 0f : motionBlending;
				Vector2 texelOffset = global::RustTemporalAntialiasingRenderer.Instance.JitterSettings.TexelOffset;
				propertySheet.properties.SetVector(ShaderIDs.TaaParams, new Vector3(texelOffset.x, texelOffset.y, z));
				int num6 = this.m_HistoryPingPong[context.xrActiveEye];
				RenderTexture tex = this.CheckHistory(context.xrActiveEye, ++num6 % 2, context, renderTextureFormat);
				RenderTexture tex2 = this.CheckHistory(context.xrActiveEye, ++num6 % 2, context, renderTextureFormat);
				this.m_HistoryPingPong[context.xrActiveEye] = (num6 + 1) % 2;
				command.BlitFullscreenTriangle(tex, tex2, propertySheet, 1, false, null);
				command.ReleaseTemporaryRT(ShaderIDs.CoCTex);
				command.SetGlobalTexture(ShaderIDs.CoCTex, tex2);
			}
			context.GetScreenSpaceTemporaryRT(command, ShaderIDs.DepthOfFieldTex, 0, sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, context.width / 2, context.height / 2);
			command.BlitFullscreenTriangle(context.source, ShaderIDs.DepthOfFieldTex, propertySheet, 2, false, null);
			context.GetScreenSpaceTemporaryRT(command, ShaderIDs.DepthOfFieldTemp, 0, sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, context.width / 2, context.height / 2);
			command.BlitFullscreenTriangle(ShaderIDs.DepthOfFieldTex, ShaderIDs.DepthOfFieldTemp, propertySheet, (int)(3 + base.settings.kernelSize.value), false, null);
			command.BlitFullscreenTriangle(ShaderIDs.DepthOfFieldTemp, ShaderIDs.DepthOfFieldTex, propertySheet, 7, false, null);
			command.ReleaseTemporaryRT(ShaderIDs.DepthOfFieldTemp);
			if (context.IsDebugOverlayEnabled(DebugOverlay.DepthOfField))
			{
				context.PushDebugOverlay(command, context.source, propertySheet, 9);
			}
			command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 8, false, null);
			command.ReleaseTemporaryRT(ShaderIDs.DepthOfFieldTex);
			if (!context.IsTemporalAntialiasingActive() || context.dlssEnabled)
			{
				command.ReleaseTemporaryRT(ShaderIDs.CoCTex);
			}
			command.EndSample("DepthOfField");
			this.m_ResetHistory = false;
		}

		// Token: 0x06007A1D RID: 31261 RVA: 0x002B160C File Offset: 0x002AF80C
		public override void Release()
		{
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < this.m_CoCHistoryTextures[i].Length; j++)
				{
					RenderTexture.ReleaseTemporary(this.m_CoCHistoryTextures[i][j]);
					this.m_CoCHistoryTextures[i][j] = null;
				}
				this.m_HistoryPingPong[i] = 0;
			}
			this.ResetHistory();
		}

		// Token: 0x0400744C RID: 29772
		private const int k_NumEyes = 2;

		// Token: 0x0400744D RID: 29773
		private const int k_NumCoCHistoryTextures = 2;

		// Token: 0x0400744E RID: 29774
		private readonly RenderTexture[][] m_CoCHistoryTextures = new RenderTexture[2][];

		// Token: 0x0400744F RID: 29775
		private int[] m_HistoryPingPong = new int[2];

		// Token: 0x04007450 RID: 29776
		private const float k_FilmHeight = 0.024f;

		// Token: 0x02001541 RID: 5441
		private enum Pass
		{
			// Token: 0x04007452 RID: 29778
			CoCCalculation,
			// Token: 0x04007453 RID: 29779
			CoCTemporalFilter,
			// Token: 0x04007454 RID: 29780
			DownsampleAndPrefilter,
			// Token: 0x04007455 RID: 29781
			BokehSmallKernel,
			// Token: 0x04007456 RID: 29782
			BokehMediumKernel,
			// Token: 0x04007457 RID: 29783
			BokehLargeKernel,
			// Token: 0x04007458 RID: 29784
			BokehVeryLargeKernel,
			// Token: 0x04007459 RID: 29785
			PostFilter,
			// Token: 0x0400745A RID: 29786
			Combine,
			// Token: 0x0400745B RID: 29787
			DebugOverlay
		}
	}
}
