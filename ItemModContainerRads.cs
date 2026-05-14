using System;

// Token: 0x02000C34 RID: 3124
public class ItemModContainerRads : global::ItemModContainer
{
	// Token: 0x06005B89 RID: 23433 RVA: 0x00206B84 File Offset: 0x00204D84
	public override void OnItemCreated(global::Item item)
	{
		base.OnItemCreated(item);
		if (item != null && item.contents != null)
		{
			this.CountRads(item.contents, false);
			global::ItemContainer contents = item.contents;
			contents.onItemParentChanged = (Action<global::Item, global::Item>)Delegate.Combine(contents.onItemParentChanged, new Action<global::Item, global::Item>(this.OnItemParentChanged));
			global::ItemContainer contents2 = item.contents;
			contents2.onItemRadiationChanged = (Action<global::Item, float>)Delegate.Combine(contents2.onItemRadiationChanged, new Action<global::Item, float>(this.OnItemRadiationChanged));
			global::ItemContainer contents3 = item.contents;
			contents3.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(contents3.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
			global::ItemContainer contents4 = item.contents;
			contents4.onItemAddedToStack = (Action<global::Item, int>)Delegate.Combine(contents4.onItemAddedToStack, new Action<global::Item, int>(this.OnItemAddedToStack));
			global::ItemContainer contents5 = item.contents;
			contents5.onItemRemovedFromStack = (Action<global::Item, int>)Delegate.Combine(contents5.onItemRemovedFromStack, new Action<global::Item, int>(this.OnItemRemovedFromStack));
		}
	}

	// Token: 0x06005B8A RID: 23434 RVA: 0x00206C7C File Offset: 0x00204E7C
	public override void OnRemove(global::Item item)
	{
		base.OnRemove(item);
		if (item != null && item.contents != null)
		{
			global::ItemContainer contents = item.contents;
			contents.onItemParentChanged = (Action<global::Item, global::Item>)Delegate.Remove(contents.onItemParentChanged, new Action<global::Item, global::Item>(this.OnItemParentChanged));
			global::ItemContainer contents2 = item.contents;
			contents2.onItemRadiationChanged = (Action<global::Item, float>)Delegate.Remove(contents2.onItemRadiationChanged, new Action<global::Item, float>(this.OnItemRadiationChanged));
			global::ItemContainer contents3 = item.contents;
			contents3.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Remove(contents3.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
			global::ItemContainer contents4 = item.contents;
			contents4.onItemAddedToStack = (Action<global::Item, int>)Delegate.Remove(contents4.onItemAddedToStack, new Action<global::Item, int>(this.OnItemAddedToStack));
			global::ItemContainer contents5 = item.contents;
			contents5.onItemRemovedFromStack = (Action<global::Item, int>)Delegate.Remove(contents5.onItemRemovedFromStack, new Action<global::Item, int>(this.OnItemRemovedFromStack));
		}
	}

	// Token: 0x06005B8B RID: 23435 RVA: 0x00206D64 File Offset: 0x00204F64
	public override void OnParentChanged(global::Item item)
	{
		this.ProcessRadCountFromParent(item, false);
	}

	// Token: 0x06005B8C RID: 23436 RVA: 0x00206D70 File Offset: 0x00204F70
	private void OnItemParentChanged(global::Item parent, global::Item child)
	{
		this.ProcessRadCountFromParent(parent, false);
	}

	// Token: 0x06005B8D RID: 23437 RVA: 0x00206D7C File Offset: 0x00204F7C
	private void OnItemRadiationChanged(global::Item item, float rads)
	{
		this.ProcessRadCountFromChild(item);
	}

	// Token: 0x06005B8E RID: 23438 RVA: 0x00206D88 File Offset: 0x00204F88
	private void OnItemAddedRemoved(global::Item childItem, bool added)
	{
		if (childItem == null)
		{
			return;
		}
		this.ProcessRadCountFromChild(childItem);
	}

	// Token: 0x06005B8F RID: 23439 RVA: 0x00206D98 File Offset: 0x00204F98
	private void OnItemRemovedFromStack(global::Item childItem, int amount)
	{
		this.ProcessRadCountFromChild(childItem);
	}

	// Token: 0x06005B90 RID: 23440 RVA: 0x00206DA4 File Offset: 0x00204FA4
	private void OnItemAddedToStack(global::Item childItem, int amount)
	{
		this.ProcessRadCountFromChild(childItem);
	}

	// Token: 0x06005B91 RID: 23441 RVA: 0x00206DB0 File Offset: 0x00204FB0
	private void ProcessRadCountFromChild(global::Item childItem)
	{
		global::ItemContainer parent = childItem.parent;
		if (parent == null)
		{
			return;
		}
		this.CountRads(parent, false);
	}

	// Token: 0x06005B92 RID: 23442 RVA: 0x00206DD0 File Offset: 0x00204FD0
	private void ProcessRadCountFromParent(global::Item item, bool skipEvent = false)
	{
		global::ItemContainer contents = item.contents;
		if (contents == null)
		{
			return;
		}
		this.CountRads(contents, skipEvent);
	}

	// Token: 0x06005B93 RID: 23443 RVA: 0x00206DF0 File Offset: 0x00204FF0
	private void CountRads(global::ItemContainer container, bool skipEvent = false)
	{
		global::Item parent = container.parent;
		if (((container != null) ? container.itemList : null) == null)
		{
			return;
		}
		if (container.itemList.Count == 0)
		{
			parent.radioactivity = 0f;
			if (!skipEvent)
			{
				global::ItemContainer parent2 = parent.parent;
				if (parent2 == null)
				{
					return;
				}
				Action<global::Item, float> onItemRadiationChanged = parent2.onItemRadiationChanged;
				if (onItemRadiationChanged == null)
				{
					return;
				}
				onItemRadiationChanged(parent, 0f);
			}
			return;
		}
		if (container.itemList[0] == null)
		{
			return;
		}
		float num = 0f;
		foreach (global::Item item in container.itemList)
		{
			num += (float)item.amount * item.radioactivity;
		}
		if (parent == null)
		{
			return;
		}
		if (num > 0f)
		{
			if (!parent.HasFlag(global::Item.Flag.Radioactive))
			{
				parent.SetFlag(global::Item.Flag.Radioactive, true);
			}
		}
		else if (parent.HasFlag(global::Item.Flag.Radioactive))
		{
			parent.SetFlag(global::Item.Flag.Radioactive, false);
		}
		parent.radioactivity = num;
		if (parent.parent != null && !skipEvent)
		{
			Action<global::Item, float> onItemRadiationChanged2 = parent.parent.onItemRadiationChanged;
			if (onItemRadiationChanged2 == null)
			{
				return;
			}
			onItemRadiationChanged2(parent, num);
		}
	}
}
