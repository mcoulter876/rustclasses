using System;
using UnityEngine;

// Token: 0x02000323 RID: 803
public class ZiplineAudio : MonoBehaviour
{
	// Token: 0x04001E3C RID: 7740
	public global::ZiplineMountable zipline;

	// Token: 0x04001E3D RID: 7741
	public global::SoundDefinition movementLoopDef;

	// Token: 0x04001E3E RID: 7742
	public global::SoundDefinition frictionLoopDef;

	// Token: 0x04001E3F RID: 7743
	public global::SoundDefinition sparksLoopDef;

	// Token: 0x04001E40 RID: 7744
	public AnimationCurve movementGainCurve;

	// Token: 0x04001E41 RID: 7745
	public AnimationCurve movementPitchCurve;

	// Token: 0x04001E42 RID: 7746
	public AnimationCurve frictionGainCurve;

	// Token: 0x04001E43 RID: 7747
	public AnimationCurve sparksGainCurve;
}
