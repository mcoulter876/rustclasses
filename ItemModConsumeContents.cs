using System;

// Token: 0x02000C31 RID: 3121
public class ItemModConsumeContents : global::ItemMod
{
	// Token: 0x06005B71 RID: 23409 RVA: 0x0020636C File Offset: 0x0020456C
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		foreach (global::Item item2 in item.contents.itemList)
		{
			global::ItemModConsume component = item2.info.GetComponent<global::ItemModConsume>();
			if (!(component == null) && component.CanDoAction(item2, player))
			{
				component.DoAction(item2, player);
				global::ItemContainer contents = item.contents;
				if (contents == null)
				{
					break;
				}
				Action<global::Item, int> onItemRemovedFromStack = contents.onItemRemovedFromStack;
				if (onItemRemovedFromStack == null)
				{
					break;
				}
				onItemRemovedFromStack(item2, 0);
				break;
			}
		}
	}

	// Token: 0x06005B72 RID: 23410 RVA: 0x00206404 File Offset: 0x00204604
	public override bool CanDoAction(global::Item item, global::BasePlayer player)
	{
		if (!player.metabolism.CanConsume())
		{
			return false;
		}
		if (item.contents == null)
		{
			return false;
		}
		foreach (global::Item item2 in item.contents.itemList)
		{
			global::ItemModConsume component = item2.info.GetComponent<global::ItemModConsume>();
			if (!(component == null) && component.CanDoAction(item2, player))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04004994 RID: 18836
	public global::GameObjectRef consumeEffect;
}
