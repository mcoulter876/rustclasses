using System;
using ConVar;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D10 RID: 3344
public class DepthOfFieldEffectRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::DepthOfFieldEffect>
{
	// Token: 0x06005EBE RID: 24254 RVA: 0x002182B4 File Offset: 0x002164B4
	public override void Init()
	{
		this.dofShader = Shader.Find("Hidden/PostProcessing/DepthOfFieldEffect");
	}

	// Token: 0x06005EBF RID: 24255 RVA: 0x002182C8 File Offset: 0x002164C8
	private float FocalDistance01(Camera cam, float worldDist)
	{
		return cam.WorldToViewportPoint((worldDist - cam.nearClipPlane) * cam.transform.forward + cam.transform.position).z / (cam.farClipPlane - cam.nearClipPlane);
	}

	// Token: 0x06005EC0 RID: 24256 RVA: 0x00218318 File Offset: 0x00216518
	private void WriteCoc(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context, UnityEngine.Rendering.PostProcessing.PropertySheet sheet)
	{
		CommandBuffer command = context.command;
		RenderTargetIdentifier source = context.source;
		RenderTextureFormat sourceFormat = context.sourceFormat;
		float num = 1f;
		int width = context.width / 2;
		int height = context.height / 2;
		int nameID = Shader.PropertyToID("DOFtemp1");
		int nameID2 = Shader.PropertyToID("DOFtemp2");
		command.GetTemporaryRT(nameID2, width, height, 0, FilterMode.Bilinear, sourceFormat);
		command.BlitFullscreenTriangle(source, nameID2, sheet, 1, false, null);
		float num2 = this.internalBlurWidth * num;
		sheet.properties.SetVector("_Offsets", new Vector4(0f, num2, 0f, num2));
		command.GetTemporaryRT(nameID, width, height, 0, FilterMode.Bilinear, sourceFormat);
		command.BlitFullscreenTriangle(nameID2, nameID, sheet, 0, false, null);
		command.ReleaseTemporaryRT(nameID2);
		sheet.properties.SetVector("_Offsets", new Vector4(num2, 0f, 0f, num2));
		command.GetTemporaryRT(nameID2, width, height, 0, FilterMode.Bilinear, sourceFormat);
		command.BlitFullscreenTriangle(nameID, nameID2, sheet, 0, false, null);
		command.ReleaseTemporaryRT(nameID);
		command.SetGlobalTexture("_FgOverlap", nameID2);
		command.BlitFullscreenTriangle(source, source, sheet, 3, RenderBufferLoadAction.Load, null);
		command.ReleaseTemporaryRT(nameID2);
	}

	// Token: 0x06005EC1 RID: 24257 RVA: 0x00218480 File Offset: 0x00216680
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.dofShader);
		CommandBuffer command = context.command;
		int width = context.width;
		int height = context.height;
		RenderTextureFormat sourceFormat = context.sourceFormat;
		bool value = base.settings.highResolution.value;
		global::DOFBlurSampleCountParameter blurSampleCount = base.settings.blurSampleCount;
		float num = base.settings.focalSize.value;
		float value2 = base.settings.focalLength.value;
		float num2 = base.settings.aperture.value;
		float num3 = base.settings.maxBlurSize.value;
		int nameID = Shader.PropertyToID("DOFrtLow");
		int nameID2 = Shader.PropertyToID("DOFrtLow2");
		num2 = Mathf.Clamp(num2, 1f, 32f);
		num3 = Mathf.Clamp(num3, 0.1f, 32f * ((float)context.height / 1080f));
		num = Mathf.Clamp(num, 0f, 2f);
		this.internalBlurWidth = Mathf.Max(num3, 0f);
		this.focalDistance01 = this.FocalDistance01(context.camera, value2);
		propertySheet.properties.SetVector("_CurveParams", new Vector4(1f, num, num2 / 10f, this.focalDistance01));
		propertySheet.properties.SetVector("_DistortionParams", new Vector4(base.settings.anamorphicSqueeze, base.settings.anamorphicBarrel * 2f, 0f, 0f));
		if (value)
		{
			this.internalBlurWidth *= 2f;
		}
		this.WriteCoc(context, propertySheet);
		if (ConVar.Graphics.dof_debug)
		{
			command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 5, false, null);
			return;
		}
		command.GetTemporaryRT(nameID, width >> 1, height >> 1, 0, FilterMode.Bilinear, sourceFormat);
		command.GetTemporaryRT(nameID2, width >> 1, height >> 1, 0, FilterMode.Bilinear, sourceFormat);
		int pass = 2;
		if (base.settings.anamorphicSqueeze > 0f || base.settings.anamorphicBarrel > 0f)
		{
			command.EnableShaderKeyword("ANAMORPHIC_BOKEH");
		}
		else
		{
			command.DisableShaderKeyword("ANAMORPHIC_BOKEH");
		}
		propertySheet.properties.SetVector("_Offsets", new Vector4(0f, this.internalBlurWidth, 0.025f, this.internalBlurWidth));
		propertySheet.properties.SetInt("_BlurCountMode", (int)blurSampleCount.value);
		command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, pass, false, null);
		command.ReleaseTemporaryRT(nameID);
		command.ReleaseTemporaryRT(nameID2);
	}

	// Token: 0x04004D87 RID: 19847
	private float focalDistance01 = 10f;

	// Token: 0x04004D88 RID: 19848
	private float internalBlurWidth = 1f;

	// Token: 0x04004D89 RID: 19849
	private Shader dofShader;
}
