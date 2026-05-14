using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000C6D RID: 3181
[Serializable]
public class ItemAmount : ISerializationCallbackReceiver
{
	// Token: 0x06005C2C RID: 23596 RVA: 0x0020A0AC File Offset: 0x002082AC
	public ItemAmount(global::ItemDefinition item = null, float amt = 0f)
	{
		this.itemDef = item;
		this.amount = amt;
		this.startAmount = this.amount;
	}

	// Token: 0x1700072D RID: 1837
	// (get) Token: 0x06005C2D RID: 23597 RVA: 0x0020A0D0 File Offset: 0x002082D0
	public int itemid
	{
		get
		{
			if (this.itemDef == null)
			{
				return 0;
			}
			return this.itemDef.itemid;
		}
	}

	// Token: 0x06005C2E RID: 23598 RVA: 0x0020A0F0 File Offset: 0x002082F0
	public virtual float GetAmount()
	{
		return this.amount;
	}

	// Token: 0x06005C2F RID: 23599 RVA: 0x0020A0F8 File Offset: 0x002082F8
	public virtual void OnAfterDeserialize()
	{
		this.startAmount = this.amount;
	}

	// Token: 0x06005C30 RID: 23600 RVA: 0x0020A108 File Offset: 0x00208308
	public virtual void OnBeforeSerialize()
	{
	}

	// Token: 0x06005C31 RID: 23601 RVA: 0x0020A10C File Offset: 0x0020830C
	public static ItemAmountList SerialiseList(List<global::ItemAmount> list)
	{
		ItemAmountList itemAmountList = Pool.Get<ItemAmountList>();
		itemAmountList.amount = Pool.Get<List<float>>();
		itemAmountList.itemID = Pool.Get<List<int>>();
		foreach (global::ItemAmount itemAmount in list)
		{
			itemAmountList.amount.Add(itemAmount.amount);
			itemAmountList.itemID.Add(itemAmount.itemid);
		}
		return itemAmountList;
	}

	// Token: 0x06005C32 RID: 23602 RVA: 0x0020A194 File Offset: 0x00208394
	public static void DeserialiseList(List<global::ItemAmount> target, ItemAmountList source)
	{
		target.Clear();
		if (source.amount.Count != source.itemID.Count)
		{
			return;
		}
		for (int i = 0; i < source.amount.Count; i++)
		{
			target.Add(new global::ItemAmount(global::ItemManager.FindItemDefinition(source.itemID[i]), source.amount[i]));
		}
	}

	// Token: 0x04004A95 RID: 19093
	[global::ItemSelector]
	public global::ItemDefinition itemDef;

	// Token: 0x04004A96 RID: 19094
	public float amount;

	// Token: 0x04004A97 RID: 19095
	[NonSerialized]
	public float startAmount;

	// Token: 0x04004A98 RID: 19096
	public bool ignoreInTutorial;

	// Token: 0x04004A99 RID: 19097
	public bool isBP;
}
