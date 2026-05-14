using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000620 RID: 1568
public class ExplosionsOverlay : MonoBehaviour, IClientComponent
{
	// Token: 0x04002CE7 RID: 11495
	public static global::ExplosionsOverlay Instance;

	// Token: 0x04002CE8 RID: 11496
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume postProcessVolume;

	// Token: 0x04002CE9 RID: 11497
	public AnimationCurve radialBlurStartCurve;

	// Token: 0x04002CEA RID: 11498
	public AnimationCurve radialBlurAmountCurve;

	// Token: 0x04002CEB RID: 11499
	public AnimationCurve lensDirtinessCurve;
}
