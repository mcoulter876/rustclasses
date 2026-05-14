using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D1D RID: 3357
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::GreyScaleRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/GreyScale", true)]
[Serializable]
public class GreyScale : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DAF RID: 19887
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter redLuminance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DB0 RID: 19888
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter greenLuminance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DB1 RID: 19889
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter blueLuminance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DB2 RID: 19890
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter amount = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DB3 RID: 19891
	[ColorUsage(false, true)]
	public UnityEngine.Rendering.PostProcessing.ColorParameter color = new UnityEngine.Rendering.PostProcessing.ColorParameter
	{
		value = Color.white
	};
}
