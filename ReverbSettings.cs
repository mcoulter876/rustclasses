using System;
using UnityEngine;

// Token: 0x0200058A RID: 1418
[CreateAssetMenu(menuName = "Rust/Reverb Settings")]
public class ReverbSettings : ScriptableObject
{
	// Token: 0x04002A26 RID: 10790
	[Range(-10000f, 0f)]
	public int room;

	// Token: 0x04002A27 RID: 10791
	[Range(-10000f, 0f)]
	public int roomHF;

	// Token: 0x04002A28 RID: 10792
	[Range(-10000f, 0f)]
	public int roomLF;

	// Token: 0x04002A29 RID: 10793
	[Range(0.1f, 20f)]
	public float decayTime;

	// Token: 0x04002A2A RID: 10794
	[Range(0.1f, 2f)]
	public float decayHFRatio;

	// Token: 0x04002A2B RID: 10795
	[Range(-10000f, 1000f)]
	public int reflections;

	// Token: 0x04002A2C RID: 10796
	[Range(0f, 0.3f)]
	public float reflectionsDelay;

	// Token: 0x04002A2D RID: 10797
	[Range(-10000f, 2000f)]
	public int reverb;

	// Token: 0x04002A2E RID: 10798
	[Range(0f, 0.1f)]
	public float reverbDelay;

	// Token: 0x04002A2F RID: 10799
	[Range(1000f, 20000f)]
	public float HFReference;

	// Token: 0x04002A30 RID: 10800
	[Range(20f, 1000f)]
	public float LFReference;

	// Token: 0x04002A31 RID: 10801
	[Range(0f, 100f)]
	public float diffusion;

	// Token: 0x04002A32 RID: 10802
	[Range(0f, 100f)]
	public float density;
}
