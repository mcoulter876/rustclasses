using System;
using UnityEngine;

// Token: 0x02000574 RID: 1396
public class FlybySound : MonoBehaviour, IClientComponent
{
	// Token: 0x0400298E RID: 10638
	public global::SoundDefinition flybySound;

	// Token: 0x0400298F RID: 10639
	public float flybySoundDistance = 7f;

	// Token: 0x04002990 RID: 10640
	public global::SoundDefinition closeFlybySound;

	// Token: 0x04002991 RID: 10641
	public float closeFlybyDistance = 3f;
}
