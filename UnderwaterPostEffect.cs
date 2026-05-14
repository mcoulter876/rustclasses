using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000D32 RID: 3378
[UnityEngine.Rendering.PostProcessing.PostProcess(typeof(global::UnderWaterEffectRenderer), UnityEngine.Rendering.PostProcessing.PostProcessEvent.AfterStack, "Custom/UnderWaterEffect", false)]
[Serializable]
public class UnderwaterPostEffect : UnityEngine.Rendering.PostProcessing.PostProcessEffectSettings
{
	// Token: 0x04004DFD RID: 19965
	[Header("Wiggle")]
	public UnityEngine.Rendering.PostProcessing.BoolParameter wiggle = new UnityEngine.Rendering.PostProcessing.BoolParameter();

	// Token: 0x04004DFE RID: 19966
	public UnityEngine.Rendering.PostProcessing.FloatParameter speed = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 1f
	};

	// Token: 0x04004DFF RID: 19967
	public UnityEngine.Rendering.PostProcessing.FloatParameter scale = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 12f
	};

	// Token: 0x04004E00 RID: 19968
	[Header("Water Line")]
	public UnityEngine.Rendering.PostProcessing.ColorParameter waterLineColor = new UnityEngine.Rendering.PostProcessing.ColorParameter();

	// Token: 0x04004E01 RID: 19969
	[Range(1f, 4f)]
	public global::FixedIntParameter waterLineBlurIterations = new global::FixedIntParameter
	{
		value = 1
	};

	// Token: 0x04004E02 RID: 19970
	[Range(0f, 10f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter waterLineBlurSize = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004E03 RID: 19971
	[Header("Blur")]
	[Range(0f, 2f)]
	public global::FixedIntParameter downsample = new global::FixedIntParameter
	{
		value = 0
	};

	// Token: 0x04004E04 RID: 19972
	[Range(1f, 4f)]
	public global::FixedIntParameter blurIterations = new global::FixedIntParameter
	{
		value = 1
	};

	// Token: 0x04004E05 RID: 19973
	[Range(0f, 10f)]
	public UnityEngine.Rendering.PostProcessing.FloatParameter blurSize = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};

	// Token: 0x04004E06 RID: 19974
	public UnityEngine.Rendering.PostProcessing.FloatParameter fadeToBlurDistance = new UnityEngine.Rendering.PostProcessing.FloatParameter
	{
		value = 0f
	};
}
