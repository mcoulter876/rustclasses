using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000233 RID: 563
public class Mailbox : global::StorageContainer
{
	// Token: 0x06002530 RID: 9520 RVA: 0x000E7AC0 File Offset: 0x000E5CC0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Mailbox.OnRpcMessage", 0))
		{
			if (rpc == 131727457U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Submit ");
				}
				using (TimeWarning.New("RPC_Submit", 0))
				{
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
							this.RPC_Submit(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Submit", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06002531 RID: 9521 RVA: 0x000E7BF4 File Offset: 0x000E5DF4
	public int mailInputSlot
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06002532 RID: 9522 RVA: 0x000E7BF8 File Offset: 0x000E5DF8
	public virtual bool PlayerIsOwner(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUseMailbox", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return player.CanBuild();
	}

	// Token: 0x06002533 RID: 9523 RVA: 0x000E7C28 File Offset: 0x000E5E28
	public bool IsFull()
	{
		return this.shouldMarkAsFull && base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06002534 RID: 9524 RVA: 0x000E7C40 File Offset: 0x000E5E40
	public void MarkFull(bool full)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.shouldMarkAsFull && full, false, true);
	}

	// Token: 0x06002535 RID: 9525 RVA: 0x000E7C58 File Offset: 0x000E5E58
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		return base.PlayerOpenLoot(player, this.PlayerIsOwner(player) ? this.ownerPanel : panelToOpen, true);
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x000E7C74 File Offset: 0x000E5E74
	public override void AddContainers(global::PlayerLoot loot)
	{
		if (this.PlayerIsOwner(loot.GetCastedEntity()))
		{
			loot.AddContainer(base.inventory);
			return;
		}
		loot.AddContainer(this.InputContainer);
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x000E7CA0 File Offset: 0x000E5EA0
	public override bool CanOpenLootPanel(global::BasePlayer player, string panelName)
	{
		if (panelName == this.ownerPanel)
		{
			return this.PlayerIsOwner(player) && base.CanOpenLootPanel(player, panelName);
		}
		return this.HasFreeSpace() || !this.shouldMarkAsFull;
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x000E7CD8 File Offset: 0x000E5ED8
	private bool HasFreeSpace()
	{
		return base.inventory != null && !base.inventory.IsFull(false);
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x000E7CF4 File Offset: 0x000E5EF4
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		if (this.autoSubmitWhenClosed)
		{
			this.SubmitInputItems(player);
		}
		if (this.IsFull())
		{
			global::Item slot = base.inventory.GetSlot(this.mailInputSlot);
			if (slot != null)
			{
				slot.Drop(this.GetDropPosition(), this.GetDropVelocity(), default(Quaternion));
			}
		}
		base.PlayerStoppedLooting(player);
		if (this.PlayerIsOwner(player))
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		}
	}

	// Token: 0x0600253A RID: 9530 RVA: 0x000E7D64 File Offset: 0x000E5F64
	[global::BaseEntity.RPC_Server]
	public void RPC_Submit(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsFull())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		this.SubmitInputItems(player);
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x000E7D88 File Offset: 0x000E5F88
	public void SubmitInputItems(global::BasePlayer fromPlayer)
	{
		for (int i = 0; i < this.InputContainer.capacity; i++)
		{
			global::Item slot = this.InputContainer.GetSlot(i);
			if (slot != null)
			{
				if (Interface.CallHook("OnItemSubmit", slot, this, fromPlayer) == null)
				{
					if (slot.MoveToContainer(base.inventory, -1, true, false, null, true))
					{
						global::Effect.server.Run(this.mailDropSound.resourcePath, this.GetDropPosition(), default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
						if (fromPlayer != null && !this.PlayerIsOwner(fromPlayer))
						{
							base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
						}
					}
				}
			}
		}
	}

	// Token: 0x0600253C RID: 9532 RVA: 0x000E7E24 File Offset: 0x000E6024
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		this.MarkFull(!this.HasFreeSpace());
		base.OnItemAddedOrRemoved(item, added);
	}

	// Token: 0x0600253D RID: 9533 RVA: 0x000E7E40 File Offset: 0x000E6040
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (this.allowedItems == null || this.allowedItems.Length == 0)
		{
			return base.ItemFilter(item, targetSlot);
		}
		foreach (global::ItemDefinition y in this.allowedItems)
		{
			if (item.info == y)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x000E7E94 File Offset: 0x000E6094
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		ProtoBuf.Mailbox mailbox = Facepunch.Pool.Get<ProtoBuf.Mailbox>();
		mailbox.inventory = this.InputContainer.Save(true);
		info.msg.mailbox = mailbox;
	}

	// Token: 0x0600253F RID: 9535 RVA: 0x000E7ECC File Offset: 0x000E60CC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.msg.mailbox != null && info.msg.mailbox.inventory != null)
		{
			this.InputContainer.Load(info.msg.mailbox.inventory);
		}
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x000E7F24 File Offset: 0x000E6124
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.InputContainer == null)
		{
			this.InputContainer = Facepunch.Pool.Get<global::ItemContainer>();
			this.InputContainer.allowedContents = ((this.allowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.allowedContents);
			this.InputContainer.SetOnlyAllowedItem(this.allowedItem);
			this.InputContainer.entityOwner = this;
			this.InputContainer.maxStackSize = this.maxStackSize;
			this.InputContainer.ServerInitialize(null, this.InputSlotCount);
			this.InputContainer.GiveUID();
			this.InputContainer.onDirty += this.OnInventoryDirty;
			this.InputContainer.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
			global::ItemContainer inputContainer = this.InputContainer;
			inputContainer.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inputContainer.canAcceptItem, new Func<global::Item, int, bool>(this.ItemFilter));
			this.OnInventoryFirstCreated(this.InputContainer);
		}
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x000E8018 File Offset: 0x000E6218
	public override void GetAllInventories(List<global::ItemContainer> list)
	{
		base.GetAllInventories(list);
		list.Add(this.InputContainer);
	}

	// Token: 0x04001394 RID: 5012
	public string ownerPanel;

	// Token: 0x04001395 RID: 5013
	public global::GameObjectRef mailDropSound;

	// Token: 0x04001396 RID: 5014
	public bool autoSubmitWhenClosed;

	// Token: 0x04001397 RID: 5015
	public bool shouldMarkAsFull;

	// Token: 0x04001398 RID: 5016
	public int InputSlotCount = 1;

	// Token: 0x04001399 RID: 5017
	[NonSerialized]
	public global::ItemContainer InputContainer;
}
