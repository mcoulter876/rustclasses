using System;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000498 RID: 1176
public class DeployableSiegeExplosive : global::BaseCombatEntity, global::IIgniteable, global::ISplashable
{
	// Token: 0x0600398A RID: 14730 RVA: 0x001660BC File Offset: 0x001642BC
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.creatorEntity = deployedBy;
	}

	// Token: 0x0600398B RID: 14731 RVA: 0x001660D0 File Offset: 0x001642D0
	public override void Hurt(global::HitInfo info)
	{
		if (base.isClient)
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			return;
		}
		info.damageTypes.ScaleAll(0f);
		base.Hurt(info);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		base.Invoke(new Action(this.ActuallyExplode), UnityEngine.Random.Range(this.MinimumFuseTime, this.MaximumFuseTime));
	}

	// Token: 0x0600398C RID: 14732 RVA: 0x0016613C File Offset: 0x0016433C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			base.Invoke(new Action(this.ActuallyExplode), UnityEngine.Random.Range(this.MinimumFuseTime, this.MaximumFuseTime));
		}
	}

	// Token: 0x0600398D RID: 14733 RVA: 0x00166174 File Offset: 0x00164374
	private void ActuallyExplode()
	{
		if (this.ExplosionEffect.isValid)
		{
			Vector3 position = this.ExplosionSpawnPoint.position;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.ExplosionEffect.resourcePath, position, default(Quaternion), true);
			global::ServerProjectile component = baseEntity.GetComponent<global::ServerProjectile>();
			component.InitializeVelocity(Vector3.up);
			baseEntity.Spawn();
			global::TimedExplosive timedExplosive;
			if (component.TryGetComponent<global::TimedExplosive>(out timedExplosive))
			{
				timedExplosive.creatorEntity = this.creatorEntity;
				timedExplosive.Explode();
			}
			if (this.ExplosionImpact.isValid)
			{
				global::Effect.server.Run(this.ExplosionImpact.resourcePath, position + this.EffectOffset, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
			using (PooledList<global::DeployableSiegeExplosive> pooledList = Pool.Get<PooledList<global::DeployableSiegeExplosive>>())
			{
				global::Vis.Entities<global::DeployableSiegeExplosive>(position, this.NeighbourExplodeRadius, pooledList, 256, QueryTriggerInteraction.Collide);
				foreach (global::DeployableSiegeExplosive deployableSiegeExplosive in pooledList)
				{
					if (deployableSiegeExplosive.isServer && !deployableSiegeExplosive.HasFlag(global::BaseEntity.Flags.Reserved1) && base.CanSee(position, deployableSiegeExplosive.ExplosionSpawnPoint.position))
					{
						deployableSiegeExplosive.Hurt(3f, Rust.DamageType.Heat, this, true);
					}
				}
			}
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x0600398E RID: 14734 RVA: 0x001662DC File Offset: 0x001644DC
	public void Ignite(Vector3 fromPos)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		base.Invoke(new Action(this.ActuallyExplode), UnityEngine.Random.Range(this.MinimumFuseTime, this.MaximumFuseTime));
	}

	// Token: 0x0600398F RID: 14735 RVA: 0x00166310 File Offset: 0x00164510
	public bool CanIgnite()
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06003990 RID: 14736 RVA: 0x00166320 File Offset: 0x00164520
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06003991 RID: 14737 RVA: 0x00166330 File Offset: 0x00164530
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.CancelInvoke(new Action(this.ActuallyExplode));
		return 0;
	}

	// Token: 0x06003992 RID: 14738 RVA: 0x00166354 File Offset: 0x00164554
	private void OnGroundMissing()
	{
		this.ActuallyExplode();
	}

	// Token: 0x06003993 RID: 14739 RVA: 0x0016635C File Offset: 0x0016455C
	public override void ServerInit()
	{
		base.ServerInit();
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x06003994 RID: 14740 RVA: 0x0016636C File Offset: 0x0016456C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x06003995 RID: 14741 RVA: 0x0016637C File Offset: 0x0016457C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved1) && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x040025A7 RID: 9639
	public global::GameObjectRef ExplosionEffect;

	// Token: 0x040025A8 RID: 9640
	public global::GameObjectRef ExplosionImpact;

	// Token: 0x040025A9 RID: 9641
	public Vector3 EffectOffset;

	// Token: 0x040025AA RID: 9642
	public Transform ExplosionSpawnPoint;

	// Token: 0x040025AB RID: 9643
	public const global::BaseEntity.Flags Lit = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040025AC RID: 9644
	public float MinimumFuseTime = 3f;

	// Token: 0x040025AD RID: 9645
	public float MaximumFuseTime = 10f;

	// Token: 0x040025AE RID: 9646
	public float NeighbourExplodeRadius = 2f;
}
