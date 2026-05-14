using System;
using Rust;
using UnityEngine;

// Token: 0x0200098A RID: 2442
public class ScrapTransportHelicopter : global::PlayerHelicopterWithFlares, global::TriggerHurtNotChild.IHurtTriggerUser
{
	// Token: 0x06004FB0 RID: 20400 RVA: 0x001CE14C File Offset: 0x001CC34C
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody.inertiaTensor = new Vector3(19082f, 14356f, 7940f);
	}

	// Token: 0x06004FB1 RID: 20401 RVA: 0x001CE174 File Offset: 0x001CC374
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		if (!base.isServer)
		{
			return;
		}
		base.Invoke(new Action(this.DelayedNetworking), 0.15f);
	}

	// Token: 0x06004FB2 RID: 20402 RVA: 0x001CE198 File Offset: 0x001CC398
	public void DelayedNetworking()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06004FB3 RID: 20403 RVA: 0x001CE1A4 File Offset: 0x001CC3A4
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (GameInfo.HasAchievements && base.isServer && !old.HasFlag(global::BaseEntity.Flags.On) && next.HasFlag(global::BaseEntity.Flags.On) && base.GetDriver() != null)
		{
			int num = 0;
			foreach (global::BaseEntity baseEntity in this.children)
			{
				if (baseEntity.ToPlayer() != null)
				{
					num++;
				}
				global::BaseVehicleSeat baseVehicleSeat = baseEntity as global::BaseVehicleSeat;
				if (baseVehicleSeat != null && baseVehicleSeat.GetMounted() != null && baseVehicleSeat.GetMounted() != base.GetDriver())
				{
					num++;
				}
			}
			if (num >= 5)
			{
				base.GetDriver().GiveAchievement("RUST_AIR", false);
			}
		}
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x001CE2A0 File Offset: 0x001CC4A0
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		return 1f;
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x001CE2A8 File Offset: 0x001CC4A8
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
	}

	// Token: 0x06004FB6 RID: 20406 RVA: 0x001CE2AC File Offset: 0x001CC4AC
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return false;
	}

	// Token: 0x04003D73 RID: 15731
	[Header("Scrap Transport Helicopter Specific")]
	[SerializeField]
	private Transform searchlightEye;

	// Token: 0x04003D74 RID: 15732
	[SerializeField]
	private BoxCollider parentTriggerCollider;

	// Token: 0x04003D75 RID: 15733
	[Header("Damage Effects")]
	[SerializeField]
	private global::ParticleSystemContainer tailDamageLight;

	// Token: 0x04003D76 RID: 15734
	[SerializeField]
	private global::ParticleSystemContainer tailDamageHeavy;

	// Token: 0x04003D77 RID: 15735
	[SerializeField]
	private global::ParticleSystemContainer mainEngineDamageLight;

	// Token: 0x04003D78 RID: 15736
	[SerializeField]
	private global::ParticleSystemContainer mainEngineDamageHeavy;

	// Token: 0x04003D79 RID: 15737
	[SerializeField]
	private global::ParticleSystemContainer cockpitSparks;

	// Token: 0x04003D7A RID: 15738
	[SerializeField]
	private Transform tailDamageLightEffects;

	// Token: 0x04003D7B RID: 15739
	[SerializeField]
	private Transform mainEngineDamageLightEffects;

	// Token: 0x04003D7C RID: 15740
	[SerializeField]
	private global::SoundDefinition damagedFireSoundDef;

	// Token: 0x04003D7D RID: 15741
	[SerializeField]
	private global::SoundDefinition damagedFireTailSoundDef;

	// Token: 0x04003D7E RID: 15742
	[SerializeField]
	private global::SoundDefinition damagedSparksSoundDef;

	// Token: 0x04003D7F RID: 15743
	[SerializeField]
	private float pilotRotorScale = 1.5f;

	// Token: 0x04003D80 RID: 15744
	[SerializeField]
	private float compassOffset;

	// Token: 0x04003D81 RID: 15745
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population;

	// Token: 0x04003D82 RID: 15746
	public const string PASSENGER_ACHIEVEMENT = "RUST_AIR";

	// Token: 0x04003D83 RID: 15747
	public const int PASSENGER_ACHIEVEMENT_REQ_COUNT = 5;
}
