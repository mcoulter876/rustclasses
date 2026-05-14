using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000C41 RID: 3137
public class ItemModFoodSpoiling : global::ItemMod
{
	// Token: 0x06005BB7 RID: 23479 RVA: 0x00207A08 File Offset: 0x00205C08
	public override void OnItemCreated(global::Item item)
	{
		base.OnItemCreated(item);
		if (item.instanceData == null)
		{
			item.instanceData = Pool.Get<ProtoBuf.Item.InstanceData>();
			item.instanceData.dataFloat = 3600f * this.TotalSpoilTimeHours;
			item.instanceData.ShouldPool = false;
		}
		global::ItemModFoodSpoiling.foodSpoilItems.Add(item);
	}

	// Token: 0x06005BB8 RID: 23480 RVA: 0x00207A60 File Offset: 0x00205C60
	public override void OnRemove(global::Item item)
	{
		base.OnRemove(item);
		global::ItemModFoodSpoiling.foodSpoilItems.Remove(item);
	}

	// Token: 0x06005BB9 RID: 23481 RVA: 0x00207A74 File Offset: 0x00205C74
	public static void DeductTimeFromAll(TimeSpan span)
	{
		global::ItemModFoodSpoiling.foodSpoilItems.RunOnAll(delegate(global::Item foodItem)
		{
			global::ItemModFoodSpoiling.FoodSpoilingWorkQueue.DeductTimeFromFoodItem(foodItem, (float)span.TotalSeconds, true);
		});
	}

	// Token: 0x040049D9 RID: 18905
	public float TotalSpoilTimeHours = 12f;

	// Token: 0x040049DA RID: 18906
	public global::ItemDefinition SpoilItem;

	// Token: 0x040049DB RID: 18907
	public static global::ItemModFoodSpoiling.FoodSpoilingWorkQueue foodSpoilItems = new global::ItemModFoodSpoiling.FoodSpoilingWorkQueue();

	// Token: 0x02000C42 RID: 3138
	public class FoodSpoilingWorkQueue : PersistentObjectWorkQueue<global::Item>
	{
		// Token: 0x06005BBC RID: 23484 RVA: 0x00207AC4 File Offset: 0x00205CC4
		protected override void RunJob(global::Item foodItem)
		{
			float timeToApply = 0f;
			TimeSince ts;
			if (this.lastUpdated.TryGetValue(foodItem.uid, out ts))
			{
				timeToApply = ts;
				this.lastUpdated[foodItem.uid] = 0f;
			}
			else
			{
				this.lastUpdated.Add(foodItem.uid, 0f);
			}
			global::ItemModFoodSpoiling.FoodSpoilingWorkQueue.DeductTimeFromFoodItem(foodItem, timeToApply, false);
		}

		// Token: 0x06005BBD RID: 23485 RVA: 0x00207B34 File Offset: 0x00205D34
		private static bool CheckItemParent(global::ItemContainer container, int depth, out Vector3 pos)
		{
			if (container.playerOwner != null)
			{
				pos = container.playerOwner.transform.position;
				return true;
			}
			if (container.parent != null && container.parent.GetWorldEntity() != null)
			{
				pos = container.parent.GetWorldEntity().transform.position;
				return true;
			}
			if (container.parent != null && container.parent.parent != null && container.parent.parent != null && depth > 0)
			{
				return global::ItemModFoodSpoiling.FoodSpoilingWorkQueue.CheckItemParent(container.parent.parent, depth - 1, out pos);
			}
			pos = Vector3.zero;
			return false;
		}

		// Token: 0x06005BBE RID: 23486 RVA: 0x00207BE8 File Offset: 0x00205DE8
		private static bool GetWorldPositionForItem(global::Item item, out Vector3 pos)
		{
			pos = Vector3.zero;
			if (item.parent != null && global::ItemModFoodSpoiling.FoodSpoilingWorkQueue.CheckItemParent(item.parent, 4, out pos))
			{
				return true;
			}
			if (item.parent != null && item.parent.entityOwner != null)
			{
				pos = item.parent.entityOwner.transform.position;
				return true;
			}
			if (item.parent != null && item.parent.playerOwner != null)
			{
				pos = item.parent.playerOwner.transform.position;
				return true;
			}
			return false;
		}

		// Token: 0x06005BBF RID: 23487 RVA: 0x00207C8C File Offset: 0x00205E8C
		public static void DeductTimeFromFoodItem(global::Item foodItem, float timeToApply, bool setDirty)
		{
			if (foodItem.instanceData != null)
			{
				float dataFloat = foodItem.instanceData.dataFloat;
				float num = 1f;
				global::IFoodSpoilModifier foodSpoilModifier;
				if (foodItem.parent != null && foodItem.parent.entityOwner != null && foodItem.parent.entityOwner.TryGetComponent<global::IFoodSpoilModifier>(out foodSpoilModifier))
				{
					num = foodSpoilModifier.GetSpoilMultiplier(foodItem);
				}
				Vector3 worldPos;
				if (num > 0f && global::ItemModFoodSpoiling.FoodSpoilingWorkQueue.GetWorldPositionForItem(foodItem, out worldPos) && global::TerrainMeta.BiomeMap.GetBiome(worldPos, 8) > 0f)
				{
					num = 0f;
				}
				bool flag = num != 1f;
				if (foodItem.HasFlag(global::Item.Flag.Refrigerated) != flag)
				{
					foodItem.SetFlag(global::Item.Flag.Refrigerated, flag);
					foodItem.MarkDirty();
					if (foodItem.GetEntityOwner() != null)
					{
						foodItem.GetEntityOwner().SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					}
				}
				foodItem.instanceData.dataFloat -= timeToApply * num;
				if (foodItem.instanceData.dataFloat <= 0f && dataFloat > 0f)
				{
					int amount = foodItem.amount;
					global::ItemContainer parent = foodItem.parent;
					foodItem.RemoveFromContainer();
					global::Item item = global::ItemManager.Create(foodItem.info.GetComponent<global::ItemModFoodSpoiling>().SpoilItem, amount, 0UL, true);
					if (parent != null && !parent.GiveItem(item, null, global::GiveItemOptions.None))
					{
						if (parent.entityOwner != null)
						{
							item.Drop(parent.entityOwner.transform.position + Vector3.up * parent.entityOwner.bounds.size.y, Vector3.zero, default(Quaternion));
						}
						else
						{
							item.Remove(0f);
						}
					}
					else if (item.parent == null)
					{
						global::BaseEntity worldEntity = foodItem.GetWorldEntity();
						if (worldEntity != null)
						{
							item.Drop(worldEntity.transform.position, Vector3.zero, worldEntity.transform.rotation);
						}
						else
						{
							item.Remove(0f);
						}
					}
					foodItem.Remove(0f);
					global::ItemManager.DoRemoves(false);
					return;
				}
			}
			else if (setDirty)
			{
				foodItem.MarkDirty();
				if (foodItem.GetEntityOwner() != null)
				{
					foodItem.GetEntityOwner().SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}

		// Token: 0x040049DC RID: 18908
		private Dictionary<ItemId, TimeSince> lastUpdated = new Dictionary<ItemId, TimeSince>();
	}
}
