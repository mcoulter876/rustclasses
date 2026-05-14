using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020007DA RID: 2010
public class PlayerBoat : global::BaseBoat, global::ILargeVehicleForProjectiles, global::IPlannerReparentChildrenToMe, global::Anchor.IAnchorable, global::TriggerHurtNotChild.IHurtTriggerUser, global::IReceiveDeepSeaNotifications
{
	// Token: 0x06004714 RID: 18196 RVA: 0x001A3738 File Offset: 0x001A1938
	public override global::VehiclePrivilege GetChildPrivilege()
	{
		foreach (global::SteeringWheel steeringWheel in this.SteeringWheels.Cached)
		{
			if (!(steeringWheel == null))
			{
				return steeringWheel.Privilege;
			}
		}
		return null;
	}

	// Token: 0x06004715 RID: 18197 RVA: 0x001A37A0 File Offset: 0x001A19A0
	public override bool IsAuthedForBuilding(global::BasePlayer player)
	{
		return this.IsPlayerAuthed(player, true);
	}

	// Token: 0x06004716 RID: 18198 RVA: 0x001A37AC File Offset: 0x001A19AC
	public static bool IsPlayerAuthedOnChildEntity(global::BaseEntity entity, global::BasePlayer player, bool authedIfNoPrivOrLock)
	{
		if (entity == null)
		{
			return false;
		}
		if (player == null)
		{
			return false;
		}
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(entity, false);
		return parentPlayerBoat != null && parentPlayerBoat.IsPlayerAuthed(player, authedIfNoPrivOrLock);
	}

	// Token: 0x06004717 RID: 18199 RVA: 0x001A37EC File Offset: 0x001A19EC
	public bool IsPlayerAuthed(global::BasePlayer player, bool authedIfNoPriveOrLock)
	{
		if (player == null)
		{
			return false;
		}
		global::PlayerBoatPrivilege playerBoatPrivilege = null;
		bool flag = false;
		global::SteeringWheel steeringWheel = this.GetSteeringWheel();
		if (steeringWheel != null)
		{
			playerBoatPrivilege = steeringWheel.Privilege;
			flag = steeringWheel.BoatLock.HasALock;
		}
		if (playerBoatPrivilege == null || !flag)
		{
			return authedIfNoPriveOrLock;
		}
		return playerBoatPrivilege.IsAuthed(player);
	}

	// Token: 0x17000550 RID: 1360
	// (get) Token: 0x06004718 RID: 18200 RVA: 0x001A3840 File Offset: 0x001A1A40
	// (set) Token: 0x06004719 RID: 18201 RVA: 0x001A3848 File Offset: 0x001A1A48
	public bool Anchored { get; private set; }

	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x0600471A RID: 18202 RVA: 0x001A3854 File Offset: 0x001A1A54
	public bool IsDying
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Broken);
		}
	}

	// Token: 0x0600471B RID: 18203 RVA: 0x001A3864 File Offset: 0x001A1A64
	public global::SteeringWheel GetSteeringWheel()
	{
		foreach (global::SteeringWheel steeringWheel in this.SteeringWheels.Cached)
		{
			if (!(steeringWheel == null))
			{
				return steeringWheel;
			}
		}
		return null;
	}

	// Token: 0x0600471C RID: 18204 RVA: 0x001A38C8 File Offset: 0x001A1AC8
	public override float AntiHackVelocity()
	{
		if (base.isServer)
		{
			return this.adjustedVelocityMax.Get(false);
		}
		return global::PlayerBoat.VelocityMax;
	}

	// Token: 0x0600471D RID: 18205 RVA: 0x001A38E4 File Offset: 0x001A1AE4
	public static bool IsChildOfInteractablePlayerBoat(global::BaseEntity entity)
	{
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(entity, false);
		return !(parentPlayerBoat == null) && !parentPlayerBoat.IsDying;
	}

	// Token: 0x0600471E RID: 18206 RVA: 0x001A3910 File Offset: 0x001A1B10
	public static bool IsChildOfFinishedPlayerBoat(global::BaseEntity entity)
	{
		return !(global::PlayerBoat.GetParentPlayerBoat(entity, false) == null);
	}

	// Token: 0x0600471F RID: 18207 RVA: 0x001A3924 File Offset: 0x001A1B24
	public static bool HasPermissionToPickup(global::BasePlayer player, global::BaseEntity entity, out bool parentIsBoat)
	{
		parentIsBoat = false;
		if (player == null)
		{
			return false;
		}
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(entity, false);
		if (parentPlayerBoat == null)
		{
			return false;
		}
		parentIsBoat = true;
		return parentPlayerBoat.IsAuthedForBuilding(player);
	}

	// Token: 0x06004720 RID: 18208 RVA: 0x001A395C File Offset: 0x001A1B5C
	public static global::PlayerBoat GetParentPlayerBoat(global::BaseEntity entity, bool includeEntityItself = false)
	{
		if (entity == null)
		{
			return null;
		}
		if (includeEntityItself && entity is global::PlayerBoat)
		{
			return entity as global::PlayerBoat;
		}
		global::BaseEntity parentEntity = entity.GetParentEntity();
		while (parentEntity != null)
		{
			global::PlayerBoat playerBoat = parentEntity as global::PlayerBoat;
			if (playerBoat != null)
			{
				return playerBoat;
			}
			entity = parentEntity;
			parentEntity = entity.GetParentEntity();
		}
		return null;
	}

	// Token: 0x06004721 RID: 18209 RVA: 0x001A39B0 File Offset: 0x001A1BB0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.lastEditLocalPos = info.msg.playerBoat.lastEditLocalPos;
		this.lastEditLocalRot = info.msg.playerBoat.lastEditLocalRot;
		if (base.isServer)
		{
			this.rigidBody.isKinematic = true;
		}
	}

	// Token: 0x06004722 RID: 18210 RVA: 0x001A3A04 File Offset: 0x001A1C04
	public void SetDimensions(Vector3 size)
	{
		this.bounds = new Bounds(new Vector3(0f, size.y / 8f, 0f), size);
	}

	// Token: 0x06004723 RID: 18211 RVA: 0x001A3A30 File Offset: 0x001A1C30
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06004724 RID: 18212 RVA: 0x001A3A34 File Offset: 0x001A1C34
	public override bool ForceDeployableSetParent()
	{
		return true;
	}

	// Token: 0x06004725 RID: 18213 RVA: 0x001A3A38 File Offset: 0x001A1C38
	public void OnSubChildAdded(global::BaseEntity subChild)
	{
		this.ListenServerColliderFix();
	}

	// Token: 0x06004726 RID: 18214 RVA: 0x001A3A40 File Offset: 0x001A1C40
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		this.CacheChild(child);
		if (base.isServer && this.ShouldDestroyOnDeath(child))
		{
			this.entitiesToDestroyOnDeath.Add(child);
		}
		if (!(child is global::BasePlayer))
		{
			this.ListenServerColliderFix();
		}
	}

	// Token: 0x06004727 RID: 18215 RVA: 0x001A3A7C File Offset: 0x001A1C7C
	protected override void OnChildRemoved(global::BaseEntity child)
	{
		base.OnChildRemoved(child);
		if (base.isServer && this.KilledForEditMode)
		{
			return;
		}
		this.UnCacheChild(child);
		if (base.isServer && this.ShouldDestroyOnDeath(child))
		{
			this.entitiesToDestroyOnDeath.Remove(child);
		}
	}

	// Token: 0x06004728 RID: 18216 RVA: 0x001A3ABC File Offset: 0x001A1CBC
	private bool ShouldDestroyOnDeath(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (entity is global::BoatBuildingBlock)
		{
			return false;
		}
		if (entity is global::Door)
		{
			return true;
		}
		if (entity is global::SimpleBuildingBlock)
		{
			return true;
		}
		if (this.ChildrenToDestroyOnDeath != null)
		{
			foreach (global::BaseEntity baseEntity in this.ChildrenToDestroyOnDeath)
			{
				if (!(baseEntity == null) && baseEntity.prefabID == entity.prefabID)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06004729 RID: 18217 RVA: 0x001A3B58 File Offset: 0x001A1D58
	private void ListenServerColliderFix()
	{
	}

	// Token: 0x0600472A RID: 18218 RVA: 0x001A3B5C File Offset: 0x001A1D5C
	private void CacheChild(global::BaseEntity child)
	{
		global::PlayerBoat.<CacheChild>g__AddIf|51_0<global::Sail>(child as global::Sail, this.Sails.Cached);
		global::PlayerBoat.<CacheChild>g__AddIf|51_0<global::SmallEngine>(child as global::SmallEngine, this.Engines.Cached);
		global::PlayerBoat.<CacheChild>g__AddIf|51_0<global::BoatBuildingBlock>(child as global::BoatBuildingBlock, this.BoatBuildingBlocks.Cached);
		global::PlayerBoat.<CacheChild>g__AddIf|51_0<global::Anchor>(child as global::Anchor, this.Anchors.Cached);
		global::PlayerBoat.<CacheChild>g__AddIf|51_0<global::SteeringWheel>(child as global::SteeringWheel, this.SteeringWheels.Cached);
		if (!(child is global::BoatBuildingBlock) && !(child is global::BasePlayer) && !(child is global::DroppedItem))
		{
			global::PlayerBoat.<CacheChild>g__AddIf|51_0<global::BaseEntity>(child, this.Deployables.Cached);
		}
	}

	// Token: 0x0600472B RID: 18219 RVA: 0x001A3C08 File Offset: 0x001A1E08
	private void UnCacheChild(global::BaseEntity child)
	{
		global::PlayerBoat.<UnCacheChild>g__RemoveIf|52_0<global::Sail>(child as global::Sail, this.Sails.Cached);
		global::PlayerBoat.<UnCacheChild>g__RemoveIf|52_0<global::SmallEngine>(child as global::SmallEngine, this.Engines.Cached);
		global::PlayerBoat.<UnCacheChild>g__RemoveIf|52_0<global::BoatBuildingBlock>(child as global::BoatBuildingBlock, this.BoatBuildingBlocks.Cached);
		global::PlayerBoat.<UnCacheChild>g__RemoveIf|52_0<global::Anchor>(child as global::Anchor, this.Anchors.Cached);
		global::PlayerBoat.<UnCacheChild>g__RemoveIf|52_0<global::SteeringWheel>(child as global::SteeringWheel, this.SteeringWheels.Cached);
		if (!(child is global::BoatBuildingBlock) && !(child is global::BasePlayer) && !(child is global::DroppedItem))
		{
			global::PlayerBoat.<UnCacheChild>g__RemoveIf|52_0<global::BaseEntity>(child, this.Deployables.Cached);
		}
	}

	// Token: 0x0600472C RID: 18220 RVA: 0x001A3CAC File Offset: 0x001A1EAC
	protected override bool IgnoreChildEntitiesForDismountClipChecks()
	{
		return true;
	}

	// Token: 0x0600472D RID: 18221 RVA: 0x001A3CB0 File Offset: 0x001A1EB0
	public bool CanStartEditing(global::BasePlayer player, bool sendErrorToasts)
	{
		object obj = Interface.CallHook("CanEditPlayerBoat", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (base.isServer && this.rigidBody.velocity.magnitude >= this.MaxEditVelocity)
		{
			if (sendErrorToasts)
			{
				player.ShowToast(global::GameTip.Styles.Error, global::PlayerBoat.tooFastToEditErrorPhrase, false, Array.Empty<string>());
			}
			return false;
		}
		if (this.IsOnDamagedCoolDown())
		{
			if (base.isServer && sendErrorToasts)
			{
				player.ShowToast(global::GameTip.Styles.Error, global::PlayerBoat.recentlyDamagedCantEditPhrase, false, Array.Empty<string>());
			}
			return false;
		}
		return this.IsPlayerAuthed(player, true);
	}

	// Token: 0x0600472E RID: 18222 RVA: 0x001A3D48 File Offset: 0x001A1F48
	public bool IsOnDamagedCoolDown()
	{
		return base.isServer && base.SecondsSinceAttacked <= this.GetDamageRepairCooldown() && Time.time - this.boatSpawnTime > this.GetDamageRepairCooldown();
	}

	// Token: 0x0600472F RID: 18223 RVA: 0x001A3D78 File Offset: 0x001A1F78
	public override Vector3 GetDismountCheckStart(global::BasePlayer player)
	{
		List<global::BoatBuildingBlock> cached = this.BoatBuildingBlocks.Cached;
		if (cached == null || cached.Count == 0)
		{
			return base.GetDismountCheckStart(player);
		}
		global::TriggerLadder triggerLadder = player.FindTrigger<global::TriggerLadder>();
		if (triggerLadder)
		{
			return triggerLadder.gameObject.ToBaseEntity(false).CenterPoint();
		}
		Vector3 a = player.TriggerPoint();
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < cached.Count; i++)
		{
			global::BoatBuildingBlock boatBuildingBlock = cached[i];
			if (!(boatBuildingBlock == null))
			{
				Transform[] dismountPoints = boatBuildingBlock.DismountPoints;
				if (dismountPoints == null || dismountPoints.Length != 0)
				{
					float num3 = Vector3.SqrMagnitude(a - boatBuildingBlock.GetDismountCheckStart());
					if (num3 < num2)
					{
						num = i;
						num2 = num3;
					}
				}
			}
		}
		Debug.Assert(num != -1);
		return cached[num].GetDismountCheckStart();
	}

	// Token: 0x06004730 RID: 18224 RVA: 0x001A3E4C File Offset: 0x001A204C
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return !base.IsOn() && !this.Anchored && !pusher.OnLadder() && !(pusher.GetParentEntity() == this) && (base.IsFlipped() || !pusher.IsStandingOnEntity(this, 1218652417)) && !pusher.IsBuildingBlockedByVehicle() && !this.IsDying && !pusher.isMounted && base.healthFraction > 0f;
	}

	// Token: 0x06004731 RID: 18225 RVA: 0x001A3ECC File Offset: 0x001A20CC
	public bool IsOnDeployAndEditCoolDown()
	{
		return base.IsBusy() || global::BoatBuildingStation.IsOnGlobalEditFinishCoolDown();
	}

	// Token: 0x06004732 RID: 18226 RVA: 0x001A3EE0 File Offset: 0x001A20E0
	public bool CanDeployAndEdit(global::BasePlayer player, out Vector3 outPosition, out Quaternion outRotation, bool checkForCoolDown, bool checkForItem, bool sendErrorToasts)
	{
		outPosition = Vector3.zero;
		outRotation = Quaternion.identity;
		if (!global::PlayerBoat.EditEnabled)
		{
			return false;
		}
		if (checkForCoolDown && this.IsOnDeployAndEditCoolDown())
		{
			if (sendErrorToasts && player != null)
			{
				player.ShowToast(global::GameTip.Styles.Error, global::PlayerBoat.onDeployEditCoolDownPhrase, false, Array.Empty<string>());
			}
			return false;
		}
		if (player == null)
		{
			return false;
		}
		if (player.GetParentEntity() != this)
		{
			return false;
		}
		if (!player.CanInteract())
		{
			return false;
		}
		if (global::DeepSeaManager.IsInsideDeepSea(base.transform.position))
		{
			return false;
		}
		if (checkForItem && !this.PlayerHasBBSItem(player))
		{
			return false;
		}
		if (!this.CanStartEditing(player, sendErrorToasts))
		{
			return false;
		}
		this.GetDeployAndEditPositionRotation(out outPosition, out outRotation);
		return global::ContainerCorpse.IsValidPointForEntity(this.BoatBuildingStationPrefab.resourceID, outPosition, outRotation, this, -1, true);
	}

	// Token: 0x06004733 RID: 18227 RVA: 0x001A3FBC File Offset: 0x001A21BC
	public bool PlayerHasBBSItem(global::BasePlayer player)
	{
		return !(player == null) && player.inventory.GetAmount(this.BoatBuildingStationItem) > 0;
	}

	// Token: 0x06004734 RID: 18228 RVA: 0x001A3FE0 File Offset: 0x001A21E0
	public void GetDeployAndEditPositionRotation(out Vector3 outPosition, out Quaternion outRotation)
	{
		Vector3 a = base.transform.position.WithY(0f);
		Quaternion quaternion = Quaternion.Euler(base.transform.eulerAngles.WithXZ(0f, 0f));
		outPosition = a + quaternion * this.lastEditLocalPos;
		outRotation = quaternion * Quaternion.Euler(this.lastEditLocalRot);
	}

	// Token: 0x06004735 RID: 18229 RVA: 0x001A4054 File Offset: 0x001A2254
	protected void OnCollisionEnter(Collision collision)
	{
		if (base.isClient)
		{
			return;
		}
		this.ProcessCollision(collision);
	}

	// Token: 0x06004736 RID: 18230 RVA: 0x001A4068 File Offset: 0x001A2268
	private void ProcessCollision(Collision collision)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		global::BaseEntity baseEntity = collision.gameObject.ToBaseEntity(false);
		if (Interface.CallHook("OnPlayerBoatCollide", this, baseEntity, collision) != null)
		{
			return;
		}
		if (baseEntity != null && !baseEntity.isClient)
		{
			global::IDestroyableOnPlayerBoatCollision destroyableOnPlayerBoatCollision = baseEntity as global::IDestroyableOnPlayerBoatCollision;
			if (destroyableOnPlayerBoatCollision != null && destroyableOnPlayerBoatCollision.ShouldBeDestroyedBy(this))
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
		}
	}

	// Token: 0x06004737 RID: 18231 RVA: 0x001A40E8 File Offset: 0x001A22E8
	public override List<global::ItemAmount> BuildCost()
	{
		return this.DynamicBuildCost;
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x06004738 RID: 18232 RVA: 0x001A40F0 File Offset: 0x001A22F0
	// (set) Token: 0x06004739 RID: 18233 RVA: 0x001A40F8 File Offset: 0x001A22F8
	[ServerVar]
	public static bool DebugVis { get; set; }

	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x0600473A RID: 18234 RVA: 0x001A4100 File Offset: 0x001A2300
	protected override bool AllowKinematicDrift
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600473B RID: 18235 RVA: 0x001A4104 File Offset: 0x001A2304
	public void Init(List<global::BoatBuildingBlock> blocks, List<global::BaseEntity> ents, Vector3 halfExtents, bool loading)
	{
		this.rigidBody.isKinematic = true;
		this.entitiesToDestroyOnDeath.Clear();
		bool autoSyncTransforms = Physics.autoSyncTransforms;
		try
		{
			Physics.autoSyncTransforms = false;
			if (!loading)
			{
				this.ParentChildBlocks(blocks);
				this.ParentChildEntities(ents);
			}
			this.ParentBlockTriggers(blocks);
		}
		finally
		{
			if (autoSyncTransforms)
			{
				Physics.SyncTransforms();
			}
			Physics.autoSyncTransforms = autoSyncTransforms;
		}
		this.rigidBody.isKinematic = false;
		Vector3 dimensions = halfExtents * 2f;
		dimensions.y += 6f;
		this.SetDimensions(dimensions);
		this.CalculateHealth(loading);
		this.CalculateRepairCost();
		this.CalculateMass();
		this.CalculateBuoyancy();
		this.SwitchToVehicle(loading);
		this.SetShouldTriggersParentSwimmers(true);
		this.SetTriggersMovementMask(global::BaseEntity.Axis.XZ);
		if (loading)
		{
			this.OnEntitiesAddedToBoat();
			this.rigidBody.isKinematic = false;
		}
		this.OnAnchoredChanged();
		this.boatSpawnTime = Time.time;
	}

	// Token: 0x0600473C RID: 18236 RVA: 0x001A41F4 File Offset: 0x001A23F4
	public override void ServerInit()
	{
		base.ServerInit();
		this.desiredDrag = new global::TimeCachedValue<float>
		{
			refreshCooldown = 1f,
			refreshRandomRange = 0.5f,
			updateValue = new Func<float>(this.CalculateDesiredDrag)
		};
		this.adjustedVelocityMax = new global::TimeCachedValue<float>
		{
			refreshCooldown = 1.2f,
			refreshRandomRange = 0.2f,
			updateValue = new Func<float>(this.CalculateAdjustedMaxVelocity)
		};
		base.InvokeRandomized(new Action(this.CheckForPlayersAboard), 0f, global::PlayerBoat.AboardPlayerCheckInterval, global::PlayerBoat.AboardPlayerCheckInterval * 0.1f);
		this.dragByAngle.boat = this;
		base.Invoke(new Action(this.BakeDragAngles), 0.1f);
		this.ResetTimeSinceUsed();
		base.InvokeRandomized(new Action(this.BoatDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
		base.Invoke(new Action(this.StartDeployAndEditCoolDown), 0f);
	}

	// Token: 0x0600473D RID: 18237 RVA: 0x001A4300 File Offset: 0x001A2500
	private void StartDeployAndEditCoolDown()
	{
		global::BoatBuildingStation.StartGlobalEditFinishCoolDown();
		if (base.IsInvoking(new Action(this.ClearDeployAndEditCoolDown)))
		{
			base.CancelInvoke(new Action(this.ClearDeployAndEditCoolDown));
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SendNetworkUpdateImmediate();
		base.Invoke(new Action(this.ClearDeployAndEditCoolDown), global::BoatBuildingStation.EditFinishUseInterval);
	}

	// Token: 0x0600473E RID: 18238 RVA: 0x001A4364 File Offset: 0x001A2564
	private void ClearDeployAndEditCoolDown()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x0600473F RID: 18239 RVA: 0x001A437C File Offset: 0x001A257C
	private void BakeDragAngles()
	{
		this.dragByAngle.Init(45);
	}

	// Token: 0x06004740 RID: 18240 RVA: 0x001A438C File Offset: 0x001A258C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.playerBoat = Pool.Get<ProtoBuf.PlayerBoat>();
		info.msg.playerBoat.size = this.bounds.size;
		info.msg.playerBoat.lastEditLocalPos = this.lastEditLocalPos;
		info.msg.playerBoat.lastEditLocalRot = this.lastEditLocalRot;
	}

	// Token: 0x06004741 RID: 18241 RVA: 0x001A43F8 File Offset: 0x001A25F8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (!base.isServer)
		{
			return;
		}
		if (base.health <= 0f || base.HasFlag(global::BaseEntity.Flags.Broken))
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		Vector3 vector;
		Vector3 halfExtents;
		Quaternion quaternion;
		global::BoatBuildingStation.GetBoatBlocksOBBExtents(this.BoatBuildingBlocks.Cached, base.transform.forward, out vector, out halfExtents, out quaternion);
		if (!this.IsDying)
		{
			base.transform.position = base.transform.position.WithY(0f);
			base.transform.localEulerAngles = new Vector3(0f, base.transform.localEulerAngles.y, 0f);
		}
		this.Init(this.BoatBuildingBlocks.Cached, null, halfExtents, true);
	}

	// Token: 0x06004742 RID: 18242 RVA: 0x001A44C0 File Offset: 0x001A26C0
	public void ResetTimeSinceUsed()
	{
		this.timeSinceLastUsed = 0f;
	}

	// Token: 0x06004743 RID: 18243 RVA: 0x001A44D4 File Offset: 0x001A26D4
	public bool CanAcceptDeployable()
	{
		return global::PlayerBoat.MaxDeployableCount <= 0 || this.Deployables.Cached.Count < global::PlayerBoat.MaxDeployableCount;
	}

	// Token: 0x06004744 RID: 18244 RVA: 0x001A44F8 File Offset: 0x001A26F8
	private void CheckForPlayersAboard()
	{
		bool flag = this.cachedPlayersAboard;
		this.cachedPlayersAboard = this.AnyPlayersOnBoat();
		if (Time.time < this.powerDownGraceExpireTimestamp)
		{
			this.cachedPlayersAboard = flag;
		}
		if (flag != this.cachedPlayersAboard)
		{
			if (this.cachedPlayersAboard)
			{
				this.OnPlayersAboard();
				return;
			}
			this.OnNoPlayersAboard();
		}
	}

	// Token: 0x06004745 RID: 18245 RVA: 0x001A454C File Offset: 0x001A274C
	private void OnPlayersAboard()
	{
		this.approxTimestampNoPlayersAboard = 0f;
	}

	// Token: 0x06004746 RID: 18246 RVA: 0x001A455C File Offset: 0x001A275C
	private void OnNoPlayersAboard()
	{
		this.PowerDown(false);
		this.approxTimestampNoPlayersAboard = Time.realtimeSinceStartup;
	}

	// Token: 0x06004747 RID: 18247 RVA: 0x001A4570 File Offset: 0x001A2770
	public void PowerDown(bool force = false)
	{
		if (!global::PlayerBoat.PowerdownOnNoPlayers && !force)
		{
			return;
		}
		this.SetAllSailsOpen(false);
		this.SetAllEnginesOn(false);
		this.desiredDrag.ForceNextRun();
		this.ResetSteering();
	}

	// Token: 0x06004748 RID: 18248 RVA: 0x001A459C File Offset: 0x001A279C
	public void OnCreatedAtBBS(global::BoatBuildingStation bbs)
	{
		this.lastEditLocalPos = Quaternion.Inverse(base.transform.rotation) * (bbs.transform.position - base.transform.position);
		this.lastEditLocalRot = (Quaternion.Inverse(base.transform.rotation) * bbs.transform.rotation).eulerAngles;
	}

	// Token: 0x06004749 RID: 18249 RVA: 0x001A4610 File Offset: 0x001A2810
	public bool DeployAndEdit(global::BasePlayer player)
	{
		if (player == null)
		{
			return false;
		}
		Vector3 vector;
		Quaternion rot;
		if (!this.CanDeployAndEdit(player, out vector, out rot, true, true, true))
		{
			return false;
		}
		global::BoatBuildingStation boatBuildingStation = global::GameManager.server.CreateEntity(this.BoatBuildingStationPrefab.resourcePath, vector, rot, true) as global::BoatBuildingStation;
		boatBuildingStation.Spawn();
		boatBuildingStation.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		boatBuildingStation.OnPlaced(player);
		global::Deployable component = this.BoatBuildingStationPrefab.Get().GetComponent<global::Deployable>();
		if (component != null && component.placeEffect.isValid)
		{
			global::Effect.server.Run(component.placeEffect.resourcePath, vector, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		player.inventory.Take(null, this.BoatBuildingStationItem.itemid, 1);
		player.Command("note.inv", new object[]
		{
			this.BoatBuildingStationItem.itemid,
			-1
		});
		return true;
	}

	// Token: 0x0600474A RID: 18250 RVA: 0x001A46F4 File Offset: 0x001A28F4
	public void ParentChildBlocks(List<global::BoatBuildingBlock> blocks)
	{
		foreach (global::BoatBuildingBlock boatBuildingBlock in blocks)
		{
			boatBuildingBlock.SetParent(this, true, false);
		}
	}

	// Token: 0x0600474B RID: 18251 RVA: 0x001A4744 File Offset: 0x001A2944
	public void ParentBlockTriggers(List<global::BoatBuildingBlock> blocks)
	{
		this.parentingTriggers.Clear();
		List<Transform> list = Pool.Get<List<Transform>>();
		foreach (global::BoatBuildingBlock boatBuildingBlock in blocks)
		{
			if (boatBuildingBlock.ProvidesParentingTrigger)
			{
				List<global::TriggerParent> collection = boatBuildingBlock.SetTriggerParent(this);
				this.parentingTriggers.AddRange(collection);
				Transform[] dismountPoints = boatBuildingBlock.DismountPoints;
				if (dismountPoints != null && dismountPoints.Length != 0)
				{
					for (int i = 0; i < boatBuildingBlock.DismountPoints.Length; i++)
					{
						if (boatBuildingBlock.DismountPoints[i])
						{
							list.Add(boatBuildingBlock.DismountPoints[i]);
						}
					}
				}
			}
		}
		this.dismountPositions = list.ToArray();
		Pool.FreeUnmanaged<Transform>(ref list);
	}

	// Token: 0x0600474C RID: 18252 RVA: 0x001A4814 File Offset: 0x001A2A14
	private void SetShouldTriggersParentSwimmers(bool shouldParentSwimmers)
	{
		foreach (global::TriggerParent triggerParent in this.parentingTriggers)
		{
			triggerParent.parentSwimmers = shouldParentSwimmers;
		}
	}

	// Token: 0x0600474D RID: 18253 RVA: 0x001A4868 File Offset: 0x001A2A68
	private void SetTriggersMovementMask(global::BaseEntity.Axis movementMask)
	{
		foreach (global::TriggerParent triggerParent in this.parentingTriggers)
		{
			triggerParent.TriggerMovementMask = movementMask;
		}
	}

	// Token: 0x0600474E RID: 18254 RVA: 0x001A48BC File Offset: 0x001A2ABC
	public void ParentChildEntities(List<global::BaseEntity> ents)
	{
		foreach (global::BaseEntity baseEntity in ents)
		{
			baseEntity.SetParent(this, true, false);
		}
		this.OnEntitiesAddedToBoat();
	}

	// Token: 0x0600474F RID: 18255 RVA: 0x001A4910 File Offset: 0x001A2B10
	private void OnEntitiesAddedToBoat()
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			IBoatBuildingPiece boatBuildingPiece = baseEntity as IBoatBuildingPiece;
			if (boatBuildingPiece != null)
			{
				boatBuildingPiece.OnAddedToBoat(this);
			}
		}
		this.ListenServerColliderFix();
	}

	// Token: 0x06004750 RID: 18256 RVA: 0x001A4974 File Offset: 0x001A2B74
	public void DistributeHealthAcrossBlocks()
	{
		List<global::BoatBuildingBlock> cached = this.BoatBuildingBlocks.Cached;
		float num = 0f;
		float num2 = 0f;
		float health = base.health;
		foreach (global::BoatBuildingBlock boatBuildingBlock in cached)
		{
			boatBuildingBlock.SendNetworkUpdateOnHealthChanged = false;
			boatBuildingBlock.DecayTouch();
			if (boatBuildingBlock.damageTaken > 0f)
			{
				num += boatBuildingBlock.damageTaken;
				float num3 = Mathf.Max(boatBuildingBlock.health - boatBuildingBlock.damageTaken, 1f);
				float num4 = Mathf.Abs(boatBuildingBlock.health - num3);
				boatBuildingBlock.health = num3;
				num2 += num4;
			}
		}
		float num5 = 0f;
		foreach (global::BoatBuildingBlock boatBuildingBlock2 in cached)
		{
			if (num2 >= num)
			{
				num5 += boatBuildingBlock2.health;
			}
			else
			{
				float num6 = Mathf.Min(boatBuildingBlock2.health - 1f, num - num2);
				boatBuildingBlock2.health -= num6;
				num5 += boatBuildingBlock2.health;
				num2 += num6;
			}
		}
		float num7 = Mathf.Clamp(health - num5, 0f, health);
		foreach (global::BoatBuildingBlock boatBuildingBlock3 in cached)
		{
			float num8 = Mathf.Min(num7, boatBuildingBlock3.MaxHealth() - boatBuildingBlock3.health);
			if (num8 > 0f)
			{
				boatBuildingBlock3.health += num8;
				num7 -= num8;
			}
			boatBuildingBlock3.SendNetworkUpdateOnHealthChanged = true;
		}
	}

	// Token: 0x06004751 RID: 18257 RVA: 0x001A4B50 File Offset: 0x001A2D50
	public void OrphanChildEntities(bool boatBlocksOnly = false)
	{
		for (int i = this.children.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = this.children[i];
			if (!boatBlocksOnly || !(baseEntity as global::BoatBuildingBlock == null))
			{
				baseEntity.SetParent(null, true, baseEntity is global::BasePlayer || baseEntity is global::PartyBalloon);
			}
		}
	}

	// Token: 0x06004752 RID: 18258 RVA: 0x001A4BB0 File Offset: 0x001A2DB0
	[ServerVar(ClientAdmin = true)]
	public static void LookAtDragByAngle(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (!basePlayer)
		{
			return;
		}
		global::BaseNetworkable baseNetworkable = global::GamePhysics.TraceRealmEntity(global::GamePhysics.Realm.Server, basePlayer.eyes.HeadRay(), 0f, 5f, -5, QueryTriggerInteraction.UseGlobal, null);
		if (!(baseNetworkable == null))
		{
			global::PlayerBoat playerBoat = baseNetworkable.GetRootParentEntity() as global::PlayerBoat;
			if (playerBoat != null)
			{
				TextTable textTable = Pool.Get<TextTable>();
				playerBoat.dragByAngle.BuildDragDebugTextTable(textTable);
				arg.ReplyWith(textTable.ToString());
				Pool.Free<TextTable>(ref textTable);
				return;
			}
		}
		arg.ReplyWith("Not looking at boat");
	}

	// Token: 0x06004753 RID: 18259 RVA: 0x001A4C38 File Offset: 0x001A2E38
	private float CalculateAdjustedMaxVelocity()
	{
		float result;
		using (TimeWarning.New("CalculateAdjustedMaxVelocity", 0))
		{
			float num = float.MaxValue;
			NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(3, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			NativeArray<int> nativeArray2 = new NativeArray<int>(3, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			NativeArray<float> results = new NativeArray<float>(3, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			for (int i = 0; i < 3; i++)
			{
				nativeArray2[i] = i;
				Vector3 position = this.planeFitPoints[i].position;
				nativeArray[i] = position;
				num = Mathf.Min(num, global::WaterLevel.GetOverallWaterDepth(position, false, false, null));
			}
			global::TerrainMeta.Texturing.GetCoarseDistancesToShoreIndirect(nativeArray.AsReadOnly(), nativeArray2.AsReadOnly(), results);
			float num2 = float.MaxValue;
			for (int j = 0; j < results.Length; j++)
			{
				num2 = Mathf.Min(num2, results[j]);
			}
			nativeArray.Dispose(default(JobHandle));
			nativeArray2.Dispose(default(JobHandle));
			results.Dispose(default(JobHandle));
			float a = Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(20f, 50f, num2));
			float b = Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(3f, 7f, num));
			result = global::PlayerBoat.VelocityMax * Mathf.Min(a, b);
		}
		return result;
	}

	// Token: 0x06004754 RID: 18260 RVA: 0x001A4DB8 File Offset: 0x001A2FB8
	private float CalculateDesiredDrag()
	{
		float result;
		using (TimeWarning.New("CalculateDesiredDrag", 0))
		{
			if (Mathf.Abs(this.TotalThrust) <= Mathf.Epsilon)
			{
				result = 1.5f;
			}
			else
			{
				result = this.dragByAngle.GetDrag(base.transform, this.rigidBody);
			}
		}
		return result;
	}

	// Token: 0x06004755 RID: 18261 RVA: 0x001A4E24 File Offset: 0x001A3024
	public float CurrentThrust()
	{
		if (this.Anchored)
		{
			return 0f;
		}
		return this.TotalThrust;
	}

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x06004756 RID: 18262 RVA: 0x001A4E3C File Offset: 0x001A303C
	public float TotalThrust
	{
		get
		{
			return this.SailThrust + this.EngineThrust;
		}
	}

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x06004757 RID: 18263 RVA: 0x001A4E4C File Offset: 0x001A304C
	public float SailThrust
	{
		get
		{
			float num = 0f;
			foreach (global::Sail sail in this.Sails.Cached)
			{
				if (!(sail == null))
				{
					num += sail.CurrentThrust;
				}
			}
			return num;
		}
	}

	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x06004758 RID: 18264 RVA: 0x001A4EB8 File Offset: 0x001A30B8
	public float EngineThrust
	{
		get
		{
			float num = 0f;
			foreach (global::SmallEngine smallEngine in this.Engines.Cached)
			{
				if (!(smallEngine == null))
				{
					num += smallEngine.CurrentThrust;
				}
			}
			return num;
		}
	}

	// Token: 0x06004759 RID: 18265 RVA: 0x001A4F24 File Offset: 0x001A3124
	public void CalculateHealth(bool loading)
	{
		float num = 0f;
		float num2 = 0f;
		foreach (global::BoatBuildingBlock boatBuildingBlock in this.BoatBuildingBlocks.Cached)
		{
			if (!(boatBuildingBlock == null))
			{
				num2 += boatBuildingBlock.MaxHealth();
				num += boatBuildingBlock.health;
			}
		}
		base.OverrideMaxHealth(num2, true, true);
		if (!loading)
		{
			base.SetHealth(num);
		}
	}

	// Token: 0x0600475A RID: 18266 RVA: 0x001A4FB0 File Offset: 0x001A31B0
	public void CalculateRepairCost()
	{
		if (this.BoatBuildingBlocks.Cached == null || this.BoatBuildingBlocks.Cached.Count == 0)
		{
			return;
		}
		this.DynamicBuildCost.Clear();
		int num = 0;
		int num2 = 0;
		List<global::ItemAmount> list = null;
		List<global::ItemAmount> list2 = null;
		foreach (global::BoatBuildingBlock boatBuildingBlock in this.BoatBuildingBlocks.Cached)
		{
			if (!(boatBuildingBlock == null))
			{
				if (boatBuildingBlock.Hull)
				{
					if (list == null)
					{
						list = boatBuildingBlock.BuildCost();
					}
					num++;
				}
				else
				{
					if (list2 == null)
					{
						list2 = boatBuildingBlock.BuildCost();
					}
					num2++;
				}
			}
		}
		this.AddBlockCosts(list, num, ref this.DynamicBuildCost);
		this.AddBlockCosts(list2, num2, ref this.DynamicBuildCost);
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x001A5088 File Offset: 0x001A3288
	private void AddBlockCosts(List<global::ItemAmount> costs, int blockCount, ref List<global::ItemAmount> dynamicBuildCost)
	{
		if (costs == null || blockCount <= 0)
		{
			return;
		}
		foreach (global::ItemAmount itemAmount in costs)
		{
			if (itemAmount != null && !(itemAmount.itemDef == null))
			{
				float num = itemAmount.amount * (float)blockCount;
				bool flag = false;
				for (int i = 0; i < dynamicBuildCost.Count; i++)
				{
					global::ItemAmount itemAmount2 = dynamicBuildCost[i];
					if (itemAmount2.itemDef == itemAmount.itemDef)
					{
						itemAmount2.amount += num;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					dynamicBuildCost.Add(new global::ItemAmount(itemAmount.itemDef, num));
				}
			}
		}
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x001A5158 File Offset: 0x001A3358
	public override float RepairCostFraction()
	{
		return 1f;
	}

	// Token: 0x0600475D RID: 18269 RVA: 0x001A5160 File Offset: 0x001A3360
	public void CalculateMass()
	{
		float num = 0f;
		int num2 = 0;
		foreach (global::BoatBuildingBlock boatBuildingBlock in this.BoatBuildingBlocks.Cached)
		{
			if (!(boatBuildingBlock == null))
			{
				num += boatBuildingBlock.ContributingMass;
				num2++;
			}
		}
		num = Mathf.Max(num, 1000f);
		this.rigidBody.mass = num;
		this.calculatedMass = num;
	}

	// Token: 0x0600475E RID: 18270 RVA: 0x001A51F0 File Offset: 0x001A33F0
	public void CalculateBuoyancy()
	{
		this.buoyancy.scaleForceWithMass = true;
		Vector3 forward = base.transform.forward;
		Vector3 right = base.transform.right;
		Vector3 position = base.transform.position;
		float d = this.bounds.size.x / 2f;
		float d2 = this.bounds.size.z / 2f;
		List<Vector3> list = Pool.Get<List<Vector3>>();
		list.Add(position + forward * d2);
		list.Add(position + forward * d2 + right * d);
		list.Add(position + forward * d2 + -right * d);
		list.Add(position);
		list.Add(position + right * d);
		list.Add(position + -right * d);
		list.Add(position + -forward * d2);
		list.Add(position + -forward * d2 + right * d);
		list.Add(position + -forward * d2 + -right * d);
		this.buoyancy.SetBuoyancyPointLocations(list);
		this.buoyancy.SavePointData(true);
		Pool.FreeUnmanaged<Vector3>(ref list);
		Transform[] planeFitPoints = this.planeFitPoints;
		if (planeFitPoints != null && planeFitPoints.Length >= 3)
		{
			this.planeFitPoints[0].position = position + forward * d2;
			this.planeFitPoints[1].position = position + -forward * d2 + right * d;
			this.planeFitPoints[2].position = position + -forward * d2 + -right * d;
		}
	}

	// Token: 0x0600475F RID: 18271 RVA: 0x001A5410 File Offset: 0x001A3610
	public override bool EngineOn()
	{
		return this.CurrentThrust() > 0f || !this.RudderInDeadzone();
	}

	// Token: 0x06004760 RID: 18272 RVA: 0x001A542C File Offset: 0x001A362C
	private bool RudderInDeadzone()
	{
		return Mathf.Abs(this.steering) < 0.02f;
	}

	// Token: 0x06004761 RID: 18273 RVA: 0x001A5440 File Offset: 0x001A3640
	public override bool EngineOnEligible()
	{
		return this.EngineOn() && !base.IsFlipped() && base.healthFraction > 0f;
	}

	// Token: 0x06004762 RID: 18274 RVA: 0x001A5464 File Offset: 0x001A3664
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("PlayerBoat.VehicleFixedUpdate", 0))
		{
			this.UpdateBuoyancy();
			bool flag = this.rigidBody.velocity.magnitude > this.AntiHackVelocity();
			if (this.EngineOn() && !this.Anchored)
			{
				bool reversing = false;
				if (!flag)
				{
					Vector3 a;
					Vector3 a2;
					this.CalcSailsForces(out a, out a2);
					Vector3 b;
					Vector3 b2;
					this.CalcEnginesForces(out b, out b2);
					Vector3 vector = a + b;
					Vector3 vector2 = a2 + b2;
					float num = 13f;
					float d = 1f;
					if (vector.magnitude > 0.1f)
					{
						float mass = this.rigidBody.mass;
						Vector3 vector3 = vector / mass;
						Vector3 vector4 = vector;
						if (vector3.sqrMagnitude > num * num)
						{
							vector = vector.normalized * (mass * num);
						}
						d = vector.sqrMagnitude / vector4.sqrMagnitude;
						this.rigidBody.AddForce(vector, ForceMode.Force);
						if (Vector3.Dot(vector, base.transform.forward) <= 0f)
						{
							reversing = true;
						}
					}
					if (vector2 != Vector3.zero)
					{
						this.rigidBody.AddTorque(vector2 * d, ForceMode.Force);
					}
				}
				this.RudderTorque(reversing);
				this.gasPedal = 0f;
			}
			base.VehicleFixedUpdate();
			this.HandleBeachedPushing();
			this.rigidBody.drag = this.desiredDrag.Get(false);
			if (flag)
			{
				this.rigidBody.velocity = this.rigidBody.velocity.normalized * this.AntiHackVelocity();
			}
		}
	}

	// Token: 0x06004763 RID: 18275 RVA: 0x001A5628 File Offset: 0x001A3828
	public override bool AnyMounted()
	{
		return base.HasDriver();
	}

	// Token: 0x06004764 RID: 18276 RVA: 0x001A5630 File Offset: 0x001A3830
	public override void DismountAllPlayers()
	{
		base.DismountAllPlayers();
		List<global::SteeringWheel> cached = this.SteeringWheels.Cached;
		for (int i = 0; i < cached.Count; i++)
		{
			if (cached[i])
			{
				cached[i].DismountAllPlayers();
			}
		}
	}

	// Token: 0x06004765 RID: 18277 RVA: 0x001A567C File Offset: 0x001A387C
	private void UpdateBuoyancy()
	{
		if (!this.IsDying)
		{
			return;
		}
		this.buoyancy.buoyancyScale = Mathf.Lerp(this.buoyancy.buoyancyScale, 0f, Time.fixedDeltaTime * this.DeathSinkRate);
	}

	// Token: 0x06004766 RID: 18278 RVA: 0x001A56B4 File Offset: 0x001A38B4
	private void HandleBeachedPushing()
	{
		using (TimeWarning.New("PlayerBoat.HandleBeachedPushing", 0))
		{
			if (this.Anchored)
			{
				this.isBeached = false;
			}
			else
			{
				if (this.nextBeachedBoatCheck <= 0f)
				{
					bool flag = this.isBeached;
					this.isBeached = false;
					Transform transform = null;
					float num = float.MaxValue;
					foreach (Transform transform2 in this.planeFitPoints)
					{
						Vector3 position = transform2.position;
						float coarseDistanceToShore = global::TerrainTexturing.Instance.GetCoarseDistanceToShore(position);
						if (coarseDistanceToShore < num)
						{
							num = coarseDistanceToShore;
							transform = transform2;
						}
					}
					if (transform != null)
					{
						float overallWaterDepth = global::WaterLevel.GetOverallWaterDepth(transform.position, false, false, this);
						if (num < 10f || overallWaterDepth < 3.5f)
						{
							this.isBeached = true;
						}
					}
					if (!this.isBeached)
					{
						this.nextBeachedBoatCheck = 4f;
						return;
					}
					if (this.isBeached && !flag)
					{
						this.timeBeached = 0f;
					}
				}
				if (this.isBeached && this.timeBeached > 10f)
				{
					float num2 = Mathf.Lerp(0f, 3f, Mathf.InverseLerp(10f, 13f, this.timeBeached));
					Transform[] planeFitPoints = this.planeFitPoints;
					for (int i = 0; i < planeFitPoints.Length; i++)
					{
						Vector3 position2 = planeFitPoints[i].position;
						Vector3 item = global::TerrainTexturing.Instance.GetCoarseVectorToShore(position2).Item1;
						Vector3 force = -item * (num2 * (1f / (float)this.planeFitPoints.Length)) + Vector3.up * (num2 * 0.75f);
						this.rigidBody.AddForceAtPosition(force, position2, ForceMode.Acceleration);
					}
				}
			}
		}
	}

	// Token: 0x06004767 RID: 18279 RVA: 0x001A58B0 File Offset: 0x001A3AB0
	public override bool BuoyancySleep(bool inWater)
	{
		if (this.isBeached)
		{
			return false;
		}
		base.SetToKinematic();
		return true;
	}

	// Token: 0x06004768 RID: 18280 RVA: 0x001A58C4 File Offset: 0x001A3AC4
	public override bool BuoyancyWake()
	{
		base.SetToNonKinematic();
		return true;
	}

	// Token: 0x06004769 RID: 18281 RVA: 0x001A58D0 File Offset: 0x001A3AD0
	private void CalcSailsForces(out Vector3 accumForce, out Vector3 accumTorque)
	{
		using (TimeWarning.New("ApplySailsForces", 0))
		{
			List<global::Sail> cached = this.Sails.Cached;
			Vector3 vector = this.rigidBody.centerOfMass + this.rigidBody.position;
			accumForce = Vector3.zero;
			accumTorque = Vector3.zero;
			foreach (global::Sail sail in cached)
			{
				if (sail.CurrentThrust >= Mathf.Epsilon)
				{
					Vector3 a = Vector3.Lerp(vector, sail.ThrustPosition, global::PlayerBoat.SailPositionInfluence);
					Vector3 vector2 = sail.Direction * sail.CurrentThrust;
					accumForce += vector2;
					accumTorque += Vector3.Cross(a - vector, vector2);
				}
			}
		}
	}

	// Token: 0x0600476A RID: 18282 RVA: 0x001A59DC File Offset: 0x001A3BDC
	private void RudderTorque(bool reversing)
	{
		if (this.RudderInDeadzone() || this.Anchored)
		{
			return;
		}
		float num = (reversing ? 1f : -1f) * this.steering * this.steeringScale;
		float num2 = Mathf.Clamp(Vector3.Dot(this.rigidBody.velocity, base.transform.forward) / this.AntiHackVelocity(), 0.6f, 1f);
		if (this.rigidBody.velocity.sqrMagnitude < 0.1f)
		{
			num2 = 0.3f;
		}
		float d = num * num2 * 3f;
		this.rigidBody.AddRelativeTorque(Vector3.up * d, ForceMode.Acceleration);
	}

	// Token: 0x0600476B RID: 18283 RVA: 0x001A5A8C File Offset: 0x001A3C8C
	private void CalcEnginesForces(out Vector3 accumForce, out Vector3 accumTorque)
	{
		using (TimeWarning.New("ApplyEngineForces", 0))
		{
			accumForce = Vector3.zero;
			accumTorque = Vector3.zero;
			if (this.buoyancy.InWater)
			{
				List<global::SmallEngine> cached = this.Engines.Cached;
				Vector3 vector = this.rigidBody.centerOfMass + this.rigidBody.position;
				Vector3 forward = base.transform.forward;
				Plane plane = new Plane(forward, vector);
				Vector3 vector2 = Quaternion.AngleAxis(this.steering * 30f, Vector3.up) * forward;
				Vector3 vector3 = Quaternion.AngleAxis(-this.steering * 30f, Vector3.up) * forward;
				foreach (global::SmallEngine smallEngine in cached)
				{
					float num = smallEngine.CurrentThrust;
					if (num >= Mathf.Epsilon && smallEngine.TryUseFuel())
					{
						Vector3 vector4 = Vector3.Lerp(vector, smallEngine.ThrustPosition, global::PlayerBoat.EnginePositionInfluences);
						if (smallEngine.InReverse)
						{
							num *= smallEngine.ReverseMod;
						}
						Vector3 vector5 = (plane.GetSide(vector4) ? vector3 : vector2) * num;
						accumForce += vector5;
						accumTorque += Vector3.Cross(vector4 - vector, vector5);
					}
				}
			}
		}
	}

	// Token: 0x0600476C RID: 18284 RVA: 0x001A5C48 File Offset: 0x001A3E48
	public void SwitchToVehicle(bool loading)
	{
		foreach (global::BoatBuildingBlock boatBuildingBlock in this.BoatBuildingBlocks.Cached)
		{
			if (!(boatBuildingBlock == null))
			{
				boatBuildingBlock.SwitchToVehicle(loading);
			}
		}
	}

	// Token: 0x0600476D RID: 18285 RVA: 0x001A5CAC File Offset: 0x001A3EAC
	public void SwitchToConstruction()
	{
		foreach (global::BoatBuildingBlock boatBuildingBlock in this.BoatBuildingBlocks.Cached)
		{
			if (!(boatBuildingBlock == null) && boatBuildingBlock.ProvidesParentingTrigger)
			{
				boatBuildingBlock.ResetTriggerParent();
			}
		}
	}

	// Token: 0x0600476E RID: 18286 RVA: 0x001A5D14 File Offset: 0x001A3F14
	public override bool AnyPlayersOnBoat()
	{
		if (base.AnyPlayersOnBoat())
		{
			return true;
		}
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		this.GetPlayersOnBoat(list);
		bool flag = list.Count > 0;
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		return flag || base.AnyPlayersOnBoat();
	}

	// Token: 0x0600476F RID: 18287 RVA: 0x001A5D54 File Offset: 0x001A3F54
	public override void GetPlayersOnBoat(List<global::BasePlayer> players)
	{
		if (players == null)
		{
			return;
		}
		players.Clear();
		base.GetPlayersOnBoat(players);
		foreach (global::TriggerParent triggerParent in this.parentingTriggers)
		{
			if (!(triggerParent == null) && triggerParent.HasAnyEntityContents)
			{
				foreach (global::BaseEntity baseEntity in triggerParent.entityContents)
				{
					global::BasePlayer basePlayer = baseEntity.ToPlayer();
					if (basePlayer != null && !players.Contains(basePlayer))
					{
						players.Add(basePlayer);
					}
				}
			}
		}
		foreach (global::BaseEntity baseEntity2 in this.children)
		{
			if (baseEntity2 is global::SmallRamp || baseEntity2 is global::Plank || baseEntity2 is global::BaseLadder)
			{
				foreach (global::BaseEntity baseEntity3 in baseEntity2.children)
				{
					global::BasePlayer basePlayer2 = baseEntity3.ToPlayer();
					if (basePlayer2 != null && !players.Contains(basePlayer2))
					{
						players.Add(basePlayer2);
					}
				}
			}
		}
	}

	// Token: 0x06004770 RID: 18288 RVA: 0x001A5ED4 File Offset: 0x001A40D4
	public void SetAllSailsOpen(bool flag)
	{
		foreach (global::Sail sail in this.Sails.Cached)
		{
			if (flag)
			{
				sail.Lower(null);
			}
			else
			{
				sail.Raise(null, false);
			}
		}
	}

	// Token: 0x06004771 RID: 18289 RVA: 0x001A5F3C File Offset: 0x001A413C
	public void SetAllEnginesOn(bool flag)
	{
		foreach (global::SmallEngine smallEngine in this.Engines.Cached)
		{
			if (flag)
			{
				smallEngine.TurnOn();
			}
			else
			{
				smallEngine.TurnOff();
			}
		}
	}

	// Token: 0x06004772 RID: 18290 RVA: 0x001A5FA0 File Offset: 0x001A41A0
	public void ResetSteering()
	{
		foreach (global::SteeringWheel steeringWheel in this.SteeringWheels.Cached)
		{
			if (!(steeringWheel == null))
			{
				steeringWheel.ResetSteering();
			}
		}
	}

	// Token: 0x06004773 RID: 18291 RVA: 0x001A6000 File Offset: 0x001A4200
	public void OnAnchoredChanged()
	{
		bool anchored = this.Anchored;
		this.Anchored = false;
		using (List<global::Anchor>.Enumerator enumerator = this.Anchors.Cached.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Lowered)
				{
					this.Anchored = true;
					break;
				}
			}
		}
		this.buoyancy.FlowForceDisabled = this.Anchored;
		if (this.Anchored != anchored)
		{
			base.SetDriftDelayAmount(this.Anchored ? global::PlayerBoat.AnchoredDriftDelaySeconds : 0f);
		}
		if (this.Anchored)
		{
			this.rigidBody.mass = 100000f;
			return;
		}
		this.rigidBody.mass = this.calculatedMass;
	}

	// Token: 0x06004774 RID: 18292 RVA: 0x001A60CC File Offset: 0x001A42CC
	private void DebugDrawDimensions()
	{
	}

	// Token: 0x06004775 RID: 18293 RVA: 0x001A60D0 File Offset: 0x001A42D0
	[ServerVar]
	public static void SetSailsOpen(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		List<global::Sail> list = Pool.Get<List<global::Sail>>();
		global::Vis.Entities<global::Sail>(basePlayer.transform.position, arg.GetFloat(1, 0f), list, -1, QueryTriggerInteraction.Collide);
		bool @bool = arg.GetBool(0, false);
		foreach (global::Sail sail in list)
		{
			if (sail.isServer)
			{
				if (@bool)
				{
					sail.Lower(basePlayer);
				}
				else
				{
					sail.Raise(basePlayer, false);
				}
			}
		}
		Pool.FreeUnmanaged<global::Sail>(ref list);
	}

	// Token: 0x06004776 RID: 18294 RVA: 0x001A617C File Offset: 0x001A437C
	[ServerVar]
	public static void Sink(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		using (PooledList<global::ConstructionSkin> pooledList = Pool.Get<PooledList<global::ConstructionSkin>>())
		{
			global::Vis.Components<global::ConstructionSkin>(basePlayer.transform.position, arg.GetFloat(1, 5f), pooledList, 134217728, QueryTriggerInteraction.Collide);
			using (PooledHashSet<global::PlayerBoat> pooledHashSet = Pool.Get<PooledHashSet<global::PlayerBoat>>())
			{
				foreach (global::ConstructionSkin constructionSkin in pooledList)
				{
					global::PlayerBoat componentInParent = constructionSkin.GetComponentInParent<global::PlayerBoat>();
					if (componentInParent && !componentInParent.IsClient && pooledHashSet.Add(componentInParent))
					{
						componentInParent.SetHealth(0f);
						componentInParent.Die(null);
					}
				}
			}
		}
	}

	// Token: 0x06004777 RID: 18295 RVA: 0x001A6264 File Offset: 0x001A4464
	public override void OnDied(global::HitInfo info)
	{
		if (this.IsDying)
		{
			return;
		}
		this.PowerDown(true);
		base.SetFlag(global::BaseEntity.Flags.Broken, true, false, true);
		this.buoyancy.buoyancyScale *= 0.6f;
		this.SetShouldTriggersParentSwimmers(false);
		this.SetTriggersMovementMask(global::BaseEntity.Axis.XYZ);
		base.Invoke(new Action(this.DestroyFlaggedItemsOnDeath), 15f);
		this.repair.enabled = false;
		base.Invoke(new Action(this.DismountAllPlayers), 10f);
		this.EnterCorpseState();
		if (this.sinkEffect.isValid)
		{
			global::Effect.server.Run(this.sinkEffect.resourcePath, this, 0U, default(Vector3), default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06004778 RID: 18296 RVA: 0x001A632C File Offset: 0x001A452C
	private void DestroyFlaggedItemsOnDeath()
	{
		if (this.entitiesToDestroyOnDeath == null)
		{
			return;
		}
		for (int i = this.entitiesToDestroyOnDeath.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = this.entitiesToDestroyOnDeath[i];
			if (!(baseEntity == null))
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
		}
	}

	// Token: 0x06004779 RID: 18297 RVA: 0x001A6378 File Offset: 0x001A4578
	protected void EnterCorpseState()
	{
		base.Invoke(new Action(this.ActualDeath), global::PlayerBoat.corpseseconds);
	}

	// Token: 0x0600477A RID: 18298 RVA: 0x001A6394 File Offset: 0x001A4594
	public void ActualDeath()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x0600477B RID: 18299 RVA: 0x001A63A0 File Offset: 0x001A45A0
	public void OnBoatDeployableHurt(global::BaseEntity deployable, global::HitInfo info)
	{
		this.TakeDamage(deployable, this.ParentedBoatDeployableProtection, info);
	}

	// Token: 0x0600477C RID: 18300 RVA: 0x001A63B0 File Offset: 0x001A45B0
	public void OnBuildingBlockHurt(global::BoatBuildingBlock block, global::HitInfo info)
	{
		this.TakeDamage(block, block.baseProtection, info);
	}

	// Token: 0x0600477D RID: 18301 RVA: 0x001A63C0 File Offset: 0x001A45C0
	private void TakeDamage(global::BaseEntity damagedEntity, global::ProtectionProperties protectionProperties, global::HitInfo hitInfo)
	{
		if (global::DeepSeaManager.IsInsideDeepSea(this) && this.InSafeZone())
		{
			return;
		}
		float health = base.health;
		global::ProtectionProperties baseProtection = this.baseProtection;
		this.baseProtection = protectionProperties;
		this.Hurt(hitInfo);
		this.baseProtection = baseProtection;
		global::BoatBuildingBlock boatBuildingBlock = damagedEntity as global::BoatBuildingBlock;
		if (boatBuildingBlock != null)
		{
			float amount = base.health - health;
			boatBuildingBlock.RecordDamageTaken(amount);
		}
	}

	// Token: 0x0600477E RID: 18302 RVA: 0x001A641C File Offset: 0x001A461C
	public override global::BasePlayer GetPlayerDamageInitiator()
	{
		if (base.HasDriver())
		{
			using (List<global::SteeringWheel>.Enumerator enumerator = this.SteeringWheels.Cached.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::SteeringWheel steeringWheel = enumerator.Current;
					global::BasePlayer mounted = steeringWheel.GetMounted();
					if (mounted)
					{
						return mounted;
					}
				}
				goto IL_EB;
			}
		}
		if (this.cachedPlayersAboard)
		{
			foreach (global::TriggerParent triggerParent in this.parentingTriggers)
			{
				if (triggerParent && triggerParent.HasAnyEntityContents)
				{
					foreach (global::BaseEntity baseEntity in triggerParent.entityContents)
					{
						if (baseEntity.ToPlayer() != null)
						{
							return baseEntity as global::BasePlayer;
						}
					}
				}
			}
		}
		IL_EB:
		return global::BasePlayer.FindByID(base.OwnerID);
	}

	// Token: 0x0600477F RID: 18303 RVA: 0x001A654C File Offset: 0x001A474C
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		return Mathf.Abs(this.GetSpeed()) * 4f;
	}

	// Token: 0x06004780 RID: 18304 RVA: 0x001A6560 File Offset: 0x001A4760
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
	}

	// Token: 0x06004781 RID: 18305 RVA: 0x001A6564 File Offset: 0x001A4764
	protected override float GetPushActionForce()
	{
		return Mathf.Min(this.rigidBody.mass, 1000f) * 5f;
	}

	// Token: 0x06004782 RID: 18306 RVA: 0x001A6584 File Offset: 0x001A4784
	public override bool AllowInitChildSupports()
	{
		return true;
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x001A6588 File Offset: 0x001A4788
	private void BoatDecay()
	{
		global::BaseBoat.WaterVehicleDecay(this, 60f, this.timeSinceLastUsed, global::PlayerBoat.decayminutes, global::PlayerBoat.decayminutes, global::PlayerBoat.decaystartdelayminutes, this.preventDecayIndoors);
	}

	// Token: 0x06004784 RID: 18308 RVA: 0x001A65B8 File Offset: 0x001A47B8
	void global::IReceiveDeepSeaNotifications.OnEnterDeepSea()
	{
		this.TriggerPowerDownGracePeriod();
	}

	// Token: 0x06004785 RID: 18309 RVA: 0x001A65C0 File Offset: 0x001A47C0
	void global::IReceiveDeepSeaNotifications.OnExitDeepSea()
	{
		this.TriggerPowerDownGracePeriod();
	}

	// Token: 0x06004786 RID: 18310 RVA: 0x001A65C8 File Offset: 0x001A47C8
	private void TriggerPowerDownGracePeriod()
	{
		this.powerDownGraceExpireTimestamp = Time.time + global::PlayerBoat.DeepSeaTransitionPowerDownGraceDuration;
	}

	// Token: 0x06004787 RID: 18311 RVA: 0x001A65DC File Offset: 0x001A47DC
	[ServerVar]
	public static void kill_all_above_block_count(ConsoleSystem.Arg arg)
	{
		if (arg.Args == null || arg.Args.Length == 0)
		{
			arg.ReplyWith("Must provide a minimum block count.");
			return;
		}
		int @int = arg.GetInt(0, 0);
		int num = 0;
		foreach (global::PlayerBoat playerBoat in global::BaseEntity.Util.FindAll<global::PlayerBoat>())
		{
			if (!(playerBoat == null) && playerBoat.BoatBuildingBlocks != null && playerBoat.BoatBuildingBlocks.Cached.Count >= @int)
			{
				playerBoat.Kill(global::BaseNetworkable.DestroyMode.None);
				num++;
			}
		}
		arg.ReplyWith(string.Format("Killed {0} player boats", num));
	}

	// Token: 0x06004788 RID: 18312 RVA: 0x001A6674 File Offset: 0x001A4874
	[ServerVar]
	public static void kill_all_above_deployable_count(ConsoleSystem.Arg arg)
	{
		if (arg.Args == null || arg.Args.Length == 0)
		{
			arg.ReplyWith("Must provide a minimum deployable count.");
			return;
		}
		int @int = arg.GetInt(0, 0);
		int num = 0;
		foreach (global::PlayerBoat playerBoat in global::BaseEntity.Util.FindAll<global::PlayerBoat>())
		{
			if (!(playerBoat == null) && playerBoat.Deployables != null && playerBoat.Deployables.Cached.Count >= @int)
			{
				playerBoat.Kill(global::BaseNetworkable.DestroyMode.None);
				num++;
			}
		}
		arg.ReplyWith(string.Format("Killed {0} player boats", num));
	}

	// Token: 0x06004789 RID: 18313 RVA: 0x001A670C File Offset: 0x001A490C
	[ServerVar]
	public static void print_stats(ConsoleSystem.Arg arg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("BOATS:");
		foreach (global::PlayerBoat playerBoat in global::BaseEntity.Util.FindAll<global::PlayerBoat>())
		{
			if (!(playerBoat == null) && playerBoat.BoatBuildingBlocks != null)
			{
				stringBuilder.AppendLine(string.Format("{0} blocks / ", playerBoat.BoatBuildingBlocks.Cached.Count) + string.Format("{0} deployables. Alive: ", playerBoat.Deployables.Cached.Count) + string.Format("{0}s. Pos: ", Time.time - playerBoat.boatSpawnTime) + string.Format("{0}", playerBoat.transform.position));
			}
		}
		arg.ReplyWith(stringBuilder.ToString());
	}

	// Token: 0x0600478C RID: 18316 RVA: 0x001A694C File Offset: 0x001A4B4C
	[CompilerGenerated]
	internal static bool <CacheChild>g__AddIf|51_0<T>(T value, List<T> list) where T : global::BaseEntity
	{
		if (value != null && !list.Contains(value))
		{
			list.Add(value);
			return true;
		}
		return false;
	}

	// Token: 0x0600478D RID: 18317 RVA: 0x001A6970 File Offset: 0x001A4B70
	[CompilerGenerated]
	internal static void <UnCacheChild>g__RemoveIf|52_0<T>(T value, List<T> list) where T : global::BaseEntity
	{
		if (value != null)
		{
			list.Remove(value);
		}
	}

	// Token: 0x040033B7 RID: 13239
	public static Translate.Phrase tooFastToEditErrorPhrase = new Translate.Phrase("playerboat_too_fast_to_edit", "The boat is moving too fast to edit.");

	// Token: 0x040033B8 RID: 13240
	public static Translate.Phrase recentlyDamagedCantEditPhrase = new Translate.Phrase("playerboat_recently_damaged_cant_edit", "The boat has recently been damaged and can't be edited.");

	// Token: 0x040033B9 RID: 13241
	public static Translate.Phrase onDeployEditCoolDownPhrase = new Translate.Phrase("playerboat_cooldown_phrase", "Deploy & Edit is on cooldown.");

	// Token: 0x040033BA RID: 13242
	public global::ItemDefinition BoatBuildingStationItem;

	// Token: 0x040033BB RID: 13243
	public global::GameObjectRef BoatBuildingStationPrefab;

	// Token: 0x040033BC RID: 13244
	public List<global::BaseEntity> ChildrenToDestroyOnDeath;

	// Token: 0x040033BD RID: 13245
	[HideInInspector]
	public List<global::ItemAmount> DynamicBuildCost = new List<global::ItemAmount>();

	// Token: 0x040033BE RID: 13246
	[ReplicatedVar]
	public static bool EditEnabled = true;

	// Token: 0x040033BF RID: 13247
	[ReplicatedVar]
	public static bool FinishEditingEnabled = true;

	// Token: 0x040033C0 RID: 13248
	[ReplicatedVar]
	public static bool HammerRepairEnabled = true;

	// Token: 0x040033C1 RID: 13249
	[ReplicatedVar]
	public static int MaxBlockCount = 180;

	// Token: 0x040033C2 RID: 13250
	[ReplicatedVar]
	public static int MaxDeployableCount = 120;

	// Token: 0x040033C3 RID: 13251
	[Header("Player Boat")]
	public float MaxEditVelocity = 2f;

	// Token: 0x040033C4 RID: 13252
	public float DeathSinkRate = 0.05f;

	// Token: 0x040033C6 RID: 13254
	protected const global::BaseEntity.Flags Flag_Dying = global::BaseEntity.Flags.Broken;

	// Token: 0x040033C7 RID: 13255
	[ReplicatedVar]
	public static float VelocityMax = 15f;

	// Token: 0x040033C8 RID: 13256
	public global::CachedBoatParts<global::BoatBuildingBlock> BoatBuildingBlocks = new global::CachedBoatParts<global::BoatBuildingBlock>();

	// Token: 0x040033C9 RID: 13257
	public global::CachedBoatParts<global::BaseEntity> Deployables = new global::CachedBoatParts<global::BaseEntity>();

	// Token: 0x040033CA RID: 13258
	private global::CachedBoatParts<global::Sail> Sails = new global::CachedBoatParts<global::Sail>();

	// Token: 0x040033CB RID: 13259
	private global::CachedBoatParts<global::SmallEngine> Engines = new global::CachedBoatParts<global::SmallEngine>();

	// Token: 0x040033CC RID: 13260
	private global::CachedBoatParts<global::Anchor> Anchors = new global::CachedBoatParts<global::Anchor>();

	// Token: 0x040033CD RID: 13261
	private global::CachedBoatParts<global::SteeringWheel> SteeringWheels = new global::CachedBoatParts<global::SteeringWheel>();

	// Token: 0x040033CE RID: 13262
	public global::ProtectionProperties ParentedBoatDeployableProtection;

	// Token: 0x040033CF RID: 13263
	public global::PlayerBoatSounds playerBoatSounds;

	// Token: 0x040033D0 RID: 13264
	public Vector3 lastEditLocalPos;

	// Token: 0x040033D1 RID: 13265
	public Vector3 lastEditLocalRot;

	// Token: 0x040033D2 RID: 13266
	[Header("Effects")]
	public Transform boatRear;

	// Token: 0x040033D3 RID: 13267
	public global::ParticleSystemContainer wakeEffect;

	// Token: 0x040033D4 RID: 13268
	[ServerVar]
	public static float DeepSeaTransitionPowerDownGraceDuration = 10f;

	// Token: 0x040033D5 RID: 13269
	[ServerVar]
	public static bool PowerdownOnNoPlayers = true;

	// Token: 0x040033D6 RID: 13270
	[ServerVar]
	public static float AboardPlayerCheckInterval = 2f;

	// Token: 0x040033D7 RID: 13271
	[ServerVar]
	public static float AnchoredDriftDelaySeconds = 21600f;

	// Token: 0x040033D8 RID: 13272
	[ServerVar(Help = "0 - 1")]
	public static float SailPositionInfluence = 0.1f;

	// Token: 0x040033D9 RID: 13273
	[ServerVar(Help = "0 - 1")]
	public static float EnginePositionInfluences = 0.05f;

	// Token: 0x040033DB RID: 13275
	[ServerVar]
	[Help("How long until player boat corpses despawn")]
	public static float corpseseconds = 1800f;

	// Token: 0x040033DC RID: 13276
	[ServerVar(Help = "How long before a boat loses all its health while outside")]
	public static float decayminutes = 1080f;

	// Token: 0x040033DD RID: 13277
	[ServerVar(Help = "How long until decay begins after the boat was last used")]
	public static float decaystartdelayminutes = 720f;

	// Token: 0x040033DE RID: 13278
	public bool KilledForEditMode;

	// Token: 0x040033DF RID: 13279
	public global::GameObjectRef sinkEffect;

	// Token: 0x040033E0 RID: 13280
	private bool cachedPlayersAboard;

	// Token: 0x040033E1 RID: 13281
	private float approxTimestampNoPlayersAboard = float.NegativeInfinity;

	// Token: 0x040033E2 RID: 13282
	private List<global::TriggerParent> parentingTriggers = new List<global::TriggerParent>();

	// Token: 0x040033E3 RID: 13283
	private TimeUntil nextBeachedBoatCheck;

	// Token: 0x040033E4 RID: 13284
	private TimeSince timeBeached;

	// Token: 0x040033E5 RID: 13285
	private bool isBeached;

	// Token: 0x040033E6 RID: 13286
	private global::TimeCachedValue<float> desiredDrag;

	// Token: 0x040033E7 RID: 13287
	private global::TimeCachedValue<float> adjustedVelocityMax;

	// Token: 0x040033E8 RID: 13288
	private float calculatedMass;

	// Token: 0x040033E9 RID: 13289
	private TimeSince timeSinceLastUsed;

	// Token: 0x040033EA RID: 13290
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x040033EB RID: 13291
	private List<global::BaseEntity> entitiesToDestroyOnDeath = new List<global::BaseEntity>();

	// Token: 0x040033EC RID: 13292
	private float powerDownGraceExpireTimestamp;

	// Token: 0x040033ED RID: 13293
	public float boatSpawnTime;

	// Token: 0x040033EE RID: 13294
	private global::PlayerBoat.DragByAngle dragByAngle;

	// Token: 0x020007DB RID: 2011
	private struct DragByAngle
	{
		// Token: 0x0600478E RID: 18318 RVA: 0x001A6988 File Offset: 0x001A4B88
		public void Init(int angleIncrements)
		{
			using (TimeWarning.New("DragByAngle.Init", 0))
			{
				this.directionIncrements = angleIncrements;
				this.dragByDirectionOfTravel = new float[360 / this.directionIncrements];
				List<global::BoatBuildingBlock> list = Pool.Get<List<global::BoatBuildingBlock>>();
				foreach (global::BoatBuildingBlock boatBuildingBlock in this.boat.BoatBuildingBlocks.Cached)
				{
					if (boatBuildingBlock && boatBuildingBlock.Hull)
					{
						list.Add(boatBuildingBlock);
					}
				}
				if (list.Count != 0)
				{
					Bounds bounds = new Bounds(list[0].bounds.center + list[0].transform.localPosition, list[0].bounds.size);
					for (int i = 1; i < list.Count; i++)
					{
						bounds.Encapsulate(new Bounds(list[i].bounds.center + list[i].transform.localPosition, list[i].bounds.size));
					}
					OBB obb = new OBB(this.boat.transform, bounds);
					Vector3 position = obb.position;
					Vector3 forward = this.boat.transform.forward;
					JobHandle job = default(JobHandle);
					List<NativeList<RaycastCommand>> list2 = Pool.Get<List<NativeList<RaycastCommand>>>();
					List<NativeArray<RaycastHit>> list3 = Pool.Get<List<NativeArray<RaycastHit>>>();
					List<Plane> list4 = Pool.Get<List<Plane>>();
					List<float> list5 = Pool.Get<List<float>>();
					for (int j = 0; j < this.dragByDirectionOfTravel.Length; j++)
					{
						Vector3 vector = -(Quaternion.Euler(0f, (float)(j * this.directionIncrements), 0f) * forward);
						Vector3 vector2 = obb.ClosestPoint(position - vector * 10000f) - vector * 5f;
						Plane plane = new Plane(vector, vector2);
						NativeList<RaycastCommand> item;
						NativeArray<RaycastHit> item2;
						float item3;
						job = JobHandle.CombineDependencies(job, this.SchedulePlaneProjection(plane, vector2, obb, out item, out item2, out item3));
						list2.Add(item);
						list3.Add(item2);
						list4.Add(plane);
						list5.Add(item3);
					}
					job.Complete();
					job = default(JobHandle);
					for (int k = 0; k < list2.Count; k++)
					{
						global::GamePhysics.VerifyRays(list3[k], list2[k].AsArray(), 10, default(ReadOnlySpan<global::BaseEntity>));
						job = JobHandle.CombineDependencies(job, global::GamePhysics.SortDeferred(list3[k], list2[k].Length, 10, default(JobHandle)));
					}
					job.Complete();
					for (int l = 0; l < list2.Count; l++)
					{
						this.dragByDirectionOfTravel[l] = this.GetDragFromHits(list2[l].AsArray(), list3[l], list4[l], list5[l]);
						list2[l].Dispose();
						list3[l].Dispose();
					}
					Pool.FreeUnmanaged<global::BoatBuildingBlock>(ref list);
					Pool.FreeUnmanaged<NativeList<RaycastCommand>>(ref list2);
					Pool.FreeUnmanaged<NativeArray<RaycastHit>>(ref list3);
					Pool.FreeUnmanaged<Plane>(ref list4);
					Pool.FreeUnmanaged<float>(ref list5);
				}
			}
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x001A6D34 File Offset: 0x001A4F34
		private JobHandle SchedulePlaneProjection(Plane plane, Vector3 planePoint, OBB worldBounds, out NativeList<RaycastCommand> commands, out NativeArray<RaycastHit> hits, out float step)
		{
			JobHandle jobHandle;
			using (TimeWarning.New("SchedulePlaneProjection", 0))
			{
				Vector3 normal = plane.normal;
				Vector3 normalized = Vector3.Cross(Vector3.up, normal).normalized;
				float num = float.MaxValue;
				float num2 = float.MinValue;
				for (int i = -1; i <= 1; i += 2)
				{
					for (int j = -1; j <= 1; j += 2)
					{
						for (int k = -1; k <= 1; k += 2)
						{
							Vector3 point = Vector3.Scale(new Vector3((float)i, (float)j, (float)k), worldBounds.extents);
							float num3 = Vector3.Dot(worldBounds.position + worldBounds.rotation * point - worldBounds.position, normalized);
							if (num3 < num)
							{
								num = num3;
							}
							if (num3 > num2)
							{
								num2 = num3;
							}
						}
					}
				}
				commands = new NativeList<RaycastCommand>(16, Allocator.TempJob);
				QueryParameters queryParameters = new QueryParameters(134217728, false, QueryTriggerInteraction.UseGlobal, false);
				float num4 = num2 - num;
				step = num4 / 16f;
				for (float num5 = num; num5 <= num2; num5 += step)
				{
					RaycastCommand raycastCommand = new RaycastCommand(planePoint + normalized * num5, normal, queryParameters, 100f);
					commands.Add(raycastCommand);
				}
				hits = new NativeArray<RaycastHit>(commands.Length * 10, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				NativeArray<RaycastCommand> commands2 = commands;
				NativeArray<RaycastHit> results = hits;
				int minCommandsPerJob = 4;
				int maxHits = 10;
				jobHandle = default(JobHandle);
				jobHandle = RaycastCommand.ScheduleBatch(commands2, results, minCommandsPerJob, maxHits, jobHandle);
			}
			return jobHandle;
		}

		// Token: 0x06004790 RID: 18320 RVA: 0x001A6ED8 File Offset: 0x001A50D8
		private float GetDragFromHits(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> hits, Plane plane, float step)
		{
			float result;
			using (TimeWarning.New("GetDragFromHits", 0))
			{
				float num = 0f;
				for (int i = 0; i < commands.Length; i++)
				{
					int num2 = i * 10;
					for (int j = num2; j < num2 + 10; j++)
					{
						RaycastHit hit = hits[j];
						global::BoatBuildingBlock boatBuildingBlock = hit.GetEntity() as global::BoatBuildingBlock;
						if (boatBuildingBlock != null && boatBuildingBlock.Hull)
						{
							float num3 = Vector3.Dot(hit.normal, -plane.normal) * step;
							num += num3;
							break;
						}
					}
				}
				num = Mathf.Lerp(0.8f, 1.5f, Mathf.InverseLerp(5f, 20f, num));
				result = num;
			}
			return result;
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x001A6FAC File Offset: 0x001A51AC
		public float GetDrag(Transform t, Rigidbody r)
		{
			if (this.dragByDirectionOfTravel == null)
			{
				return 1f;
			}
			Matrix4x4 localToWorldMatrix = t.localToWorldMatrix;
			Vector3 from = localToWorldMatrix.MultiplyVector(Vector3.forward);
			Vector3 axis = localToWorldMatrix.MultiplyVector(Vector3.up);
			Vector3 velocity = r.velocity;
			float num = Vector3.SignedAngle(from, velocity, axis);
			if (num < 0f)
			{
				num += 360f;
			}
			int num2 = Mathf.FloorToInt(num / (float)this.directionIncrements) % this.dragByDirectionOfTravel.Length;
			int num3 = Mathf.CeilToInt(num / (float)this.directionIncrements) % this.dragByDirectionOfTravel.Length;
			bool flag = num2 > num3;
			float t2 = Mathf.InverseLerp((float)(num2 * this.directionIncrements), (float)(num3 * this.directionIncrements) + (flag ? 360f : 0f), num);
			return Mathf.Lerp(this.dragByDirectionOfTravel[num2], this.dragByDirectionOfTravel[num3], t2);
		}

		// Token: 0x06004792 RID: 18322 RVA: 0x001A7088 File Offset: 0x001A5288
		public void BuildDragDebugTextTable(TextTable table)
		{
			table.AddColumn("Angle");
			table.AddColumn("Drag");
			for (int i = 0; i < this.dragByDirectionOfTravel.Length; i++)
			{
				int num = i * this.directionIncrements;
				float num2 = this.dragByDirectionOfTravel[i];
				table.AddRow(new string[]
				{
					num.ToString(),
					num2.ToString()
				});
			}
		}

		// Token: 0x040033EF RID: 13295
		public float[] dragByDirectionOfTravel;

		// Token: 0x040033F0 RID: 13296
		public int directionIncrements;

		// Token: 0x040033F1 RID: 13297
		public global::PlayerBoat boat;

		// Token: 0x040033F2 RID: 13298
		private const int substeps = 16;

		// Token: 0x040033F3 RID: 13299
		private const int hitsPerRay = 10;
	}
}
