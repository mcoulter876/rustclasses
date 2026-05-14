using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000269 RID: 617
public class PlayerHelicopter : global::BaseHelicopter, global::IEngineControllerUser, IEntity, global::SamSite.ISamSiteTarget
{
	// Token: 0x06002877 RID: 10359 RVA: 0x000FF8EC File Offset: 0x000FDAEC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlayerHelicopter.OnRpcMessage", 0))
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
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1851540757U, "RPC_OpenFuel", this, player, 6f))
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

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06002878 RID: 10360 RVA: 0x000FFAA0 File Offset: 0x000FDCA0
	public global::VehicleEngineController<global::PlayerHelicopter>.EngineState CurEngineState
	{
		get
		{
			if (this.engineController == null)
			{
				return global::VehicleEngineController<global::PlayerHelicopter>.EngineState.Off;
			}
			return this.engineController.CurEngineState;
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06002879 RID: 10361 RVA: 0x000FFAB8 File Offset: 0x000FDCB8
	public bool IsStartingUp
	{
		get
		{
			return this.engineController != null && this.engineController.IsStarting;
		}
	}

	// Token: 0x0600287A RID: 10362 RVA: 0x000FFAD0 File Offset: 0x000FDCD0
	public override void InitShared()
	{
		base.InitShared();
		global::EntityFuelSystem fuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
		this.engineController = new global::VehicleEngineController<global::PlayerHelicopter>(this, fuelSystem, base.isServer, 5f, this.waterSample, global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x000FFB20 File Offset: 0x000FDD20
	public float GetFuelFraction(bool force = false)
	{
		if (base.isServer && (this.timeSinceCachedFuelFraction > 1f || force))
		{
			this.cachedFuelFraction = Mathf.Clamp01((float)this.GetFuelSystem().GetFuelAmount() / this.fuelGaugeMax);
			this.timeSinceCachedFuelFraction = 0f;
		}
		return this.cachedFuelFraction;
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x000FFB80 File Offset: 0x000FDD80
	public override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && pusher.IsOnGround() && !pusher.isMounted;
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x000FFBA0 File Offset: 0x000FDDA0
	public override float InheritedVelocityScale()
	{
		return 1f;
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x000FFBA8 File Offset: 0x000FDDA8
	public override bool InheritedVelocityDirection()
	{
		return false;
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x0600287F RID: 10367 RVA: 0x000FFBAC File Offset: 0x000FDDAC
	// (set) Token: 0x06002880 RID: 10368 RVA: 0x000FFBB4 File Offset: 0x000FDDB4
	public float cachedPitch { get; set; }

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06002881 RID: 10369 RVA: 0x000FFBC0 File Offset: 0x000FDDC0
	// (set) Token: 0x06002882 RID: 10370 RVA: 0x000FFBC8 File Offset: 0x000FDDC8
	public float cachedYaw { get; set; }

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x06002883 RID: 10371 RVA: 0x000FFBD4 File Offset: 0x000FDDD4
	// (set) Token: 0x06002884 RID: 10372 RVA: 0x000FFBDC File Offset: 0x000FDDDC
	public float cachedRoll { get; set; }

	// Token: 0x06002885 RID: 10373 RVA: 0x000FFBE8 File Offset: 0x000FDDE8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.miniCopter != null)
		{
			this.engineController.FuelSystem.SetInstanceID(info.msg.miniCopter.fuelStorageID);
			this.cachedFuelFraction = info.msg.miniCopter.fuelFraction;
			this.cachedPitch = info.msg.miniCopter.pitch * this.maxPitchAnim;
			this.cachedRoll = info.msg.miniCopter.roll * this.maxRollAnim;
			this.cachedYaw = info.msg.miniCopter.yaw * this.maxYawAnim;
		}
	}

	// Token: 0x06002886 RID: 10374 RVA: 0x000FFC9C File Offset: 0x000FDE9C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			if (this.CurEngineState == global::VehicleEngineController<global::PlayerHelicopter>.EngineState.Off)
			{
				this.lastEngineOnTime = UnityEngine.Time.time;
			}
			if (this.rigidBody != null)
			{
				this.rigidBody.isKinematic = base.IsTransferProtected();
			}
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x06002887 RID: 10375 RVA: 0x000FFCEC File Offset: 0x000FDEEC
	public global::SamSite.SamTargetType SAMTargetType
	{
		get
		{
			return global::SamSite.targetTypeVehicle;
		}
	}

	// Token: 0x06002888 RID: 10376 RVA: 0x000FFCF4 File Offset: 0x000FDEF4
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && this.isSpawned)
		{
			this.GetFuelSystem().CheckNewChild(child);
		}
	}

	// Token: 0x06002889 RID: 10377 RVA: 0x000FFD1C File Offset: 0x000FDF1C
	public override float GetServiceCeiling()
	{
		return global::HotAirBalloon.serviceCeiling;
	}

	// Token: 0x0600288A RID: 10378 RVA: 0x000FFD24 File Offset: 0x000FDF24
	public override float GetMinimumAltitudeTerrain()
	{
		return global::HotAirBalloon.minimumAltitudeTerrain;
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x000FFD2C File Offset: 0x000FDF2C
	public override global::IFuelSystem GetFuelSystem()
	{
		return this.engineController.FuelSystem;
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x000FFD3C File Offset: 0x000FDF3C
	public override int StartingFuelUnits()
	{
		return 100;
	}

	// Token: 0x0600288D RID: 10381 RVA: 0x000FFD40 File Offset: 0x000FDF40
	public bool IsValidSAMTarget(bool staticRespawn)
	{
		return !this.rigidBody.IsSleeping() && !this.rigidBody.isKinematic && (staticRespawn || !this.InSafeZone());
	}

	// Token: 0x0600288E RID: 10382 RVA: 0x000FFD6C File Offset: 0x000FDF6C
	public override void PilotInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PilotInput(inputState, player);
		if (!base.IsOn() && !this.IsStartingUp && inputState.IsDown(global::BUTTON.FORWARD) && !inputState.WasDown(global::BUTTON.FORWARD))
		{
			this.engineController.TryStartEngine(player);
		}
		this.currentInputState.groundControl = inputState.IsDown(global::BUTTON.DUCK);
		if (this.currentInputState.groundControl)
		{
			this.currentInputState.roll = 0f;
			this.currentInputState.throttle = (inputState.IsDown(global::BUTTON.FORWARD) ? 1f : 0f);
			this.currentInputState.throttle -= (inputState.IsDown(global::BUTTON.BACKWARD) ? 1f : 0f);
		}
		this.cachedRoll = this.currentInputState.roll;
		this.cachedYaw = this.currentInputState.yaw;
		this.cachedPitch = this.currentInputState.pitch;
	}

	// Token: 0x0600288F RID: 10383 RVA: 0x000FFE5C File Offset: 0x000FE05C
	public bool IsGrounded()
	{
		if (base.IsStationary())
		{
			return this.cacheGrounded;
		}
		bool result;
		if (this.wheels.Length == 0)
		{
			result = UnityEngine.Physics.Raycast(base.transform.position + Vector3.up * 0.1f, Vector3.down, 0.5f);
		}
		else
		{
			float num = 1f;
			global::PlayerHelicopter.Wheel[] array = this.wheels;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].wheelCollider.isGrounded)
				{
					num -= 1f / (float)this.wheels.Length;
				}
			}
			result = (num >= 0.5f);
		}
		this.cacheGrounded = result;
		return result;
	}

	// Token: 0x06002890 RID: 10384 RVA: 0x000FFF04 File Offset: 0x000FE104
	public override void SetDefaultInputState()
	{
		this.currentInputState.Reset();
		this.cachedRoll = 0f;
		this.cachedYaw = 0f;
		this.cachedPitch = 0f;
		if (this.IsGrounded())
		{
			return;
		}
		if (base.HasDriver())
		{
			float num = Vector3.Dot(Vector3.up, base.transform.right);
			float num2 = Vector3.Dot(Vector3.up, base.transform.forward);
			this.currentInputState.roll = ((num < 0f) ? 1f : 0f);
			this.currentInputState.roll -= ((num > 0f) ? 1f : 0f);
			if (num2 < --0f)
			{
				this.currentInputState.pitch = -1f;
				return;
			}
			if (num2 > 0f)
			{
				this.currentInputState.pitch = 1f;
				return;
			}
		}
		else
		{
			this.currentInputState.throttle = -1f;
		}
	}

	// Token: 0x06002891 RID: 10385 RVA: 0x00100004 File Offset: 0x000FE204
	public void ApplyForceAtWheels()
	{
		if (this.rigidBody == null)
		{
			return;
		}
		float brakeScale;
		float num;
		float num2;
		if (this.currentInputState.groundControl)
		{
			brakeScale = ((this.currentInputState.throttle == 0f) ? 50f : 0f);
			num = this.currentInputState.throttle;
			num2 = this.currentInputState.yaw;
		}
		else
		{
			brakeScale = 20f;
			num2 = 0f;
			num = 0f;
		}
		num *= (base.IsOn() ? 1f : 0f);
		if (this.isPushing)
		{
			brakeScale = 0f;
			num = 0.1f;
			num2 = 0f;
		}
		foreach (global::PlayerHelicopter.Wheel wheel in this.wheels)
		{
			this.ApplyWheelForce(wheel.wheelCollider, num, brakeScale, wheel.steering ? num2 : 0f);
		}
	}

	// Token: 0x06002892 RID: 10386 RVA: 0x001000E8 File Offset: 0x000FE2E8
	public void ApplyForceWithoutWheels()
	{
		if (!this.currentInputState.groundControl)
		{
			return;
		}
		if (this.currentInputState.throttle != 0f)
		{
			this.rigidBody.AddRelativeForce(Vector3.forward * this.currentInputState.throttle * this.motorForceConstant * 15f, ForceMode.Force);
		}
		if (this.currentInputState.yaw != 0f)
		{
			this.rigidBody.AddRelativeTorque(new Vector3(0f, this.currentInputState.yaw * this.torqueScale.y, 0f), ForceMode.Force);
		}
		float d = this.rigidBody.mass * -UnityEngine.Physics.gravity.y;
		this.rigidBody.AddForce(base.transform.up * d * this.hoverForceScale, ForceMode.Force);
	}

	// Token: 0x06002893 RID: 10387 RVA: 0x001001D0 File Offset: 0x000FE3D0
	public void ApplyWheelForce(WheelCollider wheel, float gasScale, float brakeScale, float turning)
	{
		if (wheel.isGrounded)
		{
			float num = gasScale * this.motorForceConstant;
			float num2 = brakeScale * this.brakeForceConstant;
			float num3 = 45f * turning;
			if (!Mathf.Approximately(wheel.motorTorque, num))
			{
				wheel.motorTorque = num;
			}
			if (!Mathf.Approximately(wheel.brakeTorque, num2))
			{
				wheel.brakeTorque = num2;
			}
			if (!Mathf.Approximately(wheel.steerAngle, num3))
			{
				wheel.steerAngle = num3;
			}
			this.SetWheelFrictionMultiplier(wheel, 1f);
		}
	}

	// Token: 0x06002894 RID: 10388 RVA: 0x0010024C File Offset: 0x000FE44C
	public override void MovementUpdate()
	{
		if (this.IsGrounded())
		{
			if (this.wheels.Length != 0)
			{
				this.ApplyForceAtWheels();
			}
			else
			{
				this.ApplyForceWithoutWheels();
			}
		}
		if (!this.currentInputState.groundControl || !this.IsGrounded())
		{
			base.MovementUpdate();
		}
	}

	// Token: 0x06002895 RID: 10389 RVA: 0x00100288 File Offset: 0x000FE488
	public override void ServerInit()
	{
		base.ServerInit();
		this.lastEngineOnTime = UnityEngine.Time.realtimeSinceStartup;
		this.rigidBody.inertiaTensor = this.rigidBody.inertiaTensor;
		this.preventBuildingObject.SetActive(true);
		base.InvokeRandomized(new Action(this.UpdateNetwork), 0f, 0.2f, 0.05f);
		base.InvokeRandomized(new Action(this.DecayTick), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06002896 RID: 10390 RVA: 0x00100314 File Offset: 0x000FE514
	public void DecayTick()
	{
		if (base.healthFraction == 0f)
		{
			return;
		}
		if (base.IsOn())
		{
			return;
		}
		if (UnityEngine.Time.time < this.lastEngineOnTime + 600f)
		{
			return;
		}
		float num = 1f / (this.IsOutside() ? global::PlayerHelicopter.outsidedecayminutes : global::PlayerHelicopter.insidedecayminutes);
		base.Hurt(this.MaxHealth() * num, Rust.DamageType.Decay, this, false);
	}

	// Token: 0x06002897 RID: 10391 RVA: 0x0010037C File Offset: 0x000FE57C
	public override bool IsEngineOn()
	{
		return base.IsOn();
	}

	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06002898 RID: 10392 RVA: 0x00100384 File Offset: 0x000FE584
	protected override bool ForceMovementHandling
	{
		get
		{
			return this.isPushing && this.wheels.Length != 0;
		}
	}

	// Token: 0x06002899 RID: 10393 RVA: 0x0010039C File Offset: 0x000FE59C
	protected override void TryStartEngine(global::BasePlayer player)
	{
		this.engineController.TryStartEngine(player);
	}

	// Token: 0x0600289A RID: 10394 RVA: 0x001003AC File Offset: 0x000FE5AC
	public bool MeetsEngineRequirements()
	{
		if (base.autoHover)
		{
			return true;
		}
		if (this.engineController.IsOff)
		{
			return base.HasDriver();
		}
		return base.HasDriver() || UnityEngine.Time.time <= this.lastPlayerInputTime + 1f;
	}

	// Token: 0x0600289B RID: 10395 RVA: 0x001003EC File Offset: 0x000FE5EC
	public void OnEngineStartFailed()
	{
	}

	// Token: 0x0600289C RID: 10396 RVA: 0x001003F0 File Offset: 0x000FE5F0
	public override void VehicleFixedUpdate()
	{
		if (base.IsTransferProtected())
		{
			return;
		}
		using (TimeWarning.New("PlayerHelicopter.VehicleFixedUpdate", 0))
		{
			if (!base.IsStationary())
			{
				this.TryWakeWheels();
			}
			else
			{
				this.SleepWheels();
			}
			base.VehicleFixedUpdate();
			this.engineController.CheckEngineState();
			this.engineController.TickFuel(this.fuelPerSec);
		}
	}

	// Token: 0x0600289D RID: 10397 RVA: 0x00100468 File Offset: 0x000FE668
	public void UpdateNetwork()
	{
		global::BaseEntity.Flags flags = this.flags;
		foreach (global::PlayerHelicopter.Wheel wheel in this.wheels)
		{
			base.SetFlag(wheel.groundedFlag, wheel.wheelCollider.isGrounded, false, false);
		}
		if (base.HasDriver())
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (flags != this.flags)
		{
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x0600289E RID: 10398 RVA: 0x001004D0 File Offset: 0x000FE6D0
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		if (msg == "RadarLock")
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
			base.Invoke(new Action(this.ClearRadarLock), 1f);
			return;
		}
		if (msg == "RadarWarning")
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
			base.Invoke(new Action(this.ClearRadarWarning), 1f);
			return;
		}
		base.OnEntityMessage(from, msg);
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x0010054C File Offset: 0x000FE74C
	public void ClearRadarLock()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
	}

	// Token: 0x060028A0 RID: 10400 RVA: 0x0010055C File Offset: 0x000FE75C
	public void ClearRadarWarning()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
	}

	// Token: 0x060028A1 RID: 10401 RVA: 0x0010056C File Offset: 0x000FE76C
	public void UpdateCOM()
	{
		this.rigidBody.centerOfMass = this.com.localPosition;
	}

	// Token: 0x060028A2 RID: 10402 RVA: 0x00100584 File Offset: 0x000FE784
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.miniCopter = Facepunch.Pool.Get<ProtoBuf.Minicopter>();
		info.msg.miniCopter.fuelStorageID = this.engineController.FuelSystem.GetInstanceID();
		info.msg.miniCopter.fuelFraction = this.GetFuelFraction(true);
		info.msg.miniCopter.pitch = this.currentInputState.pitch;
		info.msg.miniCopter.roll = this.currentInputState.roll;
		info.msg.miniCopter.yaw = this.currentInputState.yaw;
	}

	// Token: 0x060028A3 RID: 10403 RVA: 0x00100630 File Offset: 0x000FE830
	public override void OnDied(global::HitInfo info)
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			if (mountPointInfo.mountable != null)
			{
				global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
				if (mounted)
				{
					mounted.Hurt(new global::HitInfo(info.Initiator, this, Rust.DamageType.Explosion, 1000f, base.transform.position)
					{
						Weapon = info.Weapon,
						WeaponPrefab = info.WeaponPrefab
					});
				}
			}
		}
		base.OnDied(info);
	}

	// Token: 0x060028A4 RID: 10404 RVA: 0x001006E4 File Offset: 0x000FE8E4
	public override void DoPushAction(global::BasePlayer player)
	{
		Vector3 a = Vector3Ex.Direction2D(player.transform.position, base.transform.position);
		Vector3 a2 = player.eyes.BodyForward();
		a2.y = 0.25f;
		Vector3 position = base.transform.position + a * 2f;
		float d = this.rigidBody.mass * 2f;
		this.rigidBody.AddForceAtPosition(a2 * d, position, ForceMode.Impulse);
		this.rigidBody.AddForce(Vector3.up * 3f, ForceMode.Impulse);
		this.isPushing = true;
		base.Invoke(new Action(this.DisablePushing), 0.5f);
	}

	// Token: 0x060028A5 RID: 10405 RVA: 0x001007A0 File Offset: 0x000FE9A0
	public void DisablePushing()
	{
		this.isPushing = false;
	}

	// Token: 0x060028A6 RID: 10406 RVA: 0x001007AC File Offset: 0x000FE9AC
	public override bool IsValidHomingTarget()
	{
		object obj = Interface.CallHook("CanBeHomingTargeted", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return base.IsOn();
	}

	// Token: 0x060028A7 RID: 10407 RVA: 0x001007DC File Offset: 0x000FE9DC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(6f)]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		global::BasePlayer driver = base.GetDriver();
		if (driver != null && driver != player)
		{
			return;
		}
		if (base.IsSafe() && player != this.creatorEntity)
		{
			return;
		}
		this.engineController.FuelSystem.LootFuel(player);
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x0010083C File Offset: 0x000FEA3C
	public override bool ShouldDisableTransferProtectionOnLoad(global::BasePlayer player)
	{
		return base.IsDriver(player) || !base.HasDriver();
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x00100854 File Offset: 0x000FEA54
	public override void DisableTransferProtection()
	{
		this.SwapDriverIfInactive();
		if (base.GetDriver() != null && base.IsOn())
		{
			this.SetDefaultInputState();
			this.lastPlayerInputTime = UnityEngine.Time.time;
		}
		base.DisableTransferProtection();
	}

	// Token: 0x060028AA RID: 10410 RVA: 0x0010088C File Offset: 0x000FEA8C
	private void SwapDriverIfInactive()
	{
		global::BasePlayer driver = base.GetDriver();
		if (driver == null || global::PlayerHelicopter.<SwapDriverIfInactive>g__IsPlayerActive|107_1(driver))
		{
			return;
		}
		global::BaseVehicle.MountPointInfo mountPoint = base.GetMountPoint(base.GetPlayerSeat(driver));
		if (mountPoint == null)
		{
			Debug.LogError("Helicopter driver is inactive but the driver seat was not found");
			return;
		}
		global::BasePlayer basePlayer = this.<SwapDriverIfInactive>g__FindActivePassenger|107_0();
		if (basePlayer == null)
		{
			Debug.LogError("Helicopter driver is inactive and there is no passenger we can swap in");
			return;
		}
		global::BaseVehicle.MountPointInfo mountPoint2 = base.GetMountPoint(base.GetPlayerSeat(basePlayer));
		global::BaseEntity parentEntity = basePlayer.GetParentEntity();
		Vector3 position = basePlayer.transform.position;
		Quaternion rotation = basePlayer.transform.rotation;
		driver.EnsureDismounted();
		basePlayer.EnsureDismounted();
		mountPoint.mountable.MountPlayer(basePlayer);
		if (mountPoint2 == null)
		{
			driver.SetParent(parentEntity, false, false);
			driver.MovePosition(position, true);
			driver.transform.rotation = rotation;
			driver.ServerRotation = rotation;
		}
		else
		{
			mountPoint2.mountable.MountPlayer(driver);
		}
		driver.SendNetworkUpdateImmediate();
		basePlayer.SendNetworkUpdateImmediate();
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x00100978 File Offset: 0x000FEB78
	protected override void ApplyHandbrake()
	{
		if (!this.IsGrounded() || this.rigidBody.IsSleeping())
		{
			return;
		}
		foreach (global::PlayerHelicopter.Wheel wheel in this.wheels)
		{
			wheel.wheelCollider.motorTorque = 0f;
			wheel.wheelCollider.brakeTorque = 10000f;
			this.SetWheelFrictionMultiplier(wheel.wheelCollider, 3f);
		}
		this.recentVelocities[this.recentVelIndex] = this.rigidBody.velocity.sqrMagnitude;
		int i = this.recentVelIndex + 1;
		this.recentVelIndex = i;
		this.recentVelIndex = i % this.recentVelocities.Length;
		bool flag = true;
		float[] array2 = this.recentVelocities;
		for (i = 0; i < array2.Length; i++)
		{
			if (array2[i] >= 0.05f)
			{
				flag = false;
				break;
			}
		}
		if (flag && UnityEngine.Time.time > this.lastEngineOnTime + 5f)
		{
			this.rigidBody.Sleep();
			base.Invoke(new Action(this.SleepWheels), 0.1f, 0f);
		}
	}

	// Token: 0x060028AC RID: 10412 RVA: 0x00100A8C File Offset: 0x000FEC8C
	private void TryWakeWheels()
	{
		foreach (global::PlayerHelicopter.Wheel wheel in this.wheels)
		{
			if (!wheel.wheelCollider.enabled)
			{
				wheel.wheelCollider.enabled = true;
			}
		}
	}

	// Token: 0x060028AD RID: 10413 RVA: 0x00100ACC File Offset: 0x000FECCC
	private void SleepWheels()
	{
		if (!ConVar.vehicle.disable_wheels_when_sleeping)
		{
			return;
		}
		global::PlayerHelicopter.Wheel[] array = this.wheels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].wheelCollider.enabled = false;
		}
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x00100B04 File Offset: 0x000FED04
	private void SetWheelFrictionMultiplier(WheelCollider wheel, float multiplier)
	{
		WheelFrictionCurve wheelFrictionCurve = wheel.forwardFriction;
		wheelFrictionCurve.stiffness = multiplier;
		wheel.forwardFriction = wheelFrictionCurve;
		wheelFrictionCurve = wheel.sidewaysFriction;
		wheelFrictionCurve.stiffness = multiplier;
		wheel.sidewaysFriction = wheelFrictionCurve;
	}

	// Token: 0x060028AF RID: 10415 RVA: 0x00100B40 File Offset: 0x000FED40
	public override void DoRepair(global::BasePlayer player)
	{
		if (this.IsEngineOn())
		{
			this.OnRepairFailed(player, global::PlayerHelicopter.CantRepairWithEngineOn, Array.Empty<string>());
			return;
		}
		base.DoRepair(player);
	}

	// Token: 0x060028B2 RID: 10418 RVA: 0x00100C20 File Offset: 0x000FEE20
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x00100C2C File Offset: 0x000FEE2C
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x060028B4 RID: 10420 RVA: 0x00100C38 File Offset: 0x000FEE38
	[CompilerGenerated]
	private global::BasePlayer <SwapDriverIfInactive>g__FindActivePassenger|107_0()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
		{
			if (!mountPointInfo.isDriver && !(mountPointInfo.mountable == null))
			{
				global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
				if (!(mounted == null) && global::PlayerHelicopter.<SwapDriverIfInactive>g__IsPlayerActive|107_1(mounted))
				{
					return mounted;
				}
			}
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			if (!(baseEntity == null))
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && global::PlayerHelicopter.<SwapDriverIfInactive>g__IsPlayerActive|107_1(basePlayer))
				{
					return basePlayer;
				}
			}
		}
		return null;
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x00100D28 File Offset: 0x000FEF28
	[CompilerGenerated]
	internal static bool <SwapDriverIfInactive>g__IsPlayerActive|107_1(global::BasePlayer player)
	{
		return player.IsConnected && !player.IsSleeping() && !player.IsLoadingAfterTransfer();
	}

	// Token: 0x04001618 RID: 5656
	[SerializeField]
	[Header("Player Helicopter")]
	public global::PlayerHelicopter.Wheel[] wheels;

	// Token: 0x04001619 RID: 5657
	[SerializeField]
	public Transform waterSample;

	// Token: 0x0400161A RID: 5658
	public global::PlayerHeliSounds playerHeliSounds;

	// Token: 0x0400161B RID: 5659
	[SerializeField]
	private Transform joystickPositionLeft;

	// Token: 0x0400161C RID: 5660
	[SerializeField]
	private Transform joystickPositionRight;

	// Token: 0x0400161D RID: 5661
	[SerializeField]
	private Transform passengerJoystickPositionRight;

	// Token: 0x0400161E RID: 5662
	[SerializeField]
	private Transform leftFootPosition;

	// Token: 0x0400161F RID: 5663
	[SerializeField]
	private Transform rightFootPosition;

	// Token: 0x04001620 RID: 5664
	[SerializeField]
	protected Animator animator;

	// Token: 0x04001621 RID: 5665
	[SerializeField]
	public float maxRotorSpeed = 10f;

	// Token: 0x04001622 RID: 5666
	[SerializeField]
	public float timeUntilMaxRotorSpeed = 7f;

	// Token: 0x04001623 RID: 5667
	[SerializeField]
	private Transform mainRotorBlurBone;

	// Token: 0x04001624 RID: 5668
	[SerializeField]
	private Renderer mainRotorBlurMesh;

	// Token: 0x04001625 RID: 5669
	[SerializeField]
	public float rotorBlurThreshold = 8f;

	// Token: 0x04001626 RID: 5670
	[SerializeField]
	private Transform mainRotorBladesBone;

	// Token: 0x04001627 RID: 5671
	[SerializeField]
	private Renderer[] mainRotorBladeMeshes;

	// Token: 0x04001628 RID: 5672
	[SerializeField]
	private Transform rearRotorBladesBone;

	// Token: 0x04001629 RID: 5673
	[SerializeField]
	private Renderer[] rearRotorBladeMeshes;

	// Token: 0x0400162A RID: 5674
	[SerializeField]
	private Transform rearRotorBlurBone;

	// Token: 0x0400162B RID: 5675
	[SerializeField]
	private Renderer rearRotorBlurMesh;

	// Token: 0x0400162C RID: 5676
	[SerializeField]
	public float motorForceConstant = 150f;

	// Token: 0x0400162D RID: 5677
	[SerializeField]
	public float brakeForceConstant = 500f;

	// Token: 0x0400162E RID: 5678
	[SerializeField]
	public float maxPitchAnim = 1f;

	// Token: 0x0400162F RID: 5679
	[SerializeField]
	private GameObject preventBuildingObject;

	// Token: 0x04001630 RID: 5680
	[SerializeField]
	public float maxRollAnim = 1f;

	// Token: 0x04001631 RID: 5681
	[SerializeField]
	public float maxYawAnim = 1f;

	// Token: 0x04001632 RID: 5682
	[SerializeField]
	[Header("Fuel")]
	public global::GameObjectRef fuelStoragePrefab;

	// Token: 0x04001633 RID: 5683
	[SerializeField]
	public float fuelPerSec = 0.25f;

	// Token: 0x04001634 RID: 5684
	[SerializeField]
	public float fuelGaugeMax = 100f;

	// Token: 0x04001635 RID: 5685
	[ServerVar(Help = "How long before a player helicopter loses all its health while outside")]
	public static float outsidedecayminutes = 480f;

	// Token: 0x04001636 RID: 5686
	[ServerVar(Help = "How long before a player helicopter loses all its health while indoors")]
	public static float insidedecayminutes = 2880f;

	// Token: 0x04001637 RID: 5687
	public global::VehicleEngineController<global::PlayerHelicopter> engineController;

	// Token: 0x04001638 RID: 5688
	public TimeSince timeSinceCachedFuelFraction;

	// Token: 0x04001639 RID: 5689
	public float cachedFuelFraction;

	// Token: 0x0400163A RID: 5690
	protected const global::BaseEntity.Flags WHEEL_GROUNDED_LR = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400163B RID: 5691
	protected const global::BaseEntity.Flags WHEEL_GROUNDED_RR = global::BaseEntity.Flags.Reserved2;

	// Token: 0x0400163C RID: 5692
	protected const global::BaseEntity.Flags WHEEL_GROUNDED_FRONT = global::BaseEntity.Flags.Reserved3;

	// Token: 0x0400163D RID: 5693
	protected const global::BaseEntity.Flags RADAR_WARNING_FLAG = global::BaseEntity.Flags.Reserved12;

	// Token: 0x0400163E RID: 5694
	protected const global::BaseEntity.Flags RADAR_LOCK_FLAG = global::BaseEntity.Flags.Reserved13;

	// Token: 0x0400163F RID: 5695
	protected const global::BaseEntity.Flags ENGINE_STARTING_FLAG = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04001643 RID: 5699
	public bool isPushing;

	// Token: 0x04001644 RID: 5700
	private float[] recentVelocities = new float[10];

	// Token: 0x04001645 RID: 5701
	private int recentVelIndex;

	// Token: 0x04001646 RID: 5702
	private bool cacheGrounded;

	// Token: 0x04001647 RID: 5703
	public float lastEngineOnTime;

	// Token: 0x04001648 RID: 5704
	private static readonly Translate.Phrase CantRepairWithEngineOn = new Translate.Phrase("error_cannot_repair_with_engine_on", "Cannot repair while the engine is running.");

	// Token: 0x0200026A RID: 618
	[Serializable]
	public class Wheel
	{
		// Token: 0x060028B6 RID: 10422 RVA: 0x00100D48 File Offset: 0x000FEF48
		public bool IsGrounded(global::PlayerHelicopter parent)
		{
			if (parent.isServer)
			{
				return this.wheelCollider.isGrounded;
			}
			return parent.HasFlag(this.groundedFlag);
		}

		// Token: 0x04001649 RID: 5705
		public WheelCollider wheelCollider;

		// Token: 0x0400164A RID: 5706
		public Transform visualBone;

		// Token: 0x0400164B RID: 5707
		public global::BaseEntity.Flags groundedFlag = global::BaseEntity.Flags.Reserved1;

		// Token: 0x0400164C RID: 5708
		[NonSerialized]
		public float wheelVel;

		// Token: 0x0400164D RID: 5709
		[NonSerialized]
		public Vector3 wheelRot = Vector3.zero;

		// Token: 0x0400164E RID: 5710
		public bool steering;
	}
}
