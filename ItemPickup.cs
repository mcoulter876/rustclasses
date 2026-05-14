using System;
using Rust;

// Token: 0x02000A0C RID: 2572
public class ItemPickup : global::DroppedItem
{
	// Token: 0x06005218 RID: 21016 RVA: 0x001D7CA4 File Offset: 0x001D5EA4
	public override float GetDespawnDuration()
	{
		return float.PositiveInfinity;
	}

	// Token: 0x06005219 RID: 21017 RVA: 0x001D7CAC File Offset: 0x001D5EAC
	public override void Spawn()
	{
		base.Spawn();
		if (Application.isLoadingSave)
		{
			return;
		}
		global::Item item = global::ItemManager.Create(this.itemDef, this.amount, this.skinOverride, true);
		base.InitializeItem(item);
		item.SetWorldEntity(this);
	}

	// Token: 0x0600521A RID: 21018 RVA: 0x001D7CF0 File Offset: 0x001D5EF0
	internal override void DoServerDestroy()
	{
		if (this.item != null)
		{
			this.item.Remove(0f);
			this.item = null;
		}
		base.DoServerDestroy();
	}

	// Token: 0x0600521B RID: 21019 RVA: 0x001D7D18 File Offset: 0x001D5F18
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.IdleDestroy();
	}

	// Token: 0x0600521C RID: 21020 RVA: 0x001D7D28 File Offset: 0x001D5F28
	public override void TryApplyOwnershipOnPickup(global::BasePlayer player, global::Item item)
	{
		item.SetItemOwnership(player, global::ItemOwnershipPhrases.LootedPhrase);
	}

	// Token: 0x04004059 RID: 16473
	public global::ItemDefinition itemDef;

	// Token: 0x0400405A RID: 16474
	public int amount = 1;

	// Token: 0x0400405B RID: 16475
	public ulong skinOverride;
}
