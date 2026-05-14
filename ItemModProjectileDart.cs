using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C55 RID: 3157
public class ItemModProjectileDart : global::ItemModProjectileMod
{
	// Token: 0x06005BE9 RID: 23529 RVA: 0x00208540 File Offset: 0x00206740
	public override void ServerProjectileHitEntity(global::HitInfo info)
	{
		base.ServerProjectileHitEntity(info);
		global::BasePlayer basePlayer = info.HitEntity as global::BasePlayer;
		if (basePlayer == null)
		{
			return;
		}
		float effectScale = 1f;
		float durationScale = 1f;
		if (info.Initiator != null && info.Initiator is global::AutoTurret)
		{
			effectScale = this.TurretEffectScale;
			durationScale = this.TurretDurationScale;
		}
		global::PlayerModifiers.AddToPlayer(basePlayer, this.modifiers, effectScale, durationScale);
		if (this.effects != null)
		{
			foreach (global::ItemModConsumable.ConsumableEffect consumableEffect in this.effects)
			{
				if (Mathf.Clamp01(basePlayer.healthFraction + basePlayer.metabolism.pending_health.Fraction()) <= consumableEffect.onlyIfHealthLessThan)
				{
					if (consumableEffect.type == global::MetabolismAttribute.Type.Health)
					{
						basePlayer.health += consumableEffect.amount;
					}
					else
					{
						basePlayer.metabolism.ApplyChange(consumableEffect.type, consumableEffect.amount, consumableEffect.time);
					}
				}
			}
		}
	}

	// Token: 0x04004A18 RID: 18968
	public List<global::ModifierDefintion> modifiers;

	// Token: 0x04004A19 RID: 18969
	public List<global::ItemModConsumable.ConsumableEffect> effects;

	// Token: 0x04004A1A RID: 18970
	public float TurretEffectScale = 0.5f;

	// Token: 0x04004A1B RID: 18971
	public float TurretDurationScale = 0.5f;
}
