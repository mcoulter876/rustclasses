using System;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200031D RID: 797
public class WorldItem : global::BaseEntity, global::PlayerInventory.ICanMoveFrom
{
	// Token: 0x06003300 RID: 13056 RVA: 0x00148834 File Offset: 0x00146A34
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WorldItem.OnRpcMessage", 0))
		{
			if (rpc == 2778075470U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Pickup ");
				}
				using (TimeWarning.New("Pickup", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2778075470U, "Pickup", this, player, 3f))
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
							this.Pickup(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Pickup", true);
					}
				}
				return true;
			}
			if (rpc == 2145528377U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PickupTimer ");
				}
				using (TimeWarning.New("PickupTimer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2145528377U, "PickupTimer", this, player, 3f))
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
							this.PickupTimer(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in PickupTimer", true);
					}
				}
				return true;
			}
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
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_OpenLoot", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x00148CB8 File Offset: 0x00146EB8
	public override global::Item GetItem()
	{
		return this.item;
	}

	// Token: 0x06003302 RID: 13058 RVA: 0x00148CC0 File Offset: 0x00146EC0
	public void InitializeItem(global::Item in_item)
	{
		if (this.item != null)
		{
			this.RemoveItem();
		}
		this.item = in_item;
		if (this.item == null)
		{
			return;
		}
		this.item.OnDirty += this.OnItemDirty;
		base.name = this.item.info.shortname + " (world)";
		this.item.SetWorldEntity(this);
		this.OnItemDirty(this.item);
		if (base.isServer)
		{
			SingletonComponent<global::NpcFoodManager>.Instance.Add(this);
		}
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x00148D50 File Offset: 0x00146F50
	public void RemoveItem()
	{
		if (this.item == null)
		{
			return;
		}
		if (base.isServer)
		{
			SingletonComponent<global::NpcFoodManager>.Instance.Remove(this);
		}
		this.item.OnDirty -= this.OnItemDirty;
		this.item = null;
	}

	// Token: 0x06003304 RID: 13060 RVA: 0x00148D90 File Offset: 0x00146F90
	public void DestroyItem()
	{
		if (this.item == null)
		{
			return;
		}
		if (base.isServer)
		{
			SingletonComponent<global::NpcFoodManager>.Instance.Remove(this);
		}
		this.item.OnDirty -= this.OnItemDirty;
		this.item.Remove(0f);
		this.item = null;
	}

	// Token: 0x06003305 RID: 13061 RVA: 0x00148DEC File Offset: 0x00146FEC
	protected virtual void OnItemDirty(global::Item in_item)
	{
		Assert.IsTrue(this.item == in_item, "WorldItem:OnItemDirty - dirty item isn't ours!");
		if (this.item != null)
		{
			base.BroadcastMessage("OnItemChanged", this.item, SendMessageOptions.DontRequireReceiver);
		}
		this.DoItemNetworking();
	}

	// Token: 0x06003306 RID: 13062 RVA: 0x00148E24 File Offset: 0x00147024
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.worldItem == null)
		{
			return;
		}
		if (info.msg.worldItem.item == null)
		{
			return;
		}
		global::Item item = global::ItemManager.Load(info.msg.worldItem.item, this.item, base.isServer);
		if (item != null)
		{
			this.InitializeItem(item);
		}
	}

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x06003307 RID: 13063 RVA: 0x00148E88 File Offset: 0x00147088
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			if (this.item != null)
			{
				return this.item.Traits;
			}
			return base.Traits;
		}
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x00148EA4 File Offset: 0x001470A4
	public override string ToString()
	{
		if (this._name == null)
		{
			if (base.isServer)
			{
				string format = "{1}[{0}] {2}";
				Networkable net = this.net;
				this._name = string.Format(format, (net != null) ? net.ID : default(NetworkableId), base.ShortPrefabName, this.IsUnityNull<global::WorldItem>() ? "NULL" : base.name);
			}
			else
			{
				this._name = base.ShortPrefabName;
			}
		}
		return this._name;
	}

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x06003309 RID: 13065 RVA: 0x00148F20 File Offset: 0x00147120
	protected virtual bool CanBePickedUp
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600330A RID: 13066 RVA: 0x00148F24 File Offset: 0x00147124
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.item != null)
		{
			base.BroadcastMessage("OnItemChanged", this.item, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x00148F48 File Offset: 0x00147148
	private void DoItemNetworking()
	{
		if (this._isInvokingSendItemUpdate)
		{
			return;
		}
		this._isInvokingSendItemUpdate = true;
		base.Invoke(new Action(this.SendItemUpdate), 0.1f);
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x00148F74 File Offset: 0x00147174
	private void SendItemUpdate()
	{
		this._isInvokingSendItemUpdate = false;
		if (this.item == null)
		{
			return;
		}
		using (UpdateItem updateItem = Facepunch.Pool.Get<UpdateItem>())
		{
			updateItem.item = this.item.Save(false, false);
			base.ClientRPC(global::RpcTarget.NetworkGroup("UpdateItem"), updateItem);
		}
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x00148FD8 File Offset: 0x001471D8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void Pickup(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (this.item == null)
		{
			return;
		}
		if (!this.allowPickup)
		{
			return;
		}
		if (Interface.CallHook("OnItemPickup", this.item, msg.player, this) != null)
		{
			return;
		}
		if (!this.CanOpenInSafeZone(msg.player))
		{
			return;
		}
		global::ItemModContainer component = this.item.info.GetComponent<global::ItemModContainer>();
		if (component != null && component.canLootInWorld && component.pickupInWorldDelay > 0f && Mathf.Abs(this.pickupStartTime + component.pickupInWorldDelay - UnityEngine.Time.realtimeSinceStartup) > ConVar.AntiHack.rpc_timer_forgiveness)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("PickupSound"));
		global::Item item = this.item;
		Facepunch.Rust.Analytics.Azure.OnItemPickup(msg.player, this);
		this.RemoveItem();
		this.TryApplyOwnershipOnPickup(msg.player, item);
		msg.player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.BackpackOverflow);
		msg.player.SignalBroadcast(global::BaseEntity.Signal.Gesture, "pickup_item", null);
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x001490DC File Offset: 0x001472DC
	public virtual void TryApplyOwnershipOnPickup(global::BasePlayer player, global::Item item)
	{
	}

	// Token: 0x0600330F RID: 13071 RVA: 0x001490E0 File Offset: 0x001472E0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void PickupTimer(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (this.item == null)
		{
			return;
		}
		if (!this.allowPickup)
		{
			return;
		}
		if (!this.CanOpenInSafeZone(msg.player))
		{
			return;
		}
		this.pickupStartTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06003310 RID: 13072 RVA: 0x0014911C File Offset: 0x0014731C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.item == null)
		{
			return;
		}
		bool forDisk = info.forDisk;
		info.msg.worldItem = Facepunch.Pool.Get<ProtoBuf.WorldItem>();
		info.msg.worldItem.item = this.item.Save(forDisk, false);
	}

	// Token: 0x06003311 RID: 13073 RVA: 0x00149170 File Offset: 0x00147370
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		this.DestroyItem();
	}

	// Token: 0x06003312 RID: 13074 RVA: 0x00149180 File Offset: 0x00147380
	public override void SwitchParent(global::BaseEntity ent)
	{
		base.SetParent(ent, this.parentBone, false, false);
	}

	// Token: 0x06003313 RID: 13075 RVA: 0x00149194 File Offset: 0x00147394
	public override void Eat(global::BaseNpc baseNpc, float timeSpent)
	{
		if (this.eatSeconds <= 0f)
		{
			return;
		}
		this.eatSeconds -= timeSpent;
		baseNpc.AddCalories(this.caloriesPerSecond * timeSpent);
		if (this.eatSeconds < 0f)
		{
			this.DestroyItem();
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06003314 RID: 13076 RVA: 0x001491E8 File Offset: 0x001473E8
	private bool CanOpenInSafeZone(global::BasePlayer looter)
	{
		if (this.item == null || !this.item.info.blockStealingInSafeZone)
		{
			return true;
		}
		global::DroppedItem droppedItem = this as global::DroppedItem;
		return droppedItem == null || !looter.InSafeZone() || droppedItem.DroppedBy == looter.userID || droppedItem.DroppedBy == 0UL;
	}

	// Token: 0x06003315 RID: 13077 RVA: 0x00149244 File Offset: 0x00147444
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_OpenLoot(global::BaseEntity.RPCMessage rpc)
	{
		if (this.item == null)
		{
			return;
		}
		if (this.item.contents == null)
		{
			return;
		}
		global::ItemModContainer component = this.item.info.GetComponent<global::ItemModContainer>();
		if (component == null || !component.canLootInWorld)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		if (!player || !player.CanInteract())
		{
			return;
		}
		if (!this.CanOpenInSafeZone(player))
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
			player.inventory.loot.AddContainer(this.item.contents);
			player.inventory.loot.SendImmediate();
			player.ClientRPC(global::RpcTarget.Player("RPC_OpenLootPanel", player), "generic_resizable");
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06003316 RID: 13078 RVA: 0x00149324 File Offset: 0x00147524
	public global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		if (((item != null) ? item.info.GetComponent<global::ItemModBackpack>() : null) == null)
		{
			return global::PlayerInventory.CanMoveFromResponse.Success();
		}
		global::Item parentItem = item.parentItem;
		return new global::PlayerInventory.CanMoveFromResponse(((parentItem != null) ? parentItem.parent : null) == player.inventory.containerWear, global::WorldItem.NotYourBackPackError);
	}

	// Token: 0x04001E0E RID: 7694
	public static readonly Translate.Phrase OpenLootTitle = new Translate.Phrase("open_loot", "Open");

	// Token: 0x04001E0F RID: 7695
	public static readonly Translate.Phrase PickUpTitle = new Translate.Phrase("pick_up", "Pick Up");

	// Token: 0x04001E10 RID: 7696
	public static readonly Translate.Phrase HoldToPickupPhrase = new Translate.Phrase("hold_use_to_pickup", "Hold [USE] to pickup");

	// Token: 0x04001E11 RID: 7697
	[Header("WorldItem")]
	public bool allowPickup = true;

	// Token: 0x04001E12 RID: 7698
	[NonSerialized]
	public global::Item item;

	// Token: 0x04001E13 RID: 7699
	private float pickupStartTime;

	// Token: 0x04001E14 RID: 7700
	private bool _isInvokingSendItemUpdate;

	// Token: 0x04001E15 RID: 7701
	protected float eatSeconds = 10f;

	// Token: 0x04001E16 RID: 7702
	protected float caloriesPerSecond = 1f;

	// Token: 0x04001E17 RID: 7703
	private static readonly Translate.Phrase NotYourBackPackError = new Translate.Phrase("error.notyourbackpack", "Cannot move item: Not your backpack!");
}
