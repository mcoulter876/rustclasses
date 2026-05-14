using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000141 RID: 321
public abstract class BaseSiegeWeapon : global::GroundVehicle, global::IEngineControllerUser, IEntity, global::VehicleChassisVisuals<global::BaseSiegeWeapon>.IClientWheelUser, global::TriggerHurtNotChild.IHurtTriggerUser, global::CarPhysics<global::BaseSiegeWeapon>.ICar, global::ITowing
{
	// Token: 0x060018D9 RID: 6361 RVA: 0x00096754 File Offset: 0x00094954
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseSiegeWeapon.OnRpcMessage", 0))
		{
			if (rpc == 3106222818U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_StartPulling ");
				}
				using (TimeWarning.New("SERVER_StartPulling", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3106222818U, "SERVER_StartPulling", this, player, 3f, false))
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
							this.SERVER_StartPulling(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_StartPulling", true);
					}
				}
				return true;
			}
			if (rpc == 1702315436U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_StopPulling ");
				}
				using (TimeWarning.New("SERVER_StopPulling", 0))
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
							this.SERVER_StopPulling(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_StopPulling", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x060018DA RID: 6362 RVA: 0x00096A20 File Offset: 0x00094C20
	public virtual float SteerAngle { get; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x060018DB RID: 6363 RVA: 0x00096A28 File Offset: 0x00094C28
	public virtual float MaxSteerAngle { get; }

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060018DC RID: 6364 RVA: 0x00096A30 File Offset: 0x00094C30
	public global::SiegeWeaponVehicleAudio vehicleAudio
	{
		get
		{
			return (global::SiegeWeaponVehicleAudio)this.gvAudio;
		}
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x00096A40 File Offset: 0x00094C40
	public override float GetThrottleInput()
	{
		return 0f;
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x00096A48 File Offset: 0x00094C48
	public override float GetBrakeInput()
	{
		if (!base.isServer)
		{
			return 1f;
		}
		if (!this.IsTowing)
		{
			return 1f;
		}
		return 0f;
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x00096A6C File Offset: 0x00094C6C
	public override float GetMaxForwardSpeed()
	{
		return this.GetMaxDriveForce() / this.Mass * 2f;
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x00096A84 File Offset: 0x00094C84
	public virtual float GetMaxDriveForce()
	{
		return 100f;
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x00096A8C File Offset: 0x00094C8C
	public virtual float GetSteerInput()
	{
		return 0f;
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x00096A94 File Offset: 0x00094C94
	public virtual bool IsWaterlogged()
	{
		return this.waterloggedPoint != null && global::WaterLevel.Test(this.waterloggedPoint.position, true, true, this);
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060018E3 RID: 6371 RVA: 0x00096ABC File Offset: 0x00094CBC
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

	// Token: 0x060018E4 RID: 6372 RVA: 0x00096AD8 File Offset: 0x00094CD8
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && !base.HasFlag(global::BaseEntity.Flags.Reserved12) && !pusher.isMounted && !pusher.IsSwimming() && !pusher.IsStandingOnEntity(this, 8192);
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x00096B18 File Offset: 0x00094D18
	protected virtual bool CanPullNow(global::BasePlayer puller)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved12) && !(this.pullingPlayer != null) && !puller.isMounted && !puller.IsSwimming() && !puller.IsStandingOnEntity(this, 8192) && puller.CanInteract();
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x00096B6C File Offset: 0x00094D6C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		}
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x00096B94 File Offset: 0x00094D94
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody.centerOfMass = this.centreOfMassTransform.localPosition;
		this.carPhysics = new global::CarPhysics<global::BaseSiegeWeapon>(this, base.transform, this.rigidBody, this.carSettings);
		this.terrainHandler = new global::VehicleTerrainHandler(this);
		this.lastUseTime = UnityEngine.Time.realtimeSinceStartup;
		if (!this.disablePhysics)
		{
			this.rigidBody.isKinematic = false;
		}
		base.InvokeRandomized(new Action(this.DecayTick), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x00096C34 File Offset: 0x00094E34
	private void DecayTick()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		float num = 1f;
		num /= global::BaseSiegeWeapon.outsideDecayMinutes;
		if (UnityEngine.Time.time < this.lastUseTime + 300f)
		{
			return;
		}
		if (!this.IsOutside())
		{
			num *= 0.1f;
		}
		base.Hurt(this.MaxHealth() * num, Rust.DamageType.Decay, null, true);
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x00096C90 File Offset: 0x00094E90
	public void RefreshLastUseTime()
	{
		this.lastUseTime = UnityEngine.Time.time;
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x00096CA0 File Offset: 0x00094EA0
	public void DisablePhysics()
	{
		this.disablePhysics = true;
		this.rigidBody.isKinematic = true;
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x00096CB8 File Offset: 0x00094EB8
	public void EnablePhysics()
	{
		this.disablePhysics = false;
		this.rigidBody.isKinematic = false;
		this.rigidBody.WakeUp();
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060018EC RID: 6380 RVA: 0x00096CD8 File Offset: 0x00094ED8
	public bool IsTowing
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved14);
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x060018ED RID: 6381 RVA: 0x00096CE8 File Offset: 0x00094EE8
	public bool IsTowingAllowed
	{
		get
		{
			return this.CheckTowingAllowed();
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x060018EE RID: 6382 RVA: 0x00096CF0 File Offset: 0x00094EF0
	public global::BaseEntity TowEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x060018EF RID: 6383 RVA: 0x00096CF4 File Offset: 0x00094EF4
	public Transform TowAnchor
	{
		get
		{
			return this.towAnchor;
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x060018F0 RID: 6384 RVA: 0x00096CFC File Offset: 0x00094EFC
	public Rigidbody TowBody
	{
		get
		{
			return this.rigidBody;
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x00096D04 File Offset: 0x00094F04
	public virtual bool CheckTowingAllowed()
	{
		return !this.IsTowing;
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x00096D10 File Offset: 0x00094F10
	public virtual void OnTowAttach()
	{
		this.EnablePhysics();
		this.carSettings.disableHandbrakes = true;
		this.carSettings.canSleep = false;
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x00096D30 File Offset: 0x00094F30
	public virtual void OnTowDetach()
	{
		this.carSettings.disableHandbrakes = false;
		this.carSettings.canSleep = true;
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x060018F4 RID: 6388 RVA: 0x00096D4C File Offset: 0x00094F4C
	public global::VehicleTerrainHandler.Surface OnSurface
	{
		get
		{
			if (this.terrainHandler == null)
			{
				return global::VehicleTerrainHandler.Surface.Default;
			}
			return this.terrainHandler.OnSurface;
		}
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x00096D64 File Offset: 0x00094F64
	public override void VehicleFixedUpdate()
	{
		base.VehicleFixedUpdate();
		float speed = this.GetSpeed();
		this.carPhysics.FixedUpdate(UnityEngine.Time.fixedDeltaTime, speed);
		this.terrainHandler.FixedUpdate();
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x00096D9C File Offset: 0x00094F9C
	public virtual bool GetSteerSpeedMod(float speed)
	{
		return false;
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x00096DA0 File Offset: 0x00094FA0
	public virtual float GetSteerMaxMult(float speed)
	{
		return 1f;
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x00096DA8 File Offset: 0x00094FA8
	public virtual float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		float maxDriveForce = this.GetMaxDriveForce();
		float bias = Mathf.Lerp(0.3f, 0.75f, this.GetPerformanceFraction());
		float num = MathEx.BiasedLerp(1f - absSpeed / topSpeed, bias);
		return maxDriveForce * num;
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x00096DE4 File Offset: 0x00094FE4
	public virtual float GetPerformanceFraction()
	{
		float t = Mathf.InverseLerp(0.25f, 0.5f, base.healthFraction);
		return Mathf.Lerp(0.5f, 1f, t);
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x00096E18 File Offset: 0x00095018
	public virtual global::CarWheel[] GetWheels()
	{
		return this.wheels;
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x00096E30 File Offset: 0x00095030
	public virtual float GetWheelsMidPos()
	{
		return (this.wheels[0].wheelCollider.transform.localPosition.z - this.wheels[2].wheelCollider.transform.localPosition.z) * 0.5f;
	}

	// Token: 0x060018FC RID: 6396 RVA: 0x00096E7C File Offset: 0x0009507C
	public override void OnDied(global::HitInfo info = null)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved12) && this.pullingPlayer != null)
		{
			this.StopPulling();
		}
		base.OnDied(info);
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x00096EA8 File Offset: 0x000950A8
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_StartPulling(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanPullNow(player))
		{
			return;
		}
		if (this.rigidBody == null)
		{
			return;
		}
		if (Interface.CallHook("OnSiegeWeaponPull", this, msg.player) != null)
		{
			return;
		}
		if (base.OnlyOwnerAccessible() && player != this.creatorEntity)
		{
			return;
		}
		player.metabolism.calories.Subtract(3f);
		player.metabolism.SendChangesToClient();
		if (this.rigidBody.IsSleeping())
		{
			this.rigidBody.WakeUp();
		}
		this.StartPulling(player);
	}

	// Token: 0x060018FE RID: 6398 RVA: 0x00096F40 File Offset: 0x00095140
	[global::BaseEntity.RPC_Server]
	public void SERVER_StopPulling(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.pullingPlayer)
		{
			return;
		}
		this.StopPulling();
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x00096F5C File Offset: 0x0009515C
	private void StartPulling(global::BasePlayer player)
	{
		this.localPullPosition = base.transform.InverseTransformPoint(player.transform.position);
		this.lastPlayerPosition = player.transform.position;
		this.pullingPlayer = player;
		if (this.pullingPlayer != null)
		{
			global::PlayerModifiers.AddToPlayer(this.pullingPlayer, this.pullingPlayerModifiers, 1f, 1f);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		this.carSettings.disableHandbrakes = true;
		base.InvokeRepeating(new Action(this.DoPullAction), 0f, 0f);
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x00097000 File Offset: 0x00095200
	private void StopPulling()
	{
		if (this.pullingPlayer != null)
		{
			this.pullingPlayer.modifiers.RemoveFromSource(global::Modifier.ModifierSource.Interaction);
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StopPulling"));
		this.pullingPlayer = null;
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		this.carSettings.disableHandbrakes = false;
		base.CancelInvoke(new Action(this.DoPullAction));
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x00097070 File Offset: 0x00095270
	protected virtual void DoPullAction()
	{
		if (this.rigidBody == null || this.pullingPlayer == null)
		{
			this.StopPulling();
			return;
		}
		Vector3 position = this.pullingPlayer.transform.position;
		Vector3 vector = base.transform.TransformPoint(this.localPullPosition);
		if (Vector3.Distance(position, vector) >= 1f || this.pullingPlayer.IsDead() || this.pullingPlayer.IsSleeping())
		{
			this.StopPulling();
			return;
		}
		Vector3 vector2 = this.pullingPlayer.transform.position - this.lastPlayerPosition;
		this.lastPlayerPosition = this.pullingPlayer.transform.position;
		if (vector2.magnitude > this.playerMovementThreshold && this.rigidBody.velocity.magnitude < 1.5f)
		{
			Vector3 normalized = (position - vector).normalized;
			float mass = this.rigidBody.mass;
			this.rigidBody.AddForceAtPosition(normalized * mass, vector, ForceMode.Force);
		}
	}

	// Token: 0x06001904 RID: 6404 RVA: 0x000971B0 File Offset: 0x000953B0
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06001905 RID: 6405 RVA: 0x000971BC File Offset: 0x000953BC
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x04000A29 RID: 2601
	public global::SimpleCarVisualsController controller;

	// Token: 0x04000A2A RID: 2602
	[SerializeField]
	[Header("Siege Weapon")]
	protected Transform centreOfMassTransform;

	// Token: 0x04000A2B RID: 2603
	[SerializeField]
	protected global::CarSettings carSettings;

	// Token: 0x04000A2C RID: 2604
	public global::VisualCarWheel[] wheels;

	// Token: 0x04000A2D RID: 2605
	[Header("Towing")]
	public Transform towAnchor;

	// Token: 0x04000A2E RID: 2606
	[SerializeField]
	[Header("Pulling")]
	private List<global::ModifierDefintion> pullingPlayerModifiers;

	// Token: 0x04000A2F RID: 2607
	public const global::BaseEntity.Flags Flag_IsPulled = global::BaseEntity.Flags.Reserved12;

	// Token: 0x04000A30 RID: 2608
	private global::BasePlayer pullingPlayer;

	// Token: 0x04000A31 RID: 2609
	private float _mass = -1f;

	// Token: 0x04000A32 RID: 2610
	protected global::CarPhysics<global::BaseSiegeWeapon> carPhysics;

	// Token: 0x04000A33 RID: 2611
	private bool disablePhysics;

	// Token: 0x04000A34 RID: 2612
	[ServerVar(Help = "How many minutes before a siege weapon loses all its health while outside")]
	public static float outsideDecayMinutes = 600f;

	// Token: 0x04000A35 RID: 2613
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x04000A36 RID: 2614
	private const float INSIDE_DECAY_MULTIPLIER = 0.1f;

	// Token: 0x04000A37 RID: 2615
	private float lastUseTime;

	// Token: 0x04000A38 RID: 2616
	private TimeSince timeSinceDragModSet;

	// Token: 0x04000A39 RID: 2617
	private global::VehicleTerrainHandler terrainHandler;

	// Token: 0x04000A3A RID: 2618
	private Vector3 localPullPosition;

	// Token: 0x04000A3B RID: 2619
	private Vector3 lastPlayerPosition;

	// Token: 0x04000A3C RID: 2620
	private float playerMovementThreshold = 0.01f;
}
