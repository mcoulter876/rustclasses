using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001545 RID: 5445
	[PostProcess(typeof(GrainRenderer), "Unity/Grain", true)]
	[Serializable]
	public sealed class Grain : PostProcessEffectSettings
	{
		// Token: 0x06007A25 RID: 31269 RVA: 0x002B1858 File Offset: 0x002AFA58
		public override bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			return this.enabled.value && this.intensity.value > 0f;
		}

		// Token: 0x04007461 RID: 29793
		[Tooltip("Enable the use of colored grain.")]
		public BoolParameter colored = new BoolParameter
		{
			value = true
		};

		// Token: 0x04007462 RID: 29794
		[Range(0f, 1f)]
		[Tooltip("Grain strength. Higher values mean more visible grain.")]
		public FloatParameter intensity = new FloatParameter
		{
			value = 0f
		};

		// Token: 0x04007463 RID: 29795
		[Range(0.3f, 3f)]
		[Tooltip("Grain particle size.")]
		public FloatParameter size = new FloatParameter
		{
			value = 1f
		};

		// Token: 0x04007464 RID: 29796
		[Tooltip("Controls the noise response curve based on scene luminance. Lower values mean less noise in dark areas.")]
		[Range(0f, 1f)]
		[DisplayName("Luminance Contribution")]
		public FloatParameter lumContrib = new FloatParameter
		{
			value = 0.8f
		};
	}
}
