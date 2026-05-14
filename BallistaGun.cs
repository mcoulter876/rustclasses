using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200008C RID: 140
public class BallistaGun : global::BaseVehicleSeat
{
	// Token: 0x06000F80 RID: 3968 RVA: 0x00053578 File Offset: 0x00051778
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BallistaGun.OnRpcMessage", 0))
		{
			if (rpc == 1188838966U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_CancelReload ");
				}
				using (TimeWarning.New("SERVER_CancelReload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1188838966U, "SERVER_CancelReload", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1188838966U, "SERVER_CancelReload", this, player, true))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1188838966U, "SERVER_CancelReload", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1188838966U, "SERVER_CancelReload", this, player, 3f, false))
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
							this.SERVER_CancelReload(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_CancelReload", true);
					}
				}
				return true;
			}
			if (rpc == 296086248U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_FireClientProjectile ");
				}
				using (TimeWarning.New("SERVER_FireClientProjectile", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(296086248U, "SERVER_FireClientProjectile", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(296086248U, "SERVER_FireClientProjectile", this, player, true))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(296086248U, "SERVER_FireClientProjectile", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(296086248U, "SERVER_FireClientProjectile", this, player, 3f, false))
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
							this.SERVER_FireClientProjectile(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_FireClientProjectile", true);
					}
				}
				return true;
			}
			if (rpc == 2817383917U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_ReloadStart ");
				}
				using (TimeWarning.New("SERVER_ReloadStart", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2817383917U, "SERVER_ReloadStart", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2817383917U, "SERVER_ReloadStart", this, player, true))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2817383917U, "SERVER_ReloadStart", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2817383917U, "SERVER_ReloadStart", this, player, 3f, false))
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
							this.SERVER_ReloadStart(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SERVER_ReloadStart", true);
					}
				}
				return true;
			}
			if (rpc == 4118009042U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_SwitchAmmoTo ");
				}
				using (TimeWarning.New("SERVER_SwitchAmmoTo", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4118009042U, "SERVER_SwitchAmmoTo", this, player, 5UL))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_SwitchAmmoTo(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SERVER_SwitchAmmoTo", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x00053C64 File Offset: 0x00051E64
	private bool HasOwner()
	{
		return this.ballistaOwner != null;
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x00053C74 File Offset: 0x00051E74
	public bool IsLoaded()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5) && this.magazine.contents == this.magazine.capacity && this.reloadProgress >= 0.94f;
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x00053CB0 File Offset: 0x00051EB0
	private bool CanFire()
	{
		return this.IsLoaded() && !base.HasFlag(global::BaseEntity.Flags.Reserved4) && !this.OwnerIsWaterlogged();
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x00053CD4 File Offset: 0x00051ED4
	protected bool CanReload()
	{
		return !this.IsLoaded() && this.lastReloadStartTime > 1f && !this.OwnerIsWaterlogged();
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x00053CFC File Offset: 0x00051EFC
	public virtual bool OwnerIsWaterlogged()
	{
		return this.HasOwner() && this.ballistaOwner.IsWaterlogged();
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x00053D14 File Offset: 0x00051F14
	public override void InitShared()
	{
		base.InitShared();
		this.originalLocalMountPos = this.mountAnchor.localPosition;
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x00053D30 File Offset: 0x00051F30
	private bool UpdateManualAim(global::InputState inputState)
	{
		if (this.reloadPreventsAiming && base.HasFlag(global::BaseEntity.Flags.Reserved4))
		{
			return false;
		}
		float y = this.mountAnchor.position.y;
		this.MoveMountAnchor();
		float num = y - this.mountAnchor.position.y;
		float num2 = 0f;
		if (Mathf.Abs(num) > 0.0001f)
		{
			num2 = -num * 50f;
		}
		float num3 = -inputState.current.mouseDelta.y * this.turnSensivity;
		float num4 = inputState.current.mouseDelta.x * this.turnSensivity;
		float num5 = this.turnSensivity * 2.5f;
		if (inputState.IsDown(global::BUTTON.LEFT))
		{
			num4 -= num5;
		}
		if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			num4 += num5;
		}
		if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			num3 += num5;
		}
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			num3 += -num5;
		}
		num3 += num2;
		if (!this.CanRotateInDirection(num4 > 0f))
		{
			num4 = 0f;
		}
		if (this.runBoundsChecks)
		{
			if (num4 != 0f && !this.CheckBallistaBounds((num4 < 0f) ? global::BallistaGun.AimDirection.Left : global::BallistaGun.AimDirection.Right))
			{
				num4 = 0f;
			}
			if (num3 != 0f && !this.CheckBallistaBounds((num3 < 0f) ? global::BallistaGun.AimDirection.Up : global::BallistaGun.AimDirection.Down))
			{
				num3 = 0f;
			}
		}
		Vector3 vector = Quaternion.LookRotation(this.aimDir, base.transform.up).eulerAngles + new Vector3(num3, num4, 0f);
		vector.x = this.ClampPitch(vector.x);
		Transform transform = this.HasOwner() ? base.transform.parent : this.yawTransform;
		vector.y = this.ClampYaw(vector.y, Quaternion.LookRotation(transform.forward, base.transform.up).eulerAngles.y);
		Vector3 vector2 = Quaternion.Euler(vector) * Vector3.forward;
		bool result = !Mathf.Approximately(this.aimDir.x, vector2.x) || !Mathf.Approximately(this.aimDir.y, vector2.y) || !Mathf.Approximately(this.aimDir.z, vector2.z);
		this.aimDir = vector2;
		return result;
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x00053F80 File Offset: 0x00052180
	private bool CanRotateInDirection(bool rotatingLeft)
	{
		Transform checkTransform = rotatingLeft ? this.leftGroundCheckTransform : this.rightGroundCheckTransform;
		Transform[] array = rotatingLeft ? this.leftSideCheckPositions : this.rightSideCheckPositions;
		if (!this.HasGround(checkTransform))
		{
			return false;
		}
		if (this.runSideChecks)
		{
			foreach (Transform transform in array)
			{
				if (this.HasColliderBlockingRotation(transform.position, transform.forward))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x00053FF4 File Offset: 0x000521F4
	public void RotateBallista(float dt)
	{
		if (this.isMountedOnVehicle && base.transform.parent == null)
		{
			return;
		}
		if (this.aimDir == Vector3.zero)
		{
			return;
		}
		float speed = 50f;
		Transform transform = this.isMountedOnVehicle ? base.transform.parent : base.transform;
		if (this.useVehicleParentYaw)
		{
			transform = base.GetRootParentEntity().transform;
		}
		Vector3 vector = transform.InverseTransformDirection(this.aimDir);
		if (this.useVehicleParentYaw && transform != base.transform)
		{
			vector = this.aimDir;
		}
		if (vector == Vector3.zero)
		{
			return;
		}
		Quaternion quaternion = Quaternion.LookRotation(vector, Vector3.up);
		float y = this.ClampYaw(quaternion.eulerAngles.y, 0f);
		float x = this.ClampPitch(quaternion.eulerAngles.x);
		Quaternion rhs = Quaternion.Euler(0f, y, 0f);
		Quaternion quaternion2 = Quaternion.Euler(x, 0f, 0f);
		Quaternion quaternion3 = transform.rotation * rhs;
		if (this.yawTransform.rotation != quaternion3)
		{
			this.yawTransform.rotation = Mathx.Lerp(this.yawTransform.rotation, quaternion3, speed, dt);
		}
		if (this.pitchTransform.localRotation != quaternion2)
		{
			this.pitchTransform.localRotation = Mathx.Lerp(this.pitchTransform.localRotation, quaternion2, speed, dt);
		}
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x00054170 File Offset: 0x00052370
	private void UpdatePlayerModelPose()
	{
		Quaternion quaternion = Quaternion.LookRotation(this.muzzle.forward, Vector3.up);
		float t = Mathf.InverseLerp(this.pitchClamp.y, this.pitchClamp.x, Mathf.DeltaAngle(0f, quaternion.eulerAngles.x));
		this.verticalRatio = Mathf.Lerp(-1f, 1f, t);
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x000541DC File Offset: 0x000523DC
	private float ClampPitch(float pitch)
	{
		float num = Mathf.Clamp(Mathf.DeltaAngle(0f, pitch), this.pitchClamp.x, this.pitchClamp.y);
		if (num < 0f)
		{
			num += 360f;
		}
		return num;
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x00054224 File Offset: 0x00052424
	private float ClampYaw(float targetYaw, float parentYaw)
	{
		float num = Mathf.DeltaAngle(parentYaw, targetYaw);
		num = Mathf.Clamp(num, this.yawClamp.x, this.yawClamp.y);
		return parentYaw + num;
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0005425C File Offset: 0x0005245C
	protected global::Item GetAmmoFromPlayerInventory(global::BasePlayer player)
	{
		global::Item item = player.inventory.FindItemByItemID(this.magazine.ammoType.itemid);
		if (item == null && !this.magazine.allowAmmoSwitching)
		{
			return null;
		}
		if (item == null)
		{
			global::Item item2 = player.inventory.FindAmmo(this.magazine.definition.ammoTypes);
			if (item2 == null)
			{
				return null;
			}
			item = player.inventory.FindItemByItemID(item2.info.itemid);
			if (item == null)
			{
				return null;
			}
		}
		return item;
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x000542D8 File Offset: 0x000524D8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x000542E4 File Offset: 0x000524E4
	protected virtual bool HasGround(Transform checkTransform)
	{
		RaycastHit raycastHit = default(RaycastHit);
		float maxDistance = 1f;
		Vector3 up = checkTransform.up;
		Vector3 direction = -up;
		Vector3 b = up * 0.6f;
		return UnityEngine.Physics.SphereCast(checkTransform.position + b, 0.5f, direction, out raycastHit, maxDistance, 1503731969) && raycastHit.normal.y > 0f;
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x00054350 File Offset: 0x00052550
	private bool HasColliderBlockingRotation(Vector3 origin, Vector3 direction)
	{
		float maxDistance = 0.2f;
		RaycastHit raycastHit;
		return UnityEngine.Physics.SphereCast(origin, 0.05f, direction, out raycastHit, maxDistance, 1503731969);
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x00054378 File Offset: 0x00052578
	private void MoveMountAnchor()
	{
		float maxDistance = 2f;
		Vector3 origin = this.mountAnchor.parent.TransformPoint(this.originalLocalMountPos) + Vector3.up * 0.8f;
		Vector3 down = Vector3.down;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.SphereCast(origin, 0.05f, down, out raycastHit, maxDistance, 1503731969))
		{
			float y = raycastHit.point.y;
			float y2 = this.mountAnchor.parent.TransformPoint(this.originalLocalMountPos).y;
			if (Mathf.Abs(y - y2) < 0.5f)
			{
				this.mountAnchor.position = raycastHit.point;
			}
		}
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x00054418 File Offset: 0x00052618
	private bool CanRotate()
	{
		if (this.HasOwner())
		{
			return !this.ballistaOwner.IsStationary();
		}
		return this.AnyMounted();
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x00054438 File Offset: 0x00052638
	protected bool CanSeeFirePoint(global::BasePlayer player, float radius)
	{
		Vector3 center = player.eyes.center;
		Vector3 position = player.eyes.position;
		Vector3 position2 = this.muzzle.position;
		int layerMask = 2162689;
		return global::GamePhysics.LineOfSightRadius(center, position, layerMask, radius, this) && global::GamePhysics.LineOfSightRadius(position, position2, layerMask, radius, this);
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x00054488 File Offset: 0x00052688
	private bool CheckBallistaBounds(global::BallistaGun.AimDirection direction)
	{
		List<Bounds> list = Facepunch.Pool.Get<List<Bounds>>();
		bool flag = direction == global::BallistaGun.AimDirection.Up || direction == global::BallistaGun.AimDirection.Down;
		Vector3 vector = this.pitchTransform.position;
		if (flag)
		{
			vector += ((direction == global::BallistaGun.AimDirection.Up) ? this.pitchTransform.up : (-this.pitchTransform.up)).normalized * 0.05f;
			list.Add(this.areaChecks[this.areaChecks.Length - 1]);
		}
		else
		{
			int num = (direction == global::BallistaGun.AimDirection.Left) ? 0 : 1;
			list.Add(this.areaChecks[num]);
			list.Add(this.areaChecks[this.areaChecks.Length - 1]);
		}
		bool result = true;
		foreach (Bounds bounds in list)
		{
			if (global::SocketMod_AreaCheck.IsInArea(vector, this.pitchTransform.rotation, bounds, 1503731969, this))
			{
				result = false;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Bounds>(ref list);
		return result;
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x000545AC File Offset: 0x000527AC
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.ServerTick), UnityEngine.Random.Range(0f, 1f), 0.015f);
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x000545DC File Offset: 0x000527DC
	private void ServerTick()
	{
		if (!base.isServer)
		{
			return;
		}
		float dt = (float)this.timeSinceLastServerTick;
		this.timeSinceLastServerTick = 0.0;
		if (this.CanRotate())
		{
			this.RotateBallista(dt);
		}
		if (!this.HasOwner() && this.AnyMounted() && this.IsSeatClipping(this))
		{
			this.DismountAllPlayers();
		}
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x00054644 File Offset: 0x00052844
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		this.UpdateManualAim(inputState);
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x00054658 File Offset: 0x00052858
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		if (newParent != null && this.aimDir == Vector3.zero)
		{
			this.aimDir = newParent.transform.forward;
		}
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x00054690 File Offset: 0x00052890
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		this.TogglePlayerServerCollider(true);
		this.aimDir = this.pitchTransform.forward;
		if (this.alignRotationToParent && base.transform.parent != null)
		{
			this.aimDir = base.transform.parent.InverseTransformDirection(this.aimDir);
		}
		this.SendAimDirImmediate(false);
		base.InvokeRandomized(new Action(this.SendAimDir), UnityEngine.Random.Range(0f, 1f), 0.2f, 0.05f);
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x00054724 File Offset: 0x00052924
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		this.TogglePlayerServerCollider(false);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved4))
		{
			this.StopReload();
		}
		if (base.IsInvoking(new Action(this.SendAimDir)))
		{
			base.CancelInvoke(new Action(this.SendAimDir));
		}
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00054778 File Offset: 0x00052978
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (!this.HasGround(this.rightGroundCheckTransform) || !this.HasGround(this.leftGroundCheckTransform))
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x000547A0 File Offset: 0x000529A0
	private void LoadAmmo(global::BasePlayer player)
	{
		if (player != this.GetMounted())
		{
			return;
		}
		if (this.IsLoaded())
		{
			return;
		}
		global::Item ammoFromPlayerInventory = this.GetAmmoFromPlayerInventory(player);
		if (ammoFromPlayerInventory == null)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		this.magazine.ammoType = ammoFromPlayerInventory.info;
		this.magazine.contents = 1;
		ammoFromPlayerInventory.UseItem(1);
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00054804 File Offset: 0x00052A04
	public void SendAimDir()
	{
		if (this.lastSentAimDir == Vector3.zero || Vector3.Angle(this.lastSentAimDir, this.aimDir) > 0.03f)
		{
			this.SendAimDirImmediate(false);
		}
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00054838 File Offset: 0x00052A38
	public void SendAimDirImmediate(bool force = false)
	{
		this.lastSentAimDir = this.aimDir;
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_ReceiveAimDir"), this.aimDir, force);
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00054860 File Offset: 0x00052A60
	protected virtual void ReloadProgress()
	{
		if (this.reloadingPlayer == null || this.reloadingPlayer != this.GetMounted() || this.reloadingPlayer.IsDead() || this.reloadingPlayer.IsSleeping() || Vector3Ex.Distance2D(this.reloadingPlayer.transform.position, base.transform.position) > 3f)
		{
			this.StopReload();
			return;
		}
		this.reloadProgress += this.progressTickRate / this.reloadTime;
		if (this.reloadProgress >= 1f)
		{
			this.reloadProgress = 1f;
			this.LoadAmmo(this.reloadingPlayer);
			base.Invoke(delegate()
			{
				this.SendAimDirImmediate(true);
			}, 0.5f);
			this.StopReload();
			return;
		}
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00054938 File Offset: 0x00052B38
	public virtual void StopReload()
	{
		base.CancelInvoke(new Action(this.ReloadProgress));
		this.reloadingPlayer = null;
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x00054964 File Offset: 0x00052B64
	public void TogglePlayerServerCollider(bool active)
	{
		this.playerServerCollider.enabled = active;
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00054974 File Offset: 0x00052B74
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void SERVER_SwitchAmmoTo(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		global::BasePlayer mounted = this.GetMounted();
		if (mounted == null || player == null || player != mounted)
		{
			return;
		}
		int num = msg.read.Int32();
		if (num == this.magazine.ammoType.itemid)
		{
			return;
		}
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(num);
		if (itemDefinition == null)
		{
			return;
		}
		global::ItemModProjectile component = itemDefinition.GetComponent<global::ItemModProjectile>();
		if (!component || !component.IsAmmo(this.magazine.definition.ammoTypes))
		{
			return;
		}
		if (this.magazine.contents > 0)
		{
			mounted.GiveItem(global::ItemManager.CreateByItemID(this.magazine.ammoType.itemid, this.magazine.contents, 0UL), global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
			this.magazine.contents = 0;
			base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		}
		this.magazine.ammoType = itemDefinition;
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		mounted.inventory.ServerUpdate(0f);
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x00054A84 File Offset: 0x00052C84
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.FromOwner(true)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void SERVER_FireClientProjectile(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		global::ItemDefinition firedItemDef;
		global::ItemModProjectile itemModProjectile;
		if (this.IsFireRPCInvalid(msg, player, out firedItemDef, out itemModProjectile))
		{
			return;
		}
		using (ProjectileShoot projectileShoot = msg.read.Proto<ProjectileShoot>(null))
		{
			if (projectileShoot.projectiles.Count != 1)
			{
				global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Projectile count mismatch (" + base.ShortPrefabName + ")", true);
				player.stats.combat.LogInvalid(player, null, "count_mismatch");
			}
			else
			{
				player.CleanupExpiredProjectiles();
				Guid projectileGroupId = Guid.NewGuid();
				foreach (ProjectileShoot.Projectile projectile in projectileShoot.projectiles)
				{
					if (player.HasFiredProjectile(projectile.projectileID))
					{
						global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Duplicate ID (" + projectile.projectileID.ToString() + ")", true);
						player.stats.combat.LogInvalid(player, null, "duplicate_id");
					}
					else if (this.ValidateFirePos(player, projectile.startPos))
					{
						player.NoteFiredProjectile(projectile.projectileID, projectile.startPos, projectile.startVel, null, firedItemDef, projectileGroupId, Vector3.zero, null);
						global::Effect effect = new global::Effect();
						effect.Init(global::Effect.Type.Projectile, projectile.startPos, projectile.startVel, msg.connection);
						effect.scale = 1f;
						effect.pooledString = itemModProjectile.GetOverrideProjectile(this).resourcePath;
						effect.number = projectile.seed;
						global::EffectNetwork.Send(effect);
					}
				}
				projectileShoot.Dispose();
				this.SERVER_OnProjectileFired(msg.connection, player);
			}
		}
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x00054C64 File Offset: 0x00052E64
	protected virtual bool IsFireRPCInvalid(global::BaseEntity.RPCMessage msg, global::BasePlayer player, out global::ItemDefinition ammoItem, out global::ItemModProjectile itemModProjectile)
	{
		if (player == null)
		{
			ammoItem = null;
			itemModProjectile = null;
			return true;
		}
		if (!this.VerifyClientRPC(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			ammoItem = null;
			itemModProjectile = null;
			return true;
		}
		if (!this.IsLoaded() || this.magazine.contents != 1)
		{
			ammoItem = null;
			itemModProjectile = null;
			return true;
		}
		if (player != this.GetMounted())
		{
			ammoItem = null;
			itemModProjectile = null;
			return true;
		}
		if (!this.CanFire())
		{
			ammoItem = null;
			itemModProjectile = null;
			return true;
		}
		if (player.InSafeZone())
		{
			ammoItem = null;
			itemModProjectile = null;
			return true;
		}
		ammoItem = this.magazine.ammoType;
		if (ammoItem == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "item_missing");
			itemModProjectile = null;
			return true;
		}
		itemModProjectile = ammoItem.GetComponent<global::ItemModProjectile>();
		if (itemModProjectile == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item mod not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "mod_missing");
			return true;
		}
		return false;
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x00054D94 File Offset: 0x00052F94
	protected void SERVER_OnProjectileFired(Connection connection, global::BasePlayer player)
	{
		this.SendAimDirImmediate(true);
		player.MarkHostileFor(60f);
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, connection);
		this.magazine.contents = 0;
		this.reloadProgress = 0f;
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		if (this.HasOwner())
		{
			this.ballistaOwner.RefreshLastUseTime();
			this.ballistaOwner.OnFired();
		}
		SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnWeaponShot(player, null);
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x00054E10 File Offset: 0x00053010
	protected bool VerifyClientRPC(global::BasePlayer player)
	{
		if (player == null)
		{
			Debug.LogWarning("Received RPC from null player");
			return false;
		}
		global::BasePlayer mounted = this.GetMounted();
		if (mounted == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Owner not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "owner_missing");
			return false;
		}
		if (mounted != player)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player mismatch (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "player_mismatch");
			return false;
		}
		if (player.IsDead())
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player dead (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "player_dead");
			return false;
		}
		if (player.IsWounded())
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player down (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "player_down");
			return false;
		}
		if (player.IsSleeping())
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player sleeping (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "player_sleeping");
			return false;
		}
		if (player.desyncTimeRaw > ConVar.AntiHack.maxdesync)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, string.Concat(new string[]
			{
				"Player stalled (",
				base.ShortPrefabName,
				" with ",
				player.desyncTimeRaw.ToString(),
				"s)"
			}), true);
			player.stats.combat.LogInvalid(player, null, "player_stalled");
			return false;
		}
		if (this.magazine.ammoType == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Item not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "item_missing");
			return false;
		}
		return true;
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x00055028 File Offset: 0x00053228
	protected bool ValidateFirePos(global::BasePlayer player, Vector3 firePos)
	{
		bool flag = true;
		if (firePos.IsNaNOrInfinity())
		{
			string shortPrefabName = base.ShortPrefabName;
			global::AntiHack.Log(player, global::AntiHackType.EyeHack, "Contains NaN (" + shortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, null, "eye_nan");
			flag = false;
		}
		if (ConVar.AntiHack.eye_protection > 0)
		{
			if (ConVar.AntiHack.eye_protection >= 1)
			{
				float num = player.GetParentVelocity().magnitude + player.GetMountVelocity().magnitude + ConVar.AntiHack.eye_forgiveness;
				float num2 = Vector3.Distance(this.muzzle.transform.position, firePos);
				if (num2 > num)
				{
					string shortPrefabName2 = base.ShortPrefabName;
					global::AntiHack.Log(player, global::AntiHackType.EyeHack, string.Concat(new string[]
					{
						"Distance (",
						shortPrefabName2,
						" on attack with ",
						num2.ToString(),
						"m > ",
						num.ToString(),
						"m)"
					}), true);
					player.stats.combat.LogInvalid(player, null, "eye_distance");
					flag = false;
				}
			}
			int num3 = 2162688;
			if (ConVar.AntiHack.eye_terraincheck)
			{
				num3 |= 8388608;
			}
			if (ConVar.AntiHack.eye_vehiclecheck)
			{
				num3 |= 134217728;
			}
			if (ConVar.AntiHack.eye_protection >= 2 && !this.CanSeeFirePoint(player, 0.05f))
			{
				string shortPrefabName3 = base.ShortPrefabName;
				global::AntiHackType type = global::AntiHackType.EyeHack;
				string[] array = new string[8];
				array[0] = "Line of sight (";
				array[1] = shortPrefabName3;
				array[2] = " on attack) ";
				array[3] = player.eyes.center.ToString();
				array[4] = " ";
				array[5] = player.eyes.position.ToString();
				array[6] = " ";
				int num4 = 7;
				Vector3 vector = firePos;
				array[num4] = vector.ToString();
				global::AntiHack.Log(player, type, string.Concat(array), true);
				player.stats.combat.LogInvalid(player, null, "eye_los");
				flag = false;
			}
		}
		if (!flag)
		{
			global::AntiHack.AddViolation(player, global::AntiHackType.EyeHack, ConVar.AntiHack.eye_penalty, null);
		}
		return flag;
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x00055234 File Offset: 0x00053434
	protected override bool BroadcastSignalFromClientFilter(global::BaseEntity.Signal signal)
	{
		return signal == global::BaseEntity.Signal.Attack;
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x0005523C File Offset: 0x0005343C
	protected virtual bool UnableToStartReloadServer(global::BasePlayer player)
	{
		return false;
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x00055240 File Offset: 0x00053440
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.FromOwner(true)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void SERVER_ReloadStart(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		global::BasePlayer mounted = this.GetMounted();
		if (mounted == null || player == null || player != mounted || this.UnableToStartReloadServer(player))
		{
			return;
		}
		if (Interface.CallHook("OnBallistaGunReload", this, player) != null)
		{
			return;
		}
		this.reloadingPlayer = player;
		base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StartReloading"), this.reloadingPlayer.net.ID);
		base.InvokeRepeating(new Action(this.ReloadProgress), 0f, this.progressTickRate);
		if (this.HasOwner())
		{
			this.ballistaOwner.RefreshLastUseTime();
		}
		this.Server_OnReloadStarted();
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x000552FC File Offset: 0x000534FC
	protected virtual void Server_OnReloadStarted()
	{
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x00055300 File Offset: 0x00053500
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.FromOwner(true)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void SERVER_CancelReload(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || player != this.reloadingPlayer)
		{
			return;
		}
		this.StopReload();
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x00055334 File Offset: 0x00053534
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.CanRotate())
		{
			this.RotateBallista(1000f);
		}
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x00055350 File Offset: 0x00053550
	public override void DoRepair(global::BasePlayer player)
	{
		if (base.HasParent() && this.HasOwner())
		{
			this.ballistaOwner.DoRepair(player);
			return;
		}
		base.DoRepair(player);
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x00055378 File Offset: 0x00053578
	public override void Hurt(global::HitInfo info)
	{
		if (base.HasParent() && this.HasOwner())
		{
			this.ballistaOwner.Hurt(info);
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x000553A0 File Offset: 0x000535A0
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (base.HasParent() && this.HasOwner() && !this.ballistaOwner.IsDead())
		{
			this.ballistaOwner.Die(null);
		}
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x000553D4 File Offset: 0x000535D4
	public void AdminReload(int ammo)
	{
		this.reloadProgress = 1f;
		this.StopReload();
		ammo = Mathf.Clamp(ammo, 0, this.ammoPrefabs.Length - 1);
		global::ItemDefinition item = this.ammoPrefabs[ammo].item;
		base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		this.magazine.ammoType = item;
		this.magazine.contents = 1;
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x00055448 File Offset: 0x00053648
	[ServerVar]
	public static void reload(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (basePlayer == null)
		{
			arg.ReplyWith("Null player.");
			return;
		}
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		int @int = arg.GetInt(0, 0);
		global::BallistaGun[] array = global::BaseEntity.Util.FindAll<global::BallistaGun>();
		int num = 0;
		foreach (global::BallistaGun ballistaGun in array)
		{
			if (ballistaGun.isServer && Vector3.Distance(ballistaGun.transform.position, basePlayer.transform.position) <= 10f)
			{
				ballistaGun.AdminReload(@int);
				num++;
			}
		}
		arg.ReplyWith(string.Format("Reloaded {0} ballistas.", num));
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x000554F4 File Offset: 0x000536F4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.isMountedOnVehicle && !this.HasOwner())
		{
			return;
		}
		info.msg.ballistaGun = Facepunch.Pool.Get<ProtoBuf.BallistaGun>();
		info.msg.ballistaGun.magazine = this.magazine.Save();
		info.msg.ballistaGun.reloadProgress = this.reloadProgress;
		info.msg.ballistaGun.aimDir = this.aimDir;
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x00055570 File Offset: 0x00053770
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.ballistaGun != null)
		{
			if (info.msg.ballistaGun.magazine != null)
			{
				this.magazine.Load(info.msg.ballistaGun.magazine);
			}
			if (base.isServer)
			{
				this.reloadProgress = info.msg.ballistaGun.reloadProgress;
				this.aimDir = info.msg.ballistaGun.aimDir;
			}
		}
		base.Load(info);
	}

	// Token: 0x04000377 RID: 887
	[Header("Ballista")]
	[SerializeField]
	private bool isMountedOnVehicle = true;

	// Token: 0x04000378 RID: 888
	[SerializeField]
	private float turnSensivity = 2f;

	// Token: 0x04000379 RID: 889
	[SerializeField]
	private float reloadTime = 3f;

	// Token: 0x0400037A RID: 890
	[SerializeField]
	private bool reloadPreventsAiming;

	// Token: 0x0400037B RID: 891
	[SerializeField]
	private float fovMultiplier = 1f;

	// Token: 0x0400037C RID: 892
	[SerializeField]
	private bool noHeadshots = true;

	// Token: 0x0400037D RID: 893
	[SerializeField]
	private CapsuleCollider playerServerCollider;

	// Token: 0x0400037E RID: 894
	[SerializeField]
	private bool alignRotationToParent;

	// Token: 0x0400037F RID: 895
	[SerializeField]
	private global::BaseProjectile.Magazine magazine;

	// Token: 0x04000380 RID: 896
	[SerializeField]
	[Space]
	protected Transform muzzle;

	// Token: 0x04000381 RID: 897
	[SerializeField]
	private Transform pitchTransform;

	// Token: 0x04000382 RID: 898
	[SerializeField]
	public Transform yawTransform;

	// Token: 0x04000383 RID: 899
	[SerializeField]
	public Transform mountTransform;

	// Token: 0x04000384 RID: 900
	[SerializeField]
	protected Animator animator;

	// Token: 0x04000385 RID: 901
	[SerializeField]
	private GameObject ammoParent;

	// Token: 0x04000386 RID: 902
	[SerializeField]
	private bool useVehicleParentYaw;

	// Token: 0x04000387 RID: 903
	public global::DamageRenderer damageRenderer;

	// Token: 0x04000388 RID: 904
	protected Vector3 aimDir;

	// Token: 0x04000389 RID: 905
	[SerializeField]
	private global::BallistaGun.Ammo[] ammoPrefabs;

	// Token: 0x0400038A RID: 906
	[Header("IK")]
	[SerializeField]
	public Transform leftHandTarget;

	// Token: 0x0400038B RID: 907
	[SerializeField]
	public Transform rightHandTarget;

	// Token: 0x0400038C RID: 908
	[Header("Effects")]
	[SerializeField]
	private global::BallistaGun.FiringEffect[] muzzleFireEffects;

	// Token: 0x0400038D RID: 909
	[SerializeField]
	private global::SoundDefinition reloadedSound;

	// Token: 0x0400038E RID: 910
	[SerializeField]
	private global::SoundDefinition aimMovementSoundDef;

	// Token: 0x0400038F RID: 911
	[SerializeField]
	private global::SoundDefinition aimMovementYawSoundDef;

	// Token: 0x04000390 RID: 912
	[SerializeField]
	private global::SoundDefinition aimMovementPitchSoundDef;

	// Token: 0x04000391 RID: 913
	[SerializeField]
	private AnimationCurve aimMovementGainCurve;

	// Token: 0x04000392 RID: 914
	private global::Sound aimMovementSound;

	// Token: 0x04000393 RID: 915
	private global::SoundModulation.Modulator aimMovementGainMod;

	// Token: 0x04000394 RID: 916
	private global::Sound aimMovementYawSound;

	// Token: 0x04000395 RID: 917
	private global::SoundModulation.Modulator aimMovementYawGainMod;

	// Token: 0x04000396 RID: 918
	private global::Sound aimMovementPitchSound;

	// Token: 0x04000397 RID: 919
	private global::SoundModulation.Modulator aimMovementPitchGainMod;

	// Token: 0x04000398 RID: 920
	[Space]
	[SerializeField]
	private bool runSideChecks;

	// Token: 0x04000399 RID: 921
	[SerializeField]
	private Transform leftGroundCheckTransform;

	// Token: 0x0400039A RID: 922
	[SerializeField]
	private Transform rightGroundCheckTransform;

	// Token: 0x0400039B RID: 923
	[SerializeField]
	private Transform[] leftSideCheckPositions;

	// Token: 0x0400039C RID: 924
	[SerializeField]
	private Transform[] rightSideCheckPositions;

	// Token: 0x0400039D RID: 925
	[SerializeField]
	private Vector3 originalLocalMountPos;

	// Token: 0x0400039E RID: 926
	[SerializeField]
	private bool runBoundsChecks;

	// Token: 0x0400039F RID: 927
	[SerializeField]
	private Bounds[] areaChecks;

	// Token: 0x040003A0 RID: 928
	[NonSerialized]
	public global::Ballista ballistaOwner;

	// Token: 0x040003A1 RID: 929
	[HideInInspector]
	public float reloadProgress;

	// Token: 0x040003A2 RID: 930
	private bool justReloaded;

	// Token: 0x040003A3 RID: 931
	private global::BasePlayer reloadingPlayer;

	// Token: 0x040003A4 RID: 932
	private float steerInput;

	// Token: 0x040003A5 RID: 933
	private float verticalRatio;

	// Token: 0x040003A6 RID: 934
	private bool wasShowingLegs;

	// Token: 0x040003A7 RID: 935
	private TimeSince lastReloadStartTime;

	// Token: 0x040003A8 RID: 936
	private float fixedMountYRotation;

	// Token: 0x040003A9 RID: 937
	[ClientVar(ClientAdmin = true)]
	public static bool debug;

	// Token: 0x040003AA RID: 938
	private static readonly int AnimatorUp = Animator.StringToHash("up");

	// Token: 0x040003AB RID: 939
	protected static readonly int Reload = Animator.StringToHash("Reload");

	// Token: 0x040003AC RID: 940
	public const global::BaseEntity.Flags Flag_Reloading = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040003AD RID: 941
	public const global::BaseEntity.Flags Flag_Loaded = global::BaseEntity.Flags.Reserved5;

	// Token: 0x040003AE RID: 942
	private readonly float progressTickRate = 0.1f;

	// Token: 0x040003AF RID: 943
	private global::RealTimeSinceEx timeSinceLastServerTick;

	// Token: 0x040003B0 RID: 944
	private Vector3 lastSentAimDir = Vector3.zero;

	// Token: 0x0200008D RID: 141
	[Serializable]
	private struct Ammo
	{
		// Token: 0x040003B1 RID: 945
		public global::ItemDefinition item;

		// Token: 0x040003B2 RID: 946
		public GameObject go;
	}

	// Token: 0x0200008E RID: 142
	[Serializable]
	private struct FiringEffect
	{
		// Token: 0x040003B3 RID: 947
		public global::ItemDefinition item;

		// Token: 0x040003B4 RID: 948
		public global::GameObjectRef effectPrefab;
	}

	// Token: 0x0200008F RID: 143
	private enum AimDirection
	{
		// Token: 0x040003B6 RID: 950
		Left,
		// Token: 0x040003B7 RID: 951
		Right,
		// Token: 0x040003B8 RID: 952
		Up,
		// Token: 0x040003B9 RID: 953
		Down
	}
}
