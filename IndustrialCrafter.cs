using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200020B RID: 523
public class IndustrialCrafter : global::IndustrialEntity, global::IItemContainerEntity, global::IIdealSlotEntity, global::ILootableEntity, global::IInventoryProvider, global::LootPanel.IHasLootPanel, global::IContainerSounds, global::IIndustrialStorage
{
	// Token: 0x06002364 RID: 9060 RVA: 0x000DC5C8 File Offset: 0x000DA7C8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("IndustrialCrafter.OnRpcMessage", 0))
		{
			if (rpc == 331989034U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenLoot ");
				}
				using (TimeWarning.New("RPC_OpenLoot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(331989034U, "RPC_OpenLoot", this, player, 3f))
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
							this.RPC_OpenLoot(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenLoot", true);
					}
				}
				return true;
			}
			if (rpc == 4167839872U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SvSwitch ");
				}
				using (TimeWarning.New("SvSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4167839872U, "SvSwitch", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4167839872U, "SvSwitch", this, player, 3f))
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
							this.SvSwitch(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SvSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06002365 RID: 9061 RVA: 0x000DC900 File Offset: 0x000DAB00
	// (set) Token: 0x06002366 RID: 9062 RVA: 0x000DC908 File Offset: 0x000DAB08
	public TimeUntilWithDuration jobFinishes { get; private set; }

	// Token: 0x06002367 RID: 9063 RVA: 0x000DC914 File Offset: 0x000DAB14
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		bool flag = next.HasFlag(global::BaseEntity.Flags.On);
		if (old.HasFlag(global::BaseEntity.Flags.On) != flag && base.isServer)
		{
			float industrialCrafterFrequency = ConVar.Server.industrialCrafterFrequency;
			if (flag && industrialCrafterFrequency > 0f)
			{
				base.InvokeRandomized(new Action(this.CheckCraft), industrialCrafterFrequency, industrialCrafterFrequency, industrialCrafterFrequency * 0.5f);
				return;
			}
			base.CancelInvoke(new Action(this.CheckCraft));
		}
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06002368 RID: 9064 RVA: 0x000DC998 File Offset: 0x000DAB98
	public global::ItemContainer inventory
	{
		get
		{
			return this._inventory;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06002369 RID: 9065 RVA: 0x000DC9A0 File Offset: 0x000DABA0
	Transform global::IItemContainerEntity.Transform
	{
		get
		{
			return base.transform;
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x0600236A RID: 9066 RVA: 0x000DC9A8 File Offset: 0x000DABA8
	bool global::IItemContainerEntity.DropsLoot
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x0600236B RID: 9067 RVA: 0x000DC9AC File Offset: 0x000DABAC
	float global::IItemContainerEntity.DestroyLootPercent
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x0600236C RID: 9068 RVA: 0x000DC9B4 File Offset: 0x000DABB4
	bool global::IItemContainerEntity.DropFloats { get; }

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x0600236D RID: 9069 RVA: 0x000DC9BC File Offset: 0x000DABBC
	// (set) Token: 0x0600236E RID: 9070 RVA: 0x000DC9C4 File Offset: 0x000DABC4
	ulong global::ILootableEntity.LastLootedBy { get; set; }

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x0600236F RID: 9071 RVA: 0x000DC9D0 File Offset: 0x000DABD0
	// (set) Token: 0x06002370 RID: 9072 RVA: 0x000DC9D8 File Offset: 0x000DABD8
	global::BasePlayer global::ILootableEntity.LastLootedByPlayer { get; set; }

	// Token: 0x06002371 RID: 9073 RVA: 0x000DC9E4 File Offset: 0x000DABE4
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		this.DropItems((info != null) ? info.Initiator : null);
	}

	// Token: 0x06002372 RID: 9074 RVA: 0x000DCA00 File Offset: 0x000DAC00
	public void DropItems(global::BaseEntity initiator = null)
	{
		global::StorageContainer.DropItems(this, initiator);
	}

	// Token: 0x06002373 RID: 9075 RVA: 0x000DCA0C File Offset: 0x000DAC0C
	public bool ShouldDropItemsIndividually()
	{
		return false;
	}

	// Token: 0x06002374 RID: 9076 RVA: 0x000DCA10 File Offset: 0x000DAC10
	public void DropBonusItems(global::BaseEntity initiator, global::ItemContainer container)
	{
	}

	// Token: 0x06002375 RID: 9077 RVA: 0x000DCA14 File Offset: 0x000DAC14
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_OpenLoot(global::BaseEntity.RPCMessage rpc)
	{
		if (this._inventory == null)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		this.PlayerOpenLoot(player, "", true);
	}

	// Token: 0x06002376 RID: 9078 RVA: 0x000DCA50 File Offset: 0x000DAC50
	public virtual bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		if (Interface.CallHook("CanLootEntity", player, this) != null)
		{
			return false;
		}
		if (this.NeedsBuildingPrivilegeToUse && !player.CanBuild())
		{
			return false;
		}
		if (this.OnlyOneUser && base.IsOpen())
		{
			player.ChatMessage("Already in use");
			return false;
		}
		if (player.inventory.loot.StartLootingEntity(this, doPositionChecks))
		{
			base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
			player.inventory.loot.AddContainer(this._inventory);
			player.inventory.loot.SendImmediate();
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), this.LootPanelName);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return true;
		}
		return false;
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x000DCB04 File Offset: 0x000DAD04
	public virtual void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002378 RID: 9080 RVA: 0x000DCB18 File Offset: 0x000DAD18
	public override void ServerInit()
	{
		base.ServerInit();
		this.CreateInventory(true);
	}

	// Token: 0x06002379 RID: 9081 RVA: 0x000DCB28 File Offset: 0x000DAD28
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		Facepunch.Pool.Free<global::ItemContainer>(ref this._inventory);
	}

	// Token: 0x0600237A RID: 9082 RVA: 0x000DCB3C File Offset: 0x000DAD3C
	public void CreateInventory(bool giveUID)
	{
		Debug.Assert(this._inventory == null, "Double init of inventory!");
		this._inventory = Facepunch.Pool.Get<global::ItemContainer>();
		this._inventory.entityOwner = this;
		this._inventory.canAcceptItem = new Func<global::Item, int, bool>(this.CanAcceptItem);
		this._inventory.ServerInitialize(null, 13);
		if (giveUID)
		{
			this._inventory.GiveUID();
		}
	}

	// Token: 0x0600237B RID: 9083 RVA: 0x000DCBA8 File Offset: 0x000DADA8
	private bool CanAcceptItem(global::Item item, int index)
	{
		return index < 0 || index > 3 || item.IsBlueprint();
	}

	// Token: 0x0600237C RID: 9084 RVA: 0x000DCBC0 File Offset: 0x000DADC0
	private void CheckCraft()
	{
		global::IndustrialEntity.Queue.Add(this);
	}

	// Token: 0x0600237D RID: 9085 RVA: 0x000DCBD0 File Offset: 0x000DADD0
	private global::Item GetTargetBlueprint(int index)
	{
		if (this._inventory == null)
		{
			return null;
		}
		if (index < 0 || index > 3)
		{
			return null;
		}
		global::Item slot = this._inventory.GetSlot(index);
		if (slot == null || !slot.IsBlueprint())
		{
			return null;
		}
		return slot;
	}

	// Token: 0x0600237E RID: 9086 RVA: 0x000DCC0C File Offset: 0x000DAE0C
	protected override void RunJob()
	{
		base.RunJob();
		if (ConVar.Server.industrialCrafterFrequency <= 0f)
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) || this.currentlyCrafting != null)
		{
			return;
		}
		for (int i = 0; i <= 3; i++)
		{
			global::Item targetBlueprint = this.GetTargetBlueprint(i);
			if (targetBlueprint != null && !(this.GetWorkbench() == null) && this.GetWorkbench().Workbenchlevel >= targetBlueprint.blueprintTargetDef.Blueprint.GetWorkbenchLevel())
			{
				global::ItemBlueprint blueprint = targetBlueprint.blueprintTargetDef.Blueprint;
				if (Interface.CallHook("OnItemCraft", this, blueprint) != null)
				{
					return;
				}
				bool flag = true;
				foreach (global::ItemAmount itemAmount in blueprint.GetIngredients())
				{
					if ((float)this.GetInputAmount(itemAmount.itemDef) < itemAmount.amount)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					flag = false;
					for (int j = 9; j <= 12; j++)
					{
						global::Item slot = this._inventory.GetSlot(j);
						if (slot == null || (slot.info == targetBlueprint.blueprintTargetDef && slot.amount + blueprint.amountToCreate <= slot.MaxStackable()))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
						foreach (global::ItemAmount am in blueprint.GetIngredients())
						{
							this.ConsumeInputIngredient(am);
						}
						this.currentlyCrafting = targetBlueprint.blueprintTargetDef;
						this.currentlyCraftingAmount = blueprint.amountToCreate;
						float craftTime = blueprint.GetCraftTime();
						base.Invoke(new Action(this.CompleteCraft), craftTime);
						this.jobFinishes = craftTime;
						base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
						base.ClientRPC(global::RpcTarget.NetworkGroup("ClientUpdateCraftTimeRemaining"), this.jobFinishes, this.jobFinishes.Duration);
						return;
					}
					base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
				}
			}
		}
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x000DCE50 File Offset: 0x000DB050
	private void CompleteCraft()
	{
		bool flag = false;
		for (int i = 9; i <= 12; i++)
		{
			global::Item slot = this._inventory.GetSlot(i);
			if (slot == null)
			{
				global::Item item = global::ItemManager.Create(this.currentlyCrafting, this.currentlyCraftingAmount, 0UL, true);
				item.SetItemOwnership(this.ItemOwnership.username, global::ItemOwnershipPhrases.IndustrialCrafter);
				item.position = i;
				this._inventory.Insert(item);
				flag = true;
				break;
			}
			if (slot.info == this.currentlyCrafting && slot.amount + this.currentlyCraftingAmount <= slot.MaxStackable())
			{
				slot.amount += this.currentlyCraftingAmount;
				slot.MarkDirty();
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			global::Item item2 = global::ItemManager.Create(this.currentlyCrafting, this.currentlyCraftingAmount, 0UL, true);
			item2.SetItemOwnership(this.ItemOwnership.username, global::ItemOwnershipPhrases.IndustrialCrafter);
			item2.Drop(base.transform.position + base.transform.forward * 0.5f, Vector3.zero, default(Quaternion));
		}
		this.currentlyCrafting = null;
		this.currentlyCraftingAmount = 0;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06002380 RID: 9088 RVA: 0x000DCF90 File Offset: 0x000DB190
	private int GetInputAmount(global::ItemDefinition def)
	{
		if (def == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 4; i <= 8; i++)
		{
			global::Item slot = this._inventory.GetSlot(i);
			if (slot != null && def == slot.info)
			{
				num += slot.amount;
			}
		}
		return num;
	}

	// Token: 0x06002381 RID: 9089 RVA: 0x000DCFE0 File Offset: 0x000DB1E0
	private bool ConsumeInputIngredient(global::ItemAmount am)
	{
		if (am.itemDef == null)
		{
			return false;
		}
		float num = am.amount;
		for (int i = 4; i <= 8; i++)
		{
			global::Item slot = this._inventory.GetSlot(i);
			if (slot != null && am.itemDef == slot.info)
			{
				float num2 = Mathf.Min(num, (float)slot.amount);
				slot.UseItem((int)num2);
				num -= num2;
				if (num2 <= 0f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002382 RID: 9090 RVA: 0x000DD058 File Offset: 0x000DB258
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			if (this.currentlyCrafting != null)
			{
				info.msg.industrialCrafter = Facepunch.Pool.Get<ProtoBuf.IndustrialCrafter>();
				info.msg.industrialCrafter.currentlyCrafting = this.currentlyCrafting.itemid;
				info.msg.industrialCrafter.currentlyCraftingAmount = this.currentlyCraftingAmount;
			}
			if (this._inventory != null)
			{
				info.msg.storageBox = Facepunch.Pool.Get<StorageBox>();
				info.msg.storageBox.contents = this._inventory.Save(true);
			}
		}
	}

	// Token: 0x06002383 RID: 9091 RVA: 0x000DD0FC File Offset: 0x000DB2FC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.storageBox != null && this._inventory != null)
		{
			this._inventory.Load(info.msg.storageBox.contents);
			this._inventory.capacity = 13;
		}
		if (base.isServer && info.fromDisk && info.msg.industrialCrafter != null)
		{
			this.currentlyCrafting = global::ItemManager.FindItemDefinition(info.msg.industrialCrafter.currentlyCrafting);
			this.currentlyCraftingAmount = info.msg.industrialCrafter.currentlyCraftingAmount;
			this.CompleteCraft();
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06002384 RID: 9092 RVA: 0x000DD1A4 File Offset: 0x000DB3A4
	global::ItemContainer global::IIndustrialStorage.Container
	{
		get
		{
			return this._inventory;
		}
	}

	// Token: 0x06002385 RID: 9093 RVA: 0x000DD1AC File Offset: 0x000DB3AC
	public Vector2i InputSlotRange(int slotIndex)
	{
		if (slotIndex == 3)
		{
			return new Vector2i(0, 3);
		}
		return new Vector2i(4, 8);
	}

	// Token: 0x06002386 RID: 9094 RVA: 0x000DD1C4 File Offset: 0x000DB3C4
	public Vector2i OutputSlotRange(int slotIndex)
	{
		if (slotIndex == 1)
		{
			return new Vector2i(0, 3);
		}
		return new Vector2i(9, 12);
	}

	// Token: 0x06002387 RID: 9095 RVA: 0x000DD1DC File Offset: 0x000DB3DC
	public void OnStorageItemTransferBegin()
	{
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x000DD1E0 File Offset: 0x000DB3E0
	public void OnStorageItemTransferEnd()
	{
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06002389 RID: 9097 RVA: 0x000DD1E4 File Offset: 0x000DB3E4
	global::BaseEntity global::IIndustrialStorage.IndustrialEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x0600238A RID: 9098 RVA: 0x000DD1E8 File Offset: 0x000DB3E8
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
	}

	// Token: 0x0600238B RID: 9099 RVA: 0x000DD1EC File Offset: 0x000DB3EC
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (inputSlot == 1)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, inputAmount >= this.ConsumptionAmount() && inputAmount > 0, false, true);
			this.currentEnergy = inputAmount;
			this.ensureOutputsUpdated = true;
			this.MarkDirty();
		}
		if (inputSlot == 1 && inputAmount <= 0 && base.IsOn())
		{
			this.SetSwitch(false);
		}
		if (inputSlot == 2)
		{
			if (base.IsOn() && inputAmount == 0)
			{
				this.SetSwitch(false);
			}
			else if (!base.IsOn() && inputAmount > 0 && base.HasFlag(global::BaseEntity.Flags.Reserved8))
			{
				this.SetSwitch(true);
			}
		}
		if (inputSlot == 4 && inputAmount > 0 && base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			this.SetSwitch(true);
		}
		if (inputSlot == 5 && inputAmount > 0 && base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			this.SetSwitch(false);
		}
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x000DD2C0 File Offset: 0x000DB4C0
	public override bool ShouldDrainBattery(global::IOEntity battery)
	{
		return base.IsOn();
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x000DD2C8 File Offset: 0x000DB4C8
	public override bool WantsPassthroughPower()
	{
		return false;
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x000DD2CC File Offset: 0x000DB4CC
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 1;
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x000DD2D4 File Offset: 0x000DB4D4
	public virtual void SetSwitch(bool wantsOn)
	{
		if (wantsOn == base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, false);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, false);
		if (!wantsOn)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
		}
		base.Invoke(new Action(this.Unbusy), 0.5f);
		base.SendNetworkUpdateImmediate();
		this.MarkDirty();
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x000DD338 File Offset: 0x000DB538
	public void Unbusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06002391 RID: 9105 RVA: 0x000DD348 File Offset: 0x000DB548
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void SvSwitch(global::BaseEntity.RPCMessage msg)
	{
		this.SetSwitch(!base.IsOn());
	}

	// Token: 0x06002392 RID: 9106 RVA: 0x000DD35C File Offset: 0x000DB55C
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this._inventory != null && !this._inventory.IsEmpty())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06002393 RID: 9107 RVA: 0x000DD39C File Offset: 0x000DB59C
	public void GetAllInventories(List<global::ItemContainer> list)
	{
		list.Add(this._inventory);
	}

	// Token: 0x06002394 RID: 9108 RVA: 0x000DD3AC File Offset: 0x000DB5AC
	public int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		return -1;
	}

	// Token: 0x06002395 RID: 9109 RVA: 0x000DD3B0 File Offset: 0x000DB5B0
	public ItemContainerId GetIdealContainer(global::BasePlayer player, global::Item item, ItemMoveModifier modifier)
	{
		return default(ItemContainerId);
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06002396 RID: 9110 RVA: 0x000DD3C8 File Offset: 0x000DB5C8
	Translate.Phrase global::LootPanel.IHasLootPanel.LootPanelTitle
	{
		get
		{
			return this._lootPanelTitle;
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x06002397 RID: 9111 RVA: 0x000DD3D0 File Offset: 0x000DB5D0
	public global::SoundDefinition OpenSound
	{
		get
		{
			return this.ContainerOpenSound;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06002398 RID: 9112 RVA: 0x000DD3D8 File Offset: 0x000DB5D8
	public global::SoundDefinition CloseSound
	{
		get
		{
			return this.ContainerCloseSound;
		}
	}

	// Token: 0x06002399 RID: 9113 RVA: 0x000DD3E0 File Offset: 0x000DB5E0
	public global::Workbench GetWorkbench()
	{
		return base.GetParentEntity() as global::Workbench;
	}

	// Token: 0x0400122F RID: 4655
	public string LootPanelName = "generic";

	// Token: 0x04001230 RID: 4656
	public bool NeedsBuildingPrivilegeToUse;

	// Token: 0x04001231 RID: 4657
	public bool OnlyOneUser;

	// Token: 0x04001232 RID: 4658
	public global::SoundDefinition ContainerOpenSound;

	// Token: 0x04001233 RID: 4659
	public global::SoundDefinition ContainerCloseSound;

	// Token: 0x04001234 RID: 4660
	public AnimationCurve MaterialOffsetCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04001235 RID: 4661
	public const global::BaseEntity.Flags Crafting = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001236 RID: 4662
	public const global::BaseEntity.Flags FullOutput = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001237 RID: 4663
	public Renderer MeshRenderer;

	// Token: 0x04001238 RID: 4664
	public global::ParticleSystemContainer JobCompleteFx;

	// Token: 0x04001239 RID: 4665
	public global::SoundDefinition JobCompleteSoundDef;

	// Token: 0x0400123B RID: 4667
	public const int BlueprintSlotStart = 0;

	// Token: 0x0400123C RID: 4668
	public const int BlueprintSlotEnd = 3;

	// Token: 0x0400123D RID: 4669
	public global::ItemContainer _inventory;

	// Token: 0x04001241 RID: 4673
	private global::ItemDefinition currentlyCrafting;

	// Token: 0x04001242 RID: 4674
	private int currentlyCraftingAmount;

	// Token: 0x04001243 RID: 4675
	private const int StorageSize = 13;

	// Token: 0x04001244 RID: 4676
	private const int InputSlotStart = 4;

	// Token: 0x04001245 RID: 4677
	private const int InputSlotEnd = 8;

	// Token: 0x04001246 RID: 4678
	private const int OutputSlotStart = 9;

	// Token: 0x04001247 RID: 4679
	private const int OutputSlotEnd = 12;

	// Token: 0x04001248 RID: 4680
	private Translate.Phrase _lootPanelTitle = new Translate.Phrase("industrial.crafter.loot", "Industrial Crafter");
}
