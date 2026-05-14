using System;
using UnityEngine;

// Token: 0x0200051D RID: 1309
public class BaseAnimalNPC : global::BaseNpc, global::IAIAttack, global::IAITirednessAbove, global::IAISleep, global::IAIHungerAbove, global::IAISenses, global::IThinker
{
	// Token: 0x06003CF2 RID: 15602 RVA: 0x00175098 File Offset: 0x00173298
	public override void ServerInit()
	{
		base.ServerInit();
		this.brain = base.GetComponent<global::AnimalBrain>();
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.AddAnimal(this);
	}

	// Token: 0x06003CF3 RID: 15603 RVA: 0x001750BC File Offset: 0x001732BC
	internal override void DoServerDestroy()
	{
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.RemoveAnimal(this);
		base.DoServerDestroy();
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x001750D4 File Offset: 0x001732D4
	public virtual void TryThink()
	{
		if (this.brain != null && this.HasBrain && this.brain.ShouldServerThink())
		{
			this.brain.DoThink();
			return;
		}
		if (this.brain == null && this.lastBrainError > 10f)
		{
			this.lastBrainError = 0f;
			Debug.LogWarning(base.gameObject.name + " is missing a brain");
		}
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x0017515C File Offset: 0x0017335C
	public override void OnDied(global::HitInfo hitInfo = null)
	{
		if (hitInfo != null)
		{
			global::BasePlayer initiatorPlayer = hitInfo.InitiatorPlayer;
			if (initiatorPlayer != null)
			{
				initiatorPlayer.GiveAchievement("KILL_ANIMAL", false);
				if (!string.IsNullOrEmpty(this.deathStatName))
				{
					initiatorPlayer.stats.Add(this.deathStatName, 1, (global::Stats)5);
					initiatorPlayer.stats.Save(false);
				}
				initiatorPlayer.LifeStoryKill(this);
			}
		}
		base.OnDied(null);
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x001751C4 File Offset: 0x001733C4
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isServer && info.InitiatorPlayer && !info.damageTypes.IsMeleeType())
		{
			info.InitiatorPlayer.LifeStoryShotHit(info.Weapon);
		}
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x00175200 File Offset: 0x00173400
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x00175210 File Offset: 0x00173410
	public bool CanAttack(global::BaseEntity entity)
	{
		if (entity == null)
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
		if (!this.CanSeeTarget(entity))
		{
			return false;
		}
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		global::BaseVehicle baseVehicle = (basePlayer != null) ? basePlayer.GetMountedVehicle() : null;
		return !(baseVehicle != null) || !(baseVehicle is global::BaseModularVehicle);
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x00175284 File Offset: 0x00173484
	public bool NeedsToReload()
	{
		return false;
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x00175288 File Offset: 0x00173488
	public float EngagementRange()
	{
		return this.AttackRange * this.brain.AttackRangeMultiplier;
	}

	// Token: 0x06003CFB RID: 15611 RVA: 0x0017529C File Offset: 0x0017349C
	public bool IsTargetInRange(global::BaseEntity entity, out float dist)
	{
		dist = Vector3.Distance(entity.transform.position, base.AttackPosition);
		return dist <= this.EngagementRange();
	}

	// Token: 0x06003CFC RID: 15612 RVA: 0x001752C4 File Offset: 0x001734C4
	public bool CanSeeTarget(global::BaseEntity entity)
	{
		return !(entity == null) && entity.IsVisible(this.GetEntity().CenterPoint(), entity.CenterPoint(), float.PositiveInfinity);
	}

	// Token: 0x06003CFD RID: 15613 RVA: 0x001752F0 File Offset: 0x001734F0
	public bool Reload()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003CFE RID: 15614 RVA: 0x001752F8 File Offset: 0x001734F8
	public bool StartAttacking(global::BaseEntity target)
	{
		global::BaseCombatEntity baseCombatEntity = target as global::BaseCombatEntity;
		if (baseCombatEntity == null)
		{
			return false;
		}
		base.Attack(baseCombatEntity);
		return true;
	}

	// Token: 0x06003CFF RID: 15615 RVA: 0x00175320 File Offset: 0x00173520
	public void StopAttacking()
	{
	}

	// Token: 0x06003D00 RID: 15616 RVA: 0x00175324 File Offset: 0x00173524
	public float CooldownDuration()
	{
		return this.AttackRate;
	}

	// Token: 0x06003D01 RID: 15617 RVA: 0x0017532C File Offset: 0x0017352C
	public bool IsOnCooldown()
	{
		return !base.AttackReady();
	}

	// Token: 0x06003D02 RID: 15618 RVA: 0x00175338 File Offset: 0x00173538
	public bool IsTirednessAbove(float value)
	{
		return 1f - this.Sleep > value;
	}

	// Token: 0x06003D03 RID: 15619 RVA: 0x0017534C File Offset: 0x0017354C
	public void StartSleeping()
	{
		base.SetFact(global::BaseNpc.Facts.IsSleeping, 1, true, true);
	}

	// Token: 0x06003D04 RID: 15620 RVA: 0x00175358 File Offset: 0x00173558
	public void StopSleeping()
	{
		base.SetFact(global::BaseNpc.Facts.IsSleeping, 0, true, true);
	}

	// Token: 0x06003D05 RID: 15621 RVA: 0x00175364 File Offset: 0x00173564
	public bool IsHungerAbove(float value)
	{
		return 1f - this.Energy.Level > value;
	}

	// Token: 0x06003D06 RID: 15622 RVA: 0x0017537C File Offset: 0x0017357C
	public bool IsThreat(global::BaseEntity entity)
	{
		global::BaseNpc baseNpc = entity as global::BaseNpc;
		if (baseNpc != null)
		{
			return baseNpc.Stats.Family != this.Stats.Family && base.IsAfraidOf(baseNpc.Stats.Family);
		}
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		return basePlayer != null && base.IsAfraidOf(basePlayer.Family);
	}

	// Token: 0x06003D07 RID: 15623 RVA: 0x001753E4 File Offset: 0x001735E4
	public bool IsTarget(global::BaseEntity entity)
	{
		global::BaseNpc baseNpc = entity as global::BaseNpc;
		return (!(baseNpc != null) || baseNpc.Stats.Family != this.Stats.Family) && !this.IsThreat(entity);
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x00175428 File Offset: 0x00173628
	public bool IsFriendly(global::BaseEntity entity)
	{
		return !(entity == null) && entity.prefabID == this.prefabID;
	}

	// Token: 0x06003D09 RID: 15625 RVA: 0x00175444 File Offset: 0x00173644
	public float GetAmmoFraction()
	{
		return 1f;
	}

	// Token: 0x06003D0A RID: 15626 RVA: 0x0017544C File Offset: 0x0017364C
	public global::BaseEntity GetBestTarget()
	{
		return null;
	}

	// Token: 0x06003D0B RID: 15627 RVA: 0x00175450 File Offset: 0x00173650
	public void AttackTick(float delta, global::BaseEntity target, bool targetIsLOS)
	{
	}

	// Token: 0x04002808 RID: 10248
	public string deathStatName = "";

	// Token: 0x04002809 RID: 10249
	public global::AnimalBrain brain;

	// Token: 0x0400280A RID: 10250
	private TimeSince lastBrainError;
}
