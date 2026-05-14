using System;
using System.Collections.Generic;
using System.Linq;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x0200093D RID: 2365
public class WildlifeTrap : global::StorageContainer
{
	// Token: 0x06004DFE RID: 19966 RVA: 0x001C4604 File Offset: 0x001C2804
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x06004DFF RID: 19967 RVA: 0x001C460C File Offset: 0x001C280C
	public void SetTrapActive(bool trapOn)
	{
		if (trapOn == this.IsTrapActive())
		{
			return;
		}
		base.CancelInvoke(new Action(this.TrapThink));
		base.SetFlag(global::BaseEntity.Flags.On, trapOn, false, true);
		if (trapOn)
		{
			base.InvokeRepeating(new Action(this.TrapThink), this.tickRate * 0.8f + this.tickRate * UnityEngine.Random.Range(0f, 0.4f), this.tickRate);
		}
	}

	// Token: 0x06004E00 RID: 19968 RVA: 0x001C4680 File Offset: 0x001C2880
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && base.IsOn())
		{
			base.InvokeRepeating(new Action(this.TrapThink), this.tickRate * 0.8f + this.tickRate * UnityEngine.Random.Range(0f, 0.4f), this.tickRate);
		}
	}

	// Token: 0x06004E01 RID: 19969 RVA: 0x001C46E0 File Offset: 0x001C28E0
	[ContextMenu("DebugPrintout")]
	public void DebugPrintout()
	{
		bool flag = base.IsInvoking(new Action(this.TrapThink));
		Debug.Log(string.Format("is invoking: {0}", flag));
	}

	// Token: 0x06004E02 RID: 19970 RVA: 0x001C4718 File Offset: 0x001C2918
	private int CalculateBaitCalories(global::Item bait)
	{
		global::ItemModConsumable component = bait.info.GetComponent<global::ItemModConsumable>();
		if (component == null)
		{
			return 0;
		}
		if (this.ignoreBait.Contains(bait.info))
		{
			return 0;
		}
		int num = 0;
		foreach (global::ItemModConsumable.ConsumableEffect consumableEffect in component.effects)
		{
			if (consumableEffect.type == global::MetabolismAttribute.Type.Calories && consumableEffect.amount > 0f)
			{
				num += Mathf.CeilToInt(consumableEffect.amount * (float)bait.amount);
			}
		}
		return num;
	}

	// Token: 0x06004E03 RID: 19971 RVA: 0x001C47C0 File Offset: 0x001C29C0
	public int GetBaitCalories()
	{
		int num = 0;
		foreach (global::Item bait in base.inventory.itemList)
		{
			num += this.CalculateBaitCalories(bait);
		}
		return num;
	}

	// Token: 0x06004E04 RID: 19972 RVA: 0x001C4820 File Offset: 0x001C2A20
	public void DestroyRandomFoodItem()
	{
		int count = base.inventory.itemList.Count;
		int num = UnityEngine.Random.Range(0, count);
		for (int i = 0; i < count; i++)
		{
			int num2 = num + i;
			if (num2 >= count)
			{
				num2 -= count;
			}
			global::Item item = base.inventory.itemList[num2];
			if (item != null && !(item.info.GetComponent<global::ItemModConsumable>() == null))
			{
				item.UseItem(1);
				return;
			}
		}
	}

	// Token: 0x06004E05 RID: 19973 RVA: 0x001C4894 File Offset: 0x001C2A94
	public void UseBaitCalories(int numToUse)
	{
		foreach (global::Item item in base.inventory.itemList)
		{
			int itemCalories = this.GetItemCalories(item);
			if (itemCalories > 0)
			{
				numToUse -= itemCalories;
				item.UseItem(1);
				if (numToUse <= 0)
				{
					break;
				}
			}
		}
	}

	// Token: 0x06004E06 RID: 19974 RVA: 0x001C4904 File Offset: 0x001C2B04
	public int GetItemCalories(global::Item item)
	{
		global::ItemModConsumable component = item.info.GetComponent<global::ItemModConsumable>();
		if (component == null)
		{
			return 0;
		}
		foreach (global::ItemModConsumable.ConsumableEffect consumableEffect in component.effects)
		{
			if (consumableEffect.type == global::MetabolismAttribute.Type.Calories && consumableEffect.amount > 0f)
			{
				return Mathf.CeilToInt(consumableEffect.amount);
			}
		}
		return 0;
	}

	// Token: 0x06004E07 RID: 19975 RVA: 0x001C4990 File Offset: 0x001C2B90
	public virtual void TrapThink()
	{
		int baitCalories = this.GetBaitCalories();
		if (baitCalories <= 0)
		{
			return;
		}
		global::TrappableWildlife randomWildlife = this.GetRandomWildlife();
		if (baitCalories >= randomWildlife.caloriesForInterest && UnityEngine.Random.Range(0f, 1f) <= randomWildlife.successRate)
		{
			this.UseBaitCalories(randomWildlife.caloriesForInterest);
			if (UnityEngine.Random.Range(0f, 1f) <= this.trapSuccessRate)
			{
				this.TrapWildlife(randomWildlife);
			}
		}
	}

	// Token: 0x06004E08 RID: 19976 RVA: 0x001C49FC File Offset: 0x001C2BFC
	public void TrapWildlife(global::TrappableWildlife trapped)
	{
		if (Interface.CallHook("OnWildlifeTrap", this, trapped) != null)
		{
			return;
		}
		global::Item item = global::ItemManager.Create(trapped.inventoryObject, UnityEngine.Random.Range(trapped.minToCatch, trapped.maxToCatch + 1), 0UL, true);
		if (base.LastLootedByPlayer != null)
		{
			item.SetItemOwnership(base.LastLootedByPlayer, global::ItemOwnershipPhrases.SurvivalTrap);
		}
		if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
		{
			item.Remove(0f);
			this.OnTrappedWildlife(false);
			return;
		}
		this.OnTrappedWildlife(true);
	}

	// Token: 0x06004E09 RID: 19977 RVA: 0x001C4A88 File Offset: 0x001C2C88
	protected void OnTrappedWildlife(bool setFlag)
	{
		if (setFlag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		}
		this.SetTrapActive(false);
		base.Hurt(this.StartMaxHealth() * 0.1f, Rust.DamageType.Decay, null, false);
	}

	// Token: 0x06004E0A RID: 19978 RVA: 0x001C4AB8 File Offset: 0x001C2CB8
	public void ClearTrap()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06004E0B RID: 19979 RVA: 0x001C4AC8 File Offset: 0x001C2CC8
	public virtual bool HasBait()
	{
		return this.GetBaitCalories() > 0;
	}

	// Token: 0x06004E0C RID: 19980 RVA: 0x001C4AD4 File Offset: 0x001C2CD4
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		this.SetTrapActive(this.HasBait());
		this.ClearTrap();
		base.PlayerStoppedLooting(player);
	}

	// Token: 0x06004E0D RID: 19981 RVA: 0x001C4AF0 File Offset: 0x001C2CF0
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		this.ClearTrap();
		return base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x06004E0E RID: 19982 RVA: 0x001C4B00 File Offset: 0x001C2D00
	public global::TrappableWildlife GetRandomWildlife()
	{
		int num = this.targetWildlife.Sum((global::WildlifeTrap.WildlifeWeight x) => x.weight);
		int num2 = UnityEngine.Random.Range(0, num);
		for (int i = 0; i < this.targetWildlife.Count; i++)
		{
			num -= this.targetWildlife[i].weight;
			if (num2 >= num)
			{
				return this.targetWildlife[i].wildlife;
			}
		}
		return null;
	}

	// Token: 0x06004E0F RID: 19983 RVA: 0x001C4B84 File Offset: 0x001C2D84
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
	}

	// Token: 0x06004E10 RID: 19984 RVA: 0x001C4BB4 File Offset: 0x001C2DB4
	protected virtual bool CanAcceptItem(global::Item item, int slot)
	{
		if (this.CalculateBaitCalories(item) > 0)
		{
			return true;
		}
		foreach (global::WildlifeTrap.WildlifeWeight wildlifeWeight in this.targetWildlife)
		{
			global::TrappableWildlife wildlife = wildlifeWeight.wildlife;
			if (((wildlife != null) ? wildlife.inventoryObject : null) == item.info)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004E11 RID: 19985 RVA: 0x001C4C30 File Offset: 0x001C2E30
	public bool HasCatch()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06004E12 RID: 19986 RVA: 0x001C4C40 File Offset: 0x001C2E40
	public bool IsTrapActive()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x04003B35 RID: 15157
	public float tickRate = 60f;

	// Token: 0x04003B36 RID: 15158
	public global::GameObjectRef trappedEffect;

	// Token: 0x04003B37 RID: 15159
	public float trappedEffectRepeatRate = 30f;

	// Token: 0x04003B38 RID: 15160
	public float trapSuccessRate = 0.5f;

	// Token: 0x04003B39 RID: 15161
	public List<global::ItemDefinition> ignoreBait;

	// Token: 0x04003B3A RID: 15162
	public List<global::WildlifeTrap.WildlifeWeight> targetWildlife;

	// Token: 0x0200093E RID: 2366
	[Serializable]
	public class WildlifeWeight
	{
		// Token: 0x04003B3B RID: 15163
		public global::TrappableWildlife wildlife;

		// Token: 0x04003B3C RID: 15164
		public int weight;
	}

	// Token: 0x0200093F RID: 2367
	public static class WildlifeTrapFlags
	{
		// Token: 0x04003B3D RID: 15165
		public const global::BaseEntity.Flags Occupied = global::BaseEntity.Flags.Reserved1;
	}
}
