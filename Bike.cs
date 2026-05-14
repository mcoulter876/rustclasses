using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200015B RID: 347
public class Bike : global::GroundVehicle, global::VehicleChassisVisuals<global::Bike>.IClientWheelUser, IPrefabPreProcess, global::CarPhysics<global::Bike>.ICar, global::TriggerHurtNotChild.IHurtTriggerUser
{
	// Token: 0x06001A7B RID: 6779 RVA: 0x0009EA14 File Offset: 0x0009CC14
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Bike.OnRpcMessage", 0))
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

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06001A7C RID: 6780 RVA: 0x0009EB48 File Offset: 0x0009CD48
	// (set) Token: 0x06001A7D RID: 6781 RVA: 0x0009EB64 File Offset: 0x0009CD64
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

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06001A7E RID: 6782 RVA: 0x0009EB7C File Offset: 0x0009CD7C
	// (set) Token: 0x06001A7F RID: 6783 RVA: 0x0009EB84 File Offset: 0x0009CD84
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

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06001A80 RID: 6784 RVA: 0x0009EB9C File Offset: 0x0009CD9C
	public bool IsBraking
	{
		get
		{
			return this.BrakeInput > 0f;
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06001A81 RID: 6785 RVA: 0x0009EBAC File Offset: 0x0009CDAC
	// (set) Token: 0x06001A82 RID: 6786 RVA: 0x0009EBBC File Offset: 0x0009CDBC
	public bool SprintInput
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
		private set
		{
			if (this.SprintInput != value)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved6, value, false, true);
			}
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06001A83 RID: 6787 RVA: 0x0009EBD8 File Offset: 0x0009CDD8
	// (set) Token: 0x06001A84 RID: 6788 RVA: 0x0009EBE8 File Offset: 0x0009CDE8
	public bool DuckInput
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved8);
		}
		private set
		{
			if (this.DuckInput != value)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved8, value, false, true);
			}
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06001A85 RID: 6789 RVA: 0x0009EC04 File Offset: 0x0009CE04
	public bool CanSprint
	{
		get
		{
			return this.poweredBy == global::Bike.PoweredBy.Human;
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06001A86 RID: 6790 RVA: 0x0009EC10 File Offset: 0x0009CE10
	// (set) Token: 0x06001A87 RID: 6791 RVA: 0x0009EC20 File Offset: 0x0009CE20
	public bool IsSprinting
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved9);
		}
		private set
		{
			if (this.IsSprinting != value)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved9, value, false, true);
			}
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06001A88 RID: 6792 RVA: 0x0009EC3C File Offset: 0x0009CE3C
	// (set) Token: 0x06001A89 RID: 6793 RVA: 0x0009EC44 File Offset: 0x0009CE44
	public float SprintPercentRemaining { get; protected set; }

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06001A8A RID: 6794 RVA: 0x0009EC50 File Offset: 0x0009CE50
	// (set) Token: 0x06001A8B RID: 6795 RVA: 0x0009EC60 File Offset: 0x0009CE60
	public bool IsBunnyhopping
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved10);
		}
		private set
		{
			if (this.IsBunnyhopping != value)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved10, value, false, true);
			}
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06001A8C RID: 6796 RVA: 0x0009EC7C File Offset: 0x0009CE7C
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

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06001A8D RID: 6797 RVA: 0x0009EC98 File Offset: 0x0009CE98
	public override float DriveWheelVelocity
	{
		get
		{
			if (base.isServer)
			{
				float num = this.carPhysics.DriveWheelVelocity;
				if (this.inBurnoutMode && this.ThrottleInput > 0.1f)
				{
					num += this.ThrottleInput * 20f;
				}
				return num;
			}
			return 0f;
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06001A8E RID: 6798 RVA: 0x0009ECE4 File Offset: 0x0009CEE4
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

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06001A8F RID: 6799 RVA: 0x0009ED00 File Offset: 0x0009CF00
	public float SidecarAngle
	{
		get
		{
			if (base.isServer)
			{
				return this.sidecarPhysicsHinge.localEulerAngles.z;
			}
			return 0f;
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06001A90 RID: 6800 RVA: 0x0009ED20 File Offset: 0x0009CF20
	public float MaxSteerAngle
	{
		get
		{
			return this.carSettings.maxSteerAngle;
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06001A91 RID: 6801 RVA: 0x0009ED30 File Offset: 0x0009CF30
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

	// Token: 0x06001A92 RID: 6802 RVA: 0x0009ED4C File Offset: 0x0009CF4C
	public override void PreInitShared()
	{
		this.hasExtraWheel = (this.wheelExtra.wheelCollider != null);
		this.hasSidecar = (this.sidecarPhysicsHinge != null);
		this.hasDamageFX = (this.fxMediumDamage != null);
		base.PreInitShared();
	}

	// Token: 0x06001A93 RID: 6803 RVA: 0x0009ED9C File Offset: 0x0009CF9C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.bike == null)
		{
			return;
		}
		this.engineController.FuelSystem.SetInstanceID(info.msg.bike.fuelStorageID);
		this.cachedFuelFraction = info.msg.bike.fuelFraction;
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x0009EDF4 File Offset: 0x0009CFF4
	public float GetMaxDriveForce()
	{
		float num = (float)this.engineKW * 10f * this.GetPerformanceFraction();
		if (this.IsSprinting)
		{
			num *= 1f + this.sprintBoostPercent;
		}
		return num;
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x0009EE30 File Offset: 0x0009D030
	public override float GetMaxForwardSpeed()
	{
		float num = this.GetMaxDriveForce() / this.Mass * 15f;
		if (this.IsSprinting)
		{
			num *= 1f + this.sprintBoostPercent;
		}
		return num;
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x0009EE6C File Offset: 0x0009D06C
	public override float GetThrottleInput()
	{
		return this.ThrottleInput;
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x0009EE74 File Offset: 0x0009D074
	public override float GetBrakeInput()
	{
		return this.BrakeInput;
	}

	// Token: 0x06001A98 RID: 6808 RVA: 0x0009EE7C File Offset: 0x0009D07C
	public float GetPerformanceFraction()
	{
		float t = Mathf.InverseLerp(0.25f, 0.5f, base.healthFraction);
		return Mathf.Lerp(0.5f, 1f, t);
	}

	// Token: 0x06001A99 RID: 6809 RVA: 0x0009EEB0 File Offset: 0x0009D0B0
	public float GetFuelFraction()
	{
		if (base.isServer)
		{
			return Mathf.Clamp01((float)this.engineController.FuelSystem.GetFuelAmount() / 100f);
		}
		return this.cachedFuelFraction;
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x0009EEE0 File Offset: 0x0009D0E0
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && (!this.AnyMounted() || (this.PlayerIsMounted(player) && player.modelState.poseType == 26));
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x0009EF14 File Offset: 0x0009D114
	protected override global::IFuelSystem CreateFuelSystem()
	{
		if (this.poweredBy == global::Bike.PoweredBy.Fuel)
		{
			return base.CreateFuelSystem();
		}
		return new global::HumanFuelSystem(base.isServer, this, this.percentFood);
	}

	// Token: 0x06001A9C RID: 6812 RVA: 0x0009EF38 File Offset: 0x0009D138
	private bool CanPlayerSeeMountPoint(global::BasePlayer player)
	{
		return !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position, 0.25f, 2162688, QueryTriggerInteraction.UseGlobal) && !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position + Vector3.up * 0.5f, 0.25f, 2162688, QueryTriggerInteraction.UseGlobal);
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06001A9D RID: 6813 RVA: 0x0009EFAC File Offset: 0x0009D1AC
	// (set) Token: 0x06001A9E RID: 6814 RVA: 0x0009EFB4 File Offset: 0x0009D1B4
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

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06001A9F RID: 6815 RVA: 0x0009EFCC File Offset: 0x0009D1CC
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

	// Token: 0x06001AA0 RID: 6816 RVA: 0x0009EFE4 File Offset: 0x0009D1E4
	public float GetSteerInput()
	{
		return this.SteerInput;
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x0009EFEC File Offset: 0x0009D1EC
	public override void ServerInit()
	{
		base.ServerInit();
		this.timeSinceLastUsed = 0f;
		this.rigidBody.centerOfMass = this.centreOfMassTransform.localPosition;
		this.rigidBody.inertiaTensor = this.customInertiaTensor;
		this.carPhysics = new global::CarPhysics<global::Bike>(this, base.transform, this.rigidBody, this.carSettings);
		this.serverTerrainHandler = new global::VehicleTerrainHandler(this);
		this.SprintPercentRemaining = 1f;
		base.InvokeRandomized(new Action(this.UpdateClients), 0f, 0.1f, 0.01f);
		base.InvokeRandomized(new Action(this.BikeDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x0009F0B8 File Offset: 0x0009D2B8
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (base.isServer)
		{
			this.ProcessCollision(collision, this.sidecarRigidBody);
		}
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x0009F0D0 File Offset: 0x0009D2D0
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("Bike.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			float speed = this.GetSpeed();
			this.carPhysics.FixedUpdate(UnityEngine.Time.fixedDeltaTime, speed);
			this.serverTerrainHandler.FixedUpdate();
			bool flag = false;
			if (base.IsOn())
			{
				this.inBurnoutMode = false;
				float fuelPerSecond = Mathf.Lerp(this.idleFuelPerSec, this.maxFuelPerSec, Mathf.Abs(this.ThrottleInput));
				this.engineController.TickFuel(fuelPerSecond);
				if (this.CanSprint && this.carPhysics.IsGrounded() && this.WantsSprint(speed))
				{
					this.SprintPercentRemaining -= UnityEngine.Time.deltaTime / this.sprintTime;
					this.SprintPercentRemaining = Mathf.Clamp01(this.SprintPercentRemaining);
					flag = (this.SprintPercentRemaining > 0f);
				}
				bool flag2 = this.DuckInput || (this.ThrottleInput > 0f && this.BrakeInput > 0f);
				if (this.poweredBy == global::Bike.PoweredBy.Fuel && this.carPhysics.IsGrounded() && flag2)
				{
					this.inBurnoutMode = true;
				}
			}
			this.engineController.CheckEngineState();
			if (this.CanSprint && !flag && this.SprintPercentRemaining < 1f)
			{
				this.SprintPercentRemaining += UnityEngine.Time.deltaTime / this.sprintRegenTime;
				this.SprintPercentRemaining = Mathf.Clamp01(this.SprintPercentRemaining);
			}
			this.IsSprinting = flag;
			bool flag3 = this.rigidBody.IsSleeping();
			if (!flag3)
			{
				this.AwakeBikePhysicsTick(speed);
			}
			RigidbodyConstraints rigidbodyConstraints = flag3 ? RigidbodyConstraints.FreezeRotationZ : RigidbodyConstraints.None;
			if (this.rigidBody.constraints != rigidbodyConstraints)
			{
				this.rigidBody.constraints = rigidbodyConstraints;
				if (this.rigidBody.constraints == RigidbodyConstraints.None)
				{
					this.rigidBody.inertiaTensor = this.customInertiaTensor;
				}
			}
			this.hurtTriggerFront.gameObject.SetActive(speed > this.hurtTriggerMinSpeed);
			this.hurtTriggerRear.gameObject.SetActive(speed < -this.hurtTriggerMinSpeed);
			if (this.hasSidecar)
			{
				if (this.rigidBody.isKinematic != this.sidecarRigidBody.isKinematic)
				{
					this.sidecarRigidBody.isKinematic = this.rigidBody.isKinematic;
				}
				if (this.rigidBody.IsSleeping() != this.sidecarRigidBody.IsSleeping())
				{
					if (this.rigidBody.IsSleeping())
					{
						this.sidecarRigidBody.Sleep();
					}
					else
					{
						this.sidecarRigidBody.WakeUp();
					}
				}
			}
			if (this.carPhysics.IsGrounded() && this.timeSinceLastBunnyhop >= 0.5f)
			{
				this.IsBunnyhopping = false;
			}
		}
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x0009F394 File Offset: 0x0009D594
	protected virtual void AwakeBikePhysicsTick(float speed)
	{
		if (this.rigidBody.isKinematic)
		{
			return;
		}
		bool flag = this.carPhysics.IsGrounded();
		if (this.snowmobileDrivingStyle)
		{
			if (!this.carPhysics.IsGrounded())
			{
				this.StabiliseSnowmobileStyle();
				this.PDPitchStab();
			}
		}
		else
		{
			this.PDPitchStab();
			this.PDDirectionStab();
			this.PDRollStab(speed);
		}
		float num = 0f;
		if (!flag)
		{
			if (this.SprintInput && !this.DuckInput)
			{
				num = -this.airControlTorquePower;
			}
			else if (this.DuckInput && !this.SprintInput)
			{
				num = this.airControlTorquePower;
			}
		}
		if (num != 0f)
		{
			this.rigidBody.AddRelativeTorque(num, 0f, 0f, ForceMode.VelocityChange);
		}
		if (this.hasSidecar)
		{
			this.duplicateSidecarCapsule.SetPositionAndRotation(this.realSidecarCapsule.position, this.realSidecarCapsule.rotation);
		}
	}

	// Token: 0x06001AA5 RID: 6821 RVA: 0x0009F474 File Offset: 0x0009D674
	private void PDPitchStab()
	{
		float num = base.transform.localEulerAngles.x;
		if (num > 180f)
		{
			num -= 360f;
		}
		float num2 = -num;
		float num3 = num2;
		float num4 = (num2 - this.prevPitchStabError) / UnityEngine.Time.fixedDeltaTime;
		float x = this.pitchStabP * num3 + this.pitchStabD * num4;
		this.rigidBody.AddRelativeTorque(x, 0f, 0f, ForceMode.VelocityChange);
		this.prevPitchStabError = num2;
	}

	// Token: 0x06001AA6 RID: 6822 RVA: 0x0009F4E8 File Offset: 0x0009D6E8
	private void PDDirectionStab()
	{
		Vector3 angularVelocity = this.rigidBody.angularVelocity;
		float num = this.carPhysics.IsGrounded() ? (0.05f + Mathf.Abs(this.SteerAngle) * 0.15f) : 0.05f;
		angularVelocity.y = Mathf.Clamp(angularVelocity.y, -num, num);
		this.rigidBody.angularVelocity = angularVelocity;
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x0009F550 File Offset: 0x0009D750
	private void PDRollStab(float speed)
	{
		float num = (speed >= 0f) ? speed : (-speed * 0.33f);
		float num2 = -(this.SteerAngle / this.MaxSteerAngle * Mathf.Clamp01(num / this.maxLeanSpeed));
		if (num2 < 0f)
		{
			num2 *= this.rightMaxLean;
		}
		else
		{
			num2 *= this.leftMaxLean;
		}
		float num3 = base.transform.localEulerAngles.z;
		if (num3 > 180f)
		{
			num3 -= 360f;
		}
		float num4 = num2 - num3;
		float num5 = num4;
		float num6 = -(this.AngleDifference(num3, this.prevRollStabRoll) / UnityEngine.Time.fixedDeltaTime);
		float z = this.twoWheelRollStabP * num5 + this.twoWheelRollStabD * num6;
		this.rigidBody.AddRelativeTorque(0f, 0f, z, ForceMode.VelocityChange);
		this.prevRollStabError = num4;
		this.prevRollStabRoll = num3;
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x0009F624 File Offset: 0x0009D824
	private float AngleDifference(float a, float b)
	{
		return (a - b + 540f) % 360f - 180f;
	}

	// Token: 0x06001AA9 RID: 6825 RVA: 0x0009F63C File Offset: 0x0009D83C
	private void StabiliseSnowmobileStyle()
	{
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 10f, 1218511105, QueryTriggerInteraction.Ignore))
		{
			Vector3 vector = raycastHit.normal;
			Vector3 right = base.transform.right;
			right.y = 0f;
			vector = Vector3.ProjectOnPlane(vector, right);
			float num = Vector3.Angle(vector, Vector3.up);
			float angle = this.rigidBody.angularVelocity.magnitude * 57.29578f * this.manyWheelStabD / this.manyWheelStabP;
			if (num <= 45f)
			{
				Vector3 direction = Vector3.Cross(Quaternion.AngleAxis(angle, this.rigidBody.angularVelocity) * base.transform.up, vector) * this.manyWheelStabP * this.manyWheelStabP;
				Vector3 torque = this.rigidBody.transform.InverseTransformDirection(direction);
				this.rigidBody.AddRelativeTorque(torque);
			}
		}
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x0009F734 File Offset: 0x0009D934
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
		bool flag = inputState.IsDown(global::BUTTON.FORWARD);
		bool flag2 = inputState.IsDown(global::BUTTON.BACKWARD);
		this.BrakeInput = 0f;
		if (this.GetSpeed() > 3f)
		{
			this.ThrottleInput = (flag ? 1f : 0f);
			this.BrakeInput = (flag2 ? 1f : 0f);
		}
		else
		{
			this.ThrottleInput = (flag ? 1f : (flag2 ? -1f : 0f));
		}
		this.SprintInput = inputState.IsDown(global::BUTTON.SPRINT);
		this.DuckInput = inputState.IsDown(global::BUTTON.DUCK);
		if (this.engineController.IsOff && (inputState.WasJustPressed(global::BUTTON.FORWARD) || inputState.WasJustPressed(global::BUTTON.BACKWARD)))
		{
			this.engineController.TryStartEngine(player);
		}
		if (this.hasBell && inputState.WasJustPressed(global::BUTTON.FIRE_PRIMARY) && this.timeSinceBellDing > 1f)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("RingBell"));
			this.timeSinceBellDing = 0f;
		}
		if (this.hasBunnyhop && inputState.WasJustPressed(global::BUTTON.FIRE_SECONDARY) && this.CanBunnyHop())
		{
			this.DoBunnyHop();
		}
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x0009F8E8 File Offset: 0x0009DAE8
	private bool CanBunnyHop()
	{
		return this.timeSinceLastBunnyhop > 3f && this.carPhysics.IsGrounded() && !this.engineController.IsWaterlogged() && (double)this.SprintPercentRemaining >= 0.1;
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x0009F938 File Offset: 0x0009DB38
	private void DoBunnyHop()
	{
		this.IsBunnyhopping = true;
		float num = Mathf.Min(Mathf.Abs(this.GetSpeed() * 0.3f) * this.SprintPercentRemaining * this.GetPerformanceFraction(), 10f);
		Vector3 force = Vector3.up * (2.5f + num);
		this.rigidBody.AddRelativeForce(force, ForceMode.VelocityChange);
		this.SprintPercentRemaining -= 0.1f;
		this.SprintPercentRemaining = Mathf.Clamp01(this.SprintPercentRemaining);
		this.timeSinceLastBunnyhop = 0f;
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x0009F9C8 File Offset: 0x0009DBC8
	public float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		float maxDriveForce = this.GetMaxDriveForce();
		float bias = Mathf.Lerp(0.3f, 0.75f, this.GetPerformanceFraction());
		float num = MathEx.BiasedLerp(1f - absSpeed / topSpeed, bias);
		return maxDriveForce * num;
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x0009FA04 File Offset: 0x0009DC04
	public bool GetSteerSpeedMod(float speed)
	{
		return this.inBurnoutMode;
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x0009FA0C File Offset: 0x0009DC0C
	public virtual float GetSteerMaxMult(float speed)
	{
		if (speed < 0f)
		{
			return 0.5f;
		}
		if (!this.inBurnoutMode)
		{
			return 1f;
		}
		return 1.35f;
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x0009FA30 File Offset: 0x0009DC30
	public override float AntiHackVelocity()
	{
		return Mathf.Max(this.GetMaxForwardSpeed() * 1.3f, 30f);
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x0009FA48 File Offset: 0x0009DC48
	public global::CarWheel[] GetWheels()
	{
		if (this.wheels == null)
		{
			if (this.hasExtraWheel)
			{
				this.wheels = new global::CarWheel[]
				{
					this.wheelFront,
					this.wheelRear,
					this.wheelExtra
				};
			}
			else
			{
				this.wheels = new global::CarWheel[]
				{
					this.wheelFront,
					this.wheelRear
				};
			}
		}
		return this.wheels;
	}

	// Token: 0x06001AB2 RID: 6834 RVA: 0x0009FAB4 File Offset: 0x0009DCB4
	public float GetWheelsMidPos()
	{
		return (this.wheelFront.wheelCollider.transform.localPosition.z - this.wheelRear.wheelCollider.transform.localPosition.z) * 0.5f;
	}

	// Token: 0x06001AB3 RID: 6835 RVA: 0x0009FAF4 File Offset: 0x0009DCF4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.bike = Facepunch.Pool.Get<ProtoBuf.Bike>();
		info.msg.bike.steerInput = this.SteerAngle;
		info.msg.bike.driveWheelVel = this.DriveWheelVelocity;
		info.msg.bike.throttleInput = this.ThrottleInput;
		info.msg.bike.brakeInput = this.BrakeInput;
		info.msg.bike.fuelStorageID = this.GetFuelSystem().GetInstanceID();
		info.msg.bike.fuelFraction = this.GetFuelFraction();
		if (this.hasSidecar)
		{
			info.msg.bike.sidecarAngle = this.SidecarAngle;
			info.msg.bike.time = this.GetNetworkTime();
		}
	}

	// Token: 0x06001AB4 RID: 6836 RVA: 0x0009FBD8 File Offset: 0x0009DDD8
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		this.shouldBypassClippingChecks = false;
		if (newParent != null)
		{
			if (!base.HasDriver())
			{
				return;
			}
			if (newParent.GetComponentInChildren<global::TriggerParentEnclosed>() != null)
			{
				this.shouldBypassClippingChecks = true;
			}
		}
	}

	// Token: 0x06001AB5 RID: 6837 RVA: 0x0009FC10 File Offset: 0x0009DE10
	public override void SeatClippedWorld(global::BaseMountable mountable)
	{
		if (this.shouldBypassClippingChecks)
		{
			return;
		}
		base.SeatClippedWorld(mountable);
	}

	// Token: 0x06001AB6 RID: 6838 RVA: 0x0009FC24 File Offset: 0x0009DE24
	public override void DoCollisionDamage(global::BaseEntity hitEntity, float damage)
	{
		this.lastCrashDamage = damage;
		if (global::Bike.doPlayerDamage && damage > this.playerDamageThreshold)
		{
			float num = (damage > this.playerDeathThreshold) ? 9999f : ((damage - this.playerDamageThreshold) / 2f);
			float num2 = (damage > this.playerDeathThreshold) ? 9999f : (num * 0.5f);
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
			{
				if (mountPointInfo.mountable != null)
				{
					global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
					if (mounted != null)
					{
						float num3 = mountPointInfo.isDriver ? num : num2;
						mounted.Hurt(num3, Rust.DamageType.Collision, this, false);
						if (num3 > global::Bike.playerDamageRagdollTheshold && !mounted.IsDead())
						{
							Vector3 mountRagdollVelocity = this.GetMountRagdollVelocity(mounted);
							mounted.Ragdoll(mountRagdollVelocity, true, false, false, null);
						}
					}
				}
			}
		}
		base.DoCollisionDamage(hitEntity, damage);
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x0009FD38 File Offset: 0x0009DF38
	public override Vector3 GetMountRagdollVelocity(global::BasePlayer player)
	{
		float d = Mathf.Clamp(this.lastCrashDamage, 0f, 75f);
		return base.transform.forward * d * 0.25f;
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x0009FD78 File Offset: 0x0009DF78
	public override int StartingFuelUnits()
	{
		return 0;
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x0009FD7C File Offset: 0x0009DF7C
	public override bool MeetsEngineRequirements()
	{
		return base.HasDriver();
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x0009FD84 File Offset: 0x0009DF84
	public void BikeDecay()
	{
		if (this.IsDead())
		{
			return;
		}
		if (this.timeSinceLastUsed < 2700f)
		{
			return;
		}
		float num = this.IsOutside() ? global::Bike.outsideDecayMinutes : float.PositiveInfinity;
		if (!float.IsPositiveInfinity(num))
		{
			float num2 = 1f / num;
			base.Hurt(this.MaxHealth() * num2, Rust.DamageType.Decay, this, false);
		}
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x0009FDE4 File Offset: 0x0009DFE4
	public override float GetModifiedDrag()
	{
		float num = base.GetModifiedDrag();
		if (!base.IsOn() && !base.HasDriver())
		{
			num = Mathf.Max(num, 0.5f);
		}
		return num;
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x0009FE18 File Offset: 0x0009E018
	private void UpdateClients()
	{
		if (base.HasDriver())
		{
			int num = (int)((byte)((this.ThrottleInput + 1f) * 7f));
			byte b = (byte)(this.BrakeInput * 15f);
			byte throttleAndBrake = (byte)(num + ((int)b << 4));
			this.SendClientRPC(throttleAndBrake);
		}
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x0009FE5C File Offset: 0x0009E05C
	public virtual void SendClientRPC(byte throttleAndBrake)
	{
		if (this.hasSidecar)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("BikeUpdateSC"), this.GetNetworkTime(), this.SteerAngle, throttleAndBrake, this.DriveWheelVelocity, this.GetFuelFraction(), this.SidecarAngle);
			return;
		}
		if (this.CanSprint)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("BikeUpdateSP"), this.GetNetworkTime(), this.SteerAngle, throttleAndBrake, this.DriveWheelVelocity, this.GetFuelFraction(), this.SprintPercentRemaining);
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("BikeUpdate"), this.GetNetworkTime(), this.SteerAngle, throttleAndBrake, this.DriveWheelVelocity, this.GetFuelFraction());
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x0009FF04 File Offset: 0x0009E104
	public override void OnEngineStartFailed()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("EngineStartFailed"));
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x0009FF18 File Offset: 0x0009E118
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		base.ScaleDamageForPlayer(player, info);
		if (info.UseProtection)
		{
			this.riderProtection.Scale(info.damageTypes, 1f);
		}
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x0009FF40 File Offset: 0x0009E140
	private bool WantsSprint(float speed)
	{
		if (this.SprintInput)
		{
			return true;
		}
		if (speed > 5f || this.ThrottleInput <= 0.5f || this.BrakeInput > 0f)
		{
			return false;
		}
		float num = base.transform.localEulerAngles.x;
		if (num > 180f)
		{
			num -= 360f;
		}
		bool result = this.wasWantingSlopeSprint ? (num <= -18f) : (num <= -23f);
		this.wasWantingSlopeSprint = result;
		return result;
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x0009FFC8 File Offset: 0x0009E1C8
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (!this.CanPlayerSeeMountPoint(player))
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x0009FFDC File Offset: 0x0009E1DC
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

	// Token: 0x04000B46 RID: 2886
	public static Translate.Phrase sprintPhrase = new Translate.Phrase("sprint", "Sprint");

	// Token: 0x04000B47 RID: 2887
	public static Translate.Phrase boostPhrase = new Translate.Phrase("boost", "Boost");

	// Token: 0x04000B48 RID: 2888
	[Header("Bike")]
	[SerializeField]
	private Transform centreOfMassTransform;

	// Token: 0x04000B49 RID: 2889
	[SerializeField]
	private global::VisualCarWheel wheelFront;

	// Token: 0x04000B4A RID: 2890
	[SerializeField]
	private global::VisualCarWheel wheelRear;

	// Token: 0x04000B4B RID: 2891
	[SerializeField]
	private global::VisualCarWheel wheelExtra;

	// Token: 0x04000B4C RID: 2892
	[SerializeField]
	public bool snowmobileDrivingStyle;

	// Token: 0x04000B4D RID: 2893
	[SerializeField]
	public global::CarSettings carSettings;

	// Token: 0x04000B4E RID: 2894
	[SerializeField]
	public int engineKW = 59;

	// Token: 0x04000B4F RID: 2895
	[SerializeField]
	public float idleFuelPerSec = 0.03f;

	// Token: 0x04000B50 RID: 2896
	[SerializeField]
	public float maxFuelPerSec = 0.15f;

	// Token: 0x04000B51 RID: 2897
	[Range(0f, 1f)]
	[SerializeField]
	private float pitchStabP = 0.01f;

	// Token: 0x04000B52 RID: 2898
	[SerializeField]
	[Range(0f, 1f)]
	private float pitchStabD = 0.005f;

	// Token: 0x04000B53 RID: 2899
	[Range(0f, 1f)]
	[SerializeField]
	private float twoWheelRollStabP = 100f;

	// Token: 0x04000B54 RID: 2900
	[Range(0f, 1f)]
	[SerializeField]
	private float twoWheelRollStabD = 10f;

	// Token: 0x04000B55 RID: 2901
	[SerializeField]
	[Range(1f, 500f)]
	private float manyWheelStabP = 40f;

	// Token: 0x04000B56 RID: 2902
	[SerializeField]
	[Range(1f, 100f)]
	private float manyWheelStabD = 10f;

	// Token: 0x04000B57 RID: 2903
	[SerializeField]
	[Range(0f, 1f)]
	public float airControlTorquePower = 0.04f;

	// Token: 0x04000B58 RID: 2904
	public float sprintTime = 5f;

	// Token: 0x04000B59 RID: 2905
	[SerializeField]
	public float sprintRegenTime = 10f;

	// Token: 0x04000B5A RID: 2906
	[SerializeField]
	public float sprintBoostPercent = 0.3f;

	// Token: 0x04000B5B RID: 2907
	[SerializeField]
	private global::ProtectionProperties riderProtection;

	// Token: 0x04000B5C RID: 2908
	[SerializeField]
	private float hurtTriggerMinSpeed = 1f;

	// Token: 0x04000B5D RID: 2909
	[SerializeField]
	private global::TriggerHurtNotChild hurtTriggerFront;

	// Token: 0x04000B5E RID: 2910
	[SerializeField]
	private global::TriggerHurtNotChild hurtTriggerRear;

	// Token: 0x04000B5F RID: 2911
	[SerializeField]
	private float maxLeanSpeed = 20f;

	// Token: 0x04000B60 RID: 2912
	[SerializeField]
	private float leftMaxLean = 60f;

	// Token: 0x04000B61 RID: 2913
	[SerializeField]
	private float rightMaxLean = 60f;

	// Token: 0x04000B62 RID: 2914
	[SerializeField]
	private float midairRotationForce = 1f;

	// Token: 0x04000B63 RID: 2915
	[SerializeField]
	private Vector3 customInertiaTensor = new Vector3(85f, 60f, 40f);

	// Token: 0x04000B64 RID: 2916
	public global::Bike.PoweredBy poweredBy;

	// Token: 0x04000B65 RID: 2917
	[SerializeField]
	[Range(0f, 1f)]
	public float percentFood = 0.5f;

	// Token: 0x04000B66 RID: 2918
	[SerializeField]
	public float playerDamageThreshold = 40f;

	// Token: 0x04000B67 RID: 2919
	[SerializeField]
	public float playerDeathThreshold = 75f;

	// Token: 0x04000B68 RID: 2920
	[SerializeField]
	private bool hasBell;

	// Token: 0x04000B69 RID: 2921
	[SerializeField]
	private bool hasBunnyhop;

	// Token: 0x04000B6A RID: 2922
	[Header("Bike Visuals")]
	public float minGroundFXSpeed;

	// Token: 0x04000B6B RID: 2923
	[SerializeField]
	private global::BikeChassisVisuals chassisVisuals;

	// Token: 0x04000B6C RID: 2924
	[SerializeField]
	private global::VehicleLight[] lights;

	// Token: 0x04000B6D RID: 2925
	[SerializeField]
	private global::ParticleSystemContainer exhaustFX;

	// Token: 0x04000B6E RID: 2926
	[SerializeField]
	private Transform steeringLeftIK;

	// Token: 0x04000B6F RID: 2927
	[SerializeField]
	private Transform steeringRightIK;

	// Token: 0x04000B70 RID: 2928
	[SerializeField]
	private Transform steeringRightIKAcclerating;

	// Token: 0x04000B71 RID: 2929
	[SerializeField]
	private Transform leftFootIK;

	// Token: 0x04000B72 RID: 2930
	[SerializeField]
	private Transform rightFootIK;

	// Token: 0x04000B73 RID: 2931
	[SerializeField]
	private Transform passengerLeftHandIK;

	// Token: 0x04000B74 RID: 2932
	[SerializeField]
	private Transform passengerRightHandIK;

	// Token: 0x04000B75 RID: 2933
	[SerializeField]
	private Transform passengerLeftFootIK;

	// Token: 0x04000B76 RID: 2934
	[SerializeField]
	private Transform passengerRightFootIK;

	// Token: 0x04000B77 RID: 2935
	[SerializeField]
	private global::ParticleSystemContainer fxMediumDamage;

	// Token: 0x04000B78 RID: 2936
	[SerializeField]
	private GameObject fxMediumDamageInstLight;

	// Token: 0x04000B79 RID: 2937
	[SerializeField]
	private global::ParticleSystemContainer fxHeavyDamage;

	// Token: 0x04000B7A RID: 2938
	[SerializeField]
	private GameObject fxHeavyDamageInstLight;

	// Token: 0x04000B7B RID: 2939
	[Header("Sidecar")]
	[SerializeField]
	private Rigidbody sidecarRigidBody;

	// Token: 0x04000B7C RID: 2940
	[SerializeField]
	private Transform sidecarPhysicsHinge;

	// Token: 0x04000B7D RID: 2941
	[ServerVar(Help = "How long before a bike loses all its health while outside")]
	public static float outsideDecayMinutes = 1440f;

	// Token: 0x04000B7E RID: 2942
	[ServerVar(Help = "Pedal bike population active on the server (roadside spawns)", ShowInAdminUI = true)]
	public static float pedalRoadsidePopulation = 1f;

	// Token: 0x04000B7F RID: 2943
	[SerializeField]
	private Transform realSidecarCapsule;

	// Token: 0x04000B80 RID: 2944
	[ServerVar(Help = "Pedal bike population in monuments", ShowInAdminUI = true)]
	public static float pedalMonumentPopulation = 1f;

	// Token: 0x04000B81 RID: 2945
	[SerializeField]
	private Transform duplicateSidecarCapsule;

	// Token: 0x04000B82 RID: 2946
	[ServerVar(Help = "Motorbike population in monuments", ShowInAdminUI = true)]
	public static float motorbikeMonumentPopulation = 1f;

	// Token: 0x04000B83 RID: 2947
	[ServerVar(Help = "Can bike crashes cause damage or death to the rider?")]
	public static bool doPlayerDamage = true;

	// Token: 0x04000B84 RID: 2948
	[ServerVar(Help = "Amount of collision damage on a bike required to ragdoll the player")]
	public static float playerDamageRagdollTheshold = 10f;

	// Token: 0x04000B85 RID: 2949
	private bool hasExtraWheel;

	// Token: 0x04000B86 RID: 2950
	public bool hasSidecar;

	// Token: 0x04000B87 RID: 2951
	private bool hasDamageFX;

	// Token: 0x04000B88 RID: 2952
	private float _throttle;

	// Token: 0x04000B89 RID: 2953
	private float _brake;

	// Token: 0x04000B8A RID: 2954
	public const global::BaseEntity.Flags Flag_SprintInput = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000B8B RID: 2955
	public const global::BaseEntity.Flags Flag_DuckInput = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04000B8C RID: 2956
	public const global::BaseEntity.Flags Flag_IsSprinting = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04000B8E RID: 2958
	public const global::BaseEntity.Flags Flag_IsBunnyhopping = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04000B8F RID: 2959
	private float _mass = -1f;

	// Token: 0x04000B90 RID: 2960
	private float cachedFuelFraction;

	// Token: 0x04000B91 RID: 2961
	private const float FORCE_MULTIPLIER = 10f;

	// Token: 0x04000B92 RID: 2962
	private float _steer;

	// Token: 0x04000B93 RID: 2963
	public global::CarPhysics<global::Bike> carPhysics;

	// Token: 0x04000B94 RID: 2964
	private global::VehicleTerrainHandler serverTerrainHandler;

	// Token: 0x04000B95 RID: 2965
	private global::CarWheel[] wheels;

	// Token: 0x04000B96 RID: 2966
	public TimeSince timeSinceLastUsed;

	// Token: 0x04000B97 RID: 2967
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x04000B98 RID: 2968
	private float prevPitchStabError;

	// Token: 0x04000B99 RID: 2969
	private float prevRollStabError;

	// Token: 0x04000B9A RID: 2970
	private float prevRollStabRoll;

	// Token: 0x04000B9B RID: 2971
	public float lastCrashDamage;

	// Token: 0x04000B9C RID: 2972
	private TimeSince timeSinceBellDing;

	// Token: 0x04000B9D RID: 2973
	private bool wasWantingSlopeSprint;

	// Token: 0x04000B9E RID: 2974
	private bool inBurnoutMode;

	// Token: 0x04000B9F RID: 2975
	private TimeSince timeSinceLastBunnyhop;

	// Token: 0x04000BA0 RID: 2976
	private bool shouldBypassClippingChecks;

	// Token: 0x0200015C RID: 348
	public enum PoweredBy
	{
		// Token: 0x04000BA2 RID: 2978
		Fuel,
		// Token: 0x04000BA3 RID: 2979
		Human
	}
}
