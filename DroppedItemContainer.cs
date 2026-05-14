using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001D5 RID: 469
public class DroppedItemContainer : global::BaseCombatEntity, global::LootPanel.IHasLootPanel, global::IContainerSounds, global::ILootableEntity, global::IInventoryProvider
{
	// Token: 0x0600208B RID: 8331 RVA: 0x000C9CBC File Offset: 0x000C7EBC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DroppedItemContainer.OnRpcMessage", 0))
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

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x0600208C RID: 8332 RVA: 0x000C9E70 File Offset: 0x000C8070
	public Translate.Phrase LootPanelTitle
	{
		get
		{
			return this.playerName;
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x0600208D RID: 8333 RVA: 0x000C9E80 File Offset: 0x000C8080
	// (set) Token: 0x0600208E RID: 8334 RVA: 0x000C9EB0 File Offset: 0x000C80B0
	public string playerName
	{
		get
		{
			if (this.playerSteamID == 0UL && this._playerName == null)
			{
				return "";
			}
			return global::NameHelper.Get(this.playerSteamID, this._playerName, base.isClient, false);
		}
		set
		{
			this._playerName = value;
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x0600208F RID: 8335 RVA: 0x000C9EBC File Offset: 0x000C80BC
	// (set) Token: 0x06002090 RID: 8336 RVA: 0x000C9EC4 File Offset: 0x000C80C4
	public ulong LastLootedBy { get; set; }

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06002091 RID: 8337 RVA: 0x000C9ED0 File Offset: 0x000C80D0
	// (set) Token: 0x06002092 RID: 8338 RVA: 0x000C9ED8 File Offset: 0x000C80D8
	public global::BasePlayer LastLootedByPlayer { get; set; }

	// Token: 0x06002093 RID: 8339 RVA: 0x000C9EE4 File Offset: 0x000C80E4
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		if ((baseEntity.InSafeZone() || this.InSafeZone()) && baseEntity.userID != this.playerSteamID)
		{
			return false;
		}
		if (this.onlyOwnerLoot && baseEntity.userID != this.playerSteamID)
		{
			return false;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		this.EvaluateBagConditions();
		return base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x000C9F50 File Offset: 0x000C8150
	public override void ServerInit()
	{
		this.ResetRemovalTime();
		base.ServerInit();
	}

	// Token: 0x06002095 RID: 8341 RVA: 0x000C9F60 File Offset: 0x000C8160
	public void RemoveMe()
	{
		if (base.IsOpen())
		{
			this.ResetRemovalTime();
			return;
		}
		try
		{
			this.BuryLeftoverItems();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002096 RID: 8342 RVA: 0x000C9FA4 File Offset: 0x000C81A4
	private void BuryLeftoverItems()
	{
		using (TimeWarning.New("DroppedItemContainer.BuryLeftoverItems", 0))
		{
			if (this.buryLeftoverItems && this.inventory != null)
			{
				Vector3 position = base.transform.position;
				foreach (global::Item item in this.inventory.itemList)
				{
					if (item.IsValid())
					{
						global::BuriedItems.Instance.Register(item, position);
					}
				}
			}
		}
	}

	// Token: 0x06002097 RID: 8343 RVA: 0x000CA04C File Offset: 0x000C824C
	private void EvaluateBagConditions()
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.inventory != null && this.inventory.itemList.Count > 0 && this.inventory.itemList.Count > 3 && component != null && component.IsSleeping(), false, true);
	}

	// Token: 0x06002098 RID: 8344 RVA: 0x000CA0B0 File Offset: 0x000C82B0
	public void ResetRemovalTime(float dur)
	{
		using (TimeWarning.New("ResetRemovalTime", 0))
		{
			base.Invoke(new Action(this.RemoveMe), dur);
		}
	}

	// Token: 0x06002099 RID: 8345 RVA: 0x000CA0F8 File Offset: 0x000C82F8
	public void ResetRemovalTime()
	{
		this.ResetRemovalTime(this.CalculateRemovalTime());
	}

	// Token: 0x0600209A RID: 8346 RVA: 0x000CA108 File Offset: 0x000C8308
	public float CalculateRemovalTime()
	{
		if (!this.ItemBasedDespawn)
		{
			return ConVar.Server.itemdespawn * 16f * ConVar.Server.itemdespawn_container_scale;
		}
		float num = ConVar.Server.itemdespawn_quick;
		if (this.inventory != null)
		{
			foreach (global::Item item in this.inventory.itemList)
			{
				num = Mathf.Max(num, item.GetDespawnDuration());
			}
		}
		return num;
	}

	// Token: 0x0600209B RID: 8347 RVA: 0x000CA190 File Offset: 0x000C8390
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.inventory != null)
		{
			Facepunch.Pool.Free<global::ItemContainer>(ref this.inventory);
		}
	}

	// Token: 0x0600209C RID: 8348 RVA: 0x000CA1AC File Offset: 0x000C83AC
	private global::ItemContainer CreateContainer()
	{
		global::ItemContainer itemContainer = Facepunch.Pool.Get<global::ItemContainer>();
		itemContainer.ServerInitialize(null, this.maxItemCount);
		itemContainer.GiveUID();
		itemContainer.entityOwner = this;
		itemContainer.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
		return itemContainer;
	}

	// Token: 0x0600209D RID: 8349 RVA: 0x000CA1DC File Offset: 0x000C83DC
	public void TakeFrom(global::ItemContainer[] source, float destroyPercent)
	{
		Assert.IsTrue(this.inventory == null, "Initializing Twice");
		this.inventory = this.CreateContainer();
		destroyPercent = Mathf.Clamp01(destroyPercent);
		float movePercent = 1f - destroyPercent;
		global::DroppedItemContainer.TakeFractionOfItems(source, this.inventory, movePercent);
		this.inventory.capacity = this.inventory.itemList.Count;
		this.ResetRemovalTime();
	}

	// Token: 0x0600209E RID: 8350 RVA: 0x000CA248 File Offset: 0x000C8448
	public static void TakeFractionOfItems(global::ItemContainer[] source, global::ItemContainer output, float movePercent)
	{
		output.containerVolume = source.Max((global::ItemContainer x) => x.containerVolume);
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		foreach (global::ItemContainer itemContainer in source)
		{
			itemContainer.RemoveFractionOfContainer(list, movePercent);
			itemContainer.MergeAllStacks();
		}
		foreach (global::Item item in list)
		{
			if (!item.MoveToContainer(output, -1, true, false, null, true))
			{
				bool flag = false;
				foreach (global::ItemContainer newcontainer in source)
				{
					if (item.MoveToContainer(newcontainer, -1, true, false, null, true))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					item.DropAndTossUpwards(output.dropPosition, 2f);
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
	}

	// Token: 0x0600209F RID: 8351 RVA: 0x000CA33C File Offset: 0x000C853C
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
		if (Interface.CallHook("CanLootEntity", player, this) != null)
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

	// Token: 0x060020A0 RID: 8352 RVA: 0x000CA3DC File Offset: 0x000C85DC
	public void PlayerStoppedLooting(global::BasePlayer player)
	{
		Interface.CallHook("OnLootEntityEnd", player, this);
		if (this.inventory == null || this.inventory.itemList == null || this.inventory.itemList.Count == 0)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		else
		{
			this.ResetRemovalTime();
			base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		this.EvaluateBagConditions();
	}

	// Token: 0x060020A1 RID: 8353 RVA: 0x000CA444 File Offset: 0x000C8644
	public override void PreServerLoad()
	{
		base.PreServerLoad();
		Debug.Assert(this.inventory == null, "Double init of inventory!");
		this.inventory = Facepunch.Pool.Get<global::ItemContainer>();
		this.inventory.entityOwner = this;
		this.inventory.ServerInitialize(null, 0);
		this.inventory.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x000CA4A0 File Offset: 0x000C86A0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.lootableCorpse = Facepunch.Pool.Get<ProtoBuf.LootableCorpse>();
		info.msg.lootableCorpse.playerName = this.playerName;
		info.msg.lootableCorpse.playerID = this.playerSteamID;
		if (info.forDisk)
		{
			if (this.inventory != null)
			{
				info.msg.storageBox = Facepunch.Pool.Get<StorageBox>();
				info.msg.storageBox.contents = this.inventory.Save(true);
				return;
			}
			Debug.LogWarning("Dropped item container without inventory: " + this.ToString());
		}
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x000CA544 File Offset: 0x000C8744
	public void GetAllInventories(List<global::ItemContainer> list)
	{
		list.Add(this.inventory);
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x000CA554 File Offset: 0x000C8754
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.lootableCorpse != null)
		{
			this.playerName = info.msg.lootableCorpse.playerName;
			this.playerSteamID = info.msg.lootableCorpse.playerID;
		}
		if (info.msg.storageBox != null)
		{
			if (this.inventory != null)
			{
				this.inventory.Load(info.msg.storageBox.contents);
				return;
			}
			Debug.LogWarning("Dropped item container without inventory: " + this.ToString());
		}
	}

	// Token: 0x04001036 RID: 4150
	public string lootPanelName = "generic";

	// Token: 0x04001037 RID: 4151
	public int maxItemCount = 36;

	// Token: 0x04001038 RID: 4152
	[NonSerialized]
	public ulong playerSteamID;

	// Token: 0x04001039 RID: 4153
	[NonSerialized]
	public string _playerName;

	// Token: 0x0400103A RID: 4154
	public bool ItemBasedDespawn;

	// Token: 0x0400103B RID: 4155
	public bool onlyOwnerLoot;

	// Token: 0x0400103C RID: 4156
	public bool buryLeftoverItems;

	// Token: 0x0400103D RID: 4157
	public global::SoundDefinition openSound;

	// Token: 0x0400103E RID: 4158
	public global::SoundDefinition closeSound;

	// Token: 0x0400103F RID: 4159
	public const global::BaseEntity.Flags HasItems = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001040 RID: 4160
	public const global::BaseEntity.Flags HasBeenOpened = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001043 RID: 4163
	public global::ItemContainer inventory;
}
