using System;
using Rust;
using UnityEngine;

// Token: 0x020009C1 RID: 2497
[RequireComponent(typeof(Collider))]
public class TakeCollisionDamage : FacepunchBehaviour
{
	// Token: 0x17000626 RID: 1574
	// (get) Token: 0x060050C0 RID: 20672 RVA: 0x001D10A0 File Offset: 0x001CF2A0
	private bool IsServer
	{
		get
		{
			return this.entity.isServer;
		}
	}

	// Token: 0x17000627 RID: 1575
	// (get) Token: 0x060050C1 RID: 20673 RVA: 0x001D10B0 File Offset: 0x001CF2B0
	private bool IsClient
	{
		get
		{
			return this.entity.isClient;
		}
	}

	// Token: 0x060050C2 RID: 20674 RVA: 0x001D10C0 File Offset: 0x001CF2C0
	protected void OnCollisionEnter(Collision collision)
	{
		if (this.IsClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		Rigidbody rigidbody = collision.rigidbody;
		float num = (rigidbody == null) ? 100f : rigidbody.mass;
		float value = collision.relativeVelocity.magnitude * (this.entity.RealisticMass + num) / Time.fixedDeltaTime;
		float num2 = Mathf.InverseLerp(this.forceForAnyDamage, this.forceForMaxDamage, value);
		if (num2 > 0f)
		{
			this.pendingDamage = Mathf.Max(this.pendingDamage, Mathf.Lerp(this.minDamage, this.maxDamage, num2));
			if (this.pendingDamage > this.entity.Health())
			{
				global::TakeCollisionDamage.ICanRestoreVelocity canRestoreVelocity = collision.gameObject.ToBaseEntity(false) as global::TakeCollisionDamage.ICanRestoreVelocity;
				if (canRestoreVelocity != null)
				{
					canRestoreVelocity.RestoreVelocity(collision.relativeVelocity * this.velocityRestorePercent);
				}
			}
			base.Invoke(new Action(this.DoDamage), 0f);
		}
	}

	// Token: 0x060050C3 RID: 20675 RVA: 0x001D11D0 File Offset: 0x001CF3D0
	protected void OnDestroy()
	{
		base.CancelInvoke(new Action(this.DoDamage));
	}

	// Token: 0x060050C4 RID: 20676 RVA: 0x001D11E4 File Offset: 0x001CF3E4
	private void DoDamage()
	{
		if (this.entity == null || this.entity.IsDead() || this.entity.IsDestroyed)
		{
			return;
		}
		if (this.pendingDamage > 0f)
		{
			this.entity.Hurt(this.pendingDamage, Rust.DamageType.Collision, null, false);
			this.pendingDamage = 0f;
		}
	}

	// Token: 0x04003EA7 RID: 16039
	[SerializeField]
	private global::BaseCombatEntity entity;

	// Token: 0x04003EA8 RID: 16040
	[SerializeField]
	private float minDamage = 1f;

	// Token: 0x04003EA9 RID: 16041
	[SerializeField]
	private float maxDamage = 250f;

	// Token: 0x04003EAA RID: 16042
	[SerializeField]
	private float forceForAnyDamage = 20000f;

	// Token: 0x04003EAB RID: 16043
	[SerializeField]
	private float forceForMaxDamage = 1000000f;

	// Token: 0x04003EAC RID: 16044
	[SerializeField]
	private float velocityRestorePercent = 0.75f;

	// Token: 0x04003EAD RID: 16045
	private float pendingDamage;

	// Token: 0x020009C2 RID: 2498
	public interface ICanRestoreVelocity
	{
		// Token: 0x060050C6 RID: 20678
		void RestoreVelocity(Vector3 amount);
	}
}
