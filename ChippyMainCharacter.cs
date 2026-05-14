using System;
using UnityEngine;

// Token: 0x020003C0 RID: 960
public class ChippyMainCharacter : global::SpriteArcadeEntity
{
	// Token: 0x0400215C RID: 8540
	public float speed;

	// Token: 0x0400215D RID: 8541
	public float maxSpeed = 0.25f;

	// Token: 0x0400215E RID: 8542
	public global::ChippyBulletEntity bulletPrefab;

	// Token: 0x0400215F RID: 8543
	public float fireRate = 0.1f;

	// Token: 0x04002160 RID: 8544
	public Vector3 aimDir = Vector3.up;
}
