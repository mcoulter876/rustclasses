using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002BD RID: 701
public class Snowmobile : global::GroundVehicle, global::VehicleChassisVisuals<global::Snowmobile>.IClientWheelUser, IPrefabPreProcess, global::CarPhysics<global::Snowmobile>.ICar, global::TriggerHurtNotChild.IHurtTriggerUser
{
	// Token: 0x06002DC7 RID: 11719 RVA: 0x0012291C File Offset: 0x00120B1C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Snowmobile.OnRpcMessage", 0))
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
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x00122BE8 File Offset: 0x00120DE8
	// (set) Token: 0x06002DC9 RID: 11721 RVA: 0x00122C04 File Offset: 0x00120E04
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

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x06002DCA RID: 11722 RVA: 0x00122C1C File Offset: 0x00120E1C
	// (set) Token: 0x06002DCB RID: 11723 RVA: 0x00122C24 File Offset: 0x00120E24
	public float BrakeInput
	{
		get
		{
			return this._brake;
		}
		protected set
		{
			this._brake = Mathf.Clamp(value, 0f, 1f);
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x06002DCC RID: 11724 RVA: 0x00122C3C File Offset: 0x00120E3C
	public bool IsBraking
	{
		get
		{
			return this.BrakeInput > 0f;
		}
	}

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06002DCD RID: 11725 RVA: 0x00122C4C File Offset: 0x00120E4C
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

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06002DCE RID: 11726 RVA: 0x00122C68 File Offset: 0x00120E68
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

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06002DCF RID: 11727 RVA: 0x00122C84 File Offset: 0x00120E84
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

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06002DD0 RID: 11728 RVA: 0x00122CA0 File Offset: 0x00120EA0
	public float MaxSteerAngle
	{
		get
		{
			return this.carSettings.maxSteerAngle;
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x00122CB0 File Offset: 0x00120EB0
	// (set) Token: 0x06002DD2 RID: 11730 RVA: 0x00122CC0 File Offset: 0x00120EC0
	public bool InSlowMode
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved8);
		}
		private set
		{
			if (this.InSlowMode != value)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved8, value, false, true);
			}
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x00122CDC File Offset: 0x00120EDC
	private float Mass
	{
		get
		{
			if (base.isServer)
			{
				return this.rigidBody.mass;
			}
			return this._mass;
		}
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x00122CF8 File Offset: 0x00120EF8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.snowmobile == null)
		{
			return;
		}
		this.itemStorageInstance.uid = info.msg.snowmobile.storageID;
		this.engineController.FuelSystem.SetInstanceID(info.msg.snowmobile.fuelStorageID);
		this.cachedFuelFraction = info.msg.snowmobile.fuelFraction;
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00122D6C File Offset: 0x00120F6C
	public float GetMaxDriveForce()
	{
		return (float)this.engineKW * 10f * this.GetPerformanceFraction();
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x00122D84 File Offset: 0x00120F84
	public override float GetMaxForwardSpeed()
	{
		return this.GetMaxDriveForce() / this.Mass * 15f;
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x00122D9C File Offset: 0x00120F9C
	public override float GetThrottleInput()
	{
		return this.ThrottleInput;
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x00122DA4 File Offset: 0x00120FA4
	public override float GetBrakeInput()
	{
		return this.BrakeInput;
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x00122DAC File Offset: 0x00120FAC
	public bool GetSteerSpeedMod(float speed)
	{
		return false;
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x00122DB0 File Offset: 0x00120FB0
	public virtual float GetSteerMaxMult(float speed)
	{
		return 1f;
	}

	// Token: 0x06002DDB RID: 11739 RVA: 0x00122DB8 File Offset: 0x00120FB8
	public float GetPerformanceFraction()
	{
		float t = Mathf.InverseLerp(0.25f, 0.5f, base.healthFraction);
		return Mathf.Lerp(0.5f, 1f, t);
	}

	// Token: 0x06002DDC RID: 11740 RVA: 0x00122DEC File Offset: 0x00120FEC
	public float GetFuelFraction()
	{
		if (base.isServer)
		{
			return this.engineController.FuelSystem.GetFuelFraction();
		}
		return this.cachedFuelFraction;
	}

	// Token: 0x06002DDD RID: 11741 RVA: 0x00122E10 File Offset: 0x00121010
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && (this.PlayerIsMounted(player) || !base.IsOn());
	}

	// Token: 0x06002DDE RID: 11742 RVA: 0x00122E34 File Offset: 0x00121034
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && GameInfo.HasAchievements && !old.HasFlag(global::BaseEntity.Flags.On) && next.HasFlag(global::BaseEntity.Flags.On))
		{
			global::BasePlayer driver = base.GetDriver();
			if (driver != null && driver.FindTrigger<global::TriggerSnowmobileAchievement>() != null)
			{
				driver.GiveAchievement("DRIVE_SNOWMOBILE", false);
			}
		}
	}

	// Token: 0x06002DDF RID: 11743 RVA: 0x00122EA8 File Offset: 0x001210A8
	private bool CanPlayerSeeMountPoint(global::BasePlayer player)
	{
		return !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position, 0.25f, 2162688, QueryTriggerInteraction.UseGlobal) && !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position + Vector3.up * 0.5f, 0.25f, 2162688, QueryTriggerInteraction.UseGlobal);
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06002DE0 RID: 11744 RVA: 0x00122F1C File Offset: 0x0012111C
	// (set) Token: 0x06002DE1 RID: 11745 RVA: 0x00122F24 File Offset: 0x00121124
	public float SteerInput
	{
		get
		{
			return this._steer;
		}
		protected set
		{
			this._steer = Mathf.Clamp(value, -1f, 1f);
		}
	}

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06002DE2 RID: 11746 RVA: 0x00122F3C File Offset: 0x0012113C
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

	// Token: 0x06002DE3 RID: 11747 RVA: 0x00122F54 File Offset: 0x00121154
	public float GetSteerInput()
	{
		return this.SteerInput;
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x00122F5C File Offset: 0x0012115C
	public override void ServerInit()
	{
		base.ServerInit();
		this.timeSinceLastUsed = 0f;
		this.rigidBody.centerOfMass = this.centreOfMassTransform.localPosition;
		this.rigidBody.inertiaTensor = new Vector3(450f, 200f, 200f);
		this.carPhysics = new global::CarPhysics<global::Snowmobile>(this, base.transform, this.rigidBody, this.carSettings);
		this.serverTerrainHandler = new global::VehicleTerrainHandler(this);
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.15f, 0.02f);
		base.InvokeRandomized(new Action(this.SnowmobileDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x0012302C File Offset: 0x0012122C
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("Snowmobile.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			float speed = this.GetSpeed();
			this.carPhysics.FixedUpdate(UnityEngine.Time.fixedDeltaTime, speed);
			this.serverTerrainHandler.FixedUpdate();
			if (base.IsOn())
			{
				float fuelPerSecond = Mathf.Lerp(this.idleFuelPerSec, this.maxFuelPerSec, Mathf.Abs(this.ThrottleInput));
				this.engineController.TickFuel(fuelPerSecond);
			}
			this.engineController.CheckEngineState();
			RaycastHit raycastHit;
			if (!this.carPhysics.IsGrounded() && UnityEngine.Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 10f, 1218511105, QueryTriggerInteraction.Ignore))
			{
				Vector3 vector = raycastHit.normal;
				Vector3 right = base.transform.right;
				right.y = 0f;
				vector = Vector3.ProjectOnPlane(vector, right);
				float num = Vector3.Angle(vector, Vector3.up);
				float angle = this.rigidBody.angularVelocity.magnitude * 57.29578f * this.airControlStability / this.airControlPower;
				if (num <= 45f)
				{
					Vector3 torque = Vector3.Cross(Quaternion.AngleAxis(angle, this.rigidBody.angularVelocity) * base.transform.up, vector) * this.airControlPower * this.airControlPower;
					this.rigidBody.AddTorque(torque);
				}
			}
			this.hurtTriggerFront.gameObject.SetActive(speed > this.hurtTriggerMinSpeed);
			this.hurtTriggerRear.gameObject.SetActive(speed < -this.hurtTriggerMinSpeed);
		}
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x001231F8 File Offset: 0x001213F8
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		if (!base.IsDriver(player))
		{
			return;
		}
		this.timeSinceLastUsed = 0f;
		if (inputState.IsDown(global::BUTTON.FIRE_THIRD))
		{
			this.SteerInput += inputState.MouseDelta().x * 0.1f;
		}
		else
		{
			this.SteerInput = 0f;
			if (inputState.IsDown(global::BUTTON.LEFT))
			{
				this.SteerInput = -1f;
			}
			else if (inputState.IsDown(global::BUTTON.RIGHT))
			{
				this.SteerInput = 1f;
			}
		}
		float num = 0f;
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			num = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			num = -1f;
		}
		this.ThrottleInput = 0f;
		this.BrakeInput = 0f;
		if (this.GetSpeed() > 3f && num < -0.1f)
		{
			this.ThrottleInput = 0f;
			this.BrakeInput = -num;
		}
		else
		{
			this.ThrottleInput = num;
			this.BrakeInput = 0f;
		}
		if (this.engineController.IsOff && ((inputState.IsDown(global::BUTTON.FORWARD) && !inputState.WasDown(global::BUTTON.FORWARD)) || (inputState.IsDown(global::BUTTON.BACKWARD) && !inputState.WasDown(global::BUTTON.BACKWARD))))
		{
			this.engineController.TryStartEngine(player);
		}
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00123338 File Offset: 0x00121538
	public float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		float maxDriveForce = this.GetMaxDriveForce();
		float bias = Mathf.Lerp(0.3f, 0.75f, this.GetPerformanceFraction());
		float num = MathEx.BiasedLerp(1f - absSpeed / topSpeed, bias);
		return maxDriveForce * num;
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x00123374 File Offset: 0x00121574
	public override float GetModifiedDrag()
	{
		float num = base.GetModifiedDrag();
		if (!global::Snowmobile.allTerrain)
		{
			global::VehicleTerrainHandler.Surface onSurface = this.serverTerrainHandler.OnSurface;
			if (this.serverTerrainHandler.IsGrounded && onSurface != global::VehicleTerrainHandler.Surface.Frictionless && onSurface != global::VehicleTerrainHandler.Surface.Sand && onSurface != global::VehicleTerrainHandler.Surface.Snow && onSurface != global::VehicleTerrainHandler.Surface.Ice)
			{
				float num2 = Mathf.Max(num, this.badTerrainDrag);
				if (num2 <= this.prevTerrainModDrag)
				{
					num = this.prevTerrainModDrag;
				}
				else
				{
					num = Mathf.MoveTowards(this.prevTerrainModDrag, num2, 0.33f * this.timeSinceTerrainModCheck);
				}
				this.prevTerrainModDrag = num;
			}
			else
			{
				this.prevTerrainModDrag = 0f;
			}
		}
		this.timeSinceTerrainModCheck = 0f;
		this.InSlowMode = (num >= this.badTerrainDrag);
		return num;
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x0012342C File Offset: 0x0012162C
	public override float AntiHackVelocity()
	{
		return Mathf.Max(this.GetMaxForwardSpeed() * 1.3f, 30f);
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x00123444 File Offset: 0x00121644
	public global::CarWheel[] GetWheels()
	{
		if (this.wheels == null)
		{
			this.wheels = new global::CarWheel[]
			{
				this.wheelSkiFL,
				this.wheelSkiFR,
				this.wheelTreadFL,
				this.wheelTreadFR,
				this.wheelTreadRL,
				this.wheelTreadRR
			};
		}
		return this.wheels;
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x001234A4 File Offset: 0x001216A4
	public float GetWheelsMidPos()
	{
		return (this.wheelSkiFL.wheelCollider.transform.localPosition.z - this.wheelTreadRL.wheelCollider.transform.localPosition.z) * 0.5f;
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x001234E4 File Offset: 0x001216E4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.snowmobile = Facepunch.Pool.Get<ProtoBuf.Snowmobile>();
		info.msg.snowmobile.steerInput = this.SteerInput;
		info.msg.snowmobile.driveWheelVel = this.DriveWheelVelocity;
		info.msg.snowmobile.throttleInput = this.ThrottleInput;
		info.msg.snowmobile.brakeInput = this.BrakeInput;
		info.msg.snowmobile.storageID = this.itemStorageInstance.uid;
		info.msg.snowmobile.fuelStorageID = this.GetFuelSystem().GetInstanceID();
		info.msg.snowmobile.fuelFraction = this.GetFuelFraction();
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x001235AC File Offset: 0x001217AC
	public override int StartingFuelUnits()
	{
		return 0;
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x001235B0 File Offset: 0x001217B0
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && this.isSpawned && child.prefabID == this.itemStoragePrefab.GetEntity().prefabID)
		{
			this.itemStorageInstance.Set((global::StorageContainer)child);
		}
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x00123600 File Offset: 0x00121800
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

	// Token: 0x06002DF0 RID: 11760 RVA: 0x00123644 File Offset: 0x00121844
	public override bool MeetsEngineRequirements()
	{
		return base.HasDriver();
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x0012364C File Offset: 0x0012184C
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (global::Snowmobile.allowPassengerOnly)
		{
			base.AttemptMount(player, doMountChecks);
			return;
		}
		if (!this.MountEligable(player))
		{
			return;
		}
		if (!this.CanPlayerSeeMountPoint(player))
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

	// Token: 0x06002DF2 RID: 11762 RVA: 0x001236CC File Offset: 0x001218CC
	public void SnowmobileDecay()
	{
		if (this.IsDead())
		{
			return;
		}
		if (this.timeSinceLastUsed < 2700f)
		{
			return;
		}
		float num = this.IsOutside() ? global::Snowmobile.outsideDecayMinutes : float.PositiveInfinity;
		if (!float.IsPositiveInfinity(num))
		{
			float num2 = 1f / num;
			base.Hurt(this.MaxHealth() * num2, Rust.DamageType.Decay, this, false);
		}
	}

	// Token: 0x06002DF3 RID: 11763 RVA: 0x0012372C File Offset: 0x0012192C
	public global::StorageContainer GetItemContainer()
	{
		global::BaseEntity baseEntity = this.itemStorageInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x06002DF4 RID: 11764 RVA: 0x00123764 File Offset: 0x00121964
	private void UpdateClients()
	{
		if (base.HasDriver())
		{
			int num = (int)((byte)((this.ThrottleInput + 1f) * 7f));
			byte b = (byte)(this.BrakeInput * 15f);
			byte arg = (byte)(num + ((int)b << 4));
			base.ClientRPC(global::RpcTarget.NetworkGroup("SnowmobileUpdate"), this.SteerInput, arg, this.DriveWheelVelocity, this.GetFuelFraction());
		}
	}

	// Token: 0x06002DF5 RID: 11765 RVA: 0x001237C4 File Offset: 0x001219C4
	public override void OnEngineStartFailed()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("EngineStartFailed"));
	}

	// Token: 0x06002DF6 RID: 11766 RVA: 0x001237D8 File Offset: 0x001219D8
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		base.ScaleDamageForPlayer(player, info);
		this.riderProtection.Scale(info.damageTypes, 1f);
	}

	// Token: 0x06002DF7 RID: 11767 RVA: 0x001237F8 File Offset: 0x001219F8
	[global::BaseEntity.RPC_Server]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeLooted(player))
		{
			return;
		}
		if (!base.IsDriver(player))
		{
			return;
		}
		this.GetFuelSystem().LootFuel(player);
	}

	// Token: 0x06002DF8 RID: 11768 RVA: 0x0012382C File Offset: 0x00121A2C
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

	// Token: 0x04001992 RID: 6546
	[Header("Snowmobile")]
	[SerializeField]
	private Transform centreOfMassTransform;

	// Token: 0x04001993 RID: 6547
	[SerializeField]
	private global::GameObjectRef itemStoragePrefab;

	// Token: 0x04001994 RID: 6548
	[SerializeField]
	private global::VisualCarWheel wheelSkiFL;

	// Token: 0x04001995 RID: 6549
	[SerializeField]
	private global::VisualCarWheel wheelSkiFR;

	// Token: 0x04001996 RID: 6550
	[SerializeField]
	private global::VisualCarWheel wheelTreadFL;

	// Token: 0x04001997 RID: 6551
	[SerializeField]
	private global::VisualCarWheel wheelTreadFR;

	// Token: 0x04001998 RID: 6552
	[SerializeField]
	private global::VisualCarWheel wheelTreadRL;

	// Token: 0x04001999 RID: 6553
	[SerializeField]
	private global::VisualCarWheel wheelTreadRR;

	// Token: 0x0400199A RID: 6554
	[SerializeField]
	public global::CarSettings carSettings;

	// Token: 0x0400199B RID: 6555
	[SerializeField]
	public int engineKW = 59;

	// Token: 0x0400199C RID: 6556
	[SerializeField]
	public float idleFuelPerSec = 0.03f;

	// Token: 0x0400199D RID: 6557
	[SerializeField]
	public float maxFuelPerSec = 0.15f;

	// Token: 0x0400199E RID: 6558
	[SerializeField]
	public float airControlStability = 10f;

	// Token: 0x0400199F RID: 6559
	[SerializeField]
	public float airControlPower = 40f;

	// Token: 0x040019A0 RID: 6560
	[SerializeField]
	public float badTerrainDrag = 1f;

	// Token: 0x040019A1 RID: 6561
	[SerializeField]
	public global::ProtectionProperties riderProtection;

	// Token: 0x040019A2 RID: 6562
	[SerializeField]
	public float hurtTriggerMinSpeed = 1f;

	// Token: 0x040019A3 RID: 6563
	[SerializeField]
	public global::TriggerHurtNotChild hurtTriggerFront;

	// Token: 0x040019A4 RID: 6564
	[SerializeField]
	public global::TriggerHurtNotChild hurtTriggerRear;

	// Token: 0x040019A5 RID: 6565
	[Header("Snowmobile Visuals")]
	public float minGroundFXSpeed;

	// Token: 0x040019A6 RID: 6566
	[SerializeField]
	private global::SnowmobileChassisVisuals chassisVisuals;

	// Token: 0x040019A7 RID: 6567
	[SerializeField]
	private global::VehicleLight[] lights;

	// Token: 0x040019A8 RID: 6568
	[SerializeField]
	private Transform steeringLeftIK;

	// Token: 0x040019A9 RID: 6569
	[SerializeField]
	private Transform steeringRightIK;

	// Token: 0x040019AA RID: 6570
	[SerializeField]
	private Transform leftFootIK;

	// Token: 0x040019AB RID: 6571
	[SerializeField]
	private Transform rightFootIK;

	// Token: 0x040019AC RID: 6572
	[SerializeField]
	private Transform starterKey;

	// Token: 0x040019AD RID: 6573
	[SerializeField]
	private Vector3 engineOffKeyRot;

	// Token: 0x040019AE RID: 6574
	[SerializeField]
	private Vector3 engineOnKeyRot;

	// Token: 0x040019AF RID: 6575
	[ServerVar(Help = "How long before a snowmobile loses all its health while outside")]
	public static float outsideDecayMinutes = 1440f;

	// Token: 0x040019B0 RID: 6576
	[ServerVar(Help = "Allow mounting as a passenger when there's no driver")]
	public static bool allowPassengerOnly = false;

	// Token: 0x040019B1 RID: 6577
	[ServerVar(Help = "If true, snowmobile goes fast on all terrain types")]
	public static bool allTerrain = false;

	// Token: 0x040019B2 RID: 6578
	private float _throttle;

	// Token: 0x040019B3 RID: 6579
	private float _brake;

	// Token: 0x040019B4 RID: 6580
	private float _mass = -1f;

	// Token: 0x040019B5 RID: 6581
	public const global::BaseEntity.Flags Flag_Slowmode = global::BaseEntity.Flags.Reserved8;

	// Token: 0x040019B6 RID: 6582
	private global::EntityRef<global::StorageContainer> itemStorageInstance;

	// Token: 0x040019B7 RID: 6583
	private float cachedFuelFraction;

	// Token: 0x040019B8 RID: 6584
	private const float FORCE_MULTIPLIER = 10f;

	// Token: 0x040019B9 RID: 6585
	private float _steer;

	// Token: 0x040019BA RID: 6586
	public global::CarPhysics<global::Snowmobile> carPhysics;

	// Token: 0x040019BB RID: 6587
	public global::VehicleTerrainHandler serverTerrainHandler;

	// Token: 0x040019BC RID: 6588
	private global::CarWheel[] wheels;

	// Token: 0x040019BD RID: 6589
	public TimeSince timeSinceLastUsed;

	// Token: 0x040019BE RID: 6590
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x040019BF RID: 6591
	public float prevTerrainModDrag;

	// Token: 0x040019C0 RID: 6592
	public TimeSince timeSinceTerrainModCheck;
}
