using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001AE RID: 430
public class ContainerCorpse : global::ConstructableEntity
{
	// Token: 0x06001E3A RID: 7738 RVA: 0x000BC40C File Offset: 0x000BA60C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ContainerCorpse.OnRpcMessage", 0))
		{
			if (rpc == 1735184033U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestOwnerData ");
				}
				using (TimeWarning.New("SERVER_RequestOwnerData", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1735184033U, "SERVER_RequestOwnerData", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1735184033U, "SERVER_RequestOwnerData", this, player, 3f))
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
							this.SERVER_RequestOwnerData(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_RequestOwnerData", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001E3B RID: 7739 RVA: 0x000BC5DC File Offset: 0x000BA7DC
	public static bool IsValidPointForEntity(uint prefabID, Vector3 point, Quaternion rotation, global::BaseEntity ignoredEntity = null, int mask = 536870912, bool ignoreChildrenOfEntity = false)
	{
		global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(prefabID);
		using (PooledList<Type> pooledList = Facepunch.Pool.Get<PooledList<Type>>())
		{
			pooledList.Add(typeof(global::DebrisEntity));
			if (global::DeployVolume.Check(point, rotation, volumes, pooledList, global::DeployVolume.TypeFilterMode.Ignore, ignoredEntity, mask, ignoreChildrenOfEntity))
			{
				return false;
			}
		}
		global::Socket_Base[] array = global::PrefabAttribute.server.FindAll<global::Socket_Base>(prefabID);
		global::Construction.Target target = new global::Construction.Target
		{
			position = point,
			rotation = rotation.eulerAngles,
			onTerrain = (Mathf.Abs(global::TerrainMeta.HeightMap.GetHeight(point) - point.y) < 0.05f)
		};
		global::Construction.Placement placement = new global::Construction.Placement(target);
		placement.position = target.position;
		placement.rotation = rotation;
		foreach (global::Socket_Base socket_Base in array)
		{
			if (socket_Base.male && !socket_Base.CheckSocketMods(ref placement))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001E3C RID: 7740 RVA: 0x000BC6E8 File Offset: 0x000BA8E8
	public bool InValidPosition()
	{
		int mask = base.IsNearlyBuilt() ? 537001984 : 536870912;
		return global::ContainerCorpse.IsValidPointForEntity(this.entityToSpawn.resourceID, base.transform.position, base.transform.rotation, this, mask, false);
	}

	// Token: 0x06001E3D RID: 7741 RVA: 0x000BC734 File Offset: 0x000BA934
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		bool flag = false;
		if (base.isServer)
		{
			flag = this.IsOwner(player);
		}
		return flag && this.pickup.enabled && (!this.pickup.requireHammer || player.IsHoldingEntity<global::Hammer>());
	}

	// Token: 0x06001E3E RID: 7742 RVA: 0x000BC77C File Offset: 0x000BA97C
	public override bool HasSlot(global::BaseEntity.Slot slot)
	{
		return slot != global::BaseEntity.Slot.Lock && base.HasSlot(slot);
	}

	// Token: 0x06001E3F RID: 7743 RVA: 0x000BC78C File Offset: 0x000BA98C
	public override void OnInventoryFirstCreated(global::ItemContainer container)
	{
		base.OnInventoryFirstCreated(container);
		base.inventory.SetFlag(global::ItemContainer.Flag.NoItemInput, true);
	}

	// Token: 0x06001E40 RID: 7744 RVA: 0x000BC7A8 File Offset: 0x000BA9A8
	public void TakeFrom(global::ItemContainer[] source, float savePercent = 0f)
	{
		global::DroppedItemContainer.TakeFractionOfItems(source, base.inventory, savePercent);
		base.inventory.capacity = base.inventory.itemList.Count;
	}

	// Token: 0x06001E41 RID: 7745 RVA: 0x000BC7D4 File Offset: 0x000BA9D4
	protected override bool CanRepair(global::BasePlayer player)
	{
		if (!this.RunBuildingChecks(player))
		{
			return false;
		}
		bool flag = this.IsOwner(player);
		if (flag && !this.InValidPosition())
		{
			if (global::DeployVolume.LastDeployHit != null)
			{
				global::BaseEntity baseEntity = global::DeployVolume.LastDeployHit.ToBaseEntity(false);
				if (baseEntity != null)
				{
					player.ShowBlockedByEntityToast(baseEntity, global::Construction.lastPlacementError);
				}
			}
			else
			{
				player.ShowToast(global::GameTip.Styles.Error, global::Construction.lastPlacementError, false, Array.Empty<string>());
			}
			return false;
		}
		return flag && base.CanRepair(player);
	}

	// Token: 0x06001E42 RID: 7746 RVA: 0x000BC850 File Offset: 0x000BAA50
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return this.isLootable && this.IsOwner(player);
	}

	// Token: 0x06001E43 RID: 7747 RVA: 0x000BC864 File Offset: 0x000BAA64
	private bool RunBuildingChecks(global::BasePlayer player)
	{
		GameObject gameObject = this.entityToSpawn.Get();
		global::BaseEntity baseEntity = (gameObject != null) ? gameObject.GetComponent<global::BaseEntity>() : null;
		if (baseEntity == null)
		{
			Debug.LogError("Prefab not found for '" + this.entityToSpawn.resourcePath + "'");
			return false;
		}
		global::Construction construction = global::PrefabAttribute.server.Find<global::Construction>(baseEntity.prefabID);
		if (construction == null)
		{
			Debug.LogError("Construction not found on '" + this.entityToSpawn.resourcePath + "'");
			return false;
		}
		if (construction.isBuildingPrivilege)
		{
			global::BuildingPrivlidge componentInChildren = base.GetComponentInChildren<global::BuildingPrivlidge>();
			if (!player.CanPlaceBuildingPrivilege(base.transform.position, base.transform.rotation, construction.bounds, componentInChildren))
			{
				player.ShowToast(global::GameTip.Styles.Red_Normal, "Can't stack building privileges", false, Array.Empty<string>());
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001E44 RID: 7748 RVA: 0x000BC93C File Offset: 0x000BAB3C
	public override void OnRepairFinished(global::BasePlayer player)
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.entityToSpawn.resourcePath, base.transform.position, base.transform.rotation, true);
		if (base.HasParent())
		{
			baseEntity.SetParent(base.GetParentEntity(), true, false);
		}
		baseEntity.OwnerID = base.OwnerID;
		baseEntity.skinID = this.skinID;
		baseEntity.Spawn();
		global::StorageContainer storageContainer = baseEntity as global::StorageContainer;
		if (storageContainer != null)
		{
			storageContainer.MoveAllInventoryItems(base.inventory);
		}
		else
		{
			global::ContainerIOEntity containerIOEntity = baseEntity as global::ContainerIOEntity;
			if (containerIOEntity != null)
			{
				containerIOEntity.MoveAllInventoryItems(base.inventory);
			}
		}
		global::BuildingPrivlidge buildingPrivlidge = baseEntity as global::BuildingPrivlidge;
		if (buildingPrivlidge != null)
		{
			global::BuildingPrivlidge componentInChildren = base.GetComponentInChildren<global::BuildingPrivlidge>();
			if (componentInChildren == null)
			{
				Debug.LogError("Can't copy auth list from corpse to TC: no BuildingPrivilege found in '" + base.PrefabName + "'");
			}
			else
			{
				buildingPrivlidge.SetAuthListFrom(componentInChildren);
			}
		}
		global::DecayEntity decayEntity = baseEntity as global::DecayEntity;
		if (decayEntity != null)
		{
			decayEntity.AttachToBuilding(null);
		}
		this.SpawnLock(baseEntity);
		base.Kill(global::BaseNetworkable.DestroyMode.None);
		baseEntity.SendNetworkUpdateImmediate();
		if (this.spawnEffect.isValid)
		{
			global::Effect.server.Run(this.spawnEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06001E45 RID: 7749 RVA: 0x000BCA74 File Offset: 0x000BAC74
	public void SaveLock(global::BaseLock lockEntity)
	{
		global::BaseNetworkable.SaveInfo saveInfo = default(global::BaseNetworkable.SaveInfo);
		saveInfo.forDisk = true;
		using (saveInfo.msg = Facepunch.Pool.Get<ProtoBuf.Entity>())
		{
			lockEntity.Save(saveInfo);
			ProtoBuf.CodeLock codeLock = saveInfo.msg.codeLock;
			this.codelockData = ((codeLock != null) ? codeLock.Copy() : null);
			ProtoBuf.KeyLock keyLock = saveInfo.msg.keyLock;
			this.keylockData = ((keyLock != null) ? keyLock.Copy() : null);
			this.lockOwnerId = lockEntity.OwnerID;
		}
	}

	// Token: 0x06001E46 RID: 7750 RVA: 0x000BCB0C File Offset: 0x000BAD0C
	private void SpawnLock(global::BaseEntity parent)
	{
		global::BaseEntity baseEntity;
		bool b;
		if (this.codelockData != null)
		{
			baseEntity = (global::GameManager.server.CreateEntity("Assets/Prefabs/Locks/Keypad/lock.code.prefab", default(Vector3), default(Quaternion), true) as global::CodeLock);
			b = (this.codelockData.pv != null && !string.IsNullOrEmpty(this.codelockData.pv.code));
		}
		else
		{
			if (this.keylockData == null)
			{
				return;
			}
			baseEntity = (global::GameManager.server.CreateEntity("Assets/Prefabs/Locks/keylock/lock.key.prefab", default(Vector3), default(Quaternion), true) as global::KeyLock);
			b = true;
		}
		baseEntity.SetParent(parent, parent.GetSlotAnchorName(global::BaseEntity.Slot.Lock), false, false);
		baseEntity.OwnerID = this.lockOwnerId;
		global::CodeLock codeLock = baseEntity as global::CodeLock;
		if (codeLock != null && this.codelockData != null)
		{
			codeLock.LoadCodelockPrivateData(this.codelockData);
		}
		else
		{
			global::KeyLock keyLock = baseEntity as global::KeyLock;
			if (keyLock != null && this.keylockData != null)
			{
				keyLock.LoadKeylockData(this.keylockData);
			}
		}
		baseEntity.SetFlag(global::BaseEntity.Flags.Locked, b, false, false);
		baseEntity.Spawn();
		parent.SetSlot(global::BaseEntity.Slot.Lock, baseEntity);
	}

	// Token: 0x06001E47 RID: 7751 RVA: 0x000BCC24 File Offset: 0x000BAE24
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (base.inventory.IsEmpty())
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
		}
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x000BCC4C File Offset: 0x000BAE4C
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void SERVER_RequestOwnerData(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.IsOwner(player))
		{
			this.SendOwnerData(player);
		}
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x000BCC7C File Offset: 0x000BAE7C
	public virtual void SendOwnerData(global::BasePlayer player)
	{
		base.ClientRPC(global::RpcTarget.Player("CLIENT_ReceiveOwnerData", player));
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x000BCC90 File Offset: 0x000BAE90
	public bool IsOwner(global::BasePlayer player)
	{
		if (player.userID == base.OwnerID)
		{
			return true;
		}
		global::BuildingPrivlidge cachedTc = this.GetCachedTc();
		return cachedTc != null && cachedTc.IsAuthed(player);
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x000BCCD0 File Offset: 0x000BAED0
	private global::BuildingPrivlidge GetCachedTc()
	{
		if (this._cachedTc != null && this._cachedTc.IsDestroyed)
		{
			this._cachedTc = null;
		}
		if (this._cachedTc == null || UnityEngine.Time.realtimeSinceStartup > this._cacheTimeout)
		{
			this._cachedTc = null;
			global::BuildingManager.Building building = base.GetBuilding();
			if (building != null)
			{
				this._cachedTc = building.GetDominatingBuildingPrivilege();
			}
			if (this._cachedTc == null)
			{
				return base.GetNearestBuildingPrivilege(true, 3f);
			}
			this._cacheTimeout = UnityEngine.Time.realtimeSinceStartup + 3f;
		}
		return this._cachedTc;
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x000BCD6C File Offset: 0x000BAF6C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			if (base.inventory != null)
			{
				info.msg.storageBox = Facepunch.Pool.Get<StorageBox>();
				info.msg.storageBox.contents = base.inventory.Save(true);
			}
			ContainerCorpseData containerCorpseData = Facepunch.Pool.Get<ContainerCorpseData>();
			info.msg.containerCorpse = containerCorpseData;
			containerCorpseData.codeLock = this.codelockData;
			containerCorpseData.keyLock = this.keylockData;
			containerCorpseData.lockOwnerId = this.lockOwnerId;
		}
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x000BCDF4 File Offset: 0x000BAFF4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.containerCorpse != null)
		{
			ProtoBuf.CodeLock codeLock = info.msg.containerCorpse.codeLock;
			this.codelockData = ((codeLock != null) ? codeLock.Copy() : null);
			ProtoBuf.KeyLock keyLock = info.msg.containerCorpse.keyLock;
			this.keylockData = ((keyLock != null) ? keyLock.Copy() : null);
			this.lockOwnerId = info.msg.containerCorpse.lockOwnerId;
		}
	}

	// Token: 0x04000EC2 RID: 3778
	[Header("Container Corpse")]
	public Collider mainCollider;

	// Token: 0x04000EC3 RID: 3779
	public const global::BaseEntity.Flags Flag_Empty = global::BaseEntity.Flags.Reserved13;

	// Token: 0x04000EC4 RID: 3780
	private ProtoBuf.CodeLock codelockData;

	// Token: 0x04000EC5 RID: 3781
	private ProtoBuf.KeyLock keylockData;

	// Token: 0x04000EC6 RID: 3782
	private ulong lockOwnerId;

	// Token: 0x04000EC7 RID: 3783
	private global::BuildingPrivlidge _cachedTc;

	// Token: 0x04000EC8 RID: 3784
	private float _cacheTimeout;
}
