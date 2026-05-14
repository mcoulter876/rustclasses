using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using FIMSpace.FProceduralAnimation;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000296 RID: 662
public class RidableHorse : global::BaseVehicle, global::IInventoryProvider, global::IMedicalToolTarget, global::IDetector, global::HitchTrough.IHitchable, global::TriggerHurtNotChild.IHurtTriggerUser, global::IAnimalRagdollCollisionReceiver, global::ITowing
{
	// Token: 0x06002B12 RID: 11026 RVA: 0x00110D64 File Offset: 0x0010EF64
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RidableHorse.OnRpcMessage", 0))
		{
			if (rpc == 2663053610U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_Claim ");
				}
				using (TimeWarning.New("SERVER_Claim", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2663053610U, "SERVER_Claim", this, player, 3f))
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
							this.SERVER_Claim(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_Claim", true);
					}
				}
				return true;
			}
			if (rpc == 299778156U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_Lead ");
				}
				using (TimeWarning.New("SERVER_Lead", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(299778156U, "SERVER_Lead", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(299778156U, "SERVER_Lead", this, player, 3f))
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
							this.SERVER_Lead(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_Lead", true);
					}
				}
				return true;
			}
			if (rpc == 3442949235U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_OpenLoot ");
				}
				using (TimeWarning.New("SERVER_OpenLoot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3442949235U, "SERVER_OpenLoot", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_OpenLoot(rpc2);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SERVER_OpenLoot", true);
					}
				}
				return true;
			}
			if (rpc == 3395302925U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestDetach ");
				}
				using (TimeWarning.New("SERVER_RequestDetach", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3395302925U, "SERVER_RequestDetach", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3395302925U, "SERVER_RequestDetach", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3395302925U, "SERVER_RequestDetach", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_RequestDetach(msg4);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SERVER_RequestDetach", true);
					}
				}
				return true;
			}
			if (rpc == 294213070U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestSaddleSwap ");
				}
				using (TimeWarning.New("SERVER_RequestSaddleSwap", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(294213070U, "SERVER_RequestSaddleSwap", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_RequestSaddleSwap(msg5);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in SERVER_RequestSaddleSwap", true);
					}
				}
				return true;
			}
			if (rpc == 3979037781U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestTow ");
				}
				using (TimeWarning.New("SERVER_RequestTow", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3979037781U, "SERVER_RequestTow", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3979037781U, "SERVER_RequestTow", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3979037781U, "SERVER_RequestTow", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_RequestTow(msg6);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in SERVER_RequestTow", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002B13 RID: 11027 RVA: 0x001116B4 File Offset: 0x0010F8B4
	public void ApplyBreed(int index)
	{
		if (this.currentBreedIndex == index)
		{
			return;
		}
		if (index >= this.breeds.Length || index < 0)
		{
			Debug.LogError("ApplyBreed issue! index is " + index.ToString() + " breed length is : " + this.breeds.Length.ToString());
			return;
		}
		this.ApplyBreedInternal(this.breeds[index]);
		this.currentBreed = this.breeds[index];
		this.currentBreedIndex = index;
	}

	// Token: 0x06002B14 RID: 11028 RVA: 0x0011172C File Offset: 0x0010F92C
	protected void ApplyBreedInternal(global::HorseBreed breed)
	{
		if (base.isServer)
		{
			base.SetMaxHealth(this.StartHealth() * breed.maxHealth);
			base.health = this.MaxHealth();
		}
	}

	// Token: 0x06002B15 RID: 11029 RVA: 0x00111758 File Offset: 0x0010F958
	public global::HorseBreed GetBreed()
	{
		if (this.currentBreedIndex == -1 || this.currentBreedIndex >= this.breeds.Length)
		{
			return null;
		}
		return this.breeds[this.currentBreedIndex];
	}

	// Token: 0x06002B16 RID: 11030 RVA: 0x00111784 File Offset: 0x0010F984
	public void SetBreed(int index)
	{
		this.ApplyBreed(index);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002B17 RID: 11031 RVA: 0x00111794 File Offset: 0x0010F994
	private bool ItemIsSaddle(global::Item item)
	{
		if (item == null)
		{
			return false;
		}
		global::ItemModAnimalEquipment component = item.info.GetComponent<global::ItemModAnimalEquipment>();
		if (component == null)
		{
			return false;
		}
		global::ItemModAnimalEquipment.SlotType slot = component.slot;
		return slot == global::ItemModAnimalEquipment.SlotType.Saddle || slot == global::ItemModAnimalEquipment.SlotType.SaddleDouble;
	}

	// Token: 0x06002B18 RID: 11032 RVA: 0x001117D8 File Offset: 0x0010F9D8
	private bool CanOpenStorage(global::BasePlayer player)
	{
		return !this.AnyMounted() || this.PlayerIsMounted(player);
	}

	// Token: 0x06002B19 RID: 11033 RVA: 0x001117F0 File Offset: 0x0010F9F0
	public int GetStorageSlotCount()
	{
		return this.numStorageSlots;
	}

	// Token: 0x06002B1A RID: 11034 RVA: 0x001117F8 File Offset: 0x0010F9F8
	public void InitContainers()
	{
		if (this.storageInventory == null)
		{
			this.CreateStorageInventory(true);
		}
		if (this.equipmentInventory == null)
		{
			this.CreateEquipmentInventory(true);
		}
	}

	// Token: 0x06002B1B RID: 11035 RVA: 0x00111818 File Offset: 0x0010FA18
	private void CreateInventories(bool giveUID)
	{
		this.CreateStorageInventory(giveUID);
		this.CreateEquipmentInventory(giveUID);
	}

	// Token: 0x06002B1C RID: 11036 RVA: 0x00111828 File Offset: 0x0010FA28
	private void CreateStorageInventory(bool giveUID)
	{
		Debug.Assert(this.storageInventory == null, "Double init of inventory!");
		this.storageInventory = this.CreateInventory(giveUID, 48);
		this.storageInventory.canAcceptItem = new Func<global::Item, int, bool>(this.StorageItemFilter);
	}

	// Token: 0x06002B1D RID: 11037 RVA: 0x00111864 File Offset: 0x0010FA64
	private void CreateEquipmentInventory(bool giveUID)
	{
		Debug.Assert(this.equipmentInventory == null, "Double init of inventory!");
		this.equipmentInventory = this.CreateInventory(giveUID, this.equipmentSlots);
		this.equipmentInventory.canAcceptItem = new Func<global::Item, int, bool>(this.EquipmentItemFilter);
	}

	// Token: 0x06002B1E RID: 11038 RVA: 0x001118A4 File Offset: 0x0010FAA4
	private global::ItemContainer CreateInventory(bool giveUID, int slots)
	{
		global::ItemContainer itemContainer = Facepunch.Pool.Get<global::ItemContainer>();
		itemContainer.entityOwner = this;
		itemContainer.allowedContents = ((this.allowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.allowedContents);
		itemContainer.SetOnlyAllowedItem(this.onlyAllowedItem);
		itemContainer.maxStackSize = this.maxStackSize;
		itemContainer.ServerInitialize(null, slots);
		if (giveUID)
		{
			itemContainer.GiveUID();
		}
		itemContainer.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		itemContainer.onDirty += this.OnInventoryDirty;
		return itemContainer;
	}

	// Token: 0x06002B1F RID: 11039 RVA: 0x00111924 File Offset: 0x0010FB24
	public bool StorageItemFilter(global::Item item, int targetSlot)
	{
		return true;
	}

	// Token: 0x06002B20 RID: 11040 RVA: 0x00111928 File Offset: 0x0010FB28
	public bool EquipmentItemFilter(global::Item item, int targetSlot)
	{
		if (this.IsForSale && this.ItemIsSaddle(item))
		{
			return false;
		}
		global::ItemModAnimalEquipment component = item.info.GetComponent<global::ItemModAnimalEquipment>();
		if (!component)
		{
			return false;
		}
		if (this.ItemIsSaddle(item) && this.HasSaddle)
		{
			return false;
		}
		if (component.slot == global::ItemModAnimalEquipment.SlotType.Basic)
		{
			return true;
		}
		for (int i = 0; i < this.equipmentInventory.capacity; i++)
		{
			global::Item slot = this.equipmentInventory.GetSlot(i);
			if (slot != null)
			{
				global::ItemModAnimalEquipment component2 = slot.info.GetComponent<global::ItemModAnimalEquipment>();
				if (!(component2 == null) && component2.slot == component.slot)
				{
					string str = "Rejecting because slot same, found : ";
					int slot2 = (int)component2.slot;
					string str2 = slot2.ToString();
					string str3 = " new : ";
					slot2 = (int)component.slot;
					Debug.Log(str + str2 + str3 + slot2.ToString());
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06002B21 RID: 11041 RVA: 0x001119FC File Offset: 0x0010FBFC
	private void OnInventoryDirty()
	{
		this.EquipmentUpdate();
	}

	// Token: 0x06002B22 RID: 11042 RVA: 0x00111A04 File Offset: 0x0010FC04
	private void OnItemAddedOrRemoved(global::Item arg1, bool arg2)
	{
	}

	// Token: 0x06002B23 RID: 11043 RVA: 0x00111A08 File Offset: 0x0010FC08
	private void ReleaseInventories()
	{
		Facepunch.Pool.Free<global::ItemContainer>(ref this.equipmentInventory);
		Facepunch.Pool.Free<global::ItemContainer>(ref this.storageInventory);
	}

	// Token: 0x06002B24 RID: 11044 RVA: 0x00111A20 File Offset: 0x0010FC20
	public void EquipmentUpdate()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Unused23, false, false, false);
		this.riderProtection.Clear();
		this.baseProtection.Clear();
		this.equipmentSpeedMod = 0f;
		this.numStorageSlots = 0;
		for (int i = 0; i < this.equipmentInventory.capacity; i++)
		{
			global::Item slot = this.equipmentInventory.GetSlot(i);
			if (slot != null)
			{
				global::ItemModAnimalEquipment component = slot.info.GetComponent<global::ItemModAnimalEquipment>();
				if (component != null)
				{
					base.SetFlag(component.WearableFlag, true, false, false);
					if (component.hideHair)
					{
						base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
					}
					if (component.riderProtection)
					{
						this.riderProtection.Add(component.riderProtection, 1f);
					}
					if (component.animalProtection)
					{
						this.baseProtection.Add(component.animalProtection, 1f);
					}
					this.equipmentSpeedMod += component.speedModifier;
					this.numStorageSlots += component.additionalInventorySlots;
				}
			}
		}
		for (int j = 0; j < this.storageInventory.capacity; j++)
		{
			if (j >= this.numStorageSlots)
			{
				global::Item slot2 = this.storageInventory.GetSlot(j);
				if (slot2 != null)
				{
					slot2.RemoveFromContainer();
					slot2.Drop(base.transform.position + Vector3.up + UnityEngine.Random.insideUnitSphere * 0.25f, Vector3.zero, default(Quaternion));
				}
			}
		}
		this.storageInventory.capacity = this.numStorageSlots;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002B25 RID: 11045 RVA: 0x00111BF8 File Offset: 0x0010FDF8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void SERVER_OpenLoot(global::BaseEntity.RPCMessage rpc)
	{
		if (this.storageInventory == null)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		string a = rpc.read.String(256, false);
		if (player == null || !player.CanInteract())
		{
			return;
		}
		if (!this.CanOpenStorage(player))
		{
			return;
		}
		if (this.needsBuildingPrivilegeToUse && !player.CanBuild())
		{
			return;
		}
		if (Interface.CallHook("CanLootEntity", player, this) != null)
		{
			return;
		}
		if (player.inventory.loot.StartLootingEntity(this, true))
		{
			global::ItemContainer container = this.equipmentInventory;
			string arg = this.lootPanelName;
			if (a == "storage")
			{
				arg = this.storagePanelName;
				container = this.storageInventory;
			}
			player.inventory.loot.AddContainer(container);
			player.inventory.loot.SendImmediate();
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), arg);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002B26 RID: 11046 RVA: 0x00111CDC File Offset: 0x0010FEDC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SERVER_RequestSaddleSwap(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.IsForSale)
		{
			return;
		}
		if (!this.HasSaddle)
		{
			return;
		}
		if (this.AnyMounted())
		{
			return;
		}
		int tokenItemID = msg.read.Int32();
		global::Item purchaseToken = this.GetPurchaseToken(player, tokenItemID);
		if (purchaseToken == null || !this.ItemIsSaddle(purchaseToken))
		{
			return;
		}
		global::ItemDefinition template = this.HasSingleSaddle ? this.PurchaseOptions[0].tokenItem : this.PurchaseOptions[1].tokenItem;
		this.OnClaimedWithToken(purchaseToken);
		purchaseToken.UseItem(1);
		global::Item item = global::ItemManager.Create(template, 1, 0UL, true);
		player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002B27 RID: 11047 RVA: 0x00111D8C File Offset: 0x0010FF8C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SERVER_Claim(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.IsForSale)
		{
			return;
		}
		int tokenItemID = msg.read.Int32();
		global::Item purchaseToken = this.GetPurchaseToken(player, tokenItemID);
		if (purchaseToken != null)
		{
			if (Interface.CallHook("OnRidableAnimalClaim", this, player, purchaseToken) != null)
			{
				return;
			}
			if (this.ItemIsSaddle(purchaseToken))
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
				this.OnClaimedWithToken(purchaseToken);
				purchaseToken.UseItem(1);
				Facepunch.Rust.Analytics.Azure.OnVehiclePurchased(msg.player, this);
				this.AttemptMount(player, false);
				Interface.CallHook("OnRidableAnimalClaimed", this, player);
				return;
			}
		}
	}

	// Token: 0x06002B28 RID: 11048 RVA: 0x00111E24 File Offset: 0x00110024
	public void OnClaimedWithToken(global::Item tokenItem)
	{
		int saddleItemSeatCount = this.GetSaddleItemSeatCount(tokenItem);
		this.SetSeatCount(saddleItemSeatCount);
	}

	// Token: 0x06002B29 RID: 11049 RVA: 0x00111E40 File Offset: 0x00110040
	public int GetSaddleItemSeatCount(global::Item item)
	{
		if (!this.ItemIsSaddle(item))
		{
			return 0;
		}
		global::ItemModAnimalEquipment component = item.info.GetComponent<global::ItemModAnimalEquipment>();
		if (component != null)
		{
			if (component.slot == global::ItemModAnimalEquipment.SlotType.Saddle)
			{
				return 1;
			}
			if (component.slot == global::ItemModAnimalEquipment.SlotType.SaddleDouble)
			{
				return 2;
			}
		}
		return 0;
	}

	// Token: 0x06002B2A RID: 11050 RVA: 0x00111E84 File Offset: 0x00110084
	public void GetAllInventories(List<global::ItemContainer> list)
	{
		list.Add(this.storageInventory);
		list.Add(this.equipmentInventory);
	}

	// Token: 0x06002B2B RID: 11051 RVA: 0x00111EA0 File Offset: 0x001100A0
	public global::Item GetPurchaseToken(global::BasePlayer player, int tokenItemID)
	{
		return player.inventory.FindItemByItemID(tokenItemID);
	}

	// Token: 0x06002B2C RID: 11052 RVA: 0x00111EB0 File Offset: 0x001100B0
	public bool PlayerHasToken(global::BasePlayer player, int tokenItemID)
	{
		return this.GetPurchaseToken(player, tokenItemID) != null;
	}

	// Token: 0x06002B2D RID: 11053 RVA: 0x00111EC0 File Offset: 0x001100C0
	public void SaveContainer(global::BaseNetworkable.SaveInfo info, Horse msgHorse)
	{
		if (info.forDisk)
		{
			if (this.storageInventory != null)
			{
				msgHorse.storageContainer = this.storageInventory.Save(true);
			}
			if (this.equipmentInventory != null)
			{
				msgHorse.equipmentContainer = this.equipmentInventory.Save(true);
			}
		}
	}

	// Token: 0x06002B2E RID: 11054 RVA: 0x00111F00 File Offset: 0x00110100
	public void LoadContainer(global::BaseNetworkable.LoadInfo info)
	{
		if (!info.fromDisk)
		{
			return;
		}
		if (info.msg.horse == null)
		{
			return;
		}
		if (this.equipmentInventory != null && info.msg.horse.equipmentContainer != null)
		{
			this.equipmentInventory.Load(info.msg.horse.equipmentContainer);
			this.equipmentInventory.capacity = this.equipmentSlots;
		}
		else
		{
			Debug.LogWarning("Horse didn't have saved equipment inventory: " + this.ToString());
		}
		if (this.storageInventory != null && info.msg.horse.storageContainer != null)
		{
			this.storageInventory.Load(info.msg.horse.storageContainer);
			this.storageInventory.capacity = this.numStorageSlots;
			return;
		}
		Debug.LogWarning("Horse didn't have savevd storage inventorry: " + this.ToString());
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06002B2F RID: 11055 RVA: 0x00111FE0 File Offset: 0x001101E0
	public bool HasSingleSaddle
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved9);
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06002B30 RID: 11056 RVA: 0x00111FF0 File Offset: 0x001101F0
	public bool HasDoubleSaddle
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved10);
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x06002B31 RID: 11057 RVA: 0x00112000 File Offset: 0x00110200
	public bool HasSaddle
	{
		get
		{
			return this.HasSingleSaddle || this.HasDoubleSaddle;
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x06002B32 RID: 11058 RVA: 0x00112014 File Offset: 0x00110214
	public bool IsForSale
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved2);
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x06002B33 RID: 11059 RVA: 0x00112024 File Offset: 0x00110224
	public bool IsTowing
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved14);
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x06002B34 RID: 11060 RVA: 0x00112034 File Offset: 0x00110234
	public bool IsLeading
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved16);
		}
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06002B35 RID: 11061 RVA: 0x00112044 File Offset: 0x00110244
	public bool IsSwimming
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved13);
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x06002B36 RID: 11062 RVA: 0x00112054 File Offset: 0x00110254
	public bool IsSliding
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved18);
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06002B38 RID: 11064 RVA: 0x00112070 File Offset: 0x00110270
	// (set) Token: 0x06002B37 RID: 11063 RVA: 0x00112064 File Offset: 0x00110264
	public global::BasePlayer leadingPlayer { get; private set; }

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06002B39 RID: 11065 RVA: 0x00112078 File Offset: 0x00110278
	public override bool IsNpc
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002B3A RID: 11066 RVA: 0x0011207C File Offset: 0x0011027C
	public override void PreInitShared()
	{
		base.PreInitShared();
		this.modifiers = base.GetComponent<global::HorseModifiers>();
	}

	// Token: 0x06002B3B RID: 11067 RVA: 0x00112090 File Offset: 0x00110290
	public bool HasSeatAvailable()
	{
		return this.HasSaddle && !base.HasFlag(global::BaseEntity.Flags.Reserved11);
	}

	// Token: 0x06002B3C RID: 11068 RVA: 0x001120AC File Offset: 0x001102AC
	public bool IsPlayerTooHeavy(global::BasePlayer player)
	{
		return player.Weight >= 10f;
	}

	// Token: 0x06002B3D RID: 11069 RVA: 0x001120C0 File Offset: 0x001102C0
	public static float UnitsToKPH(float unitsPerSecond)
	{
		return unitsPerSecond * 60f * 60f / 1000f;
	}

	// Token: 0x06002B3E RID: 11070 RVA: 0x001120D8 File Offset: 0x001102D8
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		this.hasItemTokenCache = new bool[this.PurchaseOptions.Count];
		if (serverside || bundling)
		{
			this.baseDrag = this.rigidBody.drag;
			this.baseAngularDrag = this.rigidBody.angularDrag;
		}
		global::RidableHorse.bonesInitialLocalPos = new Vector3[this.allBones.Length];
		for (int i = 0; i < this.allBones.Length; i++)
		{
			global::RidableHorse.bonesInitialLocalPos[i] = this.allBones[i].localPosition;
		}
	}

	// Token: 0x06002B3F RID: 11071 RVA: 0x00112170 File Offset: 0x00110370
	public void ResetBonesPositions()
	{
		for (int i = 0; i < this.allBones.Length; i++)
		{
			this.allBones[i].localPosition = global::RidableHorse.bonesInitialLocalPos[i];
		}
	}

	// Token: 0x06002B40 RID: 11072 RVA: 0x001121A8 File Offset: 0x001103A8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old == next)
		{
			return;
		}
		if (base.isServer)
		{
			this.ServerFlagsChanged(old, next);
		}
	}

	// Token: 0x06002B41 RID: 11073 RVA: 0x001121C8 File Offset: 0x001103C8
	public override bool AnyMounted()
	{
		return base.AnyMounted();
	}

	// Token: 0x06002B42 RID: 11074 RVA: 0x001121D0 File Offset: 0x001103D0
	private bool CanPlayerSeeSaddlePoint(global::BasePlayer player)
	{
		return !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position, 0.25f, 2162688, QueryTriggerInteraction.UseGlobal) && !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position + Vector3.up * 0.5f, 0.25f, 2162688, QueryTriggerInteraction.UseGlobal);
	}

	// Token: 0x06002B43 RID: 11075 RVA: 0x00112244 File Offset: 0x00110444
	bool global::IMedicalToolTarget.IsValidMedicalToolItem(global::ItemDefinition itemDef)
	{
		for (int i = 0; i < this.prohibitedMedicalItems.Length; i++)
		{
			if (this.prohibitedMedicalItems[i] == itemDef)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002B44 RID: 11076 RVA: 0x00112278 File Offset: 0x00110478
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.horse = Facepunch.Pool.Get<Horse>();
		this.SaveContainer(info, info.msg.horse);
		info.msg.horse.stamina = this.currentStamina;
		info.msg.horse.maxStamina = this.currentMaxStamina;
		info.msg.horse.towEntityId = this.towingEntityId;
		info.msg.horse.breedIndex = this.currentBreedIndex;
		info.msg.horse.numStorageSlots = this.numStorageSlots;
		if (!info.forDisk)
		{
			info.msg.horse.gait = (int)this.currentGait;
			info.msg.horse.equipmentSpeedMod = this.equipmentSpeedMod;
			info.msg.horse.playerLeadingId = this.playerLeadingId;
		}
		info.msg.horse.modifiers = null;
		if (this.modifiers != null)
		{
			info.msg.horse.modifiers = this.modifiers.Save(info.forDisk);
		}
	}

	// Token: 0x06002B45 RID: 11077 RVA: 0x001123A8 File Offset: 0x001105A8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.horse != null)
		{
			this.LoadContainer(info);
			this.currentStamina = info.msg.horse.stamina;
			this.currentMaxStamina = info.msg.horse.maxStamina;
			if (info.fromDisk)
			{
				this.towingEntityId = info.msg.horse.towEntityId;
				this.ValidateTowableEntity();
				this.TowAttach(null);
			}
			if (this.modifiers != null)
			{
				this.modifiers.Load(info.msg.horse.modifiers, info.fromDisk);
			}
			this.ApplyBreed(info.msg.horse.breedIndex);
		}
	}

	// Token: 0x06002B46 RID: 11078 RVA: 0x00112470 File Offset: 0x00110670
	public bool ShouldTrigger()
	{
		return this.IsStopped() && this.isGrounded && !this.IsSwimming && !base.HasFlag(global::BaseEntity.Flags.Reserved19);
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x0011249C File Offset: 0x0011069C
	public void OnObjects()
	{
	}

	// Token: 0x06002B48 RID: 11080 RVA: 0x001124A0 File Offset: 0x001106A0
	public void OnObjectAdded(GameObject obj, Collider col)
	{
		if (!this.ShouldTrigger())
		{
			return;
		}
		if (base.isClient)
		{
			return;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return;
		}
		if (baseEntity.isClient)
		{
			return;
		}
		global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
		if (droppedItem == null)
		{
			return;
		}
		if (droppedItem.item != null && droppedItem.item.info.category == global::ItemCategory.Food)
		{
			this.OnFoodDetected(droppedItem);
		}
	}

	// Token: 0x06002B49 RID: 11081 RVA: 0x00112508 File Offset: 0x00110708
	public void OnEmpty()
	{
	}

	// Token: 0x06002B4A RID: 11082 RVA: 0x0011250C File Offset: 0x0011070C
	private void OnFoodDetected(global::DroppedItem droppedItem)
	{
		base.Invoke(delegate()
		{
			this.EatDroppedFood(droppedItem);
		}, UnityEngine.Random.Range(1f, 2f));
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x00112550 File Offset: 0x00110750
	private void EatDroppedFood(global::DroppedItem droppedItem)
	{
		if (droppedItem == null)
		{
			return;
		}
		if (!this.foodTrigger.HasAnyEntityContents)
		{
			return;
		}
		if (this.GetMaxStaminaFraction() >= 1f && base.healthFraction >= 1f)
		{
			return;
		}
		if (UnityEngine.Time.time < this.nextEatTime)
		{
			base.Invoke(delegate()
			{
				this.OnFoodDetected(droppedItem);
			}, this.nextEatTime - UnityEngine.Time.time);
			return;
		}
		if (!this.foodTrigger.entityContents.Contains(droppedItem))
		{
			return;
		}
		global::ItemModConsumable component = droppedItem.item.info.GetComponent<global::ItemModConsumable>();
		if (component == null)
		{
			return;
		}
		droppedItem.item.UseItem(1);
		if (droppedItem.item.amount <= 0)
		{
			droppedItem.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		else
		{
			base.Invoke(delegate()
			{
				this.EatDroppedFood(droppedItem);
			}, this.nextEatTime - UnityEngine.Time.time);
		}
		this.nextEatTime = UnityEngine.Time.time + UnityEngine.Random.Range(2f, 3f) + Mathf.InverseLerp(0.5f, 1f, this.GetMaxStaminaFraction()) * 4f;
		this.ReplenishFromFood(component);
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x0011269C File Offset: 0x0011089C
	public void ReplenishFromFood(global::ItemModConsumable consumable)
	{
		if (consumable == null)
		{
			return;
		}
		global::HorseModifiers.AddToHorse(this, consumable.modifiers);
		this.lastEatTime = UnityEngine.Time.time;
		float ifType = consumable.GetIfType(global::MetabolismAttribute.Type.Calories);
		float ifType2 = consumable.GetIfType(global::MetabolismAttribute.Type.Hydration);
		float num = consumable.GetIfType(global::MetabolismAttribute.Type.Health) + consumable.GetIfType(global::MetabolismAttribute.Type.HealthOverTime);
		this.ApplyDungCalories(ifType);
		this.ReplenishStaminaCore(ifType, ifType2);
		this.Heal(num * 4f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_HorseEat"));
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x00112718 File Offset: 0x00110918
	private void UpdateDung(float deltaTime)
	{
		if (this.pendingDungCalories < 0.01f)
		{
			return;
		}
		if (this.dungItem == null)
		{
			return;
		}
		deltaTime *= global::RidableHorse.dungTimeScale;
		float num = (this.modifiers != null) ? this.modifiers.GetValue(global::Modifier.ModifierType.HorseDungProductionBoost, 1f) : 1f;
		deltaTime *= num;
		if (deltaTime < 0.01f)
		{
			return;
		}
		float num2 = Mathf.Min(this.pendingDungCalories * deltaTime, this.caloriesToDigestPerHour / 3600f * deltaTime) * this.dungProducedPerCalorie;
		this.dungProduction += num2;
		this.pendingDungCalories -= num2;
		if (this.dungProduction >= 1f)
		{
			this.DoDung();
		}
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x001127D4 File Offset: 0x001109D4
	public void ApplyDungCalories(float calories)
	{
		this.pendingDungCalories += calories;
	}

	// Token: 0x06002B4F RID: 11087 RVA: 0x001127E4 File Offset: 0x001109E4
	private void DoDung()
	{
		this.dungProduction -= 1f;
		if (Interface.CallHook("OnAnimalDungProduce", this) != null)
		{
			return;
		}
		Quaternion rotation = Quaternion.Euler(UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-180f, 180f));
		Vector3 vVelocity = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-1f, -3f), UnityEngine.Random.Range(-0.5f, 0.5f));
		global::Item item = global::ItemManager.Create(this.dungItem, 1, 0UL, true);
		global::Item item2 = item;
		item2.SetItemOwnership(this.currentBreed.breedName.english, global::ItemOwnershipPhrases.Pooped);
		item2.Drop(this.dungSpawnPoint.position + UnityEngine.Random.insideUnitSphere * 0.1f, vVelocity, rotation);
		Interface.CallHook("OnAnimalDungProduced", this, item);
	}

	// Token: 0x06002B50 RID: 11088 RVA: 0x001128DC File Offset: 0x00110ADC
	public bool IsHitched()
	{
		return this.currentHitch != null;
	}

	// Token: 0x06002B51 RID: 11089 RVA: 0x001128EC File Offset: 0x00110AEC
	public void TryToHitch()
	{
		List<global::HitchTrough> list = Facepunch.Pool.Get<List<global::HitchTrough>>();
		global::Vis.Entities<global::HitchTrough>(base.transform.position, 2.5f, list, 256, QueryTriggerInteraction.Ignore);
		foreach (global::HitchTrough hitchTrough in list)
		{
			if (!hitchTrough.isClient && Vector3.Dot(Vector3Ex.Direction2D(hitchTrough.transform.position, base.transform.position), base.transform.forward) >= 0.4f && hitchTrough.HasSpace() && hitchTrough.IsValidHitchPosition(base.transform.position) && hitchTrough.AttemptToHitch(this, null))
			{
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::HitchTrough>(ref list);
	}

	// Token: 0x06002B52 RID: 11090 RVA: 0x001129C0 File Offset: 0x00110BC0
	public void SetHitch(global::HitchTrough hitch, global::HitchTrough.HitchSpot spot)
	{
		this.currentHitch = hitch;
		base.SetFlag(global::BaseEntity.Flags.Reserved3, this.currentHitch != null, false, true);
		if (hitch != null)
		{
			base.transform.SetPositionAndRotation(spot.tr.position, spot.tr.rotation);
			this.DismountAllPlayers();
		}
	}

	// Token: 0x06002B53 RID: 11091 RVA: 0x00112A20 File Offset: 0x00110C20
	private void EatFromHitch()
	{
		if (!this.IsHitched())
		{
			base.CancelInvoke(new Action(this.EatFromHitch));
			return;
		}
		if (UnityEngine.Time.time < this.nextEatTime)
		{
			return;
		}
		if (this.GetMaxStaminaFraction() >= 1f && base.healthFraction >= 1f)
		{
			return;
		}
		global::Item foodItem = this.currentHitch.GetFoodItem();
		if (foodItem != null && foodItem.amount > 0)
		{
			global::ItemModConsumable component = foodItem.info.GetComponent<global::ItemModConsumable>();
			if (component)
			{
				float time = component.GetIfType(global::MetabolismAttribute.Type.Calories) * this.currentHitch.caloriesToDecaySeconds;
				this.AddDecayDelay(time);
				this.ReplenishFromFood(component);
				foodItem.UseItem(1);
				this.nextEatTime = UnityEngine.Time.time + UnityEngine.Random.Range(2f, 3f) + Mathf.InverseLerp(0.5f, 1f, this.GetMaxStaminaFraction()) * 4f;
			}
		}
	}

	// Token: 0x06002B54 RID: 11092 RVA: 0x00112B00 File Offset: 0x00110D00
	public void TryLeaveHitch()
	{
		if (this.currentHitch != null)
		{
			this.currentHitch.UnHitch(this);
		}
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x06002B55 RID: 11093 RVA: 0x00112B1C File Offset: 0x00110D1C
	// (set) Token: 0x06002B56 RID: 11094 RVA: 0x00112B24 File Offset: 0x00110D24
	public bool isGrounded { get; private set; }

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x06002B57 RID: 11095 RVA: 0x00112B30 File Offset: 0x00110D30
	// (set) Token: 0x06002B58 RID: 11096 RVA: 0x00112B38 File Offset: 0x00110D38
	public bool isStanding { get; private set; }

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06002B5A RID: 11098 RVA: 0x00112B50 File Offset: 0x00110D50
	// (set) Token: 0x06002B59 RID: 11097 RVA: 0x00112B44 File Offset: 0x00110D44
	public bool isSkidding { get; private set; }

	// Token: 0x06002B5B RID: 11099 RVA: 0x00112B58 File Offset: 0x00110D58
	public bool IsReversing()
	{
		Vector3 lhs = Vector3.zero;
		if (base.isServer)
		{
			lhs = this.rigidBody.velocity;
		}
		return Vector3.Dot(lhs, base.transform.forward) < -0.1f;
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x00112B98 File Offset: 0x00110D98
	private float GetCurrentSpeed()
	{
		if (base.isServer)
		{
			return this.rigidBody.velocity.magnitude;
		}
		return 0f;
	}

	// Token: 0x06002B5D RID: 11101 RVA: 0x00112BC8 File Offset: 0x00110DC8
	public float GetCurrentGaitSpeedFraction()
	{
		return Mathf.Clamp01(this.GetCurrentSpeed() / this.GetCurrentMaxSpeed());
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x00112BDC File Offset: 0x00110DDC
	public float GetSpeedFraction()
	{
		return Mathf.Clamp01(this.GetCurrentSpeed() / this.GetTopSpeed());
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x00112BF0 File Offset: 0x00110DF0
	private float GetTurnSpeed()
	{
		float turnSpeed = this.GetCurrentGait().turnSpeed;
		if (this.IsSwimming)
		{
			return turnSpeed * 0.8f;
		}
		if (this.IsReversing())
		{
			return turnSpeed * 0.7f;
		}
		return turnSpeed;
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x00112C2C File Offset: 0x00110E2C
	private float GetCurrentAcceleration()
	{
		float num = this.GetCurrentGait().accelerationForce;
		if (this.IsTowing)
		{
			num *= this.towingAccelerationBoost;
		}
		return num;
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x00112C58 File Offset: 0x00110E58
	private float GetCurrentMaxSpeed()
	{
		global::RidableHorse.Gait gait = this.GetCurrentGait();
		float num = gait.maxSpeed;
		if (this.onIdealTerrain && gait.gaitType == global::RidableHorse.GaitType.Gallop)
		{
			num += this.roadSpeedBonus;
		}
		if (gait.equipmentScalesMaxSpeed)
		{
			num += this.equipmentSpeedMod;
			float num2 = (this.modifiers != null) ? this.modifiers.GetValue(global::Modifier.ModifierType.HorseGallopSpeed, 0f) : 0f;
			num += num2;
		}
		if (gait.breedScalesMaxSpeed)
		{
			num *= this.currentBreed.maxSpeed;
		}
		if (this.IsTowing)
		{
			num *= this.towingMaxSpeedBoost;
		}
		return num;
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x00112CF4 File Offset: 0x00110EF4
	public float GetTopSpeed()
	{
		float num = (this.gaits[this.gaits.Length - 1].maxSpeed + this.equipmentSpeedMod) * this.currentBreed.maxSpeed;
		float num2 = (this.modifiers != null) ? this.modifiers.GetValue(global::Modifier.ModifierType.HorseGallopSpeed, 0f) : 0f;
		return num + num2;
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x00112D58 File Offset: 0x00110F58
	private global::RidableHorse.Gait GetCurrentGait()
	{
		return this.gaits[(int)this.currentGait];
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x00112D6C File Offset: 0x00110F6C
	private bool IsStopped()
	{
		return !this.IsSliding && this.GetSpeedFraction() < 0.05f;
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x00112D88 File Offset: 0x00110F88
	public float GetMaxStaminaFraction()
	{
		return Mathf.InverseLerp(0f, this.maxStamina, this.currentMaxStamina);
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x00112DA0 File Offset: 0x00110FA0
	public float GetStaminaFraction()
	{
		return Mathf.InverseLerp(0f, this.maxStamina, this.currentStamina);
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x00112DB8 File Offset: 0x00110FB8
	public bool IsDrowning()
	{
		return this.IsSwimming && this.GetStaminaFraction() < 0.02f;
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x00112DD4 File Offset: 0x00110FD4
	public bool CanLead(global::BasePlayer player)
	{
		return !this.AnyMounted() && base.NearMountPoint(player) && this.DirectlyMountable() && !base.HasFlag(global::BaseEntity.Flags.Reserved12) && !player.isMounted && !this.IsLeading && !this.IsTowing && !this.IsForSale;
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x00112E2C File Offset: 0x0011102C
	public bool CanStopLead(global::BasePlayer player)
	{
		return this.IsLeading && this.leadingPlayer == player && base.NearMountPoint(player);
	}

	// Token: 0x06002B6A RID: 11114 RVA: 0x00112E50 File Offset: 0x00111050
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (!base.IsDriver(player))
		{
			return;
		}
		if (this.inputProvider != null)
		{
			this.throttleInput = this.inputProvider.GetMoveInput();
			this.steerInput = this.inputProvider.GetSteerInput();
		}
		float num = this.steerInput;
		if (num == 1f || num == -1f)
		{
			if (this.steerInputDownTime == 0f)
			{
				this.steerInputDownTime = UnityEngine.Time.time;
			}
		}
		else
		{
			this.steerInputDownTime = 0f;
		}
		this.forwardInputDown = (this.throttleInput == 1f);
		this.backwardInputDown = (this.throttleInput == -1f);
		this.sprintInputJustPressed = inputState.WasJustPressed(global::BUTTON.SPRINT);
		bool flag = inputState.IsDown(global::BUTTON.SPRINT);
		if (this.sprintInputJustPressed)
		{
			this.IncrementGait(flag);
		}
		if (inputState.WasJustReleased(global::BUTTON.SPRINT) && this.currentGait == global::RidableHorse.GaitType.Gallop)
		{
			this.RetrogradeGait();
		}
		if (flag)
		{
			if (this.sprintInputHoldTime == 0f)
			{
				this.sprintInputHoldTime = UnityEngine.Time.time;
			}
			if (UnityEngine.Time.time - this.sprintInputHoldTime >= this.gaitProgressionInterval && this.currentGait < global::RidableHorse.GaitType.Gallop)
			{
				this.sprintInputHoldTime = UnityEngine.Time.time;
				this.IncrementGait(true);
			}
		}
		else
		{
			this.sprintInputHoldTime = 0f;
		}
		this.duckInputDown = inputState.IsDown(global::BUTTON.DUCK);
		if (inputState.WasJustReleased(global::BUTTON.DUCK))
		{
			float time = UnityEngine.Time.time;
			if (time - this.lastDuckTapTime <= this.doubleTapTime)
			{
				this.duckDoubleTapped = true;
			}
			else
			{
				this.duckDoubleTapped = false;
			}
			this.lastDuckTapTime = time;
			return;
		}
		if (this.duckDoubleTapped)
		{
			this.duckDoubleTapped = false;
		}
	}

	// Token: 0x06002B6B RID: 11115 RVA: 0x00112FF0 File Offset: 0x001111F0
	public override void VehicleFixedUpdate()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			return;
		}
		base.VehicleFixedUpdate();
		using (TimeWarning.New("RidableHorse.VehicleFixedUpdate", 0))
		{
			if (this.modifiers != null)
			{
				this.modifiers.ServerUpdate(this);
				this.modifiers.SendNetworkUpdateIfDirty(this);
			}
			float fixedDeltaTime = UnityEngine.Time.fixedDeltaTime;
			this.UpdateStamina(fixedDeltaTime);
			this.UpdateDung(fixedDeltaTime);
			if (this.IsDrowning() && this.timeSinceDrowningDamage > 2f)
			{
				this.timeSinceDrowningDamage = 0f;
				base.Hurt(75f, Rust.DamageType.Drowned, null, false);
			}
			if (UnityEngine.Time.time >= this.nextCollisionDamageTime)
			{
				this.nextCollisionDamageTime = UnityEngine.Time.time + 0.33f;
				foreach (KeyValuePair<global::BaseEntity, float> keyValuePair in this.damageSinceLastTick)
				{
					this.DoCollisionDamage(keyValuePair.Key, keyValuePair.Value);
				}
				this.damageSinceLastTick.Clear();
			}
			bool flag = this.AnyMounted();
			if ((!this.IsLeading && !this.HasDoubleSaddle && !flag) || (this.HasDoubleSaddle && !base.HasDriver()))
			{
				this.throttleInput = 0f;
				this.steerInput = 0f;
			}
			if (this.IsLeading)
			{
				if (this.leadingPlayer == null || this.leadingPlayer.IsDead() || this.leadingPlayer.IsSleeping() || this.leadingPlayer.IsDestroyed)
				{
					this.SetLeading(null);
				}
				else
				{
					this.throttleInput = this.inputProvider.GetMoveInput();
					this.steerInput = this.inputProvider.GetSteerInput();
				}
			}
			if ((flag || this.IsLeading) && this.rigidBody.IsSleeping())
			{
				this.wheelCollider.enabled = true;
				this.rigidBody.WakeUp();
			}
			if (this.rigidBody.IsSleeping())
			{
				this.wasSleeping = true;
				this.serverLegsAnimator.enabled = false;
				this.wheelCollider.enabled = false;
			}
			else
			{
				this.wheelCollider.enabled = true;
				this.serverLegsAnimator.enabled = true;
				this.serverLegsAnimator.HipsHeightStepSpeed = Mathf.Lerp(0.7f, 0.05f, Mathf.InverseLerp(0f, 10f, this.normalVariation));
				if (this.IsTowing)
				{
					this.towingAttachment.FixedUpdate();
				}
				if (this.wasSleeping || this.GetCurrentSpeed() > 0.5f || Mathf.Abs(this.rigidBody.angularVelocity.magnitude) > 0.5f)
				{
					this.lastMovingTime = UnityEngine.Time.time;
				}
				float num = this.GetCurrentSpeed() * UnityEngine.Time.fixedDeltaTime;
				if (!flag && !this.IsLeading && !this.IsTowing && UnityEngine.Time.time > this.lastMovingTime + 5f)
				{
					this.airTime = 0f;
					this.wheelCollider.motorTorque = 0f;
					this.serverLegsAnimator.enabled = false;
					this.wheelCollider.enabled = false;
					this.rigidBody.Sleep();
				}
				else
				{
					if (global::RidableHorse.autoAvoidance)
					{
						this.AutoAvoidObstacles();
					}
					this.MovementsUpdate();
				}
				this.wasSleeping = false;
				this.tempDistanceTravelled += num;
			}
		}
	}

	// Token: 0x06002B6C RID: 11116 RVA: 0x00113380 File Offset: 0x00111580
	public override float AntiHackVelocity()
	{
		return this.GetTopSpeed() * 1.3f;
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x00113390 File Offset: 0x00111590
	private void MovementsUpdate()
	{
		if (this.currentGait == global::RidableHorse.GaitType.Canter && !this.CanCanter())
		{
			this.RetrogradeGait();
		}
		else if (this.currentGait == global::RidableHorse.GaitType.Gallop && !this.CanGallop())
		{
			this.RetrogradeGait();
		}
		this.CheckSpeedForRetrograde();
		this.UpdateOnTerrain();
		bool isSwimming = this.IsSwimming;
		if (this.onWaterTopology)
		{
			if (this.timeSinceWaterCheck > (isSwimming ? 0.05f : 0.25f))
			{
				Bounds bounds = this.WorldSpaceBounds().ToBounds();
				this.lastWaterInfo = global::WaterLevel.GetWaterInfo(bounds, true, true, this);
				this.currentWaterFactor = (this.lastWaterInfo.isValid ? Mathf.InverseLerp(bounds.min.y, bounds.max.y, this.lastWaterInfo.surfaceLevel) : 0f);
				this.isSubmerged = (this.currentWaterFactor > 0.65f);
				bool flag = (this.currentWaterFactor > 0.5f && !this.isGrounded) || this.isSubmerged;
				if (isSwimming != flag)
				{
					base.SetFlag(global::BaseEntity.Flags.Reserved13, flag, false, true);
				}
				bool flag2 = this.currentWaterFactor > 0.32f;
				if (base.HasFlag(global::BaseEntity.Flags.Reserved19) != flag2)
				{
					base.SetFlag(global::BaseEntity.Flags.Reserved19, flag2, false, true);
				}
				this.rigidBody.drag = Mathf.Max(this.baseDrag, this.currentWaterFactor * 3f);
				this.rigidBody.angularDrag = Mathf.Max(this.baseAngularDrag, this.currentWaterFactor * 2f);
				this.timeSinceWaterCheck = 0f;
			}
		}
		else
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved19))
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved19, false, false, true);
			}
			this.currentWaterFactor = 0f;
		}
		this.wasGrounded = this.isGrounded;
		if (global::RidableHorse.throttledGroundAngleUpdate)
		{
			if (UnityEngine.Time.time > this.nextGroundNormalCheckTime)
			{
				this.UpdateGroundNormal();
				this.nextGroundNormalCheckTime = UnityEngine.Time.time + UnityEngine.Random.Range(global::RidableHorse.groundAngleUpdateRate, global::RidableHorse.groundAngleUpdateRate + 0.1f);
			}
		}
		else
		{
			this.UpdateGroundNormal();
		}
		if (this.isGrounded || isSwimming)
		{
			if (!this.wasGrounded)
			{
				this.OnLanded(Mathf.Abs(this.lastYVelocity));
			}
			this.airTime = 0f;
			bool flag3 = this.IsStopped();
			if (this.rigidBody.velocity.magnitude > 0.5f && !isSwimming)
			{
				Vector3 force = -base.transform.up * this.rigidBody.velocity.magnitude * 20f;
				this.rigidBody.AddForce(force, ForceMode.Force);
			}
			this.AlignWithNormal(this.averagedUp, false);
			Vector3 forward = base.transform.forward;
			Vector3 velocity = this.rigidBody.velocity;
			if (this.ShouldSlide())
			{
				this.SetWheelStiffness(0.1f, 0f);
				base.SetFlag(global::BaseEntity.Flags.Reserved18, true, false, true);
			}
			float currentSpeed = this.GetCurrentSpeed();
			if (this.IsSliding)
			{
				if ((this.groundAngle < this.groundAngleToRecoverFromSlide && currentSpeed < 7f) || (currentSpeed < 1f && this.slidingTime > UnityEngine.Time.fixedDeltaTime * 10f))
				{
					this.SetWheelStiffness(1f, 1f);
					base.SetFlag(global::BaseEntity.Flags.Reserved18, false, false, true);
					this.slidingTime = 0f;
				}
				this.slidingTime += UnityEngine.Time.fixedDeltaTime;
				float num = Vector3.Dot(this.rigidBody.velocity, -base.transform.forward);
				if (this.slidingTime > UnityEngine.Time.fixedDeltaTime * 5f && num > 7f)
				{
					if (this.groundAngle > this.groundAngleToRecoverFromSlide + 5f)
					{
						this.RagdollAllRiders(default(Vector3));
					}
					this.RagdollHorse();
				}
			}
			Vector3 b = Vector3.Project(velocity, forward);
			Vector3 a = velocity - b;
			if (a.magnitude > 1f)
			{
				Vector3 a2 = -a * (this.isSkidding ? 1f : 3f);
				this.rigidBody.AddForce(a2 * this.rigidBody.mass, ForceMode.Force);
			}
			float num2 = Mathf.Clamp01(currentSpeed / this.GetTopSpeed());
			if (num2 > 0.9f && this.duckInputDown && !this.isSkidding && this.currentWaterFactor < 0.1f && this.groundAngle < 10f)
			{
				this.isSkidding = true;
				this.SetWheelStiffness(0.1f, 0.3f);
				base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_Skid"));
			}
			if (this.isSkidding)
			{
				this.SetWheelStiffness(0f, 0f);
				this.Brake(1.25f);
				if (num2 <= 0.01f || Vector3.Dot(forward, velocity.normalized) < 0.2f)
				{
					this.isSkidding = false;
				}
			}
			else if (!this.IsSliding)
			{
				this.SetWheelStiffness(1f, 1f);
			}
			if (Mathf.Abs(this.steerInput) > 0f && num2 < 0.3f && !this.IsReversing() && !this.backwardInputDown && !this.forwardInputDown && !this.isSkidding && !this.duckInputDown && UnityEngine.Time.time - this.steerInputDownTime > 1f)
			{
				this.throttleInput = 1f;
			}
			if (!this.isStanding && !this.IsSliding && !this.isSkidding)
			{
				if (this.duckInputDown && !flag3)
				{
					float multiplier = (this.currentGait <= global::RidableHorse.GaitType.Trot) ? 0.15f : 1f;
					this.Brake(multiplier);
				}
				if (this.throttleInput != 0f && !this.duckInputDown)
				{
					this.wheelCollider.motorTorque = 1E-05f * Mathf.Sign(this.throttleInput);
					if (this.throttleInput < 0f)
					{
						if (Vector3.Dot(velocity, forward) < -0.1f || flag3)
						{
							float num3 = this.GetCurrentMaxSpeed() * this.reverseSpeedFactor;
							float num4 = Mathf.Max(num3 - currentSpeed, 0f);
							Vector3 force2 = -forward * (this.reverseAccelerationForce * (num4 / num3));
							this.rigidBody.AddForce(force2, ForceMode.Force);
						}
						else
						{
							this.Brake(1f);
						}
					}
					else if (this.throttleInput > 0f)
					{
						float currentMaxSpeed = this.GetCurrentMaxSpeed();
						float currentAcceleration = this.GetCurrentAcceleration();
						if (velocity.magnitude < currentMaxSpeed)
						{
							Vector3 vector = forward * currentAcceleration;
							if (this.currentGait != global::RidableHorse.GaitType.Walk || this.IsTowing)
							{
								float num5 = this.slopeAngleSpeedFactor.Evaluate(Mathf.InverseLerp(this.minMaxSlopeAngle.x, this.minMaxSlopeAngle.y, this.groundAngle));
								if (this.IsTowing)
								{
									num5 += 1f;
								}
								vector *= num5;
							}
							this.rigidBody.AddForce(vector, ForceMode.Force);
						}
						else
						{
							Vector3 force3 = (forward * currentMaxSpeed - velocity).normalized * (currentAcceleration * 0.2f);
							this.rigidBody.AddForce(force3, ForceMode.Force);
						}
					}
				}
				else
				{
					float num6 = 0.1f;
					if (this.rigidBody.velocity.sqrMagnitude < num6 * num6)
					{
						this.rigidBody.velocity = Vector3.zero;
					}
					else
					{
						Vector3 force4 = -velocity.normalized * (this.rigidBody.mass * (this.AnyMounted() ? 1.1f : 3f));
						this.rigidBody.AddForce(force4, ForceMode.Force);
					}
				}
			}
			if (!this.isStanding && !this.IsSliding)
			{
				float num7 = this.GetTurnSpeed();
				if (this.duckInputDown && this.currentGait < global::RidableHorse.GaitType.Canter)
				{
					num7 *= 1.5f;
				}
				float y = ((this.steerInput + (float)this.avoidanceSteeringInput) * num7 * 0.017453292f - this.rigidBody.angularVelocity.y) * this.rotationResponsiveness * this.rotationResponsivenessCurve.Evaluate(num2);
				this.rigidBody.AddRelativeTorque(0f, y, 0f, ForceMode.Acceleration);
			}
			if ((Mathf.Abs(this.throttleInput) <= 0f && this.rigidBody.velocity.magnitude < 2.5f && this.groundAngle < this.minMaxSlopeAngle.y && !isSwimming && !this.IsSliding) || (this.IsLeading && currentSpeed > 6f))
			{
				this.ApplyHandBrake();
			}
			else
			{
				this.wheelCollider.brakeTorque = 0f;
			}
			if (this.IsLeading)
			{
				Vector3 vector2 = base.transform.TransformPoint(Vector3.up * 1.8f + Vector3.forward);
				float num8 = Vector3.Distance(this.leadingPlayer.transform.position, vector2);
				if (num8 > 3.5f)
				{
					Vector3 position = this.leadingPlayer.transform.position;
					Vector3 vector3 = this.leadingPlayer.transform.position - this.lastPullerPosition;
					this.lastPullerPosition = this.leadingPlayer.transform.position;
					Vector3 normalized = (position - base.transform.position).normalized;
					Vector3 normalized2 = vector3.normalized;
					if (Vector3.Dot(normalized, normalized2) > 0.5f)
					{
						float value = Mathf.Lerp(0f, -0.9f, Mathf.Clamp01(Mathf.InverseLerp(3.5f, 7f, num8)));
						this.leadingPlayer.modifiers.SetValue(global::Modifier.ModifierSource.Interaction, global::Modifier.ModifierType.MoveSpeed, value);
						if (num8 > 5f)
						{
							Vector3 normalized3 = (position - vector2).normalized;
							this.rigidBody.AddForceAtPosition(normalized3 * 5000f, vector2, ForceMode.Force);
						}
					}
					else
					{
						this.leadingPlayer.modifiers.SetValue(global::Modifier.ModifierSource.Interaction, global::Modifier.ModifierType.MoveSpeed, 0f);
					}
				}
				else
				{
					this.leadingPlayer.modifiers.SetValue(global::Modifier.ModifierSource.Interaction, global::Modifier.ModifierType.MoveSpeed, 0f);
				}
				if (num8 > 7f)
				{
					this.leadingPlayer.modifiers.RemoveFromSource(global::Modifier.ModifierSource.Interaction);
					this.SetLeading(null);
				}
			}
			if (flag3 && this.duckDoubleTapped && this.CanStand())
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_Stand"));
				this.nextStandTime = UnityEngine.Time.time + 4f;
				this.isStanding = true;
			}
			if (this.isStanding && this.nextStandTime < UnityEngine.Time.time)
			{
				this.isStanding = false;
			}
		}
		else
		{
			this.airTime += UnityEngine.Time.fixedDeltaTime;
			if (this.airTime > this.maxAirTimeBeforeRagdoll)
			{
				this.RagdollAllRiders(default(Vector3));
				this.RagdollHorse();
			}
			float num9 = (this.currentWaterFactor != 0f) ? this.waterGravity : this.gravity;
			Vector3 force5 = Vector3.down * (this.rigidBody.mass * num9);
			this.rigidBody.AddForce(force5, ForceMode.Force);
		}
		if (isSwimming)
		{
			this.AlignWithNormal(Vector3.up, false);
			this.ApplyBuoyancy();
		}
		float num10 = 10000f;
		if (this.rigidBody.velocity.magnitude > num10)
		{
			this.rigidBody.velocity = this.rigidBody.velocity.normalized * num10;
		}
		float num11 = -1.3f;
		float num12 = Vector3.Dot(this.rigidBody.velocity, base.transform.forward);
		if (num12 <= num11)
		{
			float d = num11 - num12;
			float d2 = Mathf.Lerp(1f, 0.2f, Mathf.InverseLerp(10f, 40f, this.groundAngle));
			this.rigidBody.AddForce(base.transform.forward * d * d2, ForceMode.Acceleration);
		}
		if (Mathf.Abs(this.steerInput) == 0f && !this.rigidBody.isKinematic && this.rigidBody.angularVelocity.magnitude < 0.2f)
		{
			this.rigidBody.angularVelocity = Vector3.zero;
		}
		this.lastYVelocity = this.rigidBody.velocity.y;
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x00113FFC File Offset: 0x001121FC
	private void Brake(float multiplier = 1f)
	{
		Vector3 force = (Vector3.zero - this.rigidBody.velocity).normalized * this.GetCurrentGait().brakingForce * multiplier;
		this.rigidBody.AddForce(force, ForceMode.Force);
	}

	// Token: 0x06002B6F RID: 11119 RVA: 0x0011404C File Offset: 0x0011224C
	private bool ShouldSlide()
	{
		return (!this.IsSliding && this.groundAngle > this.groundAngleSlideThreshold && this.normalVariation < this.normalVariationSlideThreshold) || this.groundAngle > this.groundAngleSlideThresholdForced || Vector3.Dot(this.rigidBody.velocity, -base.transform.forward) > 4f;
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x001140B4 File Offset: 0x001122B4
	private void ApplyBuoyancy()
	{
		float num = this.lastWaterInfo.surfaceLevel - (this.IsDrowning() ? (this.centreOfMassTransform.position.y + 3f) : (this.centreOfMassTransform.position.y - 0.5f));
		num = Mathf.Clamp(num, 0f, 5f);
		if (num > 0f)
		{
			float num2 = Mathf.Sin(UnityEngine.Time.time * 2f) * 0.3f;
			float num3 = 1f + num2;
			Vector3 force = Vector3.up * (10f * num * num3);
			this.rigidBody.AddForce(force, ForceMode.Acceleration);
			Vector3 a = Vector3.ProjectOnPlane(this.rigidBody.velocity, Vector3.up);
			Vector3 vector = Vector3.Project(this.rigidBody.velocity, Vector3.up);
			vector *= 1f - UnityEngine.Time.fixedDeltaTime * 6f;
			this.rigidBody.velocity = a + vector;
		}
	}

	// Token: 0x06002B71 RID: 11121 RVA: 0x001141BC File Offset: 0x001123BC
	private void CheckSpeedForRetrograde()
	{
		float currentSpeed = this.GetCurrentSpeed();
		global::RidableHorse.Gait gait = this.GetCurrentGait();
		if (this.currentGait > global::RidableHorse.GaitType.Walk && currentSpeed < gait.minSpeed)
		{
			this.RetrogradeGait();
		}
		if (this.IsSwimming && this.currentGait != global::RidableHorse.GaitType.Walk)
		{
			this.RetrogradeGait();
		}
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x00114208 File Offset: 0x00112408
	public void IncrementGait(bool sprintHeld)
	{
		if (this.IsTowing && this.currentGait == this.maxTowingGait)
		{
			return;
		}
		global::RidableHorse.GaitType gaitType = this.currentGait + 1;
		if ((gaitType == global::RidableHorse.GaitType.Gallop && (!sprintHeld || !this.CanStartGalloping())) || (gaitType == global::RidableHorse.GaitType.Trot && this.IsSwimming))
		{
			return;
		}
		if (this.currentGait < global::RidableHorse.GaitType.Gallop)
		{
			this.currentGait += 1;
		}
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x0011426C File Offset: 0x0011246C
	private bool CanGallop()
	{
		return this.GetStaminaFraction() > 0f && UnityEngine.Time.time - this.lastRoughTerrainTime > 2.5f;
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x00114290 File Offset: 0x00112490
	private bool CanCanter()
	{
		return UnityEngine.Time.time - this.lastRoughTerrainTime > 1.5f;
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x001142A8 File Offset: 0x001124A8
	private bool CanStartGalloping()
	{
		return this.GetStaminaFraction() > 0.04f;
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x001142B8 File Offset: 0x001124B8
	public void RetrogradeGait()
	{
		if (this.currentGait > global::RidableHorse.GaitType.Walk)
		{
			this.currentGait = (global::RidableHorse.GaitType)(this.currentGait - global::RidableHorse.GaitType.Trot);
		}
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x001142D4 File Offset: 0x001124D4
	private void ApplyHandBrake()
	{
		Vector3 a = Vector3.ProjectOnPlane(Vector3.down, this.averagedUp);
		this.rigidBody.AddForce(-a * this.rigidBody.mass * 10f, ForceMode.Force);
		this.wheelCollider.brakeTorque = 10000f;
		this.wheelCollider.motorTorque = 0f;
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x00114340 File Offset: 0x00112540
	private void AlignWithNormal(Vector3 normal, bool force = false)
	{
		Vector3 normalized = normal.normalized;
		Vector3 vector = Vector3.ProjectOnPlane(base.transform.forward, normalized).normalized;
		if (vector == Vector3.zero)
		{
			vector = base.transform.forward;
		}
		Quaternion quaternion = Quaternion.LookRotation(vector, Vector3.up);
		Quaternion rot = force ? quaternion : Quaternion.Slerp(this.rigidBody.rotation, quaternion, 5f * UnityEngine.Time.fixedDeltaTime);
		this.rigidBody.MoveRotation(rot);
	}

	// Token: 0x06002B79 RID: 11129 RVA: 0x001143C4 File Offset: 0x001125C4
	public void UpdateGroundNormal()
	{
		using (TimeWarning.New("RidableHorse.UpdateGroundNormal", 0))
		{
			int num = 0;
			bool flag = false;
			List<Vector3> list = Facepunch.Pool.Get<List<Vector3>>();
			Vector3 a = Vector3.zero;
			Vector3 vector = this.averagedUp;
			for (int i = 0; i < this.groundSampleOffsets.Length; i++)
			{
				Vector3 origin = this.groundSampleOffsets[i].position + Vector3.up;
				RaycastHit raycastHit;
				if (global::GamePhysics.Trace(new Ray(origin, Vector3.down), 0f, out raycastHit, 1.2f, 1503731969, QueryTriggerInteraction.Ignore, this))
				{
					Vector3 normal = raycastHit.normal;
					num++;
					if (i == this.groundSampleOffsets.Length - 1)
					{
						flag = true;
					}
					vector += normal;
					list.Add(normal);
					a += normal;
				}
				else
				{
					vector += Vector3.up;
					list.Add(Vector3.up);
					a += Vector3.up;
				}
			}
			this.isGrounded = (num >= 2);
			if (!this.IsSwimming && !flag && this.throttleInput == 0f)
			{
				this.throttleInput = 1f;
			}
			Vector3 normalized = (a / (float)list.Count).normalized;
			float num2 = 0f;
			for (int j = 0; j < list.Count; j++)
			{
				float num3 = Vector3.Angle(list[j], normalized);
				num2 += num3;
			}
			this.normalVariation = num2 / (float)list.Count;
			if (this.normalVariation > 25f && !this.onIdealTerrain)
			{
				this.lastRoughTerrainTime = UnityEngine.Time.time;
			}
			vector += Vector3.up;
			vector /= (float)(this.groundSampleOffsets.Length + 1);
			vector.Normalize();
			if (this.normalVariation < 10f || Vector3.Dot(this.targetUp, vector) < 0.99f)
			{
				this.targetUp = vector;
			}
			this.averagedUp = Vector3.Lerp(this.averagedUp, this.targetUp, UnityEngine.Time.fixedDeltaTime * this.groundAlignmentSpeed);
			this.groundAngle = Vector3.Angle(normalized, Vector3.up);
			Facepunch.Pool.FreeUnmanaged<Vector3>(ref list);
		}
	}

	// Token: 0x06002B7A RID: 11130 RVA: 0x0011461C File Offset: 0x0011281C
	private void SetWheelStiffness(float forward, float sideways)
	{
		WheelFrictionCurve forwardFriction = this.wheelCollider.forwardFriction;
		WheelFrictionCurve sidewaysFriction = this.wheelCollider.sidewaysFriction;
		forwardFriction.stiffness = forward;
		sidewaysFriction.stiffness = sideways;
		this.wheelCollider.forwardFriction = forwardFriction;
		this.wheelCollider.sidewaysFriction = sidewaysFriction;
	}

	// Token: 0x06002B7B RID: 11131 RVA: 0x0011466C File Offset: 0x0011286C
	private void AutoAvoidObstacles()
	{
		if (this.currentAvoidanceState == global::RidableHorse.HorseAvoidanceState.Normal && this.GetSpeedFraction() < 0.1f)
		{
			this.avoidanceSteeringInput = 0;
			return;
		}
		float num = Mathf.Lerp(this.avoidanceDetectionDistance.x, this.avoidanceDetectionDistance.y, this.GetSpeedFraction());
		Vector3 a = (this.rigidBody.velocity.sqrMagnitude > 0.01f) ? this.rigidBody.velocity.normalized : base.transform.forward;
		Vector3 a2 = base.transform.right * this.steerInput * 0.4f;
		Vector3 normalized = (a + a2 * 0.4f).normalized;
		this.avoidanceScanDirection = Vector3.Lerp(this.avoidanceScanDirection, normalized, UnityEngine.Time.deltaTime * 5f).normalized;
		if (this.currentAvoidanceState == global::RidableHorse.HorseAvoidanceState.Normal && UnityEngine.Time.time < this.nextAutoAvoidanceCheckTime)
		{
			return;
		}
		this.nextAutoAvoidanceCheckTime = UnityEngine.Time.time + UnityEngine.Random.Range(0.1f, 0.2f);
		global::RidableHorse.HorseAvoidanceState horseAvoidanceState = this.currentAvoidanceState;
		if (horseAvoidanceState == global::RidableHorse.HorseAvoidanceState.Normal)
		{
			global::BaseEntity baseEntity;
			if (this.DetectObstacleAhead(num, this.avoidanceScanDirection, out baseEntity))
			{
				this.currentAvoidanceState = global::RidableHorse.HorseAvoidanceState.AvoidingObstacle;
			}
			this.avoidanceSteeringInput = 0;
			return;
		}
		if (horseAvoidanceState != global::RidableHorse.HorseAvoidanceState.AvoidingObstacle)
		{
			return;
		}
		int num2 = this.DetermineAvoidanceDirection(num);
		this.avoidanceSteeringInput = num2;
		global::BaseEntity baseEntity2;
		if (!this.DetectObstacleAhead(num, base.transform.forward, out baseEntity2))
		{
			if (this.steerInput != 0f && this.steerInput != (float)this.avoidanceSteeringInput)
			{
				this.currentAvoidanceState = global::RidableHorse.HorseAvoidanceState.Normal;
				this.avoidanceSteeringInput = 0;
				return;
			}
			this.currentAvoidanceState = global::RidableHorse.HorseAvoidanceState.Normal;
			this.avoidanceSteeringInput = 0;
		}
	}

	// Token: 0x06002B7C RID: 11132 RVA: 0x00114814 File Offset: 0x00112A14
	private bool DetectObstacleAhead(float distance, Vector3 direction, out global::BaseEntity avoidedEnt)
	{
		avoidedEnt = null;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.SphereCast(base.transform.position + base.transform.forward + Vector3.up * 1f, this.avoidanceSphereRadius, direction, out raycastHit, distance, this.avoidanceObstacleMask))
		{
			global::BaseEntity baseEntity = raycastHit.collider.ToBaseEntity(false);
			if (baseEntity is global::TreeEntity)
			{
				avoidedEnt = baseEntity;
				return true;
			}
			if (baseEntity is global::ResourceEntity)
			{
				UnityEngine.Physics.IgnoreCollision(this.wheelCollider, raycastHit.collider);
			}
		}
		return false;
	}

	// Token: 0x06002B7D RID: 11133 RVA: 0x001148A8 File Offset: 0x00112AA8
	private int DetermineAvoidanceDirection(float detectDistance)
	{
		Vector3 normalized = (base.transform.forward + base.transform.right * 0.5f).normalized;
		Vector3 normalized2 = (base.transform.forward - base.transform.right * 0.5f).normalized;
		float num = this.CheckSideClearance(normalized, detectDistance);
		float num2 = this.CheckSideClearance(normalized2, detectDistance);
		if (num <= num2)
		{
			return -1;
		}
		return 1;
	}

	// Token: 0x06002B7E RID: 11134 RVA: 0x00114928 File Offset: 0x00112B28
	private float CheckSideClearance(Vector3 direction, float distance)
	{
		RaycastHit raycastHit;
		if (!UnityEngine.Physics.SphereCast(base.transform.position + Vector3.up * 1f, this.avoidanceSphereRadius, direction, out raycastHit, distance, this.avoidanceObstacleMask))
		{
			return distance;
		}
		if (raycastHit.collider.ToBaseEntity(false) is global::TreeEntity)
		{
			return raycastHit.distance;
		}
		return distance;
	}

	// Token: 0x06002B7F RID: 11135 RVA: 0x00114990 File Offset: 0x00112B90
	public void OnRagdollCollisionEnter(Collision collision)
	{
		this.OnLanded(Mathf.Abs(collision.relativeVelocity.y));
	}

	// Token: 0x06002B80 RID: 11136 RVA: 0x001149A8 File Offset: 0x00112BA8
	protected void OnCollisionEnter(Collision collision)
	{
		if (base.isServer)
		{
			this.ProcessCollision(collision, this.rigidBody);
		}
	}

	// Token: 0x06002B81 RID: 11137 RVA: 0x001149C0 File Offset: 0x00112BC0
	protected void ProcessCollision(Collision collision, Rigidbody ourRigidbody)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		float num = collision.relativeVelocity.magnitude * this.rigidBody.mass;
		float value = Vector3.Dot(-collision.contacts[0].normal, base.transform.forward);
		float num2 = Mathf.Lerp(0.2f, 1f, Mathf.Clamp01(value));
		num *= num2;
		if (this.QueueCollisionDamage(this, num) > 0f)
		{
			base.TryShowCollisionFX(collision);
		}
	}

	// Token: 0x06002B82 RID: 11138 RVA: 0x00114A68 File Offset: 0x00112C68
	private float QueueCollisionDamage(global::BaseEntity hitEntity, float forceMagnitude)
	{
		float num = Mathf.InverseLerp(this.minCollisionDamageForce, this.maxCollisionDamageForce, forceMagnitude);
		if (num > 0f)
		{
			float num2 = Mathf.Lerp(1f, 200f, num) * this.collisionDamageMultiplier;
			float num3;
			if (this.damageSinceLastTick.TryGetValue(hitEntity, out num3))
			{
				if (num3 < num2)
				{
					this.damageSinceLastTick[hitEntity] = num2;
				}
			}
			else
			{
				this.damageSinceLastTick[hitEntity] = num2;
			}
		}
		return num;
	}

	// Token: 0x06002B83 RID: 11139 RVA: 0x00114ADC File Offset: 0x00112CDC
	protected virtual void DoCollisionDamage(global::BaseEntity hitEntity, float damage)
	{
		this.lastCrashDamage = damage;
		if (damage > this.playerDamageThreshold)
		{
			float damage2 = (damage - this.playerDamageThreshold) / 4f;
			this.DamageAllRiders(damage2);
		}
		if (damage > this.playerRagdollThreshold)
		{
			Vector3 mountRagdollVelocity = this.GetMountRagdollVelocity(base.GetDriver());
			this.RagdollAllRiders(mountRagdollVelocity);
		}
		base.Hurt(damage, Rust.DamageType.Collision, this, false);
		if (damage > this.playerRagdollThreshold && !this.IsDead() && !base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			this.RagdollHorse();
		}
	}

	// Token: 0x06002B84 RID: 11140 RVA: 0x00114B5C File Offset: 0x00112D5C
	private void OnLanded(float impactSpeed)
	{
		float num = this.DamageFromFalling(impactSpeed, true);
		if (num == 0f)
		{
			return;
		}
		base.Hurt(num, Rust.DamageType.Fall, this, false);
		base.TryShowCollisionFX(base.transform.position);
		if (num > this.playerDamageThreshold)
		{
			float damage = (num - this.playerDamageThreshold) / 4f;
			this.DamageAllRiders(damage);
		}
		if (num > 100f)
		{
			this.RagdollAllRiders(default(Vector3));
		}
	}

	// Token: 0x06002B85 RID: 11141 RVA: 0x00114BD0 File Offset: 0x00112DD0
	private float DamageFromFalling(float impactSpeed, bool checkAirtime)
	{
		float result = 0f;
		if (impactSpeed > 5f && (!checkAirtime || this.airTime > 0.4f))
		{
			result = (impactSpeed - 5f) * 10f;
		}
		return result;
	}

	// Token: 0x06002B86 RID: 11142 RVA: 0x00114C0C File Offset: 0x00112E0C
	private void DamageAllRiders(float damage)
	{
		global::BasePlayer driver = base.GetDriver();
		if (driver != null && !driver.IsDead())
		{
			driver.Hurt(damage, Rust.DamageType.Collision, this, false);
		}
		global::BasePlayer passenger = base.GetPassenger();
		if (passenger != null && !passenger.IsDead())
		{
			passenger.Hurt(damage, Rust.DamageType.Collision, this, false);
		}
	}

	// Token: 0x06002B87 RID: 11143 RVA: 0x00114C60 File Offset: 0x00112E60
	private void RagdollAllRiders(Vector3 force = default(Vector3))
	{
		global::BasePlayer driver = base.GetDriver();
		if (driver != null && !driver.IsDead())
		{
			driver.Ragdoll(force, true, false, false, null);
		}
		global::BasePlayer passenger = base.GetPassenger();
		if (passenger != null && !passenger.IsDead())
		{
			passenger.Ragdoll(force, true, false, false, null);
		}
	}

	// Token: 0x06002B88 RID: 11144 RVA: 0x00114CB4 File Offset: 0x00112EB4
	public override global::GameObjectRef GetCollisionFX()
	{
		return this.collisionEffect;
	}

	// Token: 0x06002B89 RID: 11145 RVA: 0x00114CBC File Offset: 0x00112EBC
	public override Vector3 GetMountRagdollVelocity(global::BasePlayer player)
	{
		float d = Mathf.Clamp(this.lastCrashDamage, 0f, 75f);
		return base.transform.forward * d * 0.25f;
	}

	// Token: 0x06002B8A RID: 11146 RVA: 0x00114CFC File Offset: 0x00112EFC
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		return Mathf.Abs(this.GetSpeed()) * 1f;
	}

	// Token: 0x06002B8B RID: 11147 RVA: 0x00114D10 File Offset: 0x00112F10
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
	}

	// Token: 0x06002B8C RID: 11148 RVA: 0x00114D14 File Offset: 0x00112F14
	[ServerVar]
	public static void Ragdoll(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		List<global::RidableHorse> list = Facepunch.Pool.Get<List<global::RidableHorse>>();
		global::Vis.Entities<global::RidableHorse>(basePlayer.eyes.position, basePlayer.eyes.position + basePlayer.eyes.HeadForward() * 5f, 0f, list, -1, QueryTriggerInteraction.Collide);
		foreach (global::RidableHorse ridableHorse in list)
		{
			ridableHorse.RagdollHorse();
		}
		Facepunch.Pool.FreeUnmanaged<global::RidableHorse>(ref list);
	}

	// Token: 0x06002B8D RID: 11149 RVA: 0x00114DBC File Offset: 0x00112FBC
	public void RagdollHorse()
	{
		if (!ConVar.Physics.allowhorsetempragdoll)
		{
			this.DismountAllPlayers();
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			return;
		}
		this.DismountAllPlayers();
		this.CreateRagdoll(base.transform.position, base.transform.rotation);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002B8E RID: 11150 RVA: 0x00114E1C File Offset: 0x0011301C
	private void CreateRagdoll(Vector3 position, Quaternion rotation)
	{
		global::BaseAnimalRagdoll baseAnimalRagdoll = global::GameManager.server.CreateEntity(this.ragdollPrefab.resourcePath, default(Vector3), default(Quaternion), true) as global::BaseAnimalRagdoll;
		if (baseAnimalRagdoll != null)
		{
			baseAnimalRagdoll.transform.SetPositionAndRotation(position, rotation);
		}
		global::Ragdoll ragdoll = (baseAnimalRagdoll != null) ? baseAnimalRagdoll.GetComponent<global::Ragdoll>() : null;
		if (ragdoll != null)
		{
			ragdoll.simOnServer = true;
		}
		if (baseAnimalRagdoll != null)
		{
			baseAnimalRagdoll.InitFromEnt(this);
		}
		if (baseAnimalRagdoll != null)
		{
			baseAnimalRagdoll.Spawn();
		}
		base.gameObject.SetIgnoreCollisions(baseAnimalRagdoll.gameObject, true);
	}

	// Token: 0x06002B8F RID: 11151 RVA: 0x00114EAC File Offset: 0x001130AC
	private void OnRagdollStartServer()
	{
		this.TowDetach();
		this.SetLeading(null);
		this.rigidBody.isKinematic = true;
		this.wheelCollider.enabled = false;
		this.SetWorldColliders(false);
		this.serverLegsAnimator.enabled = false;
	}

	// Token: 0x06002B90 RID: 11152 RVA: 0x00114EE8 File Offset: 0x001130E8
	private void OnRagdollEndServer()
	{
		this.rigidBody.isKinematic = false;
		this.wheelCollider.enabled = true;
		this.currentGait = global::RidableHorse.GaitType.Walk;
		this.UpdateGroundNormal();
		this.averagedUp = this.targetUp;
		this.AlignWithNormal(this.targetUp, true);
		this.isGrounded = true;
		this.airTime = 0f;
		this.lastMovingTime = UnityEngine.Time.time;
		this.SetWorldColliders(true);
		this.ResetBonesPositions();
		this.serverLegsAnimator.enabled = true;
		this.damageSinceLastTick.Clear();
		this.rigidBody.WakeUp();
	}

	// Token: 0x06002B91 RID: 11153 RVA: 0x00114F80 File Offset: 0x00113180
	private void SetWorldColliders(bool enabled)
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		base.GetComponentsInChildren<Collider>(list);
		foreach (Collider collider in list)
		{
			if (collider.IsOnLayer(Rust.Layer.Vehicle_World))
			{
				collider.enabled = enabled;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
	}

	// Token: 0x06002B92 RID: 11154 RVA: 0x00114FEC File Offset: 0x001131EC
	private void UpdateOnTerrain()
	{
		if (UnityEngine.Time.time < this.nextTerrainCheckTime)
		{
			return;
		}
		this.nextTerrainCheckTime = UnityEngine.Time.time + UnityEngine.Random.Range(0.5f, 1f);
		this.onIdealTerrain = false;
		this.onWaterTopology = false;
		if (global::TerrainMeta.TopologyMap != null)
		{
			int topology = global::TerrainMeta.TopologyMap.GetTopology(base.transform.position);
			if ((topology & 526336) != 0)
			{
				this.onIdealTerrain = true;
			}
			if ((topology & 82048) != 0)
			{
				this.onWaterTopology = true;
			}
		}
	}

	// Token: 0x06002B93 RID: 11155 RVA: 0x00115074 File Offset: 0x00113274
	public void UpdateStamina(float delta)
	{
		if (this.currentGait == global::RidableHorse.GaitType.Gallop)
		{
			this.UseStamina(delta);
			return;
		}
		if (this.IsSwimming)
		{
			this.UseStamina(delta * 0.5f);
			return;
		}
		if (this.currentStamina != this.currentMaxStamina)
		{
			this.ReplenishStamina(this.GetStaminaReplenishRatio() * delta);
		}
	}

	// Token: 0x06002B94 RID: 11156 RVA: 0x001150C4 File Offset: 0x001132C4
	public void UseStamina(float amount)
	{
		if (this.onIdealTerrain)
		{
			amount *= 0.5f;
		}
		this.currentStamina -= amount;
		if (this.currentStamina <= 0f)
		{
			this.currentStamina = 0f;
		}
	}

	// Token: 0x06002B95 RID: 11157 RVA: 0x00115100 File Offset: 0x00113300
	private float GetStaminaReplenishRatio()
	{
		return this.GetCurrentGait().staminaReplenishRatio;
	}

	// Token: 0x06002B96 RID: 11158 RVA: 0x00115110 File Offset: 0x00113310
	public void ReplenishStamina(float amount)
	{
		float num = 1f + Mathf.InverseLerp(this.maxStamina * 0.5f, this.maxStamina, this.currentMaxStamina);
		amount *= num;
		amount = Mathf.Min(this.currentMaxStamina - this.currentStamina, amount);
		float num2 = Mathf.Min(this.currentMaxStamina - this.staminaCoreLossRatio * amount, amount * this.staminaCoreLossRatio);
		this.currentMaxStamina = Mathf.Clamp(this.currentMaxStamina - num2, 0f, this.maxStamina);
		this.currentStamina = Mathf.Clamp(this.currentStamina + num2 / this.staminaCoreLossRatio, 0f, this.currentMaxStamina);
		if (this.currentStamina == this.currentMaxStamina)
		{
			this.OnStaminaReplenished();
		}
	}

	// Token: 0x06002B97 RID: 11159 RVA: 0x001151D0 File Offset: 0x001133D0
	private void OnStaminaReplenished()
	{
		this.UpdateClients(true);
	}

	// Token: 0x06002B98 RID: 11160 RVA: 0x001151DC File Offset: 0x001133DC
	public void ReplenishStaminaCore(float calories, float hydration)
	{
		float num = calories * this.calorieToStaminaRatio;
		float num2 = hydration * this.hydrationToStaminaRatio;
		num2 = Mathf.Min(this.maxStaminaCoreFromWater - this.currentMaxStamina, num2);
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		float num3 = num + num2;
		this.currentMaxStamina = Mathf.Clamp(this.currentMaxStamina + num3, 0f, this.maxStamina);
		this.currentStamina = Mathf.Clamp(this.currentStamina + num3, 0f, this.currentMaxStamina);
	}

	// Token: 0x06002B99 RID: 11161 RVA: 0x0011525C File Offset: 0x0011345C
	public void SetLeading(global::BasePlayer target)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved16, target != null, false, true);
		if (target == this.leadingPlayer)
		{
			return;
		}
		if (target != null)
		{
			this.playerLeadingId = target.net.ID;
			this.inputProvider = new global::AIHorseInputProvider(this, target.transform, 3f);
			global::PlayerModifiers.AddToPlayer(target, this.pullingPlayerModifiers, 1f, 1f);
		}
		else
		{
			this.leadingPlayer.modifiers.RemoveFromSource(global::Modifier.ModifierSource.Interaction);
			this.playerLeadingId = default(NetworkableId);
		}
		this.leadingPlayer = target;
		base.SendNetworkUpdateImmediate();
		this.LeadingChanged();
		if (this.leadingPlayer == null)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StopLeading"));
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StartLeading"));
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x00115334 File Offset: 0x00113534
	public void LeadingChanged()
	{
		if (!this.IsLeading)
		{
			this.TryToHitch();
		}
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x00115344 File Offset: 0x00113544
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void SERVER_Lead(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		bool flag = msg.read.Bool();
		if (flag)
		{
			if (!this.CanLead(player))
			{
				return;
			}
		}
		else if (!this.CanStopLead(player))
		{
			return;
		}
		if (Interface.CallHook("OnHorseLead", this, player) != null)
		{
			return;
		}
		this.SetLeading(flag ? player : null);
	}

	// Token: 0x06002B9C RID: 11164 RVA: 0x001153A4 File Offset: 0x001135A4
	public bool CanStand()
	{
		return this.nextStandTime <= UnityEngine.Time.time && !(this.mountPoints[0].mountable == null) && this.IsStandCollisionClear();
	}

	// Token: 0x06002B9D RID: 11165 RVA: 0x001153D8 File Offset: 0x001135D8
	public virtual bool IsStandCollisionClear()
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::Vis.Colliders<Collider>(this.mountPoints[0].mountable.eyePositionOverride.transform.position - base.transform.forward * 1f, 2f, list, 2162689, QueryTriggerInteraction.Collide);
		int num = (list.Count > 0) ? 1 : 0;
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return num == 0;
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06002B9E RID: 11166 RVA: 0x0011544C File Offset: 0x0011364C
	private global::VehicleTerrainHandler.Surface OnSurface
	{
		get
		{
			if (this.terrainHandler == null)
			{
				return global::VehicleTerrainHandler.Surface.Default;
			}
			return this.terrainHandler.OnSurface;
		}
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06002B9F RID: 11167 RVA: 0x00115464 File Offset: 0x00113664
	protected override float PositionTickRate
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x06002BA0 RID: 11168 RVA: 0x0011546C File Offset: 0x0011366C
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x06002BA1 RID: 11169 RVA: 0x00115474 File Offset: 0x00113674
	public override void ServerInit()
	{
		this.InitContainers();
		this.SetBreed(UnityEngine.Random.Range(0, this.breeds.Length));
		base.SetFlag(global::BaseEntity.Flags.Reserved16, false, false, true);
		this.baseHorseProtection = this.baseProtection;
		this.riderProtection = ScriptableObject.CreateInstance<global::ProtectionProperties>();
		this.baseProtection = ScriptableObject.CreateInstance<global::ProtectionProperties>();
		this.baseProtection.Add(this.baseHorseProtection, 1f);
		this.rigidBody.centerOfMass = this.centreOfMassTransform.localPosition;
		this.terrainHandler = new global::VehicleTerrainHandler(this);
		this.towingTrigger.OnEntityEnterTrigger = new Action<global::BaseNetworkable>(this.HandleTowTrigger);
		this.towingTrigger.OnEntityLeaveTrigger = new Action<global::BaseNetworkable>(this.HandleTowTriggerLeave);
		this.towingAttachment = new global::TowingAttachment<global::RidableHorse>(this);
		base.ServerInit();
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.333f, 0.1f);
		base.InvokeRandomized(new Action(this.HorseDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
		this.SpawnWildSaddle();
		this.EquipmentUpdate();
		if (this.modifiers != null)
		{
			this.modifiers.ServerInit(this);
		}
	}

	// Token: 0x06002BA2 RID: 11170 RVA: 0x001155B8 File Offset: 0x001137B8
	public override void PreServerLoad()
	{
		base.PreServerLoad();
		this.CreateInventories(false);
	}

	// Token: 0x06002BA3 RID: 11171 RVA: 0x001155C8 File Offset: 0x001137C8
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		this.ReleaseInventories();
	}

	// Token: 0x06002BA4 RID: 11172 RVA: 0x001155D8 File Offset: 0x001137D8
	private void ServerFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		if ((old & global::BaseEntity.Flags.Reserved3) != (global::BaseEntity.Flags)0 && (next & global::BaseEntity.Flags.Reserved3) != (global::BaseEntity.Flags)0)
		{
			base.InvokeRepeating(new Action(this.EatFromHitch), UnityEngine.Random.Range(1f, 2f), 2f);
		}
		if ((next & global::BaseEntity.Flags.Reserved13) != (global::BaseEntity.Flags)0 && (next & global::BaseEntity.Flags.Reserved14) != (global::BaseEntity.Flags)0)
		{
			this.TowDetach();
		}
		bool flag = (old & global::BaseEntity.Flags.Reserved12) > (global::BaseEntity.Flags)0;
		bool flag2 = (next & global::BaseEntity.Flags.Reserved12) > (global::BaseEntity.Flags)0;
		if (!flag && flag2)
		{
			this.OnRagdollStartServer();
			return;
		}
		if (flag && !flag2)
		{
			this.OnRagdollEndServer();
		}
	}

	// Token: 0x06002BA5 RID: 11173 RVA: 0x00115668 File Offset: 0x00113868
	private void SpawnWildSaddle()
	{
		this.SetSeatCount(1);
	}

	// Token: 0x06002BA6 RID: 11174 RVA: 0x00115674 File Offset: 0x00113874
	public void SetForSale()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		this.SetSeatCount(0);
	}

	// Token: 0x06002BA7 RID: 11175 RVA: 0x0011568C File Offset: 0x0011388C
	protected override bool IsSeatClipping(global::BaseMountable mountable, Vector3 startPos, float radius, int mask, Vector3 seatPos, Vector3 direction)
	{
		radius *= 0.5f;
		return base.IsSeatClipping(mountable, startPos, radius, mask, seatPos, direction);
	}

	// Token: 0x06002BA8 RID: 11176 RVA: 0x001156A8 File Offset: 0x001138A8
	protected override int GetClipCheckMask()
	{
		return base.GetClipCheckMask() & -1073741825;
	}

	// Token: 0x06002BA9 RID: 11177 RVA: 0x001156B8 File Offset: 0x001138B8
	private bool IsHorseClipping()
	{
		Matrix4x4 localToWorldMatrix = this.clippingMountCheckCollider.transform.localToWorldMatrix;
		Vector3 a = localToWorldMatrix.MultiplyPoint3x4(this.clippingMountCheckCollider.center);
		Vector3 vector = Vector3.zero;
		vector[this.clippingMountCheckCollider.direction] = 1f;
		vector = localToWorldMatrix.MultiplyVector(vector);
		float num = this.clippingMountCheckCollider.radius * 0.9f;
		float d = 0.5f * this.clippingMountCheckCollider.height * 0.9f - num;
		Vector3 point = a + vector * d;
		Vector3 point2 = a - vector * d;
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapCapsule(point, point2, num, list, 1235583233, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < list.Count; i++)
		{
			global::BaseEntity baseEntity = list[i].ToBaseEntity(false);
			if (baseEntity != null && (baseEntity.isClient != base.isClient || baseEntity == this))
			{
				list.RemoveUnordered(i);
				i--;
			}
		}
		bool result = list.Count > 0;
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06002BAA RID: 11178 RVA: 0x001157DC File Offset: 0x001139DC
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (this.IsForSale)
		{
			return;
		}
		if (!this.MountEligable(player))
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			return;
		}
		if (this.IsPlayerTooHeavy(player))
		{
			return;
		}
		if (!this.CanPlayerSeeSaddlePoint(player))
		{
			return;
		}
		if (this.IsHorseClipping())
		{
			return;
		}
		global::BaseMountable baseMountable;
		if (this.HasSingleSaddle && !player.IsRestrained)
		{
			baseMountable = this.mountPoints[0].mountable;
		}
		else
		{
			if (!this.HasDoubleSaddle)
			{
				return;
			}
			baseMountable = ((base.HasDriver() || player.IsRestrained) ? this.mountPoints[2].mountable : this.mountPoints[1].mountable);
		}
		if (baseMountable != null)
		{
			baseMountable.AttemptMount(player, doMountChecks);
		}
	}

	// Token: 0x06002BAB RID: 11179 RVA: 0x001158A4 File Offset: 0x00113AA4
	public override void PlayerMounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerMounted(player, seat);
		this.UpdateClients();
		this.TryLeaveHitch();
		if (this.IsLeading)
		{
			this.SetLeading(null);
		}
		if (base.IsDriver(player))
		{
			this.playerServerCollider.gameObject.SetActive(true);
			this.inputProvider = new global::PlayerHorseInputProvider(player);
		}
		if (base.IsPassenger(player))
		{
			this.playerServerColliderRear.gameObject.SetActive(true);
		}
		base.InvokeRepeating(new Action(this.SaveTraveledDistance), 10f, 10f);
		base.InvokeRepeating(new Action(this.PostPlayerLateUpdate), 0f, 0f);
	}

	// Token: 0x06002BAC RID: 11180 RVA: 0x0011594C File Offset: 0x00113B4C
	public override void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerDismounted(player, seat);
		this.UpdateClients(true);
		if (base.NumMounted() == 0)
		{
			this.TryToHitch();
		}
		if (base.GetDriver() == null)
		{
			this.playerServerCollider.gameObject.SetActive(false);
			this.inputProvider = null;
		}
		if (base.GetPassenger() == null)
		{
			this.playerServerColliderRear.gameObject.SetActive(false);
		}
		base.CancelInvoke(new Action(this.SaveTraveledDistance));
		base.CancelInvoke(new Action(this.PostPlayerLateUpdate));
		this.lastRiddenTime = UnityEngine.Time.time;
	}

	// Token: 0x06002BAD RID: 11181 RVA: 0x001159EC File Offset: 0x00113BEC
	private void PostPlayerLateUpdate()
	{
		if (!this.AnyMounted())
		{
			return;
		}
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
		{
			if (!(mountPointInfo.mountable == null) && !(mountPointInfo.mountable.GetMounted() == null))
			{
				mountPointInfo.mountable.MountedPlayerSync();
			}
		}
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x00115A70 File Offset: 0x00113C70
	private void SetSeatCount(int count)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, false);
		if (count == 1)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved9, true, false, false);
		}
		else if (count == 2)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, false);
		}
		this.UpdateMountFlags();
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x00115AC8 File Offset: 0x00113CC8
	public override bool IsPlayerSeatSwapValid(global::BasePlayer player, int fromIndex, int toIndex, bool ignoreRestraint)
	{
		return base.IsPlayerSeatSwapValid(player, fromIndex, toIndex, ignoreRestraint) && this.HasSaddle && !this.HasSingleSaddle && (!this.HasDoubleSaddle || toIndex != 0);
	}

	// Token: 0x06002BB0 RID: 11184 RVA: 0x00115AFC File Offset: 0x00113CFC
	public override int MaxMounted()
	{
		return this.GetSeatCapacity();
	}

	// Token: 0x06002BB1 RID: 11185 RVA: 0x00115B04 File Offset: 0x00113D04
	public int GetSeatCapacity()
	{
		if (this.HasDoubleSaddle)
		{
			return 2;
		}
		if (this.HasSingleSaddle)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06002BB2 RID: 11186 RVA: 0x00115B1C File Offset: 0x00113D1C
	public override int NumSwappableSeats()
	{
		return this.mountPoints.Count;
	}

	// Token: 0x06002BB3 RID: 11187 RVA: 0x00115B2C File Offset: 0x00113D2C
	public override void OnDied(global::HitInfo hitInfo)
	{
		global::BaseCorpse baseCorpse = base.DropCorpse(this.corpsePrefab.resourcePath, (global::BasePlayer.PlayerFlags)0, null);
		if (baseCorpse)
		{
			this.SetupCorpse(baseCorpse);
			baseCorpse.Spawn();
			baseCorpse.TakeChildren(this);
		}
		this.SaveTraveledDistance();
		this.TryLeaveHitch();
		this.TowDetach();
		this.RagdollAllRiders(default(Vector3));
		base.Invoke(new Action(base.KillMessage), 0.5f);
		base.OnDied(hitInfo);
	}

	// Token: 0x06002BB4 RID: 11188 RVA: 0x00115BA8 File Offset: 0x00113DA8
	public override void AdminKill()
	{
		this.SaveTraveledDistance();
		this.TryLeaveHitch();
		this.TowDetach();
		this.RagdollAllRiders(default(Vector3));
		base.Invoke(new Action(base.KillMessage), 0.5f);
		base.AdminKill();
	}

	// Token: 0x06002BB5 RID: 11189 RVA: 0x00115BF4 File Offset: 0x00113DF4
	public virtual void SetupCorpse(global::BaseCorpse corpse)
	{
		corpse.flags = this.flags;
		global::LootableCorpse component = corpse.GetComponent<global::LootableCorpse>();
		if (component)
		{
			component.TakeFrom(this, this.storageInventory);
		}
		global::HorseCorpse component2 = corpse.GetComponent<global::HorseCorpse>();
		if (component2)
		{
			component2.breedIndex = this.currentBreedIndex;
		}
	}

	// Token: 0x06002BB6 RID: 11190 RVA: 0x00115C44 File Offset: 0x00113E44
	private void UpdateClients()
	{
		this.UpdateClients(true);
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x00115C50 File Offset: 0x00113E50
	private void UpdateClients(bool force = false)
	{
		if (!force && !this.AnyMounted() && !this.IsLeading)
		{
			return;
		}
		int num = (int)((byte)((this.duckInputDown ? -1f : this.throttleInput) + 1f));
		byte b = (byte)(this.steerInput + 1f);
		byte b2 = (byte)(this.avoidanceSteeringInput + 1);
		byte arg = (byte)(num | (int)b << 2 | (int)b2 << 4);
		byte arg2 = (byte)Mathf.Clamp(this.normalVariation / 100f * 255f, 0f, 255f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_HorseUpdate"), this.currentStamina, this.currentMaxStamina, (byte)this.currentGait, arg, arg2);
	}

	// Token: 0x06002BB8 RID: 11192 RVA: 0x00115CF8 File Offset: 0x00113EF8
	public override void OnMountedPlayerWeightChanged(global::BasePlayer player)
	{
		base.OnMountedPlayerWeightChanged(player);
		if (this.IsPlayerTooHeavy(player))
		{
			player.EnsureDismounted();
		}
	}

	// Token: 0x06002BB9 RID: 11193 RVA: 0x00115D10 File Offset: 0x00113F10
	private void SaveTraveledDistance()
	{
		global::BasePlayer driver = base.GetDriver();
		if (driver == null)
		{
			this.tempDistanceTravelled = 0f;
			return;
		}
		this.kmDistance += this.tempDistanceTravelled / 1000f;
		if (this.kmDistance >= 1f)
		{
			driver.stats.Add("horse_distance_ridden_km", 1, (global::Stats)5);
			this.kmDistance -= 1f;
		}
		driver.stats.Add("horse_distance_ridden", Mathf.FloorToInt(this.tempDistanceTravelled), global::Stats.Steam);
		driver.stats.Save(false);
		this.tempDistanceTravelled = 0f;
	}

	// Token: 0x06002BBA RID: 11194 RVA: 0x00115DB8 File Offset: 0x00113FB8
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		base.ScaleDamageForPlayer(player, info);
		this.riderProtection.Scale(info.damageTypes, 1f);
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06002BBB RID: 11195 RVA: 0x00115DD8 File Offset: 0x00113FD8
	public global::BaseEntity TowEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06002BBC RID: 11196 RVA: 0x00115DDC File Offset: 0x00113FDC
	public Transform TowAnchor
	{
		get
		{
			return this.towingPoint;
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06002BBD RID: 11197 RVA: 0x00115DE4 File Offset: 0x00113FE4
	public Rigidbody TowBody
	{
		get
		{
			return this.rigidBody;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06002BBE RID: 11198 RVA: 0x00115DEC File Offset: 0x00113FEC
	public bool IsTowingAllowed
	{
		get
		{
			return !this.IsTowing;
		}
	}

	// Token: 0x06002BBF RID: 11199 RVA: 0x00115DF8 File Offset: 0x00113FF8
	public void OnTowAttach()
	{
		base.Invoke(delegate()
		{
			this.towingTrigger.SetActive(false);
		}, 0f);
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x00115E14 File Offset: 0x00114014
	public void OnTowDetach()
	{
		base.Invoke(delegate()
		{
			this.towingTrigger.SetActive(true);
		}, 1f);
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x00115E30 File Offset: 0x00114030
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SERVER_RequestTow(global::BaseEntity.RPCMessage msg)
	{
		if (this.towableEntity == null)
		{
			return;
		}
		if (this.IsTowing)
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			return;
		}
		this.TowAttach(msg.player);
		global::Effect.server.Run(this.towingAttachEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x00115E8C File Offset: 0x0011408C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void SERVER_RequestDetach(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsTowing)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.AnyMounted() && player.GetMounted().VehicleParent() != this)
		{
			return;
		}
		this.TowDetach();
		global::Effect.server.Run(this.towingDetachEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06002BC3 RID: 11203 RVA: 0x00115EF8 File Offset: 0x001140F8
	private void TowAttach(global::BasePlayer requester = null)
	{
		if (this.towableEntity == null)
		{
			return;
		}
		if (!this.towableEntity.IsTowingAllowed)
		{
			return;
		}
		if (Vector3.Dot(this.TowAnchor.forward, this.towableEntity.TowAnchor.transform.forward) <= 0.5f)
		{
			if (requester != null)
			{
				requester.ShowToast(global::GameTip.Styles.Error, global::RidableHorse.TowAngleErrorPhrase, false, Array.Empty<string>());
			}
			return;
		}
		this.towingEntityId = this.towableEntity.TowEntity.net.ID;
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_SetTowId"), this.towableEntity.TowEntity.net.ID);
		this.towingAttachment.AttachTo<global::ITowing>(this.towableEntity);
		base.Invoke(delegate()
		{
			this.towingTrigger.SetActive(false);
		}, 0f);
	}

	// Token: 0x06002BC4 RID: 11204 RVA: 0x00115FCC File Offset: 0x001141CC
	private void TowDetach()
	{
		if (!this.IsTowing)
		{
			return;
		}
		this.towingEntityId = default(NetworkableId);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_SetTowId"), default(NetworkableId));
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_CanTow"), false);
		this.towableEntity = null;
		this.towingAttachment.Detach();
	}

	// Token: 0x06002BC5 RID: 11205 RVA: 0x0011602C File Offset: 0x0011422C
	private void ValidateTowableEntity()
	{
		if (this.towableEntity != null)
		{
			this.towingEntityId = this.towableEntity.TowEntity.net.ID;
			return;
		}
		this.towableEntity = (global::BaseNetworkable.serverEntities.Find(this.towingEntityId) as global::ITowing);
	}

	// Token: 0x06002BC6 RID: 11206 RVA: 0x00116078 File Offset: 0x00114278
	private void HandleTowTrigger(global::BaseNetworkable networkable)
	{
		global::ITowing towing = networkable as global::ITowing;
		if (towing == null || towing.IsTowing)
		{
			this.towableEntity = null;
			base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_CanTow"), false);
			return;
		}
		this.towableEntity = towing;
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_CanTow"), true);
	}

	// Token: 0x06002BC7 RID: 11207 RVA: 0x001160C8 File Offset: 0x001142C8
	private void HandleTowTriggerLeave(global::BaseNetworkable networkable)
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_CanTow"), false);
		this.towableEntity = null;
	}

	// Token: 0x06002BC8 RID: 11208 RVA: 0x001160E4 File Offset: 0x001142E4
	public void OnJointBreak(float breakForce)
	{
		this.TowDetach();
	}

	// Token: 0x06002BC9 RID: 11209 RVA: 0x001160EC File Offset: 0x001142EC
	private void HorseDecay()
	{
		if (base.healthFraction == 0f || base.IsDestroyed)
		{
			return;
		}
		if (UnityEngine.Time.time < this.lastRiddenTime + 600f)
		{
			return;
		}
		if (UnityEngine.Time.time < this.lastEatTime + 600f)
		{
			return;
		}
		if (this.IsForSale)
		{
			return;
		}
		if (UnityEngine.Time.time < this.nextDecayTime)
		{
			return;
		}
		float num = 1f / global::RidableHorse.decayMinutes;
		float num2 = (!this.IsOutside()) ? 1f : 0.5f;
		base.Hurt(this.MaxHealth() * num * num2, Rust.DamageType.Decay, this, false);
	}

	// Token: 0x06002BCA RID: 11210 RVA: 0x00116184 File Offset: 0x00114384
	public override void Hurt(global::HitInfo info)
	{
		if (this.IsForSale)
		{
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06002BCB RID: 11211 RVA: 0x00116198 File Offset: 0x00114398
	private void AddDecayDelay(float time)
	{
		if (this.nextDecayTime < UnityEngine.Time.time)
		{
			this.nextDecayTime = UnityEngine.Time.time + 5f;
		}
		this.nextDecayTime += time;
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x001161C8 File Offset: 0x001143C8
	[ServerVar]
	public static void SetHorseBreed(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		int @int = arg.GetInt(0, 0);
		List<global::RidableHorse> list = Facepunch.Pool.Get<List<global::RidableHorse>>();
		global::Vis.Entities<global::RidableHorse>(basePlayer.eyes.position, basePlayer.eyes.position + basePlayer.eyes.HeadForward() * 5f, 0f, list, -1, QueryTriggerInteraction.Collide);
		foreach (global::RidableHorse ridableHorse in list)
		{
			ridableHorse.SetBreed(@int);
		}
		Facepunch.Pool.FreeUnmanaged<global::RidableHorse>(ref list);
	}

	// Token: 0x06002BCD RID: 11213 RVA: 0x00116278 File Offset: 0x00114478
	[ServerVar]
	public static void SetForSale(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			return;
		}
		List<global::RidableHorse> list = Facepunch.Pool.Get<List<global::RidableHorse>>();
		global::Vis.Entities<global::RidableHorse>(basePlayer.eyes.position, basePlayer.eyes.position + basePlayer.eyes.HeadForward() * 5f, 0f, list, -1, QueryTriggerInteraction.Collide);
		foreach (global::RidableHorse ridableHorse in list)
		{
			ridableHorse.SetForSale();
		}
		Facepunch.Pool.FreeUnmanaged<global::RidableHorse>(ref list);
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x00116320 File Offset: 0x00114520
	public override bool AdminFixUp(int tier)
	{
		if (this.IsDead())
		{
			return false;
		}
		this.ReplenishStamina(1000f);
		this.ReplenishStaminaCore(10000f, 10000f);
		return base.AdminFixUp(tier);
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x00116350 File Offset: 0x00114550
	void global::IMedicalToolTarget.OnMedicalToolApplied(global::BasePlayer fromPlayer, global::ItemDefinition itemDef, global::ItemModConsumable consumable, global::MedicalTool medicalToolEntity, bool canRevive)
	{
		foreach (global::ItemModConsumable.ConsumableEffect consumableEffect in consumable.effects)
		{
			if (consumableEffect.type == global::MetabolismAttribute.Type.Health)
			{
				this.Heal(consumableEffect.amount * this.healingMultiplier);
				this.ReplenishStamina(this.staminaReplenishAmount);
			}
		}
		this.modifiers.Add(consumable.modifiers, 1f, 1f);
	}

	// Token: 0x0400177D RID: 6013
	[Header("Breed")]
	public global::HorseBreed[] breeds;

	// Token: 0x0400177E RID: 6014
	public SkinnedMeshRenderer[] bodyRenderers;

	// Token: 0x0400177F RID: 6015
	public SkinnedMeshRenderer[] hairRenderers;

	// Token: 0x04001780 RID: 6016
	private int currentBreedIndex = -1;

	// Token: 0x04001781 RID: 6017
	public global::HorseBreed currentBreed;

	// Token: 0x04001782 RID: 6018
	public global::FakePhysicsRope leadingRope;

	// Token: 0x04001783 RID: 6019
	public global::FakePhysicsRope leadingRope2;

	// Token: 0x04001784 RID: 6020
	[Header("Container")]
	public global::ItemDefinition onlyAllowedItem;

	// Token: 0x04001785 RID: 6021
	public global::ItemContainer.ContentsType allowedContents = global::ItemContainer.ContentsType.Generic;

	// Token: 0x04001786 RID: 6022
	[Space]
	public int maxStackSize;

	// Token: 0x04001787 RID: 6023
	public int numStorageSlots;

	// Token: 0x04001788 RID: 6024
	public int equipmentSlots = 4;

	// Token: 0x04001789 RID: 6025
	public string lootPanelName = "animal";

	// Token: 0x0400178A RID: 6026
	public string storagePanelName = "animal-storage";

	// Token: 0x0400178B RID: 6027
	public bool needsBuildingPrivilegeToUse;

	// Token: 0x0400178C RID: 6028
	public bool isLootable = true;

	// Token: 0x0400178D RID: 6029
	public global::ItemContainer storageInventory;

	// Token: 0x0400178E RID: 6030
	public global::ItemContainer equipmentInventory;

	// Token: 0x0400178F RID: 6031
	public global::ProtectionProperties riderProtection;

	// Token: 0x04001790 RID: 6032
	public global::ProtectionProperties baseHorseProtection;

	// Token: 0x04001791 RID: 6033
	public float equipmentSpeedMod;

	// Token: 0x04001792 RID: 6034
	[SerializeField]
	[Header("Horse")]
	private Animator animator;

	// Token: 0x04001793 RID: 6035
	[SerializeField]
	private Transform centreOfMassTransform;

	// Token: 0x04001794 RID: 6036
	[SerializeField]
	private global::RidableHorseAudio horseAudio;

	// Token: 0x04001795 RID: 6037
	[SerializeField]
	private global::RidableHorseAnimation horseAnimation;

	// Token: 0x04001796 RID: 6038
	[SerializeField]
	private FIMSpace.FProceduralAnimation.LegsAnimator serverLegsAnimator;

	// Token: 0x04001797 RID: 6039
	[SerializeField]
	private global::ScaleBySpeed scaleBySpeedWater;

	// Token: 0x04001798 RID: 6040
	public WheelCollider wheelCollider;

	// Token: 0x04001799 RID: 6041
	public global::GameObjectRef corpsePrefab;

	// Token: 0x0400179A RID: 6042
	[Space]
	public Collider playerServerCollider;

	// Token: 0x0400179B RID: 6043
	public Collider playerServerColliderRear;

	// Token: 0x0400179C RID: 6044
	public CapsuleCollider clippingMountCheckCollider;

	// Token: 0x0400179D RID: 6045
	public global::RidableHorse.Gait[] gaits;

	// Token: 0x0400179E RID: 6046
	public global::RidableHorse.GaitType currentGait;

	// Token: 0x0400179F RID: 6047
	public float gaitProgressionInterval = 1f;

	// Token: 0x040017A0 RID: 6048
	public float gravity = 10f;

	// Token: 0x040017A1 RID: 6049
	public float waterGravity = 1f;

	// Token: 0x040017A2 RID: 6050
	public float groundAlignmentSpeed = 50f;

	// Token: 0x040017A3 RID: 6051
	public float roadSpeedBonus = 1f;

	// Token: 0x040017A4 RID: 6052
	[Space]
	public float reverseSpeedFactor = 0.5f;

	// Token: 0x040017A5 RID: 6053
	public float reverseAccelerationForce = 4000f;

	// Token: 0x040017A6 RID: 6054
	[Space]
	public float rotationResponsiveness = 1f;

	// Token: 0x040017A7 RID: 6055
	[Tooltip("The factor applied to rotationResponsiveness, based on the current speed ratio (0 = stopped, 1 = full speed)")]
	public AnimationCurve rotationResponsivenessCurve;

	// Token: 0x040017A8 RID: 6056
	public Transform[] groundSampleOffsets;

	// Token: 0x040017A9 RID: 6057
	public Vector2 minMaxSlopeAngle = new Vector2(10f, 60f);

	// Token: 0x040017AA RID: 6058
	public AnimationCurve slopeAngleSpeedFactor;

	// Token: 0x040017AB RID: 6059
	[Space]
	[Header("Collision Damage")]
	[SerializeField]
	private global::GameObjectRef collisionEffect;

	// Token: 0x040017AC RID: 6060
	[SerializeField]
	[Tooltip("Ignore low magnitude so e.g. Players running into stationary vehicles doesn't trigger damage or FX")]
	private float minCollisionDamageForce = 20000f;

	// Token: 0x040017AD RID: 6061
	[Tooltip("Cap max magnitude so unusual events can't cause mega damage")]
	[SerializeField]
	private float maxCollisionDamageForce = 2500000f;

	// Token: 0x040017AE RID: 6062
	[Tooltip("Adjust this away from 1.0 if collision damage to this vehicle seems too high or low")]
	[SerializeField]
	private float collisionDamageMultiplier = 1f;

	// Token: 0x040017AF RID: 6063
	[SerializeField]
	private float playerDamageThreshold = 40f;

	// Token: 0x040017B0 RID: 6064
	[SerializeField]
	private float playerRagdollThreshold = 75f;

	// Token: 0x040017B1 RID: 6065
	[SerializeField]
	private float maxAirTimeBeforeRagdoll = 1.5f;

	// Token: 0x040017B2 RID: 6066
	[Header("Towing")]
	public global::TriggerTowing towingTrigger;

	// Token: 0x040017B3 RID: 6067
	public Transform towingPoint;

	// Token: 0x040017B4 RID: 6068
	public global::TowingVisuals towingVisuals;

	// Token: 0x040017B5 RID: 6069
	private NetworkableId towingEntityId;

	// Token: 0x040017B6 RID: 6070
	public global::GameObjectRef towingAttachEffect;

	// Token: 0x040017B7 RID: 6071
	public global::GameObjectRef towingDetachEffect;

	// Token: 0x040017B8 RID: 6072
	[SerializeField]
	private float towingAccelerationBoost = 2f;

	// Token: 0x040017B9 RID: 6073
	[SerializeField]
	private float towingMaxSpeedBoost = 1f;

	// Token: 0x040017BA RID: 6074
	[SerializeField]
	private global::RidableHorse.GaitType maxTowingGait = global::RidableHorse.GaitType.Trot;

	// Token: 0x040017BB RID: 6075
	[Header("Stamina")]
	public float currentStamina = 10f;

	// Token: 0x040017BC RID: 6076
	public float currentMaxStamina = 10f;

	// Token: 0x040017BD RID: 6077
	public float maxStamina = 20f;

	// Token: 0x040017BE RID: 6078
	public float staminaCoreLossRatio = 0.1f;

	// Token: 0x040017BF RID: 6079
	public float staminaCoreSpeedBonus = 3f;

	// Token: 0x040017C0 RID: 6080
	public float calorieToStaminaRatio = 0.1f;

	// Token: 0x040017C1 RID: 6081
	public float hydrationToStaminaRatio = 0.5f;

	// Token: 0x040017C2 RID: 6082
	public float maxStaminaCoreFromWater = 0.5f;

	// Token: 0x040017C3 RID: 6083
	[Header("Purchase")]
	public List<global::RidableHorse.PurchaseOption> PurchaseOptions;

	// Token: 0x040017C4 RID: 6084
	[Header("Saddle")]
	public Translate.Phrase SwapToSingleTitle;

	// Token: 0x040017C5 RID: 6085
	public Translate.Phrase SwapToSingleDescription;

	// Token: 0x040017C6 RID: 6086
	public Sprite SwapToSingleIcon;

	// Token: 0x040017C7 RID: 6087
	public Translate.Phrase SwapToDoubleTitle;

	// Token: 0x040017C8 RID: 6088
	public Translate.Phrase SwapToDoubleDescription;

	// Token: 0x040017C9 RID: 6089
	public Sprite SwapToDoubleIcon;

	// Token: 0x040017CA RID: 6090
	[HideInInspector]
	[SerializeField]
	protected bool[] hasItemTokenCache;

	// Token: 0x040017CB RID: 6091
	[Space]
	public global::SoundPlayer standSound;

	// Token: 0x040017CC RID: 6092
	public global::SoundPlayer slidingSound;

	// Token: 0x040017CD RID: 6093
	private TimeSince timeSinceSlidingSoundPlayed;

	// Token: 0x040017CE RID: 6094
	public global::ParticleSystemContainer skidDust;

	// Token: 0x040017CF RID: 6095
	public global::GameObjectRef ragdollPrefab;

	// Token: 0x040017D0 RID: 6096
	[SerializeField]
	[Header("Pulling")]
	private List<global::ModifierDefintion> pullingPlayerModifiers;

	// Token: 0x040017D1 RID: 6097
	[Header("Avoidance")]
	public float avoidanceSphereRadius = 0.5f;

	// Token: 0x040017D2 RID: 6098
	public Vector2 avoidanceDetectionDistance = new Vector2(3f, 8f);

	// Token: 0x040017D3 RID: 6099
	public LayerMask avoidanceObstacleMask;

	// Token: 0x040017D4 RID: 6100
	[Header("Sliding")]
	public float groundAngleSlideThresholdForced = 50f;

	// Token: 0x040017D5 RID: 6101
	public float groundAngleSlideThreshold = 37f;

	// Token: 0x040017D6 RID: 6102
	public float groundAngleToRecoverFromSlide = 24f;

	// Token: 0x040017D7 RID: 6103
	public float normalVariationSlideThreshold = 2.5f;

	// Token: 0x040017D8 RID: 6104
	[HideInInspector]
	public float normalVariation;

	// Token: 0x040017D9 RID: 6105
	[Header("Healing")]
	[Min(0f)]
	public float healingMultiplier = 4f;

	// Token: 0x040017DA RID: 6106
	[Min(0f)]
	[Tooltip("How much stamina to replenish when healing. Value is not final - scaled further if we have a high stamina core.")]
	public float staminaReplenishAmount = 1f;

	// Token: 0x040017DB RID: 6107
	public global::ItemDefinition[] prohibitedMedicalItems = Array.Empty<global::ItemDefinition>();

	// Token: 0x040017DC RID: 6108
	public const global::BaseEntity.Flags Flag_ForSale = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040017DD RID: 6109
	public const global::BaseEntity.Flags Flag_Hitched = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040017DE RID: 6110
	public const global::BaseEntity.Flags Flag_HideHair = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040017DF RID: 6111
	public const global::BaseEntity.Flags Flag_WoodArmor = global::BaseEntity.Flags.Reserved5;

	// Token: 0x040017E0 RID: 6112
	public const global::BaseEntity.Flags Flag_RoadsignArmor = global::BaseEntity.Flags.Reserved6;

	// Token: 0x040017E1 RID: 6113
	public const global::BaseEntity.Flags Flag_LNYArmor = global::BaseEntity.Flags.Unused23;

	// Token: 0x040017E2 RID: 6114
	public const global::BaseEntity.Flags Flag_Lead = global::BaseEntity.Flags.Reserved16;

	// Token: 0x040017E3 RID: 6115
	public const global::BaseEntity.Flags Flag_HasSingleSaddle = global::BaseEntity.Flags.Reserved9;

	// Token: 0x040017E4 RID: 6116
	public const global::BaseEntity.Flags Flag_HasDoubleSaddle = global::BaseEntity.Flags.Reserved10;

	// Token: 0x040017E5 RID: 6117
	public const global::BaseEntity.Flags Flag_IsRagdolling = global::BaseEntity.Flags.Reserved12;

	// Token: 0x040017E6 RID: 6118
	public const global::BaseEntity.Flags Flag_IsSwimming = global::BaseEntity.Flags.Reserved13;

	// Token: 0x040017E7 RID: 6119
	public const global::BaseEntity.Flags Flag_IsSliding = global::BaseEntity.Flags.Reserved18;

	// Token: 0x040017E8 RID: 6120
	public const global::BaseEntity.Flags Flag_IsInWater = global::BaseEntity.Flags.Reserved19;

	// Token: 0x040017E9 RID: 6121
	private static readonly Translate.Phrase TowAngleErrorPhrase = new Translate.Phrase("horse_tow_error", "Straighten up to tow");

	// Token: 0x040017EA RID: 6122
	private NetworkableId playerLeadingId;

	// Token: 0x040017EC RID: 6124
	[ServerVar(Saved = true, ClientAdmin = true)]
	public static bool debug = false;

	// Token: 0x040017ED RID: 6125
	[ServerVar(Saved = true, ClientAdmin = true)]
	public static bool autoAvoidance = true;

	// Token: 0x040017EE RID: 6126
	[ServerVar(Saved = true, ClientAdmin = true, Default = "1")]
	public static bool throttledGroundAngleUpdate = true;

	// Token: 0x040017EF RID: 6127
	[ServerVar(Saved = true, ClientAdmin = true, Default = "0.05")]
	public static float groundAngleUpdateRate = 0.05f;

	// Token: 0x040017F0 RID: 6128
	[ServerVar(Help = "How long before a horse dies unattended")]
	public static float decayMinutes = 180f;

	// Token: 0x040017F1 RID: 6129
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 2f;

	// Token: 0x040017F2 RID: 6130
	[Header("Bones")]
	public Transform rootBone;

	// Token: 0x040017F3 RID: 6131
	public Transform[] allBones;

	// Token: 0x040017F4 RID: 6132
	private static Vector3[] bonesInitialLocalPos;

	// Token: 0x040017F5 RID: 6133
	[Header("Dung")]
	public global::TriggerBase foodTrigger;

	// Token: 0x040017F6 RID: 6134
	public global::ItemDefinition dungItem;

	// Token: 0x040017F7 RID: 6135
	public Transform dungSpawnPoint;

	// Token: 0x040017F8 RID: 6136
	public float caloriesToDigestPerHour = 100f;

	// Token: 0x040017F9 RID: 6137
	public float dungProducedPerCalorie = 0.1f;

	// Token: 0x040017FA RID: 6138
	[NonSerialized]
	public global::HorseModifiers modifiers;

	// Token: 0x040017FB RID: 6139
	[ServerVar]
	[Help("Scale all rideable animal dung production rates by this value. 0 will disable dung production.")]
	public static float dungTimeScale = 1f;

	// Token: 0x040017FC RID: 6140
	private float nextEatTime;

	// Token: 0x040017FD RID: 6141
	private float lastEatTime = float.NegativeInfinity;

	// Token: 0x040017FE RID: 6142
	private float pendingDungCalories;

	// Token: 0x040017FF RID: 6143
	private float dungProduction;

	// Token: 0x04001800 RID: 6144
	public global::HitchTrough currentHitch;

	// Token: 0x04001801 RID: 6145
	private global::VehicleTerrainHandler terrainHandler;

	// Token: 0x04001802 RID: 6146
	private readonly Dictionary<global::BaseEntity, float> damageSinceLastTick = new Dictionary<global::BaseEntity, float>();

	// Token: 0x04001803 RID: 6147
	private float nextCollisionDamageTime;

	// Token: 0x04001804 RID: 6148
	private float steerInput;

	// Token: 0x04001805 RID: 6149
	private float steerInputDownTime;

	// Token: 0x04001806 RID: 6150
	private float throttleInput;

	// Token: 0x04001807 RID: 6151
	private bool forwardInputDown;

	// Token: 0x04001808 RID: 6152
	private bool backwardInputDown;

	// Token: 0x04001809 RID: 6153
	private bool duckInputDown;

	// Token: 0x0400180A RID: 6154
	private float doubleTapTime = 0.25f;

	// Token: 0x0400180B RID: 6155
	private float lastDuckTapTime = -1f;

	// Token: 0x0400180C RID: 6156
	private bool duckDoubleTapped;

	// Token: 0x0400180D RID: 6157
	private float sprintInputHoldTime;

	// Token: 0x0400180E RID: 6158
	private bool sprintInputJustPressed;

	// Token: 0x0400180F RID: 6159
	private Vector3 targetUp = Vector3.up;

	// Token: 0x04001810 RID: 6160
	private Vector3 averagedUp = Vector3.up;

	// Token: 0x04001811 RID: 6161
	private float groundAngle;

	// Token: 0x04001812 RID: 6162
	protected bool onIdealTerrain;

	// Token: 0x04001813 RID: 6163
	protected bool onWaterTopology;

	// Token: 0x04001814 RID: 6164
	private float nextTerrainCheckTime;

	// Token: 0x04001815 RID: 6165
	private float nextAutoAvoidanceCheckTime;

	// Token: 0x04001816 RID: 6166
	private float nextGroundNormalCheckTime;

	// Token: 0x04001817 RID: 6167
	private TimeSince timeSinceWaterCheck;

	// Token: 0x04001818 RID: 6168
	private TimeSince timeSinceDrowningDamage;

	// Token: 0x04001819 RID: 6169
	private bool wasSleeping;

	// Token: 0x0400181A RID: 6170
	private float lastMovingTime;

	// Token: 0x0400181B RID: 6171
	private const float SLEEP_DELAY = 5f;

	// Token: 0x0400181C RID: 6172
	private const float SLEEP_SPEED = 0.5f;

	// Token: 0x0400181D RID: 6173
	private global::WaterLevel.WaterInfo lastWaterInfo;

	// Token: 0x0400181E RID: 6174
	private float currentWaterFactor;

	// Token: 0x0400181F RID: 6175
	private float airTime;

	// Token: 0x04001820 RID: 6176
	private float slidingTime;

	// Token: 0x04001821 RID: 6177
	private float lastCrashDamage;

	// Token: 0x04001822 RID: 6178
	private Vector3 lastPullerPosition;

	// Token: 0x04001823 RID: 6179
	private float lastYVelocity;

	// Token: 0x04001824 RID: 6180
	public float kmDistance;

	// Token: 0x04001825 RID: 6181
	public float tempDistanceTravelled;

	// Token: 0x04001826 RID: 6182
	private float lastRoughTerrainTime;

	// Token: 0x04001827 RID: 6183
	private bool wasGrounded;

	// Token: 0x0400182A RID: 6186
	private bool isSubmerged;

	// Token: 0x0400182C RID: 6188
	[SerializeField]
	[HideInInspector]
	private float baseDrag;

	// Token: 0x0400182D RID: 6189
	[HideInInspector]
	[SerializeField]
	private float baseAngularDrag;

	// Token: 0x0400182E RID: 6190
	private global::RidableHorse.HorseAvoidanceState currentAvoidanceState;

	// Token: 0x0400182F RID: 6191
	private int avoidanceSteeringInput;

	// Token: 0x04001830 RID: 6192
	private Vector3 avoidanceScanDirection;

	// Token: 0x04001831 RID: 6193
	private float nextStandTime;

	// Token: 0x04001832 RID: 6194
	private global::IHorseInputProvider inputProvider;

	// Token: 0x04001833 RID: 6195
	private global::TowingAttachment<global::RidableHorse> towingAttachment;

	// Token: 0x04001834 RID: 6196
	private global::ITowing towableEntity;

	// Token: 0x04001835 RID: 6197
	private float lastRiddenTime;

	// Token: 0x04001836 RID: 6198
	private float nextDecayTime;

	// Token: 0x02000297 RID: 663
	public enum GaitType : byte
	{
		// Token: 0x04001838 RID: 6200
		Walk,
		// Token: 0x04001839 RID: 6201
		Trot,
		// Token: 0x0400183A RID: 6202
		Canter,
		// Token: 0x0400183B RID: 6203
		Gallop
	}

	// Token: 0x02000298 RID: 664
	[Serializable]
	public struct Gait
	{
		// Token: 0x0400183C RID: 6204
		public global::RidableHorse.GaitType gaitType;

		// Token: 0x0400183D RID: 6205
		public float minSpeed;

		// Token: 0x0400183E RID: 6206
		public float maxSpeed;

		// Token: 0x0400183F RID: 6207
		public float accelerationForce;

		// Token: 0x04001840 RID: 6208
		public float brakingForce;

		// Token: 0x04001841 RID: 6209
		public float turnSpeed;

		// Token: 0x04001842 RID: 6210
		public float staminaReplenishRatio;

		// Token: 0x04001843 RID: 6211
		public bool equipmentScalesMaxSpeed;

		// Token: 0x04001844 RID: 6212
		public bool breedScalesMaxSpeed;
	}

	// Token: 0x02000299 RID: 665
	[Serializable]
	public struct PurchaseOption
	{
		// Token: 0x04001845 RID: 6213
		public global::ItemDefinition tokenItem;

		// Token: 0x04001846 RID: 6214
		public Translate.Phrase title;

		// Token: 0x04001847 RID: 6215
		public Translate.Phrase description;

		// Token: 0x04001848 RID: 6216
		public Sprite icon;

		// Token: 0x04001849 RID: 6217
		public int order;
	}

	// Token: 0x0200029A RID: 666
	public enum HorseAvoidanceState
	{
		// Token: 0x0400184B RID: 6219
		Normal,
		// Token: 0x0400184C RID: 6220
		AvoidingObstacle
	}
}
