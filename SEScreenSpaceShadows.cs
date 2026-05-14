using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02001383 RID: 4995
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Sonic Ether/SE Screen-Space Shadows")]
[RequireComponent(typeof(Camera))]
public class SEScreenSpaceShadows : SingletonComponent<global::SEScreenSpaceShadows>, IClientComponent
{
	// Token: 0x04006C57 RID: 27735
	private CommandBuffer blendShadowsCommandBuffer;

	// Token: 0x04006C58 RID: 27736
	private CommandBuffer renderShadowsCommandBuffer;

	// Token: 0x04006C59 RID: 27737
	private Camera attachedCamera;

	// Token: 0x04006C5A RID: 27738
	public Light sun;

	// Token: 0x04006C5B RID: 27739
	[Range(0f, 1f)]
	public float blendStrength = 1f;

	// Token: 0x04006C5C RID: 27740
	[Range(0f, 1f)]
	public float accumulation = 0.9f;

	// Token: 0x04006C5D RID: 27741
	[Range(0.1f, 5f)]
	public float lengthFade = 0.7f;

	// Token: 0x04006C5E RID: 27742
	[Range(0.01f, 5f)]
	public float range = 0.7f;

	// Token: 0x04006C5F RID: 27743
	[Range(0f, 1f)]
	public float zThickness = 0.1f;

	// Token: 0x04006C60 RID: 27744
	[Range(2f, 92f)]
	public int samples = 32;

	// Token: 0x04006C61 RID: 27745
	[Range(0.5f, 4f)]
	public float nearSampleQuality = 1.5f;

	// Token: 0x04006C62 RID: 27746
	[Range(0f, 1f)]
	public float traceBias = 0.03f;

	// Token: 0x04006C63 RID: 27747
	public bool stochasticSampling = true;

	// Token: 0x04006C64 RID: 27748
	public bool leverageTemporalAA;

	// Token: 0x04006C65 RID: 27749
	public bool bilateralBlur = true;

	// Token: 0x04006C66 RID: 27750
	[Range(1f, 2f)]
	public int blurPasses = 1;

	// Token: 0x04006C67 RID: 27751
	[Range(0.01f, 0.5f)]
	public float blurDepthTolerance = 0.1f;
}
