using System;
using System.Collections.Generic;
using Oxide.Core;
using UnityEngine;

// Token: 0x0200093A RID: 2362
public class SurvivalFishTrap : global::WildlifeTrap
{
	// Token: 0x06004DF6 RID: 19958 RVA: 0x001C42A8 File Offset: 0x001C24A8
	public override void ServerInit()
	{
		base.ServerInit();
		RaycastHit hit;
		if (global::GamePhysics.Trace(new Ray(base.transform.position + Vector3.up, Vector3.down), 0f, out hit, 1.5f, 16, QueryTriggerInteraction.UseGlobal, null))
		{
			this.cachedWaterBody = hit.GetWaterBody();
		}
	}

	// Token: 0x06004DF7 RID: 19959 RVA: 0x001C4300 File Offset: 0x001C2500
	public override bool HasBait()
	{
		foreach (global::Item item in base.inventory.itemList)
		{
			global::ItemModCompostable itemModCompostable;
			if (item != null && item.info.TryGetComponent<global::ItemModCompostable>(out itemModCompostable) && itemModCompostable.BaitValue > 0f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004DF8 RID: 19960 RVA: 0x001C4378 File Offset: 0x001C2578
	public override void TrapThink()
	{
		global::ItemDefinition itemDefinition = null;
		global::Item item = null;
		int amountToConsume = 0;
		using (List<global::Item>.Enumerator enumerator = base.inventory.itemList.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				global::Item item2 = enumerator.Current;
				global::ItemModCompostable itemModCompostable;
				if ((item2.info.TryGetComponent<global::ItemModCompostable>(out itemModCompostable) ? itemModCompostable.BaitValue : 0f) > 0f)
				{
					item = item2;
					global::ItemModFishable itemModFishable;
					itemDefinition = global::FishLookup.Instance.GetFish(base.transform.position, this.cachedWaterBody, item2, out itemModFishable, item2.info.GetComponent<global::ItemModFishable>(), out amountToConsume, 5f);
				}
			}
		}
		if (item != null)
		{
			item.UseItem(amountToConsume);
		}
		if (UnityEngine.Random.Range(0f, 1f) <= this.trapSuccessRate)
		{
			return;
		}
		if (itemDefinition != null)
		{
			try
			{
				this.bypassItemFilter = true;
				if (Interface.CallHook("OnWildlifeTrap", this, itemDefinition) != null)
				{
					return;
				}
				global::Item item3 = global::ItemManager.Create(itemDefinition, 1, 0UL, true);
				if (base.LastLootedByPlayer != null)
				{
					item3.SetItemOwnership(base.LastLootedByPlayer, global::ItemOwnershipPhrases.SurvivalTrap);
				}
				if (!item3.MoveToContainer(base.inventory, -1, true, false, null, true))
				{
					item3.Drop(base.transform.position, Vector3.zero, Quaternion.identity);
				}
				base.OnTrappedWildlife(true);
			}
			finally
			{
				this.bypassItemFilter = false;
			}
		}
	}

	// Token: 0x06004DF9 RID: 19961 RVA: 0x001C44F0 File Offset: 0x001C26F0
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (global::FishLookup.Instance == null || item == null)
		{
			return false;
		}
		global::FishLookup.LoadFish();
		if (this.bypassItemFilter)
		{
			return true;
		}
		bool flag = false;
		global::ItemDefinition[] baitItems = global::FishLookup.BaitItems;
		for (int i = 0; i < baitItems.Length; i++)
		{
			if (baitItems[i] == item.info)
			{
				flag = true;
				break;
			}
		}
		return base.ItemFilter(item, targetSlot) && flag;
	}

	// Token: 0x06004DFA RID: 19962 RVA: 0x001C4554 File Offset: 0x001C2754
	protected override bool CanAcceptItem(global::Item item, int slot)
	{
		if (global::FishLookup.Instance == null || item == null)
		{
			return false;
		}
		global::FishLookup.LoadFish();
		if (this.bypassItemFilter)
		{
			return true;
		}
		bool result = false;
		global::ItemDefinition[] baitItems = global::FishLookup.BaitItems;
		for (int i = 0; i < baitItems.Length; i++)
		{
			if (baitItems[i] == item.info)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	// Token: 0x04003B27 RID: 15143
	private global::WaterBody cachedWaterBody;

	// Token: 0x04003B28 RID: 15144
	private bool bypassItemFilter;
}
