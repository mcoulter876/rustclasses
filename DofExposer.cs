using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020006BE RID: 1726
[ExecuteInEditMode]
public class DofExposer : ListComponent<global::DofExposer>
{
	// Token: 0x04002F82 RID: 12162
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume PostVolume;

	// Token: 0x04002F83 RID: 12163
	public bool DofEnabled;

	// Token: 0x04002F84 RID: 12164
	public float FocalLength = 15.24f;

	// Token: 0x04002F85 RID: 12165
	public float Blur = 2f;

	// Token: 0x04002F86 RID: 12166
	public float FocalAperture = 13.16f;

	// Token: 0x04002F87 RID: 12167
	public float AnamorphicSqueeze;

	// Token: 0x04002F88 RID: 12168
	public float AnamorphicBarrel;

	// Token: 0x04002F89 RID: 12169
	public bool debug;
}
