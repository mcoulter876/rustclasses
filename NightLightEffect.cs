using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D22 RID: 3362
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::NightLightEffectRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.BeforeStack, "Custom/NightLight", true)]
[Serializable]
public class NightLightEffect : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DC4 RID: 19908
	[Range(0f, 25f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter distance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 5f
	};

	// Token: 0x04004DC5 RID: 19909
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter fadeFraction = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.1f
	};

	// Token: 0x04004DC6 RID: 19910
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter brightness = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.1f
	};
}
