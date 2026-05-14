using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200133A RID: 4922
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::CathodeRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/Cathode - Analogue Video", true)]
[Serializable]
public class Cathode : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04006A9A RID: 27290
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter intensity = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04006A9B RID: 27291
	[Range(1f, 16f)]
	public UnityEngine.Rendering.PostProcessing.IntParameter downscale = new UnityEngine.Rendering.PostProcessing.IntParameter
	{
		value = 1
	};

	// Token: 0x04006A9C RID: 27292
	[Range(1f, 16f)]
	public UnityEngine.Rendering.PostProcessing.IntParameter downscaleTemporal = new UnityEngine.Rendering.PostProcessing.IntParameter
	{
		value = 1
	};

	// Token: 0x04006A9D RID: 27293
	[Range(0f, 3f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter horizontalBlur = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04006A9E RID: 27294
	[Range(0f, 3f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter verticalBlur = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04006A9F RID: 27295
	[Range(0f, 5f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter chromaSubsampling = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1.7f
	};

	// Token: 0x04006AA0 RID: 27296
	[Range(0f, 5f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter sharpen = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1.2f
	};

	// Token: 0x04006AA1 RID: 27297
	[Range(0f, 5f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter sharpenRadius = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1.2f
	};

	// Token: 0x04006AA2 RID: 27298
	[Range(0f, 0.5f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter colorNoise = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.05f
	};

	// Token: 0x04006AA3 RID: 27299
	[Range(0f, 5f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter restlessFoot = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.2f
	};

	// Token: 0x04006AA4 RID: 27300
	[Range(0f, 0.1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter footAmplitude = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.02f
	};

	// Token: 0x04006AA5 RID: 27301
	[Range(0f, 3f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter chromaIntensity = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04006AA6 RID: 27302
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter chromaInstability = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04006AA7 RID: 27303
	[Range(0f, 0.1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter chromaOffset = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.02f
	};

	// Token: 0x04006AA8 RID: 27304
	[Range(-2f, 2f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter responseCurve = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04006AA9 RID: 27305
	[Range(-1f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter saturation = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04006AAA RID: 27306
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter cometTrailing = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.3f
	};

	// Token: 0x04006AAB RID: 27307
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter burnIn = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.1f
	};

	// Token: 0x04006AAC RID: 27308
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter tapeDust = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.1f
	};

	// Token: 0x04006AAD RID: 27309
	[Range(0f, 2f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter wobble = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04006AAE RID: 27310
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.Vector2Parameter blackWhiteLevels = new UnityEngine.Rendering.PostProcessing.Vector2Parameter
	{
		value = new Vector2(0f, 1f)
	};

	// Token: 0x04006AAF RID: 27311
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.Vector2Parameter dynamicRange = new UnityEngine.Rendering.PostProcessing.Vector2Parameter
	{
		value = new Vector2(0f, 1f)
	};

	// Token: 0x04006AB0 RID: 27312
	[Range(-1f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter whiteBallance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
