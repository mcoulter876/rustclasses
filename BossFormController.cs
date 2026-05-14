using System;
using UnityEngine;

// Token: 0x020003BA RID: 954
public class BossFormController : global::ArcadeEntityController
{
	// Token: 0x0400212E RID: 8494
	public float animationSpeed = 0.5f;

	// Token: 0x0400212F RID: 8495
	public Sprite[] animationFrames;

	// Token: 0x04002130 RID: 8496
	public Vector2 roamDistance;

	// Token: 0x04002131 RID: 8497
	public Transform colliderParent;

	// Token: 0x04002132 RID: 8498
	public global::BossFormController.BossDamagePoint[] damagePoints;

	// Token: 0x04002133 RID: 8499
	public global::ArcadeEntityController flashController;

	// Token: 0x04002134 RID: 8500
	public float health = 50f;

	// Token: 0x020003BB RID: 955
	[Serializable]
	public class BossDamagePoint
	{
		// Token: 0x04002135 RID: 8501
		public BoxCollider hitBox;

		// Token: 0x04002136 RID: 8502
		public float health;

		// Token: 0x04002137 RID: 8503
		public global::ArcadeEntityController damagePrefab;

		// Token: 0x04002138 RID: 8504
		public global::ArcadeEntityController damageInstance;

		// Token: 0x04002139 RID: 8505
		public bool destroyed;
	}
}
