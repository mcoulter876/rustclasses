using System;
using UnityEngine;

// Token: 0x02000376 RID: 886
public class FlasherLight : global::IOEntity
{
	// Token: 0x06003518 RID: 13592 RVA: 0x00151E90 File Offset: 0x00150090
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x04001F9C RID: 8092
	public global::EmissionToggle toggler;

	// Token: 0x04001F9D RID: 8093
	public Light myLight;

	// Token: 0x04001F9E RID: 8094
	public float flashSpacing = 0.2f;

	// Token: 0x04001F9F RID: 8095
	public float flashBurstSpacing = 0.5f;

	// Token: 0x04001FA0 RID: 8096
	public float flashOnTime = 0.1f;

	// Token: 0x04001FA1 RID: 8097
	public int numFlashesPerBurst = 5;

	// Token: 0x04001FA2 RID: 8098
	public float maximumLightRenderDistance = 25f;
}
