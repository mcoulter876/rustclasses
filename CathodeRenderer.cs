using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200133B RID: 4923
public class CathodeRenderer : UnityEngine.Rendering.PostProcessing.PostProcessEffectRenderer<global::Cathode>
{
	// Token: 0x06007184 RID: 29060 RVA: 0x00281608 File Offset: 0x0027F808
	public override void Init()
	{
		base.Init();
		this.grayShader = Shader.Find("Hidden/Shader/Gray");
		this.primaryShader = Shader.Find("Hidden/Shader/PrimaryTransform");
		this.tvShader = Shader.Find("Hidden/Shader/TV");
		this.postTVShader = Shader.Find("Hidden/Shader/PostTV");
		this.trailShader = Shader.Find("Hidden/Shader/Trail");
		this.noiseTex = Resources.Load<Texture2D>("Noise");
	}

	// Token: 0x06007185 RID: 29061 RVA: 0x0028167C File Offset: 0x0027F87C
	public override void Release()
	{
		if (this.noiseTex != null)
		{
			Resources.UnloadAsset(this.noiseTex);
			this.noiseTex = null;
		}
		if (this.temporalRT != null)
		{
			UnityEngine.Object.DestroyImmediate(this.temporalRT);
			this.temporalRT = null;
		}
		base.Release();
	}

	// Token: 0x06007186 RID: 29062 RVA: 0x002816D0 File Offset: 0x0027F8D0
	public override void Render(UnityEngine.Rendering.PostProcessing.PostProcessRenderContext context)
	{
		CommandBuffer command = context.command;
		command.BeginSample("CathodeAnalogueVideo");
		int num = context.width / base.settings.downscaleTemporal;
		int num2 = context.height / base.settings.downscaleTemporal;
		if (this.temporalRT == null || this.temporalRT.width != num || this.temporalRT.height != num2)
		{
			if (this.temporalRT != null)
			{
				UnityEngine.Object.DestroyImmediate(this.temporalRT);
			}
			this.temporalRT = new RenderTexture(num, num2, 0, RenderTextureFormat.DefaultHDR);
		}
		if (base.settings.intensity > 0f)
		{
			UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet = context.propertySheets.Get(this.grayShader);
			UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet2 = context.propertySheets.Get(this.primaryShader);
			UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet3 = context.propertySheets.Get(this.tvShader);
			UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet4 = context.propertySheets.Get(this.postTVShader);
			UnityEngine.Rendering.PostProcessing.PropertySheet propertySheet5 = context.propertySheets.Get(this.trailShader);
			propertySheet.properties.Clear();
			propertySheet2.properties.Clear();
			propertySheet3.properties.Clear();
			propertySheet4.properties.Clear();
			propertySheet5.properties.Clear();
			propertySheet.properties.SetFloat(this._Intensity, base.settings.intensity);
			propertySheet.properties.SetFloat(this._SizeX, base.settings.horizontalBlur);
			propertySheet.properties.SetFloat(this._SizeY, base.settings.verticalBlur);
			propertySheet2.properties.SetFloat(this._Intensity, base.settings.intensity);
			propertySheet2.properties.SetFloat(this._ChromaSubsampling, base.settings.chromaSubsampling * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._Sharpen, base.settings.sharpen * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._SharpenRadius, base.settings.sharpenRadius * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._ColorNoise, base.settings.colorNoise * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._RestlessFoot, base.settings.restlessFoot * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._FootAmplitude, base.settings.footAmplitude * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._ChromaOffset, base.settings.chromaOffset * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._ChromaIntensity, Mathf.Lerp(1f, base.settings.chromaIntensity, base.settings.intensity));
			propertySheet2.properties.SetFloat(this._ChromaInstability, base.settings.chromaInstability * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._BurnIn, base.settings.burnIn * base.settings.intensity);
			propertySheet2.properties.SetFloat(this._TapeDust, 1f - base.settings.tapeDust * base.settings.intensity);
			propertySheet2.properties.SetTexture(this._TrailTex, this.temporalRT);
			propertySheet2.properties.SetTexture(this._NoiseTex, this.noiseTex);
			propertySheet3.properties.SetFloat(this._Intensity, base.settings.intensity);
			propertySheet3.properties.SetFloat(this._Gamma, 1f);
			propertySheet4.properties.SetFloat(this._Intensity, base.settings.intensity);
			propertySheet4.properties.SetFloat(this._ResponseCurve, base.settings.responseCurve * base.settings.intensity);
			propertySheet4.properties.SetFloat(this._Saturation, Mathf.Lerp(1f, base.settings.saturation, base.settings.intensity));
			propertySheet4.properties.SetFloat(this._Wobble, base.settings.wobble * base.settings.intensity);
			propertySheet4.properties.SetFloat(this._Black, base.settings.blackWhiteLevels.value.x * base.settings.intensity);
			propertySheet4.properties.SetFloat(this._White, 1f - (1f - base.settings.blackWhiteLevels.value.y) * base.settings.intensity);
			propertySheet4.properties.SetFloat(this._DynamicRangeMin, base.settings.dynamicRange.value.x * base.settings.intensity);
			propertySheet4.properties.SetFloat(this._DynamicRangeMax, 1f - (1f - base.settings.dynamicRange.value.y) * base.settings.intensity);
			propertySheet4.properties.SetFloat(this._ScreenWhiteBal, base.settings.whiteBallance * base.settings.intensity);
			propertySheet5.properties.SetFloat(this._Trailing, 1f - base.settings.cometTrailing * base.settings.intensity);
			RenderTextureDescriptor desc = new RenderTextureDescriptor
			{
				dimension = TextureDimension.Tex2D,
				width = context.width / base.settings.downscale,
				height = context.height / base.settings.downscale,
				depthBufferBits = 0,
				colorFormat = RenderTextureFormat.DefaultHDR,
				useMipMap = true,
				autoGenerateMips = true,
				msaaSamples = 1
			};
			command.GetTemporaryRT(this._CathodeRT1, desc, FilterMode.Trilinear);
			command.GetTemporaryRT(this._CathodeRT2, desc, FilterMode.Trilinear);
			command.BlitFullscreenTriangle(context.source, this._CathodeRT1, propertySheet, 0, false, null);
			command.BlitFullscreenTriangle(this._CathodeRT1, this._CathodeRT2, propertySheet2, 0, false, null);
			command.BlitFullscreenTriangle(this._CathodeRT1, this.temporalRT, propertySheet5, 0, false, null);
			command.BlitFullscreenTriangle(this._CathodeRT2, this._CathodeRT1, propertySheet4, 0, false, null);
			command.BlitFullscreenTriangle(this._CathodeRT1, context.destination, propertySheet3, 0, false, null);
			command.ReleaseTemporaryRT(this._CathodeRT1);
			command.ReleaseTemporaryRT(this._CathodeRT2);
		}
		else
		{
			command.BlitFullscreenTriangle(context.source, context.destination, false, null);
		}
		command.EndSample("CathodeAnalogueVideo");
	}

	// Token: 0x04006AB1 RID: 27313
	private Texture2D noiseTex;

	// Token: 0x04006AB2 RID: 27314
	private RenderTexture temporalRT;

	// Token: 0x04006AB3 RID: 27315
	private Shader grayShader = Shader.Find("Hidden/Shader/Gray");

	// Token: 0x04006AB4 RID: 27316
	private Shader primaryShader = Shader.Find("Hidden/Shader/PrimaryTransform");

	// Token: 0x04006AB5 RID: 27317
	private Shader tvShader = Shader.Find("Hidden/Shader/TV");

	// Token: 0x04006AB6 RID: 27318
	private Shader postTVShader = Shader.Find("Hidden/Shader/PostTV");

	// Token: 0x04006AB7 RID: 27319
	private Shader trailShader = Shader.Find("Hidden/Shader/Trail");

	// Token: 0x04006AB8 RID: 27320
	private readonly int _CathodeRT1 = Shader.PropertyToID("CathodeRT1");

	// Token: 0x04006AB9 RID: 27321
	private readonly int _CathodeRT2 = Shader.PropertyToID("CathodeRT2");

	// Token: 0x04006ABA RID: 27322
	private readonly int _Intensity = Shader.PropertyToID("_Intensity");

	// Token: 0x04006ABB RID: 27323
	private readonly int _SizeX = Shader.PropertyToID("_SizeX");

	// Token: 0x04006ABC RID: 27324
	private readonly int _SizeY = Shader.PropertyToID("_SizeY");

	// Token: 0x04006ABD RID: 27325
	private readonly int _ChromaSubsampling = Shader.PropertyToID("_ChromaSubsampling");

	// Token: 0x04006ABE RID: 27326
	private readonly int _Sharpen = Shader.PropertyToID("_Sharpen");

	// Token: 0x04006ABF RID: 27327
	private readonly int _SharpenRadius = Shader.PropertyToID("_SharpenRadius");

	// Token: 0x04006AC0 RID: 27328
	private readonly int _ColorNoise = Shader.PropertyToID("_ColorNoise");

	// Token: 0x04006AC1 RID: 27329
	private readonly int _RestlessFoot = Shader.PropertyToID("_RestlessFoot");

	// Token: 0x04006AC2 RID: 27330
	private readonly int _FootAmplitude = Shader.PropertyToID("_FootAmplitude");

	// Token: 0x04006AC3 RID: 27331
	private readonly int _ChromaOffset = Shader.PropertyToID("_ChromaOffset");

	// Token: 0x04006AC4 RID: 27332
	private readonly int _ChromaIntensity = Shader.PropertyToID("_ChromaIntensity");

	// Token: 0x04006AC5 RID: 27333
	private readonly int _ChromaInstability = Shader.PropertyToID("_ChromaInstability");

	// Token: 0x04006AC6 RID: 27334
	private readonly int _BurnIn = Shader.PropertyToID("_BurnIn");

	// Token: 0x04006AC7 RID: 27335
	private readonly int _TapeDust = Shader.PropertyToID("_TapeDust");

	// Token: 0x04006AC8 RID: 27336
	private readonly int _TrailTex = Shader.PropertyToID("_TrailTex");

	// Token: 0x04006AC9 RID: 27337
	private readonly int _NoiseTex = Shader.PropertyToID("_NoiseTex");

	// Token: 0x04006ACA RID: 27338
	private readonly int _Gamma = Shader.PropertyToID("_Gamma");

	// Token: 0x04006ACB RID: 27339
	private readonly int _ResponseCurve = Shader.PropertyToID("_ResponseCurve");

	// Token: 0x04006ACC RID: 27340
	private readonly int _Saturation = Shader.PropertyToID("_Saturation");

	// Token: 0x04006ACD RID: 27341
	private readonly int _Wobble = Shader.PropertyToID("_Wobble");

	// Token: 0x04006ACE RID: 27342
	private readonly int _Black = Shader.PropertyToID("_Black");

	// Token: 0x04006ACF RID: 27343
	private readonly int _White = Shader.PropertyToID("_White");

	// Token: 0x04006AD0 RID: 27344
	private readonly int _DynamicRangeMin = Shader.PropertyToID("_DynamicRangeMin");

	// Token: 0x04006AD1 RID: 27345
	private readonly int _DynamicRangeMax = Shader.PropertyToID("_DynamicRangeMax");

	// Token: 0x04006AD2 RID: 27346
	private readonly int _ScreenWhiteBal = Shader.PropertyToID("_ScreenWhiteBal");

	// Token: 0x04006AD3 RID: 27347
	private readonly int _Trailing = Shader.PropertyToID("_Trailing");
}
