using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002FD RID: 765
public class VehicleModuleStorage : global::VehicleModuleSeating
{
	// Token: 0x06003150 RID: 12624 RVA: 0x0013AE98 File Offset: 0x00139098
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VehicleModuleStorage.OnRpcMessage", 0))
		{
			if (rpc == 4254195175U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Open ");
				}
				using (TimeWarning.New("RPC_Open", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4254195175U, "RPC_Open", this, player, 3f, false))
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
							this.RPC_Open(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Open", true);
					}
				}
				return true;
			}
			if (rpc == 425471188U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TryOpenWithKeycode ");
				}
				using (TimeWarning.New("RPC_TryOpenWithKeycode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(425471188U, "RPC_TryOpenWithKeycode", this, player, 3f, false))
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
							this.RPC_TryOpenWithKeycode(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_TryOpenWithKeycode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x0013B1B4 File Offset: 0x001393B4
	public global::IItemContainerEntity GetContainer()
	{
		global::BaseEntity baseEntity = this.storageUnitInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::IItemContainerEntity;
		}
		return null;
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x0013B1EC File Offset: 0x001393EC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.storageUnitInstance.uid = info.msg.simpleUID.uid;
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x0013B210 File Offset: 0x00139410
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave && this.storage.storageUnitPoint.gameObject.activeSelf)
		{
			this.CreateStorageEntity();
		}
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x0013B23C File Offset: 0x0013943C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		global::IItemContainerEntity container = this.GetContainer();
		if (!container.IsUnityNull<global::IItemContainerEntity>())
		{
			global::ItemContainer inventory = container.inventory;
			inventory.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
		}
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x0013B288 File Offset: 0x00139488
	private void OnItemAddedRemoved(global::Item item, bool add)
	{
		global::Item associatedItemInstance = this.AssociatedItemInstance;
		if (associatedItemInstance == null)
		{
			return;
		}
		associatedItemInstance.LockUnlock(!this.CanBeMovedNowOnVehicle());
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x0013B2A4 File Offset: 0x001394A4
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot)
		{
			global::IItemContainerEntity container = this.GetContainer();
			if (!container.IsUnityNull<global::IItemContainerEntity>())
			{
				container.DropItems(null);
			}
		}
		base.DoServerDestroy();
	}

	// Token: 0x06003157 RID: 12631 RVA: 0x0013B2D4 File Offset: 0x001394D4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.simpleUID = Facepunch.Pool.Get<SimpleUID>();
		info.msg.simpleUID.uid = this.storageUnitInstance.uid;
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x0013B308 File Offset: 0x00139508
	public void CreateStorageEntity()
	{
		if (!base.IsFullySpawned())
		{
			return;
		}
		if (!base.isServer)
		{
			return;
		}
		if (!this.storageUnitInstance.IsValid(base.isServer))
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.storage.storageUnitPrefab.resourcePath, this.storage.storageUnitPoint.localPosition, this.storage.storageUnitPoint.localRotation, true);
			this.storageUnitInstance.Set(baseEntity);
			baseEntity.SetParent(this, false, false);
			baseEntity.Spawn();
			global::ItemContainer inventory = this.GetContainer().inventory;
			inventory.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory.onItemAddedRemoved, new Action<global::Item, bool>(this.OnItemAddedRemoved));
		}
	}

	// Token: 0x06003159 RID: 12633 RVA: 0x0013B3C0 File Offset: 0x001395C0
	public void DestroyStorageEntity()
	{
		if (!base.IsFullySpawned())
		{
			return;
		}
		if (!base.isServer)
		{
			return;
		}
		global::BaseEntity baseEntity = this.storageUnitInstance.Get(base.isServer);
		if (baseEntity.IsValid())
		{
			global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
			if (baseCombatEntity != null)
			{
				baseCombatEntity.Die(null);
				return;
			}
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x0013B414 File Offset: 0x00139614
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Open(global::BaseEntity.RPCMessage msg)
	{
		this.TryOpen(msg.player);
	}

	// Token: 0x0600315B RID: 12635 RVA: 0x0013B424 File Offset: 0x00139624
	private bool TryOpen(global::BasePlayer player)
	{
		if (!player.IsValid() || !this.CanBeLooted(player))
		{
			return false;
		}
		global::IItemContainerEntity container = this.GetContainer();
		if (!container.IsUnityNull<global::IItemContainerEntity>())
		{
			container.PlayerOpenLoot(player, "", true);
		}
		else
		{
			Debug.LogError(base.GetType().Name + ": No container component found.");
		}
		return true;
	}

	// Token: 0x0600315C RID: 12636 RVA: 0x0013B480 File Offset: 0x00139680
	protected override bool CanBeMovedNowOnVehicle()
	{
		global::IItemContainerEntity container = this.GetContainer();
		return container.IsUnityNull<global::IItemContainerEntity>() || container.inventory.IsEmpty();
	}

	// Token: 0x0600315D RID: 12637 RVA: 0x0013B4AC File Offset: 0x001396AC
	public override Translate.Phrase CannotBeMovedNowReason()
	{
		return global::VehicleModuleStorage.StorageCantBeMovedError;
	}

	// Token: 0x0600315E RID: 12638 RVA: 0x0013B4B4 File Offset: 0x001396B4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_TryOpenWithKeycode(global::BaseEntity.RPCMessage msg)
	{
		if (!base.IsOnACar)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string codeEntered = msg.read.String(256, false);
		if (base.Car.CarLock.TryOpenWithCode(player, codeEntered))
		{
			this.TryOpen(player);
			return;
		}
		base.Car.ClientRPC(global::RpcTarget.NetworkGroup("CodeEntryFailed"));
	}

	// Token: 0x04001CB8 RID: 7352
	[SerializeField]
	private global::VehicleModuleStorage.Storage storage;

	// Token: 0x04001CB9 RID: 7353
	private global::EntityRef storageUnitInstance;

	// Token: 0x04001CBA RID: 7354
	public static readonly Translate.Phrase StorageCantBeMovedError = new Translate.Phrase("error.itemsinstorage", "Cannot move item: Storage contains items!");

	// Token: 0x020002FE RID: 766
	[Serializable]
	public class Storage
	{
		// Token: 0x04001CBB RID: 7355
		public global::GameObjectRef storageUnitPrefab;

		// Token: 0x04001CBC RID: 7356
		public Transform storageUnitPoint;
	}
}
