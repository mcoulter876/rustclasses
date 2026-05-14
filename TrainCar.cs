using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x020002E2 RID: 738
public class TrainCar : global::BaseVehicle, global::ITrainCollidable, IPrefabPreProcess, global::TriggerHurtNotChild.IHurtTriggerUser, global::TrainTrackSpline.ITrainTrackUser
{
	// Token: 0x06002F9D RID: 12189 RVA: 0x001304D4 File Offset: 0x0012E6D4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TrainCar.OnRpcMessage", 0))
		{
			if (rpc == 924237371U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenItemStorage ");
				}
				using (TimeWarning.New("RPC_OpenItemStorage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(924237371U, "RPC_OpenItemStorage", this, player, 3f, false))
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
							this.RPC_OpenItemStorage(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenItemStorage", true);
					}
				}
				return true;
			}
			if (rpc == 3930273067U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_WantsUncouple ");
				}
				using (TimeWarning.New("RPC_WantsUncouple", 0))
				{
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
							this.RPC_WantsUncouple(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_WantsUncouple", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x06002F9E RID: 12190 RVA: 0x001307A0 File Offset: 0x0012E9A0
	public global::TriggerTrainCollisions FrontCollisionTrigger
	{
		get
		{
			return this.frontCollisionTrigger;
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x06002F9F RID: 12191 RVA: 0x001307A8 File Offset: 0x0012E9A8
	public global::TriggerTrainCollisions RearCollisionTrigger
	{
		get
		{
			return this.rearCollisionTrigger;
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x001307B0 File Offset: 0x0012E9B0
	public virtual global::TrainCar.TrainCarType CarType
	{
		get
		{
			return global::TrainCar.TrainCarType.Wagon;
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x001307B4 File Offset: 0x0012E9B4
	public bool LinedUpToUnload
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved4);
		}
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06002FA2 RID: 12194 RVA: 0x001307C4 File Offset: 0x0012E9C4
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x001307C8 File Offset: 0x0012E9C8
	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(process, rootObj, name, serverside, clientside, bundling);
		if (this.frontBogiePivot == null || this.rearBogiePivot == null)
		{
			return;
		}
		this.frontBogieLocalOffset = base.transform.InverseTransformPoint(this.frontBogiePivot.position);
		float num;
		if (this.frontCoupling != null)
		{
			num = base.transform.InverseTransformPoint(this.frontCoupling.position).z;
		}
		else
		{
			num = this.bounds.extents.z + this.bounds.center.z;
		}
		float num2;
		if (this.rearCoupling != null)
		{
			num2 = base.transform.InverseTransformPoint(this.rearCoupling.position).z;
		}
		else
		{
			num2 = -this.bounds.extents.z + this.bounds.center.z;
		}
		this.DistFrontWheelToFrontCoupling = num - this.frontBogieLocalOffset.z;
		this.DistFrontWheelToBackCoupling = -num2 + this.frontBogieLocalOffset.z;
		this.rearBogieLocalOffset = base.transform.InverseTransformPoint(this.rearBogiePivot.position);
	}

	// Token: 0x06002FA4 RID: 12196 RVA: 0x00130900 File Offset: 0x0012EB00
	public override void InitShared()
	{
		base.InitShared();
		this.coupling = new global::TrainCouplingController(this);
	}

	// Token: 0x06002FA5 RID: 12197 RVA: 0x00130914 File Offset: 0x0012EB14
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseTrain != null && base.isServer)
		{
			this.frontBogieYRot = info.msg.baseTrain.frontBogieYRot;
			this.rearBogieYRot = info.msg.baseTrain.rearBogieYRot;
			this.itemStorageInstance.uid = info.msg.baseTrain.itemStorageID;
		}
	}

	// Token: 0x06002FA6 RID: 12198 RVA: 0x00130984 File Offset: 0x0012EB84
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old == next)
		{
			return;
		}
		if (base.isServer)
		{
			this.ServerFlagsChanged(old, next);
		}
	}

	// Token: 0x06002FA7 RID: 12199 RVA: 0x001309A4 File Offset: 0x0012EBA4
	public bool CustomCollision(global::TrainCar train, global::TriggerTrainCollisions trainTrigger)
	{
		return false;
	}

	// Token: 0x06002FA8 RID: 12200 RVA: 0x001309A8 File Offset: 0x0012EBA8
	public override float InheritedVelocityScale()
	{
		return 0.5f;
	}

	// Token: 0x06002FA9 RID: 12201 RVA: 0x001309B0 File Offset: 0x0012EBB0
	public virtual void SetTrackSelection(global::TrainTrackSpline.TrackSelection trackSelection)
	{
		if (this.localTrackSelection == trackSelection)
		{
			return;
		}
		this.localTrackSelection = trackSelection;
		if (base.isServer)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("SetTrackSelection"), (sbyte)this.localTrackSelection);
		}
	}

	// Token: 0x06002FAA RID: 12202 RVA: 0x001309E4 File Offset: 0x0012EBE4
	public bool PlayerIsOnPlatform(global::BasePlayer player)
	{
		return player.GetParentEntity() == this;
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06002FAB RID: 12203 RVA: 0x001309F4 File Offset: 0x0012EBF4
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x06002FAC RID: 12204 RVA: 0x00130A04 File Offset: 0x0012EC04
	// (set) Token: 0x06002FAD RID: 12205 RVA: 0x00130A0C File Offset: 0x0012EC0C
	public float FrontWheelSplineDist { get; set; }

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x06002FAE RID: 12206 RVA: 0x00130A18 File Offset: 0x0012EC18
	public bool FrontAtEndOfLine
	{
		get
		{
			return this.frontAtEndOfLine;
		}
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x06002FAF RID: 12207 RVA: 0x00130A20 File Offset: 0x0012EC20
	public bool RearAtEndOfLine
	{
		get
		{
			return this.rearAtEndOfLine;
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x00130A28 File Offset: 0x0012EC28
	public virtual bool networkUpdateOnCompleteTrainChange
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x00130A2C File Offset: 0x0012EC2C
	// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x00130A34 File Offset: 0x0012EC34
	public global::TrainTrackSpline FrontTrackSection
	{
		get
		{
			return this._frontTrackSection;
		}
		set
		{
			if (this._frontTrackSection != value)
			{
				if (this._frontTrackSection != null)
				{
					this._frontTrackSection.DeregisterTrackUser(this);
				}
				this._frontTrackSection = value;
				if (this._frontTrackSection != null)
				{
					this._frontTrackSection.RegisterTrackUser(this);
				}
			}
		}
	}

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x00130A8C File Offset: 0x0012EC8C
	// (set) Token: 0x06002FB4 RID: 12212 RVA: 0x00130A94 File Offset: 0x0012EC94
	public global::TrainTrackSpline RearTrackSection { get; set; }

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x00130AA0 File Offset: 0x0012ECA0
	public bool IsAtAStation
	{
		get
		{
			return this.FrontTrackSection != null && this.FrontTrackSection.isStation;
		}
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06002FB6 RID: 12214 RVA: 0x00130AC0 File Offset: 0x0012ECC0
	public bool IsOnAboveGroundSpawnRail
	{
		get
		{
			return this.FrontTrackSection != null && this.FrontTrackSection.aboveGroundSpawn;
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x00130AE0 File Offset: 0x0012ECE0
	public bool RecentlySpawned
	{
		get
		{
			return UnityEngine.Time.time < this.initialSpawnTime + 2f;
		}
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x00130AF8 File Offset: 0x0012ECF8
	public override void ServerInit()
	{
		base.ServerInit();
		this.spawnOrigin = base.transform.position;
		this.distFrontToBackWheel = Vector3.Distance(this.GetFrontWheelPos(), this.GetRearWheelPos());
		this.rigidBody.centerOfMass = this.centreOfMassTransform.localPosition;
		this.UpdateCompleteTrain();
		this.lastDecayTick = UnityEngine.Time.time;
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.15f, 0.02f);
		base.InvokeRandomized(new Action(this.DecayTick), UnityEngine.Random.Range(20f, 40f), this.decayTickSpacing, this.decayTickSpacing * 0.1f);
	}

	// Token: 0x06002FB9 RID: 12217 RVA: 0x00130BB0 File Offset: 0x0012EDB0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.health <= 0f)
		{
			this.ActualDeath();
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x06002FBA RID: 12218 RVA: 0x00130BE8 File Offset: 0x0012EDE8
	public override void Spawn()
	{
		base.Spawn();
		this.initialSpawnTime = UnityEngine.Time.time;
		global::TrainTrackSpline trainTrackSpline;
		float frontWheelSplineDist;
		if (global::TrainTrackSpline.TryFindTrackNear(this.GetFrontWheelPos(), 15f, out trainTrackSpline, out frontWheelSplineDist))
		{
			this.FrontWheelSplineDist = frontWheelSplineDist;
			Vector3 targetFrontWheelTangent;
			Vector3 positionAndTangent = trainTrackSpline.GetPositionAndTangent(this.FrontWheelSplineDist, base.transform.forward, out targetFrontWheelTangent);
			this.SetTheRestFromFrontWheelData(ref trainTrackSpline, positionAndTangent, targetFrontWheelTangent, this.localTrackSelection, null, true);
			this.FrontTrackSection = trainTrackSpline;
			if (!Rust.Application.isLoadingSave && !this.SpaceIsClear())
			{
				base.Invoke(new Action(base.KillMessage), 0f);
				return;
			}
		}
		else if (global::TrainCar.killofftracktrains)
		{
			base.Invoke(new Action(base.KillMessage), 0f);
		}
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x00130C9C File Offset: 0x0012EE9C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseTrain = Facepunch.Pool.Get<BaseTrain>();
		info.msg.baseTrain.time = this.GetNetworkTime();
		info.msg.baseTrain.frontBogieYRot = this.frontBogieYRot;
		info.msg.baseTrain.rearBogieYRot = this.rearBogieYRot;
		info.msg.baseTrain.itemStorageID = this.itemStorageInstance.uid;
		NetworkableId networkableId;
		if (this.coupling.frontCoupling.TryGetCoupledToID(out networkableId))
		{
			info.msg.baseTrain.frontCouplingID = networkableId;
			info.msg.baseTrain.frontCouplingToFront = this.coupling.frontCoupling.CoupledTo.isFrontCoupling;
		}
		if (this.coupling.rearCoupling.TryGetCoupledToID(out networkableId))
		{
			info.msg.baseTrain.rearCouplingID = networkableId;
			info.msg.baseTrain.rearCouplingToFront = this.coupling.rearCoupling.CoupledTo.isFrontCoupling;
		}
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x00130DB4 File Offset: 0x0012EFB4
	public virtual void ServerFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		if (this.isSpawned && (next.HasFlag(global::BaseEntity.Flags.Reserved2) != old.HasFlag(global::BaseEntity.Flags.Reserved2) || next.HasFlag(global::BaseEntity.Flags.Reserved3) != old.HasFlag(global::BaseEntity.Flags.Reserved3)))
		{
			this.UpdateCompleteTrain();
		}
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x00130E28 File Offset: 0x0012F028
	public void UpdateCompleteTrain()
	{
		List<global::TrainCar> allTrainCars = Facepunch.Pool.Get<List<global::TrainCar>>();
		this.coupling.GetAll(ref allTrainCars);
		this.SetNewCompleteTrain(new global::CompleteTrain(allTrainCars));
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x00130E54 File Offset: 0x0012F054
	public void SetNewCompleteTrain(global::CompleteTrain ct)
	{
		if (this.completeTrain == ct)
		{
			return;
		}
		this.RemoveFromCompleteTrain();
		this.completeTrain = ct;
		this.coupledBackwards = ct.GetIsCoupledBackwards(this);
		if (this.networkUpdateOnCompleteTrainChange)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002FBF RID: 12223 RVA: 0x00130E8C File Offset: 0x0012F08C
	public override void Hurt(global::HitInfo info)
	{
		if (this.RecentlySpawned)
		{
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x00130EA0 File Offset: 0x0012F0A0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_OpenItemStorage(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		global::StorageContainer itemContainer = this.GetItemContainer();
		if (itemContainer != null)
		{
			itemContainer.PlayerOpenLoot(player, "", true);
		}
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x00130EDC File Offset: 0x0012F0DC
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (!base.isServer)
		{
			return;
		}
		if (this.itemStoragePrefab != null && this.itemStoragePrefab.isValid)
		{
			global::BaseEntity entity = this.itemStoragePrefab.GetEntity();
			if (entity != null && child.prefabID == entity.prefabID)
			{
				this.itemStorageInstance.Set((global::StorageContainer)child);
			}
		}
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x00130F44 File Offset: 0x0012F144
	public global::StorageContainer GetItemContainer()
	{
		global::BaseEntity baseEntity = this.itemStorageInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x00130F7C File Offset: 0x0012F17C
	public override void OnDied(global::HitInfo info)
	{
		float num = (info == null) ? 0f : info.damageTypes.Get(Rust.DamageType.AntiVehicle);
		float num2 = (info == null) ? 0f : info.damageTypes.Get(Rust.DamageType.Explosion);
		float num3 = (info == null) ? 0f : info.damageTypes.Total();
		if ((num + num2) / num3 > 0.5f || ConVar.vehicle.cinematictrains || this.corpseSeconds == 0f)
		{
			if (base.HasDriver())
			{
				base.GetDriver().Hurt(float.MaxValue);
			}
			base.OnDied(info);
		}
		else
		{
			base.Invoke(new Action(this.ActualDeath), this.corpseSeconds);
		}
		if (base.IsDestroyed && this.fxDestroyed.isValid)
		{
			global::Effect.server.Run(this.fxDestroyed.resourcePath, this.GetExplosionPos(), Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x0013105C File Offset: 0x0012F25C
	public virtual Vector3 GetExplosionPos()
	{
		return this.GetCentreOfTrainPos();
	}

	// Token: 0x06002FC5 RID: 12229 RVA: 0x00131064 File Offset: 0x0012F264
	public void ActualDeath()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x00131070 File Offset: 0x0012F270
	public override void DoRepair(global::BasePlayer player)
	{
		base.DoRepair(player);
		if (this.IsDead() && this.Health() > 0f)
		{
			base.CancelInvoke(new Action(this.ActualDeath));
			this.lifestate = global::BaseCombatEntity.LifeState.Alive;
		}
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x001310A8 File Offset: 0x0012F2A8
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		return Mathf.Abs(this.GetTrackSpeed()) * 1f;
	}

	// Token: 0x06002FC8 RID: 12232 RVA: 0x001310BC File Offset: 0x0012F2BC
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
	}

	// Token: 0x06002FC9 RID: 12233 RVA: 0x001310C0 File Offset: 0x0012F2C0
	public override void DoServerDestroy()
	{
		if (this.FrontTrackSection != null)
		{
			this.FrontTrackSection.DeregisterTrackUser(this);
		}
		this.coupling.Uncouple(true);
		this.coupling.Uncouple(false);
		this.RemoveFromCompleteTrain();
		if (ConVar.vehicle.vehiclesdroploot)
		{
			global::StorageContainer storageContainer = this.itemStorageInstance.Get(base.isServer);
			if (storageContainer != null && storageContainer.IsValid())
			{
				storageContainer.DropItems(null);
			}
		}
		base.DoServerDestroy();
	}

	// Token: 0x06002FCA RID: 12234 RVA: 0x0013113C File Offset: 0x0012F33C
	public void RemoveFromCompleteTrain()
	{
		if (this.completeTrain == null)
		{
			return;
		}
		if (this.completeTrain.ContainsOnly(this))
		{
			this.completeTrain.Dispose();
			this.completeTrain = null;
			return;
		}
		this.completeTrain.RemoveTrainCar(this);
	}

	// Token: 0x06002FCB RID: 12235 RVA: 0x00131174 File Offset: 0x0012F374
	public override bool MountEligable(global::BasePlayer player)
	{
		return !this.IsDead() && base.MountEligable(player);
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x00131188 File Offset: 0x0012F388
	public override float AntiHackVelocity()
	{
		return global::TrainCar.TRAINCAR_MAX_SPEED;
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x00131190 File Offset: 0x0012F390
	public float GetTrackSpeed()
	{
		if (this.completeTrain == null)
		{
			return 0f;
		}
		return this.completeTrain.GetTrackSpeedFor(this);
	}

	// Token: 0x06002FCE RID: 12238 RVA: 0x001311AC File Offset: 0x0012F3AC
	public bool IsCoupledBackwards()
	{
		return this.completeTrain != null && this.coupledBackwards;
	}

	// Token: 0x06002FCF RID: 12239 RVA: 0x001311C0 File Offset: 0x0012F3C0
	public float GetPrevTrackSpeed()
	{
		if (this.completeTrain == null)
		{
			return 0f;
		}
		return this.completeTrain.GetPrevTrackSpeedFor(this);
	}

	// Token: 0x06002FD0 RID: 12240 RVA: 0x001311DC File Offset: 0x0012F3DC
	public override Vector3 GetLocalVelocityServer()
	{
		return base.transform.forward * this.GetTrackSpeed();
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x001311F4 File Offset: 0x0012F3F4
	public bool AnyPlayersOnTrainCar()
	{
		if (this.AnyMounted())
		{
			return true;
		}
		if (this.platformParentTrigger != null && this.platformParentTrigger.HasAnyEntityContents)
		{
			using (HashSet<global::BaseEntity>.Enumerator enumerator = this.platformParentTrigger.entityContents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ToPlayer() != null)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06002FD2 RID: 12242 RVA: 0x00131280 File Offset: 0x0012F480
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("TrainCar.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.completeTrain != null)
			{
				this.completeTrain.UpdateTick(UnityEngine.Time.fixedDeltaTime);
				float trackSpeed = this.GetTrackSpeed();
				this.hurtTriggerFront.gameObject.SetActive(!this.coupling.IsFrontCoupled && trackSpeed > this.hurtTriggerMinSpeed);
				this.hurtTriggerRear.gameObject.SetActive(!this.coupling.IsRearCoupled && trackSpeed < -this.hurtTriggerMinSpeed);
				GameObject[] array = this.hurtOrRepelTriggersInternal;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(Mathf.Abs(trackSpeed) > this.hurtTriggerMinSpeed);
				}
			}
		}
	}

	// Token: 0x06002FD3 RID: 12243 RVA: 0x00131360 File Offset: 0x0012F560
	public override void PostVehicleFixedUpdate()
	{
		base.PostVehicleFixedUpdate();
		if (this.completeTrain == null)
		{
			return;
		}
		this.completeTrain.ResetUpdateTick();
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x0013137C File Offset: 0x0012F57C
	public Vector3 GetCentreOfTrainPos()
	{
		return base.transform.position + base.transform.rotation * this.bounds.center;
	}

	// Token: 0x06002FD5 RID: 12245 RVA: 0x001313AC File Offset: 0x0012F5AC
	public Vector3 GetFrontOfTrainPos()
	{
		return base.transform.position + base.transform.rotation * (this.bounds.center + Vector3.forward * this.bounds.extents.z);
	}

	// Token: 0x06002FD6 RID: 12246 RVA: 0x00131404 File Offset: 0x0012F604
	public Vector3 GetRearOfTrainPos()
	{
		return base.transform.position + base.transform.rotation * (this.bounds.center - Vector3.forward * this.bounds.extents.z);
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x0013145C File Offset: 0x0012F65C
	public void FrontTrainCarTick(global::TrainTrackSpline.TrackSelection trackSelection, float dt)
	{
		float distToMove = this.GetTrackSpeed() * dt;
		global::TrainTrackSpline preferredAltTrack = (this.RearTrackSection != this.FrontTrackSection) ? this.RearTrackSection : null;
		this.MoveFrontWheelsAlongTrackSpline(this.FrontTrackSection, this.FrontWheelSplineDist, distToMove, preferredAltTrack, trackSelection);
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x001314A4 File Offset: 0x0012F6A4
	public void OtherTrainCarTick(global::TrainTrackSpline theirTrackSpline, float prevSplineDist, float distanceOffset)
	{
		this.MoveFrontWheelsAlongTrackSpline(theirTrackSpline, prevSplineDist, distanceOffset, this.FrontTrackSection, global::TrainTrackSpline.TrackSelection.Default);
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x001314B8 File Offset: 0x0012F6B8
	public bool TryGetNextTrainCar(Vector3 forwardDir, out global::TrainCar result)
	{
		return this.TryGetTrainCar(true, forwardDir, out result);
	}

	// Token: 0x06002FDA RID: 12250 RVA: 0x001314C4 File Offset: 0x0012F6C4
	public bool TryGetPrevTrainCar(Vector3 forwardDir, out global::TrainCar result)
	{
		return this.TryGetTrainCar(false, forwardDir, out result);
	}

	// Token: 0x06002FDB RID: 12251 RVA: 0x001314D0 File Offset: 0x0012F6D0
	public bool TryGetTrainCar(bool next, Vector3 forwardDir, out global::TrainCar result)
	{
		result = null;
		return this.completeTrain != null && this.completeTrain.TryGetAdjacentTrainCar(this, next, forwardDir, out result);
	}

	// Token: 0x06002FDC RID: 12252 RVA: 0x001314F0 File Offset: 0x0012F6F0
	public void MoveFrontWheelsAlongTrackSpline(global::TrainTrackSpline trackSpline, float prevSplineDist, float distToMove, global::TrainTrackSpline preferredAltTrack, global::TrainTrackSpline.TrackSelection trackSelection)
	{
		global::TrainTrackSpline.TrackRequest tReq = new global::TrainTrackSpline.TrackRequest(trackSelection, preferredAltTrack, null);
		global::TrainTrackSpline.MoveResult moveResult = trackSpline.MoveAlongSpline(prevSplineDist, base.transform.forward, distToMove, tReq, null);
		global::TrainTrackSpline spline = moveResult.spline;
		this.FrontWheelSplineDist = moveResult.distAlongSpline;
		this.frontAtEndOfLine = moveResult.atEndOfLine;
		Vector3 targetFrontWheelTangent;
		Vector3 positionAndTangent = spline.GetPositionAndTangent(this.FrontWheelSplineDist, base.transform.forward, out targetFrontWheelTangent);
		this.SetTheRestFromFrontWheelData(ref spline, positionAndTangent, targetFrontWheelTangent, trackSelection, trackSpline, false);
		this.FrontTrackSection = spline;
	}

	// Token: 0x06002FDD RID: 12253 RVA: 0x00131570 File Offset: 0x0012F770
	public Vector3 GetFrontWheelPos()
	{
		return base.transform.position + base.transform.rotation * this.frontBogieLocalOffset;
	}

	// Token: 0x06002FDE RID: 12254 RVA: 0x00131598 File Offset: 0x0012F798
	public Vector3 GetRearWheelPos()
	{
		return base.transform.position + base.transform.rotation * this.rearBogieLocalOffset;
	}

	// Token: 0x06002FDF RID: 12255 RVA: 0x001315C0 File Offset: 0x0012F7C0
	public void SetTheRestFromFrontWheelData(ref global::TrainTrackSpline frontTS, Vector3 targetFrontWheelPos, Vector3 targetFrontWheelTangent, global::TrainTrackSpline.TrackSelection trackSelection, global::TrainTrackSpline additionalAlt, bool instantMove)
	{
		global::TrainTrackSpline.TrackRequest tReq = new global::TrainTrackSpline.TrackRequest(trackSelection, this.RearTrackSection, additionalAlt);
		global::TrainTrackSpline.MoveResult moveResult = frontTS.MoveAlongSpline(this.FrontWheelSplineDist, base.transform.forward, -this.distFrontToBackWheel, tReq, null);
		global::TrainTrackSpline spline = moveResult.spline;
		float distAlongSpline = moveResult.distAlongSpline;
		this.rearAtEndOfLine = moveResult.atEndOfLine;
		Vector3 to;
		Vector3 positionAndTangent = spline.GetPositionAndTangent(distAlongSpline, base.transform.forward, out to);
		if (this.rearAtEndOfLine)
		{
			global::TrainTrackSpline.TrackRequest tReq2 = new global::TrainTrackSpline.TrackRequest(trackSelection, spline, additionalAlt);
			moveResult = spline.MoveAlongSpline(distAlongSpline, base.transform.forward, this.distFrontToBackWheel, tReq2, null);
			frontTS = moveResult.spline;
			this.FrontWheelSplineDist = moveResult.distAlongSpline;
			this.frontAtEndOfLine = moveResult.atEndOfLine;
			targetFrontWheelPos = frontTS.GetPositionAndTangent(this.FrontWheelSplineDist, base.transform.forward, out targetFrontWheelTangent);
		}
		this.RearTrackSection = spline;
		Vector3 normalized = (targetFrontWheelPos - positionAndTangent).normalized;
		Vector3 vector = targetFrontWheelPos - Quaternion.LookRotation(normalized) * this.frontBogieLocalOffset;
		if (instantMove)
		{
			base.transform.position = vector;
			if (normalized.magnitude == 0f)
			{
				base.transform.rotation = Quaternion.identity;
			}
			else
			{
				base.transform.rotation = Quaternion.LookRotation(normalized);
			}
		}
		else
		{
			base.transform.position = vector;
			if (normalized.magnitude == 0f)
			{
				base.transform.rotation = Quaternion.identity;
			}
			else
			{
				base.transform.rotation = Quaternion.LookRotation(normalized);
			}
		}
		this.frontBogieYRot = Vector3.SignedAngle(base.transform.forward, targetFrontWheelTangent, base.transform.up);
		this.rearBogieYRot = Vector3.SignedAngle(base.transform.forward, to, base.transform.up);
		if (UnityEngine.Application.isEditor)
		{
			Debug.DrawLine(targetFrontWheelPos, positionAndTangent, Color.magenta, 0.2f);
			Debug.DrawLine(this.rigidBody.position, vector, Color.yellow, 0.2f);
			Debug.DrawRay(vector, Vector3.up, Color.yellow, 0.2f);
		}
	}

	// Token: 0x06002FE0 RID: 12256 RVA: 0x001317E4 File Offset: 0x0012F9E4
	public float GetForces()
	{
		float num = 0f;
		float num2 = base.transform.localEulerAngles.x;
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		return num + num2 / 90f * -UnityEngine.Physics.gravity.y * this.RealisticMass * 0.33f + this.GetThrottleForce();
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x00131840 File Offset: 0x0012FA40
	protected virtual float GetThrottleForce()
	{
		return 0f;
	}

	// Token: 0x06002FE2 RID: 12258 RVA: 0x00131848 File Offset: 0x0012FA48
	public virtual bool HasThrottleInput()
	{
		return false;
	}

	// Token: 0x06002FE3 RID: 12259 RVA: 0x0013184C File Offset: 0x0012FA4C
	public float ApplyCollisionDamage(float forceMagnitude)
	{
		float num;
		if (forceMagnitude > this.derailCollisionForce)
		{
			num = float.MaxValue;
		}
		else
		{
			num = Mathf.Pow(forceMagnitude, 1.3f) / this.collisionDamageDivide;
		}
		base.Hurt(num, Rust.DamageType.Collision, this, false);
		return num;
	}

	// Token: 0x06002FE4 RID: 12260 RVA: 0x0013188C File Offset: 0x0012FA8C
	public bool SpaceIsClear()
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapOBB(this.WorldSpaceBounds(), list, 32768, QueryTriggerInteraction.Ignore);
		foreach (Collider collider in list)
		{
			if (!this.ColliderIsPartOfTrain(collider))
			{
				Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
				return false;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return true;
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x0013190C File Offset: 0x0012FB0C
	public bool ColliderIsPartOfTrain(Collider collider)
	{
		global::BaseEntity baseEntity = collider.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return false;
		}
		if (baseEntity == this)
		{
			return true;
		}
		global::BaseEntity baseEntity2 = baseEntity.parentEntity.Get(base.isServer);
		return baseEntity2.IsValid() && baseEntity2 == this;
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x0013195C File Offset: 0x0012FB5C
	public void UpdateClients()
	{
		if (base.IsMoving())
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("BaseTrainUpdate"), this.GetNetworkTime(), this.frontBogieYRot, this.rearBogieYRot);
		}
	}

	// Token: 0x06002FE7 RID: 12263 RVA: 0x00131988 File Offset: 0x0012FB88
	public void DecayTick()
	{
		if (this.completeTrain == null)
		{
			return;
		}
		bool flag = base.HasDriver() || this.completeTrain.AnyPlayersOnTrain();
		if (flag)
		{
			this.decayingFor = 0f;
		}
		float num = this.GetDecayMinutes(flag) * 60f;
		float time = UnityEngine.Time.time;
		float num2 = time - this.lastDecayTick;
		this.lastDecayTick = time;
		if (num != float.PositiveInfinity)
		{
			this.decayingFor += num2;
			if (this.decayingFor >= num && this.CanDieFromDecayNow())
			{
				this.ActualDeath();
			}
		}
	}

	// Token: 0x06002FE8 RID: 12264 RVA: 0x00131A1C File Offset: 0x0012FC1C
	public virtual float GetDecayMinutes(bool hasPassengers)
	{
		bool flag = this.IsAtAStation && Vector3.Distance(this.spawnOrigin, base.transform.position) < 50f;
		if (hasPassengers || this.AnyPlayersNearby(30f) || flag || this.IsOnAboveGroundSpawnRail)
		{
			return float.PositiveInfinity;
		}
		return global::TrainCar.decayminutes * this.decayTimeMultiplier;
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x00131A84 File Offset: 0x0012FC84
	public virtual bool CanDieFromDecayNow()
	{
		return this.CarType == global::TrainCar.TrainCarType.Engine || !this.completeTrain.IncludesAnEngine();
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x00131AA0 File Offset: 0x0012FCA0
	public bool AnyPlayersNearby(float maxDist)
	{
		return global::BaseNetworkable.HasCloseConnections(base.transform.position, maxDist);
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x00131AB4 File Offset: 0x0012FCB4
	[global::BaseEntity.RPC_Server]
	public void RPC_WantsUncouple(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (Vector3.SqrMagnitude(base.transform.position - player.transform.position) > 200f)
		{
			return;
		}
		if (Interface.CallHook("OnTrainCarUncouple", this, msg.player) != null)
		{
			return;
		}
		bool front = msg.read.Bit();
		this.coupling.Uncouple(front);
	}

	// Token: 0x04001B05 RID: 6917
	[SerializeField]
	[Header("Train Car")]
	public float corpseSeconds = 60f;

	// Token: 0x04001B06 RID: 6918
	[SerializeField]
	public global::TriggerTrainCollisions frontCollisionTrigger;

	// Token: 0x04001B07 RID: 6919
	[SerializeField]
	public global::TriggerTrainCollisions rearCollisionTrigger;

	// Token: 0x04001B08 RID: 6920
	[SerializeField]
	public float collisionDamageDivide = 100000f;

	// Token: 0x04001B09 RID: 6921
	[SerializeField]
	public float derailCollisionForce = 130000f;

	// Token: 0x04001B0A RID: 6922
	[SerializeField]
	public global::TriggerHurtNotChild hurtTriggerFront;

	// Token: 0x04001B0B RID: 6923
	[SerializeField]
	public global::TriggerHurtNotChild hurtTriggerRear;

	// Token: 0x04001B0C RID: 6924
	[SerializeField]
	private GameObject[] hurtOrRepelTriggersInternal;

	// Token: 0x04001B0D RID: 6925
	[SerializeField]
	public float hurtTriggerMinSpeed = 1f;

	// Token: 0x04001B0E RID: 6926
	[SerializeField]
	public Transform centreOfMassTransform;

	// Token: 0x04001B0F RID: 6927
	[SerializeField]
	public Transform frontBogiePivot;

	// Token: 0x04001B10 RID: 6928
	[SerializeField]
	public bool frontBogieCanRotate = true;

	// Token: 0x04001B11 RID: 6929
	[SerializeField]
	public Transform rearBogiePivot;

	// Token: 0x04001B12 RID: 6930
	[SerializeField]
	public bool rearBogieCanRotate = true;

	// Token: 0x04001B13 RID: 6931
	[SerializeField]
	private Transform[] wheelVisuals;

	// Token: 0x04001B14 RID: 6932
	[SerializeField]
	public float wheelRadius = 0.615f;

	// Token: 0x04001B15 RID: 6933
	[FormerlySerializedAs("fxFinalExplosion")]
	[SerializeField]
	public global::GameObjectRef fxDestroyed;

	// Token: 0x04001B16 RID: 6934
	[SerializeField]
	public global::TriggerParent platformParentTrigger;

	// Token: 0x04001B17 RID: 6935
	public global::GameObjectRef collisionEffect;

	// Token: 0x04001B18 RID: 6936
	public Transform frontCoupling;

	// Token: 0x04001B19 RID: 6937
	public Transform frontCouplingPivot;

	// Token: 0x04001B1A RID: 6938
	public Transform rearCoupling;

	// Token: 0x04001B1B RID: 6939
	public Transform rearCouplingPivot;

	// Token: 0x04001B1C RID: 6940
	[SerializeField]
	public global::SoundDefinition coupleSound;

	// Token: 0x04001B1D RID: 6941
	[SerializeField]
	private global::SoundDefinition uncoupleSound;

	// Token: 0x04001B1E RID: 6942
	[SerializeField]
	private global::TrainCarAudio trainCarAudio;

	// Token: 0x04001B1F RID: 6943
	[SerializeField]
	[FormerlySerializedAs("frontCoupleFx")]
	public ParticleSystem frontCouplingChangedFx;

	// Token: 0x04001B20 RID: 6944
	[FormerlySerializedAs("rearCoupleFx")]
	[SerializeField]
	public ParticleSystem rearCouplingChangedFx;

	// Token: 0x04001B21 RID: 6945
	[FormerlySerializedAs("fxCoupling")]
	[SerializeField]
	public ParticleSystem newCouplingFX;

	// Token: 0x04001B22 RID: 6946
	[SerializeField]
	private float decayTimeMultiplier = 1f;

	// Token: 0x04001B23 RID: 6947
	[SerializeField]
	[ReadOnly]
	public Vector3 frontBogieLocalOffset;

	// Token: 0x04001B24 RID: 6948
	[ReadOnly]
	[SerializeField]
	public Vector3 rearBogieLocalOffset;

	// Token: 0x04001B25 RID: 6949
	[SerializeField]
	private global::GameObjectRef itemStoragePrefab;

	// Token: 0x04001B26 RID: 6950
	private global::EntityRef<global::StorageContainer> itemStorageInstance;

	// Token: 0x04001B27 RID: 6951
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population = 2.3f;

	// Token: 0x04001B28 RID: 6952
	[ServerVar(Help = "Ratio of wagons to train engines that spawn")]
	public static int wagons_per_engine = 2;

	// Token: 0x04001B29 RID: 6953
	[ServerVar(Help = "How long before a train car despawns")]
	public static float decayminutes = 30f;

	// Token: 0x04001B2A RID: 6954
	[ServerVar(Help = "Should train cars that are not spawned near train tracks be killed instantly (default = true)")]
	public static bool killofftracktrains = true;

	// Token: 0x04001B2B RID: 6955
	[ServerVar(Help = "Chance to miss per m/s of velocity for turrets shooting players on moving trains", Name = "trainturretinaccuratepervelocity")]
	public static float TrainTurretInaccuratePerVelocity = 0.1f;

	// Token: 0x04001B2C RID: 6956
	[ReadOnly]
	public float DistFrontWheelToFrontCoupling;

	// Token: 0x04001B2D RID: 6957
	[ReadOnly]
	public float DistFrontWheelToBackCoupling;

	// Token: 0x04001B2E RID: 6958
	public global::TrainCouplingController coupling;

	// Token: 0x04001B2F RID: 6959
	[NonSerialized]
	public global::TrainTrackSpline.TrackSelection localTrackSelection;

	// Token: 0x04001B30 RID: 6960
	public const global::BaseEntity.Flags Flag_LinedUpToUnload = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04001B32 RID: 6962
	public static float TRAINCAR_MAX_SPEED = 25f;

	// Token: 0x04001B33 RID: 6963
	protected bool trainDebug;

	// Token: 0x04001B34 RID: 6964
	public global::CompleteTrain completeTrain;

	// Token: 0x04001B35 RID: 6965
	[NonSerialized]
	public float savedTrackSpeed;

	// Token: 0x04001B36 RID: 6966
	private bool frontAtEndOfLine;

	// Token: 0x04001B37 RID: 6967
	private bool rearAtEndOfLine;

	// Token: 0x04001B38 RID: 6968
	public float frontBogieYRot;

	// Token: 0x04001B39 RID: 6969
	public float rearBogieYRot;

	// Token: 0x04001B3A RID: 6970
	public Vector3 spawnOrigin;

	// Token: 0x04001B3B RID: 6971
	private bool coupledBackwards;

	// Token: 0x04001B3C RID: 6972
	public global::TrainTrackSpline _frontTrackSection;

	// Token: 0x04001B3E RID: 6974
	public float distFrontToBackWheel;

	// Token: 0x04001B3F RID: 6975
	public float initialSpawnTime;

	// Token: 0x04001B40 RID: 6976
	public float decayingFor;

	// Token: 0x04001B41 RID: 6977
	public float decayTickSpacing = 60f;

	// Token: 0x04001B42 RID: 6978
	public float lastDecayTick;

	// Token: 0x020002E3 RID: 739
	public enum TrainCarType
	{
		// Token: 0x04001B44 RID: 6980
		Wagon,
		// Token: 0x04001B45 RID: 6981
		Engine,
		// Token: 0x04001B46 RID: 6982
		Other
	}
}
