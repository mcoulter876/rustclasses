using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000BF3 RID: 3059
public class ItemCrafter : global::EntityComponent<global::BasePlayer>
{
	// Token: 0x060059F0 RID: 23024 RVA: 0x001FE218 File Offset: 0x001FC418
	public void AddContainer(global::ItemContainer container)
	{
		this.containers.Add(container);
	}

	// Token: 0x060059F1 RID: 23025 RVA: 0x001FE228 File Offset: 0x001FC428
	public static float GetScaledDuration(global::ItemBlueprint bp, float workbenchLevel, bool isInTutorial)
	{
		float num = workbenchLevel - (float)bp.GetWorkbenchLevel();
		if (isInTutorial)
		{
			return bp.GetCraftTime() * 0.25f;
		}
		if (num == 1f)
		{
			return bp.GetCraftTime() * 0.5f;
		}
		if (num >= 2f)
		{
			return bp.GetCraftTime() * 0.25f;
		}
		return bp.GetCraftTime();
	}

	// Token: 0x060059F2 RID: 23026 RVA: 0x001FE280 File Offset: 0x001FC480
	public void ServerUpdate(float delta)
	{
		if (this.queue.Count == 0)
		{
			return;
		}
		global::ItemCraftTask value = this.queue.First.Value;
		if (value.cancelled)
		{
			this.owner.Command("note.craft_done", new object[]
			{
				value.taskUID,
				0
			});
			this.queue.RemoveFirst();
			return;
		}
		float currentCraftLevel = this.owner.currentCraftLevel;
		if (value.endTime > UnityEngine.Time.realtimeSinceStartup)
		{
			return;
		}
		if (value.endTime == 0f)
		{
			float scaledDuration = global::ItemCrafter.GetScaledDuration(value.blueprint, currentCraftLevel, this.owner.IsInTutorial);
			value.endTime = UnityEngine.Time.realtimeSinceStartup + scaledDuration;
			value.workbenchEntity = this.owner.GetCachedCraftLevelWorkbench();
			if (this.owner != null)
			{
				this.owner.Command("note.craft_start", new object[]
				{
					value.taskUID,
					scaledDuration,
					value.amount
				});
				if (this.owner.IsAdmin && ConVar.Craft.instant)
				{
					value.endTime = UnityEngine.Time.realtimeSinceStartup + 1f;
				}
			}
			return;
		}
		this.FinishCrafting(value);
		if (value.amount <= 0)
		{
			this.queue.RemoveFirst();
			return;
		}
		value.endTime = 0f;
	}

	// Token: 0x060059F3 RID: 23027 RVA: 0x001FE3E4 File Offset: 0x001FC5E4
	private void CollectIngredient(int item, int amount, List<global::Item> collect, bool takeBroken = true)
	{
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			amount -= itemContainer.Take(collect, item, amount, takeBroken);
			if (amount <= 0)
			{
				break;
			}
		}
	}

	// Token: 0x060059F4 RID: 23028 RVA: 0x001FE448 File Offset: 0x001FC648
	private void CollectIngredients(global::ItemBlueprint bp, global::ItemCraftTask task, int amount = 1, global::BasePlayer player = null, bool takeBroken = true)
	{
		if (Interface.CallHook("OnIngredientsCollect", this, bp, task, amount, player, takeBroken) != null)
		{
			return;
		}
		List<global::Item> list = new List<global::Item>();
		foreach (global::ItemAmount itemAmount in bp.GetIngredients())
		{
			this.CollectIngredient(itemAmount.itemid, (int)itemAmount.amount * amount, list, takeBroken);
		}
		foreach (global::Item item in list)
		{
			item.CollectedForCrafting(player);
		}
		task.takenItems = list;
	}

	// Token: 0x060059F5 RID: 23029 RVA: 0x001FE518 File Offset: 0x001FC718
	public bool CraftItem(global::ItemBlueprint bp, global::BasePlayer owner, ProtoBuf.Item.InstanceData instanceData = null, int amount = 1, int skinID = 0, global::Item fromTempBlueprint = null, bool free = false)
	{
		if (owner != null && (owner.IsTransferring() || owner.IsSleeping()))
		{
			return false;
		}
		if (!this.CanCraft(bp, amount, free))
		{
			return false;
		}
		this.taskUID++;
		global::ItemCraftTask itemCraftTask = Facepunch.Pool.Get<global::ItemCraftTask>();
		itemCraftTask.blueprint = bp;
		if (!free)
		{
			this.CollectIngredients(bp, itemCraftTask, amount, owner, false);
		}
		itemCraftTask.endTime = 0f;
		itemCraftTask.taskUID = this.taskUID;
		itemCraftTask.instanceData = instanceData;
		if (itemCraftTask.instanceData != null)
		{
			itemCraftTask.instanceData.ShouldPool = false;
		}
		itemCraftTask.amount = amount;
		itemCraftTask.skinID = skinID;
		if (fromTempBlueprint != null && itemCraftTask.takenItems != null)
		{
			fromTempBlueprint.RemoveFromContainer();
			itemCraftTask.takenItems.Add(fromTempBlueprint);
			itemCraftTask.conditionScale = 0.5f;
		}
		object obj = Interface.CallHook("OnItemCraft", itemCraftTask, owner, fromTempBlueprint);
		if (obj is bool)
		{
			if (fromTempBlueprint != null && itemCraftTask.instanceData != null)
			{
				fromTempBlueprint.instanceData = itemCraftTask.instanceData;
			}
			return (bool)obj;
		}
		this.queue.AddLast(itemCraftTask);
		if (owner != null)
		{
			owner.Command("note.craft_add", new object[]
			{
				itemCraftTask.taskUID,
				itemCraftTask.blueprint.targetItem.itemid,
				amount,
				itemCraftTask.skinID
			});
		}
		return true;
	}

	// Token: 0x060059F6 RID: 23030 RVA: 0x001FE684 File Offset: 0x001FC884
	public void FinishCrafting(global::ItemCraftTask task)
	{
		task.amount--;
		task.numCrafted++;
		ulong skin = global::ItemDefinition.FindSkin(task.blueprint.targetItem.itemid, task.skinID);
		global::Item item3 = global::ItemManager.CreateByItemID(task.blueprint.targetItem.itemid, 1, skin);
		item3.amount = task.blueprint.amountToCreate;
		int amount = item3.amount;
		float currentCraftLevel = this.owner.currentCraftLevel;
		bool inSafezone = this.owner.InSafeZone();
		if (item3.hasCondition && task.conditionScale != 1f)
		{
			item3.maxCondition *= task.conditionScale;
			item3.condition = item3.maxCondition;
		}
		item3.OnVirginSpawn(this.owner);
		item3.SetItemOwnership(this.owner, global::ItemOwnershipPhrases.CraftedPhrase);
		foreach (global::ItemAmount itemAmount in task.blueprint.GetIngredients())
		{
			int num = (int)itemAmount.amount;
			if (task.takenItems != null)
			{
				foreach (global::Item item2 in task.takenItems)
				{
					if (item2.info == itemAmount.itemDef)
					{
						int num2 = Mathf.Min(item2.amount, num);
						Facepunch.Rust.Analytics.Azure.OnCraftMaterialConsumed(item2.info.shortname, num, base.baseEntity, task.workbenchEntity, inSafezone, item3.info.shortname);
						item2.UseItem(num);
						num -= num2;
					}
					if (num <= 0)
					{
						break;
					}
				}
			}
		}
		List<global::Item> takenItems = task.takenItems;
		if (takenItems != null)
		{
			takenItems.RemoveAll((global::Item item) => item.amount == 0);
		}
		Facepunch.Rust.Analytics.Azure.OnCraftItem(item3.info.shortname, item3.amount, base.baseEntity, task.workbenchEntity, inSafezone, item3.skin);
		this.owner.Command("note.craft_done", new object[]
		{
			task.taskUID,
			1,
			task.amount
		});
		Interface.CallHook("OnItemCraftFinished", task, item3, this);
		if (task.instanceData != null)
		{
			item3.instanceData = task.instanceData;
		}
		if (!string.IsNullOrEmpty(task.blueprint.UnlockAchievment))
		{
			this.owner.GiveAchievement(task.blueprint.UnlockAchievment, false);
		}
		this.owner.ProcessMissionEvent(global::BaseMission.MissionEventType.CRAFT_ITEM, item3.info.itemid, (float)amount);
		if (this.owner.inventory.GiveItem(item3, null, global::GiveItemOptions.None))
		{
			this.owner.Command("note.inv", new object[]
			{
				item3.info.itemid,
				amount
			});
			return;
		}
		global::ItemContainer itemContainer = this.containers.First<global::ItemContainer>();
		this.owner.Command("note.inv", new object[]
		{
			item3.info.itemid,
			amount
		});
		this.owner.Command("note.inv", new object[]
		{
			item3.info.itemid,
			-item3.amount
		});
		item3.Drop(itemContainer.dropPosition, itemContainer.dropVelocity, default(Quaternion));
	}

	// Token: 0x060059F7 RID: 23031 RVA: 0x001FEA40 File Offset: 0x001FCC40
	public bool CancelTask(int iID)
	{
		if (this.queue.Count == 0)
		{
			return false;
		}
		if (this.owner != null && this.owner.IsTransferring())
		{
			return false;
		}
		global::ItemCraftTask itemCraftTask = this.queue.FirstOrDefault((global::ItemCraftTask x) => x.taskUID == iID && !x.cancelled);
		if (itemCraftTask == null)
		{
			return false;
		}
		itemCraftTask.cancelled = true;
		if (this.owner == null)
		{
			return true;
		}
		Interface.CallHook("OnItemCraftCancelled", itemCraftTask, this);
		this.owner.Command("note.craft_done", new object[]
		{
			itemCraftTask.taskUID,
			0
		});
		if (itemCraftTask.takenItems != null && itemCraftTask.takenItems.Count > 0)
		{
			foreach (global::Item item in itemCraftTask.takenItems)
			{
				if (item != null && item.amount > 0)
				{
					if (item.IsBlueprint() && item.blueprintTargetDef == itemCraftTask.blueprint.targetItem)
					{
						item.UseItem(itemCraftTask.numCrafted);
					}
					if (item.amount > 0 && !item.MoveToContainer(this.owner.inventory.containerMain, -1, true, false, null, true))
					{
						item.Drop(this.owner.inventory.containerMain.dropPosition + UnityEngine.Random.value * Vector3.down + UnityEngine.Random.insideUnitSphere, this.owner.inventory.containerMain.dropVelocity, default(Quaternion));
						this.owner.Command("note.inv", new object[]
						{
							item.info.itemid,
							-item.amount
						});
					}
				}
			}
			itemCraftTask.takenItems.Clear();
		}
		return true;
	}

	// Token: 0x060059F8 RID: 23032 RVA: 0x001FEC68 File Offset: 0x001FCE68
	public bool CancelBlueprint(int itemid)
	{
		if (this.queue.Count == 0)
		{
			return false;
		}
		if (this.owner != null && this.owner.IsTransferring())
		{
			return false;
		}
		global::ItemCraftTask itemCraftTask = this.queue.FirstOrDefault((global::ItemCraftTask x) => x.blueprint.targetItem.itemid == itemid && !x.cancelled);
		return itemCraftTask != null && this.CancelTask(itemCraftTask.taskUID);
	}

	// Token: 0x060059F9 RID: 23033 RVA: 0x001FECD8 File Offset: 0x001FCED8
	public void CancelAll()
	{
		foreach (global::ItemCraftTask itemCraftTask in this.queue)
		{
			this.CancelTask(itemCraftTask.taskUID);
		}
	}

	// Token: 0x060059FA RID: 23034 RVA: 0x001FED34 File Offset: 0x001FCF34
	private bool DoesHaveOKConditionItem(int item, int iAmount = 1)
	{
		int num = 0;
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			num += itemContainer.GetOkConditionAmount(item, true);
		}
		return num >= iAmount;
	}

	// Token: 0x060059FB RID: 23035 RVA: 0x001FED94 File Offset: 0x001FCF94
	public bool DoesHaveUsableItem(int item, int iAmount)
	{
		int num = 0;
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			num += itemContainer.GetAmount(item, true);
		}
		return num >= iAmount;
	}

	// Token: 0x060059FC RID: 23036 RVA: 0x001FEDF4 File Offset: 0x001FCFF4
	public bool CanCraft(global::ItemBlueprint bp, int amount = 1, bool free = false)
	{
		if (!bp.targetItem.IsAllowed(EraRestriction.Craft))
		{
			return false;
		}
		if (base.baseEntity != null && base.baseEntity.IsRestrained)
		{
			global::Handcuffs restraintItem = base.baseEntity.Belt.GetRestraintItem();
			if (restraintItem != null && restraintItem.BlockCrafting)
			{
				return false;
			}
		}
		float num = (float)amount / (float)bp.targetItem.craftingStackable;
		foreach (global::ItemCraftTask itemCraftTask in this.queue)
		{
			if (!itemCraftTask.cancelled)
			{
				num += (float)itemCraftTask.amount / (float)itemCraftTask.blueprint.targetItem.craftingStackable;
			}
		}
		if (num > 8f)
		{
			return false;
		}
		object obj = Interface.CallHook("CanCraft", this, bp, amount, free);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (amount < 1 || amount > bp.targetItem.craftingStackable)
		{
			return false;
		}
		foreach (global::ItemAmount itemAmount in bp.GetIngredients())
		{
			if (!this.DoesHaveUsableItem(itemAmount.itemid, (int)itemAmount.amount * amount))
			{
				return false;
			}
			if (itemAmount.itemDef.condition.enabled && !this.DoesHaveOKConditionItem(itemAmount.itemid, (int)itemAmount.amount * amount))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060059FD RID: 23037 RVA: 0x001FEFA0 File Offset: 0x001FD1A0
	public bool CanCraft(global::ItemDefinition def, int amount = 1, bool free = false)
	{
		global::ItemBlueprint component = def.GetComponent<global::ItemBlueprint>();
		return this.CanCraft(component, amount, free);
	}

	// Token: 0x060059FE RID: 23038 RVA: 0x001FEFC4 File Offset: 0x001FD1C4
	public bool FastTrackTask(int taskID)
	{
		int taskID = taskID2;
		if (this.queue.Count == 0)
		{
			return false;
		}
		if (this.owner != null && this.owner.IsTransferring())
		{
			return false;
		}
		global::ItemCraftTask value = this.queue.First.Value;
		if (value == null)
		{
			return false;
		}
		global::ItemCraftTask itemCraftTask = this.queue.FirstOrDefault((global::ItemCraftTask x) => x.taskUID == taskID && !x.cancelled);
		if (itemCraftTask == null)
		{
			return false;
		}
		if (itemCraftTask == value)
		{
			return false;
		}
		object obj = Interface.CallHook("CanFastTrackCraftTask", this, itemCraftTask, taskID2);
		if (obj is bool)
		{
			return (bool)obj;
		}
		value.endTime = 0f;
		this.queue.Remove(itemCraftTask);
		this.queue.AddFirst(itemCraftTask);
		this.owner.Command("note.craft_fasttracked", new object[]
		{
			taskID
		});
		return true;
	}

	// Token: 0x060059FF RID: 23039 RVA: 0x001FF0B0 File Offset: 0x001FD2B0
	public ProtoBuf.ItemCrafter Save()
	{
		ProtoBuf.ItemCrafter itemCrafter = Facepunch.Pool.Get<ProtoBuf.ItemCrafter>();
		itemCrafter.queue = Facepunch.Pool.Get<List<ProtoBuf.ItemCrafter.Task>>();
		foreach (global::ItemCraftTask itemCraftTask in this.queue)
		{
			ProtoBuf.ItemCrafter.Task task = Facepunch.Pool.Get<ProtoBuf.ItemCrafter.Task>();
			task.itemID = itemCraftTask.blueprint.targetItem.itemid;
			task.remainingTime = ((itemCraftTask.endTime > 0f) ? (itemCraftTask.endTime - UnityEngine.Time.realtimeSinceStartup) : 0f);
			task.taskUID = itemCraftTask.taskUID;
			task.cancelled = itemCraftTask.cancelled;
			ProtoBuf.ItemCrafter.Task task2 = task;
			ProtoBuf.Item.InstanceData instanceData = itemCraftTask.instanceData;
			task2.instanceData = ((instanceData != null) ? instanceData.Copy() : null);
			task.amount = itemCraftTask.amount;
			task.skinID = itemCraftTask.skinID;
			task.takenItems = global::ItemCrafter.<Save>g__SaveItems|19_0(itemCraftTask.takenItems);
			task.numCrafted = itemCraftTask.numCrafted;
			task.conditionScale = itemCraftTask.conditionScale;
			task.workbenchEntity = (itemCraftTask.workbenchEntity.IsValid() ? itemCraftTask.workbenchEntity.net.ID : default(NetworkableId));
			itemCrafter.queue.Add(task);
		}
		return itemCrafter;
	}

	// Token: 0x06005A00 RID: 23040 RVA: 0x001FF210 File Offset: 0x001FD410
	public void Load(ProtoBuf.ItemCrafter proto)
	{
		if (((proto != null) ? proto.queue : null) != null)
		{
			this.queue.Clear();
			foreach (ProtoBuf.ItemCrafter.Task task in proto.queue)
			{
				global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(task.itemID);
				global::ItemBlueprint blueprint;
				if (itemDefinition == null || !itemDefinition.TryGetComponent<global::ItemBlueprint>(out blueprint))
				{
					Debug.LogWarning(string.Format("ItemCrafter has queue task for item ID {0}, but it was not found or has no blueprint. Skipping it", task.itemID));
				}
				else
				{
					global::ItemCraftTask itemCraftTask = Facepunch.Pool.Get<global::ItemCraftTask>();
					itemCraftTask.blueprint = blueprint;
					itemCraftTask.endTime = ((task.remainingTime > 0f) ? (UnityEngine.Time.realtimeSinceStartup + task.remainingTime) : 0f);
					itemCraftTask.taskUID = task.taskUID;
					itemCraftTask.cancelled = task.cancelled;
					global::ItemCraftTask itemCraftTask2 = itemCraftTask;
					ProtoBuf.Item.InstanceData instanceData = task.instanceData;
					itemCraftTask2.instanceData = ((instanceData != null) ? instanceData.Copy() : null);
					itemCraftTask.amount = task.amount;
					itemCraftTask.skinID = task.skinID;
					itemCraftTask.takenItems = global::ItemCrafter.<Load>g__LoadItems|20_0(task.takenItems);
					itemCraftTask.numCrafted = task.numCrafted;
					itemCraftTask.conditionScale = task.conditionScale;
					global::ItemCraftTask itemCraftTask3 = itemCraftTask;
					global::EntityRef<global::BaseEntity> entityRef = default(global::EntityRef<global::BaseEntity>);
					entityRef.uid = task.workbenchEntity;
					itemCraftTask3.workbenchEntity = entityRef.Get(true);
					this.queue.AddLast(itemCraftTask);
					this.taskUID = Mathf.Max(this.taskUID, itemCraftTask.taskUID);
				}
			}
		}
	}

	// Token: 0x06005A01 RID: 23041 RVA: 0x001FF3C4 File Offset: 0x001FD5C4
	public void SendToOwner()
	{
		if (!this.owner.IsValid() || !this.owner.IsConnected)
		{
			return;
		}
		foreach (global::ItemCraftTask itemCraftTask in this.queue)
		{
			this.owner.Command("note.craft_add", new object[]
			{
				itemCraftTask.taskUID,
				itemCraftTask.blueprint.targetItem.itemid,
				itemCraftTask.amount,
				itemCraftTask.skinID
			});
		}
	}

	// Token: 0x06005A03 RID: 23043 RVA: 0x001FF4A4 File Offset: 0x001FD6A4
	[CompilerGenerated]
	internal static List<ProtoBuf.Item> <Save>g__SaveItems|19_0(List<global::Item> items)
	{
		List<ProtoBuf.Item> list = Facepunch.Pool.Get<List<ProtoBuf.Item>>();
		if (items != null)
		{
			foreach (global::Item item in items)
			{
				list.Add(item.Save(true, true));
			}
		}
		return list;
	}

	// Token: 0x06005A04 RID: 23044 RVA: 0x001FF504 File Offset: 0x001FD704
	[CompilerGenerated]
	internal static List<global::Item> <Load>g__LoadItems|20_0(List<ProtoBuf.Item> itemProtos)
	{
		List<global::Item> list = new List<global::Item>();
		if (itemProtos != null)
		{
			foreach (ProtoBuf.Item load in itemProtos)
			{
				list.Add(global::ItemManager.Load(load, null, true));
			}
		}
		return list;
	}

	// Token: 0x04004836 RID: 18486
	public List<global::ItemContainer> containers = new List<global::ItemContainer>();

	// Token: 0x04004837 RID: 18487
	public LinkedList<global::ItemCraftTask> queue = new LinkedList<global::ItemCraftTask>();

	// Token: 0x04004838 RID: 18488
	public int taskUID;

	// Token: 0x04004839 RID: 18489
	[NonSerialized]
	public global::BasePlayer owner;
}
