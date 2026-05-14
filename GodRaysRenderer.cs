using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D1C RID: 3356
public class GodRaysRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::GodRays>
{
	// Token: 0x06005ED5 RID: 24277 RVA: 0x00218CF0 File Offset: 0x00216EF0
	public override void Init()
	{
		if (!this.GodRayShader)
		{
			this.GodRayShader = Shader.Find("Hidden/PostProcessing/GodRays");
		}
		if (!this.ScreenClearShader)
		{
			this.ScreenClearShader = Shader.Find("Hidden/PostProcessing/ScreenClear");
		}
		if (!this.SkyMaskShader)
		{
			this.SkyMaskShader = Shader.Find("Hidden/PostProcessing/SkyMask");
		}
	}

	// Token: 0x06005ED6 RID: 24278 RVA: 0x00218D54 File Offset: 0x00216F54
	private void DrawBorder(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context, RenderTargetIdentifier buffer1)
	{
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.ScreenClearShader);
		Rect value = new Rect(0f, (float)(context.height - 1), (float)context.width, 1f);
		Rect value2 = new Rect(0f, 0f, (float)context.width, 1f);
		Rect value3 = new Rect(0f, 0f, 1f, (float)context.height);
		Rect value4 = new Rect((float)(context.width - 1), 0f, 1f, (float)context.height);
		context.command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, buffer1, propertySheet, 0, false, new Rect?(value));
		context.command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, buffer1, propertySheet, 0, false, new Rect?(value2));
		context.command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, buffer1, propertySheet, 0, false, new Rect?(value3));
		context.command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, buffer1, propertySheet, 0, false, new Rect?(value4));
	}

	// Token: 0x06005ED7 RID: 24279 RVA: 0x00218E5C File Offset: 0x0021705C
	private int GetSkyMask(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context, global::ResolutionType resolution, Vector3 lightPos, int blurIterations, float blurRadius, float maxRadius)
	{
		CommandBuffer command = context.command;
		Camera camera = context.camera;
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.SkyMaskShader);
		command.BeginSample("GodRays");
		int width;
		int height;
		int depthBuffer;
		if (resolution == global::ResolutionType.High)
		{
			width = context.screenWidth;
			height = context.screenHeight;
			depthBuffer = 0;
		}
		else if (resolution == global::ResolutionType.Normal)
		{
			width = context.screenWidth / 2;
			height = context.screenHeight / 2;
			depthBuffer = 0;
		}
		else
		{
			width = context.screenWidth / 4;
			height = context.screenHeight / 4;
			depthBuffer = 0;
		}
		int num = Shader.PropertyToID("buffer1");
		int nameID = Shader.PropertyToID("buffer2");
		command.GetTemporaryRT(num, width, height, depthBuffer);
		propertySheet.properties.SetVector("_BlurRadius4", new Vector4(1f, 1f, 0f, 0f) * blurRadius);
		propertySheet.properties.SetVector("_LightPosition", new Vector4(lightPos.x, lightPos.y, lightPos.z, maxRadius));
		if ((camera.depthTextureMode & DepthTextureMode.Depth) != DepthTextureMode.None)
		{
			command.BlitFullscreenTriangle(context.source, num, propertySheet, 1, false, null);
		}
		else
		{
			command.BlitFullscreenTriangle(context.source, num, propertySheet, 2, false, null);
		}
		if (camera.stereoActiveEye == Camera.MonoOrStereoscopicEye.Mono)
		{
			this.DrawBorder(context, num);
		}
		float num2 = blurRadius * 0.0013020834f;
		propertySheet.properties.SetVector("_BlurRadius4", new Vector4(num2, num2, 0f, 0f));
		propertySheet.properties.SetVector("_LightPosition", new Vector4(lightPos.x, lightPos.y, lightPos.z, maxRadius));
		for (int i = 0; i < blurIterations; i++)
		{
			command.GetTemporaryRT(nameID, width, height, depthBuffer);
			command.BlitFullscreenTriangle(num, nameID, propertySheet, 0, false, null);
			command.ReleaseTemporaryRT(num);
			num2 = blurRadius * (((float)i * 2f + 1f) * 6f) / 768f;
			propertySheet.properties.SetVector("_BlurRadius4", new Vector4(num2, num2, 0f, 0f));
			command.GetTemporaryRT(num, width, height, depthBuffer);
			command.BlitFullscreenTriangle(nameID, num, propertySheet, 0, false, null);
			command.ReleaseTemporaryRT(nameID);
			num2 = blurRadius * (((float)i * 2f + 2f) * 6f) / 768f;
			propertySheet.properties.SetVector("_BlurRadius4", new Vector4(num2, num2, 0f, 0f));
		}
		command.EndSample("GodRays");
		return num;
	}

	// Token: 0x06005ED8 RID: 24280 RVA: 0x0021912C File Offset: 0x0021732C
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		Camera camera = context.camera;
		TOD_Sky instance = TOD_Sky.Instance;
		if (instance == null)
		{
			return;
		}
		Vector3 vector = camera.WorldToViewportPoint(instance.Components.LightTransform.position);
		CommandBuffer command = context.command;
		UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.GodRayShader);
		int skyMask = this.GetSkyMask(context, base.settings.Resolution.value, vector, base.settings.BlurIterations.value, base.settings.BlurRadius.value, base.settings.MaxRadius.value);
		Color value = Color.black;
		if ((double)vector.z >= 0.0)
		{
			if (instance.IsDay)
			{
				value = base.settings.Intensity.value * instance.SunVisibility * instance.SunRayColor;
			}
			else
			{
				value = base.settings.Intensity.value * instance.MoonVisibility * instance.MoonRayColor;
			}
		}
		propertySheet.properties.SetColor("_LightColor", value);
		command.SetGlobalTexture("_SkyMask", skyMask);
		if (base.settings.BlendMode.value == global::BlendModeType.Screen)
		{
			context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
		}
		else
		{
			context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 1, false, null);
		}
		command.ReleaseTemporaryRT(skyMask);
	}

	// Token: 0x04004DAA RID: 19882
	private const int PASS_SCREEN = 0;

	// Token: 0x04004DAB RID: 19883
	private const int PASS_ADD = 1;

	// Token: 0x04004DAC RID: 19884
	public Shader GodRayShader;

	// Token: 0x04004DAD RID: 19885
	public Shader ScreenClearShader;

	// Token: 0x04004DAE RID: 19886
	public Shader SkyMaskShader;
}
