using System;
using UnityEngine;

// Token: 0x020003BD RID: 957
public class ChippyBoss : global::SpriteArcadeEntity
{
	// Token: 0x0400214C RID: 8524
	public Vector2 roamDistance;

	// Token: 0x0400214D RID: 8525
	public float animationSpeed = 0.5f;

	// Token: 0x0400214E RID: 8526
	public Sprite[] animationFrames;

	// Token: 0x0400214F RID: 8527
	public global::ArcadeEntity bulletTest;

	// Token: 0x04002150 RID: 8528
	public SpriteRenderer flashRenderer;

	// Token: 0x04002151 RID: 8529
	public global::ChippyBoss.BossDamagePoint[] damagePoints;

	// Token: 0x020003BE RID: 958
	[Serializable]
	public class BossDamagePoint
	{
		// Token: 0x04002152 RID: 8530
		public BoxCollider hitBox;

		// Token: 0x04002153 RID: 8531
		public float health;

		// Token: 0x04002154 RID: 8532
		public global::ArcadeEntityController damagePrefab;

		// Token: 0x04002155 RID: 8533
		public global::ArcadeEntityController damageInstance;

		// Token: 0x04002156 RID: 8534
		public bool destroyed;
	}
}
