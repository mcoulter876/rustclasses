using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000232 RID: 562
public class MagnetCrane : global::GroundVehicle, global::CarPhysics<global::MagnetCrane>.ICar
{
	// Token: 0x06002510 RID: 9488 RVA: 0x000E6A44 File Offset: 0x000E4C44
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MagnetCrane.OnRpcMessage", 0))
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

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06002511 RID: 9489 RVA: 0x000E6B78 File Offset: 0x000E4D78
	public override float DriveWheelVelocity
	{
		get
		{
			return this.GetSpeed();
		}
	}

	// Token: 0x06002512 RID: 9490 RVA: 0x000E6B80 File Offset: 0x000E4D80
	public override float GetThrottleInput()
	{
		if (base.isServer)
		{
			return this.throttleInput;
		}
		throw new NotImplementedException("We don't know magnet crane throttle input on the client.");
	}

	// Token: 0x06002513 RID: 9491 RVA: 0x000E6B9C File Offset: 0x000E4D9C
	public override float GetBrakeInput()
	{
		if (!base.isServer)
		{
			throw new NotImplementedException("We don't know magnet crane brake input on the client.");
		}
		if (this.handbrakeOn)
		{
			return 1f;
		}
		return this.brakeInput;
	}

	// Token: 0x06002514 RID: 9492 RVA: 0x000E6BC8 File Offset: 0x000E4DC8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.crane != null && base.isServer)
		{
			this.yawState = info.msg.crane.yaw;
			this.extensionArmState = info.msg.crane.arm1;
			this.raiseArmState = info.msg.crane.arm2;
		}
	}

	// Token: 0x06002515 RID: 9493 RVA: 0x000E6C34 File Offset: 0x000E4E34
	public override float GetMaxForwardSpeed()
	{
		return 13f;
	}

	// Token: 0x06002516 RID: 9494 RVA: 0x000E6C3C File Offset: 0x000E4E3C
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return base.CanBeLooted(player) && (this.PlayerIsMounted(player) || !base.IsOn());
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06002517 RID: 9495 RVA: 0x000E6C60 File Offset: 0x000E4E60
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

	// Token: 0x06002518 RID: 9496 RVA: 0x000E6C78 File Offset: 0x000E4E78
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.UpdateParams), 0f, 0.1f);
		this.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		this.animator.updateMode = AnimatorUpdateMode.AnimatePhysics;
		this.myRigidbody.centerOfMass = this.COM.localPosition;
		this.carPhysics = new global::CarPhysics<global::MagnetCrane>(this, base.transform, this.rigidBody, this.carSettings);
		this.serverTerrainHandler = new global::VehicleTerrainHandler(this);
		this.Magnet.SetMagnetEnabled(false, null);
		this.spawnOrigin = base.transform.position;
		this.lastDrivenTime = UnityEngine.Time.realtimeSinceStartup;
		GameObject[] onTriggers = this.OnTriggers;
		for (int i = 0; i < onTriggers.Length; i++)
		{
			onTriggers[i].SetActive(false);
		}
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x000E6D48 File Offset: 0x000E4F48
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (!base.IsDriver(player))
		{
			return;
		}
		this.throttleInput = 0f;
		this.steerInput = 0f;
		this.extensionInput = 0f;
		this.yawInput = 0f;
		this.raiseArmInput = 0f;
		if (this.engineController.IsOff)
		{
			if (inputState.IsAnyDown())
			{
				this.engineController.TryStartEngine(player);
			}
		}
		else if (this.engineController.IsOn)
		{
			bool flag = inputState.IsDown(global::BUTTON.SPRINT);
			if (inputState.IsDown(global::BUTTON.RELOAD) && UnityEngine.Time.realtimeSinceStartup > this.nextToggleTime)
			{
				this.Magnet.SetMagnetEnabled(!this.Magnet.IsMagnetOn(), player);
				this.nextToggleTime = UnityEngine.Time.realtimeSinceStartup + 0.5f;
			}
			if (flag)
			{
				float speed = this.GetSpeed();
				float num = 0f;
				if (inputState.IsDown(global::BUTTON.FORWARD))
				{
					num = 1f;
				}
				else if (inputState.IsDown(global::BUTTON.BACKWARD))
				{
					num = -1f;
				}
				if (speed > 1f && num < 0f)
				{
					this.throttleInput = 0f;
					this.brakeInput = -num;
				}
				else if (speed < -1f && num > 0f)
				{
					this.throttleInput = 0f;
					this.brakeInput = num;
				}
				else
				{
					this.throttleInput = num;
					this.brakeInput = 0f;
				}
				if (inputState.IsDown(global::BUTTON.RIGHT))
				{
					this.steerInput = -1f;
				}
				if (inputState.IsDown(global::BUTTON.LEFT))
				{
					this.steerInput = 1f;
				}
			}
			else
			{
				if (inputState.IsDown(global::BUTTON.LEFT))
				{
					this.yawInput = 1f;
				}
				else if (inputState.IsDown(global::BUTTON.RIGHT))
				{
					this.yawInput = -1f;
				}
				else if (inputState.IsDown(global::BUTTON.DUCK))
				{
					float @float = this.animator.GetFloat(global::MagnetCrane.yawParam);
					if (@float > 0.01f && @float < 0.99f)
					{
						this.yawInput = ((@float <= 0.5f) ? -1f : 1f);
					}
				}
				if (inputState.IsDown(global::BUTTON.FORWARD))
				{
					this.raiseArmInput = 1f;
				}
				else if (inputState.IsDown(global::BUTTON.BACKWARD))
				{
					this.raiseArmInput = -1f;
				}
			}
			if (inputState.IsDown(global::BUTTON.FIRE_PRIMARY))
			{
				this.extensionInput = 1f;
			}
			if (inputState.IsDown(global::BUTTON.FIRE_SECONDARY))
			{
				this.extensionInput = -1f;
			}
		}
		this.handbrakeOn = (this.throttleInput == 0f && this.steerInput == 0f);
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x000E6FDC File Offset: 0x000E51DC
	public override float AntiHackVelocity()
	{
		return Mathf.Max(this.GetMaxForwardSpeed() * 1.3f, 30f);
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x000E6FF4 File Offset: 0x000E51F4
	public float GetSteerInput()
	{
		return this.steerInput;
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x000E6FFC File Offset: 0x000E51FC
	public bool GetSteerSpeedMod(float speed)
	{
		return false;
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x000E7000 File Offset: 0x000E5200
	public float GetSteerMaxMult(float speed)
	{
		return 1f;
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x000E7008 File Offset: 0x000E5208
	public override void OnEngineStartFailed()
	{
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x000E700C File Offset: 0x000E520C
	public override bool MeetsEngineRequirements()
	{
		return base.HasDriver();
	}

	// Token: 0x06002520 RID: 9504 RVA: 0x000E7014 File Offset: 0x000E5214
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("MagnetCrane.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			this.rigidBody.ResetInertiaTensor();
			this.rigidBody.inertiaTensor = Vector3.Lerp(this.rigidBody.inertiaTensor, this.customInertiaTensor, 0.5f);
			float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
			float num = Mathf.Clamp(realtimeSinceStartup - this.lastFixedUpdateTime, 0f, 0.5f);
			this.lastFixedUpdateTime = realtimeSinceStartup;
			float speed = this.GetSpeed();
			this.carPhysics.FixedUpdate(UnityEngine.Time.fixedDeltaTime, speed);
			if (this.sleepingCollider != null)
			{
				this.sleepingCollider.SetActive(this.rigidBody.IsSleeping());
			}
			this.serverTerrainHandler.FixedUpdate();
			bool flag = base.IsOn();
			if (base.IsOn())
			{
				float t = Mathf.Max(Mathf.Abs(this.throttleInput), Mathf.Abs(this.steerInput));
				float num2 = Mathf.Lerp(this.idleFuelPerSec, this.maxFuelPerSec, t);
				if (!this.Magnet.HasConnectedObject())
				{
					num2 = Mathf.Min(num2, this.maxFuelPerSec * 0.75f);
				}
				this.engineController.TickFuel(num2);
			}
			this.engineController.CheckEngineState();
			if (base.IsOn() != flag)
			{
				GameObject[] onTriggers = this.OnTriggers;
				for (int i = 0; i < onTriggers.Length; i++)
				{
					onTriggers[i].SetActive(base.IsOn());
				}
			}
			if (Vector3.Dot(base.transform.up, Vector3.down) >= 0.4f)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
			else if (realtimeSinceStartup > this.lastDrivenTime + 14400f)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
			else
			{
				if (this.spawnOrigin != Vector3.zero && this.maxDistanceFromOrigin != 0f)
				{
					if (Vector3Ex.Distance2D(base.transform.position, this.spawnOrigin) > this.maxDistanceFromOrigin)
					{
						if (Vector3Ex.Distance2D(base.transform.position, this.lastDamagePos) > 6f)
						{
							if (base.GetDriver() != null)
							{
								base.GetDriver().ShowToast(global::GameTip.Styles.Red_Normal, global::MagnetCrane.ReturnMessage, false, Array.Empty<string>());
							}
							base.Hurt(this.MaxHealth() * 0.15f, Rust.DamageType.Generic, this, false);
							this.lastDamagePos = base.transform.position;
							this.nextSelfHealTime = realtimeSinceStartup + 3600f;
							global::Effect.server.Run(this.selfDamageEffect.resourcePath, base.transform.position + Vector3.up * 2f, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
							return;
						}
					}
					else if (base.healthFraction < 1f && realtimeSinceStartup > this.nextSelfHealTime && base.SecondsSinceAttacked > 600f)
					{
						this.Heal(1000f);
					}
				}
				if (!base.HasDriver() || !base.IsOn())
				{
					this.handbrakeOn = true;
					this.throttleInput = 0f;
					this.steerInput = 0f;
					base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
					this.Magnet.SetMagnetEnabled(false, null);
				}
				else
				{
					this.lastDrivenTime = realtimeSinceStartup;
					if (this.Magnet.IsMagnetOn() && this.Magnet.HasConnectedObject() && global::GamePhysics.CheckOBB(this.Magnet.GetConnectedOBB(0.75f), 1084293121, QueryTriggerInteraction.Ignore))
					{
						this.Magnet.SetMagnetEnabled(false, null);
						this.nextToggleTime = realtimeSinceStartup + 2f;
						global::Effect.server.Run(this.selfDamageEffect.resourcePath, this.Magnet.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
					}
				}
				this.extensionMove = global::MagnetCrane.<VehicleFixedUpdate>g__UpdateMoveInput|80_0(this.extensionInput, this.extensionMove, 3f, UnityEngine.Time.fixedDeltaTime);
				this.yawMove = global::MagnetCrane.<VehicleFixedUpdate>g__UpdateMoveInput|80_0(this.yawInput, this.yawMove, 3f, UnityEngine.Time.fixedDeltaTime);
				this.raiseArmMove = global::MagnetCrane.<VehicleFixedUpdate>g__UpdateMoveInput|80_0(this.raiseArmInput, this.raiseArmMove, 3f, UnityEngine.Time.fixedDeltaTime);
				bool flag2 = this.extensionInput != 0f || this.raiseArmInput != 0f || this.yawInput != 0f;
				base.SetFlag(global::BaseEntity.Flags.Reserved7, flag2, false, true);
				this.magnetDamage.damageEnabled = (base.IsOn() && flag2);
				this.extensionArmState += this.extensionInput * this.arm1Speed * num;
				this.raiseArmState += this.raiseArmInput * this.arm2Speed * num;
				this.yawState += this.yawInput * this.turnYawSpeed * num;
				this.yawState %= 1f;
				if (this.yawState < 0f)
				{
					this.yawState += 1f;
				}
				this.extensionArmState = Mathf.Clamp(this.extensionArmState, -1f, 1f);
				this.raiseArmState = Mathf.Clamp(this.raiseArmState, -1f, 1f);
				this.UpdateAnimator(UnityEngine.Time.fixedDeltaTime);
				this.Magnet.MagnetThink(UnityEngine.Time.fixedDeltaTime);
				base.SetFlag(global::BaseEntity.Flags.Reserved10, this.throttleInput != 0f || this.steerInput != 0f, false, true);
			}
		}
	}

	// Token: 0x06002521 RID: 9505 RVA: 0x000E75A0 File Offset: 0x000E57A0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.crane = Facepunch.Pool.Get<Crane>();
		info.msg.crane.arm1 = this.extensionArmState;
		info.msg.crane.arm2 = this.raiseArmState;
		info.msg.crane.yaw = this.yawState;
		info.msg.crane.time = this.GetNetworkTime();
		int num = (int)((byte)((this.carPhysics.TankThrottleLeft + 1f) * 7f));
		byte b = (byte)((this.carPhysics.TankThrottleRight + 1f) * 7f);
		byte treadInput = (byte)(num + ((int)b << 4));
		info.msg.crane.treadInput = (int)treadInput;
	}

	// Token: 0x06002522 RID: 9506 RVA: 0x000E7664 File Offset: 0x000E5864
	public void UpdateParams()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002523 RID: 9507 RVA: 0x000E7670 File Offset: 0x000E5870
	public void LateUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (base.HasDriver() && this.IsColliding())
		{
			this.extensionArmState = this.lastExtensionArmState;
			this.raiseArmState = this.lastRaiseArmState;
			this.yawState = this.lastYawState;
			this.extensionInput = -this.extensionInput;
			this.yawInput = -this.yawInput;
			this.raiseArmInput = -this.raiseArmInput;
			this.UpdateAnimator(UnityEngine.Time.deltaTime);
			return;
		}
		this.lastExtensionArmState = this.extensionArmState;
		this.lastRaiseArmState = this.raiseArmState;
		this.lastYawState = this.yawState;
	}

	// Token: 0x06002524 RID: 9508 RVA: 0x000E7714 File Offset: 0x000E5914
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer)
		{
			global::BasePlayer driver = base.GetDriver();
			if (driver != null && info.damageTypes.Has(Rust.DamageType.Bullet))
			{
				Capsule capsule = new Capsule(this.driverCollision.transform.position, this.driverCollision.radius, this.driverCollision.height);
				float num = Vector3.Distance(info.PointStart, info.PointEnd);
				Ray ray = new Ray(info.PointStart, Vector3Ex.Direction(info.PointEnd, info.PointStart));
				RaycastHit raycastHit;
				if (capsule.Trace(ray, out raycastHit, 0.05f, num * 1.2f))
				{
					driver.Hurt(info.damageTypes.Total() * 0.15f, Rust.DamageType.Bullet, info.Initiator, true);
				}
			}
		}
		base.OnAttacked(info);
	}

	// Token: 0x06002525 RID: 9509 RVA: 0x000E77F0 File Offset: 0x000E59F0
	public override void OnDied(global::HitInfo info)
	{
		if (base.HasDriver())
		{
			base.GetDriver().Hurt(10000f, Rust.DamageType.Blunt, info.Initiator, false);
		}
		if (this.explosionEffect.isValid)
		{
			global::Effect.server.Run(this.explosionEffect.resourcePath, this.explosionPoint.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.OnDied(info);
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x000E7858 File Offset: 0x000E5A58
	public bool IsColliding()
	{
		foreach (Transform transform in this.collisionTestingPoints)
		{
			if (transform.gameObject.activeSelf)
			{
				Vector3 position = transform.position;
				Quaternion rotation = transform.rotation;
				if (global::GamePhysics.CheckOBB(new OBB(position, new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z), rotation), 1084293121, QueryTriggerInteraction.Ignore))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002527 RID: 9511 RVA: 0x000E78D8 File Offset: 0x000E5AD8
	public float GetMaxDriveForce()
	{
		return (float)this.engineKW * 10f;
	}

	// Token: 0x06002528 RID: 9512 RVA: 0x000E78E8 File Offset: 0x000E5AE8
	public float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		float num = MathEx.BiasedLerp(1f - absSpeed / topSpeed, 0.5f);
		num = Mathf.Lerp(num, 1f, Mathf.Abs(this.steerInput));
		return this.GetMaxDriveForce() * num;
	}

	// Token: 0x06002529 RID: 9513 RVA: 0x000E7928 File Offset: 0x000E5B28
	public global::CarWheel[] GetWheels()
	{
		return this.wheels;
	}

	// Token: 0x0600252A RID: 9514 RVA: 0x000E7930 File Offset: 0x000E5B30
	public float GetWheelsMidPos()
	{
		return 0f;
	}

	// Token: 0x0600252B RID: 9515 RVA: 0x000E7938 File Offset: 0x000E5B38
	public void UpdateAnimator(float dt)
	{
		this.animator.SetFloat("Arm_01", this.extensionArmState);
		this.animator.SetFloat("Arm_02", this.raiseArmState);
		this.animator.SetFloat("Yaw", this.yawState);
	}

	// Token: 0x0600252C RID: 9516 RVA: 0x000E7988 File Offset: 0x000E5B88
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

	// Token: 0x0600252F RID: 9519 RVA: 0x000E7AA4 File Offset: 0x000E5CA4
	[CompilerGenerated]
	internal static float <VehicleFixedUpdate>g__UpdateMoveInput|80_0(float input, float move, float slowRate, float dt)
	{
		if (input != 0f)
		{
			return input;
		}
		return Mathf.MoveTowards(move, 0f, dt * slowRate);
	}

	// Token: 0x04001356 RID: 4950
	[Header("Magnet Crane")]
	public Animator animator;

	// Token: 0x04001357 RID: 4951
	[SerializeField]
	private Transform COM;

	// Token: 0x04001358 RID: 4952
	[SerializeField]
	public float arm1Speed = 0.01f;

	// Token: 0x04001359 RID: 4953
	[SerializeField]
	public float arm2Speed = 0.01f;

	// Token: 0x0400135A RID: 4954
	[SerializeField]
	public float turnYawSpeed = 0.01f;

	// Token: 0x0400135B RID: 4955
	[SerializeField]
	public global::BaseMagnet Magnet;

	// Token: 0x0400135C RID: 4956
	[SerializeField]
	private global::MagnetCraneAudio mcAudio;

	// Token: 0x0400135D RID: 4957
	[SerializeField]
	public Rigidbody myRigidbody;

	// Token: 0x0400135E RID: 4958
	[SerializeField]
	private Transform[] collisionTestingPoints;

	// Token: 0x0400135F RID: 4959
	[SerializeField]
	public float maxDistanceFromOrigin;

	// Token: 0x04001360 RID: 4960
	[SerializeField]
	private GameObject sleepingCollider;

	// Token: 0x04001361 RID: 4961
	[SerializeField]
	public global::GameObjectRef selfDamageEffect;

	// Token: 0x04001362 RID: 4962
	[SerializeField]
	private global::GameObjectRef explosionEffect;

	// Token: 0x04001363 RID: 4963
	[SerializeField]
	private Transform explosionPoint;

	// Token: 0x04001364 RID: 4964
	[SerializeField]
	private CapsuleCollider driverCollision;

	// Token: 0x04001365 RID: 4965
	[SerializeField]
	private Transform leftHandTarget;

	// Token: 0x04001366 RID: 4966
	[SerializeField]
	private Transform rightHandTarget;

	// Token: 0x04001367 RID: 4967
	[SerializeField]
	private Transform leftFootTarget;

	// Token: 0x04001368 RID: 4968
	[SerializeField]
	private Transform rightFootTarget;

	// Token: 0x04001369 RID: 4969
	[SerializeField]
	public float idleFuelPerSec;

	// Token: 0x0400136A RID: 4970
	[SerializeField]
	public float maxFuelPerSec;

	// Token: 0x0400136B RID: 4971
	[SerializeField]
	private GameObject[] OnTriggers;

	// Token: 0x0400136C RID: 4972
	[SerializeField]
	public global::TriggerHurtEx magnetDamage;

	// Token: 0x0400136D RID: 4973
	[SerializeField]
	public int engineKW = 250;

	// Token: 0x0400136E RID: 4974
	[SerializeField]
	private global::CarWheel[] wheels;

	// Token: 0x0400136F RID: 4975
	[SerializeField]
	public global::CarSettings carSettings;

	// Token: 0x04001370 RID: 4976
	[SerializeField]
	private ParticleSystem exhaustInner;

	// Token: 0x04001371 RID: 4977
	[SerializeField]
	private ParticleSystem exhaustOuter;

	// Token: 0x04001372 RID: 4978
	[SerializeField]
	private global::EmissionToggle lightToggle;

	// Token: 0x04001373 RID: 4979
	public static readonly Translate.Phrase ReturnMessage = new Translate.Phrase("junkyardcrane.return", "Return to the Junkyard. Excessive damage will occur.");

	// Token: 0x04001374 RID: 4980
	private const global::BaseEntity.Flags Flag_ArmMovement = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04001375 RID: 4981
	private const global::BaseEntity.Flags Flag_BaseMovementInput = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04001376 RID: 4982
	private static int leftTreadParam = Animator.StringToHash("left tread movement");

	// Token: 0x04001377 RID: 4983
	private static int rightTreadParam = Animator.StringToHash("right tread movement");

	// Token: 0x04001378 RID: 4984
	private static int yawParam = Animator.StringToHash("Yaw");

	// Token: 0x04001379 RID: 4985
	private static int arm1Param = Animator.StringToHash("Arm_01");

	// Token: 0x0400137A RID: 4986
	private static int arm2Param = Animator.StringToHash("Arm_02");

	// Token: 0x0400137B RID: 4987
	public float steerInput;

	// Token: 0x0400137C RID: 4988
	public float throttleInput;

	// Token: 0x0400137D RID: 4989
	private float brakeInput;

	// Token: 0x0400137E RID: 4990
	public float yawInput;

	// Token: 0x0400137F RID: 4991
	public float extensionInput;

	// Token: 0x04001380 RID: 4992
	public float raiseArmInput;

	// Token: 0x04001381 RID: 4993
	public float extensionMove;

	// Token: 0x04001382 RID: 4994
	public float yawMove;

	// Token: 0x04001383 RID: 4995
	public float raiseArmMove;

	// Token: 0x04001384 RID: 4996
	public float nextToggleTime;

	// Token: 0x04001385 RID: 4997
	public Vector3 spawnOrigin = Vector3.zero;

	// Token: 0x04001386 RID: 4998
	public float lastExtensionArmState;

	// Token: 0x04001387 RID: 4999
	public float lastRaiseArmState;

	// Token: 0x04001388 RID: 5000
	public float lastYawState;

	// Token: 0x04001389 RID: 5001
	public bool handbrakeOn = true;

	// Token: 0x0400138A RID: 5002
	public float nextSelfHealTime;

	// Token: 0x0400138B RID: 5003
	public Vector3 lastDamagePos = Vector3.zero;

	// Token: 0x0400138C RID: 5004
	public float lastDrivenTime;

	// Token: 0x0400138D RID: 5005
	public float lastFixedUpdateTime;

	// Token: 0x0400138E RID: 5006
	public global::CarPhysics<global::MagnetCrane> carPhysics;

	// Token: 0x0400138F RID: 5007
	public global::VehicleTerrainHandler serverTerrainHandler;

	// Token: 0x04001390 RID: 5008
	private Vector3 customInertiaTensor = new Vector3(25000f, 11000f, 19000f);

	// Token: 0x04001391 RID: 5009
	public float extensionArmState;

	// Token: 0x04001392 RID: 5010
	public float raiseArmState;

	// Token: 0x04001393 RID: 5011
	public float yawState = 1f;
}
