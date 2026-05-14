using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D11 RID: 3345
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::DoubleVisionRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/DoubleVision", true)]
[Serializable]
public class DoubleVision : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004D8A RID: 19850
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.Vector2Parameter displace = new UnityEngine.Rendering.PostProcessing.Vector2Parameter
	{
		value = Vector2.zero
	};

	// Token: 0x04004D8B RID: 19851
	[Range(0f, 1f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter amount = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
