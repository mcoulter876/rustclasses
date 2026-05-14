using System;
using UnityEngine;

// Token: 0x020003B6 RID: 950
public class ArcadeEntity : global::BaseMonoBehaviour
{
	// Token: 0x04002109 RID: 8457
	public uint id;

	// Token: 0x0400210A RID: 8458
	public uint spriteID;

	// Token: 0x0400210B RID: 8459
	public uint soundID;

	// Token: 0x0400210C RID: 8460
	public bool visible;

	// Token: 0x0400210D RID: 8461
	public Vector3 heading = new Vector3(0f, 1f, 0f);

	// Token: 0x0400210E RID: 8462
	public bool isEnabled;

	// Token: 0x0400210F RID: 8463
	public bool dirty;

	// Token: 0x04002110 RID: 8464
	public float alpha = 1f;

	// Token: 0x04002111 RID: 8465
	public BoxCollider boxCollider;

	// Token: 0x04002112 RID: 8466
	public bool host;

	// Token: 0x04002113 RID: 8467
	public bool localAuthorativeOverride;

	// Token: 0x04002114 RID: 8468
	public global::ArcadeEntity arcadeEntityParent;

	// Token: 0x04002115 RID: 8469
	public uint prefabID;

	// Token: 0x04002116 RID: 8470
	[Header("Health")]
	public bool takesDamage;

	// Token: 0x04002117 RID: 8471
	public float health = 1f;

	// Token: 0x04002118 RID: 8472
	public float maxHealth = 1f;

	// Token: 0x04002119 RID: 8473
	[NonSerialized]
	public bool mapLoadedEntiy;
}
