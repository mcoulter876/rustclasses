using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002E4 RID: 740
public class TrainCarUnloadable : global::TrainCar
{
	// Token: 0x06002FEE RID: 12270 RVA: 0x00131BD0 File Offset: 0x0012FDD0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TrainCarUnloadable.OnRpcMessage", 0))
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
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x00131D84 File Offset: 0x0012FF84
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old.HasFlag(global::BaseEntity.Flags.Reserved4) != next.HasFlag(global::BaseEntity.Flags.Reserved4) && this.fuelHatches != null)
		{
			this.fuelHatches.LinedUpStateChanged(base.LinedUpToUnload);
		}
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x00131DE4 File Offset: 0x0012FFE4
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (this.IsDead() || base.IsDestroyed)
		{
			return;
		}
		global::LootContainer lootContainer;
		if (child.TryGetComponent<global::LootContainer>(out lootContainer))
		{
			if (base.isServer)
			{
				lootContainer.inventory.SetLocked(!this.IsEmpty(), false);
			}
			this.lootContainers.Add(new global::EntityRef<global::LootContainer>(lootContainer.net.ID));
		}
		if (base.isServer && child.prefabID == this.storagePrefab.GetEntity().prefabID)
		{
			global::StorageContainer storageContainer = (global::StorageContainer)child;
			this.storageInstance.Set(storageContainer);
			if (!Rust.Application.isLoadingSave)
			{
				this.FillWithLoot(storageContainer);
			}
		}
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x00131E8C File Offset: 0x0013008C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseTrain != null)
		{
			this.lootTypeIndex = info.msg.baseTrain.lootTypeIndex;
			if (base.isServer)
			{
				this.SetVisualOreLevel(info.msg.baseTrain.lootPercent);
			}
		}
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x00131EE4 File Offset: 0x001300E4
	public bool IsEmpty()
	{
		return this.GetOrePercent() == 0f;
	}

	// Token: 0x06002FF3 RID: 12275 RVA: 0x00131EF4 File Offset: 0x001300F4
	public bool TryGetLootType(out global::TrainWagonLootData.LootOption lootOption)
	{
		return global::TrainWagonLootData.instance.TryGetLootFromIndex(this.lootTypeIndex, out lootOption);
	}

	// Token: 0x06002FF4 RID: 12276 RVA: 0x00131F08 File Offset: 0x00130108
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && !this.IsEmpty();
	}

	// Token: 0x06002FF5 RID: 12277 RVA: 0x00131F20 File Offset: 0x00130120
	public int GetFilledLootAmount()
	{
		global::TrainWagonLootData.LootOption lootOption;
		if (this.TryGetLootType(out lootOption))
		{
			return lootOption.maxLootAmount;
		}
		Debug.LogWarning(base.GetType().Name + ": Called GetFilledLootAmount without a lootTypeIndex set.");
		return 0;
	}

	// Token: 0x06002FF6 RID: 12278 RVA: 0x00131F5C File Offset: 0x0013015C
	public void SetVisualOreLevel(float percent)
	{
		if (this.orePlaneColliderDetailed == null)
		{
			return;
		}
		this._oreScale.y = Mathf.Clamp01(percent);
		this.orePlaneColliderDetailed.localScale = this._oreScale;
		if (base.isClient)
		{
			this.orePlaneVisuals.localScale = this._oreScale;
			this.orePlaneVisuals.gameObject.SetActive(percent > 0f);
		}
		if (base.isServer)
		{
			this.orePlaneColliderWorld.localScale = this._oreScale;
		}
	}

	// Token: 0x06002FF7 RID: 12279 RVA: 0x00131FE4 File Offset: 0x001301E4
	private void AnimateUnload(float startPercent)
	{
		this.prevAnimTime = UnityEngine.Time.time;
		this.animPercent = startPercent;
		if (base.isClient && this.unloadingFXContainer != null)
		{
			this.unloadingFXContainer.Play();
		}
		base.InvokeRepeating(new Action(this.UnloadAnimTick), 0f, 0f);
	}

	// Token: 0x06002FF8 RID: 12280 RVA: 0x00132040 File Offset: 0x00130240
	private void UnloadAnimTick()
	{
		this.animPercent -= (UnityEngine.Time.time - this.prevAnimTime) / 40f;
		this.SetVisualOreLevel(this.animPercent);
		this.prevAnimTime = UnityEngine.Time.time;
		if (this.animPercent <= 0f)
		{
			this.EndUnloadAnim();
		}
	}

	// Token: 0x06002FF9 RID: 12281 RVA: 0x00132098 File Offset: 0x00130298
	private void EndUnloadAnim()
	{
		if (base.isClient && this.unloadingFXContainer != null)
		{
			this.unloadingFXContainer.Stop();
		}
		base.CancelInvoke(new Action(this.UnloadAnimTick));
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x001320D0 File Offset: 0x001302D0
	public float GetOrePercent()
	{
		if (base.isServer)
		{
			return global::TrainWagonLootData.GetOrePercent(this.lootTypeIndex, this.GetStorageContainer());
		}
		return 0f;
	}

	// Token: 0x06002FFB RID: 12283 RVA: 0x001320F4 File Offset: 0x001302F4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseTrain.lootTypeIndex = this.lootTypeIndex;
		info.msg.baseTrain.lootPercent = this.GetOrePercent();
	}

	// Token: 0x06002FFC RID: 12284 RVA: 0x0013212C File Offset: 0x0013032C
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot)
		{
			foreach (global::EntityRef<global::LootContainer> entityRef in this.lootContainers)
			{
				global::LootContainer lootContainer = entityRef.Get(base.isServer);
				if (lootContainer != null && lootContainer.inventory != null && !lootContainer.inventory.IsLocked())
				{
					lootContainer.DropItems(null);
				}
			}
		}
		base.DoServerDestroy();
	}

	// Token: 0x06002FFD RID: 12285 RVA: 0x001321B8 File Offset: 0x001303B8
	public bool IsLinedUpToUnload(BoxCollider unloaderBounds)
	{
		foreach (BoxCollider boxCollider in this.unloadingAreas)
		{
			if (unloaderBounds.bounds.Intersects(boxCollider.bounds))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002FFE RID: 12286 RVA: 0x001321F8 File Offset: 0x001303F8
	public void FillWithLoot(global::StorageContainer sc)
	{
		sc.inventory.Clear();
		global::ItemManager.DoRemoves(false);
		global::TrainWagonLootData.LootOption lootOption = global::TrainWagonLootData.instance.GetLootOption(this.wagonType, out this.lootTypeIndex);
		int amount = UnityEngine.Random.Range(lootOption.minLootAmount, lootOption.maxLootAmount);
		global::ItemDefinition itemToCreate = global::ItemManager.FindItemDefinition(lootOption.lootItem.itemid);
		sc.inventory.AddItem(itemToCreate, amount, 0UL, global::ItemContainer.LimitStack.All);
		sc.inventory.SetLocked(true, false);
		this.SetVisualOreLevel(this.GetOrePercent());
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002FFF RID: 12287 RVA: 0x00132280 File Offset: 0x00130480
	public void EmptyOutLoot(global::StorageContainer sc)
	{
		sc.inventory.Clear();
		global::ItemManager.DoRemoves(false);
		this.SetVisualOreLevel(this.GetOrePercent());
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003000 RID: 12288 RVA: 0x001322A8 File Offset: 0x001304A8
	public void BeginUnloadAnimation()
	{
		float orePercent = this.GetOrePercent();
		this.AnimateUnload(orePercent);
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_AnimateUnload"), orePercent);
	}

	// Token: 0x06003001 RID: 12289 RVA: 0x001322D4 File Offset: 0x001304D4
	public void EndEmptyProcess()
	{
		float orePercent = this.GetOrePercent();
		if (orePercent <= 0f)
		{
			this.lootTypeIndex = -1;
			foreach (global::EntityRef<global::LootContainer> entityRef in this.lootContainers)
			{
				global::LootContainer lootContainer = entityRef.Get(base.isServer);
				if (lootContainer != null && lootContainer.inventory != null)
				{
					lootContainer.inventory.SetLocked(false, false);
				}
			}
		}
		this.SetVisualOreLevel(orePercent);
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_StopAnimateUnload"), orePercent);
		this.decayingFor = 0f;
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x00132388 File Offset: 0x00130588
	public global::StorageContainer GetStorageContainer()
	{
		global::StorageContainer storageContainer = this.storageInstance.Get(base.isServer);
		if (storageContainer.IsValid())
		{
			return storageContainer;
		}
		return null;
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x001323B4 File Offset: 0x001305B4
	protected override float GetDecayMinutes(bool hasPassengers)
	{
		if ((this.wagonType == global::TrainCarUnloadable.WagonType.Ore || this.wagonType == global::TrainCarUnloadable.WagonType.Fuel) && !hasPassengers && this.IsEmpty())
		{
			return global::TrainCarUnloadable.decayminutesafterunload;
		}
		return base.GetDecayMinutes(hasPassengers);
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x001323E0 File Offset: 0x001305E0
	protected override bool CanDieFromDecayNow()
	{
		return this.IsEmpty() || base.CanDieFromDecayNow();
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x001323F4 File Offset: 0x001305F4
	public override bool AdminFixUp(int tier)
	{
		if (!base.AdminFixUp(tier))
		{
			return false;
		}
		global::StorageContainer storageContainer = this.GetStorageContainer();
		if (storageContainer.IsValid())
		{
			if (tier > 1)
			{
				this.FillWithLoot(storageContainer);
			}
			else
			{
				this.EmptyOutLoot(storageContainer);
			}
		}
		return true;
	}

	// Token: 0x06003006 RID: 12294 RVA: 0x00132430 File Offset: 0x00130630
	public float MinDistToUnloadingArea(Vector3 point)
	{
		float num = float.MaxValue;
		point.y = 0f;
		foreach (BoxCollider boxCollider in this.unloadingAreas)
		{
			Vector3 b = boxCollider.transform.position + boxCollider.transform.rotation * boxCollider.center;
			b.y = 0f;
			float num2 = Vector3.Distance(point, b);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x001324B0 File Offset: 0x001306B0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_Open(global::BaseEntity.RPCMessage msg)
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
		global::StorageContainer storageContainer = this.GetStorageContainer();
		if (storageContainer.IsValid())
		{
			storageContainer.PlayerOpenLoot(player, "", true);
			return;
		}
		Debug.LogError(base.GetType().Name + ": No container component found.");
	}

	// Token: 0x06003008 RID: 12296 RVA: 0x00132510 File Offset: 0x00130710
	public void SetLootPercentage(float value)
	{
		global::TrainWagonLootData.SetOrePercent(this.lootTypeIndex, this.GetStorageContainer(), value);
	}

	// Token: 0x04001B47 RID: 6983
	[Header("Train Car Unloadable")]
	[SerializeField]
	private global::GameObjectRef storagePrefab;

	// Token: 0x04001B48 RID: 6984
	[SerializeField]
	private BoxCollider[] unloadingAreas;

	// Token: 0x04001B49 RID: 6985
	[SerializeField]
	private global::TrainCarFuelHatches fuelHatches;

	// Token: 0x04001B4A RID: 6986
	[SerializeField]
	private Transform orePlaneVisuals;

	// Token: 0x04001B4B RID: 6987
	[SerializeField]
	private Transform orePlaneColliderDetailed;

	// Token: 0x04001B4C RID: 6988
	[SerializeField]
	private Transform orePlaneColliderWorld;

	// Token: 0x04001B4D RID: 6989
	[SerializeField]
	[Range(0f, 1f)]
	public float vacuumStretchPercent = 0.5f;

	// Token: 0x04001B4E RID: 6990
	[SerializeField]
	private global::ParticleSystemContainer unloadingFXContainer;

	// Token: 0x04001B4F RID: 6991
	[SerializeField]
	private ParticleSystem unloadingFX;

	// Token: 0x04001B50 RID: 6992
	public global::TrainCarUnloadable.WagonType wagonType;

	// Token: 0x04001B51 RID: 6993
	private int lootTypeIndex = -1;

	// Token: 0x04001B52 RID: 6994
	private List<global::EntityRef<global::LootContainer>> lootContainers = new List<global::EntityRef<global::LootContainer>>();

	// Token: 0x04001B53 RID: 6995
	private Vector3 _oreScale = Vector3.one;

	// Token: 0x04001B54 RID: 6996
	private float animPercent;

	// Token: 0x04001B55 RID: 6997
	private float prevAnimTime;

	// Token: 0x04001B56 RID: 6998
	[ServerVar(Help = "How long before an unloadable train car despawns afer being unloaded")]
	public static float decayminutesafterunload = 10f;

	// Token: 0x04001B57 RID: 6999
	private global::EntityRef<global::StorageContainer> storageInstance;

	// Token: 0x020002E5 RID: 741
	public enum WagonType
	{
		// Token: 0x04001B59 RID: 7001
		Ore,
		// Token: 0x04001B5A RID: 7002
		Lootboxes,
		// Token: 0x04001B5B RID: 7003
		Fuel
	}
}
