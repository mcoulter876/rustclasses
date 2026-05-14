using System;
using System.Collections.Generic;
using ConVar;
using Development.Attributes;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x020000E9 RID: 233
[Development.Attributes.ResetStaticFields]
public class BaseMountable : global::BaseCombatEntity
{
	// Token: 0x0600138C RID: 5004 RVA: 0x0006C654 File Offset: 0x0006A854
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseMountable.OnRpcMessage", 0))
		{
			if (rpc == 1735799362U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_WantsDismount ");
				}
				using (TimeWarning.New("RPC_WantsDismount", 0))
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
							this.RPC_WantsDismount(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_WantsDismount", true);
					}
				}
				return true;
			}
			if (rpc == 4014300952U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_WantsMount ");
				}
				using (TimeWarning.New("RPC_WantsMount", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4014300952U, "RPC_WantsMount", this, player, 3f))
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
							this.RPC_WantsMount(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_WantsMount", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x0600138D RID: 5005 RVA: 0x0006C920 File Offset: 0x0006AB20
	public bool ProtectsFromAnimals
	{
		get
		{
			global::BaseMountable baseMountable;
			if (base.transform.parent != null && base.transform.parent.GetComponent<global::BaseMountable>().Is(out baseMountable))
			{
				return baseMountable.ProtectsFromAnimals;
			}
			return this.protectsFromAnimals;
		}
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x0006C968 File Offset: 0x0006AB68
	public virtual bool CanHoldItems()
	{
		return this.canWieldItems;
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x0006C970 File Offset: 0x0006AB70
	public virtual global::BasePlayer.CameraMode GetMountedCameraMode()
	{
		return this.MountedCameraMode;
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x0006C978 File Offset: 0x0006AB78
	public virtual bool DirectlyMountable()
	{
		return true;
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x0006C97C File Offset: 0x0006AB7C
	public virtual Transform GetEyeOverride()
	{
		if (this.eyePositionOverride != null)
		{
			return this.eyePositionOverride;
		}
		return base.transform;
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x0006C99C File Offset: 0x0006AB9C
	public virtual bool ModifiesThirdPersonCamera()
	{
		return false;
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0006C9A0 File Offset: 0x0006ABA0
	public virtual Vector2 GetPitchClamp()
	{
		return this.pitchClamp;
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0006C9A8 File Offset: 0x0006ABA8
	public virtual Vector2 GetYawClamp()
	{
		return this.yawClamp;
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x0006C9B0 File Offset: 0x0006ABB0
	public virtual bool AnyMounted()
	{
		return base.IsBusy();
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x0006C9B8 File Offset: 0x0006ABB8
	public bool IsMounted()
	{
		return this.AnyMounted();
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x0006C9C0 File Offset: 0x0006ABC0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (base.isServer && !info.forDisk && this._mounted && this._mounted.IsValid())
		{
			info.msg.baseMountable = Facepunch.Pool.Get<ProtoBuf.BaseMountable>();
			info.msg.baseMountable.mounted = this._mounted.net.ID;
		}
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x0006CA30 File Offset: 0x0006AC30
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x0006CA3C File Offset: 0x0006AC3C
	public virtual global::BasePlayer GetMounted()
	{
		if (base.isServer)
		{
			return this._mounted;
		}
		return null;
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x0006CA50 File Offset: 0x0006AC50
	public virtual Vector3 EyePositionForPlayer(global::BasePlayer player, Quaternion lookRot)
	{
		if (player.GetMounted() != this)
		{
			return Vector3.zero;
		}
		return this.GetEyeOverride().position;
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x0006CA74 File Offset: 0x0006AC74
	public virtual Quaternion EyeRotationForPlayer(global::BasePlayer player)
	{
		if (player.GetMounted() != this || !this.overrideEyesRotation)
		{
			return Quaternion.identity;
		}
		return this.GetEyeOverride().rotation;
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x0006CAA0 File Offset: 0x0006ACA0
	public virtual Vector3 EyeCenterForPlayer(global::BasePlayer player, Quaternion lookRot)
	{
		if (player.GetMounted() != this)
		{
			return Vector3.zero;
		}
		return this.eyeCenterOverride.transform.position;
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x0006CAC8 File Offset: 0x0006ACC8
	public virtual float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		Bounds bounds = player.WorldSpaceBounds().ToBounds();
		if (bounds.size == Vector3.zero)
		{
			bounds.size = new Vector3(0.1f, 0.1f, 0.1f);
		}
		info = global::WaterLevel.GetWaterInfo(bounds, true, true, this);
		return global::WaterLevel.Factor(info, bounds);
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x0006CB28 File Offset: 0x0006AD28
	public override float AntiHackVelocity()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity)
		{
			return parentEntity.AntiHackVelocity();
		}
		return base.AntiHackVelocity();
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x0006CB54 File Offset: 0x0006AD54
	public virtual bool PlayerIsMounted(global::BasePlayer player)
	{
		return player.IsValid() && player.GetMounted() == this;
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x0006CB6C File Offset: 0x0006AD6C
	public virtual global::BaseVehicle VehicleParent()
	{
		if (this.ignoreVehicleParent)
		{
			return null;
		}
		return base.GetParentEntity() as global::BaseVehicle;
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x0006CB84 File Offset: 0x0006AD84
	public virtual bool HasValidDismountPosition(global::BasePlayer player)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle != null && !baseVehicle.childMountableHandleDismountPoints)
		{
			return baseVehicle.HasValidDismountPosition(player);
		}
		foreach (Transform transform in this.dismountPositions)
		{
			if (this.ValidDismountPosition(player, transform.transform.position))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x0006CBE4 File Offset: 0x0006ADE4
	protected virtual bool IgnoreChildEntitiesForDismountClipChecks()
	{
		return false;
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x0006CBE8 File Offset: 0x0006ADE8
	public virtual bool ValidDismountPosition(global::BasePlayer player, Vector3 disPos)
	{
		bool debugDismounts = ConVar.Debugging.DebugDismounts;
		Vector3 dismountCheckStart = this.GetDismountCheckStart(player);
		if (debugDismounts)
		{
			Debug.Log(string.Format("ValidDismountPosition debug: Checking dismount point {0} from {1}.", disPos, dismountCheckStart));
		}
		Vector3 start = disPos + new Vector3(0f, 0.5f, 0f);
		Vector3 end = disPos + new Vector3(0f, 1.3f, 0f);
		Collider context = null;
		if (!global::GamePhysics.CheckCapsule(base.isServer ? global::GamePhysics.Realm.Server : global::GamePhysics.Realm.Client, start, end, 0.5f, 1537286401, QueryTriggerInteraction.UseGlobal))
		{
			Vector3 position = disPos + base.transform.up * 0.5f;
			if (base.IsVisibleAndCanSee(position))
			{
				Vector3 newPos = disPos + global::BasePlayer.NoClipOffset();
				if (debugDismounts)
				{
					Debug.Log(string.Format("ValidDismountPosition debug: Dismount point {0} is visible.", disPos));
				}
				if (this.legacyDismount || !global::AntiHack.TestNoClipping(player, dismountCheckStart, newPos, global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin_dismount), ConVar.AntiHack.noclip_backtracking, out context, false, this, false, this.IgnoreChildEntitiesForDismountClipChecks()))
				{
					if (debugDismounts)
					{
						Debug.Log(string.Format("<color=green>ValidDismountPosition debug: Dismount point {0} is valid</color>.", disPos));
					}
					return true;
				}
				if (debugDismounts)
				{
					Debug.Log(string.Format("<color=red>ValidDismountPosition debug: Dismount point {0} is invalid due to antihack</color>.", disPos));
				}
			}
			else if (debugDismounts)
			{
				Debug.Log(string.Format("<color=red>ValidDismountPosition debug: Dismount point {0} is invalid due to IsVisibleAndCanSee</color>.", disPos));
			}
		}
		if (debugDismounts && debugDismounts)
		{
			Debug.Log(string.Format("<color=red>ValidDismountPosition debug: Dismount point {0} is invalid</color>", disPos), context);
		}
		return false;
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x0006CD68 File Offset: 0x0006AF68
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return !this.AnyMounted() && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x0006CD7C File Offset: 0x0006AF7C
	public void EnableMountedPlayerSync()
	{
		this.syncsMountedPlayers = true;
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x0006CD88 File Offset: 0x0006AF88
	public void DisableMountedPlayerSync()
	{
		this.syncsMountedPlayers = false;
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0006CD94 File Offset: 0x0006AF94
	public virtual void MounteeTookDamage(global::BasePlayer mountee, global::HitInfo info)
	{
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x0006CD98 File Offset: 0x0006AF98
	public virtual void LightToggle(global::BasePlayer player)
	{
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x0006CD9C File Offset: 0x0006AF9C
	public virtual void OnWeaponFired(global::BaseProjectile weapon)
	{
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x0006CDA0 File Offset: 0x0006AFA0
	public virtual bool CanSwapToThis(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanSwapToSeat", player, this);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060013AB RID: 5035 RVA: 0x0006CDCC File Offset: 0x0006AFCC
	protected override float PositionTickRate
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x0006CDD4 File Offset: 0x0006AFD4
	public override void OnDied(global::HitInfo info)
	{
		this.DismountAllPlayers();
		base.OnDied(info);
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0006CDE4 File Offset: 0x0006AFE4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_WantsMount(global::BaseEntity.RPCMessage msg)
	{
		this.WantsMount(msg.player);
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x0006CDF4 File Offset: 0x0006AFF4
	public void WantsMount(global::BasePlayer player)
	{
		if (!player.IsValid() || !player.CanInteract())
		{
			return;
		}
		if (Interface.CallHook("OnPlayerWantsMount", player, this) != null)
		{
			return;
		}
		if (!this.DirectlyMountable())
		{
			global::BaseVehicle baseVehicle = this.VehicleParent();
			if (baseVehicle != null && baseVehicle.IsVehicleMountPoint(this))
			{
				baseVehicle.WantsMount(player);
				return;
			}
		}
		this.AttemptMount(player, true);
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0006CE54 File Offset: 0x0006B054
	public virtual void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (this._mounted != null)
		{
			return;
		}
		if (this.IsDead())
		{
			return;
		}
		if (!player.CanMountMountablesNow())
		{
			return;
		}
		if (base.IsTransferring())
		{
			return;
		}
		if (this.IsSeatClipping(this))
		{
			return;
		}
		if (this.ClothingBlocksMounting(player))
		{
			return;
		}
		if (doMountChecks)
		{
			if (this.checkPlayerLosOnMount)
			{
				Vector3 position = player.eyes.position;
				Vector3 vector = this.mountAnchor.position + base.transform.up * this.mountLOSVertOffset;
				Ray ray = new Ray(position, (vector - position).normalized);
				using (PooledList<RaycastHit> pooledList = Facepunch.Pool.Get<PooledList<RaycastHit>>())
				{
					global::GamePhysics.TraceAllUnordered(ray, 0f, pooledList, Vector3.Distance(position, vector), 1218652417, QueryTriggerInteraction.UseGlobal, null);
					foreach (RaycastHit hit in pooledList)
					{
						bool flag = false;
						global::BaseEntity entity = hit.GetEntity();
						if (entity != null && (entity == this || entity == this.VehicleParent()))
						{
							flag = true;
						}
						if (!flag)
						{
							return;
						}
					}
				}
			}
			if (!this.HasValidDismountPosition(player))
			{
				return;
			}
		}
		this.MountPlayer(player);
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x0006CFB4 File Offset: 0x0006B1B4
	public virtual bool AttemptDismount(global::BasePlayer player)
	{
		if (player != this._mounted)
		{
			return false;
		}
		if (base.IsTransferring())
		{
			return false;
		}
		if (!this.AllowPlayerInstigatedDismount(player))
		{
			return false;
		}
		if (this.VehicleParent() != null && !this.VehicleParent().AllowPlayerInstigatedDismount(player))
		{
			return false;
		}
		this.DismountPlayer(player, false);
		return true;
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x0006D010 File Offset: 0x0006B210
	public virtual bool AllowPlayerInstigatedDismount(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x0006D014 File Offset: 0x0006B214
	[global::BaseEntity.RPC_Server]
	public void RPC_WantsDismount(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.HasValidDismountPosition(player))
		{
			Interface.CallHook("OnPlayerDismountFailed", player, this);
			return;
		}
		if (Interface.CallHook("OnPlayerWantsDismount", player, this) != null)
		{
			return;
		}
		if (player != null && player.IsRestrained)
		{
			return;
		}
		this.AttemptDismount(player);
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x0006D06C File Offset: 0x0006B26C
	public bool ShouldRepositionPerFrame()
	{
		return this.mountSyncType != global::BaseMountable.MountSyncType.Parent && (this.mountSyncType != global::BaseMountable.MountSyncType.ParentAIOnly || !(this._mounted is global::HumanNPC));
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x0006D098 File Offset: 0x0006B298
	public void MountPlayer(global::BasePlayer player)
	{
		if (this._mounted != null)
		{
			return;
		}
		if (this.mountAnchor == null)
		{
			return;
		}
		if (Interface.CallHook("CanMountEntity", player, this) != null)
		{
			return;
		}
		player.EnsureDismounted();
		this._mounted = player;
		Transform transform = this.mountAnchor;
		player.SetMounted(this);
		if (!this.ShouldRepositionPerFrame())
		{
			if (player.GetParentEntity() != this)
			{
				player.SetParent(this, true, true);
			}
			player.transform.localPosition = Vector3.zero;
			player.transform.localRotation = Quaternion.identity;
			player.transform.hasChanged = true;
		}
		else
		{
			player.MovePosition(transform.position, true);
			player.transform.rotation = transform.rotation;
			player.ServerRotation = transform.rotation;
		}
		player.OverrideViewAngles(transform.rotation.eulerAngles);
		this._mounted.eyes.NetworkUpdate(transform.rotation);
		player.SendNetworkUpdateImmediate();
		Facepunch.Rust.Analytics.Azure.OnMountEntity(player, this, this.VehicleParent());
		this.OnPlayerMounted();
		Interface.CallHook("OnEntityMounted", this, player);
		if (this.allowedGestures == global::BaseMountable.MountGestureType.None && player.InGesture)
		{
			player.Server_CancelGesture();
		}
		else if (this.allowedGestures == global::BaseMountable.MountGestureType.UpperBody && player.InGesture && player.CurrentGestureIsFullBody)
		{
			player.Server_CancelGesture();
		}
		if (this.IsValid() && player.IsValid())
		{
			player.ProcessMissionEvent(global::BaseMission.MissionEventType.MOUNT_ENTITY, this.net.ID, 1f);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x0006D21C File Offset: 0x0006B41C
	public virtual void OnPlayerMounted()
	{
		if (this._mounted != null)
		{
			global::BaseMountable.Mounted.TryAdd(this);
		}
		this.UpdateMountFlags();
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0006D240 File Offset: 0x0006B440
	public virtual void OnPlayerDismounted(global::BasePlayer player)
	{
		global::BaseMountable.Mounted.Remove(this);
		this.UpdateMountFlags();
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x0006D254 File Offset: 0x0006B454
	public virtual void UpdateMountFlags()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, this._mounted != null, false, true);
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle != null)
		{
			baseVehicle.UpdateMountFlags();
		}
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x0006D290 File Offset: 0x0006B490
	public virtual void DismountAllPlayers()
	{
		if (this._mounted)
		{
			this.DismountPlayer(this._mounted, false);
		}
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x0006D2AC File Offset: 0x0006B4AC
	public void DismountPlayer(global::BasePlayer player, bool lite = false)
	{
		if (this._mounted == null)
		{
			return;
		}
		if (this._mounted != player)
		{
			return;
		}
		if (Interface.CallHook("CanDismountEntity", player, this) != null)
		{
			return;
		}
		if (!this.ShouldRepositionPerFrame())
		{
			this._mounted.SetParent(null, true, true);
		}
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (lite)
		{
			if (baseVehicle != null)
			{
				baseVehicle.PrePlayerDismount(player, this);
			}
			this._mounted.DismountObject();
			this._mounted = null;
			if (baseVehicle != null)
			{
				baseVehicle.PlayerDismounted(player, this);
			}
			this.OnPlayerDismounted(player);
			Interface.CallHook("OnEntityDismounted", this, player);
			return;
		}
		Vector3 position;
		if (!this.GetDismountPosition(player, out position, false) || base.Distance(position) > 10f)
		{
			if (baseVehicle != null)
			{
				baseVehicle.PrePlayerDismount(player, this);
			}
			position = player.transform.position;
			this._mounted.DismountObject();
			this._mounted.MovePosition(position, true);
			this._mounted.transform.rotation = Quaternion.identity;
			this._mounted.ClientRPC(global::RpcTarget.Player("ForcePositionTo", this._mounted), position);
			global::BasePlayer mounted = this._mounted;
			this._mounted = null;
			Debug.LogWarning(string.Concat(new string[]
			{
				"Killing player due to invalid dismount point :",
				player.displayName,
				" / ",
				player.userID.Get().ToString(),
				" on obj : ",
				base.gameObject.name
			}));
			mounted.Hurt(1000f, Rust.DamageType.Suicide, mounted, false);
			if (baseVehicle != null)
			{
				baseVehicle.PlayerDismounted(player, this);
			}
			this.OnPlayerDismounted(player);
			return;
		}
		if (baseVehicle != null)
		{
			baseVehicle.PrePlayerDismount(player, this);
		}
		Collider collider;
		if (global::AntiHack.TestNoClipping(this._mounted, position, position, global::BasePlayer.NoClipRadius(ConVar.AntiHack.noclip_margin), ConVar.AntiHack.noclip_backtracking, out collider, true, null, false, false))
		{
			this._mounted.PauseVehicleNoClipDetection(5f);
		}
		this._mounted.DismountObject();
		this._mounted.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
		this._mounted.OverrideViewAngles(Vector3.zero);
		this._mounted.MovePosition(position, true);
		this._mounted.ForceUpdateTriggers(true, true, true);
		this._mounted.SendNetworkUpdateImmediate();
		this._mounted.SendModelState(true);
		this._mounted = null;
		if (baseVehicle != null)
		{
			baseVehicle.PlayerDismounted(player, this);
		}
		if (player.net != null)
		{
			if (player.GetParentEntity())
			{
				global::BaseEntity parentEntity = player.GetParentEntity();
				player.ClientRPC(global::RpcTarget.Player("ForcePositionToParentOffset", player), parentEntity.transform.InverseTransformPoint(position), parentEntity.net.ID);
			}
			else
			{
				player.ClientRPC(global::RpcTarget.Player("ForcePositionTo", player), position);
				player.ClientRPC(global::RpcTarget.NetworkGroup("ForceResetRotation", player));
			}
		}
		Facepunch.Rust.Analytics.Azure.OnDismountEntity(player, this, baseVehicle);
		Interface.CallHook("OnEntityDismounted", this, player);
		this.OnPlayerDismounted(player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x0006D5B8 File Offset: 0x0006B7B8
	public virtual bool GetDismountPosition(global::BasePlayer player, out Vector3 res, bool silent = false)
	{
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle != null && !baseVehicle.childMountableHandleDismountPoints && baseVehicle.IsVehicleMountPoint(this))
		{
			return baseVehicle.GetDismountPosition(player, out res, false);
		}
		int num = 0;
		foreach (Transform transform in this.dismountPositions)
		{
			if (this.ValidDismountPosition(player, transform.transform.position))
			{
				res = transform.transform.position;
				return true;
			}
			num++;
		}
		if (!silent)
		{
			Debug.LogWarning(string.Concat(new string[]
			{
				"Failed to find dismount position for player :",
				player.displayName,
				" / ",
				player.userID.Get().ToString(),
				" on obj : ",
				base.gameObject.name
			}));
		}
		res = player.transform.position;
		return false;
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x0006D6A4 File Offset: 0x0006B8A4
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.isMobile)
		{
			global::BaseVehicleMountPoint baseVehicleMountPoint = this as global::BaseVehicleMountPoint;
			if (baseVehicleMountPoint == null || baseVehicleMountPoint.RequiresVehicleFixedUpdateOnSeat)
			{
				global::BaseMountable.AllMountables.Add(this);
			}
		}
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x0006D6DC File Offset: 0x0006B8DC
	internal override void DoServerDestroy()
	{
		this.DismountAllPlayers();
		global::BaseMountable.AllMountables.Remove(this);
		base.DoServerDestroy();
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0006D6F8 File Offset: 0x0006B8F8
	public static void FixedUpdateCycle()
	{
		for (int i = global::BaseMountable.AllMountables.Count - 1; i >= 0; i--)
		{
			global::BaseMountable baseMountable = global::BaseMountable.AllMountables[i];
			if (baseMountable == null)
			{
				global::BaseMountable.AllMountables.RemoveAt(i);
			}
			else if (baseMountable.isSpawned)
			{
				baseMountable.VehicleFixedUpdate();
			}
		}
		for (int j = global::BaseMountable.AllMountables.Count - 1; j >= 0; j--)
		{
			global::BaseMountable baseMountable2 = global::BaseMountable.AllMountables[j];
			if (baseMountable2 == null)
			{
				global::BaseMountable.AllMountables.RemoveAt(j);
			}
			else if (baseMountable2.isSpawned)
			{
				baseMountable2.PostVehicleFixedUpdate();
			}
		}
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x0006D794 File Offset: 0x0006B994
	public static void PlayerSyncCycle()
	{
		for (int i = global::BaseMountable.Mounted.Count - 1; i >= 0; i--)
		{
			global::BaseMountable baseMountable = global::BaseMountable.Mounted[i];
			if (baseMountable == null || baseMountable.GetMounted() == null)
			{
				global::BaseMountable.Mounted.RemoveAt(i);
			}
			else if (baseMountable.isSpawned)
			{
				baseMountable.MountedPlayerSync();
			}
		}
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x0006D7F8 File Offset: 0x0006B9F8
	public virtual void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseMountable.VehicleFixedUpdate", 0))
		{
			if (this.wantsBoundaryRepelCheck && this.rigidBody != null && !this.rigidBody.IsSleeping() && !this.rigidBody.isKinematic)
			{
				float world_boundary_force_start_distance = ConVar.vehicle.world_boundary_force_start_distance;
				float world_boundary_force_offset = ConVar.vehicle.world_boundary_force_offset;
				bool flag = global::PointEntity<global::DeepSeaManager>.ServerInstance != null;
				bool flag2 = flag && global::DeepSeaManager.IsInsideDeepSea(base.transform.position);
				Vector3 center = flag2 ? global::DeepSeaManager.DeepSeaBounds.center.WithY(0f) : Vector3.zero;
				float num = flag2 ? float.MaxValue : Mathf.Max(0f, global::ValidBounds.TestDist(this, base.transform.position) - world_boundary_force_offset);
				if (flag)
				{
					global::DeepSeaPortal.PortalModeEnum portalMode = flag2 ? global::DeepSeaPortal.PortalModeEnum.Exit : global::DeepSeaPortal.PortalModeEnum.Entrance;
					if (global::DeepSeaManager.IsInsidePortal(base.transform.position, portalMode))
					{
						OBB obb = flag2 ? global::DeepSeaManager.PortalExitBounds : global::DeepSeaManager.PortalEntranceBounds;
						Transform transform = flag2 ? global::DeepSeaManager.PortalExitTransform : global::DeepSeaManager.PortalEntranceTransform;
						float num2 = Vector3.Dot(base.transform.position - transform.position, transform.forward);
						float num3 = obb.extents.z - num2;
						if (num3 < ConVar.vehicle.deepseaportal_boundary_force_start_distance)
						{
							bool item;
							if (!flag2)
							{
								ValueTuple<bool, Translate.Phrase> valueTuple = global::DeepSeaManager.CanTeleportToDeepSea(this);
								item = valueTuple.Item1;
							}
							else
							{
								ValueTuple<bool, Translate.Phrase> valueTuple = global::DeepSeaManager.CanTeleportToMainIsland(this);
								item = valueTuple.Item1;
							}
							if (!item)
							{
								num = (flag2 ? num3 : Mathf.Min(num, num3));
							}
						}
					}
				}
				if (num < world_boundary_force_start_distance)
				{
					this.ApplyRepelForce(num, world_boundary_force_start_distance, center);
				}
			}
		}
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0006D9C0 File Offset: 0x0006BBC0
	private void ApplyRepelForce(float distToWorldEdge, float forceStartDistance, Vector3 center)
	{
		if (distToWorldEdge > forceStartDistance)
		{
			return;
		}
		Vector3 normalized = (base.transform.position - center).normalized;
		float num = Vector3.Dot(this.rigidBody.velocity, normalized);
		if (num > 0f)
		{
			float num2 = 1f - distToWorldEdge / forceStartDistance;
			this.rigidBody.velocity -= normalized * num * (num2 * num2);
			if (distToWorldEdge < forceStartDistance * 0.25f)
			{
				float d = 1f - distToWorldEdge / (forceStartDistance * 0.25f);
				this.rigidBody.AddForce(-normalized * 20f * d, ForceMode.Acceleration);
			}
		}
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x0006DA74 File Offset: 0x0006BC74
	public virtual void PostVehicleFixedUpdate()
	{
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x0006DA78 File Offset: 0x0006BC78
	public virtual void MountedPlayerSync()
	{
		if (!this.syncsMountedPlayers && global::BaseMountable.canPauseMountedPlayerSync)
		{
			return;
		}
		if (!this.ShouldRepositionPerFrame())
		{
			return;
		}
		this._mounted.transform.rotation = this.mountAnchor.transform.rotation;
		this._mounted.ServerRotation = this.mountAnchor.transform.rotation;
		this._mounted.MovePosition(this.mountAnchor.transform.position, true);
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x0006DAF8 File Offset: 0x0006BCF8
	public virtual void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x0006DAFC File Offset: 0x0006BCFC
	public virtual float GetComfort()
	{
		return 0f;
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x0006DB04 File Offset: 0x0006BD04
	public virtual void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0006DB08 File Offset: 0x0006BD08
	public bool TryFireProjectile(global::StorageContainer ammoStorage, AmmoTypes ammoType, Vector3 firingPos, Vector3 firingDir, global::BasePlayer shooter, float launchOffset, float minSpeed, out global::ServerProjectile projectile)
	{
		projectile = null;
		if (ammoStorage == null)
		{
			return false;
		}
		global::ItemContainer inventory = ammoStorage.inventory;
		return inventory != null && this.TryFireProjectile(inventory, ammoType, firingPos, firingDir, shooter, launchOffset, minSpeed, out projectile);
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x0006DB44 File Offset: 0x0006BD44
	public virtual void FilterServerProjectileAmmo(List<global::Item> ammoList)
	{
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x0006DB48 File Offset: 0x0006BD48
	public bool TryFireProjectile(global::ItemContainer ammoContainer, AmmoTypes ammoType, Vector3 firingPos, Vector3 firingDir, global::BasePlayer shooter, float launchOffset, float minSpeed, out global::ServerProjectile projectile)
	{
		projectile = null;
		if (ammoContainer == null)
		{
			return false;
		}
		bool result = false;
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		ammoContainer.FindAmmo(list, ammoType);
		this.FilterServerProjectileAmmo(list);
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (list[i].amount <= 0)
			{
				list.RemoveAt(i);
			}
		}
		if (list.Count > 0)
		{
			global::Item ammoItem = list[list.Count - 1];
			result = this.FireProjectile(ammoItem, firingPos, firingDir, shooter, launchOffset, minSpeed, out projectile);
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
		return result;
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x0006DBD4 File Offset: 0x0006BDD4
	public bool FireProjectile(global::Item ammoItem, Vector3 firingPos, Vector3 firingDir, global::BasePlayer shooter, float launchOffset, float minSpeed, out global::ServerProjectile projectile)
	{
		global::ItemModProjectile component = ammoItem.info.GetComponent<global::ItemModProjectile>();
		if (this.FireProjectile(component.GetOverrideProjectile(this), firingPos, firingDir, shooter, launchOffset, minSpeed, out projectile))
		{
			ammoItem.UseItem(1);
			return true;
		}
		return false;
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x0006DC10 File Offset: 0x0006BE10
	public bool FireProjectile(global::GameObjectRef projectilePrefab, Vector3 firingPos, Vector3 firingDir, global::BasePlayer shooter, float launchOffset, float minSpeed, out global::ServerProjectile projectile)
	{
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(firingPos, firingDir, out raycastHit, launchOffset, 1237003025))
		{
			launchOffset = raycastHit.distance - 0.1f;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(projectilePrefab.resourcePath, firingPos + firingDir * launchOffset, default(Quaternion), true);
		projectile = baseEntity.GetComponent<global::ServerProjectile>();
		Vector3 vector = projectile.initialVelocity + firingDir * projectile.speed;
		if (minSpeed > 0f)
		{
			float num = Vector3.Dot(vector, firingDir) - minSpeed;
			if (num < 0f)
			{
				vector += firingDir * -num;
			}
		}
		projectile.InitializeVelocity(vector);
		if (shooter.IsValid())
		{
			baseEntity.creatorEntity = shooter;
			baseEntity.OwnerID = shooter.userID;
		}
		baseEntity.Spawn();
		Facepunch.Rust.Analytics.Azure.OnExplosiveLaunched(shooter, baseEntity, this);
		return true;
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x0006DCF8 File Offset: 0x0006BEF8
	public override void DisableTransferProtection()
	{
		base.DisableTransferProtection();
		global::BasePlayer mounted = this.GetMounted();
		if (mounted != null && mounted.IsTransferProtected())
		{
			mounted.DisableTransferProtection();
		}
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x0006DD2C File Offset: 0x0006BF2C
	protected virtual int GetClipCheckMask()
	{
		return 1210122497;
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x0006DD34 File Offset: 0x0006BF34
	public virtual bool IsSeatClipping(global::BaseMountable mountable)
	{
		if (!this.clippingAndVisChecks)
		{
			return false;
		}
		if (mountable == null)
		{
			return false;
		}
		int clipCheckMask = this.GetClipCheckMask();
		Vector3 position = mountable.eyePositionOverride.transform.position;
		Vector3 position2 = mountable.transform.position;
		Vector3 normalized = (position - position2).normalized;
		float num = this.clippingCheckRadius;
		if (mountable.modifiesPlayerCollider)
		{
			num = Mathf.Min(num, mountable.customPlayerCollider.radius);
		}
		Vector3 startPos = position - normalized * (num - 0.2f);
		return this.IsSeatClipping(mountable, startPos, num, clipCheckMask, position2, normalized);
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x0006DDCC File Offset: 0x0006BFCC
	private void DebugSeatClipping(global::BaseMountable mountable, bool clipped, Vector3 startPos, Vector3 endPos, float radius, int mask, bool headOnly)
	{
		if (!ConVar.Debugging.DebugClippingChecks)
		{
			return;
		}
		if (clipped)
		{
			foreach (Collider collider in headOnly ? UnityEngine.Physics.OverlapSphere(startPos, radius, mask, QueryTriggerInteraction.Ignore) : UnityEngine.Physics.OverlapCapsule(startPos, endPos, radius, mask, QueryTriggerInteraction.Ignore))
			{
				Transform root = collider.transform.root;
				Debug.Log(string.Concat(new string[]
				{
					"[Mount Debug] Clipping blocked by ",
					collider.name,
					" (",
					root.name,
					") on ",
					mountable.ShortPrefabName
				}));
			}
		}
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x0006DE68 File Offset: 0x0006C068
	public virtual Vector3 GetMountRagdollVelocity(global::BasePlayer player)
	{
		return Vector3.zero;
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x0006DE70 File Offset: 0x0006C070
	protected virtual bool IsSeatClipping(global::BaseMountable mountable, Vector3 startPos, float radius, int mask, Vector3 seatPos, Vector3 direction)
	{
		bool flag;
		if (this.clippingChecksLocation == global::BaseMountable.ClippingCheckLocation.HeadOnly)
		{
			flag = global::GamePhysics.CheckSphere(startPos, radius, mask, QueryTriggerInteraction.Ignore);
			if (ConVar.Debugging.DebugClippingChecks)
			{
				this.DebugSeatClipping(mountable, flag, startPos, startPos, radius, mask, true);
			}
			return flag;
		}
		Vector3 vector = seatPos + direction * (radius + 0.05f);
		flag = global::GamePhysics.CheckCapsule(startPos, vector, radius, mask, QueryTriggerInteraction.Ignore);
		if (ConVar.Debugging.DebugClippingChecks)
		{
			this.DebugSeatClipping(mountable, flag, startPos, vector, radius, mask, false);
		}
		return flag;
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0006DEE0 File Offset: 0x0006C0E0
	public virtual bool IsSummerDlcVehicle
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x0006DEE4 File Offset: 0x0006C0E4
	public virtual bool IsInstrument()
	{
		return false;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x0006DEE8 File Offset: 0x0006C0E8
	public virtual Vector3 GetDismountCheckStart(global::BasePlayer player)
	{
		Vector3 vector = this.GetMountedPosition() + global::BasePlayer.NoClipOffset();
		Vector3 a = (this.mountAnchor == null) ? base.transform.forward : this.mountAnchor.transform.forward;
		Vector3 a2 = (this.mountAnchor == null) ? base.transform.up : this.mountAnchor.transform.up;
		if (this.mountPose == global::PlayerModel.MountPoses.Chair)
		{
			vector += -a * 0.32f;
			vector += a2 * 0.25f;
		}
		else if (this.mountPose == global::PlayerModel.MountPoses.SitGeneric)
		{
			vector += -a * 0.26f;
			vector += a2 * 0.25f;
		}
		else if (this.mountPose == global::PlayerModel.MountPoses.SitGeneric)
		{
			vector += -a * 0.26f;
		}
		return vector;
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x0006DFE8 File Offset: 0x0006C1E8
	public virtual Vector3 GetMountedPosition()
	{
		if (this.mountAnchor == null)
		{
			return base.transform.position;
		}
		return this.mountAnchor.transform.position;
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x0006E014 File Offset: 0x0006C214
	public virtual float GetSpeed()
	{
		if (!this.isMobile)
		{
			return 0f;
		}
		return Vector3.Dot(base.GetLocalVelocity(), base.transform.forward);
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x0006E03C File Offset: 0x0006C23C
	public bool CanPlayerSeeMountPoint(Ray ray, global::BasePlayer player, float maxDistance)
	{
		if (player == null)
		{
			return false;
		}
		if (this.mountAnchor == null)
		{
			return false;
		}
		RaycastHit hit;
		if (UnityEngine.Physics.SphereCast(ray, 0.25f, out hit, maxDistance, 1218652417))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity != null)
			{
				if (entity == this || base.EqualNetID(entity))
				{
					return true;
				}
				global::BasePlayer basePlayer = entity as global::BasePlayer;
				if (basePlayer != null)
				{
					global::BaseMountable mounted = basePlayer.GetMounted();
					if (mounted == this)
					{
						return true;
					}
					if (mounted != null && mounted.VehicleParent() == this)
					{
						return true;
					}
				}
				global::BaseEntity parentEntity = entity.GetParentEntity();
				if (hit.IsOnLayer(Rust.Layer.Vehicle_Detailed) && (parentEntity == this || base.EqualNetID(parentEntity)))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x0006E100 File Offset: 0x0006C300
	public bool NearMountPoint(global::BasePlayer player)
	{
		return !(player == null) && !(this.mountAnchor == null) && Vector3.Distance(player.transform.position, this.mountAnchor.position) <= this.maxMountDistance && this.CanPlayerSeeMountPoint(player.eyes.HeadRay(), player, 2f);
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x0006E164 File Offset: 0x0006C364
	protected bool ClothingBlocksMounting(global::BasePlayer player)
	{
		if (this.BypassClothingMountBlocks)
		{
			return false;
		}
		foreach (global::Item item in player.inventory.containerWear.itemList)
		{
			if (item.info.ItemModWearable != null && item.info.ItemModWearable.preventsMounting)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060013D9 RID: 5081 RVA: 0x0006E1F0 File Offset: 0x0006C3F0
	protected virtual bool BypassClothingMountBlocks
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x0006E1F4 File Offset: 0x0006C3F4
	public static Vector3 ConvertVector(Vector3 vec)
	{
		for (int i = 0; i < 3; i++)
		{
			if (vec[i] > 180f)
			{
				ref Vector3 ptr = ref vec;
				int index = i;
				ptr[index] -= 360f;
			}
			else if (vec[i] < -180f)
			{
				ref Vector3 ptr = ref vec;
				int index = i;
				ptr[index] += 360f;
			}
		}
		return vec;
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060013DB RID: 5083 RVA: 0x0006E260 File Offset: 0x0006C460
	public virtual bool BlocksDoors
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04000622 RID: 1570
	public static Translate.Phrase dismountPhrase = new Translate.Phrase("dismount", "Dismount");

	// Token: 0x04000623 RID: 1571
	[Header("Base Mountable")]
	public global::BaseMountable.MountSyncType mountSyncType;

	// Token: 0x04000624 RID: 1572
	[Header("View")]
	public Transform eyePositionOverride;

	// Token: 0x04000625 RID: 1573
	public Transform eyeCenterOverride;

	// Token: 0x04000626 RID: 1574
	public bool overrideEyesRotation;

	// Token: 0x04000627 RID: 1575
	public Vector2 pitchClamp = new Vector2(-80f, 50f);

	// Token: 0x04000628 RID: 1576
	public Vector2 yawClamp = new Vector2(-80f, 80f);

	// Token: 0x04000629 RID: 1577
	public bool canWieldItems = true;

	// Token: 0x0400062A RID: 1578
	public bool relativeViewAngles = true;

	// Token: 0x0400062B RID: 1579
	public bool disableLegsWhenMounted;

	// Token: 0x0400062C RID: 1580
	[Header("Mounting")]
	public bool AllowForceMountWhenRestrained;

	// Token: 0x0400062D RID: 1581
	[Tooltip("Allow players to mount other mountables/ladders from this vehicle")]
	public bool mountChaining = true;

	// Token: 0x0400062E RID: 1582
	public Transform mountAnchor;

	// Token: 0x0400062F RID: 1583
	public float mountLOSVertOffset = 0.5f;

	// Token: 0x04000630 RID: 1584
	public float mountedAnimationSpeed;

	// Token: 0x04000631 RID: 1585
	public global::PlayerModel.MountPoses mountPose;

	// Token: 0x04000632 RID: 1586
	public float maxMountDistance = 1.5f;

	// Token: 0x04000633 RID: 1587
	public Transform[] dismountPositions;

	// Token: 0x04000634 RID: 1588
	public bool checkPlayerLosOnMount;

	// Token: 0x04000635 RID: 1589
	public bool disableMeshCullingForPlayers;

	// Token: 0x04000636 RID: 1590
	public bool allowHeadLook;

	// Token: 0x04000637 RID: 1591
	public bool ignoreVehicleParent;

	// Token: 0x04000638 RID: 1592
	public bool legacyDismount;

	// Token: 0x04000639 RID: 1593
	public global::ItemModWearable wearWhileMounted;

	// Token: 0x0400063A RID: 1594
	public bool modifiesPlayerCollider;

	// Token: 0x0400063B RID: 1595
	public global::BasePlayer.CapsuleColliderInfo customPlayerCollider;

	// Token: 0x0400063C RID: 1596
	public float clippingCheckRadius = 0.4f;

	// Token: 0x0400063D RID: 1597
	public bool clippingAndVisChecks;

	// Token: 0x0400063E RID: 1598
	public global::BaseMountable.ClippingCheckLocation clippingChecksLocation;

	// Token: 0x0400063F RID: 1599
	public global::SoundDefinition mountSoundDef;

	// Token: 0x04000640 RID: 1600
	public global::SoundDefinition swapSoundDef;

	// Token: 0x04000641 RID: 1601
	public global::SoundDefinition dismountSoundDef;

	// Token: 0x04000642 RID: 1602
	public global::BaseMountable.DismountConvarType dismountHoldType;

	// Token: 0x04000643 RID: 1603
	[NonSerialized]
	private global::EntityRef _mountedRef;

	// Token: 0x04000644 RID: 1604
	public global::BaseMountable.MountStatType mountTimeStatType;

	// Token: 0x04000645 RID: 1605
	public global::BaseMountable.MountGestureType allowedGestures;

	// Token: 0x04000646 RID: 1606
	public bool canDrinkWhileMounted = true;

	// Token: 0x04000647 RID: 1607
	public bool allowSleeperMounting;

	// Token: 0x04000648 RID: 1608
	[Help("Set this to true if the mountable is enclosed so it doesn't move inside cars and such")]
	public bool animateClothInLocalSpace = true;

	// Token: 0x04000649 RID: 1609
	[SerializeField]
	private bool protectsFromAnimals = true;

	// Token: 0x0400064A RID: 1610
	[Header("Camera")]
	public global::BasePlayer.CameraMode MountedCameraMode;

	// Token: 0x0400064B RID: 1611
	[Header("Rigidbody (Optional)")]
	public Rigidbody rigidBody;

	// Token: 0x0400064C RID: 1612
	public bool wantsBoundaryRepelCheck;

	// Token: 0x0400064D RID: 1613
	[FormerlySerializedAs("needsVehicleTick")]
	public bool isMobile;

	// Token: 0x0400064E RID: 1614
	public float SideLeanAmount = 0.2f;

	// Token: 0x0400064F RID: 1615
	public const float playerHeight = 1.8f;

	// Token: 0x04000650 RID: 1616
	public const float playerRadius = 0.5f;

	// Token: 0x04000651 RID: 1617
	public global::BasePlayer _mounted;

	// Token: 0x04000652 RID: 1618
	public static ListHashSet<global::BaseMountable> AllMountables = new ListHashSet<global::BaseMountable>();

	// Token: 0x04000653 RID: 1619
	public static ListHashSet<global::BaseMountable> Mounted = new ListHashSet<global::BaseMountable>();

	// Token: 0x04000654 RID: 1620
	[ServerVar(Help = "Toggles the usage of mountable MountedPlayerSync optimisations (only used by boat scientists currently)")]
	public static bool canPauseMountedPlayerSync = false;

	// Token: 0x04000655 RID: 1621
	protected bool syncsMountedPlayers = true;

	// Token: 0x04000656 RID: 1622
	public const float MOUNTABLE_TICK_RATE = 0.05f;

	// Token: 0x020000EA RID: 234
	public enum ClippingCheckLocation
	{
		// Token: 0x04000658 RID: 1624
		HeadOnly,
		// Token: 0x04000659 RID: 1625
		WholeBody
	}

	// Token: 0x020000EB RID: 235
	public enum DismountConvarType
	{
		// Token: 0x0400065B RID: 1627
		Misc,
		// Token: 0x0400065C RID: 1628
		Boating,
		// Token: 0x0400065D RID: 1629
		Flying,
		// Token: 0x0400065E RID: 1630
		GroundVehicle,
		// Token: 0x0400065F RID: 1631
		Horse
	}

	// Token: 0x020000EC RID: 236
	public enum MountStatType
	{
		// Token: 0x04000661 RID: 1633
		None,
		// Token: 0x04000662 RID: 1634
		Boating,
		// Token: 0x04000663 RID: 1635
		Flying,
		// Token: 0x04000664 RID: 1636
		Driving
	}

	// Token: 0x020000ED RID: 237
	public enum MountGestureType
	{
		// Token: 0x04000666 RID: 1638
		None,
		// Token: 0x04000667 RID: 1639
		UpperBody
	}

	// Token: 0x020000EE RID: 238
	public enum MountSyncType
	{
		// Token: 0x04000669 RID: 1641
		RepositionPerFrame,
		// Token: 0x0400066A RID: 1642
		Parent,
		// Token: 0x0400066B RID: 1643
		ParentAIOnly
	}
}
