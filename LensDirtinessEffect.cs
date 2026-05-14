using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D1F RID: 3359
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::LensDirtinessRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/LensDirtiness", true)]
[Serializable]
public class LensDirtinessEffect : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DB7 RID: 19895
	public UnityEngine.Rendering.PostProcessing.TextureParameter dirtinessTexture = new UnityEngine.Rendering.PostProcessing.TextureParameter();

	// Token: 0x04004DB8 RID: 19896
	public UnityEngine.Rendering.PostProcessing.BoolParameter sceneTintsBloom = new UnityEngine.Rendering.PostProcessing.BoolParameter
	{
		value = false
	};

	// Token: 0x04004DB9 RID: 19897
	public UnityEngine.Rendering.PostProcessing.FloatParameter gain = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DBA RID: 19898
	public UnityEngine.Rendering.PostProcessing.FloatParameter threshold = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DBB RID: 19899
	public UnityEngine.Rendering.PostProcessing.FloatParameter bloomSize = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 5f
	};

	// Token: 0x04004DBC RID: 19900
	public UnityEngine.Rendering.PostProcessing.FloatParameter dirtiness = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DBD RID: 19901
	public UnityEngine.Rendering.PostProcessing.ColorParameter bloomColor = new UnityEngine.Rendering.PostProcessing.ColorParameter
	{
		value = Color.white
	};
}
