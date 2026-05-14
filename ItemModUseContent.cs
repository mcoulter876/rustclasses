using System;

// Token: 0x02000C67 RID: 3175
public class ItemModUseContent : global::ItemMod
{
	// Token: 0x06005C17 RID: 23575 RVA: 0x002099EC File Offset: 0x00207BEC
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		if (item.contents == null)
		{
			return;
		}
		if (item.contents.itemList.Count == 0)
		{
			return;
		}
		item.contents.itemList[0].UseItem(this.amountToConsume);
	}

	// Token: 0x04004A5D RID: 19037
	public int amountToConsume = 1;
}
