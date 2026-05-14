using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001D3 RID: 467
public class Drone : global::RemoteControlEntity, global::IRemoteControllableClientCallbacks, global::IRemoteControllable, global::IRemoteControllablePromptProvider, global::IRemoteControllableHostileProvider, global::SamSite.ISamSiteTarget
{
	// Token: 0x06002062 RID: 8290 RVA: 0x000C8A8C File Offset: 0x000C6C8C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Drone.OnRpcMessage", 0))
		{
			if (rpc == 795740894U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_OpenStorage ");
				}
				using (TimeWarning.New("SV_OpenStorage", 0))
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
							this.SV_OpenStorage(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_OpenStorage", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06002063 RID: 8291 RVA: 0x000C8BC0 File Offset: 0x000C6DC0
	public Translate.Phrase ComputerPromptPhrase
	{
		get
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved5))
			{
				return this.cooldownComputerPromptPhrase;
			}
			return this.computerPromptPhrase;
		}
	}

	// Token: 0x06002064 RID: 8292 RVA: 0x000C8BDC File Offset: 0x000C6DDC
	public bool IsRemoteControllableHostile()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06002065 RID: 8293 RVA: 0x000C8BEC File Offset: 0x000C6DEC
	public override bool RequiresMouse
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x06002066 RID: 8294 RVA: 0x000C8BF0 File Offset: 0x000C6DF0
	public override float MaxRange
	{
		get
		{
			return global::Drone.maxControlRange;
		}
	}

	// Token: 0x06002067 RID: 8295 RVA: 0x000C8BF8 File Offset: 0x000C6DF8
	public override void Spawn()
	{
		base.Spawn();
		this.isGrounded = true;
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06002068 RID: 8296 RVA: 0x000C8C08 File Offset: 0x000C6E08
	public override bool CanAcceptInput
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002069 RID: 8297 RVA: 0x000C8C0C File Offset: 0x000C6E0C
	public override void ServerInit()
	{
		base.ServerInit();
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::DroneStorage droneStorage = baseEntity as global::DroneStorage;
			if (droneStorage != null)
			{
				this.storageDrop.Set(droneStorage);
				droneStorage.Drone = this;
			}
		}
	}

	// Token: 0x0600206A RID: 8298 RVA: 0x000C8C7C File Offset: 0x000C6E7C
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		global::DroneStorage droneStorage = child as global::DroneStorage;
		if (droneStorage != null)
		{
			this.storageDrop.Set(droneStorage);
			droneStorage.Drone = this;
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x0600206B RID: 8299 RVA: 0x000C8CB0 File Offset: 0x000C6EB0
	public global::SamSite.SamTargetType SAMTargetType
	{
		get
		{
			return global::SamSite.targetTypeVehicle;
		}
	}

	// Token: 0x0600206C RID: 8300 RVA: 0x000C8CB8 File Offset: 0x000C6EB8
	public bool IsValidSAMTarget(bool staticRespawn)
	{
		return !global::Drone.disableSamTargeting && base.IsBeingControlled && !this.isGrounded && this.IsHostile();
	}

	// Token: 0x0600206D RID: 8301 RVA: 0x000C8CE0 File Offset: 0x000C6EE0
	public override void StopControl(global::CameraViewerId viewerID)
	{
		if (viewerID == base.ControllingViewerId)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
			this.pitch = 0f;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		base.StopControl(viewerID);
	}

	// Token: 0x0600206E RID: 8302 RVA: 0x000C8D48 File Offset: 0x000C6F48
	public override void UserInput(global::InputState inputState, global::CameraViewerId viewerID)
	{
		if (viewerID != base.ControllingViewerId)
		{
			return;
		}
		this.currentInput.Reset();
		int num = (inputState.IsDown(global::BUTTON.FORWARD) ? 1 : 0) + (inputState.IsDown(global::BUTTON.BACKWARD) ? -1 : 0);
		int num2 = (inputState.IsDown(global::BUTTON.RIGHT) ? 1 : 0) + (inputState.IsDown(global::BUTTON.LEFT) ? -1 : 0);
		this.currentInput.movement = new Vector3((float)num2, 0f, (float)num).normalized;
		this.currentInput.throttle = (float)((inputState.IsDown(global::BUTTON.SPRINT) ? 1 : 0) + (inputState.IsDown(global::BUTTON.DUCK) ? -1 : 0));
		this.currentInput.yaw = inputState.current.mouseDelta.x;
		this.currentInput.pitch = inputState.current.mouseDelta.y;
		if (inputState.WasJustPressed(global::BUTTON.FIRE_PRIMARY))
		{
			this.TryStorageDrop();
		}
		this.lastInputTime = UnityEngine.Time.time;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = this.currentInput.throttle > 0f;
		if (flag3 != base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, flag3, false, false);
			flag = true;
		}
		float b = this.pitch;
		this.pitch += this.currentInput.pitch * this.pitchSensitivity;
		this.pitch = Mathf.Clamp(this.pitch, this.pitchMin, this.pitchMax);
		if (!Mathf.Approximately(this.pitch, b))
		{
			flag2 = true;
		}
		if (flag2)
		{
			base.SendNetworkUpdateImmediate();
			return;
		}
		if (flag)
		{
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x0600206F RID: 8303 RVA: 0x000C8F04 File Offset: 0x000C7104
	private void OnPhysicsNeighbourChanged()
	{
		this.body.isKinematic = false;
		this.body.WakeUp();
	}

	// Token: 0x06002070 RID: 8304 RVA: 0x000C8F20 File Offset: 0x000C7120
	public virtual void Update_Server()
	{
		if (!base.isServer || this.IsDead())
		{
			return;
		}
		if (this.storageDrop.IsSet)
		{
			global::DroneStorage droneStorage = this.storageDrop.Get(true);
			base.SetFlag(global::BaseEntity.Flags.Reserved3, !droneStorage.inventory.IsEmpty(), false, true);
			droneStorage.UpdateFlags();
		}
		if (base.IsBeingControlled)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved4, this.IsHostile(), false, true);
		}
		if (base.IsBeingControlled || this.targetPosition == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		float height = global::TerrainMeta.HeightMap.GetHeight(position);
		Vector3 vector = this.targetPosition.Value - this.body.velocity * 0.5f;
		if (this.keepAboveTerrain)
		{
			vector.y = Mathf.Max(vector.y, height + 1f);
		}
		Vector2 a = vector.XZ2D();
		Vector2 b = position.XZ2D();
		Vector3 vector2;
		float num;
		(a - b).XZ3D().ToDirectionAndMagnitude(out vector2, out num);
		this.currentInput.Reset();
		this.lastInputTime = UnityEngine.Time.time;
		if (position.y - height > 1f)
		{
			float d = Mathf.Clamp01(num);
			this.currentInput.movement = base.transform.InverseTransformVector(vector2) * d;
			if (num > 0.5f)
			{
				float y = base.transform.rotation.eulerAngles.y;
				float y2 = Quaternion.FromToRotation(Vector3.forward, vector2).eulerAngles.y;
				this.currentInput.yaw = Mathf.Clamp(Mathf.LerpAngle(y, y2, UnityEngine.Time.deltaTime) - y, -2f, 2f);
			}
		}
		this.currentInput.throttle = Mathf.Clamp(vector.y - position.y, -1f, 1f);
	}

	// Token: 0x06002071 RID: 8305 RVA: 0x000C9110 File Offset: 0x000C7310
	public void FixedUpdate()
	{
		if (!base.isServer || this.IsDead())
		{
			return;
		}
		Vector3 position = base.transform.position;
		if (this.killInTerrain && global::AntiHack.TestInsideTerrain(position))
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		if (this.killInWater)
		{
			float num = this.WaterFactor();
			if (num > 0f)
			{
				if (num > 0.99f)
				{
					base.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				return;
			}
		}
		if ((!base.IsBeingControlled && this.targetPosition == null) || (this.isGrounded && this.currentInput.throttle <= 0f))
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved2))
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
				base.SendNetworkUpdate_Flags();
			}
			if (!this.body.isKinematic && this.body.IsSleeping() && this.lastGroundCheck >= this.groundCheckInterval * 8f)
			{
				this.lastGroundCheck = 0f;
				RaycastHit raycastHit;
				if (this.body.SweepTest(Vector3.down, out raycastHit, this.groundTraceDist, QueryTriggerInteraction.Ignore) && !raycastHit.rigidbody)
				{
					this.body.isKinematic = true;
				}
			}
			return;
		}
		if (this.playerCheckRadius > 0f && this.lastPlayerCheck > (double)this.playerCheckInterval)
		{
			this.lastPlayerCheck = 0.0;
			List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
			global::Vis.Entities<global::BasePlayer>(position, this.playerCheckRadius, list, 131072, QueryTriggerInteraction.Collide);
			if (list.Count > 0)
			{
				this.lastCollision = TimeEx.currentTimestamp;
			}
			Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}
		double currentTimestamp = TimeEx.currentTimestamp;
		object obj = this.lastCollision > 0.0 && currentTimestamp - this.lastCollision < (double)this.collisionDisableTime;
		if (this.enableGrounding)
		{
			if (this.lastGroundCheck >= this.groundCheckInterval)
			{
				this.lastGroundCheck = 0f;
				RaycastHit raycastHit2;
				bool flag = this.body.SweepTest(Vector3.down, out raycastHit2, this.groundTraceDist, QueryTriggerInteraction.Ignore);
				if (!flag && this.isGrounded)
				{
					this.lastPlayerCheck = (double)this.playerCheckInterval;
				}
				this.isGrounded = flag;
			}
			if (this.isGrounded && this.body.IsSleeping())
			{
				this.body.isKinematic = true;
			}
		}
		else
		{
			this.isGrounded = false;
		}
		Vector3 vector = base.transform.TransformDirection(this.currentInput.movement);
		Vector3 a;
		float num2;
		this.body.velocity.WithY(0f).ToDirectionAndMagnitude(out a, out num2);
		float num3 = Mathf.Clamp01(num2 / this.leanMaxVelocity);
		Vector3 a2 = Mathf.Approximately(vector.sqrMagnitude, 0f) ? (-num3 * a) : vector;
		Vector3 normalized = (Vector3.up + a2 * this.leanWeight * num3).normalized;
		Vector3 up = base.transform.up;
		float num4 = Mathf.Max(Vector3.Dot(normalized, up), 0f);
		object obj2 = obj;
		if (obj2 == null || this.isGrounded)
		{
			Vector3 a3 = (this.isGrounded && this.currentInput.throttle <= 0f) ? Vector3.zero : (up * (-1f * UnityEngine.Physics.gravity.y));
			Vector3 b = this.isGrounded ? Vector3.zero : (vector * ((global::Drone.movementSpeedOverride > 0f) ? global::Drone.movementSpeedOverride : this.movementAcceleration));
			float serviceCeiling = global::HotAirBalloon.serviceCeiling;
			float b2 = Mathf.Max(global::HotAirBalloon.minimumAltitudeTerrain, global::TerrainMeta.HeightMap.GetHeight(position));
			this.avgTerrainHeight = Mathf.Lerp(this.avgTerrainHeight, b2, UnityEngine.Time.deltaTime);
			float d = 1f - Mathf.InverseLerp(this.avgTerrainHeight + serviceCeiling - 30f, this.avgTerrainHeight + serviceCeiling, position.y);
			Vector3 b3 = up * (this.currentInput.throttle * ((global::Drone.altitudeSpeedOverride > 0f) ? global::Drone.altitudeSpeedOverride : this.altitudeAcceleration));
			Vector3 a4 = d * (a3 + b3) + b;
			this.body.isKinematic = false;
			this.body.AddForce(a4 * num4, ForceMode.Acceleration);
		}
		if (obj2 == null && !this.isGrounded)
		{
			Vector3 a5 = base.transform.TransformVector(0f, this.currentInput.yaw * this.yawSpeed, 0f);
			Vector3 a6 = Vector3.Cross(Quaternion.Euler(this.body.angularVelocity * this.uprightPrediction) * up, normalized) * this.uprightSpeed;
			float d2 = (num4 < this.uprightDot) ? 0f : num4;
			Vector3 a7 = a5 * num4 + a6 * d2;
			this.body.isKinematic = false;
			this.body.AddTorque(a7 * num4, ForceMode.Acceleration);
		}
		bool flag2 = obj2 == 0;
		if (flag2 != base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, flag2, false, false);
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x06002072 RID: 8306 RVA: 0x000C9650 File Offset: 0x000C7850
	private void TryStorageDrop()
	{
		if (this.isGrounded || this.IsDead())
		{
			return;
		}
		double currentTimestamp = TimeEx.currentTimestamp;
		if (this.lastCollision > 0.0 && currentTimestamp - this.lastCollision < (double)this.collisionDisableTime)
		{
			return;
		}
		this.storageDrop.Get(true).TryServerDrop();
	}

	// Token: 0x06002073 RID: 8307 RVA: 0x000C96B0 File Offset: 0x000C78B0
	public void OnCollisionEnter(Collision collision)
	{
		if (base.isServer)
		{
			this.lastCollision = TimeEx.currentTimestamp;
			float magnitude = collision.relativeVelocity.magnitude;
			if (magnitude > this.hurtVelocityThreshold)
			{
				base.Hurt(Mathf.Pow(magnitude, this.hurtDamagePower), Rust.DamageType.Fall, null, false);
			}
		}
	}

	// Token: 0x06002074 RID: 8308 RVA: 0x000C9700 File Offset: 0x000C7900
	public void OnCollisionStay()
	{
		if (base.isServer)
		{
			this.lastCollision = TimeEx.currentTimestamp;
		}
	}

	// Token: 0x06002075 RID: 8309 RVA: 0x000C9718 File Offset: 0x000C7918
	public override void Hurt(global::HitInfo info)
	{
		base.Hurt(info);
		if (base.isServer && this.disableWhenHurt && info.damageTypes.GetMajorityDamageType() != Rust.DamageType.Fall && UnityEngine.Random.value < this.disableWhenHurtChance)
		{
			this.lastCollision = TimeEx.currentTimestamp;
		}
	}

	// Token: 0x06002076 RID: 8310 RVA: 0x000C9758 File Offset: 0x000C7958
	public override void OnDied(global::HitInfo info)
	{
		if (this.storageDrop.IsSet)
		{
			this.storageDrop.Get(true).DropItems(info.Initiator);
		}
		base.OnDied(info);
	}

	// Token: 0x06002077 RID: 8311 RVA: 0x000C9788 File Offset: 0x000C7988
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x06002078 RID: 8312 RVA: 0x000C9790 File Offset: 0x000C7990
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x000C9794 File Offset: 0x000C7994
	public override Vector3 GetLocalVelocityServer()
	{
		if (this.body == null)
		{
			return Vector3.zero;
		}
		return this.body.velocity;
	}

	// Token: 0x0600207A RID: 8314 RVA: 0x000C97B8 File Offset: 0x000C79B8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.drone = Facepunch.Pool.Get<ProtoBuf.Drone>();
			info.msg.drone.pitch = this.pitch;
		}
	}

	// Token: 0x0600207B RID: 8315 RVA: 0x000C97F0 File Offset: 0x000C79F0
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		global::DroneStorage droneStorage = this.storageDrop.Get(true);
		if (droneStorage != null && !droneStorage.inventory.IsEmpty())
		{
			player.GiveItem(droneStorage.inventory.GetSlot(0), global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
		}
	}

	// Token: 0x0600207C RID: 8316 RVA: 0x000C983C File Offset: 0x000C7A3C
	[global::BaseEntity.RPC_Server]
	public void SV_OpenStorage(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanBeLooted(msg.player))
		{
			return;
		}
		global::DroneStorage droneStorage = this.storageDrop.Get(true);
		if (droneStorage == null)
		{
			return;
		}
		droneStorage.PlayerOpenLoot(msg.player, "", true);
	}

	// Token: 0x0600207D RID: 8317 RVA: 0x000C9884 File Offset: 0x000C7A84
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.drone != null)
		{
			this.pitch = info.msg.drone.pitch;
		}
	}

	// Token: 0x0600207E RID: 8318 RVA: 0x000C98B0 File Offset: 0x000C7AB0
	public virtual void Update()
	{
		this.Update_Server();
		if (base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			Vector3 eulerAngles = this.viewEyes.localRotation.eulerAngles;
			eulerAngles.x = Mathf.LerpAngle(eulerAngles.x, this.pitch, 0.1f);
			this.viewEyes.localRotation = Quaternion.Euler(eulerAngles);
		}
	}

	// Token: 0x0600207F RID: 8319 RVA: 0x000C9914 File Offset: 0x000C7B14
	public override bool CanChangeID(global::BasePlayer player)
	{
		return player != null && base.OwnerID == player.userID && !base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x06002080 RID: 8320 RVA: 0x000C9944 File Offset: 0x000C7B44
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved2) && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x06002081 RID: 8321 RVA: 0x000C995C File Offset: 0x000C7B5C
	public override global::BasePlayer ToPlayer()
	{
		if (!base.IsBeingControlled)
		{
			return null;
		}
		if (base.ControllingViewerId == null)
		{
			return null;
		}
		ulong steamId = base.ControllingViewerId.Value.SteamId;
		if (this.cachedController == null || this.cachedController.OwnerID != steamId)
		{
			this.cachedController = (global::BasePlayer.FindByID(steamId) ?? global::BasePlayer.FindSleeping(steamId));
		}
		return this.cachedController;
	}

	// Token: 0x06002082 RID: 8322 RVA: 0x000C99D4 File Offset: 0x000C7BD4
	public override void OnPickedUpPreItemMove(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUpPreItemMove(createdItem, player);
		if (player != null && player.userID == base.OwnerID)
		{
			createdItem.text = base.GetIdentifier();
		}
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x000C9A08 File Offset: 0x000C7C08
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		base.transform.position += base.transform.up * this.deployYOffset;
		if (this.body != null)
		{
			this.body.velocity = Vector3.zero;
			this.body.angularVelocity = Vector3.zero;
		}
		if (fromItem != null && !string.IsNullOrEmpty(fromItem.text) && global::ComputerStation.IsValidIdentifier(fromItem.text))
		{
			base.UpdateIdentifier(fromItem.text, false);
		}
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x000C9AA4 File Offset: 0x000C7CA4
	public override bool IsHostile()
	{
		if (base.IsHostile())
		{
			return true;
		}
		if (this.storageDrop.IsValid(true))
		{
			global::Item slot = this.storageDrop.Get(true).inventory.GetSlot(0);
			return ((slot != null) ? slot.GetHeldEntity() : null) is global::ThrownWeapon;
		}
		return false;
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x000C9AF8 File Offset: 0x000C7CF8
	public override bool ShouldNetworkOwnerInfo()
	{
		return true;
	}

	// Token: 0x06002086 RID: 8326 RVA: 0x000C9AFC File Offset: 0x000C7CFC
	public override bool ShouldInheritNetworkGroup()
	{
		return false;
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x000C9B00 File Offset: 0x000C7D00
	public override float AntiHackVelocity()
	{
		return 30f;
	}

	// Token: 0x04000FF1 RID: 4081
	[ReplicatedVar(Help = "How far drones can be flown away from the controlling computer station", ShowInAdminUI = true, Default = "600")]
	public static float maxControlRange = 750f;

	// Token: 0x04000FF2 RID: 4082
	[ServerVar(Help = "If greater than zero, overrides the drone's planar movement speed")]
	public static float movementSpeedOverride = 0f;

	// Token: 0x04000FF3 RID: 4083
	[ServerVar(Help = "If greater than zero, overrides the drone's vertical movement speed")]
	public static float altitudeSpeedOverride = 0f;

	// Token: 0x04000FF4 RID: 4084
	[ServerVar]
	public static bool disableSamTargeting;

	// Token: 0x04000FF5 RID: 4085
	[ClientVar(ClientAdmin = true)]
	public static float windTimeDivisor = 10f;

	// Token: 0x04000FF6 RID: 4086
	[ClientVar(ClientAdmin = true)]
	public static float windPositionDivisor = 100f;

	// Token: 0x04000FF7 RID: 4087
	[ClientVar(ClientAdmin = true)]
	public static float windPositionScale = 1f;

	// Token: 0x04000FF8 RID: 4088
	[ClientVar(ClientAdmin = true)]
	public static float windRotationMultiplier = 45f;

	// Token: 0x04000FF9 RID: 4089
	[ClientVar(ClientAdmin = true)]
	public static float windLerpSpeed = 0.1f;

	// Token: 0x04000FFA RID: 4090
	public const global::BaseEntity.Flags Flag_ThrottleUp = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000FFB RID: 4091
	public const global::BaseEntity.Flags Flag_Flying = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04000FFC RID: 4092
	public const global::BaseEntity.Flags Flag_HoldingItem = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04000FFD RID: 4093
	private const global::BaseEntity.Flags Flag_IsHostile = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04000FFE RID: 4094
	public const global::BaseEntity.Flags Flag_DropCooldown = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000FFF RID: 4095
	[Header("Drone")]
	public Rigidbody body;

	// Token: 0x04001000 RID: 4096
	public Transform modelRoot;

	// Token: 0x04001001 RID: 4097
	public bool killInWater = true;

	// Token: 0x04001002 RID: 4098
	public bool killInTerrain = true;

	// Token: 0x04001003 RID: 4099
	public bool enableGrounding = true;

	// Token: 0x04001004 RID: 4100
	public bool keepAboveTerrain = true;

	// Token: 0x04001005 RID: 4101
	public float groundTraceDist = 0.1f;

	// Token: 0x04001006 RID: 4102
	public float groundCheckInterval = 0.05f;

	// Token: 0x04001007 RID: 4103
	public float altitudeAcceleration = 10f;

	// Token: 0x04001008 RID: 4104
	public float movementAcceleration = 10f;

	// Token: 0x04001009 RID: 4105
	public float yawSpeed = 2f;

	// Token: 0x0400100A RID: 4106
	public float uprightSpeed = 2f;

	// Token: 0x0400100B RID: 4107
	public float uprightPrediction = 0.15f;

	// Token: 0x0400100C RID: 4108
	public float uprightDot = 0.5f;

	// Token: 0x0400100D RID: 4109
	public float leanWeight = 0.1f;

	// Token: 0x0400100E RID: 4110
	public float leanMaxVelocity = 5f;

	// Token: 0x0400100F RID: 4111
	public float hurtVelocityThreshold = 3f;

	// Token: 0x04001010 RID: 4112
	public float hurtDamagePower = 3f;

	// Token: 0x04001011 RID: 4113
	public float collisionDisableTime = 0.25f;

	// Token: 0x04001012 RID: 4114
	public float pitchMin = -60f;

	// Token: 0x04001013 RID: 4115
	public float pitchMax = 60f;

	// Token: 0x04001014 RID: 4116
	public float pitchSensitivity = -5f;

	// Token: 0x04001015 RID: 4117
	public bool disableWhenHurt;

	// Token: 0x04001016 RID: 4118
	[Range(0f, 1f)]
	public float disableWhenHurtChance = 0.25f;

	// Token: 0x04001017 RID: 4119
	public float playerCheckInterval = 0.1f;

	// Token: 0x04001018 RID: 4120
	public float playerCheckRadius;

	// Token: 0x04001019 RID: 4121
	public float deployYOffset = 0.1f;

	// Token: 0x0400101A RID: 4122
	public Translate.Phrase computerPromptPhrase;

	// Token: 0x0400101B RID: 4123
	public Translate.Phrase cooldownComputerPromptPhrase;

	// Token: 0x0400101C RID: 4124
	[Header("Sound")]
	public global::SoundDefinition movementLoopSoundDef;

	// Token: 0x0400101D RID: 4125
	public global::SoundDefinition movementStartSoundDef;

	// Token: 0x0400101E RID: 4126
	public global::SoundDefinition movementStopSoundDef;

	// Token: 0x0400101F RID: 4127
	public AnimationCurve movementLoopPitchCurve;

	// Token: 0x04001020 RID: 4128
	public float movementSpeedReference = 50f;

	// Token: 0x04001021 RID: 4129
	[Header("Animation")]
	public float propellerMaxSpeed = 1000f;

	// Token: 0x04001022 RID: 4130
	public float propellerAcceleration = 3f;

	// Token: 0x04001023 RID: 4131
	public Transform propellerA;

	// Token: 0x04001024 RID: 4132
	public Transform propellerB;

	// Token: 0x04001025 RID: 4133
	public Transform propellerC;

	// Token: 0x04001026 RID: 4134
	public Transform propellerD;

	// Token: 0x04001027 RID: 4135
	public float pitch;

	// Token: 0x04001028 RID: 4136
	private global::EntityRef<global::DroneStorage> storageDrop;

	// Token: 0x04001029 RID: 4137
	public Vector3? targetPosition;

	// Token: 0x0400102A RID: 4138
	public global::Drone.DroneInputState currentInput;

	// Token: 0x0400102B RID: 4139
	public float lastInputTime;

	// Token: 0x0400102C RID: 4140
	public double lastCollision = -1000.0;

	// Token: 0x0400102D RID: 4141
	public TimeSince lastGroundCheck;

	// Token: 0x0400102E RID: 4142
	public bool isGrounded;

	// Token: 0x0400102F RID: 4143
	public global::RealTimeSinceEx lastPlayerCheck;

	// Token: 0x04001030 RID: 4144
	private float avgTerrainHeight;

	// Token: 0x04001031 RID: 4145
	private global::BasePlayer cachedController;

	// Token: 0x020001D4 RID: 468
	public struct DroneInputState
	{
		// Token: 0x0600208A RID: 8330 RVA: 0x000C9C98 File Offset: 0x000C7E98
		public void Reset()
		{
			this.movement = Vector3.zero;
			this.pitch = 0f;
			this.yaw = 0f;
		}

		// Token: 0x04001032 RID: 4146
		public Vector3 movement;

		// Token: 0x04001033 RID: 4147
		public float throttle;

		// Token: 0x04001034 RID: 4148
		public float pitch;

		// Token: 0x04001035 RID: 4149
		public float yaw;
	}
}
