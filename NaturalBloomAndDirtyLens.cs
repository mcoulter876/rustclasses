using System;
using UnityEngine;

// Token: 0x02000BEE RID: 3054
[AddComponentMenu("Image Effects/Natural Bloom and Dirty Lens")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class NaturalBloomAndDirtyLens : MonoBehaviour
{
	// Token: 0x0400480B RID: 18443
	public Shader shader;

	// Token: 0x0400480C RID: 18444
	public Texture2D lensDirtTexture;

	// Token: 0x0400480D RID: 18445
	public float range = 10000f;

	// Token: 0x0400480E RID: 18446
	public float cutoff = 1f;

	// Token: 0x0400480F RID: 18447
	[Range(0f, 1f)]
	public float bloomIntensity = 0.05f;

	// Token: 0x04004810 RID: 18448
	[Range(0f, 1f)]
	public float lensDirtIntensity = 0.05f;

	// Token: 0x04004811 RID: 18449
	[Range(0f, 4f)]
	public float spread = 1f;

	// Token: 0x04004812 RID: 18450
	[Range(0f, 4f)]
	public int iterations = 1;

	// Token: 0x04004813 RID: 18451
	[Range(1f, 10f)]
	public int mips = 6;

	// Token: 0x04004814 RID: 18452
	public float[] mipWeights = new float[]
	{
		0.5f,
		0.6f,
		0.6f,
		0.45f,
		0.35f,
		0.23f
	};

	// Token: 0x04004815 RID: 18453
	public bool highPrecision;

	// Token: 0x04004816 RID: 18454
	public bool downscaleSource;

	// Token: 0x04004817 RID: 18455
	public bool debug;

	// Token: 0x04004818 RID: 18456
	public bool temporalFilter;

	// Token: 0x04004819 RID: 18457
	[Range(0.01f, 1f)]
	public float temporalFilterWeight = 0.75f;
}
