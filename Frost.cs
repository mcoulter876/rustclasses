using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D15 RID: 3349
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::FrostRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/Frost", true)]
[Serializable]
public class Frost : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004D94 RID: 19860
	[Range(0f, 16f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter scale = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D95 RID: 19861
	public UnityEngine.Rendering.PostProcessing.BoolParameter enableVignette = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = true
	};

	// Token: 0x04004D96 RID: 19862
	[Range(0f, 100f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter sharpness = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D97 RID: 19863
	[Range(0f, 100f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter darkness = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
