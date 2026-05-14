using System;
using System.Collections.Generic;
using ConVar;
using Rust.Ai;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004FC RID: 1276
public class BaseNavigator : global::BaseMonoBehaviour
{
	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x06003C1E RID: 15390 RVA: 0x0017045C File Offset: 0x0016E65C
	// (set) Token: 0x06003C1F RID: 15391 RVA: 0x00170464 File Offset: 0x0016E664
	public global::AIMovePointPath Path { get; set; }

	// Token: 0x1700044A RID: 1098
	// (get) Token: 0x06003C20 RID: 15392 RVA: 0x00170470 File Offset: 0x0016E670
	// (set) Token: 0x06003C21 RID: 15393 RVA: 0x00170478 File Offset: 0x0016E678
	public global::BasePath AStarGraph { get; set; }

	// Token: 0x06003C22 RID: 15394 RVA: 0x00170484 File Offset: 0x0016E684
	public int TopologyPreference()
	{
		return (int)this.topologyPreference;
	}

	// Token: 0x06003C23 RID: 15395 RVA: 0x0017048C File Offset: 0x0016E68C
	public int TopologyPrevent()
	{
		return (int)this.topologyPrevent;
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x00170494 File Offset: 0x0016E694
	public int BiomeRequirement()
	{
		return (int)this.biomeRequirement;
	}

	// Token: 0x1700044B RID: 1099
	// (get) Token: 0x06003C25 RID: 15397 RVA: 0x0017049C File Offset: 0x0016E69C
	// (set) Token: 0x06003C26 RID: 15398 RVA: 0x001704A4 File Offset: 0x0016E6A4
	public NavMeshAgent Agent { get; private set; }

	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x06003C27 RID: 15399 RVA: 0x001704B0 File Offset: 0x0016E6B0
	// (set) Token: 0x06003C28 RID: 15400 RVA: 0x001704B8 File Offset: 0x0016E6B8
	public global::BaseCombatEntity BaseEntity { get; private set; }

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x06003C29 RID: 15401 RVA: 0x001704C4 File Offset: 0x0016E6C4
	// (set) Token: 0x06003C2A RID: 15402 RVA: 0x001704CC File Offset: 0x0016E6CC
	public Vector3 Destination { get; set; }

	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x06003C2B RID: 15403 RVA: 0x001704D8 File Offset: 0x0016E6D8
	public virtual bool IsOnNavMeshLink
	{
		get
		{
			return this.Agent.enabled && this.Agent.isOnOffMeshLink;
		}
	}

	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x06003C2C RID: 15404 RVA: 0x001704F4 File Offset: 0x0016E6F4
	public bool Moving
	{
		get
		{
			return this.CurrentNavigationType > global::BaseNavigator.NavigationType.None;
		}
	}

	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x06003C2D RID: 15405 RVA: 0x00170500 File Offset: 0x0016E700
	// (set) Token: 0x06003C2E RID: 15406 RVA: 0x00170508 File Offset: 0x0016E708
	public global::BaseNavigator.NavigationType CurrentNavigationType { get; private set; }

	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x06003C2F RID: 15407 RVA: 0x00170514 File Offset: 0x0016E714
	// (set) Token: 0x06003C30 RID: 15408 RVA: 0x0017051C File Offset: 0x0016E71C
	public global::BaseNavigator.NavigationType LastUsedNavigationType { get; private set; }

	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x06003C31 RID: 15409 RVA: 0x00170528 File Offset: 0x0016E728
	// (set) Token: 0x06003C32 RID: 15410 RVA: 0x00170530 File Offset: 0x0016E730
	[HideInInspector]
	public bool StuckOffNavmesh { get; private set; }

	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x06003C33 RID: 15411 RVA: 0x0017053C File Offset: 0x0016E73C
	public virtual bool HasPath
	{
		get
		{
			return !(this.Agent == null) && ((this.Agent.enabled && this.Agent.hasPath) || this.currentAStarPath != null);
		}
	}

	// Token: 0x17000454 RID: 1108
	// (get) Token: 0x06003C34 RID: 15412 RVA: 0x00170578 File Offset: 0x0016E778
	public global::BaseEntity FacingDirectionEntity
	{
		get
		{
			return this.facingDirectionEntity;
		}
	}

	// Token: 0x06003C35 RID: 15413 RVA: 0x00170580 File Offset: 0x0016E780
	public virtual void Init(global::BaseCombatEntity entity, NavMeshAgent agent)
	{
		this.defaultAreaMask = 1 << NavMesh.GetAreaFromName(this.DefaultArea);
		this.BaseEntity = entity;
		this.Agent = agent;
		if (this.Agent != null)
		{
			this.Agent.acceleration = this.Acceleration;
			this.Agent.angularSpeed = this.TurnSpeed;
		}
		this.navMeshQueryFilter = default(NavMeshQueryFilter);
		this.navMeshQueryFilter.agentTypeID = this.Agent.agentTypeID;
		this.navMeshQueryFilter.areaMask = this.defaultAreaMask;
		this.path = new NavMeshPath();
		this.SetCurrentNavigationType(global::BaseNavigator.NavigationType.None);
	}

	// Token: 0x06003C36 RID: 15414 RVA: 0x00170628 File Offset: 0x0016E828
	public void SetNavMeshEnabled(bool flag)
	{
		if (this.Agent == null)
		{
			return;
		}
		if (this.Agent.enabled == flag)
		{
			return;
		}
		if (Rust.Ai.AiManager.nav_disable)
		{
			this.Agent.enabled = false;
			return;
		}
		if (this.Agent.enabled)
		{
			if (flag)
			{
				if (this.Agent.isOnNavMesh)
				{
					this.Agent.isStopped = false;
				}
			}
			else if (this.Agent.isOnNavMesh)
			{
				this.Agent.isStopped = true;
			}
		}
		this.Agent.enabled = flag;
		if (flag)
		{
			if (!this.CanEnableNavMeshNavigation())
			{
				return;
			}
			this.PlaceOnNavMesh(2f);
		}
	}

	// Token: 0x06003C37 RID: 15415 RVA: 0x001706D0 File Offset: 0x0016E8D0
	protected virtual bool CanEnableNavMeshNavigation()
	{
		return this.CanUseNavMesh;
	}

	// Token: 0x06003C38 RID: 15416 RVA: 0x001706E0 File Offset: 0x0016E8E0
	protected virtual bool CanUpdateMovement()
	{
		return !(this.BaseEntity != null) || this.BaseEntity.IsAlive();
	}

	// Token: 0x06003C39 RID: 15417 RVA: 0x00170700 File Offset: 0x0016E900
	public void ForceToGround()
	{
		base.CancelInvoke(new Action(this.DelayedForceToGround));
		base.Invoke(new Action(this.DelayedForceToGround), 0.5f);
	}

	// Token: 0x06003C3A RID: 15418 RVA: 0x0017072C File Offset: 0x0016E92C
	private void DelayedForceToGround()
	{
		int layerMask = 10551296;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(base.transform.position + Vector3.up * 0.5f, Vector3.down, out raycastHit, 1000f, layerMask))
		{
			this.BaseEntity.ServerPosition = raycastHit.point;
		}
	}

	// Token: 0x06003C3B RID: 15419 RVA: 0x00170784 File Offset: 0x0016E984
	public bool PlaceOnNavMesh(float yOffset)
	{
		if (this.Agent.isOnNavMesh)
		{
			return true;
		}
		bool flag = false;
		float maxRange = this.IsSwimming() ? 30f : 6f;
		Vector3 position;
		if (this.GetNearestNavmeshPosition(base.transform.position + Vector3.one * yOffset, out position, maxRange))
		{
			flag = this.Warp(position);
			if (flag)
			{
				this.OnPlacedOnNavmesh();
			}
		}
		if (!flag)
		{
			this.StuckOffNavmesh = true;
			this.OnFailedToPlaceOnNavmesh();
		}
		return flag;
	}

	// Token: 0x06003C3C RID: 15420 RVA: 0x00170800 File Offset: 0x0016EA00
	public virtual void OnPlacedOnNavmesh()
	{
	}

	// Token: 0x06003C3D RID: 15421 RVA: 0x00170804 File Offset: 0x0016EA04
	public virtual void OnFailedToPlaceOnNavmesh()
	{
	}

	// Token: 0x06003C3E RID: 15422 RVA: 0x00170808 File Offset: 0x0016EA08
	public bool Warp(Vector3 position)
	{
		this.Agent.Warp(position);
		this.Agent.enabled = true;
		base.transform.position = position;
		if (!this.Agent.isOnNavMesh)
		{
			Debug.LogWarning("Agent still not on navmesh after a warp. No navmesh areas matching agent type? Agent type: " + this.Agent.agentTypeID.ToString(), base.gameObject);
			this.StuckOffNavmesh = true;
			return false;
		}
		this.StuckOffNavmesh = false;
		return true;
	}

	// Token: 0x06003C3F RID: 15423 RVA: 0x00170880 File Offset: 0x0016EA80
	public bool GetNearestNavmeshPosition(Vector3 target, out Vector3 position, float maxRange)
	{
		position = base.transform.position;
		bool result = true;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(target, out navMeshHit, maxRange, this.defaultAreaMask))
		{
			position = navMeshHit.position;
		}
		else
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06003C40 RID: 15424 RVA: 0x001708C4 File Offset: 0x0016EAC4
	public bool SetBaseDestination(Vector3 pos, float speedFraction)
	{
		if (!ConVar.AI.move)
		{
			return false;
		}
		if (!ConVar.AI.navthink)
		{
			return false;
		}
		this.paused = false;
		this.currentSpeedFraction = speedFraction;
		if (this.ReachedPosition(pos))
		{
			return true;
		}
		this.Destination = pos;
		this.SetCurrentNavigationType(global::BaseNavigator.NavigationType.Base);
		return true;
	}

	// Token: 0x06003C41 RID: 15425 RVA: 0x00170900 File Offset: 0x0016EB00
	public bool SetDestination(global::BasePath path, global::IAIPathNode newTargetNode, float speedFraction)
	{
		if (!ConVar.AI.move)
		{
			return false;
		}
		if (!ConVar.AI.navthink)
		{
			return false;
		}
		this.paused = false;
		if (!this.CanUseAStar)
		{
			return false;
		}
		if (newTargetNode == this.targetNode && this.HasPath)
		{
			return true;
		}
		if (this.ReachedPosition(newTargetNode.Position))
		{
			return true;
		}
		global::IAIPathNode closestToPoint = path.GetClosestToPoint(base.transform.position);
		if (closestToPoint == null || !closestToPoint.IsValid())
		{
			return false;
		}
		float num;
		if (Rust.Ai.AStarPath.FindPath(closestToPoint, newTargetNode, out this.currentAStarPath, out num))
		{
			this.currentSpeedFraction = speedFraction;
			this.targetNode = newTargetNode;
			this.SetCurrentNavigationType(global::BaseNavigator.NavigationType.AStar);
			this.Destination = newTargetNode.Position;
			return true;
		}
		return false;
	}

	// Token: 0x06003C42 RID: 15426 RVA: 0x001709A8 File Offset: 0x0016EBA8
	public bool SetDestination(Vector3 pos, global::BaseNavigator.NavigationSpeed speed, float updateInterval = 0f, float navmeshSampleDistance = 0f)
	{
		return this.SetDestination(pos, this.GetSpeedFraction(speed), updateInterval, navmeshSampleDistance);
	}

	// Token: 0x06003C43 RID: 15427 RVA: 0x001709BC File Offset: 0x0016EBBC
	public virtual bool SetCustomDestination(Vector3 pos, float speedFraction = 1f, float updateInterval = 0f)
	{
		if (!ConVar.AI.move)
		{
			return false;
		}
		if (!ConVar.AI.navthink)
		{
			return false;
		}
		if (!this.CanUseCustomNav)
		{
			return false;
		}
		this.paused = false;
		if (this.ReachedPosition(pos))
		{
			return true;
		}
		this.currentSpeedFraction = speedFraction;
		this.SetCurrentNavigationType(global::BaseNavigator.NavigationType.Custom);
		return true;
	}

	// Token: 0x06003C44 RID: 15428 RVA: 0x001709FC File Offset: 0x0016EBFC
	public bool SetDestination(Vector3 pos, float speedFraction = 1f, float updateInterval = 0f, float navmeshSampleDistance = 0f)
	{
		if (!ConVar.AI.move)
		{
			return false;
		}
		if (!ConVar.AI.navthink)
		{
			return false;
		}
		if (updateInterval > 0f && !this.UpdateIntervalElapsed(updateInterval))
		{
			return true;
		}
		this.lastSetDestinationTime = UnityEngine.Time.time;
		this.paused = false;
		this.currentSpeedFraction = speedFraction;
		if (this.ReachedPosition(pos))
		{
			return true;
		}
		global::BaseNavigator.NavigationType navigationType = global::BaseNavigator.NavigationType.NavMesh;
		if (this.CanUseBaseNav && this.CanUseNavMesh)
		{
			Vector3 position;
			global::BaseNavigator.NavigationType navigationType2 = this.DetermineNavigationType(base.transform.position, out position);
			Vector3 vector;
			global::BaseNavigator.NavigationType navigationType3 = this.DetermineNavigationType(pos, out vector);
			if (navigationType3 == global::BaseNavigator.NavigationType.NavMesh && navigationType2 == global::BaseNavigator.NavigationType.NavMesh && (this.CurrentNavigationType == global::BaseNavigator.NavigationType.None || this.CurrentNavigationType == global::BaseNavigator.NavigationType.Base))
			{
				this.Warp(position);
			}
			if (navigationType3 == global::BaseNavigator.NavigationType.Base && navigationType2 != global::BaseNavigator.NavigationType.Base)
			{
				global::BasePet basePet = this.BaseEntity as global::BasePet;
				if (basePet != null)
				{
					global::BasePlayer basePlayer = basePet.Brain.Events.Memory.Entity.Get(5) as global::BasePlayer;
					if (basePlayer != null)
					{
						global::BuildingPrivlidge buildingPrivilege = basePlayer.GetBuildingPrivilege(new OBB(pos, base.transform.rotation, this.BaseEntity.bounds));
						if (buildingPrivilege != null && !buildingPrivilege.IsAuthed(basePlayer) && buildingPrivilege.AnyAuthed())
						{
							return false;
						}
					}
				}
			}
			if (navigationType3 == global::BaseNavigator.NavigationType.Base)
			{
				if (navigationType2 != global::BaseNavigator.NavigationType.Base)
				{
					if (Vector3.Distance(this.BaseEntity.ServerPosition, pos) <= 10f && Mathf.Abs(this.BaseEntity.ServerPosition.y - pos.y) <= 3f)
					{
						navigationType = global::BaseNavigator.NavigationType.Base;
					}
					else
					{
						navigationType = global::BaseNavigator.NavigationType.NavMesh;
					}
				}
				else
				{
					navigationType = global::BaseNavigator.NavigationType.Base;
				}
			}
			else if (navigationType3 == global::BaseNavigator.NavigationType.NavMesh)
			{
				if (navigationType2 != global::BaseNavigator.NavigationType.NavMesh)
				{
					navigationType = global::BaseNavigator.NavigationType.Base;
				}
				else
				{
					navigationType = global::BaseNavigator.NavigationType.NavMesh;
				}
			}
		}
		else
		{
			navigationType = (this.CanUseNavMesh ? global::BaseNavigator.NavigationType.NavMesh : global::BaseNavigator.NavigationType.AStar);
		}
		if (navigationType == global::BaseNavigator.NavigationType.Base)
		{
			return this.SetBaseDestination(pos, speedFraction);
		}
		if (navigationType == global::BaseNavigator.NavigationType.AStar)
		{
			if (this.AStarGraph != null)
			{
				return this.SetDestination(this.AStarGraph, this.AStarGraph.GetClosestToPoint(pos), speedFraction);
			}
			return this.CanUseCustomNav && this.SetCustomDestination(pos, speedFraction, updateInterval);
		}
		else
		{
			if (Rust.Ai.AiManager.nav_disable)
			{
				return false;
			}
			if (navmeshSampleDistance > 0f && ConVar.AI.setdestinationsamplenavmesh)
			{
				NavMeshHit navMeshHit;
				if (!NavMesh.SamplePosition(pos, out navMeshHit, navmeshSampleDistance, this.defaultAreaMask))
				{
					return false;
				}
				pos = navMeshHit.position;
			}
			this.SetCurrentNavigationType(global::BaseNavigator.NavigationType.NavMesh);
			if (!this.Agent.isOnNavMesh)
			{
				return false;
			}
			if (!this.Agent.isActiveAndEnabled)
			{
				return false;
			}
			this.Destination = pos;
			bool flag;
			if (ConVar.AI.usecalculatepath)
			{
				flag = NavMesh.CalculatePath(base.transform.position, this.Destination, this.navMeshQueryFilter, this.path);
				if (flag)
				{
					this.Agent.SetPath(this.path);
				}
				else if (ConVar.AI.usesetdestinationfallback)
				{
					flag = this.Agent.SetDestination(this.Destination);
				}
			}
			else
			{
				flag = this.Agent.SetDestination(this.Destination);
			}
			if (flag && this.SpeedBasedAvoidancePriority)
			{
				this.Agent.avoidancePriority = UnityEngine.Random.Range(0, 21) + Mathf.FloorToInt(speedFraction * 80f);
			}
			return flag;
		}
	}

	// Token: 0x06003C45 RID: 15429 RVA: 0x00170CF8 File Offset: 0x0016EEF8
	private global::BaseNavigator.NavigationType DetermineNavigationType(Vector3 location, out Vector3 navMeshPos)
	{
		navMeshPos = location;
		int layerMask = 2097152;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(location + Vector3.up * global::BaseNavigator.navTypeHeightOffset, Vector3.down, out raycastHit, global::BaseNavigator.navTypeDistance, layerMask))
		{
			return global::BaseNavigator.NavigationType.Base;
		}
		Vector3 vector;
		global::BaseNavigator.NavigationType result = this.GetNearestNavmeshPosition(location + Vector3.up * global::BaseNavigator.navTypeHeightOffset, out vector, global::BaseNavigator.navTypeDistance) ? global::BaseNavigator.NavigationType.NavMesh : global::BaseNavigator.NavigationType.Base;
		navMeshPos = vector;
		return result;
	}

	// Token: 0x06003C46 RID: 15430 RVA: 0x00170D6C File Offset: 0x0016EF6C
	public void SetCurrentSpeed(global::BaseNavigator.NavigationSpeed speed)
	{
		this.currentSpeedFraction = this.GetSpeedFraction(speed);
	}

	// Token: 0x06003C47 RID: 15431 RVA: 0x00170D7C File Offset: 0x0016EF7C
	public bool UpdateIntervalElapsed(float updateInterval)
	{
		return updateInterval <= 0f || UnityEngine.Time.time - this.lastSetDestinationTime >= updateInterval;
	}

	// Token: 0x06003C48 RID: 15432 RVA: 0x00170D9C File Offset: 0x0016EF9C
	public float GetSpeedFraction(global::BaseNavigator.NavigationSpeed speed)
	{
		switch (speed)
		{
		case global::BaseNavigator.NavigationSpeed.Slowest:
			return this.SlowestSpeedFraction;
		case global::BaseNavigator.NavigationSpeed.Slow:
			return this.SlowSpeedFraction;
		case global::BaseNavigator.NavigationSpeed.Normal:
			return this.NormalSpeedFraction;
		case global::BaseNavigator.NavigationSpeed.Fast:
			return this.FastSpeedFraction;
		default:
			return 1f;
		}
	}

	// Token: 0x06003C49 RID: 15433 RVA: 0x00170DD8 File Offset: 0x0016EFD8
	public void SetCurrentNavigationType(global::BaseNavigator.NavigationType navType)
	{
		if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.None)
		{
			this.stuckCheckPosition = base.transform.position;
			this.stuckTimer = 0f;
		}
		this.CurrentNavigationType = navType;
		if (this.CurrentNavigationType != global::BaseNavigator.NavigationType.None)
		{
			this.LastUsedNavigationType = this.CurrentNavigationType;
		}
		if (navType == global::BaseNavigator.NavigationType.None)
		{
			this.stuckTimer = 0f;
			return;
		}
		if (navType != global::BaseNavigator.NavigationType.NavMesh)
		{
			return;
		}
		this.SetNavMeshEnabled(true);
	}

	// Token: 0x06003C4A RID: 15434 RVA: 0x00170E40 File Offset: 0x0016F040
	public void Pause()
	{
		if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.None)
		{
			return;
		}
		this.Stop();
		this.paused = true;
	}

	// Token: 0x06003C4B RID: 15435 RVA: 0x00170E58 File Offset: 0x0016F058
	public void Resume()
	{
		if (!this.paused)
		{
			return;
		}
		this.SetDestination(this.Destination, this.currentSpeedFraction, 0f, 0f);
		this.paused = false;
	}

	// Token: 0x06003C4C RID: 15436 RVA: 0x00170E88 File Offset: 0x0016F088
	public void Stop()
	{
		switch (this.CurrentNavigationType)
		{
		case global::BaseNavigator.NavigationType.NavMesh:
			this.StopNavMesh();
			break;
		case global::BaseNavigator.NavigationType.AStar:
			this.StopAStar();
			break;
		case global::BaseNavigator.NavigationType.Custom:
			this.StopCustom();
			break;
		}
		this.SetCurrentNavigationType(global::BaseNavigator.NavigationType.None);
		this.paused = false;
	}

	// Token: 0x06003C4D RID: 15437 RVA: 0x00170ED8 File Offset: 0x0016F0D8
	private void StopNavMesh()
	{
		this.SetNavMeshEnabled(false);
	}

	// Token: 0x06003C4E RID: 15438 RVA: 0x00170EE4 File Offset: 0x0016F0E4
	private void StopAStar()
	{
		this.currentAStarPath = null;
		this.targetNode = null;
	}

	// Token: 0x06003C4F RID: 15439 RVA: 0x00170EF4 File Offset: 0x0016F0F4
	protected virtual void StopCustom()
	{
	}

	// Token: 0x06003C50 RID: 15440 RVA: 0x00170EF8 File Offset: 0x0016F0F8
	public void Think(float delta)
	{
		if (!ConVar.AI.move)
		{
			return;
		}
		if (!ConVar.AI.navthink)
		{
			return;
		}
		if (this.BaseEntity == null)
		{
			return;
		}
		this.UpdateNavigation(delta);
	}

	// Token: 0x06003C51 RID: 15441 RVA: 0x00170F20 File Offset: 0x0016F120
	public void UpdateNavigation(float delta)
	{
		this.UpdateMovement(delta);
	}

	// Token: 0x06003C52 RID: 15442 RVA: 0x00170F2C File Offset: 0x0016F12C
	private void UpdateMovement(float delta)
	{
		if (!ConVar.AI.move)
		{
			return;
		}
		if (!this.CanUpdateMovement())
		{
			return;
		}
		Vector3 moveToPosition = base.transform.position;
		if (this.TriggerStuckEvent)
		{
			this.stuckTimer += delta;
			if (this.CurrentNavigationType != global::BaseNavigator.NavigationType.None && this.stuckTimer >= global::BaseNavigator.stuckTriggerDuration)
			{
				if (Vector3.Distance(base.transform.position, this.stuckCheckPosition) <= this.StuckDistance)
				{
					this.OnStuck();
				}
				this.stuckTimer = 0f;
				this.stuckCheckPosition = base.transform.position;
			}
		}
		if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.Base)
		{
			moveToPosition = this.Destination;
		}
		else if (this.IsOnNavMeshLink)
		{
			this.HandleNavMeshLinkTraversal(delta, ref moveToPosition);
		}
		else if (this.HasPath)
		{
			moveToPosition = this.GetNextPathPosition();
		}
		else if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.Custom)
		{
			moveToPosition = this.Destination;
		}
		if (!this.ValidateNextPosition(ref moveToPosition))
		{
			return;
		}
		bool swimming = this.IsSwimming();
		this.UpdateSpeed(delta, swimming);
		this.UpdatePositionAndRotation(moveToPosition, delta);
	}

	// Token: 0x06003C53 RID: 15443 RVA: 0x0017102C File Offset: 0x0016F22C
	public virtual void OnStuck()
	{
		global::BasePet basePet = this.BaseEntity as global::BasePet;
		if (basePet != null && basePet.Brain != null)
		{
			basePet.Brain.LoadDefaultAIDesign();
		}
	}

	// Token: 0x06003C54 RID: 15444 RVA: 0x00171068 File Offset: 0x0016F268
	public virtual bool IsSwimming()
	{
		return false;
	}

	// Token: 0x06003C55 RID: 15445 RVA: 0x0017106C File Offset: 0x0016F26C
	private Vector3 GetNextPathPosition()
	{
		if (this.currentAStarPath == null || this.currentAStarPath.Count <= 0)
		{
			return this.Agent.nextPosition;
		}
		global::IAIPathNode iaipathNode = this.currentAStarPath.Peek();
		if (iaipathNode == null || !iaipathNode.IsValid())
		{
			return base.transform.position;
		}
		return iaipathNode.Position;
	}

	// Token: 0x06003C56 RID: 15446 RVA: 0x001710C4 File Offset: 0x0016F2C4
	private bool ValidateNextPosition(ref Vector3 moveToPosition)
	{
		bool flag = global::ValidBounds.Test(this.BaseEntity, moveToPosition);
		if (this.BaseEntity != null && !flag && base.transform != null && !this.BaseEntity.IsDestroyed)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Invalid NavAgent Position: ",
				(this != null) ? this.ToString() : null,
				" ",
				moveToPosition.ToString(),
				" (destroying)"
			}));
			this.BaseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			return false;
		}
		return true;
	}

	// Token: 0x06003C57 RID: 15447 RVA: 0x00171168 File Offset: 0x0016F368
	private void UpdateSpeed(float delta, bool swimming)
	{
		float num = this.GetTargetSpeed();
		if (this.LowHealthSpeedReductionTriggerFraction > 0f && this.BaseEntity.healthFraction <= this.LowHealthSpeedReductionTriggerFraction)
		{
			num = Mathf.Min(num, this.Speed * this.LowHealthMaxSpeedFraction);
		}
		this.Agent.speed = num * (swimming ? this.SwimmingSpeedMultiplier : 1f);
	}

	// Token: 0x06003C58 RID: 15448 RVA: 0x001711D0 File Offset: 0x0016F3D0
	protected virtual float GetTargetSpeed()
	{
		return this.Speed * this.currentSpeedFraction;
	}

	// Token: 0x06003C59 RID: 15449 RVA: 0x001711E0 File Offset: 0x0016F3E0
	protected virtual void UpdatePositionAndRotation(Vector3 moveToPosition, float delta)
	{
		if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.AStar && this.currentAStarPath != null && this.currentAStarPath.Count > 0)
		{
			base.transform.position = Vector3.MoveTowards(base.transform.position, moveToPosition, this.Agent.speed * delta);
			this.BaseEntity.ServerPosition = base.transform.localPosition;
			if (this.ReachedPosition(moveToPosition))
			{
				this.currentAStarPath.Pop();
				if (this.currentAStarPath.Count == 0)
				{
					this.Stop();
					return;
				}
				moveToPosition = this.currentAStarPath.Peek().Position;
			}
		}
		if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.NavMesh)
		{
			if (this.ReachedPosition(this.Agent.destination))
			{
				this.Stop();
			}
			if (this.BaseEntity != null)
			{
				this.BaseEntity.ServerPosition = moveToPosition;
			}
		}
		if (this.CurrentNavigationType == global::BaseNavigator.NavigationType.Base)
		{
			this.frameCount++;
			this.accumDelta += delta;
			if (this.frameCount < global::BaseNavigator.baseNavMovementFrameInterval)
			{
				return;
			}
			this.frameCount = 0;
			delta = this.accumDelta;
			this.accumDelta = 0f;
			int layerMask = 10551552;
			Vector3 a = Vector3Ex.Direction2D(this.Destination, this.BaseEntity.ServerPosition);
			Vector3 a2 = this.BaseEntity.ServerPosition + a * delta * this.Agent.speed;
			Vector3 vector = this.BaseEntity.ServerPosition + Vector3.up * global::BaseNavigator.maxStepUpDistance;
			Vector3 direction = Vector3Ex.Direction(a2 + Vector3.up * global::BaseNavigator.maxStepUpDistance, this.BaseEntity.ServerPosition + Vector3.up * global::BaseNavigator.maxStepUpDistance);
			float maxDistance = Vector3.Distance(vector, a2 + Vector3.up * global::BaseNavigator.maxStepUpDistance) + 0.25f;
			RaycastHit raycastHit;
			if (UnityEngine.Physics.Raycast(vector, direction, out raycastHit, maxDistance, layerMask))
			{
				return;
			}
			if (!UnityEngine.Physics.SphereCast(a2 + Vector3.up * (global::BaseNavigator.maxStepUpDistance + 0.3f), 0.25f, Vector3.down, out raycastHit, 10f, layerMask))
			{
				return;
			}
			Vector3 point = raycastHit.point;
			if (point.y - this.BaseEntity.ServerPosition.y > global::BaseNavigator.maxStepUpDistance)
			{
				return;
			}
			this.BaseEntity.ServerPosition = point;
			if (this.ReachedPosition(moveToPosition))
			{
				this.Stop();
			}
		}
		if (this.overrideFacingDirectionMode != global::BaseNavigator.OverrideFacingDirectionMode.None)
		{
			this.ApplyFacingDirectionOverride();
		}
	}

	// Token: 0x06003C5A RID: 15450 RVA: 0x00171474 File Offset: 0x0016F674
	public virtual void ApplyFacingDirectionOverride()
	{
	}

	// Token: 0x06003C5B RID: 15451 RVA: 0x00171478 File Offset: 0x0016F678
	public void SetFacingDirectionEntity(global::BaseEntity entity)
	{
		this.overrideFacingDirectionMode = global::BaseNavigator.OverrideFacingDirectionMode.Entity;
		this.facingDirectionEntity = entity;
	}

	// Token: 0x06003C5C RID: 15452 RVA: 0x00171488 File Offset: 0x0016F688
	public void SetFacingDirectionOverride(Vector3 direction)
	{
		this.overrideFacingDirectionMode = global::BaseNavigator.OverrideFacingDirectionMode.Direction;
		this.overrideFacingDirection = true;
		this.facingDirectionOverride = direction;
	}

	// Token: 0x06003C5D RID: 15453 RVA: 0x001714A0 File Offset: 0x0016F6A0
	public void ClearFacingDirectionOverride()
	{
		this.overrideFacingDirectionMode = global::BaseNavigator.OverrideFacingDirectionMode.None;
		this.overrideFacingDirection = false;
		this.facingDirectionEntity = null;
	}

	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x06003C5E RID: 15454 RVA: 0x001714B8 File Offset: 0x0016F6B8
	public bool IsOverridingFacingDirection
	{
		get
		{
			return this.overrideFacingDirectionMode > global::BaseNavigator.OverrideFacingDirectionMode.None;
		}
	}

	// Token: 0x17000456 RID: 1110
	// (get) Token: 0x06003C5F RID: 15455 RVA: 0x001714C4 File Offset: 0x0016F6C4
	public Vector3 FacingDirectionOverride
	{
		get
		{
			return this.facingDirectionOverride;
		}
	}

	// Token: 0x06003C60 RID: 15456 RVA: 0x001714CC File Offset: 0x0016F6CC
	protected bool ReachedPosition(Vector3 position)
	{
		return Vector3.Distance(position, base.transform.position) <= this.StoppingDistance;
	}

	// Token: 0x06003C61 RID: 15457 RVA: 0x001714EC File Offset: 0x0016F6EC
	private void HandleNavMeshLinkTraversal(float delta, ref Vector3 moveToPosition)
	{
		if (!this.traversingNavMeshLink)
		{
			this.HandleNavMeshLinkTraversalStart(delta);
		}
		this.HandleNavMeshLinkTraversalTick(delta, ref moveToPosition);
		if (this.IsNavMeshLinkTraversalComplete(delta, ref moveToPosition))
		{
			this.CompleteNavMeshLink();
		}
	}

	// Token: 0x06003C62 RID: 15458 RVA: 0x00171518 File Offset: 0x0016F718
	private bool HandleNavMeshLinkTraversalStart(float delta)
	{
		OffMeshLinkData currentOffMeshLinkData = this.Agent.currentOffMeshLinkData;
		if (!currentOffMeshLinkData.valid || !currentOffMeshLinkData.activated)
		{
			return false;
		}
		Vector3 normalized = (currentOffMeshLinkData.endPos - currentOffMeshLinkData.startPos).normalized;
		normalized.y = 0f;
		Vector3 desiredVelocity = this.Agent.desiredVelocity;
		desiredVelocity.y = 0f;
		if (Vector3.Dot(desiredVelocity, normalized) < 0.1f)
		{
			this.CompleteNavMeshLink();
			return false;
		}
		this.currentNavMeshLinkName = currentOffMeshLinkData.linkType.ToString();
		Vector3 a = (this.BaseEntity != null) ? this.BaseEntity.ServerPosition : base.transform.position;
		if ((a - currentOffMeshLinkData.startPos).sqrMagnitude > (a - currentOffMeshLinkData.endPos).sqrMagnitude)
		{
			this.currentNavMeshLinkEndPos = currentOffMeshLinkData.startPos;
		}
		else
		{
			this.currentNavMeshLinkEndPos = currentOffMeshLinkData.endPos;
		}
		this.traversingNavMeshLink = true;
		this.Agent.ActivateCurrentOffMeshLink(false);
		this.Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
		if (!(this.currentNavMeshLinkName == "OpenDoorLink") && !(this.currentNavMeshLinkName == "JumpRockLink"))
		{
			this.currentNavMeshLinkName == "JumpFoundationLink";
		}
		return true;
	}

	// Token: 0x06003C63 RID: 15459 RVA: 0x00171680 File Offset: 0x0016F880
	private void HandleNavMeshLinkTraversalTick(float delta, ref Vector3 moveToPosition)
	{
		if (this.currentNavMeshLinkName == "OpenDoorLink")
		{
			moveToPosition = Vector3.MoveTowards(moveToPosition, this.currentNavMeshLinkEndPos, this.Agent.speed * delta);
			return;
		}
		if (this.currentNavMeshLinkName == "JumpRockLink")
		{
			moveToPosition = Vector3.MoveTowards(moveToPosition, this.currentNavMeshLinkEndPos, this.Agent.speed * delta);
			return;
		}
		if (this.currentNavMeshLinkName == "JumpFoundationLink")
		{
			moveToPosition = Vector3.MoveTowards(moveToPosition, this.currentNavMeshLinkEndPos, this.Agent.speed * delta);
			return;
		}
		moveToPosition = Vector3.MoveTowards(moveToPosition, this.currentNavMeshLinkEndPos, this.Agent.speed * delta);
	}

	// Token: 0x06003C64 RID: 15460 RVA: 0x00171758 File Offset: 0x0016F958
	private bool IsNavMeshLinkTraversalComplete(float delta, ref Vector3 moveToPosition)
	{
		if ((moveToPosition - this.currentNavMeshLinkEndPos).sqrMagnitude < 0.01f)
		{
			moveToPosition = this.currentNavMeshLinkEndPos;
			this.traversingNavMeshLink = false;
			this.currentNavMeshLinkName = string.Empty;
			this.CompleteNavMeshLink();
			return true;
		}
		return false;
	}

	// Token: 0x06003C65 RID: 15461 RVA: 0x001717AC File Offset: 0x0016F9AC
	private void CompleteNavMeshLink()
	{
		this.Agent.ActivateCurrentOffMeshLink(true);
		this.Agent.CompleteOffMeshLink();
		this.Agent.isStopped = false;
		this.Agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
	}

	// Token: 0x06003C66 RID: 15462 RVA: 0x001717E0 File Offset: 0x0016F9E0
	public bool IsPositionATopologyPreference(Vector3 position)
	{
		if (global::TerrainMeta.TopologyMap != null)
		{
			int topology = global::TerrainMeta.TopologyMap.GetTopology(position);
			if ((this.TopologyPreference() & topology) != 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003C67 RID: 15463 RVA: 0x00171814 File Offset: 0x0016FA14
	public bool IsPositionPreventTopology(Vector3 position)
	{
		if (global::TerrainMeta.TopologyMap != null)
		{
			int topology = global::TerrainMeta.TopologyMap.GetTopology(position);
			if ((this.TopologyPrevent() & topology) != 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x00171848 File Offset: 0x0016FA48
	public bool IsPositionABiomePreference(Vector3 position)
	{
		if (!this.UseBiomePreference)
		{
			return true;
		}
		if (global::TerrainMeta.BiomeMap != null)
		{
			int num = (int)this.biomePreference;
			if ((global::TerrainMeta.BiomeMap.GetBiomeMaxType(position, -1) & num) != 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x00171888 File Offset: 0x0016FA88
	public bool IsPositionABiomeRequirement(Vector3 position)
	{
		if (this.biomeRequirement == (TerrainBiome.Enum)0)
		{
			return true;
		}
		if (global::TerrainMeta.BiomeMap != null)
		{
			int biomeMaxType = global::TerrainMeta.BiomeMap.GetBiomeMaxType(position, -1);
			if ((this.BiomeRequirement() & biomeMaxType) != 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003C6A RID: 15466 RVA: 0x001718C8 File Offset: 0x0016FAC8
	public bool IsAcceptableWaterDepth(Vector3 pos)
	{
		return global::WaterLevel.GetOverallWaterDepth(pos, true, false, null) <= this.MaxWaterDepth;
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x001718E0 File Offset: 0x0016FAE0
	public void SetBrakingEnabled(bool flag)
	{
		this.Agent.autoBraking = flag;
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x001718F0 File Offset: 0x0016FAF0
	public static int GetNavMeshAgentID(string name)
	{
		for (int i = 0; i < NavMesh.GetSettingsCount(); i++)
		{
			NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(i);
			if (name == NavMesh.GetSettingsNameFromID(settingsByIndex.agentTypeID))
			{
				return settingsByIndex.agentTypeID;
			}
		}
		return -1;
	}

	// Token: 0x040026FD RID: 9981
	[ServerVar(Help = "The max step-up height difference for pet base navigation")]
	public static float maxStepUpDistance = 1.7f;

	// Token: 0x040026FE RID: 9982
	[ServerVar(Help = "How many frames between base navigation movement updates")]
	public static int baseNavMovementFrameInterval = 2;

	// Token: 0x040026FF RID: 9983
	[ServerVar(Help = "How long we are not moving for before trigger the stuck event")]
	public static float stuckTriggerDuration = 10f;

	// Token: 0x04002700 RID: 9984
	[ServerVar]
	public static float navTypeHeightOffset = 0.5f;

	// Token: 0x04002701 RID: 9985
	[ServerVar]
	public static float navTypeDistance = 1f;

	// Token: 0x04002702 RID: 9986
	[Header("General")]
	public bool CanNavigateMounted;

	// Token: 0x04002703 RID: 9987
	public bool CanUseNavMesh = true;

	// Token: 0x04002704 RID: 9988
	public bool CanUseAStar = true;

	// Token: 0x04002705 RID: 9989
	public bool CanUseBaseNav;

	// Token: 0x04002706 RID: 9990
	public bool CanUseCustomNav;

	// Token: 0x04002707 RID: 9991
	public float StoppingDistance = 0.5f;

	// Token: 0x04002708 RID: 9992
	public string DefaultArea = "Walkable";

	// Token: 0x04002709 RID: 9993
	public bool CanPathFindToChaseTargetIfNoMovePoint;

	// Token: 0x0400270A RID: 9994
	public int PathFindChaseLOSAttemptCount = 5;

	// Token: 0x0400270B RID: 9995
	public float PathFindChaseLOSDistanceMultiplier = 1.5f;

	// Token: 0x0400270C RID: 9996
	[Header("Stuck Detection")]
	public bool TriggerStuckEvent;

	// Token: 0x0400270D RID: 9997
	public float StuckDistance = 1f;

	// Token: 0x0400270E RID: 9998
	[Header("Speed")]
	public float Speed = 5f;

	// Token: 0x0400270F RID: 9999
	public float Acceleration = 5f;

	// Token: 0x04002710 RID: 10000
	public float TurnSpeed = 10f;

	// Token: 0x04002711 RID: 10001
	public global::BaseNavigator.NavigationSpeed MoveTowardsSpeed = global::BaseNavigator.NavigationSpeed.Normal;

	// Token: 0x04002712 RID: 10002
	public bool FaceMoveTowardsTarget;

	// Token: 0x04002713 RID: 10003
	[Header("Speed Fractions")]
	public float SlowestSpeedFraction = 0.16f;

	// Token: 0x04002714 RID: 10004
	public float SlowSpeedFraction = 0.3f;

	// Token: 0x04002715 RID: 10005
	public float NormalSpeedFraction = 0.5f;

	// Token: 0x04002716 RID: 10006
	public float FastSpeedFraction = 1f;

	// Token: 0x04002717 RID: 10007
	public float LowHealthSpeedReductionTriggerFraction;

	// Token: 0x04002718 RID: 10008
	public float LowHealthMaxSpeedFraction = 0.5f;

	// Token: 0x04002719 RID: 10009
	public float SwimmingSpeedMultiplier = 0.25f;

	// Token: 0x0400271A RID: 10010
	[Header("AIPoint Usage")]
	public float BestMovementPointMaxDistance = 10f;

	// Token: 0x0400271B RID: 10011
	public float BestCoverPointMaxDistance = 20f;

	// Token: 0x0400271C RID: 10012
	public float BestRoamPointMaxDistance = 20f;

	// Token: 0x0400271D RID: 10013
	public float MaxRoamDistanceFromHome = -1f;

	// Token: 0x0400271E RID: 10014
	[Header("Misc")]
	public float FaceTargetChaseDistance = 10f;

	// Token: 0x0400271F RID: 10015
	public bool CanUseRandomMovePointIfNonFound;

	// Token: 0x04002720 RID: 10016
	public float MaxWaterDepth = 0.75f;

	// Token: 0x04002721 RID: 10017
	public bool SpeedBasedAvoidancePriority;

	// Token: 0x04002722 RID: 10018
	private NavMeshPath path;

	// Token: 0x04002723 RID: 10019
	private NavMeshQueryFilter navMeshQueryFilter;

	// Token: 0x04002726 RID: 10022
	private int defaultAreaMask;

	// Token: 0x04002727 RID: 10023
	[InspectorFlags]
	public TerrainBiome.Enum biomePreference = TerrainBiome.Enum.Tundra | TerrainBiome.Enum.Arctic;

	// Token: 0x04002728 RID: 10024
	public bool UseBiomePreference;

	// Token: 0x04002729 RID: 10025
	[InspectorFlags]
	public TerrainTopology.Enum topologyPreference = TerrainTopology.Enum.Forest | TerrainTopology.Enum.Forestside;

	// Token: 0x0400272A RID: 10026
	[InspectorFlags]
	public TerrainTopology.Enum topologyPrevent;

	// Token: 0x0400272B RID: 10027
	[InspectorFlags]
	public TerrainBiome.Enum biomeRequirement;

	// Token: 0x04002731 RID: 10033
	public float stuckTimer;

	// Token: 0x04002732 RID: 10034
	public Vector3 stuckCheckPosition;

	// Token: 0x04002734 RID: 10036
	protected bool traversingNavMeshLink;

	// Token: 0x04002735 RID: 10037
	protected string currentNavMeshLinkName;

	// Token: 0x04002736 RID: 10038
	protected Vector3 currentNavMeshLinkEndPos;

	// Token: 0x04002737 RID: 10039
	protected Stack<global::IAIPathNode> currentAStarPath;

	// Token: 0x04002738 RID: 10040
	protected global::IAIPathNode targetNode;

	// Token: 0x04002739 RID: 10041
	protected float currentSpeedFraction = 1f;

	// Token: 0x0400273A RID: 10042
	private float lastSetDestinationTime;

	// Token: 0x0400273B RID: 10043
	protected global::BaseNavigator.OverrideFacingDirectionMode overrideFacingDirectionMode;

	// Token: 0x0400273C RID: 10044
	protected global::BaseEntity facingDirectionEntity;

	// Token: 0x0400273D RID: 10045
	protected bool overrideFacingDirection;

	// Token: 0x0400273E RID: 10046
	protected Vector3 facingDirectionOverride;

	// Token: 0x0400273F RID: 10047
	protected bool paused;

	// Token: 0x04002740 RID: 10048
	private int frameCount;

	// Token: 0x04002741 RID: 10049
	private float accumDelta;

	// Token: 0x020004FD RID: 1277
	public enum NavigationType
	{
		// Token: 0x04002743 RID: 10051
		None,
		// Token: 0x04002744 RID: 10052
		NavMesh,
		// Token: 0x04002745 RID: 10053
		AStar,
		// Token: 0x04002746 RID: 10054
		Custom,
		// Token: 0x04002747 RID: 10055
		Base
	}

	// Token: 0x020004FE RID: 1278
	public enum NavigationSpeed
	{
		// Token: 0x04002749 RID: 10057
		Slowest,
		// Token: 0x0400274A RID: 10058
		Slow,
		// Token: 0x0400274B RID: 10059
		Normal,
		// Token: 0x0400274C RID: 10060
		Fast
	}

	// Token: 0x020004FF RID: 1279
	protected enum OverrideFacingDirectionMode
	{
		// Token: 0x0400274E RID: 10062
		None,
		// Token: 0x0400274F RID: 10063
		Direction,
		// Token: 0x04002750 RID: 10064
		Entity
	}
}
