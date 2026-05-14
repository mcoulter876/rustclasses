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

// Token: 0x02000231 RID: 561
public class LootableCorpse : global::BaseCorpse, global::LootPanel.IHasLootPanel, global::IInventoryProvider
{
	// Token: 0x060024F0 RID: 9456 RVA: 0x000E5F88 File Offset: 0x000E4188
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("LootableCorpse.OnRpcMessage", 0))
		{
			if (rpc == 2278459738U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_LootCorpse ");
				}
				using (TimeWarning.New("RPC_LootCorpse", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2278459738U, "RPC_LootCorpse", this, player, 3f))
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
							this.RPC_LootCorpse(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_LootCorpse", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x060024F1 RID: 9457 RVA: 0x000E613C File Offset: 0x000E433C
	// (set) Token: 0x060024F2 RID: 9458 RVA: 0x000E6158 File Offset: 0x000E4358
	public virtual string playerName
	{
		get
		{
			return global::NameHelper.Get(this.playerSteamID, this._playerName, base.isClient, false);
		}
		set
		{
			this._playerName = value;
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x060024F3 RID: 9459 RVA: 0x000E6164 File Offset: 0x000E4364
	// (set) Token: 0x060024F4 RID: 9460 RVA: 0x000E616C File Offset: 0x000E436C
	public virtual string streamerName { get; set; }

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x060024F5 RID: 9461 RVA: 0x000E6178 File Offset: 0x000E4378
	public Translate.Phrase LootPanelTitle
	{
		get
		{
			return this.playerName;
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x060024F6 RID: 9462 RVA: 0x000E6188 File Offset: 0x000E4388
	public Translate.Phrase LootPanelName
	{
		get
		{
			return "N/A";
		}
	}

	// Token: 0x060024F7 RID: 9463 RVA: 0x000E6194 File Offset: 0x000E4394
	public override void ResetState()
	{
		this.firstLooted = false;
		base.ResetState();
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x060024F8 RID: 9464 RVA: 0x000E61A4 File Offset: 0x000E43A4
	// (set) Token: 0x060024F9 RID: 9465 RVA: 0x000E61AC File Offset: 0x000E43AC
	public bool blockBagDrop { get; set; }

	// Token: 0x060024FA RID: 9466 RVA: 0x000E61B8 File Offset: 0x000E43B8
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (!this.blockBagDrop)
		{
			this.PreDropItems();
			this.DropItems();
		}
		this.blockBagDrop = false;
		if (this.containers != null)
		{
			foreach (global::ItemContainer itemContainer in this.containers)
			{
				Facepunch.Pool.Free<global::ItemContainer>(ref itemContainer);
			}
		}
		this.containers = null;
	}

	// Token: 0x060024FB RID: 9467 RVA: 0x000E6218 File Offset: 0x000E4418
	public void TakeFrom(global::BaseEntity fromEntity, params global::ItemContainer[] source)
	{
		Assert.IsTrue(this.containers == null, "Initializing Twice");
		using (TimeWarning.New("Corpse.TakeFrom", 0))
		{
			this.containers = new global::ItemContainer[source.Length];
			for (int i = 0; i < source.Length; i++)
			{
				this.containers[i] = this.SetUpContainerFromSource(source[i]);
			}
			base.ResetRemovalTime();
		}
		this.SetupLootableHeadDispenser(fromEntity);
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x000E629C File Offset: 0x000E449C
	public void TakeFrom(global::BaseEntity fromEntity, global::ItemContainer containerA, global::ItemContainer containerB, global::ItemContainer containerC)
	{
		Assert.IsTrue(this.containers == null, "Initializing Twice");
		using (TimeWarning.New("Corpse.TakeFrom", 0))
		{
			this.containers = new global::ItemContainer[3];
			this.containers[0] = this.SetUpContainerFromSource(containerA);
			this.containers[1] = this.SetUpContainerFromSource(containerB);
			this.containers[2] = this.SetUpContainerFromSource(containerC);
			base.ResetRemovalTime();
		}
		this.SetupLootableHeadDispenser(fromEntity);
	}

	// Token: 0x060024FD RID: 9469 RVA: 0x000E632C File Offset: 0x000E452C
	public void TakeFrom(global::BaseEntity fromEntity, global::ItemContainer containerA)
	{
		Assert.IsTrue(this.containers == null, "Initializing Twice");
		using (TimeWarning.New("Corpse.TakeFrom", 0))
		{
			this.containers = new global::ItemContainer[1];
			this.containers[0] = this.SetUpContainerFromSource(containerA);
			base.ResetRemovalTime();
		}
		this.SetupLootableHeadDispenser(fromEntity);
	}

	// Token: 0x060024FE RID: 9470 RVA: 0x000E639C File Offset: 0x000E459C
	private global::ItemContainer SetUpContainerFromSource(global::ItemContainer source)
	{
		global::ItemContainer itemContainer = Facepunch.Pool.Get<global::ItemContainer>();
		itemContainer.ServerInitialize(null, source.capacity);
		itemContainer.GiveUID();
		itemContainer.entityOwner = this;
		itemContainer.containerVolume = source.containerVolume;
		foreach (global::Item item in source.itemList.ToArray())
		{
			if (!item.MoveToContainer(itemContainer, -1, true, false, null, true))
			{
				item.DropAndTossUpwards(base.transform.position, 2f);
			}
		}
		return itemContainer;
	}

	// Token: 0x060024FF RID: 9471 RVA: 0x000E641C File Offset: 0x000E461C
	private void SetupLootableHeadDispenser(global::BaseEntity fromEntity)
	{
		global::HeadDispenser headDispenser;
		if (base.gameObject.TryGetComponent<global::HeadDispenser>(out headDispenser))
		{
			GameObject gameObject = global::GameManager.server.FindPrefab(fromEntity.prefabID);
			global::BasePlayer overrideEntity;
			if (gameObject != null && gameObject.TryGetComponent<global::BasePlayer>(out overrideEntity))
			{
				headDispenser.overrideEntity = overrideEntity;
			}
		}
	}

	// Token: 0x06002500 RID: 9472 RVA: 0x000E6464 File Offset: 0x000E4664
	public void CreateEmptyContainer(int capacity)
	{
		Assert.IsTrue(this.containers == null, "Initializing Twice");
		this.containers = new global::ItemContainer[1];
		global::ItemContainer itemContainer = new global::ItemContainer();
		itemContainer.ServerInitialize(null, capacity);
		itemContainer.GiveUID();
		itemContainer.entityOwner = this;
		this.containers[0] = itemContainer;
	}

	// Token: 0x06002501 RID: 9473 RVA: 0x000E64B4 File Offset: 0x000E46B4
	public override bool CanRemove()
	{
		return !base.IsOpen();
	}

	// Token: 0x06002502 RID: 9474 RVA: 0x000E64C0 File Offset: 0x000E46C0
	public virtual bool CanLoot()
	{
		return true;
	}

	// Token: 0x06002503 RID: 9475 RVA: 0x000E64C4 File Offset: 0x000E46C4
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		if (!this.firstLooted)
		{
			if (this.playerSteamID <= 10000000UL)
			{
				Facepunch.Rust.Analytics.Azure.OnFirstLooted(this, baseEntity);
				global::ItemContainer[] array = this.containers;
				for (int i = 0; i < array.Length; i++)
				{
					foreach (global::Item item in array[i].itemList)
					{
						item.SetItemOwnership(baseEntity, global::ItemOwnershipPhrases.LootedPhrase);
					}
				}
			}
			this.firstLooted = true;
		}
		return base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x06002504 RID: 9476 RVA: 0x000E6560 File Offset: 0x000E4760
	protected virtual bool CanLootContainer(global::ItemContainer c, int index)
	{
		return true;
	}

	// Token: 0x06002505 RID: 9477 RVA: 0x000E6564 File Offset: 0x000E4764
	public float GetRadsInCorpse()
	{
		float num = 0f;
		foreach (global::ItemContainer itemContainer in this.containers)
		{
			num += itemContainer.GetRadioactiveMaterialInContainer();
		}
		return num;
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x000E659C File Offset: 0x000E479C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_LootCorpse(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		if (!this.CanLoot())
		{
			return;
		}
		if (this.containers == null)
		{
			return;
		}
		if (Interface.CallHook("CanLootEntity", player, this) != null)
		{
			return;
		}
		if (player.inventory.loot.StartLootingEntity(this, true))
		{
			base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
			for (int i = 0; i < this.containers.Length; i++)
			{
				global::ItemContainer itemContainer = this.containers[i];
				if (this.CanLootContainer(itemContainer, i))
				{
					player.inventory.loot.AddContainer(itemContainer);
				}
			}
			player.inventory.loot.SendImmediate();
			player.RadioactiveLootCheck(player.inventory.loot.containers);
			base.ClientRPC(global::RpcTarget.Player("RPC_ClientLootCorpse", player));
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x000E6678 File Offset: 0x000E4878
	public void PlayerStoppedLooting(global::BasePlayer player)
	{
		Interface.CallHook("OnLootEntityEnd", player, this);
		base.ResetRemovalTime();
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x000E66A0 File Offset: 0x000E48A0
	protected virtual void PreDropItems()
	{
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x000E66A4 File Offset: 0x000E48A4
	public void DropItems()
	{
		if (ConVar.Global.disableBagDropping)
		{
			return;
		}
		if (this.containers != null)
		{
			global::DroppedItemContainer droppedItemContainer = global::ItemContainer.Drop("assets/prefabs/misc/item drop/item_drop_backpack.prefab", base.transform.position, Quaternion.identity, this.containers);
			if (droppedItemContainer != null)
			{
				droppedItemContainer.playerName = this.playerName;
				droppedItemContainer.playerSteamID = this.playerSteamID;
			}
		}
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x000E6704 File Offset: 0x000E4904
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.lootableCorpse = Facepunch.Pool.Get<ProtoBuf.LootableCorpse>();
		info.msg.lootableCorpse.playerName = this.playerName;
		info.msg.lootableCorpse.playerID = this.playerSteamID;
		info.msg.lootableCorpse.streamerName = this.streamerName;
		if (info.forDisk && this.containers != null)
		{
			info.msg.lootableCorpse.privateData = Facepunch.Pool.Get<ProtoBuf.LootableCorpse.Private>();
			info.msg.lootableCorpse.privateData.container = Facepunch.Pool.Get<List<ProtoBuf.ItemContainer>>();
			foreach (global::ItemContainer itemContainer in this.containers)
			{
				if (itemContainer != null)
				{
					ProtoBuf.ItemContainer itemContainer2 = itemContainer.Save(true);
					if (itemContainer2 != null)
					{
						info.msg.lootableCorpse.privateData.container.Add(itemContainer2);
					}
				}
			}
		}
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x000E67EC File Offset: 0x000E49EC
	public void GetAllInventories(List<global::ItemContainer> list)
	{
		if (this.containers != null)
		{
			list.AddRange(this.containers);
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x0600250C RID: 9484 RVA: 0x000E6804 File Offset: 0x000E4A04
	public override int NumberOfItemsToTransfer
	{
		get
		{
			int num = base.NumberOfItemsToTransfer;
			for (int i = 0; i < this.containers.Length; i++)
			{
				global::ItemContainer itemContainer = this.containers[i];
				if (this.CanLootContainer(itemContainer, i))
				{
					num += itemContainer.itemList.Count;
				}
			}
			return num;
		}
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x000E6850 File Offset: 0x000E4A50
	public override void TransferAllItemsToContainer(global::ItemContainer itemContainer, Vector3 itemFallbackPosition)
	{
		for (int i = 0; i < this.containers.Length; i++)
		{
			global::ItemContainer itemContainer2 = this.containers[i];
			if (this.CanLootContainer(itemContainer2, i))
			{
				for (int j = 0; j < itemContainer2.capacity; j++)
				{
					global::Item slot = itemContainer2.GetSlot(j);
					if (slot != null && !slot.MoveToContainer(itemContainer, -1, true, false, null, true))
					{
						slot.DropAndTossUpwards(itemFallbackPosition, 2f);
					}
				}
			}
		}
		base.TransferAllItemsToContainer(itemContainer, itemFallbackPosition);
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x000E68C4 File Offset: 0x000E4AC4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.lootableCorpse != null)
		{
			this.playerName = info.msg.lootableCorpse.playerName;
			this.streamerName = info.msg.lootableCorpse.streamerName;
			this.playerSteamID = info.msg.lootableCorpse.playerID;
			if (info.fromDisk && info.msg.lootableCorpse.privateData != null && info.msg.lootableCorpse.privateData.container != null)
			{
				int count = info.msg.lootableCorpse.privateData.container.Count;
				Debug.Assert(this.containers == null, "Double init of containers!");
				this.containers = new global::ItemContainer[count];
				for (int i = 0; i < count; i++)
				{
					this.containers[i] = Facepunch.Pool.Get<global::ItemContainer>();
					this.containers[i].ServerInitialize(null, info.msg.lootableCorpse.privateData.container[i].slots);
					this.containers[i].GiveUID();
					this.containers[i].entityOwner = this;
					this.containers[i].Load(info.msg.lootableCorpse.privateData.container[i]);
				}
			}
		}
	}

	// Token: 0x0400134F RID: 4943
	public string lootPanelName = "generic";

	// Token: 0x04001350 RID: 4944
	[NonSerialized]
	public ulong playerSteamID;

	// Token: 0x04001351 RID: 4945
	[NonSerialized]
	public string _playerName;

	// Token: 0x04001354 RID: 4948
	[NonSerialized]
	public global::ItemContainer[] containers;

	// Token: 0x04001355 RID: 4949
	[NonSerialized]
	private bool firstLooted;
}
