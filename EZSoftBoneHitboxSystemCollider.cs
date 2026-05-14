using System;
using EZhex1991.EZSoftBone;
using UnityEngine;

// Token: 0x020006A7 RID: 1703
[RequireComponent(typeof(global::HitboxSystem))]
public class EZSoftBoneHitboxSystemCollider : EZSoftBoneColliderBase, IClientComponent
{
	// Token: 0x060041D2 RID: 16850 RVA: 0x0018D21C File Offset: 0x0018B41C
	public override void Collide(ref Vector3 position, float spacing)
	{
	}

	// Token: 0x04002F08 RID: 12040
	public float radius = 2f;
}
