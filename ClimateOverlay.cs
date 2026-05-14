using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200061E RID: 1566
public class ClimateOverlay : MonoBehaviour
{
	// Token: 0x04002CE0 RID: 11488
	[Range(0f, 1f)]
	public float blendingSpeed = 1f;

	// Token: 0x04002CE1 RID: 11489
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume[] biomeVolumes;

	// Token: 0x04002CE2 RID: 11490
	public const int biomeCount = 6;

	// Token: 0x04002CE3 RID: 11491
	public const int volumeCount = 7;
}
