using System;
using Rust;
using UnityEngine;

// Token: 0x0200034B RID: 843
public class CookingWorkbench : global::MixingTable
{
	// Token: 0x06003401 RID: 13313 RVA: 0x0014E2BC File Offset: 0x0014C4BC
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && next.HasFlag(global::BaseEntity.Flags.On) != old.HasFlag(global::BaseEntity.Flags.On))
		{
			string text;
			if (!(this.currentRecipe != null))
			{
				global::ItemDefinition currentProductionItem = this.currentProductionItem;
				text = ((currentProductionItem != null) ? currentProductionItem.shortname : null);
			}
			else
			{
				text = this.currentRecipe.ProducedItem.shortname;
			}
			string text2 = text;
			if (string.IsNullOrEmpty(text2))
			{
				return;
			}
			bool flag = this.GetChildBbq().IsOn();
			global::ItemDefinition[] array = this.ovenCookingFlagItems;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].shortname == text2)
				{
					base.SetFlag(global::BaseEntity.Flags.Reserved9, next.HasFlag(global::BaseEntity.Flags.On) || flag, false, true);
					return;
				}
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved10, next.HasFlag(global::BaseEntity.Flags.On), false, true);
		}
	}

	// Token: 0x06003402 RID: 13314 RVA: 0x0014E3B0 File Offset: 0x0014C5B0
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.SpawnOven();
	}

	// Token: 0x06003403 RID: 13315 RVA: 0x0014E3C4 File Offset: 0x0014C5C4
	private void SpawnOven()
	{
		if (this.GetChildBbq() != null)
		{
			return;
		}
		if (this.SubOvenPrefab.isValid)
		{
			global::BaseEntity baseEntity = base.gameManager.CreateEntity(this.SubOvenPrefab.resourcePath, this.SubOvenPosition.position, this.SubOvenPosition.rotation, true);
			baseEntity.SetParent(this, true, false);
			baseEntity.transform.localPosition = this.SubOvenPosition.localPosition;
			baseEntity.transform.localRotation = this.SubOvenPosition.localRotation;
			baseEntity.Spawn();
		}
	}

	// Token: 0x06003404 RID: 13316 RVA: 0x0014E454 File Offset: 0x0014C654
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnOven();
		}
	}

	// Token: 0x06003405 RID: 13317 RVA: 0x0014E46C File Offset: 0x0014C66C
	private global::CookingWorkbenchBbq GetChildBbq()
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::CookingWorkbenchBbq cookingWorkbenchBbq = baseEntity as global::CookingWorkbenchBbq;
			if (cookingWorkbenchBbq != null)
			{
				return cookingWorkbenchBbq;
			}
		}
		return null;
	}

	// Token: 0x06003406 RID: 13318 RVA: 0x0014E4C8 File Offset: 0x0014C6C8
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		global::CookingWorkbenchBbq childBbq = this.GetChildBbq();
		if (childBbq != null && childBbq.inventory != null && !childBbq.inventory.IsEmpty())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06003407 RID: 13319 RVA: 0x0014E524 File Offset: 0x0014C724
	internal override void DoServerDestroy()
	{
		global::CookingWorkbenchBbq childBbq = this.GetChildBbq();
		if (childBbq != null)
		{
			childBbq.DropItems(null);
			childBbq.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		base.DoServerDestroy();
	}

	// Token: 0x04001F11 RID: 7953
	public global::GameObjectRef SubOvenPrefab;

	// Token: 0x04001F12 RID: 7954
	public Transform SubOvenPosition;

	// Token: 0x04001F13 RID: 7955
	[Tooltip("The recipes that will set the OvenCooking flag (to play the oven effects)")]
	public global::ItemDefinition[] ovenCookingFlagItems;

	// Token: 0x04001F14 RID: 7956
	public const global::BaseEntity.Flags OvenCooking = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04001F15 RID: 7957
	public const global::BaseEntity.Flags MixingTea = global::BaseEntity.Flags.Reserved10;
}
