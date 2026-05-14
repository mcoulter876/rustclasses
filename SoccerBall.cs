using System;
using UnityEngine;

// Token: 0x020009CF RID: 2511
public class SoccerBall : global::BaseCombatEntity
{
	// Token: 0x060050E8 RID: 20712 RVA: 0x001D1674 File Offset: 0x001CF874
	protected void OnCollisionEnter(Collision collision)
	{
		if (base.isClient)
		{
			return;
		}
		if (collision.impulse.magnitude > 0f && collision.collider.attachedRigidbody != null && !collision.collider.attachedRigidbody.HasComponent<global::SoccerBall>())
		{
			Vector3 a = this.rigidBody.position - collision.collider.attachedRigidbody.position;
			float magnitude = collision.impulse.magnitude;
			this.rigidBody.AddForce(a * magnitude * this.additionalForceMultiplier + Vector3.up * magnitude * this.upForceMultiplier, ForceMode.Impulse);
		}
	}

	// Token: 0x060050E9 RID: 20713 RVA: 0x001D1730 File Offset: 0x001CF930
	public override void Hurt(global::HitInfo info)
	{
		if (base.isClient)
		{
			return;
		}
		float num = 0f;
		foreach (float num2 in info.damageTypes.types)
		{
			if ((int)num2 == 16 || (int)num2 == 22)
			{
				num += num2 * this.explosionForceMultiplier;
			}
			else
			{
				num += num2 * this.otherForceMultiplier;
			}
		}
		if (num > 3f)
		{
			if (info.attackNormal != Vector3.zero)
			{
				this.rigidBody.AddForce(info.attackNormal * num, ForceMode.Impulse);
			}
			else
			{
				this.rigidBody.AddExplosionForce(num * 5f, info.HitPositionWorld, 0.25f, 0.25f);
			}
		}
		base.Hurt(info);
	}

	// Token: 0x04003EE9 RID: 16105
	[Header("Soccer Ball")]
	[SerializeField]
	private Rigidbody rigidBody;

	// Token: 0x04003EEA RID: 16106
	[SerializeField]
	private float additionalForceMultiplier = 0.2f;

	// Token: 0x04003EEB RID: 16107
	[SerializeField]
	private float upForceMultiplier = 0.15f;

	// Token: 0x04003EEC RID: 16108
	[SerializeField]
	private global::DamageRenderer damageRenderer;

	// Token: 0x04003EED RID: 16109
	[SerializeField]
	private float explosionForceMultiplier = 40f;

	// Token: 0x04003EEE RID: 16110
	[SerializeField]
	private float otherForceMultiplier = 10f;
}
