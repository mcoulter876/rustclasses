using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200023F RID: 575
public class MixingTable : global::StorageContainer
{
	// Token: 0x060025A2 RID: 9634 RVA: 0x000EB2A8 File Offset: 0x000E94A8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MixingTable.OnRpcMessage", 0))
		{
			if (rpc == 4291077201U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_FillInventoryForRecipe ");
				}
				using (TimeWarning.New("SV_FillInventoryForRecipe", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4291077201U, "SV_FillInventoryForRecipe", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4291077201U, "SV_FillInventoryForRecipe", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4291077201U, "SV_FillInventoryForRecipe", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_FillInventoryForRecipe(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_FillInventoryForRecipe", true);
					}
				}
				return true;
			}
			if (rpc == 4167839872U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SVSwitch ");
				}
				using (TimeWarning.New("SVSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4167839872U, "SVSwitch", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SVSwitch(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SVSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000EB600 File Offset: 0x000E9800
	// (set) Token: 0x060025A4 RID: 9636 RVA: 0x000EB608 File Offset: 0x000E9808
	public float RemainingMixTime { get; set; }

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x060025A5 RID: 9637 RVA: 0x000EB614 File Offset: 0x000E9814
	// (set) Token: 0x060025A6 RID: 9638 RVA: 0x000EB61C File Offset: 0x000E981C
	public float TotalMixTime { get; set; }

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000EB628 File Offset: 0x000E9828
	// (set) Token: 0x060025A8 RID: 9640 RVA: 0x000EB630 File Offset: 0x000E9830
	public int CookingItemId { get; private set; }

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x060025A9 RID: 9641 RVA: 0x000EB63C File Offset: 0x000E983C
	// (set) Token: 0x060025AA RID: 9642 RVA: 0x000EB644 File Offset: 0x000E9844
	public global::BasePlayer MixStartingPlayer { get; private set; }

	// Token: 0x060025AB RID: 9643 RVA: 0x000EB650 File Offset: 0x000E9850
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
		base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		global::RecipeDictionary.CacheRecipes(this.Recipes);
	}

	// Token: 0x060025AC RID: 9644 RVA: 0x000EB6B0 File Offset: 0x000E98B0
	private bool CanAcceptItem(global::Item item, int targetSlot)
	{
		if (item == null)
		{
			return false;
		}
		if (!this.OnlyAcceptValidIngredients)
		{
			return true;
		}
		if (this.GetItemWaterAmount(item) > 0)
		{
			item = item.contents.itemList[0];
		}
		return item.info == this.currentProductionItem || global::RecipeDictionary.ValidIngredientForARecipe(item, this.Recipes);
	}

	// Token: 0x060025AD RID: 9645 RVA: 0x000EB70C File Offset: 0x000E990C
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		if (base.IsOn())
		{
			this.StopMixing();
		}
	}

	// Token: 0x060025AE RID: 9646 RVA: 0x000EB724 File Offset: 0x000E9924
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void SV_FillInventoryForRecipe(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		int num = msg.read.Int32();
		if (num < 0 || num >= this.Recipes.AllRecipes.Count)
		{
			return;
		}
		global::Recipe recipe = this.Recipes.AllRecipes[num];
		if (recipe == null)
		{
			return;
		}
		int amount = msg.read.Int32();
		this.TryFillInventoryForRecipe(recipe, msg.player, amount);
	}

	// Token: 0x060025AF RID: 9647 RVA: 0x000EB79C File Offset: 0x000E999C
	private void TryFillInventoryForRecipe(global::Recipe recipe, global::BasePlayer player, int amount)
	{
		if (recipe == null || player == null)
		{
			return;
		}
		if (amount <= 0)
		{
			return;
		}
		global::Recipe matchingInventoryRecipe = this.GetMatchingInventoryRecipe(base.inventory);
		global::ItemContainer tableContainer = (matchingInventoryRecipe != recipe) ? base.inventory : null;
		if (!this.CanPlayerAffordRecipe(player, recipe, tableContainer, amount))
		{
			return;
		}
		if (matchingInventoryRecipe != recipe)
		{
			this.ReturnInventory(player);
		}
		int num = 0;
		foreach (global::Recipe.RecipeIngredient recipeIngredient in recipe.Ingredients)
		{
			global::Item slot = base.inventory.GetSlot(num);
			int num2 = (slot != null) ? slot.amount : 0;
			int ingredientCount = recipeIngredient.GetIngredientCount(recipe.ProducedItem);
			int num3 = ingredientCount * amount;
			int num4 = Mathf.Clamp(recipeIngredient.Ingredient.stackable - num2, 0, recipeIngredient.Ingredient.stackable);
			if (num3 > num4)
			{
				int num5 = num4 / ingredientCount;
				if (num5 < amount)
				{
					amount = num5;
				}
			}
			num++;
		}
		if (amount <= 0)
		{
			return;
		}
		num = 0;
		foreach (global::Recipe.RecipeIngredient recipeIngredient2 in recipe.Ingredients)
		{
			using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
			{
				int num6 = recipeIngredient2.GetIngredientCount(recipe.ProducedItem) * amount;
				if (player.inventory.Take(pooledList, recipeIngredient2.Ingredient.itemid, num6) >= num6)
				{
					foreach (global::Item item in pooledList)
					{
						if (!item.MoveToContainer(base.inventory, num, true, false, null, true))
						{
							player.inventory.GiveItem(item, null, global::GiveItemOptions.None);
						}
					}
				}
				num++;
			}
		}
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x060025B0 RID: 9648 RVA: 0x000EB980 File Offset: 0x000E9B80
	private void ReturnInventory(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null && !slot.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true) && !slot.MoveToContainer(player.inventory.containerBelt, -1, true, false, null, true))
			{
				Vector3 vPos = this.dropFromEyeLevel ? player.GetDropPosition() : base.inventory.dropPosition;
				Vector3 vVelocity = this.dropFromEyeLevel ? player.GetDropVelocity() : base.inventory.dropVelocity;
				slot.Drop(vPos, vVelocity, default(Quaternion));
			}
		}
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x060025B1 RID: 9649 RVA: 0x000EBA44 File Offset: 0x000E9C44
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void SVSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnMixingTableToggle", this, msg.player) != null)
		{
			return;
		}
		bool flag = msg.read.Bit();
		if (flag == base.IsOn())
		{
			return;
		}
		if (msg.player == null)
		{
			return;
		}
		if (flag)
		{
			this.StartMixing(msg.player);
			return;
		}
		this.StopMixing();
	}

	// Token: 0x060025B2 RID: 9650 RVA: 0x000EBAA4 File Offset: 0x000E9CA4
	public void StartMixing(global::BasePlayer player)
	{
		if (base.IsOn())
		{
			return;
		}
		if (!this.CanStartMixing(player))
		{
			return;
		}
		this.MixStartingPlayer = player;
		bool flag;
		List<global::Item> orderedContainerItems = this.GetOrderedContainerItems(base.inventory, out flag);
		int num;
		this.currentRecipe = global::RecipeDictionary.GetMatchingRecipeAndQuantity(this.Recipes, orderedContainerItems, out num);
		this.currentQuantity = num;
		if (this.currentRecipe == null || !flag)
		{
			return;
		}
		if (this.currentRecipe.RequiresBlueprint && this.currentRecipe.ProducedItem != null && !player.blueprints.HasUnlocked(this.currentRecipe.ProducedItem))
		{
			return;
		}
		if (base.isServer)
		{
			this.lastTickTimestamp = UnityEngine.Time.realtimeSinceStartup;
		}
		this.RemainingMixTime = this.currentRecipe.MixingDuration * (float)this.currentQuantity;
		this.TotalMixTime = this.RemainingMixTime;
		this.ReturnExcessItems(orderedContainerItems, player);
		if (this.RemainingMixTime == 0f)
		{
			this.ProduceItem(this.currentRecipe, this.currentQuantity);
			return;
		}
		base.InvokeRepeating(new Action(this.TickMix), 1f, 1f);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, false);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x060025B3 RID: 9651 RVA: 0x000EBBCC File Offset: 0x000E9DCC
	protected virtual bool CanStartMixing(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x060025B4 RID: 9652 RVA: 0x000EBBD0 File Offset: 0x000E9DD0
	public void StopMixing()
	{
		if (!base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
		this.currentRecipe = null;
		this.currentQuantity = 0;
		this.RemainingMixTime = 0f;
		base.CancelInvoke(new Action(this.TickMix));
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x000EBC24 File Offset: 0x000E9E24
	public void TickMix()
	{
		if (this.currentRecipe == null)
		{
			this.StopMixing();
			return;
		}
		if (base.isServer)
		{
			this.lastTickTimestamp = UnityEngine.Time.realtimeSinceStartup;
			this.RemainingMixTime -= 1f;
		}
		base.SendNetworkUpdateImmediate();
		if (this.RemainingMixTime <= 0f)
		{
			this.ProduceItem(this.currentRecipe, this.currentQuantity);
		}
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x000EBC90 File Offset: 0x000E9E90
	public void ProduceItem(global::Recipe recipe, int quantity)
	{
		this.pendingItemId = recipe.ProducedItem.itemid;
		this.StopMixing();
		this.ConsumeInventory(recipe, quantity);
		this.CreateRecipeItems(recipe, quantity);
		Interface.CallHook("OnMixingTableFinished", this, this.MixStartingPlayer, recipe, quantity);
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x000EBCE0 File Offset: 0x000E9EE0
	private void ConsumeInventory(global::Recipe recipe, int quantity)
	{
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item item = base.inventory.GetSlot(i);
			if (item != null)
			{
				if (this.GetItemWaterAmount(item) > 0)
				{
					item = item.contents.itemList[0];
				}
				int num = recipe.Ingredients[i].GetIngredientCount(recipe.ProducedItem) * quantity;
				if (num > 0)
				{
					string shortname = item.info.shortname;
					int amount = item.amount;
					global::BasePlayer mixStartingPlayer = this.MixStartingPlayer;
					bool inSafezone = false;
					global::ItemDefinition producedItem = recipe.ProducedItem;
					Facepunch.Rust.Analytics.Azure.OnCraftMaterialConsumed(shortname, amount, mixStartingPlayer, this, inSafezone, (producedItem != null) ? producedItem.shortname : null);
					item.UseItem(num);
				}
			}
		}
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x000EBD90 File Offset: 0x000E9F90
	private void ReturnExcessItems(List<global::Item> orderedContainerItems, global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (this.currentRecipe == null)
		{
			return;
		}
		if (orderedContainerItems == null)
		{
			return;
		}
		if (orderedContainerItems.Count != this.currentRecipe.Ingredients.Length)
		{
			return;
		}
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot == null)
			{
				break;
			}
			int num = slot.amount - this.currentRecipe.Ingredients[i].GetIngredientCount(this.currentRecipe.ProducedItem) * this.currentQuantity;
			if (num > 0)
			{
				global::Item item = slot.SplitItem(num);
				if (!item.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true) && !item.MoveToContainer(player.inventory.containerBelt, -1, true, false, null, true))
				{
					item.Drop(base.inventory.dropPosition, base.inventory.dropVelocity, default(Quaternion));
				}
			}
		}
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x000EBE98 File Offset: 0x000EA098
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (!added && item.info.itemid == this.pendingItemId)
		{
			this.pendingItemId = 0;
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x000EBEC8 File Offset: 0x000EA0C8
	protected virtual void CreateRecipeItems(global::Recipe recipe, int quantity)
	{
		if (recipe == null)
		{
			return;
		}
		if (recipe.ProducedItem == null)
		{
			return;
		}
		int num = quantity * recipe.ProducedItemCount;
		int stackable = recipe.ProducedItem.stackable;
		int num2 = Mathf.CeilToInt((float)num / (float)stackable);
		this.currentProductionItem = recipe.ProducedItem;
		for (int i = 0; i < num2; i++)
		{
			int num3 = (num > stackable) ? stackable : num;
			global::Item item = global::ItemManager.Create(recipe.ProducedItem, num3, 0UL, true);
			if (this.MixStartingPlayer != null && !this.MixStartingPlayer.IsDestroyed)
			{
				item.SetItemOwnership(this.MixStartingPlayer, global::ItemOwnershipPhrases.MixingTable);
			}
			Facepunch.Rust.Analytics.Azure.OnCraftItem(item.info.shortname, item.amount, this.MixStartingPlayer, this, false, 0UL);
			if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
			{
				item.Drop(base.inventory.dropPosition, base.inventory.dropVelocity, default(Quaternion));
			}
			num -= num3;
			if (num <= 0)
			{
				break;
			}
		}
		this.currentProductionItem = null;
	}

	// Token: 0x060025BB RID: 9659 RVA: 0x000EBFE4 File Offset: 0x000EA1E4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.mixingTable = Facepunch.Pool.Get<ProtoBuf.MixingTable>();
		info.msg.mixingTable.pendingItem = this.pendingItemId;
		if (info.forDisk)
		{
			info.msg.mixingTable.remainingMixTime = this.RemainingMixTime;
		}
		else
		{
			info.msg.mixingTable.remainingMixTime = this.RemainingMixTime - Mathf.Max(UnityEngine.Time.realtimeSinceStartup - this.lastTickTimestamp, 0f);
			info.msg.mixingTable.currentRecipe = ((this.currentRecipe != null && this.currentRecipe.ProducedItem != null) ? this.currentRecipe.ProducedItem.itemid : -1);
		}
		info.msg.mixingTable.totalMixTime = this.TotalMixTime;
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x000EC0C8 File Offset: 0x000EA2C8
	private int GetItemWaterAmount(global::Item item)
	{
		if (item == null)
		{
			return 0;
		}
		if (item.contents != null && item.contents.capacity == 1 && item.contents.allowedContents == global::ItemContainer.ContentsType.Liquid && item.contents.itemList.Count > 0)
		{
			return item.contents.itemList[0].amount;
		}
		return 0;
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x000EC12C File Offset: 0x000EA32C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.mixingTable == null)
		{
			return;
		}
		this.RemainingMixTime = info.msg.mixingTable.remainingMixTime;
		this.TotalMixTime = info.msg.mixingTable.totalMixTime;
		this.CookingItemId = info.msg.mixingTable.currentRecipe;
		this.pendingItemId = info.msg.mixingTable.pendingItem;
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x000EC1A8 File Offset: 0x000EA3A8
	public global::Recipe GetMatchingInventoryRecipe(global::ItemContainer container)
	{
		bool flag;
		int num;
		global::Recipe matchingRecipeAndQuantity = global::RecipeDictionary.GetMatchingRecipeAndQuantity(this.Recipes, this.GetOrderedContainerItems(container, out flag), out num);
		if (matchingRecipeAndQuantity == null)
		{
			return null;
		}
		if (!flag)
		{
			return null;
		}
		if (num <= 0)
		{
			return null;
		}
		return matchingRecipeAndQuantity;
	}

	// Token: 0x060025BF RID: 9663 RVA: 0x000EC1E4 File Offset: 0x000EA3E4
	public List<global::Item> GetOrderedContainerItems(global::ItemContainer container, out bool itemsAreContiguous)
	{
		itemsAreContiguous = true;
		if (container == null)
		{
			return null;
		}
		if (container.itemList == null)
		{
			return null;
		}
		if (container.itemList.Count == 0)
		{
			return null;
		}
		this.inventoryItems.Clear();
		bool flag = false;
		for (int i = 0; i < container.capacity; i++)
		{
			global::Item item = container.GetSlot(i);
			if (item != null && flag)
			{
				itemsAreContiguous = false;
				break;
			}
			if (item == null)
			{
				flag = true;
			}
			else
			{
				if (this.GetItemWaterAmount(item) > 0)
				{
					item = item.contents.itemList[0];
				}
				this.inventoryItems.Add(item);
			}
		}
		return this.inventoryItems;
	}

	// Token: 0x060025C0 RID: 9664 RVA: 0x000EC27C File Offset: 0x000EA47C
	public int GetMaxPlayerCanAfford(global::BasePlayer player, global::Recipe recipe, global::ItemContainer tableContainer)
	{
		if (player == null)
		{
			return 0;
		}
		if (recipe == null)
		{
			return 0;
		}
		global::ItemContainer itemContainer = (this.GetMatchingInventoryRecipe(tableContainer) != recipe) ? tableContainer : null;
		global::MixingTable.itemCostCache.Clear();
		foreach (global::Recipe.RecipeIngredient recipeIngredient in recipe.Ingredients)
		{
			if (!global::MixingTable.itemCostCache.ContainsKey(recipeIngredient.Ingredient.itemid))
			{
				global::MixingTable.itemCostCache[recipeIngredient.Ingredient.itemid] = 0;
			}
			Dictionary<int, int> dictionary = global::MixingTable.itemCostCache;
			int itemid = recipeIngredient.Ingredient.itemid;
			dictionary[itemid] += recipeIngredient.GetIngredientCount(recipe.ProducedItem);
		}
		int num = int.MaxValue;
		foreach (KeyValuePair<int, int> keyValuePair in global::MixingTable.itemCostCache)
		{
			int amount = player.inventory.GetAmount(keyValuePair.Key, false);
			int num2 = (itemContainer != null) ? itemContainer.GetAmount(keyValuePair.Key, true) : 0;
			int num3 = (amount + num2) / global::MixingTable.itemCostCache[keyValuePair.Key];
			if (num3 < num)
			{
				num = num3;
			}
		}
		return num;
	}

	// Token: 0x060025C1 RID: 9665 RVA: 0x000EC3D0 File Offset: 0x000EA5D0
	public bool CanPlayerAffordRecipe(global::BasePlayer player, global::Recipe recipe, global::ItemContainer tableContainer, int amount)
	{
		if (player == null)
		{
			return false;
		}
		if (recipe == null)
		{
			return false;
		}
		global::MixingTable.itemCostCache.Clear();
		foreach (global::Recipe.RecipeIngredient recipeIngredient in recipe.Ingredients)
		{
			if (!global::MixingTable.itemCostCache.ContainsKey(recipeIngredient.Ingredient.itemid))
			{
				global::MixingTable.itemCostCache[recipeIngredient.Ingredient.itemid] = 0;
			}
			Dictionary<int, int> dictionary = global::MixingTable.itemCostCache;
			int itemid = recipeIngredient.Ingredient.itemid;
			dictionary[itemid] += recipeIngredient.GetIngredientCount(recipe.ProducedItem) * amount;
		}
		foreach (KeyValuePair<int, int> keyValuePair in global::MixingTable.itemCostCache)
		{
			int amount2 = player.inventory.GetAmount(keyValuePair.Key, false);
			int num = (tableContainer != null) ? tableContainer.GetAmount(keyValuePair.Key, true) : 0;
			if (amount2 + num < global::MixingTable.itemCostCache[keyValuePair.Key])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040013F7 RID: 5111
	public GameObject Particles;

	// Token: 0x040013F8 RID: 5112
	public global::MixingTable.Type TableType;

	// Token: 0x040013F9 RID: 5113
	public global::RecipeList Recipes;

	// Token: 0x040013FA RID: 5114
	public bool OnlyAcceptValidIngredients;

	// Token: 0x040013FB RID: 5115
	public bool visualFood;

	// Token: 0x040013FC RID: 5116
	public bool dropFromEyeLevel;

	// Token: 0x04001400 RID: 5120
	public float lastTickTimestamp;

	// Token: 0x04001401 RID: 5121
	private List<global::Item> inventoryItems = new List<global::Item>();

	// Token: 0x04001403 RID: 5123
	private const float mixTickInterval = 1f;

	// Token: 0x04001404 RID: 5124
	protected global::Recipe currentRecipe;

	// Token: 0x04001405 RID: 5125
	public int currentQuantity;

	// Token: 0x04001406 RID: 5126
	public global::ItemDefinition currentProductionItem;

	// Token: 0x04001407 RID: 5127
	private int pendingItemId;

	// Token: 0x04001408 RID: 5128
	private static Dictionary<int, int> itemCostCache = new Dictionary<int, int>();

	// Token: 0x02000240 RID: 576
	public enum Type
	{
		// Token: 0x0400140A RID: 5130
		Mixing,
		// Token: 0x0400140B RID: 5131
		Cooking
	}
}
