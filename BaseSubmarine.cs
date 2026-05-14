using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using Sonar;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;
using VLB;

// Token: 0x02000142 RID: 322
public class BaseSubmarine : global::BaseVehicle, global::IEngineControllerUser, IEntity, global::IAirSupply, global::IPoolVehicle
{
	// Token: 0x06001906 RID: 6406 RVA: 0x000971C8 File Offset: 0x000953C8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseSubmarine.OnRpcMessage", 0))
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
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_OpenItemStorage(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_OpenItemStorage", true);
					}
				}
				return true;
			}
			if (rpc == 2181221870U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenTorpedoStorage ");
				}
				using (TimeWarning.New("RPC_OpenTorpedoStorage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2181221870U, "RPC_OpenTorpedoStorage", this, player, 3f, false))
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
							this.RPC_OpenTorpedoStorage(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_OpenTorpedoStorage", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06001907 RID: 6407 RVA: 0x00097600 File Offset: 0x00095800
	public global::ItemModGiveOxygen.AirSupplyType AirType
	{
		get
		{
			return global::ItemModGiveOxygen.AirSupplyType.Submarine;
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06001908 RID: 6408 RVA: 0x00097604 File Offset: 0x00095804
	public global::VehicleEngineController<global::BaseSubmarine>.EngineState EngineState
	{
		get
		{
			return this.engineController.CurEngineState;
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06001909 RID: 6409 RVA: 0x00097614 File Offset: 0x00095814
	// (set) Token: 0x0600190A RID: 6410 RVA: 0x0009761C File Offset: 0x0009581C
	public Vector3 Velocity { get; private set; }

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x0600190B RID: 6411 RVA: 0x00097628 File Offset: 0x00095828
	public bool LightsAreOn
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved5);
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x0600190C RID: 6412 RVA: 0x00097638 File Offset: 0x00095838
	public bool HasAmmo
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x0600190D RID: 6413 RVA: 0x00097648 File Offset: 0x00095848
	// (set) Token: 0x0600190E RID: 6414 RVA: 0x00097664 File Offset: 0x00095864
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

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x0600190F RID: 6415 RVA: 0x0009767C File Offset: 0x0009587C
	// (set) Token: 0x06001910 RID: 6416 RVA: 0x00097684 File Offset: 0x00095884
	public float RudderInput
	{
		get
		{
			return this._rudder;
		}
		protected set
		{
			this._rudder = Mathf.Clamp(value, -1f, 1f);
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06001911 RID: 6417 RVA: 0x0009769C File Offset: 0x0009589C
	// (set) Token: 0x06001912 RID: 6418 RVA: 0x000976F8 File Offset: 0x000958F8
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

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06001913 RID: 6419 RVA: 0x00097710 File Offset: 0x00095910
	// (set) Token: 0x06001914 RID: 6420 RVA: 0x00097718 File Offset: 0x00095918
	public float Oxygen
	{
		get
		{
			return this._oxygen;
		}
		protected set
		{
			this._oxygen = Mathf.Clamp(value, 0f, 1f);
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06001915 RID: 6421 RVA: 0x00097730 File Offset: 0x00095930
	protected float PhysicalRudderAngle
	{
		get
		{
			float num = this.rudderDetailedColliderTransform.localEulerAngles.y;
			if (num > 180f)
			{
				num -= 360f;
			}
			return num;
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06001916 RID: 6422 RVA: 0x00097760 File Offset: 0x00095960
	protected bool IsInWater
	{
		get
		{
			return this.curSubDepthY > 0.2f;
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06001917 RID: 6423 RVA: 0x00097770 File Offset: 0x00095970
	protected bool IsSurfaced
	{
		get
		{
			return this.curSubDepthY < 1.1f;
		}
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x00097780 File Offset: 0x00095980
	public override void InitShared()
	{
		base.InitShared();
		this.waterLayerMask = LayerMask.GetMask(new string[]
		{
			"Water"
		});
		global::EntityFuelSystem fuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, null);
		this.engineController = new global::VehicleEngineController<global::BaseSubmarine>(this, fuelSystem, base.isServer, this.engineStartupTime, null, global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x000977E8 File Offset: 0x000959E8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.submarine != null)
		{
			this.ThrottleInput = info.msg.submarine.throttle;
			this.UpDownInput = info.msg.submarine.upDown;
			this.RudderInput = info.msg.submarine.rudder;
			this.engineController.FuelSystem.SetInstanceID(info.msg.submarine.fuelStorageID);
			this.cachedFuelAmount = info.msg.submarine.fuelAmount;
			this.torpedoStorageInstance.uid = info.msg.submarine.torpedoStorageID;
			this.Oxygen = info.msg.submarine.oxygen;
			this.itemStorageInstance.uid = info.msg.submarine.itemStorageID;
			this.UpdatePhysicalRudder(this.RudderInput, 0f);
		}
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x000978E4 File Offset: 0x00095AE4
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

	// Token: 0x0600191B RID: 6427 RVA: 0x00097904 File Offset: 0x00095B04
	public override float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		info = default(global::WaterLevel.WaterInfo);
		return 0f;
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x00097914 File Offset: 0x00095B14
	public override float AirFactor()
	{
		return this.Oxygen;
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x0009791C File Offset: 0x00095B1C
	public override bool BlocksWaterFor(global::BasePlayer player)
	{
		return player.GetMountedVehicle() == this;
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x0009792C File Offset: 0x00095B2C
	public float GetFuelAmount()
	{
		if (base.isServer)
		{
			return (float)this.engineController.FuelSystem.GetFuelAmount();
		}
		return this.cachedFuelAmount;
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x00097950 File Offset: 0x00095B50
	public override float GetSpeed()
	{
		if (base.IsStationary())
		{
			return 0f;
		}
		return Vector3.Dot(this.Velocity, base.transform.forward);
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x00097978 File Offset: 0x00095B78
	public override bool CanBeLooted(global::BasePlayer player)
	{
		if (!base.CanBeLooted(player))
		{
			return false;
		}
		if (this.PlayerIsMounted(player))
		{
			return base.CanBeLooted(player);
		}
		return !this.internalAccessStorage && !base.IsOn() && base.CanBeLooted(player);
	}

	// Token: 0x06001921 RID: 6433 RVA: 0x000979B4 File Offset: 0x00095BB4
	public float GetAirTimeRemaining(global::Item forItem)
	{
		if (this.Oxygen <= 0.5f)
		{
			return 0f;
		}
		return Mathf.InverseLerp(0.5f, 1f, this.Oxygen) * global::BaseSubmarine.oxygenminutes * 60f;
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x000979EC File Offset: 0x00095BEC
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && !pusher.isMounted && !pusher.IsSwimming() && pusher.IsOnGround() && !pusher.IsStandingOnEntity(this, 8192);
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x00097A24 File Offset: 0x00095C24
	private void UpdatePhysicalRudder(float turnInput, float deltaTime)
	{
		float num = -turnInput * this.maxRudderAngle;
		float y;
		if (base.IsMovingOrOn)
		{
			y = Mathf.MoveTowards(this.PhysicalRudderAngle, num, 200f * deltaTime);
		}
		else
		{
			y = num;
		}
		Quaternion localRotation = Quaternion.Euler(0f, y, 0f);
		if (base.isClient)
		{
			this.rudderVisualTransform.localRotation = localRotation;
		}
		this.rudderDetailedColliderTransform.localRotation = localRotation;
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x00097A8C File Offset: 0x00095C8C
	private bool CanMount(global::BasePlayer player)
	{
		return !player.IsDead();
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x00097A98 File Offset: 0x00095C98
	private void UpdateWaterInfo()
	{
		this.waterSurfaceY = this.GetWaterSurfaceY();
		this.curSubDepthY = this.waterSurfaceY - base.transform.position.y;
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x00097AC4 File Offset: 0x00095CC4
	private float GetWaterSurfaceY()
	{
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(base.transform.position - Vector3.up * 1.5f, Vector3.up, out raycastHit, 5f, this.waterLayerMask, QueryTriggerInteraction.Collide))
		{
			return raycastHit.point.y;
		}
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(base.transform.position, true, true, this);
		if (!waterInfo.isValid)
		{
			return base.transform.position.y - 1f;
		}
		return waterInfo.surfaceLevel;
	}

	// Token: 0x06001927 RID: 6439 RVA: 0x00097B50 File Offset: 0x00095D50
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody.centerOfMass = this.centreOfMassTransform.localPosition;
		this.timeSinceLastUsed = this.timeUntilAutoSurface;
		this.buoyancy.buoyancyScale = 1f;
		this.normalDrag = this.rigidBody.drag;
		this.highDrag = this.normalDrag * 2.5f;
		this.Oxygen = 1f;
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.15f, 0.02f);
		base.InvokeRandomized(new Action(this.SubmarineDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x00097C14 File Offset: 0x00095E14
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer)
		{
			if (this.isSpawned)
			{
				this.GetFuelSystem().CheckNewChild(child);
			}
			if (child.prefabID == this.itemStoragePrefab.GetEntity().prefabID)
			{
				this.itemStorageInstance.Set((global::StorageContainer)child);
			}
			if (child.prefabID == this.torpedoStoragePrefab.GetEntity().prefabID)
			{
				this.torpedoStorageInstance.Set((global::StorageContainer)child);
			}
		}
	}

	// Token: 0x06001929 RID: 6441 RVA: 0x00097C98 File Offset: 0x00095E98
	private void ServerFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		if (next.HasFlag(global::BaseEntity.Flags.On) && !old.HasFlag(global::BaseEntity.Flags.On))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		}
	}

	// Token: 0x0600192A RID: 6442 RVA: 0x00097CD0 File Offset: 0x00095ED0
	internal override void DoServerDestroy()
	{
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

	// Token: 0x0600192B RID: 6443 RVA: 0x00097D14 File Offset: 0x00095F14
	protected void OnCollisionEnter(Collision collision)
	{
		if (base.isClient)
		{
			return;
		}
		this.ProcessCollision(collision);
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x00097D28 File Offset: 0x00095F28
	public override float AntiHackVelocity()
	{
		return 10f;
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x00097D30 File Offset: 0x00095F30
	public override global::IFuelSystem GetFuelSystem()
	{
		return this.engineController.FuelSystem;
	}

	// Token: 0x0600192E RID: 6446 RVA: 0x00097D40 File Offset: 0x00095F40
	public override int StartingFuelUnits()
	{
		return 50;
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x00097D44 File Offset: 0x00095F44
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (!this.CanMount(player))
		{
			return;
		}
		if (!this.MountEligable(player))
		{
			return;
		}
		global::BaseMountable baseMountable;
		if (!base.HasDriver() && !player.IsRestrained)
		{
			baseMountable = this.mountPoints[0].mountable;
		}
		else
		{
			baseMountable = base.GetIdealMountPointFor(player);
		}
		if (baseMountable != null)
		{
			baseMountable.AttemptMount(player, doMountChecks);
		}
		if (this.PlayerIsMounted(player))
		{
			this.PlayerMounted(player, baseMountable);
		}
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x00097DB4 File Offset: 0x00095FB4
	public void OnPoolDestroyed()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x00097DC0 File Offset: 0x00095FC0
	public void WakeUp()
	{
		if (this.rigidBody != null)
		{
			this.rigidBody.WakeUp();
			this.rigidBody.AddForce(Vector3.up * 0.1f, ForceMode.Impulse);
		}
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x00097DF8 File Offset: 0x00095FF8
	protected override void OnServerWake()
	{
		if (this.buoyancy != null)
		{
			this.buoyancy.Wake();
		}
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x00097E14 File Offset: 0x00096014
	public override void OnDied(global::HitInfo info)
	{
		Rust.DamageType majorityDamageType = info.damageTypes.GetMajorityDamageType();
		if (majorityDamageType == Rust.DamageType.Explosion || majorityDamageType == Rust.DamageType.AntiVehicle)
		{
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
			{
				if (mountPointInfo.mountable != null)
				{
					global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
					if (mounted != null)
					{
						mounted.Hurt(10000f, Rust.DamageType.Explosion, this, false);
					}
				}
			}
		}
		base.OnDied(info);
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x00097EB0 File Offset: 0x000960B0
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseSubmarine.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (!base.IsMovingOrOn)
			{
				this.Velocity = Vector3.zero;
				this.targetClimbSpeed = 0f;
				this.buoyancy.ArtificialHeight = null;
			}
			else
			{
				this.Velocity = base.GetLocalVelocity();
				this.UpdateWaterInfo();
				if (this.IsSurfaced && !this.wasOnSurface && base.transform.position.y > ConVar.Env.oceanlevel - 1f)
				{
					this.wasOnSurface = true;
				}
				this.buoyancy.ArtificialHeight = new float?(this.waterSurfaceY);
				this.rigidBody.drag = (base.HasDriver() ? this.normalDrag : this.highDrag);
				float num = 2f;
				if (this.IsSurfaced)
				{
					float num2 = 20f * num;
					if (this.Oxygen < 0.5f)
					{
						this.Oxygen = 0.5f;
					}
					else
					{
						this.Oxygen += UnityEngine.Time.deltaTime / num2;
					}
				}
				else if (this.AnyMounted())
				{
					float num3 = global::BaseSubmarine.oxygenminutes * 60f * num;
					this.Oxygen -= UnityEngine.Time.deltaTime / num3;
				}
				this.engineController.CheckEngineState();
				if (this.engineController.IsOn)
				{
					float fuelPerSecond = Mathf.Lerp(this.idleFuelPerSec, this.maxFuelPerSec, Mathf.Abs(this.ThrottleInput));
					this.engineController.TickFuel(fuelPerSecond);
				}
				if (this.IsInWater)
				{
					float num4 = this.depthChangeTargetSpeed * this.UpDownInput;
					float num5;
					if ((this.UpDownInput > 0f && num4 > this.targetClimbSpeed && this.targetClimbSpeed > 0f) || (this.UpDownInput < 0f && num4 < this.targetClimbSpeed && this.targetClimbSpeed < 0f))
					{
						num5 = 0.7f;
					}
					else
					{
						num5 = 4f;
					}
					this.targetClimbSpeed = Mathf.MoveTowards(this.targetClimbSpeed, num4, num5 * UnityEngine.Time.fixedDeltaTime);
					float num6 = this.rigidBody.velocity.y - this.targetClimbSpeed;
					float value = this.buoyancy.buoyancyScale - num6 * 50f * UnityEngine.Time.fixedDeltaTime;
					this.buoyancy.buoyancyScale = Mathf.Clamp(value, 0.01f, 1f);
					Vector3 torque = Vector3.Cross(Quaternion.AngleAxis(this.rigidBody.angularVelocity.magnitude * 57.29578f * 10f / 200f, this.rigidBody.angularVelocity) * base.transform.up, Vector3.up) * 200f * 200f;
					this.rigidBody.AddTorque(torque);
					float d = 0.1f;
					this.rigidBody.AddForce(Vector3.up * -num6 * d, ForceMode.VelocityChange);
				}
				else
				{
					float b = 0f;
					this.buoyancy.buoyancyScale = Mathf.Lerp(this.buoyancy.buoyancyScale, b, UnityEngine.Time.fixedDeltaTime);
				}
				if (base.IsOn() && this.IsInWater)
				{
					this.rigidBody.AddForce(base.transform.forward * this.engineKW * 40f * this.ThrottleInput, ForceMode.Force);
					float num7 = this.turnPower * this.rigidBody.mass * this.rigidBody.angularDrag;
					float speed = this.GetSpeed();
					float num8 = Mathf.Min(Mathf.Abs(speed) * 0.6f, 6f) + 4f;
					float num9 = num7 * this.RudderInput * num8;
					if (speed < -1f)
					{
						num9 *= -1f;
					}
					this.rigidBody.AddTorque(base.transform.up * num9, ForceMode.Force);
				}
				this.UpdatePhysicalRudder(this.RudderInput, UnityEngine.Time.fixedDeltaTime);
				if (UnityEngine.Time.time >= this.nextCollisionDamageTime && this.maxDamageThisTick > 0f)
				{
					this.nextCollisionDamageTime = UnityEngine.Time.time + 0.33f;
					base.Hurt(this.maxDamageThisTick, Rust.DamageType.Collision, this, false);
					this.maxDamageThisTick = 0f;
				}
				global::StorageContainer torpedoContainer = this.GetTorpedoContainer();
				if (torpedoContainer != null)
				{
					bool b2 = torpedoContainer.inventory.HasAmmo(AmmoTypes.TORPEDO);
					base.SetFlag(global::BaseEntity.Flags.Reserved6, b2, false, true);
				}
				global::BasePlayer driver = base.GetDriver();
				if (driver != null && this.primaryFireInput)
				{
					bool flag = true;
					if (this.IsInWater && this.timeSinceTorpedoFired >= this.reloadTime)
					{
						if (driver.InSafeZone())
						{
							this.timeSinceTorpedoFired = 0f;
						}
						else
						{
							float minSpeed = this.GetSpeed() + 2f;
							global::ServerProjectile serverProjectile;
							if (base.TryFireProjectile(torpedoContainer, AmmoTypes.TORPEDO, this.torpedoFiringPoint.position, this.torpedoFiringPoint.forward, driver, 1f, minSpeed, out serverProjectile))
							{
								this.timeSinceTorpedoFired = 0f;
								flag = false;
								driver.MarkHostileFor(60f);
								base.ClientRPC(global::RpcTarget.NetworkGroup("TorpedoFired"));
							}
						}
					}
					if (!this.prevPrimaryFireInput && flag && this.timeSinceFailRPCSent > 0.5f)
					{
						this.timeSinceFailRPCSent = 0f;
						base.ClientRPC(global::RpcTarget.Player("TorpedoFireFailed", driver));
					}
				}
				else if (driver == null)
				{
					this.primaryFireInput = false;
				}
				this.prevPrimaryFireInput = this.primaryFireInput;
				if (this.timeSinceLastUsed > 300f && this.LightsAreOn)
				{
					base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
				}
			}
		}
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x000984A8 File Offset: 0x000966A8
	public override void LightToggle(global::BasePlayer player)
	{
		if (!base.IsDriver(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !this.LightsAreOn, false, true);
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000984CC File Offset: 0x000966CC
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		this.timeSinceLastUsed = 0f;
		if (!base.IsDriver(player))
		{
			return;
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
			this.RudderInput = -1f;
		}
		else if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.RudderInput = 1f;
		}
		else
		{
			this.RudderInput = 0f;
		}
		this.primaryFireInput = inputState.IsDown(global::BUTTON.FIRE_PRIMARY);
		if (this.engineController.IsOff && ((inputState.IsDown(global::BUTTON.FORWARD) && !inputState.WasDown(global::BUTTON.FORWARD)) || (inputState.IsDown(global::BUTTON.BACKWARD) && !inputState.WasDown(global::BUTTON.BACKWARD)) || (inputState.IsDown(global::BUTTON.SPRINT) && !inputState.WasDown(global::BUTTON.SPRINT)) || (inputState.IsDown(global::BUTTON.DUCK) && !inputState.WasDown(global::BUTTON.DUCK))))
		{
			this.engineController.TryStartEngine(player);
		}
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x0009861C File Offset: 0x0009681C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.submarine = Facepunch.Pool.Get<Submarine>();
		info.msg.submarine.throttle = this.ThrottleInput;
		info.msg.submarine.upDown = this.UpDownInput;
		info.msg.submarine.rudder = this.RudderInput;
		info.msg.submarine.fuelStorageID = this.GetFuelSystem().GetInstanceID();
		info.msg.submarine.fuelAmount = this.GetFuelAmount();
		info.msg.submarine.torpedoStorageID = this.torpedoStorageInstance.uid;
		info.msg.submarine.oxygen = this.Oxygen;
		info.msg.submarine.itemStorageID = this.itemStorageInstance.uid;
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x00098700 File Offset: 0x00096900
	public bool MeetsEngineRequirements()
	{
		return this.AnyMounted();
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x00098708 File Offset: 0x00096908
	public void OnEngineStartFailed()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("EngineStartFailed"));
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x0009871C File Offset: 0x0009691C
	public global::StorageContainer GetTorpedoContainer()
	{
		global::BaseEntity baseEntity = this.torpedoStorageInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x00098754 File Offset: 0x00096954
	public global::StorageContainer GetItemContainer()
	{
		global::BaseEntity baseEntity = this.itemStorageInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x0009878C File Offset: 0x0009698C
	private void ProcessCollision(Collision collision)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		float value = collision.impulse.magnitude / UnityEngine.Time.fixedDeltaTime;
		float num = Mathf.InverseLerp(100000f, 2500000f, value);
		if (num > 0f)
		{
			float b = Mathf.Lerp(1f, 200f, num);
			this.maxDamageThisTick = Mathf.Max(this.maxDamageThisTick, b);
		}
		if (num > 0f)
		{
			base.TryShowCollisionFX(collision, this.GetCollisionFX());
		}
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x00098828 File Offset: 0x00096A28
	public override global::GameObjectRef GetCollisionFX()
	{
		if (this.curSubDepthY <= 2f)
		{
			return this.aboveWatercollisionEffect;
		}
		return this.underWatercollisionEffect;
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x00098844 File Offset: 0x00096A44
	public void UpdateClients()
	{
		if (base.HasDriver())
		{
			int num = (int)((byte)((this.ThrottleInput + 1f) * 7f));
			byte b = (byte)((this.UpDownInput + 1f) * 7f);
			byte arg = (byte)(num + ((int)b << 4));
			int arg2 = Mathf.CeilToInt(this.GetFuelAmount());
			base.ClientRPC(global::RpcTarget.NetworkGroup("SubmarineUpdate"), this.RudderInput, arg, arg2, this.Oxygen);
		}
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x000988B0 File Offset: 0x00096AB0
	public void SubmarineDecay()
	{
		global::BaseBoat.WaterVehicleDecay(this, 60f, this.timeSinceLastUsed, global::BaseSubmarine.outsidedecayminutes, global::BaseSubmarine.deepwaterdecayminutes, global::MotorRowboat.decaystartdelayminutes, true);
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x000988D8 File Offset: 0x00096AD8
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (base.IsSafe() && player != this.creatorEntity)
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		this.GetFuelSystem().LootFuel(player);
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x0009891C File Offset: 0x00096B1C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_OpenTorpedoStorage(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		if (!this.PlayerIsMounted(player))
		{
			return;
		}
		global::StorageContainer torpedoContainer = this.GetTorpedoContainer();
		if (torpedoContainer != null)
		{
			torpedoContainer.PlayerOpenLoot(player, "", true);
		}
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x00098964 File Offset: 0x00096B64
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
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

	// Token: 0x06001943 RID: 6467 RVA: 0x000989A0 File Offset: 0x00096BA0
	public void OnSurfacedInMoonpool()
	{
		if (!this.wasOnSurface || !GameInfo.HasAchievements)
		{
			return;
		}
		this.wasOnSurface = false;
		global::BasePlayer driver = base.GetDriver();
		if (driver != null)
		{
			driver.GiveAchievement("SUBMARINE_MOONPOOL", false);
		}
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x00098A98 File Offset: 0x00096C98
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x00098AA4 File Offset: 0x00096CA4
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x04000A3D RID: 2621
	[SerializeField]
	[Header("Submarine Main")]
	private Transform centreOfMassTransform;

	// Token: 0x04000A3E RID: 2622
	[SerializeField]
	public global::Buoyancy buoyancy;

	// Token: 0x04000A3F RID: 2623
	[SerializeField]
	public float maxRudderAngle = 35f;

	// Token: 0x04000A40 RID: 2624
	[SerializeField]
	private Transform rudderVisualTransform;

	// Token: 0x04000A41 RID: 2625
	[SerializeField]
	private Transform rudderDetailedColliderTransform;

	// Token: 0x04000A42 RID: 2626
	[SerializeField]
	private Transform propellerTransform;

	// Token: 0x04000A43 RID: 2627
	[SerializeField]
	public float timeUntilAutoSurface = 300f;

	// Token: 0x04000A44 RID: 2628
	[SerializeField]
	private Renderer[] interiorRenderers;

	// Token: 0x04000A45 RID: 2629
	[SerializeField]
	private Sonar.SonarObject sonarObject;

	// Token: 0x04000A46 RID: 2630
	[SerializeField]
	private global::GameObjectRef fuelStoragePrefab;

	// Token: 0x04000A47 RID: 2631
	[SerializeField]
	[Header("Submarine Engine & Fuel")]
	public float engineKW = 200f;

	// Token: 0x04000A48 RID: 2632
	[SerializeField]
	public float turnPower = 0.25f;

	// Token: 0x04000A49 RID: 2633
	[SerializeField]
	public float engineStartupTime = 0.5f;

	// Token: 0x04000A4A RID: 2634
	[SerializeField]
	private global::GameObjectRef itemStoragePrefab;

	// Token: 0x04000A4B RID: 2635
	[SerializeField]
	public float depthChangeTargetSpeed = 1f;

	// Token: 0x04000A4C RID: 2636
	[SerializeField]
	public float idleFuelPerSec = 0.03f;

	// Token: 0x04000A4D RID: 2637
	[SerializeField]
	public float maxFuelPerSec = 0.15f;

	// Token: 0x04000A4E RID: 2638
	[FormerlySerializedAs("internalAccessFuelTank")]
	[SerializeField]
	private bool internalAccessStorage;

	// Token: 0x04000A4F RID: 2639
	[SerializeField]
	[Header("Submarine Weaponry")]
	public global::GameObjectRef torpedoStoragePrefab;

	// Token: 0x04000A50 RID: 2640
	[SerializeField]
	public Transform torpedoFiringPoint;

	// Token: 0x04000A51 RID: 2641
	[FormerlySerializedAs("maxFireRate")]
	[SerializeField]
	public float reloadTime = 1.5f;

	// Token: 0x04000A52 RID: 2642
	[Header("Submarine Audio & FX")]
	[SerializeField]
	protected global::SubmarineAudio submarineAudio;

	// Token: 0x04000A53 RID: 2643
	[SerializeField]
	private ParticleSystem fxTorpedoFire;

	// Token: 0x04000A54 RID: 2644
	[SerializeField]
	private GameObject internalFXContainer;

	// Token: 0x04000A55 RID: 2645
	[SerializeField]
	private GameObject internalOnFXContainer;

	// Token: 0x04000A56 RID: 2646
	[SerializeField]
	private ParticleSystem fxIntAmbientBubbleLoop;

	// Token: 0x04000A57 RID: 2647
	[SerializeField]
	private ParticleSystem fxIntInitialDiveBubbles;

	// Token: 0x04000A58 RID: 2648
	[SerializeField]
	private ParticleSystem fxIntWaterDropSpray;

	// Token: 0x04000A59 RID: 2649
	[SerializeField]
	private ParticleSystem fxIntWindowFilm;

	// Token: 0x04000A5A RID: 2650
	[SerializeField]
	private global::ParticleSystemContainer fxIntMediumDamage;

	// Token: 0x04000A5B RID: 2651
	[SerializeField]
	private global::ParticleSystemContainer fxIntHeavyDamage;

	// Token: 0x04000A5C RID: 2652
	[SerializeField]
	private GameObject externalFXContainer;

	// Token: 0x04000A5D RID: 2653
	[SerializeField]
	private GameObject externalOnFXContainer;

	// Token: 0x04000A5E RID: 2654
	[SerializeField]
	private ParticleSystem fxExtAmbientBubbleLoop;

	// Token: 0x04000A5F RID: 2655
	[SerializeField]
	private ParticleSystem fxExtInitialDiveBubbles;

	// Token: 0x04000A60 RID: 2656
	[SerializeField]
	private ParticleSystem fxExtAboveWaterEngineThrustForward;

	// Token: 0x04000A61 RID: 2657
	[SerializeField]
	private ParticleSystem fxExtAboveWaterEngineThrustReverse;

	// Token: 0x04000A62 RID: 2658
	[SerializeField]
	private ParticleSystem fxExtUnderWaterEngineThrustForward;

	// Token: 0x04000A63 RID: 2659
	[SerializeField]
	private ParticleSystem[] fxExtUnderWaterEngineThrustForwardSubs;

	// Token: 0x04000A64 RID: 2660
	[SerializeField]
	private ParticleSystem fxExtUnderWaterEngineThrustReverse;

	// Token: 0x04000A65 RID: 2661
	[SerializeField]
	private ParticleSystem[] fxExtUnderWaterEngineThrustReverseSubs;

	// Token: 0x04000A66 RID: 2662
	[SerializeField]
	private ParticleSystem fxExtBowWave;

	// Token: 0x04000A67 RID: 2663
	[SerializeField]
	private ParticleSystem fxExtWakeEffect;

	// Token: 0x04000A68 RID: 2664
	[SerializeField]
	public global::GameObjectRef aboveWatercollisionEffect;

	// Token: 0x04000A69 RID: 2665
	[SerializeField]
	public global::GameObjectRef underWatercollisionEffect;

	// Token: 0x04000A6A RID: 2666
	[SerializeField]
	private VLB.VolumetricLightBeam spotlightVolumetrics;

	// Token: 0x04000A6B RID: 2667
	[SerializeField]
	private float mountedAlphaInside = 0.04f;

	// Token: 0x04000A6C RID: 2668
	[SerializeField]
	private float mountedAlphaOutside = 0.015f;

	// Token: 0x04000A6D RID: 2669
	[ServerVar(Help = "How long before a submarine loses all its health while outside. If it's in deep water, deepwaterdecayminutes is used")]
	public static float outsidedecayminutes = 180f;

	// Token: 0x04000A6E RID: 2670
	[ServerVar(Help = "How long before a submarine loses all its health while in deep water")]
	public static float deepwaterdecayminutes = 120f;

	// Token: 0x04000A6F RID: 2671
	[ServerVar(Help = "How long a submarine can stay underwater until players start taking damage from low oxygen")]
	public static float oxygenminutes = 10f;

	// Token: 0x04000A71 RID: 2673
	public const global::BaseEntity.Flags Flag_Ammo = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000A72 RID: 2674
	private float _throttle;

	// Token: 0x04000A73 RID: 2675
	private float _rudder;

	// Token: 0x04000A74 RID: 2676
	private float _upDown;

	// Token: 0x04000A75 RID: 2677
	private float _oxygen = 1f;

	// Token: 0x04000A76 RID: 2678
	public global::VehicleEngineController<global::BaseSubmarine> engineController;

	// Token: 0x04000A77 RID: 2679
	public float cachedFuelAmount;

	// Token: 0x04000A78 RID: 2680
	protected Vector3 steerAngle;

	// Token: 0x04000A79 RID: 2681
	public float waterSurfaceY;

	// Token: 0x04000A7A RID: 2682
	public float curSubDepthY;

	// Token: 0x04000A7B RID: 2683
	public global::EntityRef<global::StorageContainer> torpedoStorageInstance;

	// Token: 0x04000A7C RID: 2684
	private global::EntityRef<global::StorageContainer> itemStorageInstance;

	// Token: 0x04000A7D RID: 2685
	public int waterLayerMask;

	// Token: 0x04000A7E RID: 2686
	public float targetClimbSpeed;

	// Token: 0x04000A7F RID: 2687
	public float maxDamageThisTick;

	// Token: 0x04000A80 RID: 2688
	private float nextCollisionDamageTime;

	// Token: 0x04000A81 RID: 2689
	private bool prevPrimaryFireInput;

	// Token: 0x04000A82 RID: 2690
	private bool primaryFireInput;

	// Token: 0x04000A83 RID: 2691
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x04000A84 RID: 2692
	public TimeSince timeSinceLastUsed;

	// Token: 0x04000A85 RID: 2693
	public TimeSince timeSinceTorpedoFired;

	// Token: 0x04000A86 RID: 2694
	private TimeSince timeSinceFailRPCSent;

	// Token: 0x04000A87 RID: 2695
	private float normalDrag;

	// Token: 0x04000A88 RID: 2696
	private float highDrag;

	// Token: 0x04000A89 RID: 2697
	private bool wasOnSurface;
}
