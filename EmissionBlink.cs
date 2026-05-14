using System;
using UnityEngine;

// Token: 0x0200070C RID: 1804
public class EmissionBlink : FacepunchBehaviour, IClientComponent, global::INotifyLOD
{
	// Token: 0x0400308F RID: 12431
	public global::EmissionToggle emissionToggle;

	// Token: 0x04003090 RID: 12432
	public float blinkDuration = 1f;

	// Token: 0x04003091 RID: 12433
	public float blinkInterval = 3f;

	// Token: 0x04003092 RID: 12434
	public Light light;

	// Token: 0x04003093 RID: 12435
	public float onIntensity = 3f;

	// Token: 0x04003094 RID: 12436
	public float offIntensity = 1f;

	// Token: 0x04003095 RID: 12437
	[Header("Optional Secondary Light")]
	public bool useSecondaryLight;

	// Token: 0x04003096 RID: 12438
	public Light secondaryLight;

	// Token: 0x04003097 RID: 12439
	public float secondaryOnIntensity = 2f;

	// Token: 0x04003098 RID: 12440
	public float secondaryOffIntensity = 0.5f;
}
