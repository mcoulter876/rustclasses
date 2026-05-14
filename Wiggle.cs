using System;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D34 RID: 3380
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::WiggleRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/Wiggle", true)]
[Serializable]
public class Wiggle : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004E07 RID: 19975
	public UnityEngine.Rendering.PostProcessing.FloatParameter speed = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004E08 RID: 19976
	public UnityEngine.Rendering.PostProcessing.FloatParameter scale = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 12f
	};
}
