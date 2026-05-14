using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D0A RID: 3338
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::BlurOptimizedRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/BlurOptimized", true)]
[Serializable]
public class BlurOptimized : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004D71 RID: 19825
	[Range(0f, 2f)]
	public global::FixedIntParameter downsample = new global::FixedIntParameter
	{
		value = 0
	};

	// Token: 0x04004D72 RID: 19826
	[Range(1f, 4f)]
	public global::FixedIntParameter blurIterations = new global::FixedIntParameter
	{
		value = 1
	};

	// Token: 0x04004D73 RID: 19827
	[Range(0f, 10f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter blurSize = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D74 RID: 19828
	public UnityEngine.Rendering.PostProcessing.FloatParameter fadeToBlurDistance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D75 RID: 19829
	public global::BlurTypeParameter blurType = new global::BlurTypeParameter
	{
		value = global::BlurType.StandardGauss
	};
}
