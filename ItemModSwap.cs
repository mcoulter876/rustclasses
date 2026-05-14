using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000C64 RID: 3172
public class ItemModSwap : global::ItemMod
{
	// Token: 0x06005C0B RID: 23563 RVA: 0x00209408 File Offset: 0x00207608
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		if (item.amount < 1 && this.RandomWeights.Count == 0 && this.RandomOptions.Count == 0)
		{
			return;
		}
		foreach (global::ItemAmount itemAmount in this.becomeItem)
		{
			if (itemAmount.itemDef.IsAllowed(EraRestriction.Default))
			{
				this.SpawnItem(itemAmount, player, item.parent, true);
			}
		}
		if (this.RandomOptions.Count > 0)
		{
			List<global::ItemAmount> list = null;
			List<float> list2 = null;
			List<global::ItemAmount> options = this.RandomOptions;
			List<float> weights = this.RandomWeights;
			if (ConVar.Server.Era != Era.None)
			{
				list = Facepunch.Pool.Get<List<global::ItemAmount>>();
				list2 = Facepunch.Pool.Get<List<float>>();
				options = list;
				if (this.RandomWeights.Count != 0 && this.RandomWeights.Count == this.RandomOptions.Count)
				{
					weights = list2;
				}
				for (int j = 0; j < this.RandomOptions.Count; j++)
				{
					global::ItemAmount itemAmount2 = this.RandomOptions[j];
					if (itemAmount2.itemDef.IsAllowed(EraRestriction.Default))
					{
						if (j < this.RandomWeights.Count)
						{
							list2.Add((float)this.RandomWeights.Count);
						}
						list.Add(itemAmount2);
					}
				}
			}
			global::ItemAmount itemAmount3 = (this.RandomWeights.Count == 0 || this.RandomWeights.Count != this.RandomOptions.Count) ? this.PickRandomChoice(options) : this.PickWeightedRandomChoice(options, weights);
			if (itemAmount3 != null)
			{
				this.SpawnItem(itemAmount3, player, item.parent, false);
			}
			if (list != null)
			{
				Facepunch.Pool.FreeUnmanaged<global::ItemAmount>(ref list);
			}
			if (list2 != null)
			{
				Facepunch.Pool.FreeUnmanaged<float>(ref list2);
			}
		}
		if (this.sendPlayerDropNotification)
		{
			player.Command("note.inv", new object[]
			{
				item.info.itemid,
				-1
			});
		}
		if (this.actionEffect.isValid)
		{
			global::Effect.server.Run(this.actionEffect.resourcePath, player.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		item.UseItem(1);
	}

	// Token: 0x06005C0C RID: 23564 RVA: 0x0020960C File Offset: 0x0020780C
	private void SpawnItem(global::ItemAmount itemAmount, global::BasePlayer player, global::ItemContainer container, bool allowTeaBonus)
	{
		float num = 1f;
		if (this.ApplyHarvestingTea && itemAmount.amount > 1f && allowTeaBonus)
		{
			num += player.modifiers.GetValue(global::Modifier.ModifierType.Harvesting, 0f);
		}
		global::Item item = global::ItemManager.Create(itemAmount.itemDef, (int)(itemAmount.amount * num), 0UL, true);
		if (item == null)
		{
			return;
		}
		if (this.OwnershipPhrase != null && !string.IsNullOrEmpty(this.OwnershipPhrase.token))
		{
			item.SetItemOwnership(player, this.OwnershipPhrase);
		}
		else
		{
			item.SetItemOwnership(player, global::ItemOwnershipPhrases.GenericPhrase);
		}
		this.AugmentItem(item);
		int num2 = 0;
		while (item.amount > item.MaxStackable() && num2 < 5)
		{
			global::Item item2 = item.SplitItem(item.MaxStackable());
			this.GiveOutItem(item2, player, container);
			num2++;
		}
		this.GiveOutItem(item, player, container);
	}

	// Token: 0x06005C0D RID: 23565 RVA: 0x002096E4 File Offset: 0x002078E4
	private void GiveOutItem(global::Item item, global::BasePlayer player, global::ItemContainer container)
	{
		if (!item.MoveToContainer(container, -1, true, false, null, true))
		{
			player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		}
		if (this.sendPlayerPickupNotification)
		{
			player.Command("note.inv", new object[]
			{
				item.info.itemid,
				item.amount
			});
		}
	}

	// Token: 0x06005C0E RID: 23566 RVA: 0x00209744 File Offset: 0x00207944
	protected virtual void AugmentItem(global::Item item)
	{
	}

	// Token: 0x06005C0F RID: 23567 RVA: 0x00209748 File Offset: 0x00207948
	private global::ItemAmount PickRandomChoice(List<global::ItemAmount> options)
	{
		int index = UnityEngine.Random.Range(0, options.Count);
		return options[index];
	}

	// Token: 0x06005C10 RID: 23568 RVA: 0x0020976C File Offset: 0x0020796C
	private global::ItemAmount PickWeightedRandomChoice(List<global::ItemAmount> options, List<float> weights)
	{
		float num = 0f;
		foreach (float num2 in weights)
		{
			num += num2;
		}
		float num3 = UnityEngine.Random.Range(0f, num);
		float num4 = 0f;
		for (int i = 0; i < options.Count; i++)
		{
			num4 += weights[i];
			if (num3 <= num4)
			{
				return options[i];
			}
		}
		return options[options.Count - 1];
	}

	// Token: 0x04004A49 RID: 19017
	public global::GameObjectRef actionEffect;

	// Token: 0x04004A4A RID: 19018
	public global::ItemAmount[] becomeItem;

	// Token: 0x04004A4B RID: 19019
	public bool sendPlayerPickupNotification;

	// Token: 0x04004A4C RID: 19020
	public bool sendPlayerDropNotification;

	// Token: 0x04004A4D RID: 19021
	public float xpScale = 1f;

	// Token: 0x04004A4E RID: 19022
	public List<global::ItemAmount> RandomOptions;

	// Token: 0x04004A4F RID: 19023
	public List<float> RandomWeights;

	// Token: 0x04004A50 RID: 19024
	public Translate.Phrase OwnershipPhrase;

	// Token: 0x04004A51 RID: 19025
	public bool ApplyHarvestingTea;
}
