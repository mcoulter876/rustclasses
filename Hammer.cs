using System;
using Oxide.Core;

// Token: 0x020007BB RID: 1979
public class Hammer : global::BaseMelee
{
	// Token: 0x0600462C RID: 17964 RVA: 0x0019F5E8 File Offset: 0x0019D7E8
	public override bool CanHit(global::HitTest info)
	{
		return !(info.HitEntity == null) && !(info.HitEntity is global::BasePlayer) && info.HitEntity is global::BaseCombatEntity;
	}

	// Token: 0x0600462D RID: 17965 RVA: 0x0019F618 File Offset: 0x0019D818
	public override void DoAttackShared(global::HitInfo info)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		global::BaseCombatEntity baseCombatEntity = info.HitEntity as global::BaseCombatEntity;
		if (base.isServer && baseCombatEntity != null && baseCombatEntity.ShouldRepairViaParent())
		{
			global::BaseCombatEntity repairableParent = baseCombatEntity.GetRepairableParent();
			if (repairableParent != null)
			{
				baseCombatEntity = repairableParent;
			}
		}
		if (baseCombatEntity != null && ownerPlayer != null && base.isServer)
		{
			if (Interface.CallHook("OnHammerHit", ownerPlayer, info) != null)
			{
				return;
			}
			using (TimeWarning.New("DoRepair", 50))
			{
				baseCombatEntity.DoRepair(ownerPlayer);
			}
		}
		info.DoDecals = false;
		if (base.isServer)
		{
			global::Effect.server.ImpactEffect(info, null);
		}
		else
		{
			global::Effect.client.ImpactEffect(info, null);
		}
		base.StartAttackCooldown(this.repeatDelay);
	}
}
