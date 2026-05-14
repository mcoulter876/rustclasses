using System;
using ConVar;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000344 RID: 836
public class Composter : global::StorageContainer
{
	// Token: 0x170003AF RID: 943
	// (get) Token: 0x060033EE RID: 13294 RVA: 0x0014DFA0 File Offset: 0x0014C1A0
	protected float UpdateInterval
	{
		get
		{
			return ConVar.Server.composterUpdateInterval;
		}
	}

	// Token: 0x060033EF RID: 13295 RVA: 0x0014DFA8 File Offset: 0x0014C1A8
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.InventoryItemFilter));
		base.InvokeRandomized(new Action(this.UpdateComposting), this.UpdateInterval, this.UpdateInterval, this.UpdateInterval * 0.1f);
	}

	// Token: 0x060033F0 RID: 13296 RVA: 0x0014E00C File Offset: 0x0014C20C
	public bool InventoryItemFilter(global::Item item, int targetSlot)
	{
		return item != null && (item.info.GetComponent<global::ItemModCompostable>() != null || this.ItemIsFertilizer(item));
	}

	// Token: 0x060033F1 RID: 13297 RVA: 0x0014E034 File Offset: 0x0014C234
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.composter = Facepunch.Pool.Get<ProtoBuf.Composter>();
		info.msg.composter.fertilizerProductionProgress = this.fertilizerProductionProgress;
	}

	// Token: 0x060033F2 RID: 13298 RVA: 0x0014E064 File Offset: 0x0014C264
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.composter != null)
		{
			this.fertilizerProductionProgress = info.msg.composter.fertilizerProductionProgress;
		}
	}

	// Token: 0x060033F3 RID: 13299 RVA: 0x0014E090 File Offset: 0x0014C290
	public bool ItemIsFertilizer(global::Item item)
	{
		return item.info.shortname == "fertilizer";
	}

	// Token: 0x060033F4 RID: 13300 RVA: 0x0014E0A8 File Offset: 0x0014C2A8
	public void UpdateComposting()
	{
		if (Interface.CallHook("OnComposterUpdate", this) != null)
		{
			return;
		}
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null)
			{
				this.CompostItem(slot);
			}
		}
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x0014E0F4 File Offset: 0x0014C2F4
	public void CompostItem(global::Item item)
	{
		if (this.ItemIsFertilizer(item))
		{
			return;
		}
		global::ItemModCompostable component = item.info.GetComponent<global::ItemModCompostable>();
		if (component == null)
		{
			return;
		}
		int num = this.CompostEntireStack ? item.amount : 1;
		item.UseItem(num);
		this.fertilizerProductionProgress += (float)num * component.TotalFertilizerProduced;
		this.ProduceFertilizer(Mathf.FloorToInt(this.fertilizerProductionProgress));
	}

	// Token: 0x060033F6 RID: 13302 RVA: 0x0014E164 File Offset: 0x0014C364
	public void ProduceFertilizer(int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		global::Item item = global::ItemManager.Create(this.FertilizerDef, amount, 0UL, true);
		if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
		{
			item.Drop(base.inventory.dropPosition, base.inventory.dropVelocity, default(Quaternion));
		}
		this.fertilizerProductionProgress -= (float)amount;
	}

	// Token: 0x04001EDA RID: 7898
	[Header("Composter")]
	public global::ItemDefinition FertilizerDef;

	// Token: 0x04001EDB RID: 7899
	[Tooltip("If enabled, entire item stacks will be composted each tick, instead of a single item of a stack.")]
	public bool CompostEntireStack;

	// Token: 0x04001EDC RID: 7900
	public float fertilizerProductionProgress;
}
