using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Modular;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000244 RID: 580
public class ModularCar : global::BaseModularVehicle, global::IVehicleLockUser, global::VehicleChassisVisuals<global::ModularCar>.IClientWheelUser, global::TakeCollisionDamage.ICanRestoreVelocity, global::CarPhysics<global::ModularCar>.ICar
{
	// Token: 0x0600260D RID: 9741 RVA: 0x000EF364 File Offset: 0x000ED564
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ModularCar.OnRpcMessage", 0))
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
			if (rpc == 1382140449U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenFuelWithKeycode ");
				}
				using (TimeWarning.New("RPC_OpenFuelWithKeycode", 0))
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
							this.RPC_OpenFuelWithKeycode(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenFuelWithKeycode", true);
					}
				}
				return true;
			}
			if (rpc == 2818660542U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TryMountWithKeycode ");
				}
				using (TimeWarning.New("RPC_TryMountWithKeycode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2818660542U, "RPC_TryMountWithKeycode", this, player, 3f, false))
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
							this.RPC_TryMountWithKeycode(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_TryMountWithKeycode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x0600260E RID: 9742 RVA: 0x000EF74C File Offset: 0x000ED94C
	public override float DriveWheelVelocity
	{
		get
		{
			if (base.isServer)
			{
				return this.carPhysics.DriveWheelVelocity;
			}
			return 0f;
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x0600260F RID: 9743 RVA: 0x000EF768 File Offset: 0x000ED968
	public float DriveWheelSlip
	{
		get
		{
			if (base.isServer)
			{
				return this.carPhysics.DriveWheelSlip;
			}
			return 0f;
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x06002610 RID: 9744 RVA: 0x000EF784 File Offset: 0x000ED984
	public float SteerAngle
	{
		get
		{
			if (base.isServer)
			{
				return this.carPhysics.SteerAngle;
			}
			return 0f;
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x06002611 RID: 9745 RVA: 0x000EF7A0 File Offset: 0x000ED9A0
	public new global::ItemDefinition AssociatedItemDef
	{
		get
		{
			return this.repair.itemTarget;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x06002612 RID: 9746 RVA: 0x000EF7B0 File Offset: 0x000ED9B0
	public float MaxSteerAngle
	{
		get
		{
			return this.carSettings.maxSteerAngle;
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x06002613 RID: 9747 RVA: 0x000EF7C0 File Offset: 0x000ED9C0
	public override bool IsLockable
	{
		get
		{
			return this.CarLock.HasALock;
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06002614 RID: 9748 RVA: 0x000EF7D0 File Offset: 0x000ED9D0
	// (set) Token: 0x06002615 RID: 9749 RVA: 0x000EF7D8 File Offset: 0x000ED9D8
	public global::ModularCarCodeLock CarLock { get; private set; }

	// Token: 0x06002616 RID: 9750 RVA: 0x000EF7E4 File Offset: 0x000ED9E4
	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(process, rootObj, name, serverside, clientside, bundling);
		this.damageShowingRenderers = base.GetComponentsInChildren<MeshRenderer>();
	}

	// Token: 0x06002617 RID: 9751 RVA: 0x000EF804 File Offset: 0x000EDA04
	public override void InitShared()
	{
		base.InitShared();
		if (this.CarLock == null)
		{
			this.CarLock = new global::ModularCarCodeLock(this, base.isServer);
		}
	}

	// Token: 0x06002618 RID: 9752 RVA: 0x000EF828 File Offset: 0x000EDA28
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this.AssociatedItemDef.condition.max;
	}

	// Token: 0x06002619 RID: 9753 RVA: 0x000EF850 File Offset: 0x000EDA50
	public override float StartHealth()
	{
		return this.AssociatedItemDef.condition.max;
	}

	// Token: 0x0600261A RID: 9754 RVA: 0x000EF864 File Offset: 0x000EDA64
	public float TotalHealth()
	{
		float num = 0f;
		for (int i = 0; i < base.AttachedModuleEntities.Count; i++)
		{
			num += base.AttachedModuleEntities[i].Health();
		}
		return num;
	}

	// Token: 0x0600261B RID: 9755 RVA: 0x000EF8A4 File Offset: 0x000EDAA4
	public float TotalMaxHealth()
	{
		float num = 0f;
		for (int i = 0; i < base.AttachedModuleEntities.Count; i++)
		{
			num += base.AttachedModuleEntities[i].MaxHealth();
		}
		return num;
	}

	// Token: 0x0600261C RID: 9756 RVA: 0x000EF8E4 File Offset: 0x000EDAE4
	public override float GetMaxForwardSpeed()
	{
		float num = this.GetMaxDriveForce() / base.TotalMass * 30f;
		return Mathf.Pow(0.9945f, num) * num;
	}

	// Token: 0x0600261D RID: 9757 RVA: 0x000EF914 File Offset: 0x000EDB14
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.modularCar != null)
		{
			this.engineController.FuelSystem.SetInstanceID(info.msg.modularCar.fuelStorageID);
			this.cachedFuelFraction = info.msg.modularCar.fuelFraction;
			bool hasALock = this.CarLock.HasALock;
			this.CarLock.Load(info);
			if (this.CarLock.HasALock != hasALock)
			{
				for (int i = 0; i < base.AttachedModuleEntities.Count; i++)
				{
					base.AttachedModuleEntities[i].RefreshConditionals(true);
				}
			}
		}
	}

	// Token: 0x0600261E RID: 9758 RVA: 0x000EF9BC File Offset: 0x000EDBBC
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old == next)
		{
			return;
		}
		this.RefreshEngineState();
	}

	// Token: 0x0600261F RID: 9759 RVA: 0x000EF9D4 File Offset: 0x000EDBD4
	public override float GetThrottleInput()
	{
		if (base.isServer)
		{
			float num = 0f;
			BufferList<global::ModularCar.DriverSeatInputs> values = this.driverSeatInputs.Values;
			for (int i = 0; i < values.Count; i++)
			{
				num += values[i].throttleInput;
			}
			return Mathf.Clamp(num, -1f, 1f);
		}
		return 0f;
	}

	// Token: 0x06002620 RID: 9760 RVA: 0x000EFA34 File Offset: 0x000EDC34
	public override float GetBrakeInput()
	{
		if (base.isServer)
		{
			float num = 0f;
			BufferList<global::ModularCar.DriverSeatInputs> values = this.driverSeatInputs.Values;
			for (int i = 0; i < values.Count; i++)
			{
				num += values[i].brakeInput;
			}
			return Mathf.Clamp01(num);
		}
		return 0f;
	}

	// Token: 0x06002621 RID: 9761 RVA: 0x000EFA88 File Offset: 0x000EDC88
	public float GetMaxDriveForce()
	{
		float num = 0f;
		for (int i = 0; i < base.AttachedModuleEntities.Count; i++)
		{
			num += base.AttachedModuleEntities[i].GetMaxDriveForce();
		}
		return this.RollOffDriveForce(num);
	}

	// Token: 0x06002622 RID: 9762 RVA: 0x000EFACC File Offset: 0x000EDCCC
	public float GetFuelFraction()
	{
		if (base.isServer)
		{
			return this.engineController.FuelSystem.GetFuelFraction();
		}
		return this.cachedFuelFraction;
	}

	// Token: 0x06002623 RID: 9763 RVA: 0x000EFAF0 File Offset: 0x000EDCF0
	public bool PlayerHasUnlockPermission(global::BasePlayer player)
	{
		return this.CarLock.HasLockPermission(player);
	}

	// Token: 0x06002624 RID: 9764 RVA: 0x000EFB00 File Offset: 0x000EDD00
	public bool KeycodeEntryBlocked(global::BasePlayer player)
	{
		return this.CarLock.CodeEntryBlocked(player);
	}

	// Token: 0x06002625 RID: 9765 RVA: 0x000EFB10 File Offset: 0x000EDD10
	public override bool PlayerCanUseThis(global::BasePlayer player, global::ModularCarCodeLock.LockType lockType)
	{
		return this.CarLock.PlayerCanUseThis(player, lockType);
	}

	// Token: 0x06002626 RID: 9766 RVA: 0x000EFB20 File Offset: 0x000EDD20
	public bool PlayerCanDestroyLock(global::BasePlayer player, global::BaseVehicleModule viaModule)
	{
		object obj = Interface.CallHook("CanDestroyLock", player, this, viaModule);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.CarLock.PlayerCanDestroyLock(viaModule);
	}

	// Token: 0x06002627 RID: 9767 RVA: 0x000EFB58 File Offset: 0x000EDD58
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return !(player == null) && (this.PlayerIsMounted(player) || (this.PlayerCanUseThis(player, global::ModularCarCodeLock.LockType.General) && !base.IsOn() && base.CanBeLooted(player)));
	}

	// Token: 0x06002628 RID: 9768 RVA: 0x000EFB90 File Offset: 0x000EDD90
	public override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && (!pusher.InSafeZone() || this.CarLock.HasLockPermission(pusher));
	}

	// Token: 0x06002629 RID: 9769 RVA: 0x000EFBB8 File Offset: 0x000EDDB8
	public bool RefreshEngineState()
	{
		if (this.lastSetEngineState == base.CurEngineState)
		{
			return false;
		}
		if (base.isServer && base.CurEngineState == global::VehicleEngineController<global::GroundVehicle>.EngineState.Off)
		{
			this.lastEngineOnTime = UnityEngine.Time.time;
		}
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			baseVehicleModule.OnEngineStateChanged(this.lastSetEngineState, base.CurEngineState);
		}
		if (base.isServer && GameInfo.HasAchievements && base.NumMounted() >= 5)
		{
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
			{
				if (mountPointInfo.mountable != null && mountPointInfo.mountable.GetMounted() != null)
				{
					mountPointInfo.mountable.GetMounted().GiveAchievement("BATTLE_BUS", false);
				}
			}
		}
		this.lastSetEngineState = base.CurEngineState;
		return true;
	}

	// Token: 0x0600262A RID: 9770 RVA: 0x000EFCDC File Offset: 0x000EDEDC
	public float RollOffDriveForce(float driveForce)
	{
		return Mathf.Pow(0.9999175f, driveForce) * driveForce;
	}

	// Token: 0x0600262B RID: 9771 RVA: 0x000EFCEC File Offset: 0x000EDEEC
	public void RefreshChassisProtectionState()
	{
		if (base.HasAnyModules)
		{
			this.baseProtection = this.immortalProtection;
			if (base.isServer)
			{
				base.SetHealth(this.MaxHealth());
				return;
			}
		}
		else
		{
			this.baseProtection = this.mortalProtection;
		}
	}

	// Token: 0x0600262C RID: 9772 RVA: 0x000EFD24 File Offset: 0x000EDF24
	public override void ModuleEntityAdded(global::BaseVehicleModule addedModule)
	{
		base.ModuleEntityAdded(addedModule);
		this.RefreshChassisProtectionState();
	}

	// Token: 0x0600262D RID: 9773 RVA: 0x000EFD34 File Offset: 0x000EDF34
	public override void ModuleEntityRemoved(global::BaseVehicleModule removedModule)
	{
		base.ModuleEntityRemoved(removedModule);
		this.RefreshChassisProtectionState();
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x0600262E RID: 9774 RVA: 0x000EFD44 File Offset: 0x000EDF44
	public override bool AlwaysAllowBradleyTargeting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x0600262F RID: 9775 RVA: 0x000EFD48 File Offset: 0x000EDF48
	public bool IsTowing
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved14);
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06002630 RID: 9776 RVA: 0x000EFD58 File Offset: 0x000EDF58
	public global::BaseEntity TowEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06002631 RID: 9777 RVA: 0x000EFD5C File Offset: 0x000EDF5C
	public Transform TowAnchor
	{
		get
		{
			return this.towingPoint;
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06002632 RID: 9778 RVA: 0x000EFD64 File Offset: 0x000EDF64
	public Rigidbody TowBody
	{
		get
		{
			return this.rigidBody;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06002633 RID: 9779 RVA: 0x000EFD6C File Offset: 0x000EDF6C
	public global::VehicleTerrainHandler.Surface OnSurface
	{
		get
		{
			if (this.serverTerrainHandler == null)
			{
				return global::VehicleTerrainHandler.Surface.Default;
			}
			return this.serverTerrainHandler.OnSurface;
		}
	}

	// Token: 0x06002634 RID: 9780 RVA: 0x000EFD84 File Offset: 0x000EDF84
	public override void ServerInit()
	{
		base.ServerInit();
		this.carPhysics = new global::CarPhysics<global::ModularCar>(this, base.transform, this.rigidBody, this.carSettings);
		this.serverTerrainHandler = new global::VehicleTerrainHandler(this);
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnPreassignedModules();
		}
		this.lastEngineOnTime = UnityEngine.Time.realtimeSinceStartup;
		global::ModularCar.allCarsList.Add(this);
		this.collisionCheckBounds = new Bounds(this.mainChassisCollider.center, new Vector3(this.mainChassisCollider.size.x - 0.5f, 0.05f, this.mainChassisCollider.size.z - 0.5f));
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.15f, 0.02f);
		base.InvokeRandomized(new Action(this.DecayTick), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06002635 RID: 9781 RVA: 0x000EFE80 File Offset: 0x000EE080
	public override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::ModularCar.allCarsList.Remove(this);
	}

	// Token: 0x06002636 RID: 9782 RVA: 0x000EFE94 File Offset: 0x000EE094
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.CarLock.PostServerLoad();
		if (this.IsDead())
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06002637 RID: 9783 RVA: 0x000EFEB8 File Offset: 0x000EE0B8
	public float GetSteerInput()
	{
		float num = 0f;
		BufferList<global::ModularCar.DriverSeatInputs> values = this.driverSeatInputs.Values;
		for (int i = 0; i < values.Count; i++)
		{
			num += values[i].steerInput;
		}
		return Mathf.Clamp(num, -1f, 1f);
	}

	// Token: 0x06002638 RID: 9784 RVA: 0x000EFF08 File Offset: 0x000EE108
	public bool GetSteerSpeedMod(float speed)
	{
		BufferList<global::ModularCar.DriverSeatInputs> values = this.driverSeatInputs.Values;
		for (int i = 0; i < values.Count; i++)
		{
			if (values[i].steerMod)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002639 RID: 9785 RVA: 0x000EFF44 File Offset: 0x000EE144
	public float GetSteerMaxMult(float speed)
	{
		return 1f;
	}

	// Token: 0x0600263A RID: 9786 RVA: 0x000EFF4C File Offset: 0x000EE14C
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("ModularCar.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			float speed = this.GetSpeed();
			this.carPhysics.FixedUpdate(UnityEngine.Time.fixedDeltaTime, speed);
			this.engineController.CheckEngineState();
			this.hurtTriggerFront.gameObject.SetActive(speed > this.hurtTriggerMinSpeed);
			this.hurtTriggerRear.gameObject.SetActive(speed < -this.hurtTriggerMinSpeed);
			this.serverTerrainHandler.FixedUpdate();
			float num = Mathf.Abs(speed);
			if (this.lastPosWasBad || num > 15f)
			{
				if (global::GamePhysics.CheckOBB(new OBB(this.mainChassisCollider.transform, this.collisionCheckBounds), 1084293377, QueryTriggerInteraction.Ignore))
				{
					this.rigidBody.position = this.lastGoodPos;
					this.rigidBody.rotation = this.lastGoodRot;
					base.transform.position = this.lastGoodPos;
					base.transform.rotation = this.lastGoodRot;
					this.rigidBody.velocity = Vector3.zero;
					this.rigidBody.angularVelocity = Vector3.zero;
					this.lastPosWasBad = true;
				}
				else
				{
					this.lastGoodPos = this.rigidBody.position;
					this.lastGoodRot = this.rigidBody.rotation;
					this.lastPosWasBad = false;
				}
			}
			else
			{
				this.lastGoodPos = this.rigidBody.position;
				this.lastGoodRot = this.rigidBody.rotation;
				this.lastPosWasBad = false;
			}
			if (base.IsMoving())
			{
				Vector3 commultiplier = this.GetCOMMultiplier();
				if (commultiplier != this.prevCOMMultiplier)
				{
					this.rigidBody.centerOfMass = Vector3.Scale(this.realLocalCOM, commultiplier);
					this.prevCOMMultiplier = commultiplier;
				}
			}
		}
	}

	// Token: 0x0600263B RID: 9787 RVA: 0x000F0130 File Offset: 0x000EE330
	protected override bool DetermineIfStationary()
	{
		Vector3 position = this.rigidBody.position;
		Quaternion rotation = this.rigidBody.rotation;
		bool result = position == this.prevPosition && rotation == this.prevRotation;
		this.prevPosition = position;
		this.prevRotation = rotation;
		return result;
	}

	// Token: 0x0600263C RID: 9788 RVA: 0x000F0180 File Offset: 0x000EE380
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		global::BaseVehicle.MountPointInfo playerSeatInfo = base.GetPlayerSeatInfo(player);
		if (playerSeatInfo == null || !playerSeatInfo.isDriver)
		{
			return;
		}
		if (!this.driverSeatInputs.Contains(playerSeatInfo.mountable))
		{
			this.driverSeatInputs.Add(playerSeatInfo.mountable, new global::ModularCar.DriverSeatInputs());
		}
		global::ModularCar.DriverSeatInputs driverSeatInputs = this.driverSeatInputs[playerSeatInfo.mountable];
		if (inputState.IsDown(global::BUTTON.FIRE_THIRD))
		{
			driverSeatInputs.steerInput += inputState.MouseDelta().x * 0.1f;
		}
		else
		{
			driverSeatInputs.steerInput = 0f;
			if (inputState.IsDown(global::BUTTON.LEFT))
			{
				driverSeatInputs.steerInput = -1f;
			}
			else if (inputState.IsDown(global::BUTTON.RIGHT))
			{
				driverSeatInputs.steerInput = 1f;
			}
		}
		driverSeatInputs.steerMod = inputState.IsDown(global::BUTTON.SPRINT);
		float num = 0f;
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			num = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			num = -1f;
		}
		driverSeatInputs.throttleInput = 0f;
		driverSeatInputs.brakeInput = 0f;
		if (this.GetSpeed() > 3f && num < -0.1f)
		{
			driverSeatInputs.throttleInput = 0f;
			driverSeatInputs.brakeInput = -num;
		}
		else
		{
			driverSeatInputs.throttleInput = num;
			driverSeatInputs.brakeInput = 0f;
		}
		for (int i = 0; i < base.NumAttachedModules; i++)
		{
			base.AttachedModuleEntities[i].PlayerServerInput(inputState, player);
		}
		if (this.engineController.IsOff && ((inputState.IsDown(global::BUTTON.FORWARD) && !inputState.WasDown(global::BUTTON.FORWARD)) || (inputState.IsDown(global::BUTTON.BACKWARD) && !inputState.WasDown(global::BUTTON.BACKWARD))))
		{
			this.engineController.TryStartEngine(player);
		}
	}

	// Token: 0x0600263D RID: 9789 RVA: 0x000F032C File Offset: 0x000EE52C
	public override void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerDismounted(player, seat);
		global::ModularCar.DriverSeatInputs driverSeatInputs;
		if (this.driverSeatInputs.TryGetValue(seat, out driverSeatInputs))
		{
			this.driverSeatInputs.Remove(seat);
		}
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			if (baseVehicleModule != null)
			{
				baseVehicleModule.OnPlayerDismountedVehicle(player);
			}
		}
		this.CarLock.CheckEnableCentralLocking();
	}

	// Token: 0x0600263E RID: 9790 RVA: 0x000F03B8 File Offset: 0x000EE5B8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.modularCar = Facepunch.Pool.Get<ProtoBuf.ModularCar>();
		info.msg.modularCar.steerAngle = this.SteerAngle;
		info.msg.modularCar.driveWheelVel = this.DriveWheelVelocity;
		info.msg.modularCar.throttleInput = this.GetThrottleInput();
		info.msg.modularCar.brakeInput = this.GetBrakeInput();
		info.msg.modularCar.fuelStorageID = this.GetFuelSystem().GetInstanceID();
		info.msg.modularCar.fuelFraction = this.GetFuelFraction();
		this.CarLock.Save(info);
	}

	// Token: 0x0600263F RID: 9791 RVA: 0x000F0474 File Offset: 0x000EE674
	public override void Hurt(global::HitInfo info)
	{
		if (!this.IsDead() && !base.IsTransferProtected() && info.damageTypes.Get(Rust.DamageType.Decay) == 0f)
		{
			this.PropagateDamageToModules(info, 0.5f / (float)base.NumAttachedModules, 0.9f / (float)base.NumAttachedModules, null);
		}
		base.Hurt(info);
	}

	// Token: 0x06002640 RID: 9792 RVA: 0x000F04D0 File Offset: 0x000EE6D0
	public void TickFuel(float fuelUsedPerSecond)
	{
		this.engineController.TickFuel(fuelUsedPerSecond);
	}

	// Token: 0x06002641 RID: 9793 RVA: 0x000F04E0 File Offset: 0x000EE6E0
	public override bool MountEligable(global::BasePlayer player)
	{
		if (!base.MountEligable(player))
		{
			return false;
		}
		global::ModularCarSeat modularCarSeat = base.GetIdealMountPointFor(player) as global::ModularCarSeat;
		return (modularCarSeat != null && modularCarSeat.associatedSeatingModule != null && !modularCarSeat.associatedSeatingModule.DoorsAreLockable) || this.PlayerCanUseThis(player, global::ModularCarCodeLock.LockType.Door);
	}

	// Token: 0x06002642 RID: 9794 RVA: 0x000F0534 File Offset: 0x000EE734
	public override bool IsComplete()
	{
		return this.HasAnyEngines() && base.HasDriverMountPoints() && !this.IsDead();
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x000F0554 File Offset: 0x000EE754
	public void DoDecayDamage(float damage)
	{
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			if (!baseVehicleModule.IsDestroyed)
			{
				baseVehicleModule.Hurt(damage, Rust.DamageType.Decay, null, true);
			}
		}
		if (!base.HasAnyModules)
		{
			base.Hurt(damage, Rust.DamageType.Decay, null, true);
		}
	}

	// Token: 0x06002644 RID: 9796 RVA: 0x000F05C8 File Offset: 0x000EE7C8
	public float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		float num = 0f;
		for (int i = 0; i < base.AttachedModuleEntities.Count; i++)
		{
			num += base.AttachedModuleEntities[i].GetAdjustedDriveForce(absSpeed, topSpeed);
		}
		return this.RollOffDriveForce(num);
	}

	// Token: 0x06002645 RID: 9797 RVA: 0x000F0610 File Offset: 0x000EE810
	public bool HasAnyEngines()
	{
		for (int i = 0; i < base.AttachedModuleEntities.Count; i++)
		{
			if (base.AttachedModuleEntities[i].HasAnEngine)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002646 RID: 9798 RVA: 0x000F064C File Offset: 0x000EE84C
	public bool HasAnyWorkingEngines()
	{
		return this.GetMaxDriveForce() > 0f;
	}

	// Token: 0x06002647 RID: 9799 RVA: 0x000F065C File Offset: 0x000EE85C
	public override bool MeetsEngineRequirements()
	{
		return this.HasAnyWorkingEngines() && base.HasDriver();
	}

	// Token: 0x06002648 RID: 9800 RVA: 0x000F0670 File Offset: 0x000EE870
	public override void OnEngineStartFailed()
	{
		bool arg = !this.HasAnyWorkingEngines() || this.engineController.IsWaterlogged();
		base.ClientRPC(global::RpcTarget.NetworkGroup("EngineStartFailed"), arg);
	}

	// Token: 0x06002649 RID: 9801 RVA: 0x000F06A8 File Offset: 0x000EE8A8
	public global::CarWheel[] GetWheels()
	{
		if (this.wheels == null)
		{
			this.wheels = new global::CarWheel[]
			{
				this.wheelFL,
				this.wheelFR,
				this.wheelRL,
				this.wheelRR
			};
		}
		return this.wheels;
	}

	// Token: 0x0600264A RID: 9802 RVA: 0x000F06E8 File Offset: 0x000EE8E8
	public float GetWheelsMidPos()
	{
		return (this.wheels[0].wheelCollider.transform.localPosition.z - this.wheels[2].wheelCollider.transform.localPosition.z) * 0.5f;
	}

	// Token: 0x0600264B RID: 9803 RVA: 0x000F0734 File Offset: 0x000EE934
	public override bool AdminFixUp(int tier)
	{
		if (!base.AdminFixUp(tier))
		{
			return false;
		}
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			baseVehicleModule.AdminFixUp(tier);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x0600264C RID: 9804 RVA: 0x000F079C File Offset: 0x000EE99C
	public override void ModuleHurt(global::BaseVehicleModule hurtModule, global::HitInfo info)
	{
		base.ModuleHurt(hurtModule, info);
		if (this.IsDead())
		{
			if (this.timeSinceDeath > 1f)
			{
				for (int i = 0; i < info.damageTypes.types.Length; i++)
				{
					this.deathDamageCounter += info.damageTypes.types[i];
				}
			}
			if (this.deathDamageCounter > 600f && !base.IsDestroyed)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.Gib);
				return;
			}
		}
		else if (hurtModule.PropagateDamage && info.damageTypes.Get(Rust.DamageType.Decay) == 0f)
		{
			this.PropagateDamageToModules(info, 0.15f, 0.4f, hurtModule);
		}
	}

	// Token: 0x0600264D RID: 9805 RVA: 0x000F0848 File Offset: 0x000EEA48
	public void PropagateDamageToModules(global::HitInfo info, float minPropagationPercent, float maxPropagationPercent, global::BaseVehicleModule ignoreModule)
	{
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			if (!(baseVehicleModule == ignoreModule) && baseVehicleModule.Health() > 0f)
			{
				if (this.IsDead())
				{
					break;
				}
				float num = UnityEngine.Random.Range(minPropagationPercent, maxPropagationPercent);
				for (int i = 0; i < info.damageTypes.types.Length; i++)
				{
					float num2 = info.damageTypes.types[i];
					if (num2 > 0f)
					{
						baseVehicleModule.AcceptPropagatedDamage(num2 * num, (Rust.DamageType)i, info.Initiator, info.UseProtection);
					}
					if (this.IsDead())
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x0600264E RID: 9806 RVA: 0x000F0914 File Offset: 0x000EEB14
	public override void ModuleReachedZeroHealth()
	{
		if (this.IsDead())
		{
			return;
		}
		bool flag = true;
		using (List<global::BaseVehicleModule>.Enumerator enumerator = base.AttachedModuleEntities.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.health > 0f)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			this.Die(null);
		}
	}

	// Token: 0x0600264F RID: 9807 RVA: 0x000F0984 File Offset: 0x000EEB84
	public override void OnDied(global::HitInfo info)
	{
		this.DismountAllPlayers();
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			baseVehicleModule.repair.enabled = false;
		}
		if (this.CarLock != null)
		{
			this.CarLock.RemoveLock();
		}
		this.timeSinceDeath = 0f;
		if (!ConVar.vehicle.carwrecks)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
			return;
		}
		if (!base.HasAnyModules)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
			return;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002650 RID: 9808 RVA: 0x000F0A2C File Offset: 0x000EEC2C
	public void RemoveLock()
	{
		this.CarLock.RemoveLock();
	}

	// Token: 0x06002651 RID: 9809 RVA: 0x000F0A3C File Offset: 0x000EEC3C
	public void RestoreVelocity(Vector3 vel)
	{
		if (this.rigidBody.velocity.sqrMagnitude < vel.sqrMagnitude)
		{
			vel.y = this.rigidBody.velocity.y;
			this.rigidBody.velocity = vel;
		}
	}

	// Token: 0x06002652 RID: 9810 RVA: 0x000F0A88 File Offset: 0x000EEC88
	public override Vector3 GetCOMMultiplier()
	{
		if (this.carPhysics == null || !this.carPhysics.IsGrounded() || !base.IsOn())
		{
			return this.airbourneCOMMultiplier;
		}
		return this.groundedCOMMultiplier;
	}

	// Token: 0x06002653 RID: 9811 RVA: 0x000F0AB8 File Offset: 0x000EECB8
	public void UpdateClients()
	{
		if (base.HasDriver())
		{
			int num = (int)((byte)((this.GetThrottleInput() + 1f) * 7f));
			byte b = (byte)(this.GetBrakeInput() * 15f);
			byte arg = (byte)(num + ((int)b << 4));
			byte arg2 = (byte)(this.GetFuelFraction() * 255f);
			base.ClientRPC(global::RpcTarget.NetworkGroup("ModularCarUpdate"), this.SteerAngle, arg, this.DriveWheelVelocity, arg2);
		}
	}

	// Token: 0x06002654 RID: 9812 RVA: 0x000F0B20 File Offset: 0x000EED20
	public void DecayTick()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		if (base.IsOn() || this.immuneToDecay)
		{
			return;
		}
		if (UnityEngine.Time.time < this.lastEngineOnTime + 600f)
		{
			return;
		}
		float num = 1f;
		if (this.IsDead())
		{
			int num2 = Mathf.Max(1, base.AttachedModuleEntities.Count);
			num /= 5f * (float)num2;
			this.DoDecayDamage(600f * num);
			return;
		}
		num /= global::ModularCar.outsidedecayminutes;
		if (!this.IsOutside())
		{
			num *= 0.1f;
		}
		float num3;
		if (!base.HasAnyModules)
		{
			num3 = this.MaxHealth();
		}
		else
		{
			num3 = base.AttachedModuleEntities.Max((global::BaseVehicleModule module) => module.MaxHealth());
		}
		this.DoDecayDamage(num3 * num);
	}

	// Token: 0x06002655 RID: 9813 RVA: 0x000F0BF4 File Offset: 0x000EEDF4
	public override void DoCollisionDamage(global::BaseEntity hitEntity, float damage)
	{
		if (hitEntity == null)
		{
			return;
		}
		global::BaseVehicleModule baseVehicleModule = hitEntity as global::BaseVehicleModule;
		if (baseVehicleModule != null)
		{
			baseVehicleModule.Hurt(damage, Rust.DamageType.Collision, this, false);
			return;
		}
		if (hitEntity == this)
		{
			if (!base.HasAnyModules)
			{
				base.Hurt(damage, Rust.DamageType.Collision, this, false);
				return;
			}
			float amount = damage / (float)base.NumAttachedModules;
			foreach (global::BaseVehicleModule baseVehicleModule2 in base.AttachedModuleEntities)
			{
				baseVehicleModule2.AcceptPropagatedDamage(amount, Rust.DamageType.Collision, this, false);
			}
		}
	}

	// Token: 0x06002656 RID: 9814 RVA: 0x000F0C90 File Offset: 0x000EEE90
	public void SpawnPreassignedModules()
	{
		if (!this.spawnSettings.useSpawnSettings)
		{
			return;
		}
		if (this.spawnSettings.configurationOptions.IsNullOrEmpty<global::ModularCarPresetConfig>())
		{
			return;
		}
		global::ModularCarPresetConfig modularCarPresetConfig = this.spawnSettings.configurationOptions[UnityEngine.Random.Range(0, this.spawnSettings.configurationOptions.Length)];
		if (Interface.CallHook("OnVehicleModulesAssign", this, modularCarPresetConfig.socketItemDefs) != null)
		{
			return;
		}
		for (int i = 0; i < modularCarPresetConfig.socketItemDefs.Length; i++)
		{
			Rust.Modular.ItemModVehicleModule itemModVehicleModule = modularCarPresetConfig.socketItemDefs[i];
			if (itemModVehicleModule != null && base.Inventory.SocketsAreFree(i, itemModVehicleModule.socketsTaken, null))
			{
				global::Item item = global::ItemManager.Create(itemModVehicleModule.GetComponent<global::ItemDefinition>(), 1, 0UL, true);
				float num = UnityEngine.Random.Range(this.spawnSettings.minStartHealthPercent, this.spawnSettings.maxStartHealthPercent);
				item.condition = item.maxCondition * num;
				if (!base.TryAddModule(item))
				{
					item.Remove(0f);
				}
			}
		}
		Interface.CallHook("OnVehicleModulesAssigned", this, modularCarPresetConfig.socketItemDefs);
		base.Invoke(new Action(this.HandleAdminBonus), 0f);
	}

	// Token: 0x06002657 RID: 9815 RVA: 0x000F0DAC File Offset: 0x000EEFAC
	public void HandleAdminBonus()
	{
		switch (this.spawnSettings.adminBonus)
		{
		case global::ModularCar.SpawnSettings.AdminBonus.T1PlusFuel:
			this.AdminFixUp(1);
			return;
		case global::ModularCar.SpawnSettings.AdminBonus.T2PlusFuel:
			this.AdminFixUp(2);
			return;
		case global::ModularCar.SpawnSettings.AdminBonus.T3PlusFuel:
			this.AdminFixUp(3);
			return;
		default:
			return;
		}
	}

	// Token: 0x06002658 RID: 9816 RVA: 0x000F0DF4 File Offset: 0x000EEFF4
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

	// Token: 0x06002659 RID: 9817 RVA: 0x000F0E28 File Offset: 0x000EF028
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuelWithKeycode(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string codeEntered = msg.read.String(256, false);
		if (!this.CarLock.TryOpenWithCode(player, codeEntered))
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("CodeEntryFailed"));
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		this.GetFuelSystem().LootFuel(player);
	}

	// Token: 0x0600265A RID: 9818 RVA: 0x000F0E90 File Offset: 0x000EF090
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_TryMountWithKeycode(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string codeEntered = msg.read.String(256, false);
		if (this.CarLock.TryOpenWithCode(player, codeEntered))
		{
			base.WantsMount(player);
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CodeEntryFailed"));
	}

	// Token: 0x0600265B RID: 9819 RVA: 0x000F0EE8 File Offset: 0x000EF0E8
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		base.ScaleDamageForPlayer(player, info);
		foreach (global::BaseVehicleModule baseVehicleModule in base.AttachedModuleEntities)
		{
			if (baseVehicleModule.HasSeating)
			{
				global::VehicleModuleSeating vehicleModuleSeating = baseVehicleModule as global::VehicleModuleSeating;
				if (vehicleModuleSeating != null && vehicleModuleSeating.IsOnThisModule(player))
				{
					baseVehicleModule.ScaleDamageForPlayer(player, info);
				}
			}
		}
	}

	// Token: 0x04001442 RID: 5186
	[Header("Modular Car")]
	public global::ModularCarChassisVisuals chassisVisuals;

	// Token: 0x04001443 RID: 5187
	public global::VisualCarWheel wheelFL;

	// Token: 0x04001444 RID: 5188
	public global::VisualCarWheel wheelFR;

	// Token: 0x04001445 RID: 5189
	public global::VisualCarWheel wheelRL;

	// Token: 0x04001446 RID: 5190
	public global::VisualCarWheel wheelRR;

	// Token: 0x04001447 RID: 5191
	[SerializeField]
	public global::CarSettings carSettings;

	// Token: 0x04001448 RID: 5192
	[SerializeField]
	public float hurtTriggerMinSpeed = 1f;

	// Token: 0x04001449 RID: 5193
	[SerializeField]
	public global::TriggerHurtNotChild hurtTriggerFront;

	// Token: 0x0400144A RID: 5194
	[SerializeField]
	public global::TriggerHurtNotChild hurtTriggerRear;

	// Token: 0x0400144B RID: 5195
	[SerializeField]
	public global::ProtectionProperties immortalProtection;

	// Token: 0x0400144C RID: 5196
	[SerializeField]
	public global::ProtectionProperties mortalProtection;

	// Token: 0x0400144D RID: 5197
	[SerializeField]
	private BoxCollider mainChassisCollider;

	// Token: 0x0400144E RID: 5198
	[SerializeField]
	[Header("Towing")]
	private global::TriggerTowing towingTrigger;

	// Token: 0x0400144F RID: 5199
	[SerializeField]
	private Transform towingPoint;

	// Token: 0x04001450 RID: 5200
	[SerializeField]
	public global::ModularCar.SpawnSettings spawnSettings;

	// Token: 0x04001451 RID: 5201
	[SerializeField]
	[HideInInspector]
	public MeshRenderer[] damageShowingRenderers;

	// Token: 0x04001452 RID: 5202
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population = 3f;

	// Token: 0x04001453 RID: 5203
	[ServerVar(Help = "How many minutes before a ModularCar loses all its health while outside")]
	public static float outsidedecayminutes = 864f;

	// Token: 0x04001454 RID: 5204
	public const global::BUTTON RapidSteerButton = global::BUTTON.SPRINT;

	// Token: 0x04001456 RID: 5206
	public global::VehicleEngineController<global::GroundVehicle>.EngineState lastSetEngineState;

	// Token: 0x04001457 RID: 5207
	public float cachedFuelFraction;

	// Token: 0x04001458 RID: 5208
	public static HashSet<global::ModularCar> allCarsList = new HashSet<global::ModularCar>();

	// Token: 0x04001459 RID: 5209
	public readonly ListDictionary<global::BaseMountable, global::ModularCar.DriverSeatInputs> driverSeatInputs = new ListDictionary<global::BaseMountable, global::ModularCar.DriverSeatInputs>();

	// Token: 0x0400145A RID: 5210
	public global::CarPhysics<global::ModularCar> carPhysics;

	// Token: 0x0400145B RID: 5211
	public global::VehicleTerrainHandler serverTerrainHandler;

	// Token: 0x0400145C RID: 5212
	private global::CarWheel[] wheels;

	// Token: 0x0400145D RID: 5213
	public float lastEngineOnTime;

	// Token: 0x0400145E RID: 5214
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x0400145F RID: 5215
	private const float INSIDE_DECAY_MULTIPLIER = 0.1f;

	// Token: 0x04001460 RID: 5216
	private const float CORPSE_DECAY_MINUTES = 5f;

	// Token: 0x04001461 RID: 5217
	public Vector3 prevPosition;

	// Token: 0x04001462 RID: 5218
	public Quaternion prevRotation;

	// Token: 0x04001463 RID: 5219
	private Bounds collisionCheckBounds;

	// Token: 0x04001464 RID: 5220
	private Vector3 lastGoodPos;

	// Token: 0x04001465 RID: 5221
	private Quaternion lastGoodRot;

	// Token: 0x04001466 RID: 5222
	private bool lastPosWasBad;

	// Token: 0x04001467 RID: 5223
	public float deathDamageCounter;

	// Token: 0x04001468 RID: 5224
	private const float DAMAGE_TO_GIB = 600f;

	// Token: 0x04001469 RID: 5225
	public TimeSince timeSinceDeath;

	// Token: 0x0400146A RID: 5226
	private const float IMMUNE_TIME = 1f;

	// Token: 0x0400146B RID: 5227
	public readonly Vector3 groundedCOMMultiplier = new Vector3(0.25f, 0.3f, 0.25f);

	// Token: 0x0400146C RID: 5228
	public readonly Vector3 airbourneCOMMultiplier = new Vector3(0.25f, 0.75f, 0.25f);

	// Token: 0x0400146D RID: 5229
	public Vector3 prevCOMMultiplier;

	// Token: 0x02000245 RID: 581
	[Serializable]
	public class SpawnSettings
	{
		// Token: 0x0400146E RID: 5230
		[Tooltip("Must be true to use any of these settings.")]
		public bool useSpawnSettings;

		// Token: 0x0400146F RID: 5231
		[Tooltip("Specify a list of possible module configurations that'll automatically spawn with this vehicle.")]
		public global::ModularCarPresetConfig[] configurationOptions;

		// Token: 0x04001470 RID: 5232
		[Tooltip("Min health % at spawn for any modules that spawn with this chassis.")]
		public float minStartHealthPercent = 0.15f;

		// Token: 0x04001471 RID: 5233
		[Tooltip("Max health  % at spawn for any modules that spawn with this chassis.")]
		public float maxStartHealthPercent = 0.5f;

		// Token: 0x04001472 RID: 5234
		public global::ModularCar.SpawnSettings.AdminBonus adminBonus;

		// Token: 0x02000246 RID: 582
		public enum AdminBonus
		{
			// Token: 0x04001474 RID: 5236
			None,
			// Token: 0x04001475 RID: 5237
			T1PlusFuel,
			// Token: 0x04001476 RID: 5238
			T2PlusFuel,
			// Token: 0x04001477 RID: 5239
			T3PlusFuel
		}
	}

	// Token: 0x02000247 RID: 583
	private class DriverSeatInputs
	{
		// Token: 0x04001478 RID: 5240
		public float steerInput;

		// Token: 0x04001479 RID: 5241
		public bool steerMod;

		// Token: 0x0400147A RID: 5242
		public float brakeInput;

		// Token: 0x0400147B RID: 5243
		public float throttleInput;
	}
}
