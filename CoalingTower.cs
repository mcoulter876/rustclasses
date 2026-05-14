using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x0200005D RID: 93
public class CoalingTower : global::IOEntity, global::INotifyEntityTrigger
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000A150 File Offset: 0x00008350
	private bool HasTrainCar
	{
		get
		{
			return this.activeTrainCarRef.IsValid(base.isServer);
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000A164 File Offset: 0x00008364
	private bool HasUnloadable
	{
		get
		{
			return this.activeUnloadableRef.IsValid(base.isServer);
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000A178 File Offset: 0x00008378
	private bool HasUnloadableLinedUp
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved2);
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000A188 File Offset: 0x00008388
	// (set) Token: 0x060001AA RID: 426 RVA: 0x0000A190 File Offset: 0x00008390
	public Vector3 UnloadingPos { get; private set; }

	// Token: 0x060001AB RID: 427 RVA: 0x0000A19C File Offset: 0x0000839C
	public override void InitShared()
	{
		base.InitShared();
		this.LootTypeIndex = new global::NetworkedProperty<int>(this);
		this.UnloadingPos = this.unloadingBounds.transform.position + this.unloadingBounds.transform.rotation * this.unloadingBounds.center;
		global::CoalingTower.unloadersInWorld.Add(this);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000A204 File Offset: 0x00008404
	public override void DestroyShared()
	{
		base.DestroyShared();
		global::CoalingTower.unloadersInWorld.Remove(this);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000A218 File Offset: 0x00008418
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.coalingTower != null)
		{
			this.LootTypeIndex.Value = info.msg.coalingTower.lootTypeIndex;
			this.oreStorageInstance.uid = info.msg.coalingTower.oreStorageID;
			this.fuelStorageInstance.uid = info.msg.coalingTower.fuelStorageID;
		}
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000A28C File Offset: 0x0000848C
	public static bool IsUnderAnUnloader(global::TrainCar trainCar, out bool isLinedUp, out Vector3 unloaderPos)
	{
		foreach (global::CoalingTower coalingTower in global::CoalingTower.unloadersInWorld)
		{
			if (coalingTower.TrainCarIsUnder(trainCar, out isLinedUp))
			{
				unloaderPos = coalingTower.UnloadingPos;
				return true;
			}
		}
		isLinedUp = false;
		unloaderPos = Vector3.zero;
		return false;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000A304 File Offset: 0x00008504
	public bool TrainCarIsUnder(global::TrainCar trainCar, out bool isLinedUp)
	{
		isLinedUp = false;
		if (!trainCar.IsValid())
		{
			return false;
		}
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		if (activeUnloadable != null && activeUnloadable.EqualNetID(trainCar))
		{
			isLinedUp = this.HasUnloadableLinedUp;
			return true;
		}
		return false;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000A344 File Offset: 0x00008544
	private global::OreHopper GetOreStorage()
	{
		global::OreHopper oreHopper = this.oreStorageInstance.Get(base.isServer);
		if (oreHopper.IsValid())
		{
			return oreHopper;
		}
		return null;
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000A370 File Offset: 0x00008570
	private global::PercentFullStorageContainer GetFuelStorage()
	{
		global::PercentFullStorageContainer percentFullStorageContainer = this.fuelStorageInstance.Get(base.isServer);
		if (percentFullStorageContainer.IsValid())
		{
			return percentFullStorageContainer;
		}
		return null;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000A39C File Offset: 0x0000859C
	private global::TrainCar GetActiveTrainCar()
	{
		global::TrainCar trainCar = this.activeTrainCarRef.Get(base.isServer);
		if (trainCar.IsValid())
		{
			return trainCar;
		}
		return null;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000A3C8 File Offset: 0x000085C8
	private global::TrainCarUnloadable GetActiveUnloadable()
	{
		global::TrainCarUnloadable trainCarUnloadable = this.activeUnloadableRef.Get(base.isServer);
		if (trainCarUnloadable.IsValid())
		{
			return trainCarUnloadable;
		}
		return null;
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000A3F4 File Offset: 0x000085F4
	private bool OutputBinIsFull()
	{
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		if (activeUnloadable == null)
		{
			return false;
		}
		global::TrainCarUnloadable.WagonType wagonType = activeUnloadable.wagonType;
		if (wagonType == global::TrainCarUnloadable.WagonType.Lootboxes)
		{
			return false;
		}
		if (wagonType != global::TrainCarUnloadable.WagonType.Fuel)
		{
			global::OreHopper oreStorage = this.GetOreStorage();
			return oreStorage != null && oreStorage.IsFull();
		}
		global::PercentFullStorageContainer fuelStorage = this.GetFuelStorage();
		return fuelStorage != null && fuelStorage.IsFull();
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000A458 File Offset: 0x00008658
	private bool WagonIsEmpty()
	{
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		return !(activeUnloadable != null) || activeUnloadable.GetOrePercent() == 0f;
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000A484 File Offset: 0x00008684
	private bool CanUnloadNow(out global::CoalingTower.ActionAttemptStatus attemptStatus)
	{
		if (!this.HasUnloadableLinedUp)
		{
			attemptStatus = global::CoalingTower.ActionAttemptStatus.NoTrainCar;
			return false;
		}
		if (this.OutputBinIsFull())
		{
			attemptStatus = global::CoalingTower.ActionAttemptStatus.OutputIsFull;
			return false;
		}
		attemptStatus = global::CoalingTower.ActionAttemptStatus.NoError;
		return this.IsPowered();
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000A4AC File Offset: 0x000086AC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.coalingTower = Facepunch.Pool.Get<ProtoBuf.CoalingTower>();
		info.msg.coalingTower.lootTypeIndex = this.LootTypeIndex;
		info.msg.coalingTower.oreStorageID = this.oreStorageInstance.uid;
		info.msg.coalingTower.fuelStorageID = this.fuelStorageInstance.uid;
		info.msg.coalingTower.activeUnloadableID = this.activeTrainCarRef.uid;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000A53C File Offset: 0x0000873C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000A59C File Offset: 0x0000879C
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer)
		{
			if (child.prefabID == this.oreStoragePrefab.GetEntity().prefabID)
			{
				this.oreStorageInstance.Set((global::OreHopper)child);
				return;
			}
			if (child.prefabID == this.fuelStoragePrefab.GetEntity().prefabID)
			{
				this.fuelStorageInstance.Set((global::PercentFullStorageContainer)child);
			}
		}
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000A60C File Offset: 0x0000880C
	public void OnEmpty()
	{
		this.ClearActiveTrainCar();
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000A614 File Offset: 0x00008814
	public void OnEntityEnter(global::BaseEntity ent)
	{
		if (!ent.IsValid())
		{
			return;
		}
		if (ent.isClient)
		{
			return;
		}
		global::TrainCar trainCar = ent as global::TrainCar;
		if (trainCar != null)
		{
			this.SetActiveTrainCar(trainCar);
		}
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000A64C File Offset: 0x0000884C
	public void OnEntityLeave(global::BaseEntity ent)
	{
		if (!ent.IsValid())
		{
			return;
		}
		if (ent.isClient)
		{
			return;
		}
		global::BaseEntity y = ent.parentEntity.Get(base.isServer);
		global::TrainCar x = this.activeTrainCarRef.Get(true);
		if (x == ent && x != y)
		{
			this.ClearActiveTrainCar();
		}
	}

	// Token: 0x060001BD RID: 445 RVA: 0x0000A6A4 File Offset: 0x000088A4
	private void SetActiveTrainCar(global::TrainCar trainCar)
	{
		if (this.GetActiveTrainCar() == trainCar)
		{
			return;
		}
		this.activeTrainCarRef.Set(trainCar);
		global::TrainCarUnloadable trainCarUnloadable = trainCar as global::TrainCarUnloadable;
		if (trainCarUnloadable != null)
		{
			this.activeUnloadableRef.Set(trainCarUnloadable);
		}
		else
		{
			this.activeUnloadableRef.Set(null);
		}
		bool flag = this.activeUnloadableRef.IsValid(true);
		this.CheckWagonLinedUp(false);
		if (flag)
		{
			base.InvokeRandomized(new Action(this.CheckWagonLinedUp), 0.15f, 0.15f, 0.015f);
		}
		else
		{
			base.CancelInvoke(new Action(this.CheckWagonLinedUp));
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000A744 File Offset: 0x00008944
	private void ClearActiveTrainCar()
	{
		this.SetActiveTrainCar(null);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0000A750 File Offset: 0x00008950
	private void CheckWagonLinedUp()
	{
		this.CheckWagonLinedUp(true);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000A75C File Offset: 0x0000895C
	private void CheckWagonLinedUp(bool networkUpdate)
	{
		bool b = false;
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		if (activeUnloadable != null)
		{
			b = activeUnloadable.IsLinedUpToUnload(this.unloadingBounds);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, b, false, networkUpdate);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000A798 File Offset: 0x00008998
	private bool TryUnloadActiveWagon(out global::CoalingTower.ActionAttemptStatus attemptStatus)
	{
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		if (activeUnloadable == null)
		{
			attemptStatus = global::CoalingTower.ActionAttemptStatus.NoTrainCar;
			return false;
		}
		global::TrainCarUnloadable.WagonType wagonType = activeUnloadable.wagonType;
		if (!this.CanUnloadNow(out attemptStatus))
		{
			return false;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.WagonBeginUnloadAnim), this.vacuumStartDelay);
		return true;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000A7F4 File Offset: 0x000089F4
	private void WagonBeginUnloadAnim()
	{
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		if (activeUnloadable == null)
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
			return;
		}
		global::TrainWagonLootData.LootOption lootOption;
		if (!activeUnloadable.TryGetLootType(out lootOption))
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
			return;
		}
		int value;
		global::TrainWagonLootData.instance.TryGetIndexFromLoot(lootOption, out value);
		this.LootTypeIndex.Value = value;
		this.tcUnloadingNow = activeUnloadable;
		this.tcUnloadingNow.BeginUnloadAnimation();
		float repeat = 4f;
		base.InvokeRepeating(new Action(this.EmptyTenPercent), 0f, repeat);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000A884 File Offset: 0x00008A84
	private void EmptyTenPercent()
	{
		if (!this.IsPowered())
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.GenericError);
			return;
		}
		if (!this.HasUnloadableLinedUp)
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.NoTrainCar);
			return;
		}
		global::TrainCarUnloadable activeUnloadable = this.GetActiveUnloadable();
		if (this.tcUnloadingNow == null || activeUnloadable != this.tcUnloadingNow)
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.NoTrainCar);
			return;
		}
		global::StorageContainer storageContainer = this.tcUnloadingNow.GetStorageContainer();
		global::TrainWagonLootData.LootOption lootOption;
		if (storageContainer.inventory == null || !global::TrainWagonLootData.instance.TryGetLootFromIndex(this.LootTypeIndex, out lootOption))
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.NoTrainCar);
			return;
		}
		bool flag = this.tcUnloadingNow.wagonType != global::TrainCarUnloadable.WagonType.Fuel;
		global::ItemContainer itemContainer = null;
		global::PercentFullStorageContainer percentFullStorageContainer = flag ? this.GetOreStorage() : this.GetFuelStorage();
		if (percentFullStorageContainer != null)
		{
			itemContainer = percentFullStorageContainer.inventory;
		}
		if (itemContainer == null)
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.GenericError);
			return;
		}
		global::ItemContainer inventory = storageContainer.inventory;
		global::ItemContainer newcontainer = itemContainer;
		int iAmount = Mathf.RoundToInt((float)lootOption.maxLootAmount / 10f);
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		int num = inventory.Take(list, lootOption.lootItem.itemid, iAmount, true);
		bool flag2 = true;
		if (num > 0)
		{
			foreach (global::Item item in list)
			{
				if (this.tcUnloadingNow.wagonType == global::TrainCarUnloadable.WagonType.Lootboxes)
				{
					item.Remove(0f);
				}
				else if (Interface.CallHook("OnCoalingTowerGather", this, item) != null)
				{
					item.Remove(0f);
				}
				else
				{
					bool flag3 = item.MoveToContainer(newcontainer, -1, true, false, null, true);
					if (flag2 && !flag3)
					{
						item.MoveToContainer(inventory, -1, true, false, null, true);
						flag2 = false;
						break;
					}
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
		float orePercent = this.tcUnloadingNow.GetOrePercent();
		if (orePercent == 0f)
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.NoError);
			return;
		}
		if (!flag2)
		{
			this.EndEmptyProcess(global::CoalingTower.ActionAttemptStatus.OutputIsFull);
			return;
		}
		if (flag)
		{
			this.tcUnloadingNow.SetVisualOreLevel(orePercent);
		}
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000AA84 File Offset: 0x00008C84
	private void EndEmptyProcess(global::CoalingTower.ActionAttemptStatus status)
	{
		base.CancelInvoke(new Action(this.EmptyTenPercent));
		base.CancelInvoke(new Action(this.WagonBeginUnloadAnim));
		if (this.tcUnloadingNow != null)
		{
			this.tcUnloadingNow.EndEmptyProcess();
			this.tcUnloadingNow = null;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (status != global::CoalingTower.ActionAttemptStatus.NoError)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("ActionFailed"), (byte)status, false);
		}
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000AB00 File Offset: 0x00008D00
	private bool TryShuntTrain(bool next, out global::CoalingTower.ActionAttemptStatus attemptStatus)
	{
		if (!this.IsPowered() || base.HasFlag(global::BaseEntity.Flags.Reserved3) || base.HasFlag(global::BaseEntity.Flags.Reserved4))
		{
			attemptStatus = global::CoalingTower.ActionAttemptStatus.GenericError;
			return false;
		}
		global::TrainCar activeTrainCar = this.GetActiveTrainCar();
		if (activeTrainCar == null)
		{
			attemptStatus = global::CoalingTower.ActionAttemptStatus.NoTrainCar;
			return false;
		}
		Vector3 unloadingPos = this.UnloadingPos;
		unloadingPos.y = 0f;
		global::TrainCar trainCar;
		if (activeTrainCar is global::TrainCarUnloadable && !this.HasUnloadableLinedUp)
		{
			Vector3 position = activeTrainCar.transform.position;
			Vector3 rhs = unloadingPos - position;
			if (Vector3.Dot(base.transform.forward, rhs) >= 0f == next)
			{
				trainCar = activeTrainCar;
				goto IL_BA;
			}
		}
		if (!activeTrainCar.TryGetTrainCar(next, base.transform.forward, out trainCar))
		{
			attemptStatus = (next ? global::CoalingTower.ActionAttemptStatus.NoNextTrainCar : global::CoalingTower.ActionAttemptStatus.NoPrevTrainCar);
			return false;
		}
		IL_BA:
		Vector3 position2 = trainCar.transform.position;
		position2.y = 0f;
		Vector3 shuntDirection = unloadingPos - position2;
		float magnitude = shuntDirection.magnitude;
		return activeTrainCar.completeTrain.TryShuntCarTo(shuntDirection, magnitude, trainCar, new Action<global::CoalingTower.ActionAttemptStatus>(this.ShuntEnded), out attemptStatus);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000AC10 File Offset: 0x00008E10
	private void ShuntEnded(global::CoalingTower.ActionAttemptStatus status)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
		if (status != global::CoalingTower.ActionAttemptStatus.NoError)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("IssueDuringShunt"));
		}
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000AC44 File Offset: 0x00008E44
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_Unload(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnCoalingTowerStart", this, msg.player) != null)
		{
			return;
		}
		global::CoalingTower.ActionAttemptStatus actionAttemptStatus;
		if (!this.TryUnloadActiveWagon(out actionAttemptStatus) && msg.player != null)
		{
			base.ClientRPC(global::RpcTarget.Player("ActionFailed", msg.player), (byte)actionAttemptStatus, true);
		}
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000AC98 File Offset: 0x00008E98
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_Next(global::BaseEntity.RPCMessage msg)
	{
		global::CoalingTower.ActionAttemptStatus actionAttemptStatus;
		if (this.TryShuntTrain(true, out actionAttemptStatus))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
			return;
		}
		if (msg.player != null)
		{
			base.ClientRPC(global::RpcTarget.Player("ActionFailed", msg.player), (byte)actionAttemptStatus, true);
		}
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000ACE8 File Offset: 0x00008EE8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_Prev(global::BaseEntity.RPCMessage msg)
	{
		global::CoalingTower.ActionAttemptStatus actionAttemptStatus;
		if (this.TryShuntTrain(false, out actionAttemptStatus))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
			return;
		}
		if (msg.player != null)
		{
			base.ClientRPC(global::RpcTarget.Player("ActionFailed", msg.player), (byte)actionAttemptStatus, true);
		}
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000AD38 File Offset: 0x00008F38
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CoalingTower.OnRpcMessage", 0))
		{
			if (rpc == 3071873383U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Next ");
				}
				using (TimeWarning.New("RPC_Next", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3071873383U, "RPC_Next", this, player, 3f, false))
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
							this.RPC_Next(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Next", true);
					}
				}
				return true;
			}
			if (rpc == 3656312045U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Prev ");
				}
				using (TimeWarning.New("RPC_Prev", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3656312045U, "RPC_Prev", this, player, 3f, false))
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
							this.RPC_Prev(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Prev", true);
					}
				}
				return true;
			}
			if (rpc == 998476828U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Unload ");
				}
				using (TimeWarning.New("RPC_Unload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(998476828U, "RPC_Unload", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Unload(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_Unload", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0400019A RID: 410
	[SerializeField]
	[Header("Coaling Tower")]
	private BoxCollider unloadingBounds;

	// Token: 0x0400019B RID: 411
	[SerializeField]
	private global::GameObjectRef oreStoragePrefab;

	// Token: 0x0400019C RID: 412
	[SerializeField]
	private global::GameObjectRef fuelStoragePrefab;

	// Token: 0x0400019D RID: 413
	[SerializeField]
	private MeshRenderer[] signalLightsExterior;

	// Token: 0x0400019E RID: 414
	[SerializeField]
	private MeshRenderer[] signalLightsInterior;

	// Token: 0x0400019F RID: 415
	[ColorUsage(false, true)]
	public Color greenLightOnColour;

	// Token: 0x040001A0 RID: 416
	[ColorUsage(false, true)]
	public Color yellowLightOnColour;

	// Token: 0x040001A1 RID: 417
	[SerializeField]
	private Animator vacuumAnimator;

	// Token: 0x040001A2 RID: 418
	[SerializeField]
	private float vacuumStartDelay = 2f;

	// Token: 0x040001A3 RID: 419
	[SerializeField]
	[FormerlySerializedAs("unloadingFXContainer")]
	private global::ParticleSystemContainer unloadingFXContainerOre;

	// Token: 0x040001A4 RID: 420
	[SerializeField]
	private ParticleSystem[] unloadingFXMain;

	// Token: 0x040001A5 RID: 421
	[SerializeField]
	private ParticleSystem[] unloadingFXDust;

	// Token: 0x040001A6 RID: 422
	[SerializeField]
	private global::ParticleSystemContainer unloadingFXContainerFuel;

	// Token: 0x040001A7 RID: 423
	[Header("Coaling Tower Text")]
	[SerializeField]
	private global::TokenisedPhrase noTraincar;

	// Token: 0x040001A8 RID: 424
	[SerializeField]
	private global::TokenisedPhrase noNextTraincar;

	// Token: 0x040001A9 RID: 425
	[SerializeField]
	private global::TokenisedPhrase noPrevTraincar;

	// Token: 0x040001AA RID: 426
	[SerializeField]
	private global::TokenisedPhrase trainIsMoving;

	// Token: 0x040001AB RID: 427
	[SerializeField]
	private global::TokenisedPhrase outputIsFull;

	// Token: 0x040001AC RID: 428
	[SerializeField]
	private global::TokenisedPhrase trainHasThrottle;

	// Token: 0x040001AD RID: 429
	[Header("Coaling Tower Audio")]
	[SerializeField]
	private GameObject buttonSoundPos;

	// Token: 0x040001AE RID: 430
	[SerializeField]
	private global::SoundDefinition buttonPressSound;

	// Token: 0x040001AF RID: 431
	[SerializeField]
	private global::SoundDefinition buttonReleaseSound;

	// Token: 0x040001B0 RID: 432
	[SerializeField]
	private global::SoundDefinition failedActionSound;

	// Token: 0x040001B1 RID: 433
	[SerializeField]
	private global::SoundDefinition failedShuntAlarmSound;

	// Token: 0x040001B2 RID: 434
	[SerializeField]
	private global::SoundDefinition armMovementLower;

	// Token: 0x040001B3 RID: 435
	[SerializeField]
	private global::SoundDefinition armMovementRaise;

	// Token: 0x040001B4 RID: 436
	[SerializeField]
	private global::SoundDefinition suctionAirStart;

	// Token: 0x040001B5 RID: 437
	[SerializeField]
	private global::SoundDefinition suctionAirStop;

	// Token: 0x040001B6 RID: 438
	[SerializeField]
	private global::SoundDefinition suctionAirLoop;

	// Token: 0x040001B7 RID: 439
	[SerializeField]
	private global::SoundDefinition suctionOreStart;

	// Token: 0x040001B8 RID: 440
	[SerializeField]
	private global::SoundDefinition suctionOreLoop;

	// Token: 0x040001B9 RID: 441
	[SerializeField]
	private global::SoundDefinition suctionOreStop;

	// Token: 0x040001BA RID: 442
	[SerializeField]
	private global::SoundDefinition suctionOreInteriorLoop;

	// Token: 0x040001BB RID: 443
	[SerializeField]
	private global::SoundDefinition oreBinLoop;

	// Token: 0x040001BC RID: 444
	[SerializeField]
	private global::SoundDefinition suctionFluidStart;

	// Token: 0x040001BD RID: 445
	[SerializeField]
	private global::SoundDefinition suctionFluidLoop;

	// Token: 0x040001BE RID: 446
	[SerializeField]
	private global::SoundDefinition suctionFluidStop;

	// Token: 0x040001BF RID: 447
	[SerializeField]
	private global::SoundDefinition suctionFluidInteriorLoop;

	// Token: 0x040001C0 RID: 448
	[SerializeField]
	private global::SoundDefinition fluidTankLoop;

	// Token: 0x040001C1 RID: 449
	[SerializeField]
	private GameObject interiorPipeSoundLocation;

	// Token: 0x040001C2 RID: 450
	[SerializeField]
	private GameObject armMovementSoundLocation;

	// Token: 0x040001C3 RID: 451
	[SerializeField]
	private GameObject armSuctionSoundLocation;

	// Token: 0x040001C4 RID: 452
	[SerializeField]
	private GameObject oreBinSoundLocation;

	// Token: 0x040001C5 RID: 453
	[SerializeField]
	private GameObject fluidTankSoundLocation;

	// Token: 0x040001C6 RID: 454
	private global::NetworkedProperty<int> LootTypeIndex;

	// Token: 0x040001C7 RID: 455
	private global::EntityRef<global::TrainCar> activeTrainCarRef;

	// Token: 0x040001C8 RID: 456
	private global::EntityRef<global::TrainCarUnloadable> activeUnloadableRef;

	// Token: 0x040001C9 RID: 457
	private const global::BaseEntity.Flags LinedUpFlag = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040001CA RID: 458
	private const global::BaseEntity.Flags HasUnloadableFlag = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040001CB RID: 459
	private const global::BaseEntity.Flags UnloadingInProgressFlag = global::BaseEntity.Flags.Busy;

	// Token: 0x040001CC RID: 460
	private const global::BaseEntity.Flags MoveToNextInProgressFlag = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040001CD RID: 461
	private const global::BaseEntity.Flags MoveToPrevInProgressFlag = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040001CE RID: 462
	private global::EntityRef<global::OreHopper> oreStorageInstance;

	// Token: 0x040001CF RID: 463
	private global::EntityRef<global::PercentFullStorageContainer> fuelStorageInstance;

	// Token: 0x040001D0 RID: 464
	public const float TIME_TO_EMPTY = 40f;

	// Token: 0x040001D2 RID: 466
	private static List<global::CoalingTower> unloadersInWorld = new List<global::CoalingTower>();

	// Token: 0x040001D3 RID: 467
	private global::Sound armMovementLoopSound;

	// Token: 0x040001D4 RID: 468
	private global::Sound suctionAirLoopSound;

	// Token: 0x040001D5 RID: 469
	private global::Sound suctionMaterialLoopSound;

	// Token: 0x040001D6 RID: 470
	private global::Sound interiorPipeLoopSound;

	// Token: 0x040001D7 RID: 471
	private global::Sound unloadDestinationSound;

	// Token: 0x040001D8 RID: 472
	private global::TrainCarUnloadable tcUnloadingNow;

	// Token: 0x0200005E RID: 94
	public enum ActionAttemptStatus
	{
		// Token: 0x040001DA RID: 474
		NoError,
		// Token: 0x040001DB RID: 475
		GenericError,
		// Token: 0x040001DC RID: 476
		NoTrainCar,
		// Token: 0x040001DD RID: 477
		NoNextTrainCar,
		// Token: 0x040001DE RID: 478
		NoPrevTrainCar,
		// Token: 0x040001DF RID: 479
		TrainIsMoving,
		// Token: 0x040001E0 RID: 480
		OutputIsFull,
		// Token: 0x040001E1 RID: 481
		AlreadyShunting,
		// Token: 0x040001E2 RID: 482
		TrainHasThrottle
	}
}
