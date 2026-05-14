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

// Token: 0x0200024F RID: 591
public class MotorRowboat : global::BaseBoat
{
	// Token: 0x060026B3 RID: 9907 RVA: 0x000F3770 File Offset: 0x000F1970
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MotorRowboat.OnRpcMessage", 0))
		{
			if (rpc == 1873751172U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_EngineToggle ");
				}
				using (TimeWarning.New("RPC_EngineToggle", 0))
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
							this.RPC_EngineToggle(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_EngineToggle", true);
					}
				}
				return true;
			}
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
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenFuel(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenFuel", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x060026B4 RID: 9908 RVA: 0x000F39EC File Offset: 0x000F1BEC
	public bool IsDying
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Broken);
		}
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x000F39FC File Offset: 0x000F1BFC
	public override void InitShared()
	{
		base.InitShared();
		this.fuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
	}

	// Token: 0x060026B6 RID: 9910 RVA: 0x000F3A24 File Offset: 0x000F1C24
	public override void ServerInit()
	{
		base.ServerInit();
		this.timeSinceLastUsedFuel = 0f;
		base.InvokeRandomized(new Action(this.BoatDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x060026B7 RID: 9911 RVA: 0x000F3A74 File Offset: 0x000F1C74
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer)
		{
			if (this.isSpawned)
			{
				this.fuelSystem.CheckNewChild(child);
			}
			if (this.storageUnitPrefab.isValid && child.prefabID == this.storageUnitPrefab.GetEntity().prefabID)
			{
				this.storageUnitInstance.Set((global::StorageContainer)child);
			}
		}
	}

	// Token: 0x060026B8 RID: 9912 RVA: 0x000F3ADC File Offset: 0x000F1CDC
	internal override void DoServerDestroy()
	{
		if (ConVar.vehicle.vehiclesdroploot && this.storageUnitInstance.IsValid(base.isServer))
		{
			this.storageUnitInstance.Get(base.isServer).DropItems(null);
		}
		base.DoServerDestroy();
	}

	// Token: 0x060026B9 RID: 9913 RVA: 0x000F3B18 File Offset: 0x000F1D18
	public override global::IFuelSystem GetFuelSystem()
	{
		return this.fuelSystem;
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x000F3B20 File Offset: 0x000F1D20
	public override int StartingFuelUnits()
	{
		return 50;
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x000F3B24 File Offset: 0x000F1D24
	public virtual void BoatDecay()
	{
		if (this.IsDying)
		{
			return;
		}
		global::BaseBoat.WaterVehicleDecay(this, 60f, this.timeSinceLastUsedFuel, global::MotorRowboat.outsidedecayminutes, global::MotorRowboat.deepwaterdecayminutes, global::MotorRowboat.decaystartdelayminutes, this.preventDecayIndoors);
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x000F3B5C File Offset: 0x000F1D5C
	public override void DoPushAction(global::BasePlayer player)
	{
		if (base.IsFlipped())
		{
			ref Vector3 ptr = base.transform.InverseTransformPoint(player.transform.position);
			float num = 4f;
			if (ptr.x > 0f)
			{
				num = -num;
			}
			this.rigidBody.AddRelativeTorque(Vector3.forward * num, ForceMode.VelocityChange);
			this.rigidBody.AddForce(Vector3.up * 4f, ForceMode.VelocityChange);
			this.startedFlip = 0f;
			base.InvokeRepeatingFixedTime(new Action(this.FlipMonitor));
		}
		else
		{
			Vector3 a = Vector3Ex.Direction2D(player.transform.position, base.transform.position);
			Vector3 vector = Vector3Ex.Direction2D(player.transform.position + player.eyes.BodyForward() * 3f, player.transform.position);
			vector = (Vector3.up * 0.1f + vector).normalized;
			Vector3 position = base.transform.position + a * 2f;
			float num2 = 3f;
			float value = Vector3.Dot(base.transform.forward, vector);
			num2 += Mathf.InverseLerp(0.8f, 1f, value) * 3f;
			this.rigidBody.AddForceAtPosition(vector * num2, position, ForceMode.VelocityChange);
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved9))
		{
			if (this.pushWaterEffect.isValid)
			{
				global::Effect.server.Run(this.pushWaterEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
		else if (this.pushLandEffect.isValid)
		{
			global::Effect.server.Run(this.pushLandEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.WakeUp();
	}

	// Token: 0x060026BD RID: 9917 RVA: 0x000F3D44 File Offset: 0x000F1F44
	private void FlipMonitor()
	{
		float num = Vector3.Dot(Vector3.up, base.transform.up);
		this.rigidBody.angularVelocity = Vector3.Lerp(this.rigidBody.angularVelocity, Vector3.zero, UnityEngine.Time.fixedDeltaTime * 8f * num);
		if (this.startedFlip > 3f)
		{
			base.CancelInvokeFixedTime(new Action(this.FlipMonitor));
		}
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x000F3DB8 File Offset: 0x000F1FB8
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!base.IsDriver(player))
		{
			return;
		}
		this.fuelSystem.LootFuel(player);
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x000F3DEC File Offset: 0x000F1FEC
	[global::BaseEntity.RPC_Server]
	public void RPC_EngineToggle(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		bool flag = msg.read.Bit();
		if (base.InDryDock())
		{
			flag = false;
		}
		if (!base.IsDriver(player))
		{
			return;
		}
		if (flag == this.EngineOn())
		{
			return;
		}
		this.EngineToggle(flag);
	}

	// Token: 0x060026C0 RID: 9920 RVA: 0x000F3E3C File Offset: 0x000F203C
	public void EngineToggle(bool wantsOn)
	{
		if (!this.fuelSystem.HasFuel(true))
		{
			return;
		}
		global::BasePlayer driver = this.GetDriver();
		if (wantsOn && Interface.CallHook("OnEngineStart", this, driver) != null)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		if (wantsOn)
		{
			Interface.CallHook("OnEngineStarted", this, driver);
		}
		if (wantsOn)
		{
			this.rigidBody.WakeUp();
			this.buoyancy.Wake();
		}
	}

	// Token: 0x060026C1 RID: 9921 RVA: 0x000F3EA4 File Offset: 0x000F20A4
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.Invoke(new Action(this.CheckInvalidBoat), 1f);
		if (base.health <= 0f)
		{
			this.EnterCorpseState();
			this.buoyancy.buoyancyScale = 0f;
			base.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
		}
	}

	// Token: 0x060026C2 RID: 9922 RVA: 0x000F3F00 File Offset: 0x000F2100
	public virtual void CheckInvalidBoat()
	{
		bool flag = this.fuelStoragePrefab.isValid && !this.fuelSystem.HasValidInstance(base.isServer);
		bool flag2 = this.storageUnitPrefab.isValid && !this.storageUnitInstance.IsValid(base.isServer);
		if (flag || flag2)
		{
			Debug.Log("Destroying invalid boat ");
			base.Invoke(new Action(this.ActualDeath), 1f);
			return;
		}
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x000F3F7C File Offset: 0x000F217C
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x000F3F88 File Offset: 0x000F2188
	public override bool EngineOn()
	{
		return base.IsOn();
	}

	// Token: 0x060026C5 RID: 9925 RVA: 0x000F3F90 File Offset: 0x000F2190
	public float TimeSinceDriver()
	{
		return UnityEngine.Time.time - this.lastHadDriverTime;
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x000F3FA0 File Offset: 0x000F21A0
	public void DriverHeartbeat()
	{
		this.lastHadDriverTime = UnityEngine.Time.time;
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x000F3FB0 File Offset: 0x000F21B0
	public override void DriverInput(global::InputState inputState, global::BasePlayer player)
	{
		base.DriverInput(inputState, player);
		this.DriverHeartbeat();
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x000F3FC0 File Offset: 0x000F21C0
	public override void VehicleFixedUpdate()
	{
		if (base.IsTransferProtected())
		{
			return;
		}
		using (TimeWarning.New("MotorRowboat.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			float num = this.TimeSinceDriver();
			if (num > 15f)
			{
				this.steering += Mathf.InverseLerp(15f, 30f, num);
				this.steering = Mathf.Clamp(-1f, 1f, this.steering);
				if (num > 75f)
				{
					this.gasPedal = 0f;
				}
			}
			this.SetFlags();
			this.UpdateDrag();
			if (this.IsDying)
			{
				this.buoyancy.buoyancyScale = Mathf.Lerp(this.buoyancy.buoyancyScale, 0f, UnityEngine.Time.fixedDeltaTime * this.deathSinkRate);
			}
			else
			{
				float num2 = 1f;
				float value = this.rigidBody.velocity.Magnitude2D();
				float num3 = Mathf.InverseLerp(1f, 10f, value) * 0.5f * base.healthFraction;
				if (!this.EngineOn())
				{
					num3 = 0f;
				}
				float num4 = 1f - 0.3f * (1f - base.healthFraction);
				this.buoyancy.buoyancyScale = (num2 + num3) * num4;
			}
			if (this.EngineOn())
			{
				float num5 = base.HasFlag(global::BaseEntity.Flags.Reserved2) ? 1f : 0.0333f;
				this.fuelSystem.TryUseFuel(UnityEngine.Time.fixedDeltaTime * num5, this.fuelPerSec);
				this.timeSinceLastUsedFuel = 0f;
			}
		}
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x000F416C File Offset: 0x000F236C
	private void SetFlags()
	{
		using (TimeWarning.New("SetFlag", 0))
		{
			global::BaseEntity.Flags flags = this.flags;
			base.SetFlag(global::BaseEntity.Flags.Reserved3, this.steering > 0f, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved4, this.steering < 0f, false, false);
			base.SetFlag(global::BaseEntity.Flags.On, this.EngineOnEligible(), false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, this.EngineOn() && this.gasPedal != 0f, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved12, this.EngineOn() && this.gasPedal < 0f, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved9, this.buoyancy.submergedFraction > 0.85f, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved6, this.fuelSystem.HasFuel(false), false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved8, base.RecentlyPushed, false, false);
			if (flags != this.flags)
			{
				base.Invoke(new Action(base.SendNetworkUpdate_Flags), 0f);
			}
		}
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x000F42B0 File Offset: 0x000F24B0
	public override bool EngineOnEligible()
	{
		return base.EngineOnEligible() && this.fuelSystem.HasFuel(false) && this.TimeSinceDriver() < 75f;
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x000F42DC File Offset: 0x000F24DC
	protected override bool DetermineIfStationary()
	{
		return base.GetLocalVelocity().sqrMagnitude < 0.5f && !this.AnyMounted();
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x000F430C File Offset: 0x000F250C
	public override void SeatClippedWorld(global::BaseMountable mountable)
	{
		global::BasePlayer mounted = mountable.GetMounted();
		if (mounted == null)
		{
			return;
		}
		if (base.IsDriver(mounted))
		{
			this.steering = 0f;
			this.gasPedal = 0f;
		}
		float num = Mathf.InverseLerp(4f, 20f, this.rigidBody.velocity.magnitude);
		if (num > 0f)
		{
			mounted.Hurt(num * 100f, Rust.DamageType.Blunt, this, false);
		}
		if (mounted != null && mounted.isMounted)
		{
			base.SeatClippedWorld(mountable);
		}
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x000F43A0 File Offset: 0x000F25A0
	public void UpdateDrag()
	{
		float value = this.rigidBody.velocity.SqrMagnitude2D();
		float num = Mathf.InverseLerp(0f, 2f, value);
		float num2 = this.angularDragBase * (base.IsOn() ? 1f : this.engineOffAngularDragMultiplier);
		this.rigidBody.angularDrag = num2 + this.angularDragVelocity * num;
		float num3 = base.IsOn() ? this.waterDrag : (this.waterDrag * this.engineOffWaterDragMultiplier);
		this.rigidBody.drag = this.landDrag + num3 * Mathf.InverseLerp(0f, 1f, this.buoyancy.submergedFraction);
		if (this.offAxisDrag > 0f)
		{
			float value2 = Vector3.Dot(base.transform.forward, this.rigidBody.velocity.normalized);
			float num4 = Mathf.InverseLerp(0.98f, 0.92f, value2);
			this.rigidBody.drag += num4 * this.offAxisDrag * this.buoyancy.submergedFraction;
		}
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x000F44BC File Offset: 0x000F26BC
	public override void OnDied(global::HitInfo info)
	{
		if (this.IsDying)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
		this.repair.enabled = false;
		base.Invoke(new Action(this.DismountAllPlayers), 10f);
		this.EnterCorpseState();
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x000F450C File Offset: 0x000F270C
	protected virtual void EnterCorpseState()
	{
		base.Invoke(new Action(this.ActualDeath), ConVar.vehicle.boat_corpse_seconds);
	}

	// Token: 0x060026D0 RID: 9936 RVA: 0x000F4528 File Offset: 0x000F2728
	public void ActualDeath()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x060026D1 RID: 9937 RVA: 0x000F4534 File Offset: 0x000F2734
	public override bool MountEligable(global::BasePlayer player)
	{
		return !this.IsDying && (this.rigidBody.velocity.magnitude < 5f || !base.HasDriver()) && base.MountEligable(player);
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x000F4578 File Offset: 0x000F2778
	public override bool HasValidDismountPosition(global::BasePlayer player)
	{
		if (base.GetWorldVelocity().magnitude <= 4f)
		{
			foreach (Transform transform in this.stationaryDismounts)
			{
				if (this.ValidDismountPosition(player, transform.transform.position))
				{
					return true;
				}
			}
		}
		return base.HasValidDismountPosition(player);
	}

	// Token: 0x060026D3 RID: 9939 RVA: 0x000F45D0 File Offset: 0x000F27D0
	public override bool GetDismountPosition(global::BasePlayer player, out Vector3 res, bool silent = false)
	{
		if (this.rigidBody.velocity.magnitude <= 4f)
		{
			List<Vector3> list = Facepunch.Pool.Get<List<Vector3>>();
			foreach (Transform transform in this.stationaryDismounts)
			{
				if (this.ValidDismountPosition(player, transform.transform.position))
				{
					list.Add(transform.transform.position);
				}
			}
			if (list.Count > 0)
			{
				Vector3 pos = player.transform.position;
				list.Sort((Vector3 a, Vector3 b) => Vector3.Distance(a, pos).CompareTo(Vector3.Distance(b, pos)));
				res = list[0];
				Facepunch.Pool.FreeUnmanaged<Vector3>(ref list);
				return true;
			}
			Facepunch.Pool.FreeUnmanaged<Vector3>(ref list);
		}
		return base.GetDismountPosition(player, out res, false);
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x000F469C File Offset: 0x000F289C
	public override void DisableTransferProtection()
	{
		if (base.GetDriver() != null && base.IsOn())
		{
			this.gasPedal = 0f;
			this.steering = 0f;
			this.lastHadDriverTime = UnityEngine.Time.time;
		}
		base.DisableTransferProtection();
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x000F46DC File Offset: 0x000F28DC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.motorBoat = Facepunch.Pool.Get<Motorboat>();
		info.msg.motorBoat.storageid = this.storageUnitInstance.uid;
		info.msg.motorBoat.fuelStorageID = this.fuelSystem.GetInstanceID();
	}

	// Token: 0x060026D6 RID: 9942 RVA: 0x000F4738 File Offset: 0x000F2938
	public override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && base.IsStationary() && (pusher.WaterFactor() <= 0.6f || base.IsFlipped()) && (base.IsFlipped() || !pusher.IsStandingOnEntity(this, 8192)) && Vector3.Distance(pusher.transform.position, base.transform.position) <= 5f && !this.IsDying && (!pusher.isMounted && pusher.IsOnGround() && base.healthFraction > 0f) && this.ShowPushMenu(pusher);
	}

	// Token: 0x060026D7 RID: 9943 RVA: 0x000F47DC File Offset: 0x000F29DC
	private bool ShowPushMenu(global::BasePlayer player)
	{
		return (base.IsFlipped() || !player.IsStandingOnEntity(this, 8192)) && base.IsStationary() && (player.WaterFactor() <= 0.6f || base.IsFlipped());
	}

	// Token: 0x060026D8 RID: 9944 RVA: 0x000F4818 File Offset: 0x000F2A18
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.motorBoat != null)
		{
			this.fuelSystem.SetInstanceID(info.msg.motorBoat.fuelStorageID);
			this.storageUnitInstance.uid = info.msg.motorBoat.storageid;
		}
	}

	// Token: 0x040014AC RID: 5292
	[Header("Audio")]
	public global::BlendedSoundLoops engineLoops;

	// Token: 0x040014AD RID: 5293
	public global::BlendedSoundLoops waterLoops;

	// Token: 0x040014AE RID: 5294
	public global::BlendedLoopEngineSound rpmEngineLoops;

	// Token: 0x040014AF RID: 5295
	public global::SoundDefinition engineStartSoundDef;

	// Token: 0x040014B0 RID: 5296
	public global::SoundDefinition engineStopSoundDef;

	// Token: 0x040014B1 RID: 5297
	public global::SoundDefinition movementSplashAccentSoundDef;

	// Token: 0x040014B2 RID: 5298
	public global::SoundDefinition engineSteerSoundDef;

	// Token: 0x040014B3 RID: 5299
	public global::GameObjectRef pushLandEffect;

	// Token: 0x040014B4 RID: 5300
	public global::GameObjectRef pushWaterEffect;

	// Token: 0x040014B5 RID: 5301
	public float waterSpeedDivisor = 10f;

	// Token: 0x040014B6 RID: 5302
	public float turnPitchModScale = -0.25f;

	// Token: 0x040014B7 RID: 5303
	public float tiltPitchModScale = 0.3f;

	// Token: 0x040014B8 RID: 5304
	public float splashAccentFrequencyMin = 1f;

	// Token: 0x040014B9 RID: 5305
	public float splashAccentFrequencyMax = 10f;

	// Token: 0x040014BA RID: 5306
	protected const global::BaseEntity.Flags Flag_ReverseThrottle = global::BaseEntity.Flags.Reserved12;

	// Token: 0x040014BB RID: 5307
	protected const global::BaseEntity.Flags Flag_ThrottleOn = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040014BC RID: 5308
	protected const global::BaseEntity.Flags Flag_TurnLeft = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040014BD RID: 5309
	protected const global::BaseEntity.Flags Flag_TurnRight = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040014BE RID: 5310
	protected const global::BaseEntity.Flags Flag_HasFuel = global::BaseEntity.Flags.Reserved6;

	// Token: 0x040014BF RID: 5311
	protected const global::BaseEntity.Flags Flag_RecentlyPushed = global::BaseEntity.Flags.Reserved8;

	// Token: 0x040014C0 RID: 5312
	protected const global::BaseEntity.Flags Flag_Submerged = global::BaseEntity.Flags.Reserved9;

	// Token: 0x040014C1 RID: 5313
	protected const global::BaseEntity.Flags Flag_Dying = global::BaseEntity.Flags.Broken;

	// Token: 0x040014C2 RID: 5314
	public const float submergeFractionMinimum = 0.85f;

	// Token: 0x040014C3 RID: 5315
	public float deathSinkRate = 0.1f;

	// Token: 0x040014C4 RID: 5316
	[Header("Fuel")]
	public global::GameObjectRef fuelStoragePrefab;

	// Token: 0x040014C5 RID: 5317
	public float fuelPerSec;

	// Token: 0x040014C6 RID: 5318
	[Header("Storage")]
	public global::GameObjectRef storageUnitPrefab;

	// Token: 0x040014C7 RID: 5319
	public global::EntityRef<global::StorageContainer> storageUnitInstance;

	// Token: 0x040014C8 RID: 5320
	[Header("Effects")]
	public Transform boatRear;

	// Token: 0x040014C9 RID: 5321
	public global::ParticleSystemContainer wakeEffect;

	// Token: 0x040014CA RID: 5322
	public global::ParticleSystemContainer engineEffectIdle;

	// Token: 0x040014CB RID: 5323
	public global::ParticleSystemContainer engineEffectThrottle;

	// Token: 0x040014CC RID: 5324
	[Tooltip("If not supplied, with use engineEffectThrottle for both")]
	public global::ParticleSystemContainer engineEffectThrottleReverse;

	// Token: 0x040014CD RID: 5325
	[Tooltip("Only needed if using a forwardTravelEffect")]
	public Transform boatFront;

	// Token: 0x040014CE RID: 5326
	public global::ParticleSystemContainer forwardTravelEffect;

	// Token: 0x040014CF RID: 5327
	public float forwardTravelEffectMinSpeed = 1f;

	// Token: 0x040014D0 RID: 5328
	public Projector causticsProjector;

	// Token: 0x040014D1 RID: 5329
	public Transform causticsDepthTest;

	// Token: 0x040014D2 RID: 5330
	public Transform engineLeftHandPosition;

	// Token: 0x040014D3 RID: 5331
	public Transform engineRotate;

	// Token: 0x040014D4 RID: 5332
	public float engineRotateRangeMultiplier = 1f;

	// Token: 0x040014D5 RID: 5333
	public Transform propellerRotate;

	// Token: 0x040014D6 RID: 5334
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population = 1f;

	// Token: 0x040014D7 RID: 5335
	[ServerVar(Help = "How long before a boat loses all its health while outside. If it's in deep water, deepwaterdecayminutes is used")]
	public static float outsidedecayminutes = 180f;

	// Token: 0x040014D8 RID: 5336
	[ServerVar(Help = "How long before a boat loses all its health while in deep water")]
	public static float deepwaterdecayminutes = 120f;

	// Token: 0x040014D9 RID: 5337
	[ServerVar(Help = "How long until decay begins after the boat was last used")]
	public static float decaystartdelayminutes = 45f;

	// Token: 0x040014DA RID: 5338
	public global::EntityFuelSystem fuelSystem;

	// Token: 0x040014DB RID: 5339
	public Transform[] stationaryDismounts;

	// Token: 0x040014DC RID: 5340
	public TimeSince timeSinceLastUsedFuel;

	// Token: 0x040014DD RID: 5341
	public float angularDragBase = 0.5f;

	// Token: 0x040014DE RID: 5342
	public float engineOffAngularDragMultiplier = 1f;

	// Token: 0x040014DF RID: 5343
	public float angularDragVelocity = 0.5f;

	// Token: 0x040014E0 RID: 5344
	public float landDrag = 0.2f;

	// Token: 0x040014E1 RID: 5345
	public float waterDrag = 0.8f;

	// Token: 0x040014E2 RID: 5346
	public float engineOffWaterDragMultiplier = 1f;

	// Token: 0x040014E3 RID: 5347
	public float offAxisDrag = 1f;

	// Token: 0x040014E4 RID: 5348
	public float offAxisDot = 0.25f;

	// Token: 0x040014E5 RID: 5349
	protected const float DECAY_TICK_TIME = 60f;

	// Token: 0x040014E6 RID: 5350
	private TimeSince startedFlip;

	// Token: 0x040014E7 RID: 5351
	protected float lastHadDriverTime;

	// Token: 0x040014E8 RID: 5352
	public const float maxVelForStationaryDismount = 4f;
}
