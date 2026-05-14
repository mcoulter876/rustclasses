using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D13 RID: 3347
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::FlashbangEffectRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/FlashbangEffect", false)]
[Serializable]
public class FlashbangEffect : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004D8F RID: 19855
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter burnIntensity = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004D90 RID: 19856
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter whiteoutIntensity = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
