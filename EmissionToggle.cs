using System;
using UnityEngine;

// Token: 0x0200070E RID: 1806
public class EmissionToggle : MonoBehaviour, IClientComponent
{
	// Token: 0x0400309E RID: 12446
	private Color emissionColor;

	// Token: 0x0400309F RID: 12447
	public Renderer[] targetRenderers;

	// Token: 0x040030A0 RID: 12448
	public int materialIndex = -1;
}
