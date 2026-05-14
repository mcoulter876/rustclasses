using System;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D1B RID: 3355
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::GodRaysRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.BeforeStack, "Custom/GodRays", true)]
[Serializable]
public class GodRays : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DA3 RID: 19875
	public UnityEngine.Rendering.PostProcessing.BoolParameter UseDepth = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = true
	};

	// Token: 0x04004DA4 RID: 19876
	public global::BlendModeTypeParameter BlendMode = new global::BlendModeTypeParameter
	{
		value = global::BlendModeType.Screen
	};

	// Token: 0x04004DA5 RID: 19877
	public UnityEngine.Rendering.PostProcessing.FloatParameter Intensity = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DA6 RID: 19878
	public global::ResolutionTypeParameter Resolution = new global::ResolutionTypeParameter
	{
		value = global::ResolutionType.High
	};

	// Token: 0x04004DA7 RID: 19879
	public UnityEngine.Rendering.PostProcessing.IntParameter BlurIterations = new UnityEngine.Rendering.PostProcessing.IntParameter
	{
		value = 2
	};

	// Token: 0x04004DA8 RID: 19880
	public UnityEngine.Rendering.PostProcessing.FloatParameter BlurRadius = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 2f
	};

	// Token: 0x04004DA9 RID: 19881
	public UnityEngine.Rendering.PostProcessing.FloatParameter MaxRadius = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0.5f
	};
}
