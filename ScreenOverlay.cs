using System;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D2E RID: 3374
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::ScreenOverlayRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/ScreenOverlay", true)]
[Serializable]
public class ScreenOverlay : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DF0 RID: 19952
	public global::OverlayBlendModeParameter blendMode = new global::OverlayBlendModeParameter
	{
		value = global::OverlayBlendMode.Multiply
	};

	// Token: 0x04004DF1 RID: 19953
	public UnityEngine.Rendering.PostProcessing.FloatParameter intensity = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004DF2 RID: 19954
	public UnityEngine.Rendering.PostProcessing.TextureParameter texture = new UnityEngine.Rendering.PostProcessing.TextureParameter
	{
		value = null
	};

	// Token: 0x04004DF3 RID: 19955
	public UnityEngine.Rendering.PostProcessing.TextureParameter normals = new UnityEngine.Rendering.PostProcessing.TextureParameter
	{
		value = null
	};

	// Token: 0x04004DF4 RID: 19956
	public UnityEngine.Rendering.PostProcessing.BoolParameter respectUseLightingConvar = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = false
	};
}
