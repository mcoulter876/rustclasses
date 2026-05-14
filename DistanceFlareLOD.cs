using System;

// Token: 0x0200124F RID: 4687
public class DistanceFlareLOD : FacepunchBehaviour, global::ILOD, IClientComponent
{
	// Token: 0x040067BC RID: 26556
	public bool isDynamic;

	// Token: 0x040067BD RID: 26557
	public float minEnabledDistance = 100f;

	// Token: 0x040067BE RID: 26558
	public float maxEnabledDistance = 600f;

	// Token: 0x040067BF RID: 26559
	public bool toggleFade;

	// Token: 0x040067C0 RID: 26560
	public float toggleFadeDuration = 0.5f;
}
