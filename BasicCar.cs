using System;
using UnityEngine;

// Token: 0x02000945 RID: 2373
public class BasicCar : global::BaseVehicle
{
	// Token: 0x06004E28 RID: 20008 RVA: 0x001C4E60 File Offset: 0x001C3060
	public override float AntiHackVelocity()
	{
		return 50f;
	}

	// Token: 0x06004E29 RID: 20009 RVA: 0x001C4E68 File Offset: 0x001C3068
	public override Vector3 EyePositionForPlayer(global::BasePlayer player, Quaternion viewRot)
	{
		if (this.PlayerIsMounted(player))
		{
			return this.driverEye.transform.position;
		}
		return Vector3.zero;
	}

	// Token: 0x06004E2A RID: 20010 RVA: 0x001C4E8C File Offset: 0x001C308C
	public override void ServerInit()
	{
		if (base.isClient)
		{
			return;
		}
		base.ServerInit();
		this.rigidBody = base.GetComponent<Rigidbody>();
		this.rigidBody.centerOfMass = this.centerOfMass.localPosition;
		this.rigidBody.isKinematic = false;
		if (global::BasicCar.chairtest)
		{
			this.SpawnChairTest();
		}
	}

	// Token: 0x06004E2B RID: 20011 RVA: 0x001C4EE4 File Offset: 0x001C30E4
	public void SpawnChairTest()
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.chairRef.resourcePath, this.chairAnchorTest.transform.localPosition, default(Quaternion), true);
		baseEntity.Spawn();
		global::DestroyOnGroundMissing component = baseEntity.GetComponent<global::DestroyOnGroundMissing>();
		if (component != null)
		{
			component.enabled = false;
		}
		MeshCollider component2 = baseEntity.GetComponent<MeshCollider>();
		if (component2)
		{
			component2.convex = true;
		}
		baseEntity.SetParent(this, false, false);
	}

	// Token: 0x06004E2C RID: 20012 RVA: 0x001C4F5C File Offset: 0x001C315C
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BasicCar.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (!base.HasDriver())
			{
				this.NoDriverInput();
			}
			this.ConvertInputToThrottle();
			this.DoSteering();
			this.ApplyForceAtWheels();
			base.SetFlag(global::BaseEntity.Flags.Reserved1, base.HasDriver(), false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, base.HasDriver() && this.lightsOn, false, true);
		}
	}

	// Token: 0x06004E2D RID: 20013 RVA: 0x001C4FE8 File Offset: 0x001C31E8
	public void DoSteering()
	{
		foreach (global::BasicCar.VehicleWheel vehicleWheel in this.wheels)
		{
			if (vehicleWheel.steerWheel)
			{
				vehicleWheel.wheelCollider.steerAngle = this.steering;
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved4, this.steering < -2f, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved5, this.steering > 2f, false, true);
	}

	// Token: 0x06004E2E RID: 20014 RVA: 0x001C505C File Offset: 0x001C325C
	public void ConvertInputToThrottle()
	{
	}

	// Token: 0x06004E2F RID: 20015 RVA: 0x001C5060 File Offset: 0x001C3260
	public void ApplyForceAtWheels()
	{
		if (this.rigidBody == null)
		{
			return;
		}
		Vector3 velocity = this.rigidBody.velocity;
		float num = velocity.magnitude * Vector3.Dot(velocity.normalized, base.transform.forward);
		float num2 = this.brakePedal;
		float num3 = this.gasPedal;
		if (num > 0f && num3 < 0f)
		{
			num2 = 100f;
		}
		else if (num < 0f && num3 > 0f)
		{
			num2 = 100f;
		}
		foreach (global::BasicCar.VehicleWheel vehicleWheel in this.wheels)
		{
			if (vehicleWheel.wheelCollider.isGrounded)
			{
				if (vehicleWheel.powerWheel)
				{
					vehicleWheel.wheelCollider.motorTorque = num3 * this.motorForceConstant;
				}
				if (vehicleWheel.brakeWheel)
				{
					vehicleWheel.wheelCollider.brakeTorque = num2 * this.brakeForceConstant;
				}
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, num2 >= 100f && this.AnyMounted(), false, true);
	}

	// Token: 0x06004E30 RID: 20016 RVA: 0x001C516C File Offset: 0x001C336C
	public void NoDriverInput()
	{
		if (global::BasicCar.chairtest)
		{
			this.gasPedal = Mathf.Sin(Time.time) * 50f;
			return;
		}
		this.gasPedal = 0f;
		this.brakePedal = Mathf.Lerp(this.brakePedal, 100f, Time.deltaTime * this.GasLerpTime / 5f);
	}

	// Token: 0x06004E31 RID: 20017 RVA: 0x001C51CC File Offset: 0x001C33CC
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		if (base.IsDriver(player))
		{
			this.DriverInput(inputState, player);
		}
	}

	// Token: 0x06004E32 RID: 20018 RVA: 0x001C51E0 File Offset: 0x001C33E0
	public void DriverInput(global::InputState inputState, global::BasePlayer player)
	{
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			this.gasPedal = 100f;
			this.brakePedal = 0f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			this.gasPedal = -30f;
			this.brakePedal = 0f;
		}
		else
		{
			this.gasPedal = 0f;
			this.brakePedal = 30f;
		}
		if (inputState.IsDown(global::BUTTON.LEFT))
		{
			this.steering = -60f;
			return;
		}
		if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.steering = 60f;
			return;
		}
		this.steering = 0f;
	}

	// Token: 0x06004E33 RID: 20019 RVA: 0x001C527C File Offset: 0x001C347C
	public override void LightToggle(global::BasePlayer player)
	{
		if (base.IsDriver(player))
		{
			this.lightsOn = !this.lightsOn;
		}
	}

	// Token: 0x04003B46 RID: 15174
	public global::BasicCar.VehicleWheel[] wheels;

	// Token: 0x04003B47 RID: 15175
	public float brakePedal;

	// Token: 0x04003B48 RID: 15176
	public float gasPedal;

	// Token: 0x04003B49 RID: 15177
	public float steering;

	// Token: 0x04003B4A RID: 15178
	public Transform centerOfMass;

	// Token: 0x04003B4B RID: 15179
	public Transform steeringWheel;

	// Token: 0x04003B4C RID: 15180
	public float motorForceConstant = 150f;

	// Token: 0x04003B4D RID: 15181
	public float brakeForceConstant = 500f;

	// Token: 0x04003B4E RID: 15182
	public float GasLerpTime = 20f;

	// Token: 0x04003B4F RID: 15183
	public float SteeringLerpTime = 20f;

	// Token: 0x04003B50 RID: 15184
	public Transform driverEye;

	// Token: 0x04003B51 RID: 15185
	public global::GameObjectRef chairRef;

	// Token: 0x04003B52 RID: 15186
	public Transform chairAnchorTest;

	// Token: 0x04003B53 RID: 15187
	public global::SoundPlayer idleLoopPlayer;

	// Token: 0x04003B54 RID: 15188
	public Transform engineOffset;

	// Token: 0x04003B55 RID: 15189
	public global::SoundDefinition engineSoundDef;

	// Token: 0x04003B56 RID: 15190
	private static bool chairtest;

	// Token: 0x04003B57 RID: 15191
	public float throttle;

	// Token: 0x04003B58 RID: 15192
	public float brake;

	// Token: 0x04003B59 RID: 15193
	public bool lightsOn = true;

	// Token: 0x02000946 RID: 2374
	[Serializable]
	public class VehicleWheel
	{
		// Token: 0x04003B5A RID: 15194
		public Transform shock;

		// Token: 0x04003B5B RID: 15195
		public WheelCollider wheelCollider;

		// Token: 0x04003B5C RID: 15196
		public Transform wheel;

		// Token: 0x04003B5D RID: 15197
		public Transform axle;

		// Token: 0x04003B5E RID: 15198
		public bool steerWheel;

		// Token: 0x04003B5F RID: 15199
		public bool brakeWheel = true;

		// Token: 0x04003B60 RID: 15200
		public bool powerWheel = true;
	}
}
