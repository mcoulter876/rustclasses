using System;
using UnityEngine;

// Token: 0x0200071B RID: 1819
public class ParticleEmitFromParentObject : MonoBehaviour
{
	// Token: 0x040030D7 RID: 12503
	public string bonename;

	// Token: 0x040030D8 RID: 12504
	private Bounds bounds;

	// Token: 0x040030D9 RID: 12505
	private Transform bone;

	// Token: 0x040030DA RID: 12506
	private global::BaseEntity entity;

	// Token: 0x040030DB RID: 12507
	private float lastBoundsUpdate;
}
