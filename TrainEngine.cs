using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using Rust.UI;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x020002E6 RID: 742
public class TrainEngine : global::TrainCar, global::IEngineControllerUser, IEntity
{
	// Token: 0x0600300B RID: 12299 RVA: 0x00132560 File Offset: 0x00130760
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TrainEngine.OnRpcMessage", 0))
		{
			if (rpc == 1851540757U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenFuel ");
				}
				using (TimeWarning.New("RPC_OpenFuel", 0))
				{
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
							this.RPC_OpenFuel(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenFuel", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x0600300C RID: 12300 RVA: 0x00132694 File Offset: 0x00130894
	public bool LightsAreOn
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved5);
		}
	}

	// Token: 0x17000364 RID: 868
	// (get) Token: 0x0600300D RID: 12301 RVA: 0x001326A4 File Offset: 0x001308A4
	public bool CloseToHazard
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x0600300E RID: 12302 RVA: 0x001326B4 File Offset: 0x001308B4
	public bool EngineIsSlowed
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved10);
		}
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x0600300F RID: 12303 RVA: 0x001326C4 File Offset: 0x001308C4
	// (set) Token: 0x06003010 RID: 12304 RVA: 0x001326CC File Offset: 0x001308CC
	public global::TrainEngine.EngineSpeeds CurThrottleSetting { get; set; } = global::TrainEngine.EngineSpeeds.Zero;

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x06003011 RID: 12305 RVA: 0x001326D8 File Offset: 0x001308D8
	public override global::TrainCar.TrainCarType CarType
	{
		get
		{
			return global::TrainCar.TrainCarType.Engine;
		}
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x06003012 RID: 12306 RVA: 0x001326DC File Offset: 0x001308DC
	// (set) Token: 0x06003013 RID: 12307 RVA: 0x001326E4 File Offset: 0x001308E4
	[global::Sync(Autosave = true)]
	private int FuelAmountSync
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_FuelAmountSync;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_FuelAmountSync, value))
			{
				return;
			}
			this.__sync_FuelAmountSync = value;
			byte nameID = this.__GetWeaverID("FuelAmountSync");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x06003014 RID: 12308 RVA: 0x00132728 File Offset: 0x00130928
	// (set) Token: 0x06003015 RID: 12309 RVA: 0x00132730 File Offset: 0x00130930
	[global::Sync(Autosave = true)]
	private int NumConnectedCarsSync
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_NumConnectedCarsSync;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_NumConnectedCarsSync, value))
			{
				return;
			}
			this.__sync_NumConnectedCarsSync = value;
			byte nameID = this.__GetWeaverID("NumConnectedCarsSync");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06003016 RID: 12310 RVA: 0x00132774 File Offset: 0x00130974
	// (set) Token: 0x06003017 RID: 12311 RVA: 0x0013277C File Offset: 0x0013097C
	[global::Sync(Autosave = true, Pack = false)]
	private int LinedUpToUnloadSync
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_LinedUpToUnloadSync;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_LinedUpToUnloadSync, value))
			{
				return;
			}
			this.__sync_LinedUpToUnloadSync = value;
			byte nameID = this.__GetWeaverID("LinedUpToUnloadSync");
			base.SV_SyncVarSend(nameID);
		}
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x001327C0 File Offset: 0x001309C0
	public override void InitShared()
	{
		base.InitShared();
		global::EntityFuelSystem fuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
		this.engineController = new global::VehicleEngineController<global::TrainEngine>(this, fuelSystem, base.isServer, this.engineStartupTime, null, global::BaseEntity.Flags.Reserved1);
		if (base.isServer)
		{
			bool b = SeedRandom.Range((uint)this.net.ID.Value, 0, 2) == 0;
			base.SetFlag(global::BaseEntity.Flags.Reserved9, b, false, true);
		}
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x00132840 File Offset: 0x00130A40
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.trainEngine != null)
		{
			this.engineController.FuelSystem.SetInstanceID(info.msg.trainEngine.fuelStorageID);
			this.SetThrottle((global::TrainEngine.EngineSpeeds)info.msg.trainEngine.throttleSetting);
		}
	}

	// Token: 0x0600301A RID: 12314 RVA: 0x00132898 File Offset: 0x00130A98
	public override bool CanBeLooted(global::BasePlayer player)
	{
		if (!base.CanBeLooted(player))
		{
			return false;
		}
		if (player.isMounted)
		{
			return false;
		}
		if (this.lootablesAreOnPlatform)
		{
			return base.PlayerIsOnPlatform(player);
		}
		return base.GetLocalVelocity().magnitude < 2f || base.PlayerIsOnPlatform(player);
	}

	// Token: 0x0600301B RID: 12315 RVA: 0x001328E8 File Offset: 0x00130AE8
	public float GetEnginePowerMultiplier(float minPercent)
	{
		if (base.healthFraction > 0.4f)
		{
			return 1f;
		}
		return Mathf.Lerp(minPercent, 1f, base.healthFraction / 0.4f);
	}

	// Token: 0x0600301C RID: 12316 RVA: 0x00132914 File Offset: 0x00130B14
	public float GetThrottleFraction()
	{
		switch (this.CurThrottleSetting)
		{
		case global::TrainEngine.EngineSpeeds.Rev_Hi:
			return -1f;
		case global::TrainEngine.EngineSpeeds.Rev_Med:
			return -0.5f;
		case global::TrainEngine.EngineSpeeds.Rev_Lo:
			return -0.2f;
		case global::TrainEngine.EngineSpeeds.Zero:
			return 0f;
		case global::TrainEngine.EngineSpeeds.Fwd_Lo:
			return 0.2f;
		case global::TrainEngine.EngineSpeeds.Fwd_Med:
			return 0.5f;
		case global::TrainEngine.EngineSpeeds.Fwd_Hi:
			return 1f;
		default:
			return 0f;
		}
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x0013297C File Offset: 0x00130B7C
	public bool IsNearDesiredSpeed(float leeway)
	{
		float num = Vector3.Dot(base.transform.forward, base.GetLocalVelocity());
		float num2 = this.maxSpeed * this.GetThrottleFraction();
		if (num2 < 0f)
		{
			return num - leeway <= num2;
		}
		return num + leeway >= num2;
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x001329CC File Offset: 0x00130BCC
	public override void SetTrackSelection(global::TrainTrackSpline.TrackSelection trackSelection)
	{
		base.SetTrackSelection(trackSelection);
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x001329D8 File Offset: 0x00130BD8
	public void SetThrottle(global::TrainEngine.EngineSpeeds throttle)
	{
		if (this.CurThrottleSetting == throttle)
		{
			return;
		}
		this.CurThrottleSetting = throttle;
		if (base.isServer)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("SetThrottle"), (sbyte)throttle);
		}
	}

	// Token: 0x06003020 RID: 12320 RVA: 0x00132A08 File Offset: 0x00130C08
	public bool CanMount(global::BasePlayer player)
	{
		return !this.mustMountFromPlatform || base.PlayerIsOnPlatform(player);
	}

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06003021 RID: 12321 RVA: 0x00132A1C File Offset: 0x00130C1C
	public override bool networkUpdateOnCompleteTrainChange
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003022 RID: 12322 RVA: 0x00132A20 File Offset: 0x00130C20
	public override void ServerInit()
	{
		base.ServerInit();
		this.engineDamage = new global::EngineDamageOverTime(this.engineDamageToSlow, this.engineDamageTimeframe, new Action(this.OnEngineTookHeavyDamage));
		this.engineLocalOffset = base.transform.InverseTransformPoint(this.engineWorldCol.transform.position + this.engineWorldCol.transform.rotation * this.engineWorldCol.center);
	}

	// Token: 0x06003023 RID: 12323 RVA: 0x00132A9C File Offset: 0x00130C9C
	public override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && this.isSpawned)
		{
			this.GetFuelSystem().CheckNewChild(child);
		}
		if (base.isServer && !this.enableSaving && child is global::StorageContainer)
		{
			child.EnableSaving(false);
			child.InvalidateNetworkCache();
		}
	}

	// Token: 0x06003024 RID: 12324 RVA: 0x00132AF4 File Offset: 0x00130CF4
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("TrainEngine.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			this.engineController.CheckEngineState();
			if (this.engineController.IsOn)
			{
				float fuelPerSecond = Mathf.Lerp(this.idleFuelPerSec, this.maxFuelPerSec, Mathf.Abs(this.GetThrottleFraction()));
				this.engineController.TickFuel(fuelPerSecond);
				this.FuelAmountSync = this.engineController.FuelSystem.GetFuelAmount();
				this.NumConnectedCarsSync = this.completeTrain.NumTrainCars;
				this.LinedUpToUnloadSync = this.completeTrain.LinedUpToUnload;
			}
			else if (this.LightsAreOn && !base.HasDriver())
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
			}
		}
	}

	// Token: 0x06003025 RID: 12325 RVA: 0x00132BCC File Offset: 0x00130DCC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.trainEngine = Facepunch.Pool.Get<ProtoBuf.TrainEngine>();
		info.msg.trainEngine.throttleSetting = (int)this.CurThrottleSetting;
		info.msg.trainEngine.fuelStorageID = this.GetFuelSystem().GetInstanceID();
	}

	// Token: 0x06003026 RID: 12326 RVA: 0x00132C24 File Offset: 0x00130E24
	public override global::IFuelSystem GetFuelSystem()
	{
		return this.engineController.FuelSystem;
	}

	// Token: 0x06003027 RID: 12327 RVA: 0x00132C34 File Offset: 0x00130E34
	public override void LightToggle(global::BasePlayer player)
	{
		if (!base.IsDriver(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !this.LightsAreOn, false, true);
	}

	// Token: 0x06003028 RID: 12328 RVA: 0x00132C58 File Offset: 0x00130E58
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		global::TrainEngine.<>c__DisplayClass93_0 CS$<>8__locals1;
		CS$<>8__locals1.inputState = inputState;
		CS$<>8__locals1.<>4__this = this;
		if (!base.IsDriver(player))
		{
			return;
		}
		if (this.engineController.IsOff)
		{
			if ((CS$<>8__locals1.inputState.IsDown(global::BUTTON.FORWARD) && !CS$<>8__locals1.inputState.WasDown(global::BUTTON.FORWARD)) || (CS$<>8__locals1.inputState.IsDown(global::BUTTON.BACKWARD) && !CS$<>8__locals1.inputState.WasDown(global::BUTTON.BACKWARD)))
			{
				this.engineController.TryStartEngine(player);
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		}
		else
		{
			if (!this.<PlayerServerInput>g__ProcessThrottleInput|93_0(global::BUTTON.FORWARD, new Action(this.IncreaseThrottle), ref CS$<>8__locals1))
			{
				this.<PlayerServerInput>g__ProcessThrottleInput|93_0(global::BUTTON.BACKWARD, new Action(this.DecreaseThrottle), ref CS$<>8__locals1);
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved8, CS$<>8__locals1.inputState.IsDown(global::BUTTON.FIRE_PRIMARY), false, true);
		}
		if (CS$<>8__locals1.inputState.IsDown(global::BUTTON.LEFT))
		{
			this.SetTrackSelection(global::TrainTrackSpline.TrackSelection.Left);
			return;
		}
		if (CS$<>8__locals1.inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.SetTrackSelection(global::TrainTrackSpline.TrackSelection.Right);
			return;
		}
		this.SetTrackSelection(global::TrainTrackSpline.TrackSelection.Default);
	}

	// Token: 0x06003029 RID: 12329 RVA: 0x00132D60 File Offset: 0x00130F60
	public override void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerDismounted(player, seat);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
	}

	// Token: 0x0600302A RID: 12330 RVA: 0x00132D78 File Offset: 0x00130F78
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		base.ScaleDamageForPlayer(player, info);
		this.driverProtection.Scale(info.damageTypes, 1f);
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x00132D98 File Offset: 0x00130F98
	public bool MeetsEngineRequirements()
	{
		return (base.HasDriver() || this.CurThrottleSetting != global::TrainEngine.EngineSpeeds.Zero) && (this.completeTrain.AnyPlayersOnTrain() || ConVar.vehicle.trainskeeprunning);
	}

	// Token: 0x0600302C RID: 12332 RVA: 0x00132DC4 File Offset: 0x00130FC4
	public void OnEngineStartFailed()
	{
	}

	// Token: 0x0600302D RID: 12333 RVA: 0x00132DC8 File Offset: 0x00130FC8
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (!this.CanMount(player))
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x0600302E RID: 12334 RVA: 0x00132DDC File Offset: 0x00130FDC
	protected override float GetThrottleForce()
	{
		if (this.IsDead() || base.IsDestroyed)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = this.engineController.IsOn ? this.GetThrottleFraction() : 0f;
		float num3 = this.maxSpeed * num2;
		float curTopSpeed = this.GetCurTopSpeed();
		num3 = Mathf.Clamp(num3, -curTopSpeed, curTopSpeed);
		float trackSpeed = base.GetTrackSpeed();
		if (num2 > 0f && trackSpeed < num3)
		{
			num += this.GetCurEngineForce();
		}
		else if (num2 < 0f && trackSpeed > num3)
		{
			num -= this.GetCurEngineForce();
		}
		return num;
	}

	// Token: 0x0600302F RID: 12335 RVA: 0x00132E74 File Offset: 0x00131074
	public override bool HasThrottleInput()
	{
		return this.engineController.IsOn && this.CurThrottleSetting != global::TrainEngine.EngineSpeeds.Zero;
	}

	// Token: 0x06003030 RID: 12336 RVA: 0x00132E94 File Offset: 0x00131094
	public override void Hurt(global::HitInfo info)
	{
		if (this.engineDamage != null && Vector3.SqrMagnitude(this.engineLocalOffset - info.HitPositionLocal) < 2f)
		{
			this.engineDamage.TakeDamage(info.damageTypes.Total());
		}
		base.Hurt(info);
	}

	// Token: 0x06003031 RID: 12337 RVA: 0x00132EE4 File Offset: 0x001310E4
	public void StopEngine()
	{
		this.engineController.StopEngine();
	}

	// Token: 0x06003032 RID: 12338 RVA: 0x00132EF4 File Offset: 0x001310F4
	public override Vector3 GetExplosionPos()
	{
		return this.engineWorldCol.transform.position + this.engineWorldCol.center;
	}

	// Token: 0x06003033 RID: 12339 RVA: 0x00132F18 File Offset: 0x00131118
	public void IncreaseThrottle()
	{
		if (this.CurThrottleSetting == global::TrainEngine.MaxThrottle)
		{
			return;
		}
		this.SetThrottle(this.CurThrottleSetting + 1);
	}

	// Token: 0x06003034 RID: 12340 RVA: 0x00132F38 File Offset: 0x00131138
	public void DecreaseThrottle()
	{
		if (this.CurThrottleSetting == global::TrainEngine.MinThrottle)
		{
			return;
		}
		this.SetThrottle(this.CurThrottleSetting - 1);
	}

	// Token: 0x06003035 RID: 12341 RVA: 0x00132F58 File Offset: 0x00131158
	public void SetZeroThrottle()
	{
		this.SetThrottle(global::TrainEngine.EngineSpeeds.Zero);
	}

	// Token: 0x06003036 RID: 12342 RVA: 0x00132F64 File Offset: 0x00131164
	public override void ServerFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.ServerFlagsChanged(old, next);
		if (next.HasFlag(global::BaseEntity.Flags.On) && !old.HasFlag(global::BaseEntity.Flags.On))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
			base.InvokeRandomized(new Action(this.CheckForHazards), 0f, 1f, 0.1f);
			return;
		}
		if (!next.HasFlag(global::BaseEntity.Flags.On) && old.HasFlag(global::BaseEntity.Flags.On))
		{
			base.CancelInvoke(new Action(this.CheckForHazards));
			base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		}
	}

	// Token: 0x06003037 RID: 12343 RVA: 0x00133018 File Offset: 0x00131218
	public void CheckForHazards()
	{
		float trackSpeed = base.GetTrackSpeed();
		if (trackSpeed > 4.5f || trackSpeed < -4.5f)
		{
			float maxHazardDist = Mathf.Lerp(40f, 325f, Mathf.Abs(trackSpeed) * 0.05f);
			base.SetFlag(global::BaseEntity.Flags.Reserved6, base.FrontTrackSection.HasValidHazardWithin(this, base.FrontWheelSplineDist, 20f, maxHazardDist, this.localTrackSelection, trackSpeed, base.RearTrackSection, null), false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
	}

	// Token: 0x06003038 RID: 12344 RVA: 0x0013309C File Offset: 0x0013129C
	public void OnEngineTookHeavyDamage()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, true);
		base.Invoke(new Action(this.ResetEngineToNormal), this.engineSlowedTime);
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x001330C4 File Offset: 0x001312C4
	public void ResetEngineToNormal()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
	}

	// Token: 0x0600303A RID: 12346 RVA: 0x001330D4 File Offset: 0x001312D4
	public float GetCurTopSpeed()
	{
		float num = this.maxSpeed * this.GetEnginePowerMultiplier(0.5f);
		if (this.EngineIsSlowed)
		{
			num = Mathf.Clamp(num, -this.engineSlowedMaxVel, this.engineSlowedMaxVel);
		}
		return num;
	}

	// Token: 0x0600303B RID: 12347 RVA: 0x00133114 File Offset: 0x00131314
	public float GetCurEngineForce()
	{
		return this.engineForce * this.GetEnginePowerMultiplier(0.75f);
	}

	// Token: 0x0600303C RID: 12348 RVA: 0x00133128 File Offset: 0x00131328
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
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
		this.GetFuelSystem().LootFuel(player);
	}

	// Token: 0x0600303D RID: 12349 RVA: 0x0013315C File Offset: 0x0013135C
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		switch (id)
		{
		case 0:
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: FuelAmountSync for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_FuelAmountSync);
			return true;
		case 1:
			if (ConVar.Global.developer > 2)
			{
				string str2 = "SyncVar Writing: NumConnectedCarsSync for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str2 + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_NumConnectedCarsSync);
			return true;
		case 2:
			if (ConVar.Global.developer > 2)
			{
				string str3 = "SyncVar Writing: LinedUpToUnloadSync for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str3 + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_LinedUpToUnloadSync);
			return true;
		default:
			return base.WriteSyncVar(id, writer);
		}
	}

	// Token: 0x0600303E RID: 12350 RVA: 0x00133248 File Offset: 0x00131448
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		switch (id)
		{
		case 0:
			try
			{
				int _sync_FuelAmountSync = this.__sync_FuelAmountSync;
				int _sync_FuelAmountSync2 = reader.Int32();
				this.__sync_FuelAmountSync = _sync_FuelAmountSync2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		case 1:
			try
			{
				int _sync_NumConnectedCarsSync = this.__sync_NumConnectedCarsSync;
				int _sync_NumConnectedCarsSync2 = reader.Int32();
				this.__sync_NumConnectedCarsSync = _sync_NumConnectedCarsSync2;
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
			return true;
		case 2:
			try
			{
				int _sync_LinedUpToUnloadSync = this.__sync_LinedUpToUnloadSync;
				int _sync_LinedUpToUnloadSync2 = reader.Int32();
				this.__sync_LinedUpToUnloadSync = _sync_LinedUpToUnloadSync2;
			}
			catch (Exception exception3)
			{
				Debug.LogException(exception3);
			}
			return true;
		default:
			return base.OnSyncVar(id, reader, fromAutoSave);
		}
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x00133304 File Offset: 0x00131504
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "FuelAmountSync")
		{
			return 0;
		}
		if (propertyName == "NumConnectedCarsSync")
		{
			return 1;
		}
		if (!(propertyName == "LinedUpToUnloadSync"))
		{
			return byte.MaxValue;
		}
		return 2;
	}

	// Token: 0x06003040 RID: 12352 RVA: 0x0013333C File Offset: 0x0013153C
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
		this.WriteSyncVar(1, writer);
		this.WriteSyncVar(2, writer);
	}

	// Token: 0x06003041 RID: 12353 RVA: 0x00133360 File Offset: 0x00131560
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
		this.OnSyncVar(1, reader, true);
		this.OnSyncVar(2, reader, true);
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x00133388 File Offset: 0x00131588
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x00133434 File Offset: 0x00131634
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x0013349C File Offset: 0x0013169C
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_FuelAmountSync = 0;
		this.__sync_NumConnectedCarsSync = 0;
		this.__sync_LinedUpToUnloadSync = 0;
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x001334BC File Offset: 0x001316BC
	protected override bool ShouldInvalidateCache(byte id)
	{
		switch (id)
		{
		case 0:
			return true;
		case 1:
			return true;
		case 2:
			return true;
		default:
			return base.ShouldInvalidateCache(id);
		}
	}

	// Token: 0x06003048 RID: 12360 RVA: 0x00133574 File Offset: 0x00131774
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06003049 RID: 12361 RVA: 0x00133580 File Offset: 0x00131780
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x0600304A RID: 12362 RVA: 0x0013358C File Offset: 0x0013178C
	[CompilerGenerated]
	private bool <PlayerServerInput>g__ProcessThrottleInput|93_0(global::BUTTON button, Action action, ref global::TrainEngine.<>c__DisplayClass93_0 A_3)
	{
		if (A_3.inputState.IsDown(button))
		{
			if (!A_3.inputState.WasDown(button))
			{
				action();
				this.buttonHoldTime = 0f;
			}
			else
			{
				this.buttonHoldTime += ConVar.Player.clientTickInterval;
				if (this.buttonHoldTime > 0.55f)
				{
					action();
					this.buttonHoldTime = 0.4f;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x04001B5C RID: 7004
	[SerializeField]
	[Header("Train Engine")]
	public Transform leftHandLever;

	// Token: 0x04001B5D RID: 7005
	[SerializeField]
	public Transform rightHandLever;

	// Token: 0x04001B5E RID: 7006
	[SerializeField]
	public Transform leftHandGrip;

	// Token: 0x04001B5F RID: 7007
	[SerializeField]
	public Transform rightHandGrip;

	// Token: 0x04001B60 RID: 7008
	[SerializeField]
	private global::TrainEngine.LeverStyle leverStyle;

	// Token: 0x04001B61 RID: 7009
	[SerializeField]
	public Canvas monitorCanvas;

	// Token: 0x04001B62 RID: 7010
	[SerializeField]
	public RustText monitorText;

	// Token: 0x04001B63 RID: 7011
	[SerializeField]
	private global::LocomotiveExtraVisuals gauges;

	// Token: 0x04001B64 RID: 7012
	[SerializeField]
	public float engineForce = 50000f;

	// Token: 0x04001B65 RID: 7013
	[SerializeField]
	public float maxSpeed = 12f;

	// Token: 0x04001B66 RID: 7014
	[SerializeField]
	public float engineStartupTime = 1f;

	// Token: 0x04001B67 RID: 7015
	[SerializeField]
	public global::GameObjectRef fuelStoragePrefab;

	// Token: 0x04001B68 RID: 7016
	[SerializeField]
	public float idleFuelPerSec = 0.05f;

	// Token: 0x04001B69 RID: 7017
	[SerializeField]
	public float maxFuelPerSec = 0.15f;

	// Token: 0x04001B6A RID: 7018
	[SerializeField]
	public global::ProtectionProperties driverProtection;

	// Token: 0x04001B6B RID: 7019
	[SerializeField]
	public bool lootablesAreOnPlatform;

	// Token: 0x04001B6C RID: 7020
	[SerializeField]
	private bool mustMountFromPlatform = true;

	// Token: 0x04001B6D RID: 7021
	[SerializeField]
	private global::VehicleLight[] onLights;

	// Token: 0x04001B6E RID: 7022
	[SerializeField]
	public global::VehicleLight[] headlights;

	// Token: 0x04001B6F RID: 7023
	[SerializeField]
	private global::VehicleLight[] notMovingLights;

	// Token: 0x04001B70 RID: 7024
	[SerializeField]
	private global::VehicleLight[] movingForwardLights;

	// Token: 0x04001B71 RID: 7025
	[FormerlySerializedAs("movingBackwardsLights")]
	[SerializeField]
	private global::VehicleLight[] movingBackwardLights;

	// Token: 0x04001B72 RID: 7026
	[SerializeField]
	public global::ParticleSystemContainer fxEngineOn;

	// Token: 0x04001B73 RID: 7027
	[SerializeField]
	public global::ParticleSystemContainer fxLightDamage;

	// Token: 0x04001B74 RID: 7028
	[SerializeField]
	public global::ParticleSystemContainer fxMediumDamage;

	// Token: 0x04001B75 RID: 7029
	[SerializeField]
	public global::ParticleSystemContainer fxHeavyDamage;

	// Token: 0x04001B76 RID: 7030
	[SerializeField]
	public global::ParticleSystemContainer fxEngineTrouble;

	// Token: 0x04001B77 RID: 7031
	[SerializeField]
	public BoxCollider engineWorldCol;

	// Token: 0x04001B78 RID: 7032
	[SerializeField]
	public float engineDamageToSlow = 150f;

	// Token: 0x04001B79 RID: 7033
	[SerializeField]
	public float engineDamageTimeframe = 10f;

	// Token: 0x04001B7A RID: 7034
	[SerializeField]
	public float engineSlowedTime = 10f;

	// Token: 0x04001B7B RID: 7035
	[SerializeField]
	public float engineSlowedMaxVel = 4f;

	// Token: 0x04001B7C RID: 7036
	[SerializeField]
	private global::ParticleSystemContainer[] sparks;

	// Token: 0x04001B7D RID: 7037
	[SerializeField]
	[FormerlySerializedAs("brakeSparkLights")]
	private Light[] sparkLights;

	// Token: 0x04001B7E RID: 7038
	[SerializeField]
	private global::TrainEngineAudio trainAudio;

	// Token: 0x04001B7F RID: 7039
	public const global::BaseEntity.Flags Flag_HazardAhead = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04001B80 RID: 7040
	public const global::BaseEntity.Flags Flag_Horn = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04001B81 RID: 7041
	public const global::BaseEntity.Flags Flag_AltColor = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04001B82 RID: 7042
	public const global::BaseEntity.Flags Flag_EngineSlowed = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04001B83 RID: 7043
	public global::VehicleEngineController<global::TrainEngine> engineController;

	// Token: 0x04001B88 RID: 7048
	public const float HAZARD_CHECK_EVERY = 1f;

	// Token: 0x04001B89 RID: 7049
	public const float HAZARD_DIST_MAX = 325f;

	// Token: 0x04001B8A RID: 7050
	public const float HAZARD_DIST_MIN = 20f;

	// Token: 0x04001B8B RID: 7051
	public const float HAZARD_SPEED_MIN = 4.5f;

	// Token: 0x04001B8C RID: 7052
	public float buttonHoldTime;

	// Token: 0x04001B8D RID: 7053
	public static readonly global::TrainEngine.EngineSpeeds MaxThrottle = global::TrainEngine.EngineSpeeds.Fwd_Hi;

	// Token: 0x04001B8E RID: 7054
	public static readonly global::TrainEngine.EngineSpeeds MinThrottle = global::TrainEngine.EngineSpeeds.Rev_Hi;

	// Token: 0x04001B8F RID: 7055
	public global::EngineDamageOverTime engineDamage;

	// Token: 0x04001B90 RID: 7056
	public Vector3 engineLocalOffset;

	// Token: 0x04001B91 RID: 7057
	private int __sync_FuelAmountSync;

	// Token: 0x04001B92 RID: 7058
	private int __sync_NumConnectedCarsSync;

	// Token: 0x04001B93 RID: 7059
	private int __sync_LinedUpToUnloadSync;

	// Token: 0x020002E7 RID: 743
	private enum LeverStyle
	{
		// Token: 0x04001B95 RID: 7061
		WorkCart,
		// Token: 0x04001B96 RID: 7062
		Locomotive
	}

	// Token: 0x020002E8 RID: 744
	public enum EngineSpeeds
	{
		// Token: 0x04001B98 RID: 7064
		Rev_Hi,
		// Token: 0x04001B99 RID: 7065
		Rev_Med,
		// Token: 0x04001B9A RID: 7066
		Rev_Lo,
		// Token: 0x04001B9B RID: 7067
		Zero,
		// Token: 0x04001B9C RID: 7068
		Fwd_Lo,
		// Token: 0x04001B9D RID: 7069
		Fwd_Med,
		// Token: 0x04001B9E RID: 7070
		Fwd_Hi
	}
}
