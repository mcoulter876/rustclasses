using System;
using System.Collections.Generic;
using System.Text;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using Rust.Modular;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002F9 RID: 761
public class VehicleModuleCamper : global::VehicleModuleSeating
{
	// Token: 0x06003122 RID: 12578 RVA: 0x00139AD0 File Offset: 0x00137CD0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VehicleModuleCamper.OnRpcMessage", 0))
		{
			if (rpc == 2501069650U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenLocker ");
				}
				using (TimeWarning.New("RPC_OpenLocker", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2501069650U, "RPC_OpenLocker", this, player, 3f, false))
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
							this.RPC_OpenLocker(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenLocker", true);
					}
				}
				return true;
			}
			if (rpc == 4185921214U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenStorage ");
				}
				using (TimeWarning.New("RPC_OpenStorage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4185921214U, "RPC_OpenStorage", this, player, 3f, false))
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
							this.RPC_OpenStorage(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenStorage", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x00139DEC File Offset: 0x00137FEC
	public override void ResetState()
	{
		base.ResetState();
		this.activeBbq.Set(null);
		this.activeLocker.Set(null);
		this.activeStorage.Set(null);
		this.wasLoaded = false;
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x00139E20 File Offset: 0x00138020
	public override void ModuleAdded(global::BaseModularVehicle vehicle, int firstSocketIndex)
	{
		base.ModuleAdded(vehicle, firstSocketIndex);
		if (base.isServer)
		{
			if (!Rust.Application.isLoadingSave && !this.wasLoaded)
			{
				for (int i = 0; i < this.SleepingBagPoints.Length; i++)
				{
					global::SleepingBagCamper sleepingBagCamper = base.gameManager.CreateEntity(this.SleepingBagEntity.resourcePath, this.SleepingBagPoints[i].localPosition, this.SleepingBagPoints[i].localRotation, true) as global::SleepingBagCamper;
					if (sleepingBagCamper != null)
					{
						sleepingBagCamper.SetParent(this, false, false);
						sleepingBagCamper.SetSeat(base.GetSeatAtIndex(i), false);
						sleepingBagCamper.Spawn();
					}
				}
				this.PostConditionalRefresh();
				return;
			}
			int num = 0;
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::SleepingBagCamper sleepingBagCamper2 = baseEntity as global::SleepingBagCamper;
				if (sleepingBagCamper2 != null)
				{
					sleepingBagCamper2.SetSeat(base.GetSeatAtIndex(num++), true);
				}
				else
				{
					global::IItemContainerEntity itemContainerEntity = baseEntity as global::IItemContainerEntity;
					if (itemContainerEntity != null)
					{
						global::ItemContainer inventory = itemContainerEntity.inventory;
						inventory.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
					}
				}
			}
		}
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x00139F60 File Offset: 0x00138160
	protected override Vector3 ModifySeatPositionLocalSpace(int index, Vector3 desiredPos)
	{
		global::CamperSeatConfig seatConfig = this.GetSeatConfig();
		if (seatConfig != null && seatConfig.SeatPositions.Length > index)
		{
			return seatConfig.SeatPositions[index].localPosition;
		}
		return base.ModifySeatPositionLocalSpace(index, desiredPos);
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x00139FA0 File Offset: 0x001381A0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.wasLoaded = true;
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x00139FB0 File Offset: 0x001381B0
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave)
		{
			global::Locker locker = base.gameManager.CreateEntity(this.LockerEntity.resourcePath, this.LockerPoint.localPosition, this.LockerPoint.localRotation, true) as global::Locker;
			locker.SetParent(this, false, false);
			locker.Spawn();
			global::ItemContainer inventory = locker.inventory;
			inventory.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
			this.activeLocker.Set(locker);
			global::BaseOven baseOven = base.gameManager.CreateEntity(this.BbqEntity.resourcePath, this.BbqPoint.localPosition, this.BbqPoint.localRotation, true) as global::BaseOven;
			baseOven.SetParent(this, false, false);
			baseOven.Spawn();
			global::ItemContainer inventory2 = baseOven.inventory;
			inventory2.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory2.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
			this.activeBbq.Set(baseOven);
			global::StorageContainer storageContainer = base.gameManager.CreateEntity(this.StorageEntity.resourcePath, this.StoragePoint.localPosition, this.StoragePoint.localRotation, true) as global::StorageContainer;
			storageContainer.SetParent(this, false, false);
			storageContainer.Spawn();
			global::ItemContainer inventory3 = storageContainer.inventory;
			inventory3.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory3.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
			this.activeStorage.Set(storageContainer);
			this.PostConditionalRefresh();
		}
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x0013A134 File Offset: 0x00138334
	private void OnItemAddedRemoved(global::Item item, bool add)
	{
		global::Item associatedItemInstance = this.AssociatedItemInstance;
		if (associatedItemInstance == null)
		{
			return;
		}
		associatedItemInstance.LockUnlock(!this.CanBeMovedNowOnVehicle());
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x0013A150 File Offset: 0x00138350
	protected override bool CanBeMovedNowOnVehicle()
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::IItemContainerEntity itemContainerEntity = baseEntity as global::IItemContainerEntity;
			if (itemContainerEntity != null && !itemContainerEntity.IsUnityNull<global::IItemContainerEntity>() && !itemContainerEntity.inventory.IsEmpty())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600312A RID: 12586 RVA: 0x0013A1C0 File Offset: 0x001383C0
	public override Translate.Phrase CannotBeMovedNowReason()
	{
		return global::VehicleModuleStorage.StorageCantBeMovedError;
	}

	// Token: 0x0600312B RID: 12587 RVA: 0x0013A1C8 File Offset: 0x001383C8
	protected override void PostConditionalRefresh()
	{
		base.PostConditionalRefresh();
		if (base.isClient)
		{
			return;
		}
		global::CamperSeatConfig seatConfig = this.GetSeatConfig();
		if (seatConfig != null && this.mountPoints != null)
		{
			for (int i = 0; i < this.mountPoints.Count; i++)
			{
				if (this.mountPoints[i].mountable != null)
				{
					this.mountPoints[i].mountable.transform.position = seatConfig.SeatPositions[i].position;
					this.mountPoints[i].mountable.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}
		if (this.activeBbq.IsValid(base.isServer) && seatConfig != null)
		{
			global::BaseOven baseOven = this.activeBbq.Get(true);
			baseOven.transform.position = seatConfig.StovePosition.position;
			baseOven.transform.rotation = seatConfig.StovePosition.rotation;
			baseOven.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		if (this.activeStorage.IsValid(base.isServer) && seatConfig != null)
		{
			global::StorageContainer storageContainer = this.activeStorage.Get(base.isServer);
			storageContainer.transform.position = seatConfig.StoragePosition.position;
			storageContainer.transform.rotation = seatConfig.StoragePosition.rotation;
			storageContainer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x0013A324 File Offset: 0x00138524
	private global::CamperSeatConfig GetSeatConfig()
	{
		List<Rust.Modular.ConditionalObject> conditionals = base.GetConditionals();
		global::CamperSeatConfig result = null;
		foreach (Rust.Modular.ConditionalObject conditionalObject in conditionals)
		{
			global::CamperSeatConfig camperSeatConfig;
			if (conditionalObject.gameObject.activeSelf && conditionalObject.gameObject.TryGetComponent<global::CamperSeatConfig>(out camperSeatConfig))
			{
				result = camperSeatConfig;
			}
		}
		return result;
	}

	// Token: 0x0600312D RID: 12589 RVA: 0x0013A394 File Offset: 0x00138594
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.camperModule == null)
		{
			info.msg.camperModule = Facepunch.Pool.Get<CamperModule>();
		}
		info.msg.camperModule.bbqId = this.activeBbq.uid;
		info.msg.camperModule.lockerId = this.activeLocker.uid;
		info.msg.camperModule.storageID = this.activeStorage.uid;
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x0013A418 File Offset: 0x00138618
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_OpenLocker(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		global::IItemContainerEntity itemContainerEntity = this.activeLocker.Get(base.isServer);
		if (!itemContainerEntity.IsUnityNull<global::IItemContainerEntity>())
		{
			itemContainerEntity.PlayerOpenLoot(player, "", true);
			return;
		}
		Debug.LogError(base.GetType().Name + ": No container component found.");
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x0013A484 File Offset: 0x00138684
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_OpenStorage(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		global::IItemContainerEntity itemContainerEntity = this.activeStorage.Get(base.isServer);
		if (!itemContainerEntity.IsUnityNull<global::IItemContainerEntity>())
		{
			itemContainerEntity.PlayerOpenLoot(player, "", true);
			return;
		}
		Debug.LogError(base.GetType().Name + ": No container component found.");
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x0013A4F0 File Offset: 0x001386F0
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot)
		{
			if (this.activeStorage.IsValid(base.isServer))
			{
				this.activeStorage.Get(base.isServer).DropItems(null);
			}
			if (this.activeBbq.IsValid(base.isServer))
			{
				this.activeBbq.Get(base.isServer).DropItems(null);
			}
			if (this.activeLocker.IsValid(base.isServer))
			{
				this.activeLocker.Get(base.isServer).DropItems(null);
			}
		}
		base.DoServerDestroy();
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x0013A588 File Offset: 0x00138788
	public global::IItemContainerEntity GetContainer()
	{
		global::Locker locker = this.activeLocker.Get(base.isServer);
		if (locker != null && locker.IsValid() && !locker.inventory.IsEmpty())
		{
			return locker;
		}
		global::BaseOven baseOven = this.activeBbq.Get(base.isServer);
		if (baseOven != null && baseOven.IsValid() && !baseOven.inventory.IsEmpty())
		{
			return baseOven;
		}
		global::StorageContainer storageContainer = this.activeStorage.Get(base.isServer);
		if (storageContainer != null && storageContainer.IsValid() && !storageContainer.inventory.IsEmpty())
		{
			return storageContainer;
		}
		return null;
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x0013A62C File Offset: 0x0013882C
	public override string Admin_Who()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::SleepingBagCamper sleepingBagCamper = baseEntity as global::SleepingBagCamper;
			if (sleepingBagCamper != null)
			{
				stringBuilder.AppendLine(string.Format("Bag {0}:", num++));
				stringBuilder.AppendLine(sleepingBagCamper.Admin_Who());
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x0013A6B8 File Offset: 0x001388B8
	public override bool CanBeLooted(global::BasePlayer player)
	{
		if (base.IsOnAVehicle && base.Vehicle.IsDead())
		{
			return base.CanBeLooted(player);
		}
		return base.CanBeLooted(player) && this.IsOnThisModule(player);
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x0013A6EC File Offset: 0x001388EC
	public override bool IsOnThisModule(global::BasePlayer player)
	{
		if (base.IsOnThisModule(player))
		{
			return true;
		}
		if (!player.isMounted)
		{
			return false;
		}
		OBB obb = new OBB(base.transform, this.bounds);
		return obb.Contains(player.CenterPoint());
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x0013A730 File Offset: 0x00138930
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.camperModule != null)
		{
			this.activeBbq.uid = info.msg.camperModule.bbqId;
			this.activeLocker.uid = info.msg.camperModule.lockerId;
			this.activeStorage.uid = info.msg.camperModule.storageID;
		}
	}

	// Token: 0x04001C84 RID: 7300
	public global::GameObjectRef SleepingBagEntity;

	// Token: 0x04001C85 RID: 7301
	public Transform[] SleepingBagPoints;

	// Token: 0x04001C86 RID: 7302
	public global::GameObjectRef LockerEntity;

	// Token: 0x04001C87 RID: 7303
	public Transform LockerPoint;

	// Token: 0x04001C88 RID: 7304
	public global::GameObjectRef BbqEntity;

	// Token: 0x04001C89 RID: 7305
	public Transform BbqPoint;

	// Token: 0x04001C8A RID: 7306
	public global::GameObjectRef StorageEntity;

	// Token: 0x04001C8B RID: 7307
	public Transform StoragePoint;

	// Token: 0x04001C8C RID: 7308
	public global::EntityRef<global::BaseOven> activeBbq;

	// Token: 0x04001C8D RID: 7309
	public global::EntityRef<global::Locker> activeLocker;

	// Token: 0x04001C8E RID: 7310
	public global::EntityRef<global::StorageContainer> activeStorage;

	// Token: 0x04001C8F RID: 7311
	private bool wasLoaded;
}
