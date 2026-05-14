using System;
using Facepunch.Rust;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000C2F RID: 3119
[RequireComponent(typeof(global::ItemModConsumable))]
public class ItemModConsume : global::ItemMod
{
	// Token: 0x06005B68 RID: 23400 RVA: 0x00205F9C File Offset: 0x0020419C
	public virtual global::ItemModConsumable GetConsumable()
	{
		if (this.primaryConsumable)
		{
			return this.primaryConsumable;
		}
		return base.GetComponent<global::ItemModConsumable>();
	}

	// Token: 0x06005B69 RID: 23401 RVA: 0x00205FB8 File Offset: 0x002041B8
	public virtual global::GameObjectRef GetConsumeEffect()
	{
		return this.consumeEffect;
	}

	// Token: 0x06005B6A RID: 23402 RVA: 0x00205FC0 File Offset: 0x002041C0
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		if (item.amount < 1)
		{
			return;
		}
		global::GameObjectRef gameObjectRef = this.GetConsumeEffect();
		if (gameObjectRef.isValid)
		{
			Vector3 posLocal = player.IsDucked() ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 2f, 0f);
			global::Effect.server.Run(gameObjectRef.resourcePath, player, 0U, posLocal, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		player.metabolism.MarkConsumption();
		global::ItemModConsumable consumable = this.GetConsumable();
		if (!string.IsNullOrEmpty(consumable.achievementWhenEaten))
		{
			player.GiveAchievement(consumable.achievementWhenEaten, false);
		}
		Facepunch.Rust.Analytics.Azure.OnConsumableUsed(player, item);
		float num = (float)Mathf.Max(consumable.amountToConsume, 1);
		float num2 = Mathf.Min((float)item.amount, num);
		float num3 = num2 / num;
		float num4 = item.conditionNormalized;
		if (consumable.conditionFractionToLose > 0f)
		{
			num4 = consumable.conditionFractionToLose;
		}
		foreach (global::ItemModConsumable.ConsumableEffect consumableEffect in consumable.effects)
		{
			if (Mathf.Clamp01(player.healthFraction + player.metabolism.pending_health.Fraction()) <= consumableEffect.onlyIfHealthLessThan)
			{
				if (consumableEffect.type == global::MetabolismAttribute.Type.Health)
				{
					if (consumableEffect.amount < 0f)
					{
						player.OnAttacked(new global::HitInfo(player, player, Rust.DamageType.Generic, -consumableEffect.amount * num3 * num4, player.transform.position + player.transform.forward * 1f));
					}
					else
					{
						player.health += consumableEffect.amount * num3 * num4;
					}
				}
				else
				{
					player.metabolism.ApplyChange(consumableEffect.type, consumableEffect.amount * num3 * num4, consumableEffect.time * num3 * num4);
				}
			}
		}
		player.ProcessMissionEvent(global::BaseMission.MissionEventType.CONSUME, item.info.itemid, 1f);
		if (player.modifiers != null && Interface.CallHook("OnPlayerAddModifiers", player, item, consumable) == null)
		{
			player.modifiers.Add(consumable.modifiers, 1f, 1f);
		}
		if (this.product != null)
		{
			foreach (global::ItemAmountRandom itemAmountRandom in this.product)
			{
				int num5 = Mathf.RoundToInt((float)itemAmountRandom.RandomAmount() * num4);
				if (num5 > 0)
				{
					global::Item item2 = global::ItemManager.Create(itemAmountRandom.itemDef, num5, 0UL, true);
					player.GiveItem(item2, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
				}
			}
		}
		if (string.IsNullOrEmpty(this.eatGesture))
		{
			player.SignalBroadcast(global::BaseEntity.Signal.Gesture, this.eatGesture, null);
		}
		if (consumable.conditionFractionToLose > 0f)
		{
			item.LoseCondition(consumable.conditionFractionToLose * item.maxCondition);
			return;
		}
		item.UseItem((int)num2);
	}

	// Token: 0x06005B6B RID: 23403 RVA: 0x002062AC File Offset: 0x002044AC
	public override bool CanDoAction(global::Item item, global::BasePlayer player)
	{
		return (!this.blockConsumeWhenCantWieldItems || !player.isMountingHidingWeapon) && player.metabolism.CanConsume();
	}

	// Token: 0x0400498C RID: 18828
	public global::GameObjectRef consumeEffect;

	// Token: 0x0400498D RID: 18829
	public string eatGesture = "eat_2hand";

	// Token: 0x0400498E RID: 18830
	[Tooltip("Items that are given on consumption of this item")]
	public global::ItemAmountRandom[] product;

	// Token: 0x0400498F RID: 18831
	public global::ItemModConsumable primaryConsumable;

	// Token: 0x04004990 RID: 18832
	public bool blockConsumeWhenCantWieldItems = true;
}
