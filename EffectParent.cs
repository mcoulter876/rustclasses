using System;
using UnityEngine;

// Token: 0x0200048A RID: 1162
public class EffectParent : global::EntityComponent<global::BaseEntity>, IClientComponent
{
	// Token: 0x0400255B RID: 9563
	public GameObject effect;

	// Token: 0x0400255C RID: 9564
	[Tooltip("If true the effect isn't our direct child and is in another hierarchy - USE WITH CAUTION")]
	public bool separatedEffect;

	// Token: 0x0400255D RID: 9565
	[Header("USING COLLIDERS? - COLLIDER SAFETY")]
	[Tooltip("If true the effect will be forced to the safe layer that doesn't interact with player colliders")]
	public bool forceSafePlayerCollisionLayer;
}
