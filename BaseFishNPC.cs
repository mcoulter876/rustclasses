using System;
using UnityEngine;

// Token: 0x0200051E RID: 1310
public class BaseFishNPC : global::BaseNpc, global::IAIAttack, global::IAISenses, global::IThinker
{
	// Token: 0x06003D0D RID: 15629 RVA: 0x00175468 File Offset: 0x00173668
	public override void ServerInit()
	{
		base.ServerInit();
		this.brain = base.GetComponent<global::FishBrain>();
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.AddAnimal(this);
	}

	// Token: 0x06003D0E RID: 15630 RVA: 0x0017548C File Offset: 0x0017368C
	internal override void DoServerDestroy()
	{
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.RemoveAnimal(this);
		base.DoServerDestroy();
	}

	// Token: 0x06003D0F RID: 15631 RVA: 0x001754A4 File Offset: 0x001736A4
	public virtual void TryThink()
	{
		if (this.brain.ShouldServerThink())
		{
			this.brain.DoThink();
		}
	}

	// Token: 0x06003D10 RID: 15632 RVA: 0x001754C0 File Offset: 0x001736C0
	public bool CanAttack(global::BaseEntity entity)
	{
		float num;
		return !this.IsOnCooldown() && this.IsTargetInRange(entity, out num) && this.CanSeeTarget(entity);
	}

	// Token: 0x06003D11 RID: 15633 RVA: 0x001754F0 File Offset: 0x001736F0
	public bool NeedsToReload()
	{
		return false;
	}

	// Token: 0x06003D12 RID: 15634 RVA: 0x001754F4 File Offset: 0x001736F4
	public float EngagementRange()
	{
		return this.AttackRange * this.brain.AttackRangeMultiplier;
	}

	// Token: 0x06003D13 RID: 15635 RVA: 0x00175508 File Offset: 0x00173708
	public bool IsTargetInRange(global::BaseEntity entity, out float dist)
	{
		dist = Vector3.Distance(entity.transform.position, base.AttackPosition);
		return dist <= this.EngagementRange();
	}

	// Token: 0x06003D14 RID: 15636 RVA: 0x00175530 File Offset: 0x00173730
	public bool CanSeeTarget(global::BaseEntity entity)
	{
		return !(entity == null) && entity.IsVisible(this.GetEntity().CenterPoint(), entity.CenterPoint(), float.PositiveInfinity);
	}

	// Token: 0x06003D15 RID: 15637 RVA: 0x0017555C File Offset: 0x0017375C
	public bool Reload()
	{
		return true;
	}

	// Token: 0x06003D16 RID: 15638 RVA: 0x00175560 File Offset: 0x00173760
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

	// Token: 0x06003D17 RID: 15639 RVA: 0x00175588 File Offset: 0x00173788
	public void StopAttacking()
	{
	}

	// Token: 0x06003D18 RID: 15640 RVA: 0x0017558C File Offset: 0x0017378C
	public float CooldownDuration()
	{
		return this.AttackRate;
	}

	// Token: 0x06003D19 RID: 15641 RVA: 0x00175594 File Offset: 0x00173794
	public bool IsOnCooldown()
	{
		return !base.AttackReady();
	}

	// Token: 0x06003D1A RID: 15642 RVA: 0x001755A0 File Offset: 0x001737A0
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

	// Token: 0x06003D1B RID: 15643 RVA: 0x00175608 File Offset: 0x00173808
	public bool IsTarget(global::BaseEntity entity)
	{
		global::BaseNpc baseNpc = entity as global::BaseNpc;
		return (!(baseNpc != null) || baseNpc.Stats.Family != this.Stats.Family) && !this.IsThreat(entity);
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x0017564C File Offset: 0x0017384C
	public bool IsFriendly(global::BaseEntity entity)
	{
		return !(entity == null) && entity.prefabID == this.prefabID;
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x00175668 File Offset: 0x00173868
	public float GetAmmoFraction()
	{
		return 1f;
	}

	// Token: 0x06003D1E RID: 15646 RVA: 0x00175670 File Offset: 0x00173870
	public global::BaseEntity GetBestTarget()
	{
		return null;
	}

	// Token: 0x06003D1F RID: 15647 RVA: 0x00175674 File Offset: 0x00173874
	public void AttackTick(float delta, global::BaseEntity target, bool targetIsLOS)
	{
	}

	// Token: 0x0400280B RID: 10251
	protected global::FishBrain brain;
}
