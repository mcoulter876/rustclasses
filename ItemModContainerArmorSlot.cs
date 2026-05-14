using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000C33 RID: 3123
public class ItemModContainerArmorSlot : global::ItemModContainer
{
	// Token: 0x06005B7D RID: 23421 RVA: 0x002067F0 File Offset: 0x002049F0
	public override void OnVirginItem(global::Item item, global::BasePlayer creatingPlayer)
	{
		if (!item.isServer)
		{
			return;
		}
		base.OnVirginItem(item, creatingPlayer);
		this.CreateForPlayer(item, creatingPlayer);
	}

	// Token: 0x06005B7E RID: 23422 RVA: 0x0020680C File Offset: 0x00204A0C
	private static int GetRandomSlotCount(float improveChance, int min, int max)
	{
		float num = UnityEngine.Random.Range(0f, 1f - improveChance);
		int num2 = 0;
		if (num <= 0.5f || improveChance > 0f)
		{
			num2 = min;
			int num3 = 0;
			while (num3 < max - min && num <= global::ItemModContainerArmorSlot.RollChances[Mathf.Clamp(num3, 0, global::ItemModContainerArmorSlot.RollChances.Length)])
			{
				num2++;
				num3++;
			}
		}
		return num2;
	}

	// Token: 0x06005B7F RID: 23423 RVA: 0x0020686C File Offset: 0x00204A6C
	public void CreateForPlayer(global::Item item, global::BasePlayer player)
	{
		if (player == null && this.CraftedItemsOnly)
		{
			return;
		}
		int cap = 0;
		if (player != null)
		{
			cap = global::ItemModContainerArmorSlot.GetRandomSlotCount(Mathf.Clamp01(player.modifiers.GetValue(global::Modifier.ModifierType.Crafting_Quality, 0f)), this.MinSlots, this.MaxSlots);
		}
		this.CreateAtCapacity(cap, item);
	}

	// Token: 0x06005B80 RID: 23424 RVA: 0x002068C8 File Offset: 0x00204AC8
	public void SetSlotAmount(global::Item item, int amount)
	{
		if (item.contents != null)
		{
			item.contents.capacity = amount;
			item.MarkDirty();
			return;
		}
		this.CreateAtCapacity(amount, item);
	}

	// Token: 0x06005B81 RID: 23425 RVA: 0x002068F0 File Offset: 0x00204AF0
	public void CreateAtCapacity(int cap, global::Item item)
	{
		this.capacity = cap;
		if (this.capacity == 0)
		{
			return;
		}
		base.CreateContents(item);
		if (item != null && item.contents != null)
		{
			item.contents.canAcceptItem = new Func<global::Item, int, bool>(this.CanAcceptArmorItem);
		}
	}

	// Token: 0x06005B82 RID: 23426 RVA: 0x0020692C File Offset: 0x00204B2C
	public override void OnItemCreated(global::Item item)
	{
		if (this.capacity > 0 && item != null && item.contents != null)
		{
			item.contents.canAcceptItem = new Func<global::Item, int, bool>(this.CanAcceptArmorItem);
		}
	}

	// Token: 0x06005B83 RID: 23427 RVA: 0x0020695C File Offset: 0x00204B5C
	protected bool CanAcceptArmorItem(global::Item item, int count)
	{
		return item != null && !(item.info == null) && !(item.info.GetComponent<global::ItemModArmorInsert>() == null);
	}

	// Token: 0x06005B84 RID: 23428 RVA: 0x00206988 File Offset: 0x00204B88
	public float TotalSpeedReduction(global::Item item)
	{
		if (item == null)
		{
			return 0f;
		}
		if (item.contents == null)
		{
			return 0f;
		}
		if (item.contents.itemList == null)
		{
			return 0f;
		}
		float num = 0f;
		using (List<global::Item>.Enumerator enumerator = item.contents.itemList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::ItemModArmorInsert itemModArmorInsert;
				if (enumerator.Current.info.TryGetComponent<global::ItemModArmorInsert>(out itemModArmorInsert))
				{
					num += itemModArmorInsert.SpeedReduction;
				}
			}
		}
		return num;
	}

	// Token: 0x06005B85 RID: 23429 RVA: 0x00206A20 File Offset: 0x00204C20
	public float GetProtection(global::Item item, Rust.DamageType damageType)
	{
		if (item == null)
		{
			return 0f;
		}
		if (item.contents == null)
		{
			return 0f;
		}
		if (item.contents.itemList == null)
		{
			return 0f;
		}
		float num = 0f;
		using (List<global::Item>.Enumerator enumerator = item.contents.itemList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::ItemModArmorInsert itemModArmorInsert;
				if (enumerator.Current.info.TryGetComponent<global::ItemModArmorInsert>(out itemModArmorInsert))
				{
					num += itemModArmorInsert.protectionProperties.amounts[(int)damageType];
				}
			}
		}
		return num;
	}

	// Token: 0x06005B86 RID: 23430 RVA: 0x00206AC0 File Offset: 0x00204CC0
	public void CollectProtection(global::Item item, global::ProtectionProperties protection)
	{
		if (item == null)
		{
			return;
		}
		if (item.contents == null)
		{
			return;
		}
		if (protection == null)
		{
			return;
		}
		using (List<global::Item>.Enumerator enumerator = item.contents.itemList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::ItemModArmorInsert itemModArmorInsert;
				if (enumerator.Current.info.TryGetComponent<global::ItemModArmorInsert>(out itemModArmorInsert) && !(itemModArmorInsert.protectionProperties == null))
				{
					protection.Add(itemModArmorInsert.protectionProperties, 1f);
				}
			}
		}
	}

	// Token: 0x040049A7 RID: 18855
	public int MinSlots;

	// Token: 0x040049A8 RID: 18856
	public int MaxSlots = 3;

	// Token: 0x040049A9 RID: 18857
	public bool CraftedItemsOnly = true;

	// Token: 0x040049AA RID: 18858
	private static float[] RollChances = new float[]
	{
		0.25f,
		0.1f,
		0.05f
	};
}
