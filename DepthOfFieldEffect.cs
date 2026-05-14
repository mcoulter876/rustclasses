using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D0F RID: 3343
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::DepthOfFieldEffectRenderer), "Unity/Depth of Field (Custom)", false)]
[Serializable]
public class DepthOfFieldEffect : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004D7E RID: 19838
	public UnityEngine.Rendering.PostProcessing.FloatParameter focalLength = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 10f
	};

	// Token: 0x04004D7F RID: 19839
	public UnityEngine.Rendering.PostProcessing.FloatParameter focalSize = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.05f
	};

	// Token: 0x04004D80 RID: 19840
	public UnityEngine.Rendering.PostProcessing.FloatParameter aperture = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 11.5f
	};

	// Token: 0x04004D81 RID: 19841
	[Range(0f, 3f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter anamorphicSqueeze = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D82 RID: 19842
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter anamorphicBarrel = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D83 RID: 19843
	public UnityEngine.Rendering.PostProcessing.FloatParameter maxBlurSize = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 2f
	};

	// Token: 0x04004D84 RID: 19844
	public UnityEngine.Rendering.PostProcessing.BoolParameter highResolution = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = true
	};

	// Token: 0x04004D85 RID: 19845
	public global::DOFBlurSampleCountParameter blurSampleCount = new global::DOFBlurSampleCountParameter
	{
		value = global::DOFBlurSampleCount.Low
	};

	// Token: 0x04004D86 RID: 19846
	public Transform focalTransform;
}
