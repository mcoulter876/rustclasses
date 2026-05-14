using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000621 RID: 1569
public class FlashbangOverlay : MonoBehaviour, IClientComponent
{
	// Token: 0x04002CEC RID: 11500
	public static global::FlashbangOverlay Instance;

	// Token: 0x04002CED RID: 11501
	public UnityEngine.Rendering.PostProcessing.PostProcessVolume postProcessVolume;

	// Token: 0x04002CEE RID: 11502
	public AnimationCurve burnIntensityCurve;

	// Token: 0x04002CEF RID: 11503
	public AnimationCurve whiteoutIntensityCurve;

	// Token: 0x04002CF0 RID: 11504
	public global::SoundDefinition deafLoopDef;
}
