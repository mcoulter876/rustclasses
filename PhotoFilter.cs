using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D24 RID: 3364
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::PhotoFilterRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/PhotoFilter", true)]
[Serializable]
public class PhotoFilter : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DCB RID: 19915
	public UnityEngine.Rendering.PostProcessing.ColorParameter color = new UnityEngine.Rendering.PostProcessing.ColorParameter
	{
		value = Color.white
	};

	// Token: 0x04004DCC RID: 19916
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter density = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
