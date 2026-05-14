using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000626 RID: 1574
public class NightLightOverlay : MonoBehaviour
{
	// Token: 0x04002CFA RID: 11514
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume postProcessVolume;

	// Token: 0x04002CFB RID: 11515
	public float VisionCareExtraDistance = 20f;

	// Token: 0x04002CFC RID: 11516
	public float VisionCareExtraBrightness = 0.01f;
}
