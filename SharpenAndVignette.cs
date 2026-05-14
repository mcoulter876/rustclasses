using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D30 RID: 3376
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::SharpenAndVignetteRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/SharpenAndVignette", true)]
[Serializable]
public class SharpenAndVignette : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DF6 RID: 19958
	[Header("Sharpen")]
	public UnityEngine.Rendering.PostProcessing.BoolParameter applySharpen = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = true
	};

	// Token: 0x04004DF7 RID: 19959
	[Range(0f, 5f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter strength = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DF8 RID: 19960
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter clamp = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DF9 RID: 19961
	[Header("Vignette")]
	public UnityEngine.Rendering.PostProcessing.BoolParameter applyVignette = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = true
	};

	// Token: 0x04004DFA RID: 19962
	[Range(-100f, 100f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter sharpness = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DFB RID: 19963
	[Range(0f, 100f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter darkness = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
