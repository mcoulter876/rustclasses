using System;
using System.Collections;
using Network;
using Rust;
using UnityEngine;

// Token: 0x020001E7 RID: 487
public class FrankensteinPet : global::BasePet, global::IAISenses, global::IAIAttack
{
	// Token: 0x06002170 RID: 8560 RVA: 0x000CFCB4 File Offset: 0x000CDEB4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FrankensteinPet.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002171 RID: 8561 RVA: 0x000CFCF4 File Offset: 0x000CDEF4
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		base.InvokeRandomized(new Action(this.TickDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06002172 RID: 8562 RVA: 0x000CFD30 File Offset: 0x000CDF30
	public IEnumerator DelayEquipWeapon(global::ItemDefinition item, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (base.inventory == null)
		{
			yield break;
		}
		if (base.inventory.containerBelt == null)
		{
			yield break;
		}
		if (item == null)
		{
			yield break;
		}
		base.inventory.GiveItem(global::ItemManager.Create(item, 1, 0UL, true), base.inventory.containerBelt, global::GiveItemOptions.None);
		this.EquipWeapon(false);
		yield break;
	}

	// Token: 0x06002173 RID: 8563 RVA: 0x000CFD50 File Offset: 0x000CDF50
	private void TickDecay()
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(base.OwnerID);
		if (basePlayer != null && !basePlayer.IsSleeping())
		{
			return;
		}
		if (base.healthFraction <= 0f || base.IsDestroyed)
		{
			return;
		}
		float num = 1f / global::FrankensteinPet.decayminutes;
		float amount = this.MaxHealth() * num;
		base.Hurt(amount, Rust.DamageType.Decay, this, false);
	}

	// Token: 0x06002174 RID: 8564 RVA: 0x000CFDB4 File Offset: 0x000CDFB4
	public float EngagementRange()
	{
		global::AttackEntity attackEntity = base.GetAttackEntity();
		if (attackEntity)
		{
			return attackEntity.effectiveRange * (attackEntity.aiOnlyInRange ? 1f : 2f) * base.Brain.AttackRangeMultiplier;
		}
		return base.Brain.SenseRange;
	}

	// Token: 0x06002175 RID: 8565 RVA: 0x000CFE04 File Offset: 0x000CE004
	public bool IsThreat(global::BaseEntity entity)
	{
		return this.IsTarget(entity);
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x000CFE10 File Offset: 0x000CE010
	public bool IsTarget(global::BaseEntity entity)
	{
		return entity is global::BasePlayer && !entity.IsNpc;
	}

	// Token: 0x06002177 RID: 8567 RVA: 0x000CFE28 File Offset: 0x000CE028
	public bool IsFriendly(global::BaseEntity entity)
	{
		return false;
	}

	// Token: 0x06002178 RID: 8568 RVA: 0x000CFE2C File Offset: 0x000CE02C
	public bool CanAttack(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (entity.gameObject.layer == 21 || entity.gameObject.layer == 8)
		{
			return false;
		}
		if (this.NeedsToReload())
		{
			return false;
		}
		if (this.IsOnCooldown())
		{
			return false;
		}
		float num;
		if (!this.IsTargetInRange(entity, out num))
		{
			return false;
		}
		if (!this.InSafeZone())
		{
			global::BasePlayer basePlayer = entity as global::BasePlayer;
			if (basePlayer == null || !basePlayer.InSafeZone())
			{
				return this.CanSeeTarget(entity);
			}
		}
		return false;
	}

	// Token: 0x06002179 RID: 8569 RVA: 0x000CFEAC File Offset: 0x000CE0AC
	public bool IsTargetInRange(global::BaseEntity entity, out float dist)
	{
		dist = Vector3.Distance(entity.transform.position, base.transform.position);
		return dist <= this.EngagementRange();
	}

	// Token: 0x0600217A RID: 8570 RVA: 0x000CFED8 File Offset: 0x000CE0D8
	public bool CanSeeTarget(global::BaseEntity entity)
	{
		return !(entity == null) && entity.IsVisible(this.GetEntity().CenterPoint(), entity.CenterPoint(), float.PositiveInfinity);
	}

	// Token: 0x0600217B RID: 8571 RVA: 0x000CFF04 File Offset: 0x000CE104
	public bool NeedsToReload()
	{
		return false;
	}

	// Token: 0x0600217C RID: 8572 RVA: 0x000CFF08 File Offset: 0x000CE108
	public bool Reload()
	{
		return true;
	}

	// Token: 0x0600217D RID: 8573 RVA: 0x000CFF0C File Offset: 0x000CE10C
	public float CooldownDuration()
	{
		return this.BaseAttackRate;
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x000CFF14 File Offset: 0x000CE114
	public bool IsOnCooldown()
	{
		return Time.realtimeSinceStartup < this.nextAttackTime;
	}

	// Token: 0x0600217F RID: 8575 RVA: 0x000CFF24 File Offset: 0x000CE124
	public bool StartAttacking(global::BaseEntity target)
	{
		global::BaseCombatEntity baseCombatEntity = target as global::BaseCombatEntity;
		if (baseCombatEntity == null)
		{
			return false;
		}
		this.Attack(baseCombatEntity);
		return true;
	}

	// Token: 0x06002180 RID: 8576 RVA: 0x000CFF4C File Offset: 0x000CE14C
	private void Attack(global::BaseCombatEntity target)
	{
		if (target == null)
		{
			return;
		}
		Vector3 vector = target.ServerPosition - this.ServerPosition;
		if (vector.magnitude > 0.001f)
		{
			this.ServerRotation = Quaternion.LookRotation(vector.normalized);
		}
		target.Hurt(this.BaseAttackDamge, this.AttackDamageType, this, true);
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, null);
		base.ClientRPC(global::RpcTarget.NetworkGroup("OnAttack"));
		this.nextAttackTime = Time.realtimeSinceStartup + this.CooldownDuration();
	}

	// Token: 0x06002181 RID: 8577 RVA: 0x000CFFD4 File Offset: 0x000CE1D4
	public void StopAttacking()
	{
	}

	// Token: 0x06002182 RID: 8578 RVA: 0x000CFFD8 File Offset: 0x000CE1D8
	public float GetAmmoFraction()
	{
		return this.AmmoFractionRemaining();
	}

	// Token: 0x06002183 RID: 8579 RVA: 0x000CFFE0 File Offset: 0x000CE1E0
	public global::BaseEntity GetBestTarget()
	{
		return null;
	}

	// Token: 0x06002184 RID: 8580 RVA: 0x000CFFE4 File Offset: 0x000CE1E4
	public void AttackTick(float delta, global::BaseEntity target, bool targetIsLOS)
	{
	}

	// Token: 0x06002185 RID: 8581 RVA: 0x000CFFE8 File Offset: 0x000CE1E8
	public override bool ShouldDropActiveItem()
	{
		return false;
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06002186 RID: 8582 RVA: 0x000CFFEC File Offset: 0x000CE1EC
	protected override string CorpsePath
	{
		get
		{
			return "assets/rust.ai/agents/NPCPlayer/pet/frankensteinpet_corpse.prefab";
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06002187 RID: 8583 RVA: 0x000CFFF4 File Offset: 0x000CE1F4
	protected override bool ShouldCorpseTakeChildren
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06002188 RID: 8584 RVA: 0x000CFFF8 File Offset: 0x000CE1F8
	protected override bool KeepCorpseClothingIntact
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06002189 RID: 8585 RVA: 0x000CFFFC File Offset: 0x000CE1FC
	protected override string OverrideCorpseName
	{
		get
		{
			return "Frankenstein";
		}
	}

	// Token: 0x040010EB RID: 4331
	[Header("Frankenstein")]
	[ServerVar(Help = "How long before a Frankenstein Pet dies un controlled and not asleep on table")]
	public static float decayminutes = 180f;

	// Token: 0x040010EC RID: 4332
	[Header("Audio")]
	public global::SoundDefinition AttackVocalSFX;

	// Token: 0x040010ED RID: 4333
	public float nextAttackTime;
}
