using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A18 RID: 2584
public class Fridge : global::ContainerIOEntity, global::IFoodSpoilModifier
{
	// Token: 0x0600526F RID: 21103 RVA: 0x001D8E18 File Offset: 0x001D7018
	public float GetSpoilMultiplier(global::Item arg)
	{
		if (this.IsPowered())
		{
			return this.PoweredFoodSpoilageRateMultiplier;
		}
		return 1f;
	}

	// Token: 0x06005270 RID: 21104 RVA: 0x001D8E30 File Offset: 0x001D7030
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.canAcceptItem = new Func<global::Item, int, bool>(this.CanAcceptItem);
	}

	// Token: 0x06005271 RID: 21105 RVA: 0x001D8E50 File Offset: 0x001D7050
	private bool CanAcceptItem(global::Item item, int targetSlot)
	{
		return this.OnlyAcceptCategory == global::ItemCategory.All || item.info.category == this.OnlyAcceptCategory || this.IsItemInAcceptedList(item);
	}

	// Token: 0x06005272 RID: 21106 RVA: 0x001D8E7C File Offset: 0x001D707C
	private bool IsItemInAcceptedList(global::Item item)
	{
		foreach (global::ItemDefinition y in this.IncludedItems)
		{
			if (item.info == y)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005273 RID: 21107 RVA: 0x001D8EE0 File Offset: 0x001D70E0
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06005274 RID: 21108 RVA: 0x001D8EE4 File Offset: 0x001D70E4
	private bool CanOpenLootPanel(global::BasePlayer player)
	{
		if (!this.CanBeLooted(player))
		{
			return false;
		}
		global::BaseLock @lock = base.GetLock();
		if (@lock != null && !@lock.OnTryToOpen(player))
		{
			player.ShowToast(global::GameTip.Styles.Error, global::PlayerInventoryErrors.ContainerLocked, false, Array.Empty<string>());
			return false;
		}
		return true;
	}

	// Token: 0x06005275 RID: 21109 RVA: 0x001D8F2C File Offset: 0x001D712C
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		return this.CanOpenLootPanel(player) && base.PlayerOpenLoot(player, panelToOpen, doPositionChecks);
	}

	// Token: 0x06005276 RID: 21110 RVA: 0x001D8F44 File Offset: 0x001D7144
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (base.GetSlot(global::BaseEntity.Slot.Lock) != null)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemHasLock, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06005277 RID: 21111 RVA: 0x001D8F80 File Offset: 0x001D7180
	public override int ConsumptionAmount()
	{
		return this.PowerConsumption;
	}

	// Token: 0x04004077 RID: 16503
	public global::ItemCategory OnlyAcceptCategory = global::ItemCategory.All;

	// Token: 0x04004078 RID: 16504
	public List<global::ItemDefinition> IncludedItems = new List<global::ItemDefinition>();

	// Token: 0x04004079 RID: 16505
	public int PowerConsumption = 5;

	// Token: 0x0400407A RID: 16506
	[Range(0f, 1f)]
	public float PoweredFoodSpoilageRateMultiplier = 0.1f;
}
