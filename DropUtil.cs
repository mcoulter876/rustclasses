using System;
using ConVar;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000888 RID: 2184
public class DropUtil
{
	// Token: 0x06004A1E RID: 18974 RVA: 0x001B060C File Offset: 0x001AE80C
	public static void DropItems(global::ItemContainer container, Vector3 position)
	{
		if (!ConVar.Server.dropitems)
		{
			return;
		}
		if (container == null)
		{
			return;
		}
		if (container.itemList == null)
		{
			return;
		}
		if (Interface.CallHook("OnContainerDropItems", container) != null)
		{
			return;
		}
		float num = 0.25f;
		foreach (global::Item item in container.itemList.ToArray())
		{
			float num2 = UnityEngine.Random.Range(0f, 2f);
			item.RemoveFromContainer();
			global::BaseEntity baseEntity = item.CreateWorldObject(position + new Vector3(UnityEngine.Random.Range(-num, num), 1f, UnityEngine.Random.Range(-num, num)), default(Quaternion), null, 0U);
			if (baseEntity == null)
			{
				item.Remove(0f);
			}
			else
			{
				global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
				if (droppedItem != null && container.entityOwner is global::LootContainer)
				{
					droppedItem.DropReason = global::DroppedItem.DropReasonEnum.Loot;
				}
				if (num2 > 0f)
				{
					baseEntity.SetVelocity(new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(-1f, 1f)) * num2);
					baseEntity.SetAngularVelocity(new Vector3(UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-10f, 10f)) * num2);
				}
			}
		}
	}
}
