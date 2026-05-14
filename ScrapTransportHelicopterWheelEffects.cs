using System;
using UnityEngine;

// Token: 0x0200098B RID: 2443
public class ScrapTransportHelicopterWheelEffects : MonoBehaviour, IServerComponent
{
	// Token: 0x06004FB8 RID: 20408 RVA: 0x001CE2C4 File Offset: 0x001CC4C4
	public void Update()
	{
		bool isGrounded = this.wheelCollider.isGrounded;
		if (isGrounded && !this.wasGrounded)
		{
			this.DoImpactEffect();
		}
		this.wasGrounded = isGrounded;
	}

	// Token: 0x06004FB9 RID: 20409 RVA: 0x001CE2F8 File Offset: 0x001CC4F8
	private void DoImpactEffect()
	{
		if (!this.impactEffect.isValid)
		{
			return;
		}
		if (Time.time < this.lastEffectPlayed + this.minTimeBetweenEffects)
		{
			return;
		}
		if (Vector3.Distance(base.transform.position, this.lastCollisionPos) < this.minDistBetweenEffects && this.lastEffectPlayed != 0f)
		{
			return;
		}
		global::Effect.server.Run(this.impactEffect.resourcePath, base.transform.position, base.transform.up, null, false, null, 0, global::Effect.Type.Generic);
		this.lastEffectPlayed = Time.time;
		this.lastCollisionPos = base.transform.position;
	}

	// Token: 0x04003D84 RID: 15748
	public WheelCollider wheelCollider;

	// Token: 0x04003D85 RID: 15749
	public global::GameObjectRef impactEffect;

	// Token: 0x04003D86 RID: 15750
	public float minTimeBetweenEffects = 0.25f;

	// Token: 0x04003D87 RID: 15751
	public float minDistBetweenEffects = 0.1f;

	// Token: 0x04003D88 RID: 15752
	private bool wasGrounded;

	// Token: 0x04003D89 RID: 15753
	private float lastEffectPlayed;

	// Token: 0x04003D8A RID: 15754
	private Vector3 lastCollisionPos;
}
