using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using ProtoBuf;

// Token: 0x02000F30 RID: 3888
public static class CheckItem
{
	// Token: 0x0600666A RID: 26218 RVA: 0x0024DB84 File Offset: 0x0024BD84
	private static void PrepareTestContainers()
	{
		if (global::CheckItem._testFromContainer == null)
		{
			global::CheckItem._testFromContainer = new global::ItemContainer();
		}
		if (global::CheckItem._testToContainer == null)
		{
			global::CheckItem._testToContainer = new global::ItemContainer();
		}
		global::CheckItem._testFromContainer.Clear();
		global::CheckItem._testToContainer.Clear();
	}

	// Token: 0x0600666B RID: 26219 RVA: 0x0024DBBC File Offset: 0x0024BDBC
	public static bool CanMoveToContainer(global::ItemContainer from, global::ItemContainer to)
	{
		global::CheckItem.PrepareTestContainers();
		if (from == null || to == null)
		{
			return false;
		}
		if (to.IsFull(false))
		{
			return false;
		}
		if (from.IsEmpty())
		{
			return false;
		}
		ProtoBuf.ItemContainer container = from.Save(false);
		global::CheckItem._testFromContainer.Load(container);
		foreach (global::Item item in from.itemList)
		{
			global::CheckItem._testFromContainer.AddItem(item.info, item.amount, item.skin, global::ItemContainer.LimitStack.Existing);
		}
		ProtoBuf.ItemContainer container2 = to.Save(false);
		global::CheckItem._testToContainer.Load(container2);
		foreach (global::Item item2 in to.itemList)
		{
			global::CheckItem._testToContainer.AddItem(item2.info, item2.amount, item2.skin, global::ItemContainer.LimitStack.Existing);
		}
		return global::CheckItem._testFromContainer.TryMoveAllItems(global::CheckItem._testToContainer);
	}

	// Token: 0x0600666C RID: 26220 RVA: 0x0024DCD8 File Offset: 0x0024BED8
	public static bool CanMoveToContainer(global::ItemContainer to, List<global::Item> items)
	{
		global::CheckItem.PrepareTestContainers();
		if (to == null)
		{
			return false;
		}
		if (to.IsFull(false))
		{
			return false;
		}
		ProtoBuf.ItemContainer container = to.Save(false);
		global::CheckItem._testToContainer.Load(container);
		bool result;
		using (PooledList<global::Item> pooledList = Pool.Get<PooledList<global::Item>>())
		{
			pooledList.AddRange(from item in to.itemList
			select global::ItemManager.Create(item.info, item.amount, item.skin, true));
			bool flag = true;
			using (List<global::Item>.Enumerator enumerator = pooledList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.MoveToContainer(global::CheckItem._testToContainer, -1, true, false, null, true))
					{
						flag = false;
						break;
					}
				}
			}
			int count = pooledList.Count;
			while (count-- > 0)
			{
				pooledList[count].Remove(0f);
			}
			result = flag;
		}
		return result;
	}

	// Token: 0x0600666D RID: 26221 RVA: 0x0024DDD8 File Offset: 0x0024BFD8
	public static bool CanFitSimple(global::ItemContainer to, List<global::Item> items)
	{
		if (to == null || items == null)
		{
			return false;
		}
		if (to.IsFull(false))
		{
			return false;
		}
		int num = to.capacity - to.itemList.Count;
		int count = items.Count;
		return num >= count;
	}

	// Token: 0x0600666E RID: 26222 RVA: 0x0024DE18 File Offset: 0x0024C018
	public static bool CanFitSimple(global::ItemContainer to, int numberOfSlots)
	{
		return to != null && !to.IsFull(false) && to.capacity - to.itemList.Count >= numberOfSlots;
	}

	// Token: 0x0600666F RID: 26223 RVA: 0x0024DE44 File Offset: 0x0024C044
	public static bool IsVirginItem(global::Item item)
	{
		return item.parent == null;
	}

	// Token: 0x06006670 RID: 26224 RVA: 0x0024DE50 File Offset: 0x0024C050
	public static bool IsInContainer(global::Item item)
	{
		return item.parent != null;
	}

	// Token: 0x040056AA RID: 22186
	private static global::ItemContainer _testFromContainer;

	// Token: 0x040056AB RID: 22187
	private static global::ItemContainer _testToContainer;
}
