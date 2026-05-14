using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000222 RID: 546
public class ItemBasedFlowRestrictor : global::IOEntity, global::IContainerSounds
{
	// Token: 0x0600243D RID: 9277 RVA: 0x000E1930 File Offset: 0x000DFB30
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ItemBasedFlowRestrictor.OnRpcMessage", 0))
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
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600243E RID: 9278 RVA: 0x000E1AE4 File Offset: 0x000DFCE4
	public override void ResetIOState()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (this.inventory != null)
		{
			global::Item slot = this.inventory.GetSlot(0);
			if (slot != null)
			{
				slot.Drop(this.debugOrigin.transform.position + base.transform.forward * 0.5f, this.GetInheritedDropVelocity() + base.transform.forward * 2f, default(Quaternion));
			}
		}
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x000E1B70 File Offset: 0x000DFD70
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			return 0;
		}
		return base.GetPassthroughAmount(outputSlot);
	}

	// Token: 0x06002440 RID: 9280 RVA: 0x000E1B88 File Offset: 0x000DFD88
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		base.SetFlag(global::BaseEntity.Flags.On, this.IsPowered(), false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.HasPassthroughItem(), false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, base.IsOn() && !base.HasFlag(global::BaseEntity.Flags.Reserved1), false, true);
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x000E1BE8 File Offset: 0x000DFDE8
	public virtual bool HasPassthroughItem()
	{
		if (this.inventory.itemList.Count <= 0)
		{
			return false;
		}
		global::Item slot = this.inventory.GetSlot(0);
		return slot != null && (this.passthroughItemConditionLossPerSec <= 0f || !slot.hasCondition || slot.conditionNormalized > 0f) && slot.info == this.passthroughItem;
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x000E1C58 File Offset: 0x000DFE58
	public virtual void TickPassthroughItem()
	{
		if (this.inventory.itemList.Count <= 0)
		{
			return;
		}
		if (!base.HasFlag(global::BaseEntity.Flags.On))
		{
			return;
		}
		global::Item slot = this.inventory.GetSlot(0);
		if (slot != null && slot.hasCondition)
		{
			slot.LoseCondition(1f);
		}
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x000E1CA8 File Offset: 0x000DFEA8
	public override void ServerInit()
	{
		if (this.inventory == null)
		{
			this.CreateInventory(true);
			this.OnInventoryFirstCreated(this.inventory);
		}
		base.InvokeRandomized(new Action(this.TickPassthroughItem), 1f, 1f, 0.015f);
		base.ServerInit();
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x000E1CF8 File Offset: 0x000DFEF8
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		Facepunch.Pool.Free<global::ItemContainer>(ref this.inventory);
	}

	// Token: 0x06002445 RID: 9285 RVA: 0x000E1D0C File Offset: 0x000DFF0C
	public override void PreServerLoad()
	{
		base.PreServerLoad();
		this.CreateInventory(false);
	}

	// Token: 0x06002446 RID: 9286 RVA: 0x000E1D1C File Offset: 0x000DFF1C
	public void CreateInventory(bool giveUID)
	{
		Debug.Assert(this.inventory == null, "Double init of inventory!");
		this.inventory = Facepunch.Pool.Get<global::ItemContainer>();
		this.inventory.entityOwner = this;
		this.inventory.allowedContents = ((this.allowedContents == (global::ItemContainer.ContentsType)0) ? global::ItemContainer.ContentsType.Generic : this.allowedContents);
		this.inventory.SetOnlyAllowedItem(this.passthroughItem);
		this.inventory.maxStackSize = this.maxStackSize;
		this.inventory.ServerInitialize(null, this.numSlots);
		if (giveUID)
		{
			this.inventory.GiveUID();
		}
		this.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
	}

	// Token: 0x06002447 RID: 9287 RVA: 0x000E1DCC File Offset: 0x000DFFCC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			if (this.inventory != null)
			{
				info.msg.storageBox = Facepunch.Pool.Get<StorageBox>();
				info.msg.storageBox.contents = this.inventory.Save(true);
				return;
			}
			Debug.LogWarning("Storage container without inventory: " + this.ToString());
		}
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x000E1E34 File Offset: 0x000E0034
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.storageBox != null)
		{
			if (this.inventory != null)
			{
				this.inventory.Load(info.msg.storageBox.contents);
				this.inventory.capacity = this.numSlots;
				return;
			}
			Debug.LogWarning("Storage container without inventory: " + this.ToString());
		}
	}

	// Token: 0x06002449 RID: 9289 RVA: 0x000E1EA0 File Offset: 0x000E00A0
	public virtual void OnInventoryFirstCreated(global::ItemContainer container)
	{
	}

	// Token: 0x0600244A RID: 9290 RVA: 0x000E1EA4 File Offset: 0x000E00A4
	public virtual void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.HasPassthroughItem(), false, true);
		this.MarkDirty();
	}

	// Token: 0x0600244B RID: 9291 RVA: 0x000E1EC0 File Offset: 0x000E00C0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RPC_OpenLoot(global::BaseEntity.RPCMessage rpc)
	{
		if (this.inventory == null)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		if (player.inventory.loot.StartLootingEntity(this, true))
		{
			base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
			player.inventory.loot.AddContainer(this.inventory);
			player.inventory.loot.SendImmediate();
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), this.lootPanelName);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x0600244C RID: 9292 RVA: 0x000E1F50 File Offset: 0x000E0150
	public void PlayerStoppedLooting(global::BasePlayer player)
	{
		Interface.CallHook("OnLootEntityEnd", player, this);
	}

	// Token: 0x040012CF RID: 4815
	public global::ItemDefinition passthroughItem;

	// Token: 0x040012D0 RID: 4816
	public global::ItemContainer.ContentsType allowedContents = global::ItemContainer.ContentsType.Generic;

	// Token: 0x040012D1 RID: 4817
	public int maxStackSize = 1;

	// Token: 0x040012D2 RID: 4818
	public int numSlots;

	// Token: 0x040012D3 RID: 4819
	public string lootPanelName = "generic";

	// Token: 0x040012D4 RID: 4820
	public const global::BaseEntity.Flags HasPassthrough = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040012D5 RID: 4821
	public const global::BaseEntity.Flags Sparks = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040012D6 RID: 4822
	public float passthroughItemConditionLossPerSec = 1f;

	// Token: 0x040012D7 RID: 4823
	public global::SoundDefinition openSound;

	// Token: 0x040012D8 RID: 4824
	public global::SoundDefinition closeSound;

	// Token: 0x040012D9 RID: 4825
	public global::ItemContainer inventory;
}
