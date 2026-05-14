using System;
using System.Runtime.CompilerServices;
using ConVar;
using UnityEngine;

// Token: 0x02000967 RID: 2407
public class CarPhysics<TCar> where TCar : global::BaseVehicle, global::CarPhysics<TCar>.ICar
{
	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x06004EAB RID: 20139 RVA: 0x001C8C18 File Offset: 0x001C6E18
	// (set) Token: 0x06004EAC RID: 20140 RVA: 0x001C8C20 File Offset: 0x001C6E20
	public float DriveWheelVelocity { get; private set; }

	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x06004EAD RID: 20141 RVA: 0x001C8C2C File Offset: 0x001C6E2C
	// (set) Token: 0x06004EAE RID: 20142 RVA: 0x001C8C34 File Offset: 0x001C6E34
	public float DriveWheelSlip { get; private set; }

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x06004EAF RID: 20143 RVA: 0x001C8C40 File Offset: 0x001C6E40
	// (set) Token: 0x06004EB0 RID: 20144 RVA: 0x001C8C48 File Offset: 0x001C6E48
	public float SteerAngle { get; private set; }

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x06004EB1 RID: 20145 RVA: 0x001C8C54 File Offset: 0x001C6E54
	// (set) Token: 0x06004EB2 RID: 20146 RVA: 0x001C8C5C File Offset: 0x001C6E5C
	public float TankThrottleLeft { get; private set; }

	// Token: 0x170005F1 RID: 1521
	// (get) Token: 0x06004EB3 RID: 20147 RVA: 0x001C8C68 File Offset: 0x001C6E68
	// (set) Token: 0x06004EB4 RID: 20148 RVA: 0x001C8C70 File Offset: 0x001C6E70
	public float TankThrottleRight { get; private set; }

	// Token: 0x170005F2 RID: 1522
	// (get) Token: 0x06004EB5 RID: 20149 RVA: 0x001C8C7C File Offset: 0x001C6E7C
	private bool InSlowSpeedExitMode
	{
		get
		{
			return !this.hasDriver && this.slowSpeedExitFlag;
		}
	}

	// Token: 0x06004EB6 RID: 20150 RVA: 0x001C8C90 File Offset: 0x001C6E90
	public CarPhysics(TCar car, Transform transform, Rigidbody rBody, global::CarSettings vehicleSettings)
	{
		global::CarPhysics<TCar>.<>c__DisplayClass48_0 CS$<>8__locals1;
		CS$<>8__locals1.transform = transform;
		base..ctor();
		CS$<>8__locals1.<>4__this = this;
		this.car = car;
		this.transform = CS$<>8__locals1.transform;
		this.rBody = rBody;
		this.vehicleSettings = vehicleSettings;
		this.timeSinceWaterCheck = default(TimeSince);
		this.timeSinceWaterCheck = float.MaxValue;
		this.prevLocalCOM = rBody.centerOfMass;
		global::CarWheel[] wheels = car.GetWheels();
		this.wheelData = new global::CarPhysics<TCar>.ServerWheelData[wheels.Length];
		for (int i = 0; i < this.wheelData.Length; i++)
		{
			this.wheelData[i] = this.<.ctor>g__AddWheel|48_0(wheels[i], ref CS$<>8__locals1);
		}
		this.midWheelPos = car.GetWheelsMidPos();
		this.wheelData[0].wheel.wheelCollider.ConfigureVehicleSubsteps(1000f, 1, 1);
		this.lastMovingTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x001C8DA4 File Offset: 0x001C6FA4
	public void FixedUpdate(float dt, float speed)
	{
		using (TimeWarning.New("CarPhysics.FixedUpdate", 0))
		{
			if (this.rBody.centerOfMass != this.prevLocalCOM)
			{
				this.COMChanged();
			}
			float num = Mathf.Abs(speed);
			this.hasDriver = this.car.HasDriver();
			if (!this.hasDriver && this.hadDriver)
			{
				if (num <= 4f)
				{
					this.slowSpeedExitFlag = true;
				}
			}
			else if (this.hasDriver && !this.hadDriver)
			{
				this.slowSpeedExitFlag = false;
			}
			if ((this.hasDriver || !this.vehicleSettings.canSleep) && this.rBody.IsSleeping())
			{
				this.rBody.WakeUp();
				if (this.vehicleSettings.kinematicWhileAsleep)
				{
					this.rBody.isKinematic = false;
				}
			}
			if (!this.rBody.IsSleeping())
			{
				if ((this.wasSleeping && !this.rBody.isKinematic) || num > 0.25f || Mathf.Abs(this.rBody.angularVelocity.magnitude) > 0.25f)
				{
					this.lastMovingTime = UnityEngine.Time.time;
				}
				bool flag = this.vehicleSettings.canSleep && !this.hasDriver && UnityEngine.Time.time > this.lastMovingTime + 10f;
				if (flag && (this.car.GetParentEntity() as global::BaseVehicle).IsValid())
				{
					flag = false;
				}
				if (flag)
				{
					for (int i = 0; i < this.wheelData.Length; i++)
					{
						global::CarPhysics<TCar>.ServerWheelData serverWheelData = this.wheelData[i];
						serverWheelData.wheelCollider.motorTorque = 0f;
						serverWheelData.wheelCollider.brakeTorque = 0f;
						serverWheelData.wheelCollider.steerAngle = 0f;
						if (ConVar.vehicle.disable_wheels_when_sleeping)
						{
							serverWheelData.wheelCollider.enabled = false;
						}
					}
					this.rBody.Sleep();
					if (this.vehicleSettings.kinematicWhileAsleep)
					{
						this.rBody.isKinematic = true;
					}
				}
				else
				{
					this.speedAngle = Vector3.Angle(this.rBody.velocity, this.transform.forward) * Mathf.Sign(Vector3.Dot(this.rBody.velocity, this.transform.right));
					float num2 = this.car.GetMaxDriveForce();
					float maxForwardSpeed = this.car.GetMaxForwardSpeed();
					float num3 = this.car.IsOn() ? this.car.GetThrottleInput() : 0f;
					float steerInput = this.car.GetSteerInput();
					float brakeInput = this.InSlowSpeedExitMode ? 1f : this.car.GetBrakeInput();
					float num4 = 1f;
					if (num < 3f)
					{
						num4 = 2.75f;
					}
					else if (num < 9f)
					{
						float t = Mathf.InverseLerp(9f, 3f, num);
						num4 = Mathf.Lerp(1f, 2.75f, t);
					}
					num2 *= num4;
					this.ComputeSteerAngle(num3, steerInput, dt, speed);
					if (this.timeSinceWaterCheck > 0.25f)
					{
						float a = this.car.WaterFactor();
						float b = 0f;
						global::TriggerVehicleDrag triggerVehicleDrag;
						if (this.car.FindTrigger<global::TriggerVehicleDrag>(out triggerVehicleDrag))
						{
							b = triggerVehicleDrag.vehicleDrag;
						}
						float a2 = (num3 != 0f) ? 0f : 0.25f;
						float num5 = Mathf.Max(a, b);
						num5 = Mathf.Max(num5, this.car.GetModifiedDrag());
						this.rBody.drag = Mathf.Max(a2, num5);
						this.rBody.angularDrag = num5 * 0.5f;
						this.timeSinceWaterCheck = 0f;
					}
					int num6 = 0;
					float num7 = 0f;
					bool flag2 = !this.vehicleSettings.disableHandbrakes && (!this.hasDriver && this.rBody.velocity.magnitude < 2.5f && this.car.timeSinceLastPush > 2f) && this.car.OnSurface != global::VehicleTerrainHandler.Surface.Frictionless;
					bool flag3 = !this.vehicleSettings.disableHandbrakes && (!flag2 && num3 == 0f && num < 0.2f && this.car.timeSinceLastPush > 2f) && this.car.OnSurface != global::VehicleTerrainHandler.Surface.Frictionless;
					for (int j = 0; j < this.wheelData.Length; j++)
					{
						global::CarPhysics<TCar>.ServerWheelData serverWheelData2 = this.wheelData[j];
						if (!serverWheelData2.wheelCollider.enabled)
						{
							serverWheelData2.wheelCollider.enabled = true;
							serverWheelData2.wheelCollider.ConfigureVehicleSubsteps(1000f, 1, 1);
						}
						serverWheelData2.wheelCollider.motorTorque = 1E-05f;
						if (flag2)
						{
							serverWheelData2.wheelCollider.brakeTorque = 10000f;
						}
						else if (flag3)
						{
							serverWheelData2.wheelCollider.brakeTorque = 1000f;
						}
						else
						{
							serverWheelData2.wheelCollider.brakeTorque = 0f;
						}
						if (serverWheelData2.wheel.steerWheel)
						{
							serverWheelData2.wheel.wheelCollider.steerAngle = (serverWheelData2.isFrontWheel ? this.SteerAngle : (this.vehicleSettings.rearWheelSteer * -this.SteerAngle));
						}
						this.UpdateSuspension(serverWheelData2);
						if (serverWheelData2.isGrounded)
						{
							num6++;
							num7 += this.wheelData[j].downforce;
						}
					}
					this.AdjustHitForces(num6, num7 / (float)num6);
					for (int k = 0; k < this.wheelData.Length; k++)
					{
						global::CarPhysics<TCar>.ServerWheelData wd = this.wheelData[k];
						this.UpdateLocalFrame(wd, dt);
						this.ComputeTyreForces(wd, speed, num2, maxForwardSpeed, num3, brakeInput, num4);
						this.ApplyTyreForces(wd);
					}
					this.ComputeOverallForces();
				}
				this.wasSleeping = false;
			}
			else
			{
				this.wasSleeping = true;
			}
			this.hadDriver = this.hasDriver;
		}
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x001C940C File Offset: 0x001C760C
	public bool IsGrounded()
	{
		int num = 0;
		for (int i = 0; i < this.wheelData.Length; i++)
		{
			if (this.wheelData[i].isGrounded)
			{
				num++;
			}
			if (num >= Mathf.FloorToInt((float)this.wheelData.Length * 0.5f))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004EB9 RID: 20153 RVA: 0x001C945C File Offset: 0x001C765C
	public bool IsWheelGrounded(int index)
	{
		return index >= 0 && index < this.wheelData.Length && this.wheelData[index].isGrounded;
	}

	// Token: 0x06004EBA RID: 20154 RVA: 0x001C947C File Offset: 0x001C767C
	public bool HasHandbrake()
	{
		for (int i = 0; i < this.wheelData.Length; i++)
		{
			if (this.wheelData[i].wheelCollider.brakeTorque != 10000f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004EBB RID: 20155 RVA: 0x001C94B8 File Offset: 0x001C76B8
	private void COMChanged()
	{
		for (int i = 0; i < this.wheelData.Length; i++)
		{
			global::CarPhysics<TCar>.ServerWheelData serverWheelData = this.wheelData[i];
			serverWheelData.forceDistance = this.GetWheelForceDistance(serverWheelData.wheel.wheelCollider);
		}
		this.prevLocalCOM = this.rBody.centerOfMass;
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x001C950C File Offset: 0x001C770C
	private void ComputeSteerAngle(float throttleInput, float steerInput, float dt, float speed)
	{
		if (this.vehicleSettings.tankSteering)
		{
			this.SteerAngle = 0f;
			this.ComputeTankSteeringThrottle(throttleInput, steerInput, speed);
			return;
		}
		float num = this.vehicleSettings.maxSteerAngle * steerInput;
		float num2 = Mathf.InverseLerp(0f, this.vehicleSettings.minSteerLimitSpeed, speed);
		if (this.vehicleSettings.steeringLimit)
		{
			float a = this.vehicleSettings.maxSteerAngle * this.car.GetSteerMaxMult(speed);
			float b = this.vehicleSettings.minSteerLimitAngle * this.car.GetSteerMaxMult(speed);
			float num3 = Mathf.Lerp(a, b, num2);
			num = Mathf.Clamp(num, -num3, num3);
		}
		float num4 = 0f;
		if (this.vehicleSettings.steeringAssist)
		{
			float num5 = Mathf.InverseLerp(0.1f, 3f, speed);
			num4 = this.speedAngle * this.vehicleSettings.steeringAssistRatio * num5 * Mathf.InverseLerp(2f, 3f, Mathf.Abs(this.speedAngle));
		}
		float num6 = Mathf.Clamp(num + num4, -this.vehicleSettings.maxSteerAngle, this.vehicleSettings.maxSteerAngle);
		if (this.SteerAngle == num6)
		{
			this.steerLerpSpeed = 0f;
			return;
		}
		float num7 = Mathf.Abs(this.SteerAngle / num6);
		float num8 = 1f - num2 * 0.7f;
		bool steerSpeedMod = this.car.GetSteerSpeedMod(speed);
		if ((this.SteerAngle == 0f || Mathf.Sign(num6) == Mathf.Sign(this.SteerAngle)) && Mathf.Abs(num6) > Mathf.Abs(this.SteerAngle))
		{
			float num9 = this.SteerAngle / this.vehicleSettings.maxSteerAngle;
			float num10 = this.vehicleSettings.steerMinLerpSpeed;
			if (steerSpeedMod)
			{
				num10 *= 1.8f;
			}
			float num11 = Mathf.Lerp(num10 * num8, this.vehicleSettings.steerMaxLerpSpeed * num8, num9 * num9);
			if (Mathf.Abs(num6) > Mathf.Abs(this.SteerAngle) && num7 > 0.85f)
			{
				num11 = Mathf.Lerp(num11, 0f, num7);
			}
			if (!this.vehicleSettings.retainLerpSpeed || num11 > this.steerLerpSpeed)
			{
				this.steerLerpSpeed = num11;
			}
		}
		else
		{
			float num12 = this.vehicleSettings.steerReturnLerpSpeed;
			if (num6 != 0f && Mathf.Sign(num6) != Mathf.Sign(this.SteerAngle))
			{
				num12 *= 1.33f;
			}
			if (steerSpeedMod)
			{
				num12 *= 1.5f;
			}
			this.steerLerpSpeed = num12 * num8;
		}
		if (steerSpeedMod)
		{
			this.steerLerpSpeed *= 1.2f;
		}
		this.SteerAngle = Mathf.MoveTowards(this.SteerAngle, num6, dt * this.steerLerpSpeed);
	}

	// Token: 0x06004EBD RID: 20157 RVA: 0x001C97D0 File Offset: 0x001C79D0
	private float GetWheelForceDistance(WheelCollider col)
	{
		return this.rBody.centerOfMass.y - this.transform.InverseTransformPoint(col.transform.position).y + col.radius + (1f - col.suspensionSpring.targetPosition) * col.suspensionDistance;
	}

	// Token: 0x06004EBE RID: 20158 RVA: 0x001C982C File Offset: 0x001C7A2C
	private void UpdateSuspension(global::CarPhysics<TCar>.ServerWheelData wd)
	{
		wd.isGrounded = wd.wheelCollider.GetGroundHit(out wd.hit);
		wd.origin = wd.wheelColliderTransform.TransformPoint(wd.wheelCollider.center);
		RaycastHit raycastHit;
		if (wd.isGrounded && global::GamePhysics.Trace(new Ray(wd.origin, -wd.wheelColliderTransform.up), 0f, out raycastHit, wd.wheelCollider.suspensionDistance + wd.wheelCollider.radius, 1235321089, QueryTriggerInteraction.Ignore, null))
		{
			wd.hit.point = raycastHit.point;
			wd.hit.normal = raycastHit.normal;
		}
		if (wd.isGrounded)
		{
			if (wd.hit.force < 0f)
			{
				wd.hit.force = 0f;
			}
			wd.downforce = wd.hit.force;
			return;
		}
		wd.downforce = 0f;
	}

	// Token: 0x06004EBF RID: 20159 RVA: 0x001C9928 File Offset: 0x001C7B28
	private void AdjustHitForces(int groundedWheels, float neutralForcePerWheel)
	{
		float num = neutralForcePerWheel * 0.25f;
		for (int i = 0; i < this.wheelData.Length; i++)
		{
			global::CarPhysics<TCar>.ServerWheelData serverWheelData = this.wheelData[i];
			if (serverWheelData.isGrounded && serverWheelData.downforce < num)
			{
				if (groundedWheels == 1)
				{
					serverWheelData.downforce = num;
				}
				else
				{
					float a = (num - serverWheelData.downforce) / (float)(groundedWheels - 1);
					serverWheelData.downforce = num;
					for (int j = 0; j < this.wheelData.Length; j++)
					{
						global::CarPhysics<TCar>.ServerWheelData serverWheelData2 = this.wheelData[j];
						if (serverWheelData2.isGrounded && serverWheelData2.downforce > num)
						{
							float num2 = Mathf.Min(a, serverWheelData2.downforce - num);
							serverWheelData2.downforce -= num2;
						}
					}
				}
			}
		}
	}

	// Token: 0x06004EC0 RID: 20160 RVA: 0x001C99EC File Offset: 0x001C7BEC
	private void UpdateLocalFrame(global::CarPhysics<TCar>.ServerWheelData wd, float dt)
	{
		if (!wd.isGrounded)
		{
			wd.hit.point = wd.origin - wd.wheelColliderTransform.up * (wd.wheelCollider.suspensionDistance + wd.wheelCollider.radius);
			wd.hit.normal = wd.wheelColliderTransform.up;
			wd.hit.collider = null;
		}
		Vector3 pointVelocity = this.rBody.GetPointVelocity(wd.hit.point);
		wd.velocity = pointVelocity - Vector3.Project(pointVelocity, wd.hit.normal);
		wd.localVelocity.y = Vector3.Dot(wd.hit.forwardDir, wd.velocity);
		wd.localVelocity.x = Vector3.Dot(wd.hit.sidewaysDir, wd.velocity);
		if (!wd.isGrounded)
		{
			wd.localRigForce = Vector2.zero;
			return;
		}
		float num = Mathf.InverseLerp(1f, 0.25f, wd.velocity.sqrMagnitude);
		Vector2 vector2;
		if (num > 0f)
		{
			float num2 = Vector3.Dot(Vector3.up, wd.hit.normal);
			Vector3 rhs;
			if (num2 > 1E-06f)
			{
				Vector3 vector = Vector3.up * wd.downforce / num2;
				rhs = vector - Vector3.Project(vector, wd.hit.normal);
			}
			else
			{
				rhs = Vector3.up * 100000f;
			}
			vector2.y = Vector3.Dot(wd.hit.forwardDir, rhs);
			vector2.x = Vector3.Dot(wd.hit.sidewaysDir, rhs);
			vector2 *= num;
		}
		else
		{
			vector2 = Vector2.zero;
		}
		Vector2 a = -(Mathf.Clamp(wd.downforce / -UnityEngine.Physics.gravity.y, 0f, wd.wheelCollider.sprungMass) * 0.5f) * wd.localVelocity / dt;
		wd.localRigForce = a + vector2;
	}

	// Token: 0x06004EC1 RID: 20161 RVA: 0x001C9C04 File Offset: 0x001C7E04
	private void ComputeTyreForces(global::CarPhysics<TCar>.ServerWheelData wd, float speed, float maxDriveForce, float maxSpeed, float throttleInput, float brakeInput, float driveForceMultiplier)
	{
		float absSpeed = Mathf.Abs(speed);
		if (this.vehicleSettings.tankSteering && brakeInput == 0f)
		{
			if (wd.isLeftWheel)
			{
				throttleInput = this.TankThrottleLeft;
			}
			else
			{
				throttleInput = this.TankThrottleRight;
			}
		}
		float num = wd.wheel.powerWheel ? throttleInput : 0f;
		wd.hasThrottleInput = (num != 0f);
		float num2 = this.vehicleSettings.maxDriveSlip;
		if (Mathf.Sign(num) != Mathf.Sign(wd.localVelocity.y))
		{
			num2 -= wd.localVelocity.y * Mathf.Sign(num);
		}
		float num3 = Mathf.Abs(num);
		float num4 = -this.vehicleSettings.rollingResistance + num3 * (1f + this.vehicleSettings.rollingResistance) - brakeInput * (1f - this.vehicleSettings.rollingResistance);
		if (this.InSlowSpeedExitMode || num4 < 0f || maxDriveForce == 0f)
		{
			num4 *= -1f;
			wd.isBraking = true;
		}
		else
		{
			num4 *= Mathf.Sign(num);
			wd.isBraking = false;
		}
		float num6;
		if (wd.isBraking)
		{
			float num5 = Mathf.Clamp(this.car.GetMaxForwardSpeed() * this.vehicleSettings.brakeForceMultiplier, 10f * this.vehicleSettings.brakeForceMultiplier, 50f * this.vehicleSettings.brakeForceMultiplier);
			num5 += this.rBody.mass * 1.5f;
			num6 = num4 * num5;
		}
		else
		{
			num6 = this.ComputeDriveForce(speed, absSpeed, num4 * maxDriveForce, maxDriveForce, maxSpeed, driveForceMultiplier);
		}
		if (wd.isGrounded)
		{
			wd.tyreSlip.x = wd.localVelocity.x;
			wd.tyreSlip.y = wd.localVelocity.y - wd.angularVelocity * wd.wheelCollider.radius;
			float num7;
			switch (this.car.OnSurface)
			{
			case global::VehicleTerrainHandler.Surface.Road:
				num7 = 1f;
				goto IL_230;
			case global::VehicleTerrainHandler.Surface.Ice:
				num7 = 0.25f;
				goto IL_230;
			case global::VehicleTerrainHandler.Surface.Frictionless:
				num7 = 0f;
				goto IL_230;
			}
			num7 = 0.75f;
			IL_230:
			float num8 = wd.wheel.tyreFriction * wd.downforce * num7;
			float num9 = 0f;
			if (!wd.isBraking)
			{
				num9 = Mathf.Min(Mathf.Abs(num6 * wd.tyreSlip.x) / num8, num2);
				if (num6 != 0f && num9 < 0.1f)
				{
					num9 = 0.1f;
				}
			}
			if (Mathf.Abs(wd.tyreSlip.y) < num9)
			{
				wd.tyreSlip.y = num9 * Mathf.Sign(wd.tyreSlip.y);
			}
			Vector2 vector = -num8 * wd.tyreSlip.normalized;
			vector.x = Mathf.Abs(vector.x) * 1.5f;
			vector.y = Mathf.Abs(vector.y);
			wd.tyreForce.x = Mathf.Clamp(wd.localRigForce.x, -vector.x, vector.x);
			if (wd.isBraking)
			{
				float num10 = Mathf.Min(vector.y, num6);
				wd.tyreForce.y = Mathf.Clamp(wd.localRigForce.y, -num10, num10);
			}
			else
			{
				wd.tyreForce.y = Mathf.Clamp(num6, -vector.y, vector.y);
			}
		}
		else
		{
			wd.tyreSlip = Vector2.zero;
			wd.tyreForce = Vector2.zero;
		}
		if (wd.isGrounded)
		{
			float num11;
			if (wd.isBraking)
			{
				num11 = 0f;
			}
			else
			{
				float driveForceToMaxSlip = this.vehicleSettings.driveForceToMaxSlip;
				num11 = Mathf.Clamp01((Mathf.Abs(num6) - Mathf.Abs(wd.tyreForce.y)) / driveForceToMaxSlip) * num2 * Mathf.Sign(num6);
			}
			wd.angularVelocity = (wd.localVelocity.y + num11) / wd.wheelCollider.radius;
			return;
		}
		float num12 = 50f;
		float num13 = 10f;
		if (num > 0f)
		{
			wd.angularVelocity += num12 * num;
		}
		else
		{
			wd.angularVelocity -= num13;
		}
		wd.angularVelocity -= num12 * brakeInput;
		wd.angularVelocity = Mathf.Clamp(wd.angularVelocity, 0f, maxSpeed / wd.wheelCollider.radius);
	}

	// Token: 0x06004EC2 RID: 20162 RVA: 0x001CA090 File Offset: 0x001C8290
	private void ComputeTankSteeringThrottle(float throttleInput, float steerInput, float speed)
	{
		this.TankThrottleLeft = throttleInput;
		this.TankThrottleRight = throttleInput;
		float tankSteerInvert = this.GetTankSteerInvert(throttleInput, speed);
		if (throttleInput == 0f)
		{
			this.TankThrottleLeft = -steerInput;
			this.TankThrottleRight = steerInput;
			return;
		}
		if (steerInput > 0f)
		{
			this.TankThrottleLeft = Mathf.Lerp(throttleInput, -1f * tankSteerInvert, steerInput);
			this.TankThrottleRight = Mathf.Lerp(throttleInput, 1f * tankSteerInvert, steerInput);
			return;
		}
		if (steerInput < 0f)
		{
			this.TankThrottleLeft = Mathf.Lerp(throttleInput, 1f * tankSteerInvert, -steerInput);
			this.TankThrottleRight = Mathf.Lerp(throttleInput, -1f * tankSteerInvert, -steerInput);
		}
	}

	// Token: 0x06004EC3 RID: 20163 RVA: 0x001CA130 File Offset: 0x001C8330
	private float ComputeDriveForce(float speed, float absSpeed, float demandedForce, float maxForce, float maxForwardSpeed, float driveForceMultiplier)
	{
		float num = (speed >= 0f) ? maxForwardSpeed : (maxForwardSpeed * this.vehicleSettings.reversePercentSpeed);
		if (absSpeed < num)
		{
			if ((speed >= 0f || demandedForce <= 0f) && (speed <= 0f || demandedForce >= 0f))
			{
				maxForce = this.car.GetAdjustedDriveForce(absSpeed, maxForwardSpeed) * driveForceMultiplier;
			}
			return Mathf.Clamp(demandedForce, -maxForce, maxForce);
		}
		float num2 = maxForce * Mathf.Max(1f - absSpeed / num, -1f) * Mathf.Sign(speed);
		if ((speed < 0f && demandedForce > 0f) || (speed > 0f && demandedForce < 0f))
		{
			num2 = Mathf.Clamp(num2 + demandedForce, -maxForce, maxForce);
		}
		return num2;
	}

	// Token: 0x06004EC4 RID: 20164 RVA: 0x001CA1F0 File Offset: 0x001C83F0
	private void ComputeOverallForces()
	{
		this.DriveWheelVelocity = 0f;
		this.DriveWheelSlip = 0f;
		int num = 0;
		for (int i = 0; i < this.wheelData.Length; i++)
		{
			global::CarPhysics<TCar>.ServerWheelData serverWheelData = this.wheelData[i];
			if (serverWheelData.wheel.powerWheel)
			{
				this.DriveWheelVelocity += serverWheelData.angularVelocity;
				if (serverWheelData.isGrounded)
				{
					float num2 = global::CarPhysics<TCar>.ComputeCombinedSlip(serverWheelData.localVelocity, serverWheelData.tyreSlip);
					this.DriveWheelSlip += num2;
				}
				num++;
			}
		}
		if (num > 0)
		{
			this.DriveWheelVelocity /= (float)num;
			this.DriveWheelSlip /= (float)num;
		}
	}

	// Token: 0x06004EC5 RID: 20165 RVA: 0x001CA2A0 File Offset: 0x001C84A0
	private static float ComputeCombinedSlip(Vector2 localVelocity, Vector2 tyreSlip)
	{
		float magnitude = localVelocity.magnitude;
		if (magnitude > 0.01f)
		{
			float num = tyreSlip.x * localVelocity.x / magnitude;
			float y = tyreSlip.y;
			return Mathf.Sqrt(num * num + y * y);
		}
		return tyreSlip.magnitude;
	}

	// Token: 0x06004EC6 RID: 20166 RVA: 0x001CA2E8 File Offset: 0x001C84E8
	private void ApplyTyreForces(global::CarPhysics<TCar>.ServerWheelData wd)
	{
		if (wd.isGrounded)
		{
			Vector3 force = wd.hit.forwardDir * wd.tyreForce.y;
			Vector3 force2 = wd.hit.sidewaysDir * wd.tyreForce.x;
			Vector3 sidewaysForceAppPoint = this.GetSidewaysForceAppPoint(wd, wd.hit.point);
			this.rBody.AddForceAtPosition(force, wd.hit.point, ForceMode.Force);
			this.rBody.AddForceAtPosition(force2, sidewaysForceAppPoint, ForceMode.Force);
		}
	}

	// Token: 0x06004EC7 RID: 20167 RVA: 0x001CA370 File Offset: 0x001C8570
	private Vector3 GetSidewaysForceAppPoint(global::CarPhysics<TCar>.ServerWheelData wd, Vector3 contactPoint)
	{
		Vector3 vector = contactPoint + wd.wheelColliderTransform.up * this.vehicleSettings.antiRoll * wd.forceDistance;
		float num = wd.wheel.steerWheel ? this.SteerAngle : 0f;
		if (num != 0f && Mathf.Sign(num) != Mathf.Sign(wd.tyreSlip.x))
		{
			vector += wd.wheelColliderTransform.forward * this.midWheelPos * (this.vehicleSettings.handlingBias - 0.5f);
		}
		return vector;
	}

	// Token: 0x06004EC8 RID: 20168 RVA: 0x001CA41C File Offset: 0x001C861C
	private float GetTankSteerInvert(float throttleInput, float speed)
	{
		float result = 1f;
		if (throttleInput < 0f && speed < 1.75f)
		{
			result = -1f;
		}
		else if (throttleInput == 0f && speed < -1f)
		{
			result = -1f;
		}
		else if (speed < -1f)
		{
			result = -1f;
		}
		return result;
	}

	// Token: 0x06004EC9 RID: 20169 RVA: 0x001CA470 File Offset: 0x001C8670
	[CompilerGenerated]
	private global::CarPhysics<TCar>.ServerWheelData <.ctor>g__AddWheel|48_0(global::CarWheel wheel, ref global::CarPhysics<TCar>.<>c__DisplayClass48_0 A_2)
	{
		global::CarPhysics<TCar>.ServerWheelData serverWheelData = new global::CarPhysics<TCar>.ServerWheelData();
		serverWheelData.wheelCollider = wheel.wheelCollider;
		serverWheelData.wheelColliderTransform = wheel.wheelCollider.transform;
		serverWheelData.forceDistance = this.GetWheelForceDistance(wheel.wheelCollider);
		serverWheelData.wheel = wheel;
		serverWheelData.wheelCollider.sidewaysFriction = this.zeroFriction;
		serverWheelData.wheelCollider.forwardFriction = this.zeroFriction;
		Vector3 vector = A_2.transform.InverseTransformPoint(wheel.wheelCollider.transform.position);
		serverWheelData.isFrontWheel = (vector.z > 0f);
		serverWheelData.isLeftWheel = (vector.x < 0f);
		return serverWheelData;
	}

	// Token: 0x04003C68 RID: 15464
	private readonly global::CarPhysics<TCar>.ServerWheelData[] wheelData;

	// Token: 0x04003C69 RID: 15465
	private readonly TCar car;

	// Token: 0x04003C6A RID: 15466
	private readonly Transform transform;

	// Token: 0x04003C6B RID: 15467
	private readonly Rigidbody rBody;

	// Token: 0x04003C6C RID: 15468
	private readonly global::CarSettings vehicleSettings;

	// Token: 0x04003C6D RID: 15469
	private float speedAngle;

	// Token: 0x04003C6E RID: 15470
	private bool wasSleeping = true;

	// Token: 0x04003C6F RID: 15471
	private bool hasDriver;

	// Token: 0x04003C70 RID: 15472
	private bool hadDriver;

	// Token: 0x04003C71 RID: 15473
	private float steerLerpSpeed;

	// Token: 0x04003C72 RID: 15474
	public float lastMovingTime = float.MinValue;

	// Token: 0x04003C73 RID: 15475
	private WheelFrictionCurve zeroFriction = new WheelFrictionCurve
	{
		stiffness = 0f
	};

	// Token: 0x04003C74 RID: 15476
	private Vector3 prevLocalCOM;

	// Token: 0x04003C75 RID: 15477
	private readonly float midWheelPos;

	// Token: 0x04003C76 RID: 15478
	private const bool WHEEL_HIT_CORRECTION = true;

	// Token: 0x04003C77 RID: 15479
	private const float SLEEP_SPEED = 0.25f;

	// Token: 0x04003C78 RID: 15480
	private const float SLEEP_DELAY = 10f;

	// Token: 0x04003C79 RID: 15481
	private const float AIR_DRAG = 0.25f;

	// Token: 0x04003C7A RID: 15482
	private const float DEFAULT_GROUND_GRIP = 0.75f;

	// Token: 0x04003C7B RID: 15483
	private const float ROAD_GROUND_GRIP = 1f;

	// Token: 0x04003C7C RID: 15484
	private const float ICE_GROUND_GRIP = 0.25f;

	// Token: 0x04003C7D RID: 15485
	private bool slowSpeedExitFlag;

	// Token: 0x04003C7E RID: 15486
	private const float SLOW_SPEED_EXIT_SPEED = 4f;

	// Token: 0x04003C7F RID: 15487
	public TimeSince timeSinceWaterCheck;

	// Token: 0x02000968 RID: 2408
	public interface ICar
	{
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06004ECA RID: 20170
		global::VehicleTerrainHandler.Surface OnSurface { get; }

		// Token: 0x06004ECB RID: 20171
		float GetThrottleInput();

		// Token: 0x06004ECC RID: 20172
		float GetBrakeInput();

		// Token: 0x06004ECD RID: 20173
		float GetSteerInput();

		// Token: 0x06004ECE RID: 20174
		bool GetSteerSpeedMod(float speed);

		// Token: 0x06004ECF RID: 20175
		float GetSteerMaxMult(float speed);

		// Token: 0x06004ED0 RID: 20176
		float GetMaxForwardSpeed();

		// Token: 0x06004ED1 RID: 20177
		float GetMaxDriveForce();

		// Token: 0x06004ED2 RID: 20178
		float GetAdjustedDriveForce(float absSpeed, float topSpeed);

		// Token: 0x06004ED3 RID: 20179
		float GetModifiedDrag();

		// Token: 0x06004ED4 RID: 20180
		global::CarWheel[] GetWheels();

		// Token: 0x06004ED5 RID: 20181
		float GetWheelsMidPos();
	}

	// Token: 0x02000969 RID: 2409
	private class ServerWheelData
	{
		// Token: 0x04003C80 RID: 15488
		public global::CarWheel wheel;

		// Token: 0x04003C81 RID: 15489
		public Transform wheelColliderTransform;

		// Token: 0x04003C82 RID: 15490
		public WheelCollider wheelCollider;

		// Token: 0x04003C83 RID: 15491
		public bool isGrounded;

		// Token: 0x04003C84 RID: 15492
		public float downforce;

		// Token: 0x04003C85 RID: 15493
		public float forceDistance;

		// Token: 0x04003C86 RID: 15494
		public WheelHit hit;

		// Token: 0x04003C87 RID: 15495
		public Vector2 localRigForce;

		// Token: 0x04003C88 RID: 15496
		public Vector2 localVelocity;

		// Token: 0x04003C89 RID: 15497
		public float angularVelocity;

		// Token: 0x04003C8A RID: 15498
		public Vector3 origin;

		// Token: 0x04003C8B RID: 15499
		public Vector2 tyreForce;

		// Token: 0x04003C8C RID: 15500
		public Vector2 tyreSlip;

		// Token: 0x04003C8D RID: 15501
		public Vector3 velocity;

		// Token: 0x04003C8E RID: 15502
		public bool isBraking;

		// Token: 0x04003C8F RID: 15503
		public bool hasThrottleInput;

		// Token: 0x04003C90 RID: 15504
		public bool isFrontWheel;

		// Token: 0x04003C91 RID: 15505
		public bool isLeftWheel;
	}
}
