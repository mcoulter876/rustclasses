using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000153 RID: 339
public class BatteringRam : global::BaseSiegeWeapon, global::IEngineControllerUser, IEntity, global::VehicleChassisVisuals<global::BatteringRam>.IClientWheelUser
{
	// Token: 0x06001A0D RID: 6669 RVA: 0x0009C3E4 File Offset: 0x0009A5E4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BatteringRam.OnRpcMessage", 0))
		{
			if (rpc == 3999508679U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_CloseDoor ");
				}
				using (TimeWarning.New("RPC_CloseDoor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3999508679U, "RPC_CloseDoor", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3999508679U, "RPC_CloseDoor", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_CloseDoor(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_CloseDoor", true);
					}
				}
				return true;
			}
			if (rpc == 3314360565U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenDoor ");
				}
				using (TimeWarning.New("RPC_OpenDoor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3314360565U, "RPC_OpenDoor", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3314360565U, "RPC_OpenDoor", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenDoor(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenDoor", true);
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
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenFuel(msg2);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_OpenFuel", true);
					}
				}
				return true;
			}
			if (rpc == 2422512421U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_WantsAttack ");
				}
				using (TimeWarning.New("SERVER_WantsAttack", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2422512421U, "SERVER_WantsAttack", this, player, 3f, false))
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
							this.SERVER_WantsAttack(msg3);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SERVER_WantsAttack", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x0009C9B8 File Offset: 0x0009ABB8
	public bool HasDoor()
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved15);
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06001A0F RID: 6671 RVA: 0x0009C9C8 File Offset: 0x0009ABC8
	private bool EngineIsOn
	{
		get
		{
			return base.CurEngineState == global::VehicleEngineController<global::GroundVehicle>.EngineState.On;
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06001A10 RID: 6672 RVA: 0x0009C9D4 File Offset: 0x0009ABD4
	private global::BatteringRamHead Head
	{
		get
		{
			if (this._head == null)
			{
				this._head = this.GetHead();
			}
			return this._head;
		}
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x0009C9F8 File Offset: 0x0009ABF8
	public global::BatteringRamHead GetHead()
	{
		global::BatteringRamHead batteringRamHead = this.headRef.Get(base.isServer);
		if (batteringRamHead.IsValid())
		{
			return batteringRamHead;
		}
		return null;
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x0009CA24 File Offset: 0x0009AC24
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (child.prefabID == this.headPrefab.GetEntity().prefabID)
		{
			global::BatteringRamHead batteringRamHead = (global::BatteringRamHead)child;
			this.headRef.Set(batteringRamHead);
			batteringRamHead.batteringRamOwner = this;
		}
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x0009CA6C File Offset: 0x0009AC6C
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (this.steeringWheel != null)
		{
			this.steerAngle = this.steeringWheel.localEulerAngles;
		}
		if (this.fuelGauge != null)
		{
			this.fuelAngle = this.fuelGauge.localEulerAngles;
		}
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x0009CAC8 File Offset: 0x0009ACC8
	public bool CanAttack()
	{
		return base.IsOn() && !base.HasFlag(global::BaseEntity.Flags.Busy) && !base.HasFlag(global::BaseEntity.Flags.Broken);
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x0009CAF0 File Offset: 0x0009ACF0
	public float GetFuelFraction()
	{
		if (base.isServer)
		{
			return this.engineController.FuelSystem.GetFuelFraction();
		}
		return this.cachedFuelFraction;
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x0009CB14 File Offset: 0x0009AD14
	public override float AntiHackVelocity()
	{
		return Mathf.Max(this.GetMaxForwardSpeed() * 1.2f, 30f);
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06001A17 RID: 6679 RVA: 0x0009CB2C File Offset: 0x0009AD2C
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

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06001A18 RID: 6680 RVA: 0x0009CB48 File Offset: 0x0009AD48
	public override float SteerAngle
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

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06001A19 RID: 6681 RVA: 0x0009CB64 File Offset: 0x0009AD64
	public override float MaxSteerAngle
	{
		get
		{
			if (base.isServer)
			{
				return this.carSettings.maxSteerAngle;
			}
			return 0f;
		}
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x0009CB80 File Offset: 0x0009AD80
	public override float GetThrottleInput()
	{
		if (base.isServer)
		{
			return Mathf.Clamp(this.throttleInput, -1f, 1f);
		}
		return 0f;
	}

	// Token: 0x06001A1B RID: 6683 RVA: 0x0009CBA8 File Offset: 0x0009ADA8
	public override float GetBrakeInput()
	{
		if (base.isServer)
		{
			return this.brakeInput;
		}
		return 0f;
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x0009CBC0 File Offset: 0x0009ADC0
	public override float GetSteerInput()
	{
		if (base.isServer)
		{
			return Mathf.Clamp(this.steerInput, -1f, 1f);
		}
		return 0f;
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x0009CBE8 File Offset: 0x0009ADE8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.batteringRam = Facepunch.Pool.Get<ProtoBuf.BatteringRam>();
		info.msg.batteringRam.fuelStorageID = this.GetFuelSystem().GetInstanceID();
		info.msg.batteringRam.headID = this.headRef.uid;
		info.msg.batteringRam.steerInput = this.GetSteerInput();
		info.msg.batteringRam.driveWheelVel = this.DriveWheelVelocity;
		info.msg.batteringRam.throttleInput = this.GetThrottleInput();
		info.msg.batteringRam.brakeInput = this.GetBrakeInput();
		info.msg.batteringRam.fuelFraction = this.GetFuelFraction();
		if (this.HasDoor())
		{
			info.msg.batteringRam.doorAngle = this.DoorAngle;
		}
		info.msg.batteringRam.time = this.GetNetworkTime();
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x0009CCE4 File Offset: 0x0009AEE4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.batteringRam != null)
		{
			this.engineController.FuelSystem.SetInstanceID(info.msg.batteringRam.fuelStorageID);
			this.headRef.uid = info.msg.batteringRam.headID;
			this.cachedFuelFraction = info.msg.batteringRam.fuelFraction;
		}
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x0009CD58 File Offset: 0x0009AF58
	public override bool IsWaterlogged()
	{
		bool result = false;
		if (base.isServer)
		{
			result = this.engineController.IsWaterlogged();
		}
		return result;
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06001A20 RID: 6688 RVA: 0x0009CD7C File Offset: 0x0009AF7C
	public float DoorAngle
	{
		get
		{
			if (base.isServer)
			{
				return this.doorPhysicsHinge.localEulerAngles.x;
			}
			return 0f;
		}
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x0009CD9C File Offset: 0x0009AF9C
	private bool CanOpenDoor()
	{
		return this.HasDoor() && !this.IsDoorBusy() && !this.IsDoorOpen();
	}

	// Token: 0x06001A22 RID: 6690 RVA: 0x0009CDBC File Offset: 0x0009AFBC
	private bool CanCloseDoor()
	{
		return this.HasDoor() && !this.IsDoorBusy() && this.IsDoorOpen();
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x0009CDD8 File Offset: 0x0009AFD8
	public bool IsDoorOpen()
	{
		return base.HasFlag(global::BaseEntity.Flags.Unused23);
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x0009CDE8 File Offset: 0x0009AFE8
	private bool IsDoorBusy()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved14);
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x0009CDF8 File Offset: 0x0009AFF8
	private void DisableDoor()
	{
		this.doorTransform.SetActive(false);
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x0009CE08 File Offset: 0x0009B008
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	protected void RPC_OpenDoor(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract(true))
		{
			return;
		}
		if (!this.CanOpenDoor())
		{
			return;
		}
		if (Interface.CallHook("OnSiegeWeaponDoorOpen", this, rpc.player) != null)
		{
			return;
		}
		this.OpenDoor();
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x0009CE40 File Offset: 0x0009B040
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	protected void RPC_CloseDoor(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract(true))
		{
			return;
		}
		if (!this.CanCloseDoor())
		{
			return;
		}
		if (Interface.CallHook("OnSiegeWeaponDoorClose", this, rpc.player) != null)
		{
			return;
		}
		this.CloseDoor();
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x0009CE78 File Offset: 0x0009B078
	private void OpenDoor()
	{
		this.doorRigidBody.mass = 100f;
		this.doorRigidBody.AddForceAtPosition(-base.transform.up * this.rigidBody.mass * 1.5f, base.transform.position + Vector3.up * 2f, ForceMode.Impulse);
		base.SetFlag(global::BaseEntity.Flags.Unused23, true, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
		this.doorJoint.useSpring = false;
		this.lastDoorMovingTime = 0f;
		if (base.IsInvokingFixedTime(new Action(this.MoveToNormalBreakForce)))
		{
			base.CancelInvokeFixedTime(new Action(this.MoveToNormalBreakForce));
		}
		base.InvokeRepeatingFixedTime(new Action(this.MoveToNormalBreakForce));
		this.OnDoorOpening();
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x0009CF60 File Offset: 0x0009B160
	private void CloseDoor()
	{
		base.SetFlag(global::BaseEntity.Flags.Unused23, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
		this.doorJoint.useSpring = true;
		JointSpring spring = this.doorJoint.spring;
		spring.targetPosition = 0f;
		this.doorJoint.spring = spring;
		this.lastDoorMovingTime = 0f;
		this.carPhysics.lastMovingTime = UnityEngine.Time.time;
		this.OnDoorClosing();
	}

	// Token: 0x06001A2A RID: 6698 RVA: 0x0009CFE0 File Offset: 0x0009B1E0
	private void DoorBusyTick()
	{
		if (Mathf.Abs(this.doorRigidBody.angularVelocity.magnitude) > 1f || Mathf.Abs(this.doorRigidBody.velocity.magnitude) > 1f)
		{
			this.lastDoorMovingTime = 0f;
		}
		if (this.lastDoorMovingTime > 3f && this.IsDoorOpen())
		{
			this.OnDoorOpened();
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		}
		if (this.IsDoorOpen())
		{
			if (this.carPhysics.IsWheelGrounded(6) || this.carPhysics.IsWheelGrounded(7))
			{
				this.OnDoorOpened();
				base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
				return;
			}
		}
		else if (Mathf.Abs(this.doorPhysicsHinge.localRotation.eulerAngles.x - 90f) <= 1f)
		{
			this.OnDoorClosed();
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		}
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x0009D0E0 File Offset: 0x0009B2E0
	private void OnDoorOpening()
	{
		global::Effect.server.Run(this.openEffect.resourcePath, this, 0U, this.doorTransform.localPosition, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x0009D114 File Offset: 0x0009B314
	private void OnDoorClosing()
	{
		global::Effect.server.Run(this.closeEffect.resourcePath, this, 0U, this.doorTransform.localPosition, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		this.carPhysics.lastMovingTime = UnityEngine.Time.time;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x0009D158 File Offset: 0x0009B358
	private void OnDoorClosed()
	{
		this.doorRigidBody.mass = 1000f;
		this.doorJoint.breakForce = this.idealBreakingForce * 4f;
		this.doorJoint.breakTorque = this.idealBreakingForce * 4f;
		global::Effect.server.Run(this.closeEndEffect.resourcePath, this, 0U, this.doorTransform.localPosition, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x0009D1CC File Offset: 0x0009B3CC
	private void OnDoorOpened()
	{
		global::Effect.server.Run(this.openBounceEffect.resourcePath, this, 0U, this.doorTransform.localPosition, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x0009D200 File Offset: 0x0009B400
	private void MoveToNormalBreakForce()
	{
		if (this.doorJoint == null || Mathf.Approximately(this.doorJoint.breakForce, this.idealBreakingForce))
		{
			base.CancelInvokeFixedTime(new Action(this.MoveToNormalBreakForce));
			return;
		}
		float num = Mathf.Lerp(this.doorJoint.breakForce, this.idealBreakingForce, UnityEngine.Time.fixedDeltaTime * 10f);
		this.doorJoint.breakForce = num;
		this.doorJoint.breakTorque = num;
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x0009D280 File Offset: 0x0009B480
	private void SpawnDoorGib()
	{
		base.CancelInvokeFixedTime(new Action(this.MoveToNormalBreakForce));
		global::ServerGib serverGib = global::GameManager.server.CreateEntity(this.doorServerGib.resourcePath, this.doorTransform.position, this.doorTransform.rotation, true) as global::ServerGib;
		serverGib.Spawn();
		Rigidbody component = serverGib.GetComponent<Rigidbody>();
		component.velocity = this.doorRigidBody.velocity;
		component.angularVelocity = this.doorRigidBody.angularVelocity;
		component.WakeUp();
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x0009D304 File Offset: 0x0009B504
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.1f, 0.01f);
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x0009D330 File Offset: 0x0009B530
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		if (!this.HasDoor())
		{
			this.DisableDoor();
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Unused23))
		{
			this.OpenDoor();
		}
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x0009D368 File Offset: 0x0009B568
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (!base.IsDriver(player))
		{
			return;
		}
		this.throttleInput = 0f;
		this.brakeInput = 0f;
		if (this.engineController.IsOff)
		{
			if ((inputState.IsDown(global::BUTTON.FORWARD) && !inputState.WasDown(global::BUTTON.FORWARD)) || (inputState.IsDown(global::BUTTON.BACKWARD) && !inputState.WasDown(global::BUTTON.BACKWARD)))
			{
				this.engineController.TryStartEngine(player);
				return;
			}
		}
		else if (this.engineController.IsOn)
		{
			float num = 0f;
			if (inputState.IsDown(global::BUTTON.FORWARD))
			{
				num = 1f;
			}
			else if (inputState.IsDown(global::BUTTON.BACKWARD))
			{
				num = -1f;
			}
			if (this.GetSpeed() > 1f && num < -0.1f)
			{
				this.throttleInput = 0f;
				this.brakeInput = -num;
			}
			else
			{
				this.throttleInput = num;
				this.brakeInput = 0f;
			}
			this.steerInput = 0f;
			if (inputState.IsDown(global::BUTTON.LEFT))
			{
				this.steerInput = -1f;
				return;
			}
			if (inputState.IsDown(global::BUTTON.RIGHT))
			{
				this.steerInput = 1f;
			}
		}
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x0009D488 File Offset: 0x0009B688
	protected override void ServerFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.ServerFlagsChanged(old, next);
		if (base.isServer)
		{
			if (base.CurEngineState == global::VehicleEngineController<global::GroundVehicle>.EngineState.Off)
			{
				base.RefreshLastUseTime();
			}
			if (!old.HasFlag(global::BaseEntity.Flags.Reserved14) && next.HasFlag(global::BaseEntity.Flags.Reserved14))
			{
				base.InvokeRepeatingFixedTime(new Action(this.DoorBusyTick));
				return;
			}
			if (old.HasFlag(global::BaseEntity.Flags.Reserved14) && !next.HasFlag(global::BaseEntity.Flags.Reserved14))
			{
				base.CancelInvokeFixedTime(new Action(this.DoorBusyTick));
			}
		}
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x0009D538 File Offset: 0x0009B738
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		base.OnHealthChanged(oldvalue, newvalue);
		this.UpdateDamageFlags();
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x0009D548 File Offset: 0x0009B748
	private void UpdateDamageFlags()
	{
		float healthFraction = base.healthFraction;
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		if (healthFraction <= 0.25f)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
			return;
		}
		if (healthFraction <= 0.5f)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, true);
			return;
		}
		if (healthFraction <= 0.75f)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		}
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x0009D5CC File Offset: 0x0009B7CC
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_WantsAttack(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		global::BasePlayer driver = base.GetDriver();
		if (driver == null || player == null || driver != player)
		{
			return;
		}
		if (!this.CanAttack())
		{
			return;
		}
		if (driver.InSafeZone())
		{
			return;
		}
		if (Interface.CallHook("OnSiegeWeaponFire", this, player) != null)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_Attack"));
		base.Invoke(delegate()
		{
			this.ScanEntities(driver);
		}, 2f);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(delegate()
		{
			this.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		}, this.timeBetweenFire);
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x0009D694 File Offset: 0x0009B894
	private void ScanEntities(global::BasePlayer driver)
	{
		List<global::BaseEntity> entities = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(this.damagePoint.position, 1f, entities, 1210286337, QueryTriggerInteraction.Ignore);
		this.FilterEntities(entities, driver, this.damagePoint.position);
		bool flag = entities.Count != 0;
		if (!flag)
		{
			List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
			global::GamePhysics.OverlapSphere(this.damagePoint.position, 1f, list, 1210286337, QueryTriggerInteraction.Ignore);
			foreach (Collider collider in list)
			{
				global::BaseEntity baseEntity = collider.ToBaseEntity(false);
				if (!(baseEntity != null) || (!baseEntity.isClient && !(baseEntity == this) && !(baseEntity == this.Head)))
				{
					flag = true;
				}
			}
			Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		}
		bool arg = flag && this.Head.health - (float)this.headDamagePerHit <= this.Head.brokenHealthThreshold;
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_AttackResult"), flag, arg);
		base.Invoke(delegate()
		{
			this.OnRamImpact(driver, entities);
		}, 0.5f);
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x0009D800 File Offset: 0x0009BA00
	private void FilterEntities(List<global::BaseEntity> entityList, global::BasePlayer driver, Vector3 pos)
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		for (int i = 0; i < entityList.Count; i++)
		{
			global::BaseEntity baseEntity = entityList[i];
			if (baseEntity.isServer && !list.Contains(baseEntity) && (!(driver != null) || !(baseEntity == driver)) && !(baseEntity == this) && !(baseEntity == this.Head) && baseEntity.IsVisible(pos, float.PositiveInfinity))
			{
				list.Add(baseEntity);
			}
		}
		entityList.Clear();
		entityList.AddRange(list);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x0009D890 File Offset: 0x0009BA90
	private void OnRamImpact(global::BasePlayer driver, List<global::BaseEntity> entities)
	{
		if (entities.Count != 0)
		{
			this.DamageEntities(entities, driver, this.damageTypes, this.damagePoint.position);
			this.Head.TakeDamage((float)this.headDamagePerHit);
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref entities);
		global::GameObjectRef ramImpactEffect = this.GetRamImpactEffect();
		if (ramImpactEffect != null && ramImpactEffect.isValid)
		{
			global::Effect.server.Run(ramImpactEffect.resourcePath, this.damagePoint.position, -this.damagePoint.forward, null, true, null, 0, global::Effect.Type.Generic);
		}
		if (this.hitEffect != null && this.hitEffect.isValid)
		{
			global::Effect.server.Run(this.hitEffect.resourcePath, this, 0U, Vector3.zero, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
		global::SeismicSensor.Notify(this.damagePoint.position, 2);
		this.AttackRecoilPush();
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x0009D964 File Offset: 0x0009BB64
	private void DamageEntities(List<global::BaseEntity> entityList, global::BaseEntity attackingPlayer, List<Rust.DamageTypeEntry> damages, Vector3 hitPos)
	{
		for (int i = 0; i < entityList.Count; i++)
		{
			global::BaseEntity baseEntity = entityList[i];
			global::BuildingBlock buildingBlock = baseEntity as global::BuildingBlock;
			if (buildingBlock == null || buildingBlock.grade <= (global::BuildingGrade.Enum)global::BatteringRam.maxBuildingBlockGrade)
			{
				global::HitInfo hitInfo = new global::HitInfo();
				hitInfo.Initiator = attackingPlayer;
				hitInfo.WeaponPrefab = base.LookupPrefab();
				hitInfo.damageTypes.Add(damages);
				hitInfo.PointStart = hitPos;
				Vector3 b = baseEntity.ClosestPoint(hitPos);
				hitInfo.HitPositionWorld = baseEntity.ClosestPoint(hitPos);
				hitInfo.HitNormalWorld = (hitPos - b).normalized;
				hitInfo.PointEnd = hitInfo.HitPositionWorld;
				baseEntity.OnAttacked(hitInfo);
				global::BaseVehicle baseVehicle = baseEntity as global::BaseVehicle;
				if (baseVehicle != null)
				{
					global::BaseVehicleModule baseVehicleModule = baseEntity as global::BaseVehicleModule;
					if (baseVehicleModule != null)
					{
						baseVehicle = baseVehicleModule.Vehicle;
					}
					baseVehicle.rigidBody.AddForceAtPosition(this.damagePoint.forward * 1000f, hitInfo.HitPositionWorld, ForceMode.Impulse);
					baseVehicle.TryShowCollisionFX(hitInfo.HitPositionWorld);
				}
			}
		}
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x0009DA70 File Offset: 0x0009BC70
	private global::GameObjectRef GetRamImpactEffect()
	{
		RaycastHit hit;
		global::GamePhysics.Trace(new Ray(this.damagePoint.position, this.damagePoint.forward), 1f, out hit, 0.2f, 1210286337, QueryTriggerInteraction.UseGlobal, null);
		if (hit.GetCollider() != null)
		{
			uint search = global::StringPool.Get((hit.GetCollider().sharedMaterial != null) ? hit.GetCollider().sharedMaterial.GetName() : "generic");
			global::BatteringRam.ImpactEffect impactEffect = this.impactEffects.FindWith((global::BatteringRam.ImpactEffect x) => global::StringPool.Get(x.materialName), search, null);
			if (impactEffect.prefab == null || string.IsNullOrEmpty(impactEffect.prefab.resourcePath))
			{
				impactEffect.prefab = this.defaultRamImpactEffect;
			}
			return impactEffect.prefab;
		}
		return null;
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x0009DB50 File Offset: 0x0009BD50
	public void AttackRecoilPush()
	{
		if (this.rigidBody == null)
		{
			return;
		}
		if (this.rigidBody.IsSleeping())
		{
			this.rigidBody.WakeUp();
		}
		Vector3 normalized = Vector3.ProjectOnPlane(base.transform.forward, base.transform.up).normalized;
		this.rigidBody.AddForce(normalized * this.rigidBody.mass * 1f, ForceMode.Impulse);
		this.rigidBody.AddForceAtPosition(Vector3.up * this.rigidBody.mass * 2.3f, this.centreOfMassTransform.position + base.transform.forward * 1f, ForceMode.Impulse);
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x0009DC20 File Offset: 0x0009BE20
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
		global::IFuelSystem fuelSystem = this.GetFuelSystem();
		if (fuelSystem == null)
		{
			return;
		}
		fuelSystem.LootFuel(player);
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x0009DC5C File Offset: 0x0009BE5C
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && (!this.AnyMounted() || this.PlayerIsMounted(player));
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x0009DC7C File Offset: 0x0009BE7C
	public override void VehicleFixedUpdate()
	{
		base.VehicleFixedUpdate();
		float speed = this.GetSpeed();
		this.carPhysics.FixedUpdate(UnityEngine.Time.fixedDeltaTime, speed);
		this.engineController.CheckEngineState();
		if (!base.HasDriver() || !base.IsOn())
		{
			this.throttleInput = 0f;
			this.steerInput = 0f;
		}
		if (this.doorJoint == null && !base.HasFlag(global::BaseEntity.Flags.Reserved15))
		{
			base.SetFlag(global::BaseEntity.Flags.Unused23, false, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved15, true, false, true);
			this.SpawnDoorGib();
		}
		if (this.doorRigidBody != null)
		{
			if (this.rigidBody.isKinematic != this.doorRigidBody.isKinematic)
			{
				this.doorRigidBody.isKinematic = this.rigidBody.isKinematic;
			}
			if (this.rigidBody.IsSleeping() != this.doorRigidBody.IsSleeping())
			{
				if (this.rigidBody.IsSleeping())
				{
					this.doorRigidBody.Sleep();
				}
				else
				{
					this.doorRigidBody.WakeUp();
				}
			}
		}
		if (!base.IsMovingOrOn)
		{
			return;
		}
		if (base.CurEngineState == global::VehicleEngineController<global::GroundVehicle>.EngineState.On)
		{
			float fuelPerSecond = Mathf.Lerp(this.engine.idleFuelPerSec, this.engine.maxFuelPerSec, Mathf.Abs(this.GetThrottleInput()));
			this.engineController.TickFuel(fuelPerSecond);
		}
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x0009DDD4 File Offset: 0x0009BFD4
	public override bool GetSteerSpeedMod(float speed)
	{
		return this.steerMod;
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x0009DDDC File Offset: 0x0009BFDC
	public override float GetSteerMaxMult(float speed)
	{
		return 1f;
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x0009DDE4 File Offset: 0x0009BFE4
	public override float GetMaxDriveForce()
	{
		return (float)this.engine.engineKW * 10f;
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x0009DDF8 File Offset: 0x0009BFF8
	public override float GetWheelsMidPos()
	{
		return (this.wheels[0].wheelCollider.transform.localPosition.z - this.wheels[5].wheelCollider.transform.localPosition.z) * 0.5f;
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x0009DE44 File Offset: 0x0009C044
	public override float GetMaxForwardSpeed()
	{
		return this.maxForwardSpeed;
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x0009DE4C File Offset: 0x0009C04C
	private void UpdateClients()
	{
		int num = (int)((byte)((this.GetThrottleInput() + 1f) * 7f));
		byte b = (byte)(this.GetBrakeInput() * 15f);
		byte arg = (byte)(num + ((int)b << 4));
		byte arg2 = (byte)(this.GetFuelFraction() * 255f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_BatteringRamUpdate"), this.GetNetworkTime(), this.GetSteerInput(), arg, this.DriveWheelVelocity, arg2, this.DoorAngle);
	}

	// Token: 0x06001A47 RID: 6727 RVA: 0x0009DEB8 File Offset: 0x0009C0B8
	protected override void ProcessCollision(Collision collision, Rigidbody ourRigidbody)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		if (collision.contacts[0].thisCollider == this.Head.serverCollider)
		{
			return;
		}
		base.ProcessCollision(collision, ourRigidbody);
	}

	// Token: 0x06001A48 RID: 6728 RVA: 0x0009DF1C File Offset: 0x0009C11C
	public override void OnTowAttach()
	{
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x0009DF20 File Offset: 0x0009C120
	public override void OnTowDetach()
	{
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x0009DF24 File Offset: 0x0009C124
	public override void OnEngineStartFailed()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("EngineStartFailed"));
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x0009DF38 File Offset: 0x0009C138
	public override bool MeetsEngineRequirements()
	{
		return base.HasDriver();
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x0009DFD4 File Offset: 0x0009C1D4
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x0009DFE0 File Offset: 0x0009C1E0
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x04000AF2 RID: 2802
	[Header("Battering Ram")]
	[SerializeField]
	private Animator animator;

	// Token: 0x04000AF3 RID: 2803
	[SerializeField]
	private Transform damagePoint;

	// Token: 0x04000AF4 RID: 2804
	[SerializeField]
	[Space]
	private float timeBetweenFire = 2f;

	// Token: 0x04000AF5 RID: 2805
	[SerializeField]
	private float maxForwardSpeed = 1.5f;

	// Token: 0x04000AF6 RID: 2806
	[SerializeField]
	[Header("Head")]
	[Space]
	private global::BatteringRamHead headPrefab;

	// Token: 0x04000AF7 RID: 2807
	[SerializeField]
	private int headDamagePerHit = 20;

	// Token: 0x04000AF8 RID: 2808
	[SerializeField]
	private global::DamageRenderer headDamageRenderer;

	// Token: 0x04000AF9 RID: 2809
	private global::EntityRef<global::BatteringRamHead> headRef;

	// Token: 0x04000AFA RID: 2810
	[SerializeField]
	private global::GameObjectRef defaultRamImpactEffect;

	// Token: 0x04000AFB RID: 2811
	[SerializeField]
	private global::BatteringRam.ImpactEffect[] impactEffects;

	// Token: 0x04000AFC RID: 2812
	[Header("IK")]
	[SerializeField]
	private Transform leftHandTarget;

	// Token: 0x04000AFD RID: 2813
	[SerializeField]
	private Transform rightHandTarget;

	// Token: 0x04000AFE RID: 2814
	[SerializeField]
	private Transform leftFootTarget;

	// Token: 0x04000AFF RID: 2815
	[SerializeField]
	private Transform rightFootTarget;

	// Token: 0x04000B00 RID: 2816
	[SerializeField]
	private Transform steeringWheel;

	// Token: 0x04000B01 RID: 2817
	[HideInInspector]
	[SerializeField]
	private Vector3 steerAngle;

	// Token: 0x04000B02 RID: 2818
	public global::VehicleModuleEngine.Engine engine;

	// Token: 0x04000B03 RID: 2819
	public List<Rust.DamageTypeEntry> damageTypes = new List<Rust.DamageTypeEntry>();

	// Token: 0x04000B04 RID: 2820
	[Header("Cockpit")]
	public Transform fuelGauge;

	// Token: 0x04000B05 RID: 2821
	[HideInInspector]
	[SerializeField]
	private Vector3 fuelAngle;

	// Token: 0x04000B06 RID: 2822
	private float cachedFuelFraction;

	// Token: 0x04000B07 RID: 2823
	[ServerVar(ClientAdmin = true, Default = "2")]
	public static int maxBuildingBlockGrade = 2;

	// Token: 0x04000B08 RID: 2824
	[Header("Door")]
	[SerializeField]
	private Transform doorTransform;

	// Token: 0x04000B09 RID: 2825
	[SerializeField]
	private global::GameObjectRef doorServerGib;

	// Token: 0x04000B0A RID: 2826
	[SerializeField]
	private Rigidbody doorRigidBody;

	// Token: 0x04000B0B RID: 2827
	[SerializeField]
	private Transform doorPhysicsHinge;

	// Token: 0x04000B0C RID: 2828
	[SerializeField]
	private HingeJoint doorJoint;

	// Token: 0x04000B0D RID: 2829
	public global::GameObjectRef openEffect;

	// Token: 0x04000B0E RID: 2830
	public global::GameObjectRef openBounceEffect;

	// Token: 0x04000B0F RID: 2831
	public global::GameObjectRef closeEffect;

	// Token: 0x04000B10 RID: 2832
	public global::GameObjectRef closeEndEffect;

	// Token: 0x04000B11 RID: 2833
	[Tooltip("Effect played at local 0,0,0 in addition to the impact effects")]
	[Header("Effects")]
	public global::GameObjectRef hitEffect;

	// Token: 0x04000B12 RID: 2834
	public global::VehicleLight[] vehicleLights;

	// Token: 0x04000B13 RID: 2835
	[Header("Engine FX")]
	public global::ParticleSystemContainer[] engineParticles;

	// Token: 0x04000B14 RID: 2836
	public ParticleSystem[] exhaustSmoke;

	// Token: 0x04000B15 RID: 2837
	public float exhaustMinRate = 1f;

	// Token: 0x04000B16 RID: 2838
	public float exhaustMaxRate = 10f;

	// Token: 0x04000B17 RID: 2839
	public float exhaustRateChangeSpeed = 0.5f;

	// Token: 0x04000B18 RID: 2840
	[Space]
	public float exhaustSmokeMinOpacity = 1f;

	// Token: 0x04000B19 RID: 2841
	public float exhaustSmokeMaxOpacity = 10f;

	// Token: 0x04000B1A RID: 2842
	public float exhaustSmokeChangeSpeed = 0.5f;

	// Token: 0x04000B1B RID: 2843
	private float clientDoorAngle;

	// Token: 0x04000B1C RID: 2844
	public const global::BaseEntity.Flags Flags_DamagedLow = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000B1D RID: 2845
	public const global::BaseEntity.Flags Flags_DamagedMid = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04000B1E RID: 2846
	public const global::BaseEntity.Flags Flags_DamagedHeavy = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04000B1F RID: 2847
	public const int DAMAGE_LAYER = 1210286337;

	// Token: 0x04000B20 RID: 2848
	private global::BatteringRamHead _head;

	// Token: 0x04000B21 RID: 2849
	public const global::BaseEntity.Flags Flags_DoorOpened = global::BaseEntity.Flags.Unused23;

	// Token: 0x04000B22 RID: 2850
	public const global::BaseEntity.Flags Flags_DoorBusy = global::BaseEntity.Flags.Reserved14;

	// Token: 0x04000B23 RID: 2851
	public const global::BaseEntity.Flags Flags_DoorBroken = global::BaseEntity.Flags.Reserved15;

	// Token: 0x04000B24 RID: 2852
	private readonly float idealBreakingForce = 100000f;

	// Token: 0x04000B25 RID: 2853
	private TimeSince lastDoorMovingTime;

	// Token: 0x04000B26 RID: 2854
	private float steerInput;

	// Token: 0x04000B27 RID: 2855
	private bool steerMod;

	// Token: 0x04000B28 RID: 2856
	private float brakeInput;

	// Token: 0x04000B29 RID: 2857
	private float throttleInput;

	// Token: 0x02000154 RID: 340
	[Serializable]
	private struct ImpactEffect
	{
		// Token: 0x04000B2A RID: 2858
		public string materialName;

		// Token: 0x04000B2B RID: 2859
		public global::GameObjectRef prefab;
	}
}
