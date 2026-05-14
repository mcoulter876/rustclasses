using System;
using System.Collections.Generic;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000460 RID: 1120
public class ItemModSetFrequency : global::ItemMod
{
	// Token: 0x060038C7 RID: 14535 RVA: 0x00162B08 File Offset: 0x00160D08
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		base.ServerCommand(item, command, player);
		if (command.Contains("SetFrequency"))
		{
			if (global::ItemModSetFrequency.itemsOnCooldown.Count > 0 && this.onlyFrequency)
			{
				for (int i = global::ItemModSetFrequency.itemsOnCooldown.Count - 1; i >= 0; i--)
				{
					if (global::ItemModSetFrequency.itemsOnCooldown[i].TargetItem == item && global::ItemModSetFrequency.itemsOnCooldown[i].TimeSinceEdit < 2f)
					{
						return;
					}
					if (global::ItemModSetFrequency.itemsOnCooldown[i].TimeSinceEdit > 2f)
					{
						global::ItemModSetFrequency.itemsOnCooldown.RemoveAt(i);
					}
				}
			}
			int num = 0;
			if (int.TryParse(command.Substring(command.IndexOf(":") + 1), out num))
			{
				global::BaseEntity heldEntity = item.GetHeldEntity();
				if (heldEntity != null)
				{
					global::Detonator detonator = heldEntity as global::Detonator;
					if (detonator != null)
					{
						detonator.ServerSetFrequency(player, num);
						goto IL_10D;
					}
				}
				item.instanceData.dataInt = num;
				if (this.loseConditionOnChange)
				{
					item.LoseCondition(item.maxCondition * 0.01f);
				}
				item.MarkDirty();
				IL_10D:
				if (this.onlyFrequency)
				{
					global::ItemModSetFrequency.itemsOnCooldown.Add(new global::ItemModSetFrequency.ItemTime
					{
						TargetItem = item,
						TimeSinceEdit = 0f
					});
				}
			}
			else
			{
				Debug.Log("Parse fuckup");
			}
		}
		if (!this.onlyFrequency)
		{
			if (command == "rf_on")
			{
				item.SetFlag(global::Item.Flag.IsOn, true);
				item.MarkDirty();
				return;
			}
			if (command == "rf_off")
			{
				item.instanceData.dataInt = this.defaultFrequency;
				item.SetFlag(global::Item.Flag.IsOn, false);
				item.MarkDirty();
			}
		}
	}

	// Token: 0x060038C8 RID: 14536 RVA: 0x00162CB4 File Offset: 0x00160EB4
	public override void OnItemCreated(global::Item item)
	{
		if (item.instanceData == null)
		{
			item.instanceData = new ProtoBuf.Item.InstanceData();
			item.instanceData.ShouldPool = false;
			item.instanceData.dataInt = this.defaultFrequency;
		}
	}

	// Token: 0x04002498 RID: 9368
	public static readonly Translate.Phrase RfOffTitle = new Translate.Phrase("rf_off", "Disable RF");

	// Token: 0x04002499 RID: 9369
	public static readonly Translate.Phrase RfOffDesc = new Translate.Phrase("rf_off_desc", " Disable detonation via RF");

	// Token: 0x0400249A RID: 9370
	public static readonly Translate.Phrase RfOnTitle = new Translate.Phrase("rf_on", "Enable RF");

	// Token: 0x0400249B RID: 9371
	public static readonly Translate.Phrase RfOnDesc = new Translate.Phrase("rf_on_desc", " Enable detonation via RF");

	// Token: 0x0400249C RID: 9372
	public global::GameObjectRef frequencyPanelPrefab;

	// Token: 0x0400249D RID: 9373
	public bool allowArmDisarm;

	// Token: 0x0400249E RID: 9374
	public bool onlyFrequency;

	// Token: 0x0400249F RID: 9375
	public int defaultFrequency = -1;

	// Token: 0x040024A0 RID: 9376
	public bool loseConditionOnChange;

	// Token: 0x040024A1 RID: 9377
	private static List<global::ItemModSetFrequency.ItemTime> itemsOnCooldown = new List<global::ItemModSetFrequency.ItemTime>();

	// Token: 0x02000461 RID: 1121
	private struct ItemTime
	{
		// Token: 0x040024A2 RID: 9378
		public global::Item TargetItem;

		// Token: 0x040024A3 RID: 9379
		public TimeSince TimeSinceEdit;
	}
}
