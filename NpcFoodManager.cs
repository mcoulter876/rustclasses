using System;
using System.Collections.Generic;
using ConVar;
using Spatial;
using UnityEngine;

// Token: 0x0200050B RID: 1291
public class NpcFoodManager : SingletonComponent<global::NpcFoodManager>, IServerComponent
{
	// Token: 0x06003C8E RID: 15502 RVA: 0x00172BEC File Offset: 0x00170DEC
	public bool Add(global::BaseEntity food)
	{
		if (!global::NpcFoodManager.IsFood(food))
		{
			return false;
		}
		if (!this.foodGrid.AddUnique(food, food.transform.position.x, food.transform.position.z))
		{
			if (ConVar.AI.logIssues)
			{
				Debug.LogWarning(string.Format("Failed to add food to grid: {0}_{1}", food.ShortPrefabName, food.net.ID));
			}
			return false;
		}
		return true;
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x00172C60 File Offset: 0x00170E60
	public void Move(global::BaseEntity food)
	{
		using (TimeWarning.New("NpcFoodManager.Move", 0))
		{
			if (global::NpcFoodManager.IsFood(food))
			{
				Vector3 position = food.transform.position;
				this.foodGrid.Move(food, position.x, position.z);
			}
		}
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x00172CC4 File Offset: 0x00170EC4
	public bool Contains(global::BaseEntity food)
	{
		return global::NpcFoodManager.IsFood(food) && this.foodGrid.Contains(food);
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x00172CDC File Offset: 0x00170EDC
	public bool Remove(global::BaseEntity food)
	{
		return global::NpcFoodManager.IsFood(food) && this.foodGrid.Remove(food);
	}

	// Token: 0x06003C92 RID: 15506 RVA: 0x00172CFC File Offset: 0x00170EFC
	public void GetFoodAround(Vector3 position, float range, List<global::BaseEntity> results)
	{
		using (TimeWarning.New("NpcFoodManager.GetFoodAround", 0))
		{
			if (this.foodGrid != null)
			{
				this.foodGrid.Query(position.x, position.z, range, results);
			}
		}
	}

	// Token: 0x06003C93 RID: 15507 RVA: 0x00172D54 File Offset: 0x00170F54
	public static bool IsFood(global::BaseEntity entity)
	{
		global::DroppedItem droppedItem = entity as global::DroppedItem;
		if (droppedItem != null)
		{
			return droppedItem.item != null && droppedItem.item.info.Traits.HasFlag(global::BaseEntity.TraitFlag.Meat);
		}
		return entity is global::BaseCorpse;
	}

	// Token: 0x06003C94 RID: 15508 RVA: 0x00172DA0 File Offset: 0x00170FA0
	public static bool IsFoodImmobile(global::BaseEntity entity)
	{
		global::DroppedItem droppedItem = entity as global::DroppedItem;
		if (droppedItem != null && droppedItem.IsSleeping)
		{
			return true;
		}
		global::BaseCorpse baseCorpse = entity as global::BaseCorpse;
		return baseCorpse != null && baseCorpse.IsSleeping;
	}

	// Token: 0x0400279A RID: 10138
	private const float worldSize = 8096f;

	// Token: 0x0400279B RID: 10139
	private const int cellSize = 32;

	// Token: 0x0400279C RID: 10140
	private Grid<global::BaseEntity> foodGrid = new Grid<global::BaseEntity>(32, 8096f);
}
