using System;
using UnityEngine;

// Token: 0x02000597 RID: 1431
public class SoundFollowCollider : MonoBehaviour, IClientComponent
{
	// Token: 0x04002A96 RID: 10902
	public global::SoundDefinition soundDefinition;

	// Token: 0x04002A97 RID: 10903
	public global::Sound sound;

	// Token: 0x04002A98 RID: 10904
	public Bounds soundFollowBounds;

	// Token: 0x04002A99 RID: 10905
	public bool startImmediately;
}
