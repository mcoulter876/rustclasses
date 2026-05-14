using System;
using UnityEngine;

// Token: 0x02001305 RID: 4869
public class IronSights : MonoBehaviour
{
	// Token: 0x040069AA RID: 27050
	[Header("View Setup")]
	public global::IronsightAimPoint aimPoint;

	// Token: 0x040069AB RID: 27051
	public float fieldOfViewOffset = -20f;

	// Token: 0x040069AC RID: 27052
	public float zoomFactor = 1f;

	// Token: 0x040069AD RID: 27053
	[Header("Animation")]
	public float introSpeed = 1f;

	// Token: 0x040069AE RID: 27054
	public AnimationCurve introCurve = new AnimationCurve();

	// Token: 0x040069AF RID: 27055
	public float outroSpeed = 1f;

	// Token: 0x040069B0 RID: 27056
	public AnimationCurve outroCurve = new AnimationCurve();

	// Token: 0x040069B1 RID: 27057
	[Tooltip("Force the ironsight rotation every frame, don't lerp to the rotation. Can be useful if the ADS is animated and this component is conflicting")]
	public bool disableLerps;

	// Token: 0x040069B2 RID: 27058
	[Header("Sounds")]
	public global::SoundDefinition upSound;

	// Token: 0x040069B3 RID: 27059
	public global::SoundDefinition downSound;

	// Token: 0x040069B4 RID: 27060
	[Header("Info")]
	public global::IronSightOverride ironsightsOverride;

	// Token: 0x040069B5 RID: 27061
	public bool processUltrawideOffset;
}
