using System;
using ConVar;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000388 RID: 904
public class InvisibleVendingMachine : global::NPCVendingMachine
{
	// Token: 0x06003547 RID: 13639 RVA: 0x00152B58 File Offset: 0x00150D58
	public static global::InvisibleVendingMachine GetMachineAtPosition(float tolerance, Vector3 position)
	{
		foreach (global::InvisibleVendingMachine invisibleVendingMachine in global::InvisibleVendingMachine.allMachines)
		{
			if (invisibleVendingMachine != null && invisibleVendingMachine.Distance(position) < tolerance)
			{
				return invisibleVendingMachine;
			}
		}
		return null;
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x00152BC0 File Offset: 0x00150DC0
	public void KeeperLookAt(Vector3 pos)
	{
		global::NPCShopKeeper npcshopKeeper = this.cachedShopKeeper.Get(base.isServer);
		if (npcshopKeeper == null)
		{
			return;
		}
		npcshopKeeper.SetAimDirection(Vector3Ex.Direction2D(pos, npcshopKeeper.transform.position));
	}

	// Token: 0x06003549 RID: 13641 RVA: 0x00152C00 File Offset: 0x00150E00
	public override bool HasVendingSounds()
	{
		return false;
	}

	// Token: 0x0600354A RID: 13642 RVA: 0x00152C04 File Offset: 0x00150E04
	public override float GetBuyDuration()
	{
		return 0.5f;
	}

	// Token: 0x0600354B RID: 13643 RVA: 0x00152C0C File Offset: 0x00150E0C
	public override void CompletePendingOrder()
	{
		global::Effect.server.Run(this.buyEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		global::NPCShopKeeper npcshopKeeper = this.cachedShopKeeper.Get(base.isServer);
		if (npcshopKeeper)
		{
			npcshopKeeper.SignalBroadcast(global::BaseEntity.Signal.Gesture, "victory", null);
			if (this.vend_Player != null)
			{
				npcshopKeeper.SetAimDirection(Vector3Ex.Direction2D(this.vend_Player.transform.position, npcshopKeeper.transform.position));
			}
		}
		base.CompletePendingOrder();
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x00152CA0 File Offset: 0x00150EA0
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		this.KeeperLookAt(player.transform.position);
		return base.PlayerOpenLoot(player, panelToOpen, true);
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x00152CBC File Offset: 0x00150EBC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.vmoManifest != null && info.msg.vendingMachine != null)
		{
			info.msg.vendingMachine.vmoIndex = this.vmoManifest.GetIndex(this.vendingOrders);
		}
		info.msg.npcVendingMachine = Facepunch.Pool.Get<ProtoBuf.NPCVendingMachine>();
		info.msg.npcVendingMachine.attachedNpc = this.cachedShopKeeper.uid;
		info.msg.npcVendingMachine.nextRefresh = this.nextOrderRefresh;
	}

	// Token: 0x0600354E RID: 13646 RVA: 0x00152D54 File Offset: 0x00150F54
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.vmoManifest.GetIndex(this.vendingOrders) == -1)
		{
			Debug.LogError("VENDING ORDERS NOT FOUND! Did you forget to add these orders to the VMOManifest?");
		}
		if (this.canRefreshOrders)
		{
			this.nextOrderRefresh = ConVar.Server.waterWellNpcSalesRefreshFrequency * 60f * 60f;
			base.InvokeRepeating(new Action(this.CheckSellOrderRefresh), 30f, 30f);
		}
		global::InvisibleVendingMachine.allMachines.TryAdd(this);
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x0600354F RID: 13647 RVA: 0x00152DD4 File Offset: 0x00150FD4
	protected override bool BlockOrderRefreshOnLoad
	{
		get
		{
			return this.canRefreshOrders;
		}
	}

	// Token: 0x06003550 RID: 13648 RVA: 0x00152DDC File Offset: 0x00150FDC
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::InvisibleVendingMachine.allMachines.Remove(this);
	}

	// Token: 0x06003551 RID: 13649 RVA: 0x00152DF0 File Offset: 0x00150FF0
	public void CheckSellOrderRefresh()
	{
		if (this.nextOrderRefresh < 0f)
		{
			this.nextOrderRefresh = ConVar.Server.waterWellNpcSalesRefreshFrequency * 60f * 60f;
			this.InstallFromVendingOrders();
		}
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x00152E28 File Offset: 0x00151028
	public void SetAttachedNPC(global::NPCShopKeeper shopkeeper)
	{
		this.cachedShopKeeper.Set(shopkeeper);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, shopkeeper != null, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x00152E54 File Offset: 0x00151054
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return !(this.cachedShopKeeper.Get(base.isServer) == null) && base.CanBeLooted(player);
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x00152E78 File Offset: 0x00151078
	protected override bool CanShop(global::BasePlayer bp)
	{
		return base.CanShop(bp) && this.cachedShopKeeper.Get(base.isServer) != null;
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x00152E9C File Offset: 0x0015109C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && this.vmoManifest != null && info.msg.vendingMachine != null)
		{
			global::NPCVendingOrder fromIndex = this.vmoManifest.GetFromIndex(info.msg.vendingMachine.vmoIndex);
			this.vendingOrders = fromIndex;
		}
		if (info.msg.npcVendingMachine != null)
		{
			this.cachedShopKeeper.uid = info.msg.npcVendingMachine.attachedNpc;
			if (base.isServer)
			{
				this.nextOrderRefresh = info.msg.npcVendingMachine.nextRefresh;
			}
		}
	}

	// Token: 0x04001FDE RID: 8158
	public global::GameObjectRef buyEffect;

	// Token: 0x04001FDF RID: 8159
	public global::NPCVendingOrderManifest vmoManifest;

	// Token: 0x04001FE0 RID: 8160
	public bool canRefreshOrders;

	// Token: 0x04001FE1 RID: 8161
	public global::EntityRef<global::NPCShopKeeper> cachedShopKeeper;

	// Token: 0x04001FE2 RID: 8162
	public const global::BaseEntity.Flags HasAttachedShopkeeper = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04001FE3 RID: 8163
	private static ListHashSet<global::InvisibleVendingMachine> allMachines = new ListHashSet<global::InvisibleVendingMachine>();

	// Token: 0x04001FE4 RID: 8164
	public TimeUntil nextOrderRefresh;
}
