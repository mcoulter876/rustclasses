using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000332 RID: 818
public class NVGCamera : FacepunchBehaviour, global::IClothingChanged
{
	// Token: 0x04001E90 RID: 7824
	public static global::NVGCamera instance;

	// Token: 0x04001E91 RID: 7825
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume postProcessVolume;

	// Token: 0x04001E92 RID: 7826
	public GameObject lights;
}
