using System;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000422 RID: 1058
public class Stocking : global::LootContainer
{
	// Token: 0x06003762 RID: 14178 RVA: 0x0015CE80 File Offset: 0x0015B080
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::Stocking.stockings == null)
		{
			global::Stocking.stockings = new ListHashSet<global::Stocking>();
		}
		global::Stocking.stockings.Add(this);
	}

	// Token: 0x06003763 RID: 14179 RVA: 0x0015CEA4 File Offset: 0x0015B0A4
	internal override void DoServerDestroy()
	{
		global::Stocking.stockings.Remove(this);
		base.DoServerDestroy();
	}

	// Token: 0x06003764 RID: 14180 RVA: 0x0015CEB8 File Offset: 0x0015B0B8
	public bool IsEmpty()
	{
		if (base.inventory == null)
		{
			return false;
		}
		for (int i = base.inventory.itemList.Count - 1; i >= 0; i--)
		{
			if (base.inventory.itemList[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003765 RID: 14181 RVA: 0x0015CF04 File Offset: 0x0015B104
	public override void SpawnLoot()
	{
		if (base.inventory == null)
		{
			Debug.Log("CONTACT DEVELOPERS! Stocking::PopulateLoot has null inventory!!! " + base.name);
			return;
		}
		if (this.IsEmpty())
		{
			if (Interface.CallHook("OnXmasStockingFill", this) != null)
			{
				return;
			}
			base.SpawnLoot();
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			base.Hurt(this.MaxHealth() * 0.1f, Rust.DamageType.Generic, null, false);
		}
	}

	// Token: 0x06003766 RID: 14182 RVA: 0x0015CF6C File Offset: 0x0015B16C
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.PlayerStoppedLooting(player);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (this.IsEmpty() && base.healthFraction <= 0.1f)
		{
			base.Hurt(base.health, Rust.DamageType.Generic, this, false);
		}
	}

	// Token: 0x04002350 RID: 9040
	public static ListHashSet<global::Stocking> stockings;
}
