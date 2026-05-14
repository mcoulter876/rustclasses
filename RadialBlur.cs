using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D26 RID: 3366
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::RadialBlurRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/RadialBlur", true)]
[Serializable]
public class RadialBlur : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DD0 RID: 19920
	[Header("Radial Controls")]
	public UnityEngine.Rendering.PostProcessing.Vector2Parameter center = new UnityEngine.Rendering.PostProcessing.Vector2Parameter
	{
		value = new Vector2(0.5f, 0.5f)
	};

	// Token: 0x04004DD1 RID: 19921
	[Range(0.1f, 2f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter start = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DD2 RID: 19922
	[Range(0f, 2f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter amount = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DD3 RID: 19923
	[Range(0f, 3f)]
	[Header("Blur Quality")]
	public global::FixedIntParameter downsample = new global::FixedIntParameter
	{
		value = 1
	};

	// Token: 0x04004DD4 RID: 19924
	[Range(1f, 4f)]
	public global::FixedIntParameter iterations = new global::FixedIntParameter
	{
		value = 2
	};
}
