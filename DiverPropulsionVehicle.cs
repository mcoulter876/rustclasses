using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Utility;
using Network;
using ProtoBuf;
using Rust;
using Rust.UI;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001CF RID: 463
public class DiverPropulsionVehicle : global::BaseMountable, global::IEngineControllerUser, IEntity
{
	// Token: 0x06001FEE RID: 8174 RVA: 0x000C5A74 File Offset: 0x000C3C74
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DiverPropulsionVehicle.OnRpcMessage", 0))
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

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06001FEF RID: 8175 RVA: 0x000C5BA8 File Offset: 0x000C3DA8
	private bool IsInWater
	{
		get
		{
			return this.ourDepthInWaterY > 0.1f;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x000C5BB8 File Offset: 0x000C3DB8
	public global::VehicleEngineController<global::DiverPropulsionVehicle>.EngineState EngineState
	{
		get
		{
			return this.engineController.CurEngineState;
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x000C5BC8 File Offset: 0x000C3DC8
	public bool LightsOn
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved5);
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x000C5BD8 File Offset: 0x000C3DD8
	public bool IsActive
	{
		get
		{
			return !base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x000C5BE8 File Offset: 0x000C3DE8
	// (set) Token: 0x06001FF4 RID: 8180 RVA: 0x000C5C04 File Offset: 0x000C3E04
	public float ThrottleInput
	{
		get
		{
			if (!this.engineController.IsOn)
			{
				return 0f;
			}
			return this._throttle;
		}
		protected set
		{
			this._throttle = Mathf.Clamp(value, -1f, 1f);
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x000C5C1C File Offset: 0x000C3E1C
	// (set) Token: 0x06001FF6 RID: 8182 RVA: 0x000C5C24 File Offset: 0x000C3E24
	public float SteerInput
	{
		get
		{
			return this._steer;
		}
		set
		{
			this._steer = Mathf.Clamp(value, -1f, 1f);
		}
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x000C5C3C File Offset: 0x000C3E3C
	// (set) Token: 0x06001FF8 RID: 8184 RVA: 0x000C5C98 File Offset: 0x000C3E98
	public float UpDownInput
	{
		get
		{
			if (!base.isServer)
			{
				return this._upDown;
			}
			if (this.timeSinceLastUsed >= this.timeUntilAutoSurface)
			{
				return 0.15f;
			}
			if (!this.engineController.IsOn)
			{
				return Mathf.Max(0f, this._upDown);
			}
			return this._upDown;
		}
		protected set
		{
			this._upDown = Mathf.Clamp(value, -1f, 1f);
		}
	}

	// Token: 0x06001FF9 RID: 8185 RVA: 0x000C5CB0 File Offset: 0x000C3EB0
	public override void InitShared()
	{
		base.InitShared();
		global::EntityFuelSystem entityFuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
		if (base.isServer)
		{
			global::StorageContainer fuelContainer = entityFuelSystem.GetFuelContainer();
			if (fuelContainer != null)
			{
				this.SetFuelUpdateInventoryCallback(fuelContainer);
			}
		}
		this.engineController = new global::VehicleEngineController<global::DiverPropulsionVehicle>(this, entityFuelSystem, base.isServer, this.engineStartupTime, null, global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06001FFA RID: 8186 RVA: 0x000C5D1C File Offset: 0x000C3F1C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.diverPropulsionVehicle != null)
		{
			this.engineController.FuelSystem.SetInstanceID(info.msg.diverPropulsionVehicle.fuelStorageID);
		}
	}

	// Token: 0x06001FFB RID: 8187 RVA: 0x000C5D54 File Offset: 0x000C3F54
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old == next)
		{
			return;
		}
		if (base.isServer)
		{
			this.characterWorldCollider.SetActive(next.HasFlag(global::BaseEntity.Flags.Busy));
		}
	}

	// Token: 0x06001FFC RID: 8188 RVA: 0x000C5D8C File Offset: 0x000C3F8C
	public override float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		info = global::WaterLevel.GetWaterInfo(player.eyes.position, true, true, null);
		if (!info.isValid)
		{
			return 0f;
		}
		return 1f;
	}

	// Token: 0x06001FFD RID: 8189 RVA: 0x000C5DBC File Offset: 0x000C3FBC
	private void UpdateWaterInfo()
	{
		global::DiverPropulsionVehicle.GetWaterInfo(this, base.transform, out this.waterLevelY, out this.waterDepthHere);
		this.ourDepthInWaterY = this.waterLevelY - base.transform.position.y;
	}

	// Token: 0x06001FFE RID: 8190 RVA: 0x000C5DF4 File Offset: 0x000C3FF4
	private static void GetWaterInfo(global::BaseEntity forEntity, Transform referencePoint, out float surfaceY, out float depth)
	{
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(referencePoint.position, true, true, forEntity);
		if (waterInfo.isValid)
		{
			depth = waterInfo.overallDepth;
			surfaceY = waterInfo.surfaceLevel;
			return;
		}
		depth = 0f;
		surfaceY = referencePoint.position.y - 1f;
	}

	// Token: 0x06001FFF RID: 8191 RVA: 0x000C5E44 File Offset: 0x000C4044
	private bool WaterIsDeepEnough(bool updateWaterInfo)
	{
		if (updateWaterInfo)
		{
			this.UpdateWaterInfo();
		}
		return this.waterDepthHere >= this.minWaterDepth;
	}

	// Token: 0x06002000 RID: 8192 RVA: 0x000C5E60 File Offset: 0x000C4060
	public override void ServerInit()
	{
		base.ServerInit();
		this.timeSinceLastUsed = 0f;
		this.normalDrag = this.rigidBody.drag;
		this.highDrag = this.normalDrag * 2.5f;
		this.characterWorldCollider.SetActive(base.HasFlag(global::BaseEntity.Flags.Busy));
		this.characterBoxCollider = this.characterWorldCollider.GetComponent<BoxCollider>();
		base.InvokeRandomized(new Action(this.SendClientUpdate), 0f, 0.15f, 0.02f);
		base.InvokeRandomized(new Action(this.DPVDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06002001 RID: 8193 RVA: 0x000C5F1C File Offset: 0x000C411C
	private void SendClientUpdate()
	{
		if (!base.IsMounted())
		{
			return;
		}
		int arg = Facepunch.Utility.Compression.PackVector3ToInt(new Vector3(this.SteerInput, this.UpDownInput, this.ThrottleInput), -1f, 1f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_UpdateCosmetics"), arg);
	}

	// Token: 0x06002002 RID: 8194 RVA: 0x000C5F6C File Offset: 0x000C416C
	public override void LightToggle(global::BasePlayer player)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !this.LightsOn, false, true);
	}

	// Token: 0x06002003 RID: 8195 RVA: 0x000C5F84 File Offset: 0x000C4184
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && this.isSpawned && this.GetFuelSystem().CheckNewChild(child))
		{
			this.SetFuelUpdateInventoryCallback(child as global::StorageContainer);
		}
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x000C5FB8 File Offset: 0x000C41B8
	private void SetFuelUpdateInventoryCallback(global::StorageContainer sc)
	{
		global::ItemContainer inventory = sc.inventory;
		inventory.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(inventory.onItemAddedRemoved, new Action<global::Item, bool>(delegate(global::Item _, bool _)
		{
			this.SendClientFuelInfo();
		}));
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x000C5FE4 File Offset: 0x000C41E4
	private void UpdateMovementState()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved6, this.rigidBody.IsSleeping() && !this.AnyMounted(), false, true);
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x000C600C File Offset: 0x000C420C
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06002007 RID: 8199 RVA: 0x000C6014 File Offset: 0x000C4214
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x000C6018 File Offset: 0x000C4218
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("DPV.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			this.UpdateMovementState();
			if (this.IsActive)
			{
				this.UpdateWaterInfo();
				this.rigidBody.drag = (base.IsMounted() ? this.normalDrag : this.highDrag);
				this.engineController.CheckEngineState();
				if (this.engineController.IsOn)
				{
					float fuelPerSecond = Mathf.Lerp(this.idleFuelPerSec, this.maxFuelPerSec, Mathf.Abs(this.ThrottleInput));
					if (this.engineController.TickFuel(fuelPerSecond) > 0)
					{
						this.SendClientFuelInfo();
					}
				}
				if (this.IsInWater)
				{
					if (this.WaterIsDeepEnough(false))
					{
						Vector3 localVelocity = base.GetLocalVelocity();
						float num = Vector3.Dot(localVelocity, base.transform.forward);
						float num2 = this.depthChangeTargetSpeed * this.UpDownInput;
						float num3;
						if ((this.UpDownInput > 0f && num2 > this.targetClimbSpeed && this.targetClimbSpeed > 0f) || (this.UpDownInput < 0f && num2 < this.targetClimbSpeed && this.targetClimbSpeed < 0f))
						{
							num3 = 0.7f;
						}
						else
						{
							num3 = 4f;
						}
						this.targetClimbSpeed = Mathf.MoveTowards(this.targetClimbSpeed, num2, num3 * UnityEngine.Time.fixedDeltaTime);
						float num4 = this.rigidBody.velocity.y - this.targetClimbSpeed;
						float value = this.buoyancy.buoyancyScale - num4 * 50f * UnityEngine.Time.fixedDeltaTime;
						this.buoyancy.buoyancyScale = Mathf.Clamp(value, 0.01f, 1f);
						this.targetPitch = Mathf.Lerp(this.targetPitch, -this.UpDownInput * this.maxPitchDegrees, UnityEngine.Time.fixedDeltaTime * this.rotTargetChangeRate);
						this.targetRoll = Mathf.Lerp(this.targetRoll, -this.SteerInput * this.maxRollDegrees, UnityEngine.Time.fixedDeltaTime * this.rotTargetChangeRate);
						Vector3 right = base.transform.right;
						Vector3 forward = base.transform.forward;
						Quaternion rhs = Quaternion.AngleAxis(this.targetPitch, right);
						Vector3 rhs2 = Quaternion.AngleAxis(this.targetRoll, forward) * rhs * Vector3.up;
						Vector3 torque = Vector3.Cross(Quaternion.AngleAxis(this.rigidBody.angularVelocity.magnitude * 57.29578f * this.rotStability / this.rotPower, this.rigidBody.angularVelocity) * base.transform.up, rhs2) * this.rotPower * this.rotPower;
						this.rigidBody.AddTorque(torque);
						this.rigidBody.AddForce(Vector3.up * -num4 * this.vertStability, ForceMode.VelocityChange);
						if (base.IsOn())
						{
							this.rigidBody.AddForce(base.transform.forward * (this.engineKW * this.ThrottleInput), ForceMode.Force);
							if (Mathf.Abs(num) > 1f)
							{
								Vector3 normalized = localVelocity.normalized;
								float num5 = Mathf.Abs(Vector3.Dot(normalized, base.transform.right));
								this.rigidBody.AddForce(-normalized * (num5 * (0.08f * this.engineKW) * this.rigidBody.mass * this.rigidBody.drag));
							}
							float num6 = this.turnPower * this.rigidBody.mass * this.rigidBody.angularDrag;
							float num7 = Mathf.Min(Mathf.Abs(num) * 0.6f, 1f);
							float num8 = num6 * this.SteerInput * num7;
							if (num < -1f)
							{
								num8 *= -1f;
							}
							this.rigidBody.AddTorque(Vector3.up * num8, ForceMode.Force);
						}
					}
					else
					{
						this.DismountAllPlayers();
					}
				}
			}
		}
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x000C6434 File Offset: 0x000C4634
	public override Vector3 GetLocalVelocityServer()
	{
		if (this.rigidBody == null)
		{
			return Vector3.zero;
		}
		return this.rigidBody.velocity;
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x000C6458 File Offset: 0x000C4658
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		this.timeSinceLastUsed = 0f;
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			this.ThrottleInput = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			this.ThrottleInput = -1f;
		}
		else
		{
			this.ThrottleInput = 0f;
		}
		if (inputState.IsDown(global::BUTTON.LEFT))
		{
			this.SteerInput = -1f;
		}
		else if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.SteerInput = 1f;
		}
		else
		{
			this.SteerInput = 0f;
		}
		if (inputState.IsDown(global::BUTTON.SPRINT))
		{
			this.UpDownInput = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.DUCK))
		{
			this.UpDownInput = -1f;
		}
		else
		{
			this.UpDownInput = 0f;
		}
		if (this.engineController.IsOff && ((inputState.IsDown(global::BUTTON.FORWARD) && !inputState.WasDown(global::BUTTON.FORWARD)) || (inputState.IsDown(global::BUTTON.BACKWARD) && !inputState.WasDown(global::BUTTON.BACKWARD))))
		{
			this.engineController.TryStartEngine(player);
		}
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000C6560 File Offset: 0x000C4760
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.diverPropulsionVehicle = Facepunch.Pool.Get<ProtoBuf.DiverPropulsionVehicle>();
		info.msg.diverPropulsionVehicle.fuelStorageID = this.GetFuelSystem().GetInstanceID();
		info.msg.diverPropulsionVehicle.fuelAmount = this.GetFuelSystem().GetFuelAmount();
		info.msg.diverPropulsionVehicle.fuelTicks = Mathf.RoundToInt(this.GetFuelSystem().GetFuelFraction() * 12f);
	}

	// Token: 0x0600200C RID: 8204 RVA: 0x000C65E0 File Offset: 0x000C47E0
	public global::IFuelSystem GetFuelSystem()
	{
		return this.engineController.FuelSystem;
	}

	// Token: 0x0600200D RID: 8205 RVA: 0x000C65F0 File Offset: 0x000C47F0
	public bool AdminFixUp()
	{
		if (this.IsDead())
		{
			return false;
		}
		global::IFuelSystem fuelSystem = this.GetFuelSystem();
		if (fuelSystem != null)
		{
			fuelSystem.FillFuel();
		}
		base.SetHealth(this.MaxHealth());
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x0600200E RID: 8206 RVA: 0x000C662C File Offset: 0x000C482C
	public void OnEngineStartFailed()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_EngineStartFailed"));
	}

	// Token: 0x0600200F RID: 8207 RVA: 0x000C6640 File Offset: 0x000C4840
	public bool MeetsEngineRequirements()
	{
		return this.AnyMounted();
	}

	// Token: 0x06002010 RID: 8208 RVA: 0x000C6648 File Offset: 0x000C4848
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && (this.PlayerIsMounted(player) || !base.IsOn());
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x000C666C File Offset: 0x000C486C
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		this.GetFuelSystem().LootFuel(player);
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x000C6698 File Offset: 0x000C4898
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		if (this.GetFuelSystem().GetFuelAmount() > 0)
		{
			global::EntityFuelSystem entityFuelSystem = this.GetFuelSystem() as global::EntityFuelSystem;
			player.GiveItem(entityFuelSystem.GetFuelItem(), global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
		}
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x000C66D8 File Offset: 0x000C48D8
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		this.SendClientFuelInfo();
	}

	// Token: 0x06002014 RID: 8212 RVA: 0x000C66E8 File Offset: 0x000C48E8
	private void SendClientFuelInfo()
	{
		global::IFuelSystem fuelSystem = this.GetFuelSystem();
		byte arg = (byte)Mathf.RoundToInt(this.GetFuelSystem().GetFuelFraction() * 12f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_SetFuel"), (ushort)fuelSystem.GetFuelAmount(), arg);
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x000C672C File Offset: 0x000C492C
	private void DPVDecay()
	{
		global::BaseBoat.WaterVehicleDecay(this, 60f, this.timeSinceLastUsed, global::BaseSubmarine.outsidedecayminutes, global::BaseSubmarine.deepwaterdecayminutes, global::MotorRowboat.decaystartdelayminutes, true);
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x000C6754 File Offset: 0x000C4954
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (!this.WaterIsDeepEnough(true))
		{
			base.ClientRPC(global::RpcTarget.Player("CL_TooShallowToMount", player));
			return;
		}
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		Vector3 a;
		Quaternion rotation;
		this.characterBoxCollider.transform.GetPositionAndRotation(out a, out rotation);
		global::GamePhysics.OverlapOBB(new OBB(a + rotation * this.characterBoxCollider.center, this.characterBoxCollider.size, rotation), list, 1218652417, QueryTriggerInteraction.Ignore);
		foreach (Collider collider in list)
		{
			global::BaseEntity x = collider.ToBaseEntity(false);
			if (!(x != null) || (!(x == this) && !(x == player)))
			{
				Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
				base.ClientRPC(global::RpcTarget.Player("CL_MountingBlocked", player));
				return;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x000C6904 File Offset: 0x000C4B04
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x000C6910 File Offset: 0x000C4B10
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x04000F94 RID: 3988
	[Header("DPV")]
	[SerializeField]
	private global::Buoyancy buoyancy;

	// Token: 0x04000F95 RID: 3989
	[SerializeField]
	private global::GameObjectRef fuelStoragePrefab;

	// Token: 0x04000F96 RID: 3990
	[SerializeField]
	private Transform propellerTransform;

	// Token: 0x04000F97 RID: 3991
	[SerializeField]
	private float engineKW = 25f;

	// Token: 0x04000F98 RID: 3992
	[SerializeField]
	private float turnPower = 0.1f;

	// Token: 0x04000F99 RID: 3993
	[SerializeField]
	private float depthChangeTargetSpeed = 1f;

	// Token: 0x04000F9A RID: 3994
	[SerializeField]
	private float engineStartupTime = 0.5f;

	// Token: 0x04000F9B RID: 3995
	[SerializeField]
	private float idleFuelPerSec = 0.03f;

	// Token: 0x04000F9C RID: 3996
	[SerializeField]
	private float maxFuelPerSec = 0.15f;

	// Token: 0x04000F9D RID: 3997
	[SerializeField]
	private GameObject characterWorldCollider;

	// Token: 0x04000F9E RID: 3998
	[SerializeField]
	private float timeUntilAutoSurface = 600f;

	// Token: 0x04000F9F RID: 3999
	[SerializeField]
	private float minWaterDepth = 0.75f;

	// Token: 0x04000FA0 RID: 4000
	[SerializeField]
	[Header("DPV - Control stability")]
	private float rotStability = 0.05f;

	// Token: 0x04000FA1 RID: 4001
	[SerializeField]
	private float rotPower = 1f;

	// Token: 0x04000FA2 RID: 4002
	[SerializeField]
	private float rotTargetChangeRate = 1f;

	// Token: 0x04000FA3 RID: 4003
	[SerializeField]
	private float vertStability = 0.1f;

	// Token: 0x04000FA4 RID: 4004
	[SerializeField]
	private float maxPitchDegrees = 20f;

	// Token: 0x04000FA5 RID: 4005
	[SerializeField]
	private float maxRollDegrees = 30f;

	// Token: 0x04000FA6 RID: 4006
	[Header("DPV - UI")]
	[SerializeField]
	private Canvas dashboardCanvas;

	// Token: 0x04000FA7 RID: 4007
	[SerializeField]
	private RustText fuelBarsText;

	// Token: 0x04000FA8 RID: 4008
	[SerializeField]
	private RustText speedometerText;

	// Token: 0x04000FA9 RID: 4009
	[SerializeField]
	private float fuelAmountWarning;

	// Token: 0x04000FAA RID: 4010
	[SerializeField]
	private RustText batteryWarningText;

	// Token: 0x04000FAB RID: 4011
	[SerializeField]
	private float healthWarningFraction;

	// Token: 0x04000FAC RID: 4012
	[SerializeField]
	private RustText healthWarningText;

	// Token: 0x04000FAD RID: 4013
	[SerializeField]
	[Header("DPV - FX")]
	private Transform leftHandGrip;

	// Token: 0x04000FAE RID: 4014
	[SerializeField]
	private Transform rightHandGrip;

	// Token: 0x04000FAF RID: 4015
	[SerializeField]
	private GameObject lightsToggleGroup;

	// Token: 0x04000FB0 RID: 4016
	[SerializeField]
	private global::DiverPropulsionVehicleAudio dpvAudio;

	// Token: 0x04000FB1 RID: 4017
	[SerializeField]
	private ParticleSystem fxUnderWaterEngineThrustForward;

	// Token: 0x04000FB2 RID: 4018
	[SerializeField]
	private ParticleSystem[] fxUnderWaterEngineThrustForwardSubs;

	// Token: 0x04000FB3 RID: 4019
	[SerializeField]
	private ParticleSystem fxUnderWaterEngineThrustReverse;

	// Token: 0x04000FB4 RID: 4020
	[SerializeField]
	private ParticleSystem[] fxUnderWaterEngineThrustReverseSubs;

	// Token: 0x04000FB5 RID: 4021
	private float waterLevelY;

	// Token: 0x04000FB6 RID: 4022
	private float waterDepthHere;

	// Token: 0x04000FB7 RID: 4023
	private float ourDepthInWaterY;

	// Token: 0x04000FB8 RID: 4024
	public const global::BaseEntity.Flags Flag_Headlights = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000FB9 RID: 4025
	public const global::BaseEntity.Flags Flag_Stationary = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000FBA RID: 4026
	protected global::VehicleEngineController<global::DiverPropulsionVehicle> engineController;

	// Token: 0x04000FBB RID: 4027
	private float _throttle;

	// Token: 0x04000FBC RID: 4028
	private float _steer;

	// Token: 0x04000FBD RID: 4029
	private float _upDown;

	// Token: 0x04000FBE RID: 4030
	private float normalDrag;

	// Token: 0x04000FBF RID: 4031
	private float highDrag;

	// Token: 0x04000FC0 RID: 4032
	private float targetClimbSpeed;

	// Token: 0x04000FC1 RID: 4033
	private TimeSince timeSinceLastUsed;

	// Token: 0x04000FC2 RID: 4034
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x04000FC3 RID: 4035
	private float targetPitch;

	// Token: 0x04000FC4 RID: 4036
	private float targetRoll;

	// Token: 0x04000FC5 RID: 4037
	private BoxCollider characterBoxCollider;
}
