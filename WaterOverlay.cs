using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200062C RID: 1580
public class WaterOverlay : MonoBehaviour, IClientComponent
{
	// Token: 0x04002D05 RID: 11525
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume postProcessVolume;

	// Token: 0x04002D06 RID: 11526
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume blurPostProcessVolume;

	// Token: 0x04002D07 RID: 11527
	public global::WaterOverlay.EffectParams defaultParams = global::WaterOverlay.EffectParams.Default;

	// Token: 0x04002D08 RID: 11528
	public global::WaterOverlay.EffectParams adminParams = global::WaterOverlay.EffectParams.DefaultAdmin;

	// Token: 0x04002D09 RID: 11529
	public global::WaterOverlay.EffectParams gogglesParams = global::WaterOverlay.EffectParams.DefaultGoggles;

	// Token: 0x04002D0A RID: 11530
	public global::WaterOverlay.EffectParams submarineParams = global::WaterOverlay.EffectParams.DefaultSubmarine;

	// Token: 0x04002D0B RID: 11531
	public global::WaterOverlay.EffectParams underwaterLabParams = global::WaterOverlay.EffectParams.DefaultUnderwaterLab;

	// Token: 0x04002D0C RID: 11532
	public global::WaterOverlay.EffectParams cinematicParams = global::WaterOverlay.EffectParams.DefaultCinematic;

	// Token: 0x04002D0D RID: 11533
	public global::WaterOverlay.EffectParams tropicalShoreParams = global::WaterOverlay.EffectParams.DefaultTropicalShore;

	// Token: 0x04002D0E RID: 11534
	public Material[] UnderwaterFogMaterials;

	// Token: 0x04002D0F RID: 11535
	public float tropicalShoreEffectRange = 40f;

	// Token: 0x0200062D RID: 1581
	[Serializable]
	public struct EffectParams
	{
		// Token: 0x04002D10 RID: 11536
		public float scatterCoefficient;

		// Token: 0x04002D11 RID: 11537
		public float scatterStrength;

		// Token: 0x04002D12 RID: 11538
		public bool blur;

		// Token: 0x04002D13 RID: 11539
		public float blurDistance;

		// Token: 0x04002D14 RID: 11540
		public float blurSize;

		// Token: 0x04002D15 RID: 11541
		public bool wiggle;

		// Token: 0x04002D16 RID: 11542
		public float wiggleSpeed;

		// Token: 0x04002D17 RID: 11543
		public bool chromaticAberration;

		// Token: 0x04002D18 RID: 11544
		public bool godRays;

		// Token: 0x04002D19 RID: 11545
		public static global::WaterOverlay.EffectParams Default = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 1f,
			scatterStrength = 1f,
			blur = true,
			blurDistance = 6.5f,
			blurSize = 4f,
			wiggle = true,
			wiggleSpeed = 0.7f,
			chromaticAberration = false,
			godRays = false
		};

		// Token: 0x04002D1A RID: 11546
		public static global::WaterOverlay.EffectParams DefaultAdmin = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 0.025f,
			scatterStrength = 1f,
			blur = false,
			blurDistance = 10f,
			blurSize = 2f,
			wiggle = false,
			wiggleSpeed = 0f,
			chromaticAberration = true,
			godRays = false
		};

		// Token: 0x04002D1B RID: 11547
		public static global::WaterOverlay.EffectParams DefaultGoggles = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 0.05f,
			scatterStrength = 1f,
			blur = true,
			blurDistance = 10f,
			blurSize = 2f,
			wiggle = true,
			wiggleSpeed = 2f,
			chromaticAberration = true,
			godRays = true
		};

		// Token: 0x04002D1C RID: 11548
		public static global::WaterOverlay.EffectParams DefaultSubmarine = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 0.025f,
			scatterStrength = 1f,
			blur = false,
			blurDistance = 10f,
			blurSize = 2f,
			wiggle = false,
			wiggleSpeed = 0f,
			chromaticAberration = false,
			godRays = false
		};

		// Token: 0x04002D1D RID: 11549
		public static global::WaterOverlay.EffectParams DefaultUnderwaterLab = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 0.005f,
			scatterStrength = 1f,
			blur = false,
			blurDistance = 10f,
			blurSize = 2f,
			wiggle = false,
			wiggleSpeed = 0f,
			chromaticAberration = true,
			godRays = false
		};

		// Token: 0x04002D1E RID: 11550
		public static global::WaterOverlay.EffectParams DefaultCinematic = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 0.025f,
			scatterStrength = 1f,
			blur = false,
			blurDistance = 10f,
			blurSize = 2f,
			wiggle = false,
			wiggleSpeed = 0f,
			chromaticAberration = true,
			godRays = false
		};

		// Token: 0x04002D1F RID: 11551
		public static global::WaterOverlay.EffectParams DefaultTropicalShore = new global::WaterOverlay.EffectParams
		{
			scatterCoefficient = 1f,
			scatterStrength = 1f,
			blur = true,
			blurDistance = 6.5f,
			blurSize = 1f,
			wiggle = true,
			wiggleSpeed = 0.7f,
			chromaticAberration = false,
			godRays = false
		};
	}
}
