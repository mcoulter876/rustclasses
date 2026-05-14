using System;
using UnityEngine;

// Token: 0x0200072F RID: 1839
public class EmissionOffsetStepped : MonoBehaviour, IClientComponent
{
	// Token: 0x04003138 RID: 12600
	public Material material;

	// Token: 0x04003139 RID: 12601
	public float offsetAmount = 0.1f;

	// Token: 0x0400313A RID: 12602
	public float minInterval = 0.5f;

	// Token: 0x0400313B RID: 12603
	public float maxInterval = 2f;
}
