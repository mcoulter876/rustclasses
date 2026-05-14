using System;

// Token: 0x0200035E RID: 862
public class HotAirBalloonArmor : global::HotAirBalloonEquipment
{
	// Token: 0x06003489 RID: 13449 RVA: 0x001501A4 File Offset: 0x0014E3A4
	public override void Added(global::HotAirBalloon hab, bool fromSave)
	{
		base.Added(hab, fromSave);
		hab.SetMaxHealth(hab.MaxHealth() + this.AdditionalHealth);
		if (!fromSave)
		{
			hab.health += this.AdditionalHealth;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600348A RID: 13450 RVA: 0x001501E0 File Offset: 0x0014E3E0
	public override void Removed(global::HotAirBalloon hab)
	{
		base.Removed(hab);
		hab.DelayNextUpgrade(this.DelayNextUpgradeOnRemoveDuration);
	}

	// Token: 0x0600348B RID: 13451 RVA: 0x001501F8 File Offset: 0x0014E3F8
	public override void Hurt(global::HitInfo info)
	{
		if (base.HasParent())
		{
			global::HotAirBalloon hotAirBalloon = base.GetParentEntity() as global::HotAirBalloon;
			if (hotAirBalloon != null)
			{
				global::ProtectionProperties baseProtection = hotAirBalloon.baseProtection;
				hotAirBalloon.baseProtection = this.baseProtection;
				hotAirBalloon.Hurt(info);
				hotAirBalloon.baseProtection = baseProtection;
			}
		}
	}

	// Token: 0x04001F5B RID: 8027
	public float AdditionalHealth = 100f;
}
