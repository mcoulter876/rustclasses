using System;
using ConVar;
using UnityEngine;

// Token: 0x0200071C RID: 1820
public class PhysicsEffects : MonoBehaviour
{
	// Token: 0x0600437B RID: 17275 RVA: 0x001955D0 File Offset: 0x001937D0
	public void OnEnable()
	{
		this.enabledAt = UnityEngine.Time.time;
	}

	// Token: 0x0600437C RID: 17276 RVA: 0x001955E0 File Offset: 0x001937E0
	public void OnCollisionEnter(Collision collision)
	{
		if (!ConVar.Physics.sendeffects)
		{
			return;
		}
		if (UnityEngine.Time.time < this.enabledAt + this.enableDelay)
		{
			return;
		}
		if (UnityEngine.Time.time < this.lastEffectPlayed + this.minTimeBetweenEffects)
		{
			return;
		}
		if ((1 << collision.gameObject.layer & this.ignoreLayers) != 0)
		{
			return;
		}
		float num = collision.relativeVelocity.magnitude;
		num = num * 0.055f * this.hardnessScale;
		if (num <= this.ignoreImpactThreshold)
		{
			return;
		}
		if ((this.useCollisionPositionInsteadOfTransform ? Vector3.Distance(collision.contacts[0].point, this.lastCollisionPos) : Vector3.Distance(base.transform.position, this.lastCollisionPos)) < this.minDistBetweenEffects && this.lastEffectPlayed != 0f)
		{
			return;
		}
		Rigidbody rigidbody;
		if (this.minimumRigidbodyImpactWeight > 0f && collision.gameObject.TryGetComponent<Rigidbody>(out rigidbody) && rigidbody.mass < this.minimumRigidbodyImpactWeight)
		{
			return;
		}
		if (this.entity != null)
		{
			this.entity.SignalBroadcast(global::BaseEntity.Signal.PhysImpact, num.ToString(), null);
		}
		this.lastEffectPlayed = UnityEngine.Time.time;
		if (this.useCollisionPositionInsteadOfTransform)
		{
			this.lastCollisionPos = base.transform.InverseTransformPoint(collision.contacts[0].point);
			return;
		}
		this.lastCollisionPos = base.transform.position;
	}

	// Token: 0x040030DC RID: 12508
	public global::BaseEntity entity;

	// Token: 0x040030DD RID: 12509
	public global::SoundDefinition physImpactSoundDef;

	// Token: 0x040030DE RID: 12510
	public float minTimeBetweenEffects = 0.25f;

	// Token: 0x040030DF RID: 12511
	public float minDistBetweenEffects = 0.1f;

	// Token: 0x040030E0 RID: 12512
	public float hardnessScale = 1f;

	// Token: 0x040030E1 RID: 12513
	public float lowMedThreshold = 0.4f;

	// Token: 0x040030E2 RID: 12514
	public float medHardThreshold = 0.7f;

	// Token: 0x040030E3 RID: 12515
	public float enableDelay = 0.1f;

	// Token: 0x040030E4 RID: 12516
	public LayerMask ignoreLayers;

	// Token: 0x040030E5 RID: 12517
	public bool useCollisionPositionInsteadOfTransform;

	// Token: 0x040030E6 RID: 12518
	public float minimumRigidbodyImpactWeight;

	// Token: 0x040030E7 RID: 12519
	private float lastEffectPlayed;

	// Token: 0x040030E8 RID: 12520
	private float enabledAt = float.PositiveInfinity;

	// Token: 0x040030E9 RID: 12521
	private float ignoreImpactThreshold = 0.02f;

	// Token: 0x040030EA RID: 12522
	private Vector3 lastCollisionPos;
}
