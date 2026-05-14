using System;
using UnityEngine;

// Token: 0x0200070D RID: 1805
public class EmissionScaledByLight : MonoBehaviour, IClientComponent
{
	// Token: 0x04003099 RID: 12441
	private Color emissionColor;

	// Token: 0x0400309A RID: 12442
	public Renderer[] targetRenderers;

	// Token: 0x0400309B RID: 12443
	public int materialIndex = -1;

	// Token: 0x0400309C RID: 12444
	public Light lightToFollow;

	// Token: 0x0400309D RID: 12445
	public float maxEmissionValue = 3f;
}
