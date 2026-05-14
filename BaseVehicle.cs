using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

// Token: 0x02000143 RID: 323
public class BaseVehicle : global::BaseMountable, global::VehicleSpawner.IVehicleSpawnUser
{
	// Token: 0x06001948 RID: 6472 RVA: 0x00098AB0 File Offset: 0x00096CB0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseVehicle.OnRpcMessage", 0))
		{
			if (rpc == 2115395408U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_WantsPush ");
				}
				using (TimeWarning.New("RPC_WantsPush", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2115395408U, "RPC_WantsPush", this, player, 5f, false))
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
							this.RPC_WantsPush(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_WantsPush", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x00098C64 File Offset: 0x00096E64
	public bool IsStationary()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved7);
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x00098C74 File Offset: 0x00096E74
	public bool IsMoving()
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved7);
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x0600194B RID: 6475 RVA: 0x00098C84 File Offset: 0x00096E84
	public bool IsMovingOrOn
	{
		get
		{
			return this.IsMoving() || base.IsOn();
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x0600194C RID: 6476 RVA: 0x00098C98 File Offset: 0x00096E98
	public override float RealisticMass
	{
		get
		{
			if (this.rigidBody != null)
			{
				return this.rigidBody.mass;
			}
			return base.RealisticMass;
		}
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x00098CBC File Offset: 0x00096EBC
	public virtual bool IsAuthedForBuilding(global::BasePlayer player)
	{
		global::VehiclePrivilege childPrivilege = this.GetChildPrivilege();
		return childPrivilege != null && childPrivilege.IsAuthed(player);
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x00098CE4 File Offset: 0x00096EE4
	public virtual global::VehiclePrivilege GetChildPrivilege()
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::VehiclePrivilege vehiclePrivilege = baseEntity as global::VehiclePrivilege;
			if (!(vehiclePrivilege == null))
			{
				return vehiclePrivilege;
			}
		}
		return null;
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x00098D48 File Offset: 0x00096F48
	public override bool AnyMounted()
	{
		return base.HasFlag(global::BaseEntity.Flags.InUse);
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x00098D58 File Offset: 0x00096F58
	public override bool PlayerIsMounted(global::BasePlayer player)
	{
		return player.IsValid() && player.GetMountedVehicle() == this;
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x00098D70 File Offset: 0x00096F70
	public virtual bool CanPushNow(global::BasePlayer pusher)
	{
		return !base.IsOn();
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x00098D7C File Offset: 0x00096F7C
	public bool HasMountPoints()
	{
		if (this.mountPoints.Count > 0)
		{
			return true;
		}
		using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x00098DE4 File Offset: 0x00096FE4
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return this.IsAlive() && !base.IsDestroyed && player != null;
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x00098E00 File Offset: 0x00097000
	public bool IsFlipping()
	{
		if (this.IsFlipped())
		{
			return false;
		}
		bool flag = false;
		if (this.rigidBody != null)
		{
			Vector3 angularVelocity = this.rigidBody.angularVelocity;
			flag = (angularVelocity.x > 0.5f || angularVelocity.z > 0.5f);
		}
		float num = Vector3.Dot(Vector3.up, base.transform.up);
		return flag | num <= 0.4f;
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x00098E78 File Offset: 0x00097078
	public bool IsFlipped()
	{
		return Vector3.Dot(Vector3.up, base.transform.up) <= 0.175f;
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x00098E9C File Offset: 0x0009709C
	public virtual bool IsVehicleRoot()
	{
		return true;
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x00098EA0 File Offset: 0x000970A0
	public override bool DirectlyMountable()
	{
		return this.IsVehicleRoot();
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x00098EA8 File Offset: 0x000970A8
	public override global::BaseVehicle VehicleParent()
	{
		return null;
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x00098EAC File Offset: 0x000970AC
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (this.IsDead() || base.IsDestroyed)
		{
			return;
		}
		global::BaseVehicle baseVehicle = child as global::BaseVehicle;
		if (baseVehicle != null && !baseVehicle.IsVehicleRoot() && !this.childVehicles.Contains(baseVehicle))
		{
			this.childVehicles.Add(baseVehicle);
		}
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x00098F00 File Offset: 0x00097100
	protected override void OnChildRemoved(global::BaseEntity child)
	{
		base.OnChildRemoved(child);
		global::BaseVehicle baseVehicle = child as global::BaseVehicle;
		if (baseVehicle != null && !baseVehicle.IsVehicleRoot())
		{
			this.childVehicles.Remove(baseVehicle);
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x0600195B RID: 6491 RVA: 0x00098F34 File Offset: 0x00097134
	public global::BaseVehicle.Enumerable allMountPoints
	{
		get
		{
			return new global::BaseVehicle.Enumerable(this);
		}
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x00098F3C File Offset: 0x0009713C
	public global::BaseVehicle.MountPointInfo GetMountPoint(int index)
	{
		if (index < 0)
		{
			return null;
		}
		if (index < this.mountPoints.Count)
		{
			return this.mountPoints[index];
		}
		index -= this.mountPoints.Count;
		int num = 0;
		foreach (global::BaseVehicle baseVehicle in this.childVehicles)
		{
			if (!(baseVehicle == null))
			{
				foreach (global::BaseVehicle.MountPointInfo result in baseVehicle.allMountPoints)
				{
					if (num == index)
					{
						return result;
					}
					num++;
				}
			}
		}
		return null;
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x00099018 File Offset: 0x00097218
	public override float GetSpeed()
	{
		if (this.IsStationary())
		{
			return 0f;
		}
		return base.GetSpeed();
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x00099030 File Offset: 0x00097230
	public override float PenetrationResistance(global::HitInfo info)
	{
		if (info != null && info.ProjectilePrefab != null && info.ProjectilePrefab.penetratesVehicles)
		{
			return 0.5f;
		}
		return base.PenetrationResistance(info);
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x0600195F RID: 6495 RVA: 0x00099060 File Offset: 0x00097260
	public bool IsClient
	{
		get
		{
			return base.isClient;
		}
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06001960 RID: 6496 RVA: 0x00099068 File Offset: 0x00097268
	// (remove) Token: 0x06001961 RID: 6497 RVA: 0x000990A0 File Offset: 0x000972A0
	public event Action<global::HitInfo> BeenAttacked;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06001962 RID: 6498 RVA: 0x000990D8 File Offset: 0x000972D8
	// (remove) Token: 0x06001963 RID: 6499 RVA: 0x00099110 File Offset: 0x00097310
	public event Action OnDismountAll;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06001964 RID: 6500 RVA: 0x00099148 File Offset: 0x00097348
	// (remove) Token: 0x06001965 RID: 6501 RVA: 0x00099180 File Offset: 0x00097380
	public event Action Died;

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06001966 RID: 6502 RVA: 0x000991B8 File Offset: 0x000973B8
	public virtual bool AlwaysAllowBradleyTargeting
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06001967 RID: 6503 RVA: 0x000991BC File Offset: 0x000973BC
	protected bool RecentlyPushed
	{
		get
		{
			return this.timeSinceLastPush < 1f;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06001968 RID: 6504 RVA: 0x000991D0 File Offset: 0x000973D0
	protected TimeSince TimeSinceLastAIUpdate
	{
		get
		{
			return this.timeSinceLastAIUpdate;
		}
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x000991D8 File Offset: 0x000973D8
	public virtual void AddAIDriver(global::IAiInputProvider provider)
	{
		if (this.aiInputProvider != null)
		{
			this.RemoveAIDriver(true);
		}
		this.aiInputProvider = provider;
		if (this.AIDriverUpdateAction == null)
		{
			this.AIDriverUpdateAction = new Action(this.AIDriverUpdateLoop);
		}
		this.aiInputProvider.OnAdd(this);
		this.timeSinceLastAIUpdate = 0f;
		if (!base.IsInvoking(this.AIDriverUpdateAction))
		{
			base.InvokeRandomized(this.AIDriverUpdateAction, 0f, 0f, 0.05f);
		}
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x0009925C File Offset: 0x0009745C
	public virtual void RemoveAIDriver(bool runCallbacks = true)
	{
		if (runCallbacks && this.aiInputProvider != null)
		{
			this.aiInputProvider.OnRemove(this);
			this.aiInputProvider = null;
		}
		if (base.IsInvoking(this.AIDriverUpdateAction))
		{
			base.CancelInvoke(this.AIDriverUpdateAction);
		}
		this.timeSinceLastAIUpdate = 0f;
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x000992B4 File Offset: 0x000974B4
	public override void OnAttacked(global::HitInfo info)
	{
		if (this.IsSafe() && !info.damageTypes.Has(Rust.DamageType.Decay))
		{
			info.damageTypes.ScaleAll(0f);
		}
		Action<global::HitInfo> beenAttacked = this.BeenAttacked;
		if (beenAttacked != null)
		{
			beenAttacked(info);
		}
		base.OnAttacked(info);
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x00099304 File Offset: 0x00097504
	public override void OnDied(global::HitInfo info)
	{
		Action died = this.Died;
		if (died != null)
		{
			died();
		}
		base.OnDied(info);
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x00099320 File Offset: 0x00097520
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.ClearOwnerEntry();
		this.CheckAndSpawnMountPoints();
		base.Invoke(new Action(this.DisableTransferProtectionIfEmpty), 0f);
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x0009934C File Offset: 0x0009754C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (base.isServer && info.forDisk)
		{
			info.msg.baseVehicle = Facepunch.Pool.Get<ProtoBuf.BaseVehicle>();
			info.msg.baseVehicle.mountPoints = Facepunch.Pool.Get<List<ProtoBuf.BaseVehicle.MountPoint>>();
			for (int i = 0; i < this.mountPoints.Count; i++)
			{
				global::BaseVehicle.MountPointInfo mountPointInfo = this.mountPoints[i];
				if (!(mountPointInfo.mountable == null))
				{
					ProtoBuf.BaseVehicle.MountPoint mountPoint = Facepunch.Pool.Get<ProtoBuf.BaseVehicle.MountPoint>();
					mountPoint.index = i;
					mountPoint.mountableId = mountPointInfo.mountable.net.ID;
					info.msg.baseVehicle.mountPoints.Add(mountPoint);
				}
			}
		}
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x00099408 File Offset: 0x00097608
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk && info.msg.baseVehicle != null)
		{
			ProtoBuf.BaseVehicle baseVehicle = this.pendingLoad;
			if (baseVehicle != null)
			{
				baseVehicle.Dispose();
			}
			this.pendingLoad = info.msg.baseVehicle;
			info.msg.baseVehicle = null;
		}
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x00099468 File Offset: 0x00097668
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06001971 RID: 6513 RVA: 0x00099470 File Offset: 0x00097670
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x00099474 File Offset: 0x00097674
	public void AIDriverUpdateLoop()
	{
		if (this.aiInputProvider == null)
		{
			this.RemoveAIDriver(true);
			return;
		}
		this.RunAIDriverTick();
		this.timeSinceLastAIUpdate = 0f;
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x0009949C File Offset: 0x0009769C
	public virtual void RunAIDriverTick()
	{
		if (this.aiInputProvider == null)
		{
			this.RemoveAIDriver(true);
			return;
		}
		this.aiInputProvider.OnTick(this, this.timeSinceLastAIUpdate);
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x000994C8 File Offset: 0x000976C8
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseVehicle.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.clippingChecks == global::BaseVehicle.ClippingCheckMode.Always && this.AnyMounted())
			{
				bool flag = false;
				if (this.clippingAiChecks == global::BaseVehicle.ClippingCheckAiMode.PlayerOnly)
				{
					List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
					this.GetMountedPlayers(list);
					using (List<global::BasePlayer>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (!enumerator.Current.IsNpc)
							{
								flag = true;
								break;
							}
						}
					}
					Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
				}
				else if (this.clippingAiChecks == global::BaseVehicle.ClippingCheckAiMode.All)
				{
					flag = true;
				}
				if (flag && UnityEngine.Physics.OverlapBox(base.transform.TransformPoint(this.bounds.center), this.bounds.extents, base.transform.rotation, this.GetClipCheckMask()).Length != 0)
				{
					this.CheckSeatsForClipping();
				}
			}
			if (this.rigidBody != null)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved7, this.DetermineIfStationary(), false, true);
				bool flag2 = this.rigidBody.IsSleeping();
				if (this.prevSleeping && !flag2)
				{
					this.OnServerWake();
				}
				else if (!this.prevSleeping && flag2)
				{
					this.OnServerSleep();
				}
				this.prevSleeping = flag2;
			}
			if (this.OnlyOwnerAccessible() && this.safeAreaRadius != -1f && Vector3.Distance(base.transform.position, this.safeAreaOrigin) > this.safeAreaRadius)
			{
				this.ClearOwnerEntry();
			}
		}
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x00099678 File Offset: 0x00097878
	protected override int GetClipCheckMask()
	{
		int num = this.IsFlipped() ? 1218511105 : 1210122497;
		if (!ConVar.Physics.treecollision)
		{
			num &= -1073741825;
		}
		if (this.checkVehicleClipping)
		{
			num |= 8192;
		}
		return num;
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x000996BC File Offset: 0x000978BC
	protected virtual bool DetermineIfStationary()
	{
		return this.rigidBody.IsSleeping() && !this.AnyMounted();
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x000996D8 File Offset: 0x000978D8
	public override Vector3 GetLocalVelocityServer()
	{
		if (this.rigidBody == null)
		{
			return Vector3.zero;
		}
		return this.rigidBody.velocity;
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x000996FC File Offset: 0x000978FC
	public override Quaternion GetAngularVelocityServer()
	{
		if (this.rigidBody == null)
		{
			return Quaternion.identity;
		}
		return Quaternion.Euler(this.rigidBody.angularVelocity * 57.29578f);
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x0009972C File Offset: 0x0009792C
	public virtual int StartingFuelUnits()
	{
		global::IFuelSystem fuelSystem = this.GetFuelSystem();
		if (fuelSystem != null)
		{
			return Mathf.FloorToInt((float)fuelSystem.GetFuelCapacity() * 0.2f);
		}
		return 0;
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x00099758 File Offset: 0x00097958
	public virtual bool IsSeatVisible(global::BaseMountable mountable, Vector3 eyePos, int mask = 1218511105)
	{
		if (!this.clippingAndVisChecks)
		{
			return true;
		}
		if (mountable == null)
		{
			return false;
		}
		Vector3 p = mountable.transform.position + base.transform.up * 0.15f;
		return global::GamePhysics.LineOfSight(eyePos, p, mask, null);
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x000997AC File Offset: 0x000979AC
	protected override bool IsSeatClipping(global::BaseMountable mountable, Vector3 startPos, float radius, int mask, Vector3 seatPos, Vector3 direction)
	{
		if (!this.checkVehicleClipping)
		{
			return base.IsSeatClipping(mountable, startPos, radius, mask, seatPos, direction);
		}
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		if (this.clippingChecksLocation == global::BaseMountable.ClippingCheckLocation.HeadOnly)
		{
			global::GamePhysics.OverlapSphere(startPos, radius, list, mask, QueryTriggerInteraction.Ignore);
		}
		else
		{
			Vector3 point = seatPos + direction * (radius + 0.05f);
			global::GamePhysics.OverlapCapsule(startPos, point, radius, list, mask, QueryTriggerInteraction.Ignore);
		}
		foreach (Collider collider in list)
		{
			global::BaseEntity baseEntity = collider.ToBaseEntity(false);
			if (baseEntity != this && !base.EqualNetID(baseEntity) && mountable != this && !mountable.EqualNetID(baseEntity))
			{
				Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
				return true;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return false;
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x0009988C File Offset: 0x00097A8C
	public virtual void CheckSeatsForClipping()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			global::BaseMountable mountable = mountPointInfo.mountable;
			if (!(mountable == null) && mountable.AnyMounted() && (this.clippingAiChecks != global::BaseVehicle.ClippingCheckAiMode.PlayerOnly || !(mountable.GetMounted() is global::HumanNPC)) && this.IsSeatClipping(mountable))
			{
				this.SeatClippedWorld(mountable);
			}
		}
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x00099914 File Offset: 0x00097B14
	public virtual void SeatClippedWorld(global::BaseMountable mountable)
	{
		mountable.DismountPlayer(mountable.GetMounted(), false);
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x00099924 File Offset: 0x00097B24
	public override void MounteeTookDamage(global::BasePlayer mountee, global::HitInfo info)
	{
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x00099928 File Offset: 0x00097B28
	public override void DismountAllPlayers()
	{
		Action onDismountAll = this.OnDismountAll;
		if (onDismountAll != null)
		{
			onDismountAll();
		}
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.allMountPoints)
		{
			if (mountPointInfo.mountable != null)
			{
				mountPointInfo.mountable.DismountAllPlayers();
			}
		}
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x000999A4 File Offset: 0x00097BA4
	public override void ServerInit()
	{
		base.ServerInit();
		this.clearRecentDriverAction = new Action(this.ClearRecentDriver);
		this.prevSleeping = false;
		if (this.rigidBody != null)
		{
			this.savedCollisionDetectionMode = this.rigidBody.collisionDetectionMode;
		}
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000999E4 File Offset: 0x00097BE4
	public virtual void SpawnSubEntities()
	{
		this.CheckAndSpawnMountPoints();
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x000999EC File Offset: 0x00097BEC
	public virtual bool AdminFixUp(int tier)
	{
		if (this.IsDead())
		{
			return false;
		}
		global::IFuelSystem fuelSystem = this.GetFuelSystem();
		if (fuelSystem != null)
		{
			fuelSystem.FillFuel();
		}
		base.SetHealth(this.MaxHealth());
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x00099A28 File Offset: 0x00097C28
	private void OnPhysicsNeighbourChanged()
	{
		if (this.rigidBody != null)
		{
			this.rigidBody.WakeUp();
		}
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x00099A44 File Offset: 0x00097C44
	private void CheckAndSpawnMountPoints()
	{
		ProtoBuf.BaseVehicle baseVehicle = this.pendingLoad;
		if (((baseVehicle != null) ? baseVehicle.mountPoints : null) != null)
		{
			foreach (ProtoBuf.BaseVehicle.MountPoint mountPoint in this.pendingLoad.mountPoints)
			{
				global::EntityRef<global::BaseMountable> entityRef = new global::EntityRef<global::BaseMountable>(mountPoint.mountableId);
				if (!entityRef.IsValid(true))
				{
					Debug.LogError(string.Format("Loaded a mountpoint which doesn't exist: {0}", mountPoint.index), this);
				}
				else if (mountPoint.index < 0 || mountPoint.index >= this.mountPoints.Count)
				{
					Debug.LogError(string.Format("Loaded a mountpoint which has no info: {0}", mountPoint.index), this);
					entityRef.Get(true).Kill(global::BaseNetworkable.DestroyMode.None);
				}
				else
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = this.mountPoints[mountPoint.index];
					if (mountPointInfo.mountable != null)
					{
						Debug.LogError(string.Format("Loading a mountpoint after one was already set: {0}", mountPoint.index), this);
						mountPointInfo.mountable.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					mountPointInfo.mountable = entityRef.Get(true);
					if (!mountPointInfo.mountable.enableSaving)
					{
						mountPointInfo.mountable.EnableSaving(true);
					}
				}
			}
		}
		ProtoBuf.BaseVehicle baseVehicle2 = this.pendingLoad;
		if (baseVehicle2 != null)
		{
			baseVehicle2.Dispose();
		}
		this.pendingLoad = null;
		for (int i = 0; i < this.mountPoints.Count; i++)
		{
			this.SpawnMountPoint(this.mountPoints[i], this.model);
		}
		this.UpdateMountFlags();
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x00099BFC File Offset: 0x00097DFC
	public override void Spawn()
	{
		base.Spawn();
		if (base.isServer && !Rust.Application.isLoadingSave)
		{
			this.SpawnSubEntities();
		}
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x00099C1C File Offset: 0x00097E1C
	public override void Hurt(global::HitInfo info)
	{
		this.DoExplosionForce(info);
		base.Hurt(info);
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x00099C2C File Offset: 0x00097E2C
	public void DoExplosionForce(global::HitInfo info)
	{
		if (this.IsDead() || base.IsTransferProtected() || this.rigidBody == null || this.rigidBody.isKinematic)
		{
			return;
		}
		float num = info.damageTypes.Get(Rust.DamageType.Explosion) + info.damageTypes.Get(Rust.DamageType.AntiVehicle) * 0.5f;
		if (num > 3f)
		{
			float explosionForce = Mathf.Min(num * this.explosionForceMultiplier, this.explosionForceMax);
			this.rigidBody.AddExplosionForce(explosionForce, info.HitPositionWorld, 1f, 2.5f);
		}
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x00099CC0 File Offset: 0x00097EC0
	public int NumMounted()
	{
		if (this.HasMountPoints())
		{
			int num = 0;
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.allMountPoints)
			{
				if (mountPointInfo.mountable != null && mountPointInfo.mountable.GetMounted() != null)
				{
					num++;
				}
			}
			return num;
		}
		if (!this.AnyMounted())
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x00099D4C File Offset: 0x00097F4C
	public virtual int MaxMounted()
	{
		if (!this.HasMountPoints())
		{
			return 1;
		}
		int num = 0;
		using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.mountable != null)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x00099DB8 File Offset: 0x00097FB8
	public bool HasDriverSlow()
	{
		if (this.aiInputProvider != null)
		{
			return true;
		}
		if (this.HasMountPoints())
		{
			if (!this.AnyMounted())
			{
				return false;
			}
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && mountPointInfo.isDriver && mountPointInfo.mountable.AnyMounted())
					{
						return true;
					}
				}
				return false;
			}
		}
		return base.AnyMounted();
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x00099E58 File Offset: 0x00098058
	public bool HasDriver()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved17);
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x00099E68 File Offset: 0x00098068
	public bool IsDriver(global::BasePlayer player)
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && mountPointInfo.isDriver)
					{
						global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
						if (mounted != null && mounted == player)
						{
							return true;
						}
					}
				}
				return false;
			}
		}
		global::BasePlayer mounted2 = this.GetMounted();
		if (mounted2 != null)
		{
			return mounted2 == player;
		}
		return false;
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x00099F1C File Offset: 0x0009811C
	public bool HasPassenger()
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && !mountPointInfo.isDriver && mountPointInfo.mountable.AnyMounted())
					{
						return true;
					}
				}
				return false;
			}
		}
		return base.AnyMounted();
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x00099FA8 File Offset: 0x000981A8
	public bool IsPassenger(global::BasePlayer player)
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && !mountPointInfo.isDriver)
					{
						global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
						if (mounted != null && mounted == player)
						{
							return true;
						}
					}
				}
				return false;
			}
		}
		global::BasePlayer mounted2 = this.GetMounted();
		if (mounted2 != null)
		{
			return mounted2 == player;
		}
		return false;
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x0009A05C File Offset: 0x0009825C
	public global::BasePlayer GetDriver()
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && mountPointInfo.isDriver)
					{
						global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
						if (mounted != null)
						{
							return mounted;
						}
					}
				}
				goto IL_82;
			}
		}
		global::BasePlayer mounted2 = this.GetMounted();
		if (mounted2 != null)
		{
			return mounted2;
		}
		IL_82:
		return null;
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x0009A100 File Offset: 0x00098300
	public global::BasePlayer GetPassenger()
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && !mountPointInfo.isDriver)
					{
						global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
						if (mounted != null)
						{
							return mounted;
						}
					}
				}
				goto IL_82;
			}
		}
		global::BasePlayer mounted2 = this.GetMounted();
		if (mounted2 != null)
		{
			return mounted2;
		}
		IL_82:
		return null;
	}

	// Token: 0x06001991 RID: 6545 RVA: 0x0009A1A4 File Offset: 0x000983A4
	public void GetDrivers(List<global::BasePlayer> drivers)
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null && mountPointInfo.isDriver)
					{
						global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
						if (mounted != null)
						{
							drivers.Add(mounted);
						}
					}
				}
				return;
			}
		}
		global::BasePlayer mounted2 = this.GetMounted();
		if (mounted2 != null)
		{
			drivers.Add(mounted2);
		}
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x0009A24C File Offset: 0x0009844C
	public void GetMountedPlayers(List<global::BasePlayer> players)
	{
		if (this.HasMountPoints())
		{
			using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BaseVehicle.MountPointInfo mountPointInfo = enumerator.Current;
					if (mountPointInfo != null && mountPointInfo.mountable != null)
					{
						global::BasePlayer mounted = mountPointInfo.mountable.GetMounted();
						if (mounted != null)
						{
							players.Add(mounted);
						}
					}
				}
				return;
			}
		}
		global::BasePlayer mounted2 = this.GetMounted();
		if (mounted2 != null)
		{
			players.Add(mounted2);
		}
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x0009A2EC File Offset: 0x000984EC
	public virtual global::BasePlayer GetPlayerDamageInitiator()
	{
		if (this.HasDriver())
		{
			return this.GetDriver();
		}
		if (this.recentDrivers.Count <= 0)
		{
			return null;
		}
		return this.recentDrivers.Peek();
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x0009A318 File Offset: 0x00098518
	public int GetPlayerSeat(global::BasePlayer player)
	{
		if (!this.HasMountPoints() && this.GetMounted() == player)
		{
			return 0;
		}
		int num = 0;
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.allMountPoints)
		{
			if (mountPointInfo.mountable != null && mountPointInfo.mountable.GetMounted() == player)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x0009A3B0 File Offset: 0x000985B0
	public global::BaseVehicle.MountPointInfo GetPlayerSeatInfo(global::BasePlayer player)
	{
		if (!this.HasMountPoints())
		{
			return null;
		}
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.allMountPoints)
		{
			if (mountPointInfo.mountable != null && mountPointInfo.mountable.GetMounted() == player)
			{
				return mountPointInfo;
			}
		}
		return null;
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x0009A434 File Offset: 0x00098634
	public bool IsVehicleMountPoint(global::BaseMountable bm)
	{
		if (!this.HasMountPoints() || bm == null)
		{
			return false;
		}
		using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.mountable == bm)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06001997 RID: 6551 RVA: 0x0009A4AC File Offset: 0x000986AC
	protected virtual bool CanSwapSeats
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x0009A4B0 File Offset: 0x000986B0
	public virtual bool IsPlayerSeatSwapValid(global::BasePlayer player, int fromIndex, int toIndex, bool forcingRestrainedPlayer)
	{
		return !player.IsRestrained || forcingRestrainedPlayer;
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x0009A4C0 File Offset: 0x000986C0
	public void SwapSeats(global::BasePlayer player, int targetSeat = -1, bool forcingRestrainedPlayer = false)
	{
		global::BaseVehicle.<>c__DisplayClass134_0 CS$<>8__locals1;
		CS$<>8__locals1.player = player;
		CS$<>8__locals1.forcingRestrainedPlayer = forcingRestrainedPlayer;
		CS$<>8__locals1.<>4__this = this;
		if (!this.HasMountPoints() || !this.CanSwapSeats)
		{
			return;
		}
		CS$<>8__locals1.currentSeatIndex = this.GetPlayerSeat(CS$<>8__locals1.player);
		if (CS$<>8__locals1.currentSeatIndex == -1)
		{
			return;
		}
		global::BaseMountable mountable = this.GetMountPoint(CS$<>8__locals1.currentSeatIndex).mountable;
		global::BaseMountable baseMountable = null;
		if (targetSeat == -1)
		{
			int num = this.NumSwappableSeats();
			for (int i = 1; i <= num; i++)
			{
				int num2 = (CS$<>8__locals1.currentSeatIndex + i) % num;
				global::BaseVehicle.MountPointInfo mountPoint = this.GetMountPoint(num2);
				if (this.<SwapSeats>g__IsValidSwap|134_0(mountPoint, num2, ref CS$<>8__locals1))
				{
					baseMountable = mountPoint.mountable;
					break;
				}
			}
		}
		else
		{
			targetSeat = Mathf.Clamp(targetSeat, 0, this.NumSwappableSeats());
			global::BaseVehicle.MountPointInfo mountPoint2 = this.GetMountPoint(targetSeat);
			if (this.<SwapSeats>g__IsValidSwap|134_0(mountPoint2, targetSeat, ref CS$<>8__locals1))
			{
				baseMountable = mountPoint2.mountable;
			}
		}
		if (baseMountable != null && baseMountable != mountable)
		{
			mountable.DismountPlayer(CS$<>8__locals1.player, true);
			baseMountable.MountPlayer(CS$<>8__locals1.player);
			CS$<>8__locals1.player.MarkSwapSeat();
		}
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x0009A5D8 File Offset: 0x000987D8
	public virtual int NumSwappableSeats()
	{
		return this.MaxMounted();
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x0009A5E0 File Offset: 0x000987E0
	public bool HasDriverMountPoints()
	{
		using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.isDriver)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x0009A63C File Offset: 0x0009883C
	public bool OnlyOwnerAccessible()
	{
		return base.HasFlag(global::BaseEntity.Flags.Locked);
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x0009A648 File Offset: 0x00098848
	public bool IsDespawnEligable()
	{
		return this.spawnTime == -1f || this.spawnTime + 300f < UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x0009A66C File Offset: 0x0009886C
	public void SetupOwner(global::BasePlayer owner, Vector3 newSafeAreaOrigin, float newSafeAreaRadius)
	{
		if (owner != null)
		{
			this.creatorEntity = owner;
			base.OwnerID = owner.userID;
			bool b = true;
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(base.isServer);
			if (activeGameMode != null && !activeGameMode.safeZone)
			{
				b = false;
			}
			base.SetFlag(global::BaseEntity.Flags.Locked, b, false, true);
			this.safeAreaRadius = newSafeAreaRadius;
			this.safeAreaOrigin = newSafeAreaOrigin;
			this.spawnTime = UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x0009A6E0 File Offset: 0x000988E0
	public void ClearOwnerEntry()
	{
		this.creatorEntity = null;
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		this.safeAreaRadius = -1f;
		this.safeAreaOrigin = Vector3.zero;
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x0009A70C File Offset: 0x0009890C
	private void DisableTransferProtectionIfEmpty()
	{
		if (!this.HasDriver())
		{
			this.DisableTransferProtection();
		}
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x0009A71C File Offset: 0x0009891C
	public virtual global::IFuelSystem GetFuelSystem()
	{
		return null;
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x0009A720 File Offset: 0x00098920
	public bool IsSafe()
	{
		return this.OnlyOwnerAccessible() && Vector3.Distance(this.safeAreaOrigin, base.transform.position) <= this.safeAreaRadius;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x0009A750 File Offset: 0x00098950
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		if (this.IsSafe())
		{
			info.damageTypes.ScaleAll(0f);
		}
		base.ScaleDamageForPlayer(player, info);
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x0009A774 File Offset: 0x00098974
	public global::BaseMountable GetIdealMountPoint(Vector3 eyePos, Vector3 pos, global::BasePlayer playerFor = null)
	{
		if (playerFor == null)
		{
			return null;
		}
		if (!this.HasMountPoints())
		{
			return this;
		}
		global::BasePlayer basePlayer = this.creatorEntity as global::BasePlayer;
		bool flag = basePlayer != null;
		bool flag2 = flag && basePlayer.Team != null;
		bool flag3 = flag && playerFor == basePlayer;
		if (!flag3 && flag && this.OnlyOwnerAccessible() && playerFor != null && (playerFor.Team == null || !playerFor.Team.members.Contains(basePlayer.userID)))
		{
			return null;
		}
		global::BaseMountable result = null;
		float num = float.PositiveInfinity;
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.allMountPoints)
		{
			if (!mountPointInfo.mountable.AnyMounted() && (!mountPointInfo.isDriver || !playerFor.IsRestrained))
			{
				float num2 = Vector3.Distance(mountPointInfo.mountable.mountAnchor.position, pos);
				if (num2 <= num)
				{
					if (this.IsSeatClipping(mountPointInfo.mountable))
					{
						if (UnityEngine.Application.isEditor)
						{
							Debug.Log(string.Format("Skipping seat {0} - it's clipping", mountPointInfo.mountable));
						}
					}
					else if (!this.IsSeatVisible(mountPointInfo.mountable, eyePos, 1218511105))
					{
						if (UnityEngine.Application.isEditor)
						{
							Debug.Log(string.Format("Skipping seat {0} - it's not visible", mountPointInfo.mountable));
						}
					}
					else if (!this.OnlyOwnerAccessible() || !flag3 || flag2 || mountPointInfo.isDriver)
					{
						result = mountPointInfo.mountable;
						num = num2;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x0009A930 File Offset: 0x00098B30
	public virtual bool MountEligable(global::BasePlayer player)
	{
		if (this.OnlyOwnerAccessible() && this.creatorEntity != null && player != this.creatorEntity)
		{
			global::BasePlayer basePlayer = this.creatorEntity as global::BasePlayer;
			if (basePlayer != null && (basePlayer.Team == null || (basePlayer.Team != null && !basePlayer.Team.members.Contains(player.userID))))
			{
				return false;
			}
		}
		global::BaseVehicle baseVehicle = this.VehicleParent();
		return !(baseVehicle != null) || baseVehicle.MountEligable(player);
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x0009A9C0 File Offset: 0x00098BC0
	public int GetIndexFromSeat(global::BaseMountable seat)
	{
		int num = 0;
		using (global::BaseVehicle.Enumerator enumerator = this.allMountPoints.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.mountable == seat)
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x0009AA28 File Offset: 0x00098C28
	public virtual void PlayerMounted(global::BasePlayer player, global::BaseMountable seat)
	{
	}

	// Token: 0x060019A8 RID: 6568 RVA: 0x0009AA2C File Offset: 0x00098C2C
	public virtual void PrePlayerDismount(global::BasePlayer player, global::BaseMountable seat)
	{
	}

	// Token: 0x060019A9 RID: 6569 RVA: 0x0009AA30 File Offset: 0x00098C30
	public virtual void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		this.recentDrivers.Enqueue(player);
		if (!base.IsInvoking(this.clearRecentDriverAction))
		{
			base.Invoke(this.clearRecentDriverAction, 3f);
		}
	}

	// Token: 0x060019AA RID: 6570 RVA: 0x0009AA60 File Offset: 0x00098C60
	public virtual global::GameObjectRef GetCollisionFX()
	{
		return null;
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x0009AA64 File Offset: 0x00098C64
	public void TryShowCollisionFX(Collision collision)
	{
		this.TryShowCollisionFX(collision, this.GetCollisionFX());
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x0009AA74 File Offset: 0x00098C74
	public void TryShowCollisionFX(Vector3 contactPoint)
	{
		this.TryShowCollisionFX(contactPoint, this.GetCollisionFX());
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x0009AA84 File Offset: 0x00098C84
	public void TryShowCollisionFX(Collision collision, global::GameObjectRef effectGO)
	{
		this.TryShowCollisionFX(collision.GetContact(0).point, effectGO);
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x0009AAA8 File Offset: 0x00098CA8
	public void TryShowCollisionFX(Vector3 contactPoint, global::GameObjectRef effectGO)
	{
		if (UnityEngine.Time.time < this.nextCollisionFXTime)
		{
			return;
		}
		this.nextCollisionFXTime = UnityEngine.Time.time + 0.25f;
		if (effectGO != null && effectGO.isValid)
		{
			contactPoint += (base.transform.position - contactPoint) * 0.25f;
			global::Effect.server.Run(effectGO.resourcePath, contactPoint, base.transform.up, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x0009AB20 File Offset: 0x00098D20
	public void SetToKinematic()
	{
		if (this.rigidBody == null || this.rigidBody.isKinematic)
		{
			return;
		}
		this.savedCollisionDetectionMode = this.rigidBody.collisionDetectionMode;
		this.rigidBody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		this.rigidBody.isKinematic = true;
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x0009AB74 File Offset: 0x00098D74
	public void SetToNonKinematic()
	{
		if (this.rigidBody == null || !this.rigidBody.isKinematic)
		{
			return;
		}
		this.rigidBody.isKinematic = false;
		this.rigidBody.collisionDetectionMode = this.savedCollisionDetectionMode;
	}

	// Token: 0x060019B1 RID: 6577 RVA: 0x0009ABB0 File Offset: 0x00098DB0
	public override void UpdateMountFlags()
	{
		int num = this.NumMounted();
		base.SetFlag(global::BaseEntity.Flags.InUse, num > 0, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved11, num == this.MaxMounted(), false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved17, this.HasDriverSlow(), false, true);
		global::BaseVehicle baseVehicle = this.VehicleParent();
		if (baseVehicle != null)
		{
			baseVehicle.UpdateMountFlags();
		}
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x0009AC14 File Offset: 0x00098E14
	public void ClearRecentDriver()
	{
		if (this.recentDrivers.Count > 0)
		{
			this.recentDrivers.Dequeue();
		}
		if (this.recentDrivers.Count > 0)
		{
			base.Invoke(this.clearRecentDriverAction, 3f);
		}
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x0009AC50 File Offset: 0x00098E50
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (this.GetMounted() != null)
		{
			return;
		}
		if (!this.MountEligable(player))
		{
			return;
		}
		global::BaseMountable idealMountPointFor = this.GetIdealMountPointFor(player);
		if (idealMountPointFor == null)
		{
			return;
		}
		if (idealMountPointFor == this)
		{
			base.AttemptMount(player, doMountChecks);
		}
		else
		{
			idealMountPointFor.AttemptMount(player, doMountChecks);
		}
		if (player.GetMountedVehicle() == this)
		{
			this.PlayerMounted(player, idealMountPointFor);
		}
	}

	// Token: 0x060019B4 RID: 6580 RVA: 0x0009ACBC File Offset: 0x00098EBC
	public global::BaseMountable GetIdealMountPointFor(global::BasePlayer player)
	{
		return this.GetIdealMountPoint(player.eyes.position, player.eyes.position + player.eyes.HeadForward() * 1f, player);
	}

	// Token: 0x060019B5 RID: 6581 RVA: 0x0009ACF8 File Offset: 0x00098EF8
	public override bool GetDismountPosition(global::BasePlayer player, out Vector3 res, bool silent = false)
	{
		bool result;
		using (TimeWarning.New("BaseVehicle.GetDismountPosition", 0))
		{
			global::BaseVehicle baseVehicle = this.VehicleParent();
			if (baseVehicle != null)
			{
				result = baseVehicle.GetDismountPosition(player, out res, silent);
			}
			else
			{
				List<Transform> list = Facepunch.Pool.Get<List<Transform>>();
				list.AddRange(this.dismountPositions);
				if (this.dismountStyle == global::BaseVehicle.DismountStyle.Closest)
				{
					Vector3 comparePos = player.TriggerPoint();
					list.Sort((Transform a, Transform b) => Vector3.SqrMagnitude(a.position - comparePos).CompareTo(Vector3.SqrMagnitude(b.position - comparePos)));
				}
				foreach (Transform transform in list)
				{
					if (this.ValidDismountPosition(player, transform.transform.position) && (this.dismountStyle == global::BaseVehicle.DismountStyle.Ordered || this.dismountStyle == global::BaseVehicle.DismountStyle.Closest))
					{
						res = transform.transform.position;
						Facepunch.Pool.FreeUnmanaged<Transform>(ref list);
						return true;
					}
				}
				Debug.LogWarning(string.Concat(new string[]
				{
					"Failed to find dismount position for player :",
					player.displayName,
					" / ",
					player.userID.Get().ToString(),
					" on obj : ",
					base.gameObject.name
				}));
				res = player.transform.position;
				Facepunch.Pool.FreeUnmanaged<Transform>(ref list);
				result = false;
			}
		}
		return result;
	}

	// Token: 0x060019B6 RID: 6582 RVA: 0x0009AE94 File Offset: 0x00099094
	public global::BaseMountable SpawnMountPoint(global::BaseVehicle.MountPointInfo mountToSpawn, global::Model model)
	{
		if (mountToSpawn.mountable != null)
		{
			return mountToSpawn.mountable;
		}
		Vector3 vector = Quaternion.Euler(mountToSpawn.rot) * Vector3.forward;
		Vector3 pos = mountToSpawn.pos;
		Vector3 up = Vector3.up;
		if (mountToSpawn.bone != "")
		{
			pos = model.FindBone(mountToSpawn.bone).transform.position + base.transform.TransformDirection(mountToSpawn.pos);
			vector = base.transform.TransformDirection(vector);
			up = base.transform.up;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(mountToSpawn.prefab.resourcePath, pos, Quaternion.LookRotation(vector, up), true);
		global::BaseMountable baseMountable = baseEntity as global::BaseMountable;
		if (baseMountable != null)
		{
			if (this.enableSaving != baseMountable.enableSaving)
			{
				baseMountable.EnableSaving(this.enableSaving);
			}
			if (mountToSpawn.bone != "")
			{
				baseMountable.SetParent(this, mountToSpawn.bone, true, true);
			}
			else
			{
				baseMountable.SetParent(this, false, false);
			}
			baseMountable.Spawn();
			mountToSpawn.mountable = baseMountable;
		}
		else
		{
			Debug.LogError("MountPointInfo prefab is not a BaseMountable. Cannot spawn mount point.");
			if (baseEntity != null)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		return baseMountable;
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x0009AFDC File Offset: 0x000991DC
	[global::BaseEntity.RPC_Server.MaxDistance(5f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_WantsPush(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player.isMounted)
		{
			return;
		}
		if (this.RecentlyPushed)
		{
			return;
		}
		if (!this.CanPushNow(player))
		{
			return;
		}
		if (this.rigidBody == null)
		{
			return;
		}
		if (this.OnlyOwnerAccessible() && player != this.creatorEntity)
		{
			return;
		}
		if (Interface.CallHook("OnVehiclePush", this, msg.player) != null)
		{
			return;
		}
		player.metabolism.calories.Subtract(3f);
		player.metabolism.SendChangesToClient();
		if (this.rigidBody.IsSleeping())
		{
			this.rigidBody.WakeUp();
		}
		this.DoPushAction(player);
		this.timeSinceLastPush = 0f;
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x0009B098 File Offset: 0x00099298
	public virtual void DoPushAction(global::BasePlayer player)
	{
		if (this.rigidBody == null)
		{
			return;
		}
		if (this.IsFlipped())
		{
			float d = this.rigidBody.mass * 9f;
			Vector3 vector = Vector3.forward * d;
			if (Vector3.Dot(base.transform.InverseTransformVector(base.transform.position - player.transform.position), Vector3.right) > 0f)
			{
				vector *= -1f;
			}
			if (base.transform.up.y < 0f)
			{
				vector *= -1f;
			}
			this.rigidBody.AddRelativeTorque(vector, ForceMode.Impulse);
			return;
		}
		Vector3 normalized = Vector3.ProjectOnPlane(base.transform.position - player.eyes.position, base.transform.up).normalized;
		float pushActionForce = this.GetPushActionForce();
		this.rigidBody.AddForce(normalized * pushActionForce, ForceMode.Impulse);
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x0009B1A0 File Offset: 0x000993A0
	protected virtual float GetPushActionForce()
	{
		return this.rigidBody.mass * 5f;
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x0009B1B4 File Offset: 0x000993B4
	protected virtual void OnServerWake()
	{
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x0009B1B8 File Offset: 0x000993B8
	protected virtual void OnServerSleep()
	{
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x0009B1BC File Offset: 0x000993BC
	public virtual bool ShouldDisableTransferProtectionOnLoad(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x0009B1C0 File Offset: 0x000993C0
	public override void DisableTransferProtection()
	{
		base.DisableTransferProtection();
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.allMountPoints)
		{
			if (!(mountPointInfo.mountable == null) && mountPointInfo.mountable.IsTransferProtected())
			{
				mountPointInfo.mountable.DisableTransferProtection();
			}
		}
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x0009B23C File Offset: 0x0009943C
	public virtual void OnMountedPlayerWeightChanged(global::BasePlayer player)
	{
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x0009B240 File Offset: 0x00099440
	public void DisableMountedSyncForAllSeats()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			global::BaseMountable mountable = mountPointInfo.mountable;
			if (!(mountable == null))
			{
				mountable.DisableMountedPlayerSync();
			}
		}
	}

	// Token: 0x060019C0 RID: 6592 RVA: 0x0009B2A0 File Offset: 0x000994A0
	public void EnableMountedSyncForAllSeats()
	{
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			global::BaseMountable mountable = mountPointInfo.mountable;
			if (!(mountable == null))
			{
				mountable.EnableMountedPlayerSync();
			}
		}
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x0009B300 File Offset: 0x00099500
	public static void GetPassengersForVehicle(global::BaseEntity entity, List<global::BasePlayer> passengers)
	{
		global::BaseBoat baseBoat = entity as global::BaseBoat;
		if (baseBoat != null)
		{
			baseBoat.GetPlayersOnBoat(passengers);
			return;
		}
		global::BaseVehicle baseVehicle = entity as global::BaseVehicle;
		if (baseVehicle != null)
		{
			baseVehicle.GetMountedPlayers(passengers);
		}
		foreach (global::BaseEntity baseEntity in entity.children)
		{
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && basePlayer.IsNonNpcPlayer() && !passengers.Contains(basePlayer))
			{
				passengers.Add(basePlayer);
			}
		}
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x0009B3D0 File Offset: 0x000995D0
	[CompilerGenerated]
	private bool <SwapSeats>g__IsValidSwap|134_0(global::BaseVehicle.MountPointInfo point, int toIndex, ref global::BaseVehicle.<>c__DisplayClass134_0 A_3)
	{
		return ((point != null) ? point.mountable : null) != null && !point.mountable.AnyMounted() && point.mountable.CanSwapToThis(A_3.player) && !(point.isDriver & A_3.forcingRestrainedPlayer) && !this.IsSeatClipping(point.mountable) && this.IsSeatVisible(point.mountable, A_3.player.eyes.position, 1218511105) && this.IsPlayerSeatSwapValid(A_3.player, A_3.currentSeatIndex, toIndex, A_3.forcingRestrainedPlayer);
	}

	// Token: 0x04000A8A RID: 2698
	[Tooltip("Check for vehicles clipping into our mount point as well as static stuff")]
	[Header("Base Vehicle")]
	public bool checkVehicleClipping;

	// Token: 0x04000A8B RID: 2699
	[Tooltip("Exclude any problematic physics layers from colliding with this vehicle. Requires a DoPrepare to update")]
	public LayerMask excludeCollisionLayers;

	// Token: 0x04000A8C RID: 2700
	[Tooltip("Closest: Play will use the closest valid dismount point.\nOrdered: Player will use the first valid dismount point in the dismount array.")]
	public global::BaseVehicle.DismountStyle dismountStyle;

	// Token: 0x04000A8D RID: 2701
	public bool shouldShowHudHealth;

	// Token: 0x04000A8E RID: 2702
	public bool ignoreDamageFromOutside;

	// Token: 0x04000A8F RID: 2703
	public global::BaseVehicle.NpcVisibilityCategory npcVisibilityCategory;

	// Token: 0x04000A90 RID: 2704
	[Header("Base Vehicle - Mount Points")]
	public List<global::BaseVehicle.MountPointInfo> mountPoints;

	// Token: 0x04000A91 RID: 2705
	[Tooltip("Only set this if you want each BaseMountable to handle dismount without caring about the parent vehicle")]
	public bool childMountableHandleDismountPoints;

	// Token: 0x04000A92 RID: 2706
	public global::BaseVehicle.RagdollMode mountedPlayerRagdolls;

	// Token: 0x04000A93 RID: 2707
	public global::BaseVehicle.ClippingCheckMode clippingChecks;

	// Token: 0x04000A94 RID: 2708
	public global::BaseVehicle.ClippingCheckAiMode clippingAiChecks;

	// Token: 0x04000A95 RID: 2709
	[Header("Base Vehicle - Damage")]
	public global::DamageRenderer damageRenderer;

	// Token: 0x04000A96 RID: 2710
	[FormerlySerializedAs("explosionDamageMultiplier")]
	public float explosionForceMultiplier = 100f;

	// Token: 0x04000A97 RID: 2711
	public float explosionForceMax = 10000f;

	// Token: 0x04000A98 RID: 2712
	public const global::BaseEntity.Flags Flag_OnlyOwnerEntry = global::BaseEntity.Flags.Locked;

	// Token: 0x04000A99 RID: 2713
	public const global::BaseEntity.Flags Flag_Headlights = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000A9A RID: 2714
	public const global::BaseEntity.Flags Flag_Stationary = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04000A9B RID: 2715
	public const global::BaseEntity.Flags Flag_SeatsFull = global::BaseEntity.Flags.Reserved11;

	// Token: 0x04000A9C RID: 2716
	public const global::BaseEntity.Flags Flag_HasDriver = global::BaseEntity.Flags.Reserved17;

	// Token: 0x04000A9D RID: 2717
	[Header("Base Vehicle - Priv")]
	public bool HasBuildingPrivilege;

	// Token: 0x04000A9E RID: 2718
	protected const global::BaseEntity.Flags Flag_AnyMounted = global::BaseEntity.Flags.InUse;

	// Token: 0x04000A9F RID: 2719
	private readonly List<global::BaseVehicle> childVehicles = new List<global::BaseVehicle>(0);

	// Token: 0x04000AA0 RID: 2720
	private const float MIN_TIME_BETWEEN_PUSHES = 1f;

	// Token: 0x04000AA1 RID: 2721
	public TimeSince timeSinceLastPush;

	// Token: 0x04000AA5 RID: 2725
	private bool prevSleeping;

	// Token: 0x04000AA6 RID: 2726
	private float nextCollisionFXTime;

	// Token: 0x04000AA7 RID: 2727
	private CollisionDetectionMode savedCollisionDetectionMode;

	// Token: 0x04000AA8 RID: 2728
	protected global::IAiInputProvider aiInputProvider;

	// Token: 0x04000AA9 RID: 2729
	private Action AIDriverUpdateAction;

	// Token: 0x04000AAA RID: 2730
	private TimeSince timeSinceLastAIUpdate;

	// Token: 0x04000AAB RID: 2731
	private ProtoBuf.BaseVehicle pendingLoad;

	// Token: 0x04000AAC RID: 2732
	public Queue<global::BasePlayer> recentDrivers = new Queue<global::BasePlayer>();

	// Token: 0x04000AAD RID: 2733
	public Action clearRecentDriverAction;

	// Token: 0x04000AAE RID: 2734
	public float safeAreaRadius;

	// Token: 0x04000AAF RID: 2735
	public Vector3 safeAreaOrigin;

	// Token: 0x04000AB0 RID: 2736
	public float spawnTime = -1f;

	// Token: 0x02000144 RID: 324
	public enum DismountStyle
	{
		// Token: 0x04000AB2 RID: 2738
		Closest,
		// Token: 0x04000AB3 RID: 2739
		Ordered
	}

	// Token: 0x02000145 RID: 325
	public enum NpcVisibilityCategory
	{
		// Token: 0x04000AB5 RID: 2741
		LikeNormalPlayer,
		// Token: 0x04000AB6 RID: 2742
		QuiteObious,
		// Token: 0x04000AB7 RID: 2743
		VeryObvious
	}

	// Token: 0x02000146 RID: 326
	[Serializable]
	public class MountPointInfo
	{
		// Token: 0x04000AB8 RID: 2744
		public bool isDriver;

		// Token: 0x04000AB9 RID: 2745
		public Vector3 pos;

		// Token: 0x04000ABA RID: 2746
		public Vector3 rot;

		// Token: 0x04000ABB RID: 2747
		public string bone = "";

		// Token: 0x04000ABC RID: 2748
		public global::GameObjectRef prefab;

		// Token: 0x04000ABD RID: 2749
		[HideInInspector]
		[NonSerialized]
		public global::BaseMountable mountable;
	}

	// Token: 0x02000147 RID: 327
	public enum RagdollMode
	{
		// Token: 0x04000ABF RID: 2751
		Collide,
		// Token: 0x04000AC0 RID: 2752
		FallThrough
	}

	// Token: 0x02000148 RID: 328
	public enum ClippingCheckMode
	{
		// Token: 0x04000AC2 RID: 2754
		OnMountOnly,
		// Token: 0x04000AC3 RID: 2755
		Always
	}

	// Token: 0x02000149 RID: 329
	public enum ClippingCheckAiMode
	{
		// Token: 0x04000AC5 RID: 2757
		All,
		// Token: 0x04000AC6 RID: 2758
		PlayerOnly
	}

	// Token: 0x0200014A RID: 330
	public readonly struct Enumerable : IEnumerable<global::BaseVehicle.MountPointInfo>, IEnumerable
	{
		// Token: 0x060019C5 RID: 6597 RVA: 0x0009B480 File Offset: 0x00099680
		public Enumerable(global::BaseVehicle vehicle)
		{
			if (vehicle == null)
			{
				throw new ArgumentNullException("vehicle");
			}
			this._vehicle = vehicle;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x0009B4A0 File Offset: 0x000996A0
		public global::BaseVehicle.Enumerator GetEnumerator()
		{
			return new global::BaseVehicle.Enumerator(this._vehicle);
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x0009B4B0 File Offset: 0x000996B0
		IEnumerator<global::BaseVehicle.MountPointInfo> IEnumerable<global::BaseVehicle.MountPointInfo>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x0009B4C0 File Offset: 0x000996C0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000AC7 RID: 2759
		private readonly global::BaseVehicle _vehicle;
	}

	// Token: 0x0200014B RID: 331
	public struct Enumerator : IEnumerator<global::BaseVehicle.MountPointInfo>, IEnumerator, IDisposable
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x0009B4D0 File Offset: 0x000996D0
		// (set) Token: 0x060019CA RID: 6602 RVA: 0x0009B4D8 File Offset: 0x000996D8
		public global::BaseVehicle.MountPointInfo Current { readonly get; private set; }

		// Token: 0x060019CB RID: 6603 RVA: 0x0009B4E4 File Offset: 0x000996E4
		public Enumerator(global::BaseVehicle vehicle)
		{
			if (vehicle == null)
			{
				throw new ArgumentNullException("vehicle");
			}
			this._vehicle = vehicle;
			this._state = global::BaseVehicle.Enumerator.State.Direct;
			this._index = -1;
			this._childIndex = -1;
			this._enumerator = null;
			this.Current = null;
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0009B524 File Offset: 0x00099724
		public bool MoveNext()
		{
			this.Current = null;
			switch (this._state)
			{
			case global::BaseVehicle.Enumerator.State.Direct:
				this._index++;
				if (this._index < this._vehicle.mountPoints.Count)
				{
					this.Current = this._vehicle.mountPoints[this._index];
					return true;
				}
				this._state = global::BaseVehicle.Enumerator.State.EnterChild;
				break;
			case global::BaseVehicle.Enumerator.State.EnterChild:
				break;
			case global::BaseVehicle.Enumerator.State.EnumerateChild:
				goto IL_11B;
			case global::BaseVehicle.Enumerator.State.Finished:
				return false;
			default:
				throw new NotSupportedException();
			}
			do
			{
				IL_76:
				this._childIndex++;
			}
			while (this._childIndex < this._vehicle.childVehicles.Count && this._vehicle.childVehicles[this._childIndex] == null);
			if (this._childIndex >= this._vehicle.childVehicles.Count)
			{
				this._state = global::BaseVehicle.Enumerator.State.Finished;
				return false;
			}
			this._enumerator = Facepunch.Pool.Get<global::BaseVehicle.Enumerator.Box>();
			this._enumerator.Value = this._vehicle.childVehicles[this._childIndex].allMountPoints.GetEnumerator();
			this._state = global::BaseVehicle.Enumerator.State.EnumerateChild;
			IL_11B:
			if (this._enumerator.Value.MoveNext())
			{
				this.Current = this._enumerator.Value.Current;
				return true;
			}
			this._enumerator.Value.Dispose();
			Facepunch.Pool.Free<global::BaseVehicle.Enumerator.Box>(ref this._enumerator);
			this._state = global::BaseVehicle.Enumerator.State.EnterChild;
			goto IL_76;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x0009B6A4 File Offset: 0x000998A4
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x0009B6AC File Offset: 0x000998AC
		public void Dispose()
		{
			if (this._enumerator != null)
			{
				this._enumerator.Value.Dispose();
				Facepunch.Pool.Free<global::BaseVehicle.Enumerator.Box>(ref this._enumerator);
			}
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x0009B6D4 File Offset: 0x000998D4
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000AC8 RID: 2760
		private readonly global::BaseVehicle _vehicle;

		// Token: 0x04000AC9 RID: 2761
		private global::BaseVehicle.Enumerator.State _state;

		// Token: 0x04000ACA RID: 2762
		private int _index;

		// Token: 0x04000ACB RID: 2763
		private int _childIndex;

		// Token: 0x04000ACC RID: 2764
		private global::BaseVehicle.Enumerator.Box _enumerator;

		// Token: 0x0200014C RID: 332
		private enum State
		{
			// Token: 0x04000ACF RID: 2767
			Direct,
			// Token: 0x04000AD0 RID: 2768
			EnterChild,
			// Token: 0x04000AD1 RID: 2769
			EnumerateChild,
			// Token: 0x04000AD2 RID: 2770
			Finished
		}

		// Token: 0x0200014D RID: 333
		private class Box : Facepunch.Pool.IPooled
		{
			// Token: 0x060019D0 RID: 6608 RVA: 0x0009B6DC File Offset: 0x000998DC
			public void EnterPool()
			{
				this.Value = default(global::BaseVehicle.Enumerator);
			}

			// Token: 0x060019D1 RID: 6609 RVA: 0x0009B6EC File Offset: 0x000998EC
			public void LeavePool()
			{
				this.Value = default(global::BaseVehicle.Enumerator);
			}

			// Token: 0x04000AD3 RID: 2771
			public global::BaseVehicle.Enumerator Value;
		}
	}
}
