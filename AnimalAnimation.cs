using System;
using UnityEngine;

// Token: 0x02000608 RID: 1544
public class AnimalAnimation : MonoBehaviour, IClientComponent
{
	// Token: 0x04002C8C RID: 11404
	public global::BaseEntity Entity;

	// Token: 0x04002C8D RID: 11405
	public global::BaseNpc Target;

	// Token: 0x04002C8E RID: 11406
	public Animator Animator;

	// Token: 0x04002C8F RID: 11407
	public global::MaterialEffect FootstepEffects;

	// Token: 0x04002C90 RID: 11408
	public Transform[] Feet;

	// Token: 0x04002C91 RID: 11409
	[Tooltip("Ensure there is a float param called idleOffset if this is enabled")]
	public bool hasIdleOffset;

	// Token: 0x04002C92 RID: 11410
	[Tooltip("Check animation clip weights when playing sounds so we don't play sounds for clips that are blended out")]
	public bool enforceClipWeights;

	// Token: 0x04002C93 RID: 11411
	[ReadOnly]
	public string BaseFolder;

	// Token: 0x04002C94 RID: 11412
	public string OverrideBaseFolder;

	// Token: 0x04002C95 RID: 11413
	public float RequiredCameraDistanceForSfx;
}
