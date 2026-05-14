using System;
using System.Collections;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000163 RID: 355
public class BradleyAPC : global::BaseCombatEntity, global::TriggerHurtNotChild.IHurtTriggerUser, global::IPathListener
{
	// Token: 0x06001B33 RID: 6963 RVA: 0x000A2CD4 File Offset: 0x000A0ED4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BradleyAPC.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x000A2D14 File Offset: 0x000A0F14
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.bradley != null && !info.fromDisk)
		{
			this.throttle = info.msg.bradley.engineThrottle;
			this.rightThrottle = info.msg.bradley.throttleRight;
			this.leftThrottle = info.msg.bradley.throttleLeft;
			this.desiredAimVector = info.msg.bradley.mainGunVec;
			this.desiredTopTurretAimVector = info.msg.bradley.topTurretVec;
		}
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x000A2DAC File Offset: 0x000A0FAC
	public void BuildingCheck()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(this.WorldSpaceBounds(), list, 256, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			global::Barricade barricade = baseEntity as global::Barricade;
			if (barricade == null)
			{
				global::ConstructableEntity constructableEntity = baseEntity as global::ConstructableEntity;
				if (constructableEntity != null)
				{
					if (constructableEntity.isServer && constructableEntity.IsAlive())
					{
						constructableEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
					}
				}
			}
			else if (barricade.IsAlive() && barricade.isServer)
			{
				barricade.Kill(global::BaseNetworkable.DestroyMode.Gib);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x000A2E60 File Offset: 0x000A1060
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.bradley = Facepunch.Pool.Get<ProtoBuf.BradleyAPC>();
			info.msg.bradley.engineThrottle = this.throttle;
			info.msg.bradley.throttleLeft = this.leftThrottle;
			info.msg.bradley.throttleRight = this.rightThrottle;
			info.msg.bradley.mainGunVec = this.turretAimVector;
			info.msg.bradley.topTurretVec = this.topTurretAimVector;
		}
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x000A2EFC File Offset: 0x000A10FC
	public static global::BradleyAPC SpawnRoadDrivingBradley(Vector3 spawnPos, Quaternion spawnRot)
	{
		global::RuntimePath runtimePath = new global::RuntimePath();
		global::PathList pathList = null;
		float num = float.PositiveInfinity;
		foreach (global::PathList pathList2 in global::TerrainMeta.Path.Roads)
		{
			Vector3 zero = Vector3.zero;
			float num2 = float.PositiveInfinity;
			foreach (Vector3 a in pathList2.Path.Points)
			{
				float num3 = Vector3.Distance(a, spawnPos);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
			if (num2 < num)
			{
				pathList = pathList2;
				num = num2;
			}
		}
		if (pathList == null)
		{
			return null;
		}
		Vector3 startPoint = pathList.Path.GetStartPoint();
		Vector3 endPoint = pathList.Path.GetEndPoint();
		bool flag = startPoint == endPoint;
		int num4 = flag ? (pathList.Path.Points.Length - 1) : pathList.Path.Points.Length;
		global::RuntimePath runtimePath2 = runtimePath;
		global::IAIPathNode[] nodes = new global::RuntimePathNode[num4];
		runtimePath2.Nodes = nodes;
		global::IAIPathNode iaipathNode = null;
		int num5 = 0;
		int num6 = flag ? (pathList.Path.MaxIndex - 1) : pathList.Path.MaxIndex;
		for (int j = pathList.Path.MinIndex; j <= num6; j++)
		{
			global::IAIPathNode iaipathNode2 = new global::RuntimePathNode(pathList.Path.Points[j] + Vector3.up * 1f);
			if (iaipathNode != null)
			{
				iaipathNode2.AddLink(iaipathNode);
				iaipathNode.AddLink(iaipathNode2);
			}
			runtimePath.Nodes[num5] = iaipathNode2;
			iaipathNode = iaipathNode2;
			num5++;
		}
		if (flag)
		{
			runtimePath.Nodes[0].AddLink(runtimePath.Nodes[runtimePath.Nodes.Length - 1]);
			runtimePath.Nodes[runtimePath.Nodes.Length - 1].AddLink(runtimePath.Nodes[0]);
		}
		else
		{
			global::RuntimeInterestNode interestNode = new global::RuntimeInterestNode(startPoint + Vector3.up * 1f);
			runtimePath.AddInterestNode(interestNode);
			global::RuntimeInterestNode interestNode2 = new global::RuntimeInterestNode(endPoint + Vector3.up * 1f);
			runtimePath.AddInterestNode(interestNode2);
		}
		int num7 = Mathf.CeilToInt(pathList.Path.Length / 500f);
		num7 = Mathf.Clamp(num7, 1, 3);
		if (flag)
		{
			num7++;
		}
		for (int k = 0; k < num7; k++)
		{
			int num8 = UnityEngine.Random.Range(0, pathList.Path.Points.Length);
			global::RuntimeInterestNode interestNode3 = new global::RuntimeInterestNode(pathList.Path.Points[num8] + Vector3.up * 1f);
			runtimePath.AddInterestNode(interestNode3);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/npc/m2bradley/bradleyapc.prefab", spawnPos, spawnRot, true);
		global::BradleyAPC bradleyAPC = null;
		if (baseEntity)
		{
			bradleyAPC = baseEntity.GetComponent<global::BradleyAPC>();
			if (bradleyAPC)
			{
				bradleyAPC.RoadSpawned = true;
				bradleyAPC.Spawn();
				bradleyAPC.InstallPatrolPath(runtimePath);
			}
			else
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		return bradleyAPC;
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x000A3214 File Offset: 0x000A1414
	[ServerVar(Name = "spawnroadbradley")]
	public static string svspawnroadbradley(Vector3 pos, Vector3 dir)
	{
		if (!(global::BradleyAPC.SpawnRoadDrivingBradley(pos, Quaternion.LookRotation(dir, Vector3.up)) != null))
		{
			return "Failed to spawn road-driving Bradley.";
		}
		return "Spawned road-driving Bradley.";
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x000A323C File Offset: 0x000A143C
	public void SetDestination(Vector3 dest)
	{
		this.destination = dest;
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x000A3248 File Offset: 0x000A1448
	public override void ServerInit()
	{
		base.ServerInit();
		this.CacheSpawnPrefabIDS();
		global::BradleyAPC.walkableAreaMask = 1 << NavMesh.GetAreaFromName("Walkable");
		this.deployedTimeSinceBradleyAttackedTarget = 0f;
		this.timeSinceScientistDeploy = float.PositiveInfinity;
		this.timeSinceDeployCheck = float.PositiveInfinity;
		this.numberOfScientistsToSpawn = this.ScientistSpawnCount;
		this.Initialize();
		base.InvokeRepeating(new Action(this.UpdateTargetList), 0f, 2f);
		base.InvokeRepeating(new Action(this.UpdateTargetVisibilities), 0f, global::BradleyAPC.sightUpdateRate);
		base.InvokeRepeating(new Action(this.BuildingCheck), 1f, 5f);
		this.AIRoot.SetActive(false);
		this.obstacleHitMask = LayerMask.GetMask(new string[]
		{
			"Vehicle World"
		});
		this.timeSinceSeemingStuck = 0f;
		this.timeSinceStuckReverseStart = float.MaxValue;
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x000A3358 File Offset: 0x000A1558
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x000A335C File Offset: 0x000A155C
	public void Initialize()
	{
		if (Interface.CallHook("OnBradleyApcInitialize", this) != null)
		{
			return;
		}
		this.myRigidBody.centerOfMass = this.centerOfMass.localPosition;
		this.destination = base.transform.position;
		this.finalDestination = base.transform.position;
	}

	// Token: 0x06001B3D RID: 6973 RVA: 0x000A33B0 File Offset: 0x000A15B0
	public global::BasePlayer FollowPlayer()
	{
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (basePlayer.IsAdmin && basePlayer.IsAlive() && !basePlayer.IsSleeping() && basePlayer.GetActiveItem() != null && basePlayer.GetActiveItem().info.shortname == "tool.binoculars")
			{
				return basePlayer;
			}
		}
		return null;
	}

	// Token: 0x06001B3E RID: 6974 RVA: 0x000A3440 File Offset: 0x000A1640
	public static Vector3 Direction2D(Vector3 aimAt, Vector3 aimFrom)
	{
		return (new Vector3(aimAt.x, 0f, aimAt.z) - new Vector3(aimFrom.x, 0f, aimFrom.z)).normalized;
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x06001B3F RID: 6975 RVA: 0x000A3488 File Offset: 0x000A1688
	protected override float PositionTickRate
	{
		get
		{
			return 0.1f;
		}
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x000A3490 File Offset: 0x000A1690
	public bool IsAtDestination()
	{
		return Vector3Ex.Distance2D(base.transform.position, this.destination) <= this.stoppingDist;
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x000A34B4 File Offset: 0x000A16B4
	public bool IsAtFinalDestination()
	{
		return Vector3Ex.Distance2D(base.transform.position, this.finalDestination) <= this.stoppingDist;
	}

	// Token: 0x06001B42 RID: 6978 RVA: 0x000A34D8 File Offset: 0x000A16D8
	public Vector3 ClosestPointAlongPath(Vector3 start, Vector3 end, Vector3 fromPos)
	{
		Vector3 vector = end - start;
		Vector3 rhs = fromPos - start;
		float num = Vector3.Dot(vector, rhs);
		float num2 = Vector3.SqrMagnitude(end - start);
		float d = Mathf.Clamp01(num / num2);
		return start + vector * d;
	}

	// Token: 0x06001B43 RID: 6979 RVA: 0x000A352C File Offset: 0x000A172C
	public void FireGunTest()
	{
		if (UnityEngine.Time.time < this.nextFireTime)
		{
			return;
		}
		this.deployedTimeSinceBradleyAttackedTarget = 0f;
		this.nextFireTime = UnityEngine.Time.time + 0.25f;
		this.numBursted++;
		if (this.numBursted >= 4)
		{
			this.nextFireTime = UnityEngine.Time.time + 5f;
			this.numBursted = 0;
		}
		Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(2f, this.CannonMuzzle.rotation * Vector3.forward, true);
		Vector3 normalized = (this.CannonPitch.transform.rotation * Vector3.back + base.transform.up * -1f).normalized;
		this.myRigidBody.AddForceAtPosition(normalized * this.recoilScale, this.CannonPitch.transform.position, ForceMode.Impulse);
		global::Effect.server.Run(this.mainCannonMuzzleFlash.resourcePath, this, global::StringPool.Get(this.CannonMuzzle.gameObject.name), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.mainCannonProjectile.resourcePath, this.CannonMuzzle.transform.position, Quaternion.LookRotation(modifiedAimConeDirection), true);
		if (baseEntity == null)
		{
			return;
		}
		global::ServerProjectile component = baseEntity.GetComponent<global::ServerProjectile>();
		if (component)
		{
			component.InitializeVelocity(modifiedAimConeDirection * component.speed);
		}
		global::TimedExplosive timedExplosive;
		if (baseEntity.TryGetComponent<global::TimedExplosive>(out timedExplosive))
		{
			timedExplosive.creatorEntity = this;
		}
		baseEntity.Spawn();
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x000A36C4 File Offset: 0x000A18C4
	public void InstallPatrolPath(global::IAIPath path)
	{
		this.patrolPath = path;
		this.currentPath = new List<Vector3>();
		this.currentPathIndex = -1;
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x000A36E0 File Offset: 0x000A18E0
	public void UpdateMovement_Patrol()
	{
		if (this.patrolPath == null)
		{
			return;
		}
		if (UnityEngine.Time.time < this.nextPatrolTime)
		{
			return;
		}
		this.nextPatrolTime = UnityEngine.Time.time + 20f;
		if (this.HasPath() && !this.IsAtFinalDestination())
		{
			return;
		}
		if (Interface.CallHook("OnBradleyApcPatrol", this) != null)
		{
			return;
		}
		global::IAIPathInterestNode randomInterestNodeAwayFrom = this.patrolPath.GetRandomInterestNodeAwayFrom(base.transform.position, 10f);
		global::IAIPathNode closestToPoint = this.patrolPath.GetClosestToPoint(randomInterestNodeAwayFrom.Position);
		bool flag = false;
		List<global::IAIPathNode> list = Facepunch.Pool.Get<List<global::IAIPathNode>>();
		global::IAIPathNode iaipathNode;
		if (this.GetEngagementPath(ref list))
		{
			flag = true;
			iaipathNode = list[list.Count - 1];
		}
		else
		{
			iaipathNode = this.patrolPath.GetClosestToPoint(base.transform.position);
		}
		if (Vector3.Distance(this.finalDestination, closestToPoint.Position) > 2f)
		{
			if (closestToPoint == iaipathNode)
			{
				this.currentPath.Clear();
				this.currentPath.Add(closestToPoint.Position);
				this.currentPathIndex = -1;
				this.pathLooping = false;
				this.finalDestination = closestToPoint.Position;
				return;
			}
			Stack<global::IAIPathNode> stack;
			float num;
			if (Rust.Ai.AStarPath.FindPath(iaipathNode, closestToPoint, out stack, out num))
			{
				this.currentPath.Clear();
				if (flag)
				{
					for (int i = 0; i < list.Count - 1; i++)
					{
						this.currentPath.Add(list[i].Position);
					}
				}
				foreach (global::IAIPathNode iaipathNode2 in stack)
				{
					this.currentPath.Add(iaipathNode2.Position);
				}
				this.currentPathIndex = -1;
				this.pathLooping = false;
				this.finalDestination = closestToPoint.Position;
			}
		}
	}

	// Token: 0x06001B46 RID: 6982 RVA: 0x000A38B0 File Offset: 0x000A1AB0
	private void EnterSpline()
	{
		this.myRigidBody.isKinematic = true;
	}

	// Token: 0x06001B47 RID: 6983 RVA: 0x000A38C0 File Offset: 0x000A1AC0
	private void LeaveSpline()
	{
		this.lastJoinedSpline = 0f;
		this.myRigidBody.isKinematic = false;
	}

	// Token: 0x06001B48 RID: 6984 RVA: 0x000A38E0 File Offset: 0x000A1AE0
	public void DoSplineMove()
	{
		if (base.isClient)
		{
			return;
		}
		this.splineTranslator.SetOffset(this.splineOffset);
		Vector3 vector;
		if (this.targetList.Count > 0)
		{
			global::BradleyAPC.TargetInfo targetInfo = this.targetList[0];
			if (targetInfo.IsValid() && targetInfo.IsVisible())
			{
				vector = targetInfo.lastSeenPosition - base.transform.position;
				Vector3 normalized = vector.normalized;
				float num = Vector3.Dot(base.transform.forward, normalized);
				if (num > 0f)
				{
					this.splineTranslator.SetDirection(this.entryDirection);
				}
				else if (num < 0f)
				{
					this.splineTranslator.SetDirection(-this.entryDirection);
				}
			}
		}
		this.splineTranslator.Update(UnityEngine.Time.deltaTime);
		Vector3 b;
		this.splineTranslator.GetCurrentPositionAndTangent(out b, out vector, false);
		base.transform.position = Vector3.Lerp(base.transform.position, b, UnityEngine.Time.deltaTime * this.splineMovementSpeed * 10f);
		vector = this.splineTranslator.PeekNextPosition(0.1f, this.entryDirection, false) - b;
		Vector3 normalized2 = vector.normalized;
		base.transform.forward = normalized2;
		if (Math.Abs(this.splineTranslator.CurrentDistance - this.splineTranslator.GetEnd()) < 1f)
		{
			this.followingSpine = false;
			this.LeaveSpline();
		}
	}

	// Token: 0x06001B49 RID: 6985 RVA: 0x000A3A54 File Offset: 0x000A1C54
	public void UpdateMovement_Hunt()
	{
		if (Interface.CallHook("OnBradleyApcHunt", this) != null)
		{
			return;
		}
		if (this.patrolPath == null)
		{
			return;
		}
		global::BradleyAPC.TargetInfo targetInfo = this.targetList[0];
		if (targetInfo.IsValid())
		{
			if (this.HasPath() && targetInfo.IsVisible())
			{
				if (this.currentPath.Count > 1)
				{
					Vector3 item = this.currentPath[this.currentPathIndex];
					this.ClearPath();
					this.currentPath.Add(item);
					this.finalDestination = item;
					this.currentPathIndex = 0;
					return;
				}
			}
			else if (UnityEngine.Time.time > this.nextEngagementPathTime && !this.HasPath() && !targetInfo.IsVisible())
			{
				bool flag = false;
				global::IAIPathNode start = this.patrolPath.GetClosestToPoint(base.transform.position);
				List<global::IAIPathNode> list = Facepunch.Pool.Get<List<global::IAIPathNode>>();
				if (this.GetEngagementPath(ref list))
				{
					flag = true;
					start = list[list.Count - 1];
				}
				global::IAIPathNode iaipathNode = null;
				List<global::IAIPathNode> list2 = Facepunch.Pool.Get<List<global::IAIPathNode>>();
				this.patrolPath.GetNodesNear(targetInfo.lastSeenPosition, ref list2, 30f);
				Stack<global::IAIPathNode> stack = null;
				float num = float.PositiveInfinity;
				float y = this.mainTurretEyePos.localPosition.y;
				foreach (global::IAIPathNode iaipathNode2 in list2)
				{
					Stack<global::IAIPathNode> stack2 = new Stack<global::IAIPathNode>();
					float num2;
					if (targetInfo.entity.IsVisible(iaipathNode2.Position + new Vector3(0f, y, 0f), float.PositiveInfinity) && Rust.Ai.AStarPath.FindPath(start, iaipathNode2, out stack2, out num2) && num2 < num)
					{
						stack = stack2;
						num = num2;
						iaipathNode = iaipathNode2;
					}
				}
				if (stack == null && list2.Count > 0)
				{
					Stack<global::IAIPathNode> stack3 = new Stack<global::IAIPathNode>();
					global::IAIPathNode iaipathNode3 = list2[UnityEngine.Random.Range(0, list2.Count)];
					float num3;
					if (Rust.Ai.AStarPath.FindPath(start, iaipathNode3, out stack3, out num3) && num3 < num)
					{
						stack = stack3;
						iaipathNode = iaipathNode3;
					}
				}
				if (stack != null)
				{
					this.currentPath.Clear();
					if (flag)
					{
						for (int i = 0; i < list.Count - 1; i++)
						{
							this.currentPath.Add(list[i].Position);
						}
					}
					foreach (global::IAIPathNode iaipathNode4 in stack)
					{
						this.currentPath.Add(iaipathNode4.Position);
					}
					this.currentPathIndex = -1;
					this.pathLooping = false;
					this.finalDestination = iaipathNode.Position;
				}
				Facepunch.Pool.FreeUnmanaged<global::IAIPathNode>(ref list2);
				Facepunch.Pool.FreeUnmanaged<global::IAIPathNode>(ref list);
				this.nextEngagementPathTime = UnityEngine.Time.time + 5f;
			}
		}
	}

	// Token: 0x06001B4A RID: 6986 RVA: 0x000A3D2C File Offset: 0x000A1F2C
	public void DoSimpleAI()
	{
		if (base.isClient)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, TOD_Sky.Instance.IsNight, false, true);
		if (Interface.CallHook("OnBradleyApcThink", this) != null)
		{
			return;
		}
		if (!this.DoAI)
		{
			return;
		}
		this.SetTarget();
		if (this.mountingScientists || this.inDeployedState)
		{
			this.ClearPath();
		}
		else if (!this.IsOnSpline())
		{
			if (this.targetList.Count > 0)
			{
				this.UpdateMovement_Hunt();
			}
			else
			{
				this.UpdateMovement_Patrol();
			}
		}
		if (!this.IsOnSpline())
		{
			this.AdvancePathMovement(false);
			float num = Vector3.Distance(base.transform.position, this.destination);
			float value = Vector3.Distance(base.transform.position, this.finalDestination);
			if (num > this.stoppingDist)
			{
				Vector3 lhs = global::BradleyAPC.Direction2D(this.destination, base.transform.position);
				float num2 = Vector3.Dot(lhs, base.transform.right);
				float num3 = Vector3.Dot(lhs, base.transform.right);
				float num4 = Vector3.Dot(lhs, -base.transform.right);
				if (Vector3.Dot(lhs, -base.transform.forward) > num2)
				{
					if (num3 >= num4)
					{
						this.turning = 1f;
					}
					else
					{
						this.turning = -1f;
					}
				}
				else
				{
					this.turning = Mathf.Clamp(num2 * 3f, -1f, 1f);
				}
				float num5 = 1f - Mathf.InverseLerp(0f, 0.3f, Mathf.Abs(this.turning));
				this.AvoidObstacles(ref num5);
				float num6 = Vector3.Dot(this.myRigidBody.velocity, base.transform.forward);
				if (this.throttle <= 0f || num6 >= 0.5f)
				{
					this.timeSinceSeemingStuck = 0f;
				}
				else if (this.timeSinceSeemingStuck > 10f)
				{
					this.timeSinceStuckReverseStart = 0f;
					this.timeSinceSeemingStuck = 0f;
				}
				float num7 = Mathf.InverseLerp(0.1f, 0.4f, Vector3.Dot(base.transform.forward, Vector3.up));
				if (this.timeSinceStuckReverseStart < 3f)
				{
					this.throttle = -0.75f;
					this.turning = 1f;
				}
				else
				{
					this.throttle = (0.1f + Mathf.InverseLerp(0f, 20f, value) * 1f) * num5 + num7;
				}
			}
		}
		this.DoWeaponAiming();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001B4B RID: 6987 RVA: 0x000A3FCC File Offset: 0x000A21CC
	private void SetTarget()
	{
		if (this.targetList.Count == 0)
		{
			this.mainGunTarget = null;
			return;
		}
		if (this.targetList[0].IsValid() && this.targetList[0].IsVisible())
		{
			this.mainGunTarget = (this.targetList[0].entity as global::BaseCombatEntity);
			return;
		}
		this.mainGunTarget = null;
	}

	// Token: 0x06001B4C RID: 6988 RVA: 0x000A4038 File Offset: 0x000A2238
	public void FixedUpdate()
	{
		if (this.mountingScientists)
		{
			this.UpdateMountScientists();
		}
		else if (this.inDeployedState)
		{
			this.UpdateDeployed();
		}
		this.DoSimpleAI();
		if (this.IsOnSpline())
		{
			this.DoSplineMove();
		}
		else
		{
			this.DoPhysicsMove();
		}
		this.DoWeapons();
		this.DoHealing();
	}

	// Token: 0x06001B4D RID: 6989 RVA: 0x000A408C File Offset: 0x000A228C
	private void AvoidObstacles(ref float throttleScaleFromTurn)
	{
		Ray ray = new Ray(base.transform.position + base.transform.forward * (this.bounds.extents.z - 1f), base.transform.forward);
		RaycastHit raycastHit;
		if (!global::GamePhysics.Trace(ray, 3f, out raycastHit, 20f, this.obstacleHitMask, QueryTriggerInteraction.Ignore, this))
		{
			return;
		}
		if (raycastHit.point == Vector3.zero)
		{
			raycastHit.point = raycastHit.collider.ClosestPointOnBounds(ray.origin);
		}
		float num = base.transform.AngleToPos(raycastHit.point);
		float num2 = Mathf.Abs(num);
		if (num2 > 75f)
		{
			return;
		}
		if (!(raycastHit.collider.ToBaseEntity(false) is global::BradleyAPC))
		{
			return;
		}
		bool flag = false;
		if (num2 < 5f)
		{
			float num3 = (this.throttle < 0f) ? 150f : 50f;
			if (Vector3.SqrMagnitude(base.transform.position - raycastHit.point) < num3)
			{
				flag = true;
			}
		}
		if (num > 30f)
		{
			this.turning = -1f;
		}
		else
		{
			this.turning = 1f;
		}
		throttleScaleFromTurn = (flag ? -1f : 1f);
		int num4 = this.currentPathIndex;
		int num5 = this.currentPathIndex;
		float num6 = Vector3.Distance(base.transform.position, this.destination);
		while (this.HasPath() && (double)num6 < 26.6 && this.currentPathIndex >= 0)
		{
			int num7 = this.currentPathIndex;
			this.AdvancePathMovement(true);
			num6 = Vector3.Distance(base.transform.position, this.destination);
			if (this.currentPathIndex == num4 || this.currentPathIndex == num7)
			{
				break;
			}
		}
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x000A426C File Offset: 0x000A246C
	public unsafe void DoPhysicsMove()
	{
		if (base.isClient)
		{
			return;
		}
		Vector3 velocity = this.myRigidBody.velocity;
		this.throttle = Mathf.Clamp(this.throttle, -1f, 1f);
		this.leftThrottle = this.throttle;
		this.rightThrottle = this.throttle;
		if (this.turning > 0f)
		{
			this.rightThrottle = -this.turning;
			this.leftThrottle = this.turning;
		}
		else if (this.turning < 0f)
		{
			this.leftThrottle = this.turning;
			this.rightThrottle = this.turning * -1f;
		}
		Vector3.Distance(base.transform.position, this.GetFinalDestination());
		float num = Vector3.Distance(base.transform.position, this.GetCurrentPathDestination());
		float num2 = 15f;
		if (num < 20f)
		{
			float value = Vector3.Dot(this.PathDirection(this.currentPathIndex), this.PathDirection(this.currentPathIndex + 1));
			float num3 = Mathf.InverseLerp(2f, 10f, num);
			float num4 = Mathf.InverseLerp(0.5f, 0.8f, value);
			num2 = 15f - 14f * ((1f - num4) * (1f - num3));
		}
		if (this.patrolPath != null)
		{
			float num5 = num2;
			ReadOnlySpan<global::IAIPathSpeedZone> speedZones = this.patrolPath.SpeedZones;
			for (int i = 0; i < speedZones.Length; i++)
			{
				global::IAIPathSpeedZone iaipathSpeedZone = *speedZones[i];
				if (iaipathSpeedZone.WorldSpaceBounds().Contains(base.transform.position))
				{
					num5 = Mathf.Min(num5, iaipathSpeedZone.GetMaxSpeed());
				}
			}
			this.currentSpeedZoneLimit = Mathf.Lerp(this.currentSpeedZoneLimit, num5, UnityEngine.Time.deltaTime);
			num2 = Mathf.Min(num2, this.currentSpeedZoneLimit);
		}
		if (this.PathComplete())
		{
			num2 = 0f;
		}
		this.brake = (velocity.magnitude >= num2);
		this.ApplyBrakes(this.brake ? 1f : 0f);
		float num6 = this.throttle;
		this.leftThrottle = Mathf.Clamp(this.leftThrottle + num6, -1f, 1f);
		this.rightThrottle = Mathf.Clamp(this.rightThrottle + num6, -1f, 1f);
		float t = Mathf.InverseLerp(2f, 1f, velocity.magnitude * Mathf.Abs(Vector3.Dot(velocity.normalized, base.transform.forward)));
		float torqueAmount = Mathf.Lerp(this.moveForceMax, this.turnForce, t);
		float num7 = Mathf.InverseLerp(5f, 1.5f, velocity.magnitude * Mathf.Abs(Vector3.Dot(velocity.normalized, base.transform.forward)));
		this.ScaleSidewaysFriction(1f - num7);
		this.SetMotorTorque(this.leftThrottle, false, torqueAmount);
		this.SetMotorTorque(this.rightThrottle, true, torqueAmount);
		this.impactDamager.damageEnabled = (this.myRigidBody.velocity.magnitude > 2f);
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x000A4598 File Offset: 0x000A2798
	public void ApplyBrakes(float amount)
	{
		this.ApplyBrakeTorque(amount, true);
		this.ApplyBrakeTorque(amount, false);
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x000A45AC File Offset: 0x000A27AC
	public float GetMotorTorque(bool rightSide)
	{
		float num = 0f;
		foreach (WheelCollider wheelCollider in rightSide ? this.rightWheels : this.leftWheels)
		{
			num += wheelCollider.motorTorque;
		}
		return num / (float)this.rightWheels.Length;
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x000A45FC File Offset: 0x000A27FC
	public void ScaleSidewaysFriction(float scale)
	{
		float stiffness = 0.75f + 0.75f * scale;
		foreach (WheelCollider wheelCollider in this.rightWheels)
		{
			WheelFrictionCurve sidewaysFriction = wheelCollider.sidewaysFriction;
			sidewaysFriction.stiffness = stiffness;
			wheelCollider.sidewaysFriction = sidewaysFriction;
		}
		foreach (WheelCollider wheelCollider2 in this.leftWheels)
		{
			WheelFrictionCurve sidewaysFriction2 = wheelCollider2.sidewaysFriction;
			sidewaysFriction2.stiffness = stiffness;
			wheelCollider2.sidewaysFriction = sidewaysFriction2;
		}
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x000A4674 File Offset: 0x000A2874
	public void SetMotorTorque(float newThrottle, bool rightSide, float torqueAmount)
	{
		newThrottle = Mathf.Clamp(newThrottle, -1f, 1f);
		float num = torqueAmount * newThrottle;
		int num2 = rightSide ? this.rightWheels.Length : this.leftWheels.Length;
		int num3 = 0;
		WheelCollider[] array = rightSide ? this.rightWheels : this.leftWheels;
		for (int i = 0; i < array.Length; i++)
		{
			WheelHit wheelHit;
			if (array[i].GetGroundHit(out wheelHit))
			{
				num3++;
			}
		}
		float num4 = 1f;
		if (num3 > 0)
		{
			num4 = (float)(num2 / num3);
		}
		foreach (WheelCollider wheelCollider in rightSide ? this.rightWheels : this.leftWheels)
		{
			WheelHit wheelHit2;
			if (wheelCollider.GetGroundHit(out wheelHit2))
			{
				wheelCollider.motorTorque = num * num4;
			}
			else
			{
				wheelCollider.motorTorque = num;
			}
		}
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x000A4744 File Offset: 0x000A2944
	public void ApplyBrakeTorque(float amount, bool rightSide)
	{
		WheelCollider[] array = rightSide ? this.rightWheels : this.leftWheels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].brakeTorque = this.brakeForce * amount;
		}
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x000A4784 File Offset: 0x000A2984
	public void CreateExplosionMarker(float durationMinutes)
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.debrisFieldMarker.resourcePath, base.transform.position, Quaternion.identity, true);
		baseEntity.Spawn();
		baseEntity.SendMessage("SetDuration", durationMinutes, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x000A47C4 File Offset: 0x000A29C4
	public override void OnDied(global::HitInfo info)
	{
		if (base.isClient)
		{
			return;
		}
		if (Interface.CallHook("OnEntityDestroy", this) != null)
		{
			return;
		}
		this.CreateExplosionMarker(10f);
		global::Effect.server.Run(this.explosionEffect.resourcePath, this.mainTurretEyePos.transform.position, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		Vector3 zero = Vector3.zero;
		GameObject gibSource = this.servergibs.Get().GetComponent<global::ServerGib>()._gibSource;
		List<global::ServerGib> list = global::ServerGib.CreateGibs(this.servergibs.resourcePath, base.gameObject, gibSource, zero, 3f);
		for (int i = 0; i < 12 - this.maxCratesToSpawn; i++)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireBall.resourcePath, base.transform.position, base.transform.rotation, true);
			if (baseEntity)
			{
				float minInclusive = 3f;
				float maxInclusive = 10f;
				Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
				baseEntity.transform.position = base.transform.position + new Vector3(0f, 1.5f, 0f) + onUnitSphere * UnityEngine.Random.Range(-4f, 4f);
				Collider component = baseEntity.GetComponent<Collider>();
				baseEntity.Spawn();
				baseEntity.SetVelocity(zero + onUnitSphere * UnityEngine.Random.Range(minInclusive, maxInclusive));
				foreach (global::ServerGib serverGib in list)
				{
					UnityEngine.Physics.IgnoreCollision(component, serverGib.GetCollider(), true);
				}
			}
		}
		for (int j = 0; j < this.maxCratesToSpawn; j++)
		{
			Vector3 onUnitSphere2 = UnityEngine.Random.onUnitSphere;
			onUnitSphere2.y = 0f;
			onUnitSphere2.Normalize();
			Vector3 pos = base.transform.position + new Vector3(0f, 1.5f, 0f) + onUnitSphere2 * UnityEngine.Random.Range(2f, 3f);
			global::BaseEntity baseEntity2 = global::GameManager.server.CreateEntity(this.crateToDrop.resourcePath, pos, Quaternion.LookRotation(onUnitSphere2), true);
			baseEntity2.Spawn();
			global::LootContainer lootContainer = baseEntity2 as global::LootContainer;
			if (lootContainer)
			{
				lootContainer.Invoke(new Action(lootContainer.RemoveMe), 1800f);
			}
			Collider component2 = baseEntity2.GetComponent<Collider>();
			Rigidbody rigidbody = baseEntity2.gameObject.AddComponent<Rigidbody>();
			rigidbody.useGravity = true;
			rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			rigidbody.mass = 2f;
			rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
			rigidbody.velocity = zero + onUnitSphere2 * UnityEngine.Random.Range(1f, 3f);
			rigidbody.angularVelocity = Vector3Ex.Range(-1.75f, 1.75f);
			rigidbody.drag = 0.5f * (rigidbody.mass / 5f);
			rigidbody.angularDrag = 0.2f * (rigidbody.mass / 5f);
			global::FireBall fireBall = global::GameManager.server.CreateEntity(this.fireBall.resourcePath, default(Vector3), default(Quaternion), true) as global::FireBall;
			if (fireBall)
			{
				fireBall.SetParent(baseEntity2, false, false);
				fireBall.Spawn();
				fireBall.GetComponent<Rigidbody>().isKinematic = true;
				fireBall.GetComponent<Collider>().enabled = false;
			}
			baseEntity2.SendMessage("SetLockingEnt", fireBall.gameObject, SendMessageOptions.DontRequireReceiver);
			foreach (global::ServerGib serverGib2 in list)
			{
				UnityEngine.Physics.IgnoreCollision(component2, serverGib2.GetCollider(), true);
			}
			Interface.CallHook("OnCrateSpawned", this, baseEntity2);
		}
		this.KillSpawnedScientists();
		if (info != null && info.InitiatorPlayer != null && info.InitiatorPlayer.serverClan != null)
		{
			info.InitiatorPlayer.AddClanScore(ClanScoreEventType.DestroyedBradley, 1, null, null, null, null);
		}
		base.OnDied(info);
	}

	// Token: 0x06001B56 RID: 6998 RVA: 0x000A4C00 File Offset: 0x000A2E00
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isClient)
		{
			return;
		}
		global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
		if (basePlayer is global::ScientistNPC)
		{
			return;
		}
		if (basePlayer != null)
		{
			this.TrySpawnScientists(basePlayer);
			this.AddOrUpdateTarget(basePlayer, info.PointStart, info.damageTypes.Total());
		}
	}

	// Token: 0x06001B57 RID: 6999 RVA: 0x000A4C5C File Offset: 0x000A2E5C
	public override void Hurt(global::HitInfo info)
	{
		if (info.Initiator != null && info.Initiator is global::ScientistNPC)
		{
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06001B58 RID: 7000 RVA: 0x000A4C84 File Offset: 0x000A2E84
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		base.OnHealthChanged(oldvalue, newvalue);
		if (!base.isServer)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, base.healthFraction <= 0.75f, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, base.healthFraction < 0.4f, false, true);
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x000A4CDC File Offset: 0x000A2EDC
	public void DoHealing()
	{
		if (base.isClient)
		{
			return;
		}
		if (base.SecondsSinceAttacked > 600f)
		{
			if (base.healthFraction < 1f)
			{
				float amount = this.MaxHealth() / 300f * UnityEngine.Time.fixedDeltaTime;
				this.Heal(amount);
			}
			if (this.numberOfScientistsToSpawn < this.ScientistSpawnCount && base.healthFraction >= 0.95f && this.timeSinceScientistDeploy > 30f)
			{
				this.numberOfScientistsToSpawn = this.ScientistSpawnCount;
			}
		}
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x000A4D60 File Offset: 0x000A2F60
	public global::BasePlayer GetPlayerDamageInitiator()
	{
		return null;
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x000A4D64 File Offset: 0x000A2F64
	public float GetDamageMultiplier(global::BaseEntity ent)
	{
		float num = (this.throttle > 0f) ? 10f : 0f;
		float num2 = Vector3.Dot(this.myRigidBody.velocity, base.transform.forward);
		if (num2 > 0f)
		{
			num += num2 * 0.5f;
		}
		if (ent is global::BaseVehicle)
		{
			num *= 10f;
		}
		return num;
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x000A4DCC File Offset: 0x000A2FCC
	public void OnHurtTriggerOccupant(global::BaseEntity hurtEntity, Rust.DamageType damageType, float damageTotal)
	{
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x000A4DD0 File Offset: 0x000A2FD0
	private void CheckForSplineStart()
	{
		float start = this.splineTranslator.GetStart();
		Vector3 vector2;
		Vector3 vector = this.splineTranslator.GetPositionAtDistance(start, out vector2);
		vector += this.splineOffset;
		Vector3 b = this.spline.transform.TransformPoint(vector);
		float num = Vector3Ex.Distance2D(base.transform.position, b);
		if (num < 1.5f)
		{
			this.followingSpine = true;
			base.CancelInvoke(new Action(this.CheckForSplineStart));
			this.EnterSpline();
		}
		this.lastDist = num;
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x000A4E58 File Offset: 0x000A3058
	private bool ShouldJoinSpline(global::WorldSpline spline)
	{
		if (this.targetList.Count > 0)
		{
			global::BradleyAPC.TargetInfo targetInfo = this.targetList[0];
			if (targetInfo.IsValid() && targetInfo.IsVisible())
			{
				Vector3 normalized = (targetInfo.lastSeenPosition - base.transform.position).normalized;
				float num = Vector3.Dot((spline.transform.position - base.transform.position).normalized, normalized);
				if (num > 0f)
				{
					return true;
				}
				if (num < 0f)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x000A4EF0 File Offset: 0x000A30F0
	public void OnSplinePathTrigger(int pathId, global::WorldSpline spline, int direction)
	{
		if (!this.followingSpine)
		{
			if (this.lastJoinedSpline <= 5f)
			{
				return;
			}
			this.lastJoinedSpline = 0f;
			if (!this.ShouldJoinSpline(spline))
			{
				return;
			}
			if (this.splineTranslator == null)
			{
				this.splineTranslator = new global::SimpleSplineTranslator();
			}
			this.splineTranslator.SetSpline(spline).SetSpeed(this.splineMovementSpeed).SetDirection(direction).CalculateStartingDistance();
			this.splineId = pathId;
			this.spline = spline;
			this.entryDirection = direction;
			this.followingSpine = true;
			if (!base.IsInvoking(new Action(this.CheckForSplineStart)))
			{
				base.InvokeRepeating(new Action(this.CheckForSplineStart), 0f, 1f);
			}
		}
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x000A4FB8 File Offset: 0x000A31B8
	public void OnBasePathTrigger(int pathId, global::BasePath path)
	{
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x000A4FBC File Offset: 0x000A31BC
	private bool IsOnSpline()
	{
		return this.followingSpine;
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x000A4FC4 File Offset: 0x000A31C4
	public bool HasPath()
	{
		return this.currentPath != null && this.currentPath.Count > 0;
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x000A4FE0 File Offset: 0x000A31E0
	public void ClearPath()
	{
		this.currentPath.Clear();
		this.currentPathIndex = -1;
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x000A4FF4 File Offset: 0x000A31F4
	public bool IndexValid(int index)
	{
		return this.HasPath() && index >= 0 && index < this.currentPath.Count;
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x000A5014 File Offset: 0x000A3214
	public Vector3 GetFinalDestination()
	{
		if (!this.HasPath())
		{
			return base.transform.position;
		}
		return this.finalDestination;
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x000A5030 File Offset: 0x000A3230
	public Vector3 GetCurrentPathDestination()
	{
		if (!this.HasPath())
		{
			return base.transform.position;
		}
		return this.currentPath[this.currentPathIndex];
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x000A5058 File Offset: 0x000A3258
	public bool PathComplete()
	{
		return !this.HasPath() || (this.currentPathIndex == this.currentPath.Count - 1 && this.AtCurrentPathNode());
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x000A5084 File Offset: 0x000A3284
	public bool AtCurrentPathNode()
	{
		return this.currentPathIndex >= 0 && this.currentPathIndex < this.currentPath.Count && Vector3.Distance(base.transform.position, this.currentPath[this.currentPathIndex]) <= this.stoppingDist;
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x000A50DC File Offset: 0x000A32DC
	public int GetLoopedIndex(int index)
	{
		if (!this.HasPath())
		{
			Debug.LogWarning("Warning, GetLoopedIndex called without a path");
			return 0;
		}
		if (!this.pathLooping)
		{
			return Mathf.Clamp(index, 0, this.currentPath.Count - 1);
		}
		if (index >= this.currentPath.Count)
		{
			return index % this.currentPath.Count;
		}
		if (index < 0)
		{
			return this.currentPath.Count - Mathf.Abs(index % this.currentPath.Count);
		}
		return index;
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x000A515C File Offset: 0x000A335C
	public Vector3 PathDirection(int index)
	{
		if (!this.HasPath() || this.currentPath.Count <= 1)
		{
			return base.transform.forward;
		}
		index = this.GetLoopedIndex(index);
		Vector3 b;
		Vector3 a;
		if (this.pathLooping)
		{
			int loopedIndex = this.GetLoopedIndex(index - 1);
			b = this.currentPath[loopedIndex];
			a = this.currentPath[this.GetLoopedIndex(index)];
		}
		else
		{
			if (index - 1 < 0)
			{
				b = base.transform.position;
			}
			else
			{
				b = this.currentPath[index - 1];
			}
			a = this.currentPath[index];
		}
		return (a - b).normalized;
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x000A5208 File Offset: 0x000A3408
	public Vector3 IdealPathPosition()
	{
		if (!this.HasPath())
		{
			return base.transform.position;
		}
		int loopedIndex = this.GetLoopedIndex(this.currentPathIndex - 1);
		if (loopedIndex == this.currentPathIndex)
		{
			return this.currentPath[this.currentPathIndex];
		}
		return this.ClosestPointAlongPath(this.currentPath[loopedIndex], this.currentPath[this.currentPathIndex], base.transform.position);
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x000A5284 File Offset: 0x000A3484
	public void AdvancePathMovement(bool force)
	{
		if (!this.HasPath())
		{
			return;
		}
		if (force || this.AtCurrentPathNode() || this.currentPathIndex == -1)
		{
			this.currentPathIndex = this.GetLoopedIndex(this.currentPathIndex + 1);
		}
		if (this.PathComplete())
		{
			this.ClearPath();
			return;
		}
		Vector3 vector = this.IdealPathPosition();
		Vector3 vector2 = this.currentPath[this.currentPathIndex];
		float a = Vector3.Distance(vector, vector2);
		float value = Vector3.Distance(base.transform.position, vector);
		float num = Mathf.InverseLerp(8f, 0f, value);
		vector += global::BradleyAPC.Direction2D(vector2, vector) * Mathf.Min(a, num * 20f);
		this.SetDestination(vector);
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x000A5340 File Offset: 0x000A3540
	public bool GetPathToClosestTurnableNode(global::IAIPathNode start, Vector3 forward, ref List<global::IAIPathNode> nodes)
	{
		float num = float.NegativeInfinity;
		global::IAIPathNode iaipathNode = null;
		foreach (global::IAIPathNode iaipathNode2 in start.Linked)
		{
			float num2 = Vector3.Dot(forward, (iaipathNode2.Position - start.Position).normalized);
			if (num2 > num)
			{
				num = num2;
				iaipathNode = iaipathNode2;
			}
		}
		if (iaipathNode != null)
		{
			nodes.Add(iaipathNode);
			return !iaipathNode.Straightaway || this.GetPathToClosestTurnableNode(iaipathNode, (iaipathNode.Position - start.Position).normalized, ref nodes);
		}
		return false;
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x000A53F4 File Offset: 0x000A35F4
	public bool GetEngagementPath(ref List<global::IAIPathNode> nodes)
	{
		global::IAIPathNode closestToPoint = this.patrolPath.GetClosestToPoint(base.transform.position);
		Vector3 normalized = (closestToPoint.Position - base.transform.position).normalized;
		if (Vector3.Dot(base.transform.forward, normalized) > 0f)
		{
			nodes.Add(closestToPoint);
			if (!closestToPoint.Straightaway)
			{
				return true;
			}
		}
		return this.GetPathToClosestTurnableNode(closestToPoint, base.transform.forward, ref nodes);
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x000A5474 File Offset: 0x000A3674
	private void CacheSpawnPrefabIDS()
	{
		this.scientistPrefabLookUp.Clear();
		foreach (global::BradleyAPC.ScientistSpawnGroup scientistSpawnGroup in this.ScientistSpawns)
		{
			foreach (global::GameObjectRef gameObjectRef in scientistSpawnGroup.SpawnPrefabs)
			{
				uint prefabID = gameObjectRef.GetEntity().prefabID;
				if (!this.scientistPrefabLookUp.ContainsKey(prefabID))
				{
					this.scientistPrefabLookUp.Add(prefabID, gameObjectRef);
				}
			}
		}
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x000A552C File Offset: 0x000A372C
	private void TrySpawnScientists(global::BasePlayer triggeringPlayer)
	{
		if (triggeringPlayer == null)
		{
			return;
		}
		if (this.deployingScientists)
		{
			return;
		}
		if (this.mountingScientists)
		{
			return;
		}
		if (this.timeSinceDeployCheck <= global::BradleyAPC.DeployOnDamageCheckInterval)
		{
			return;
		}
		this.timeSinceDeployCheck = 0f;
		List<global::BradleyAPC.ScientistSpawnGroup> triggereringSpawnGroups = this.GetTriggereringSpawnGroups();
		List<global::GameObjectRef> list = Facepunch.Pool.Get<List<global::GameObjectRef>>();
		this.AddMountedScientistsToSpawn(list);
		this.AddSpawnGroupSpawns(triggereringSpawnGroups, list);
		if (list.Count == 0)
		{
			Facepunch.Pool.FreeUnmanaged<global::GameObjectRef>(ref list);
			Facepunch.Pool.FreeUnmanaged<global::BradleyAPC.ScientistSpawnGroup>(ref triggereringSpawnGroups);
			return;
		}
		if (this.CanDeployScientists(triggeringPlayer, list, this.scientistSpawnPositions))
		{
			this.SetSpawnGroupsAsSpawned(triggereringSpawnGroups);
			Facepunch.Pool.FreeUnmanaged<global::BradleyAPC.ScientistSpawnGroup>(ref triggereringSpawnGroups);
			this.ClearMountedScientists();
			base.StartCoroutine(this.DeployScientists(triggeringPlayer, list, this.scientistSpawnPositions));
			return;
		}
		Facepunch.Pool.FreeUnmanaged<global::GameObjectRef>(ref list);
		Facepunch.Pool.FreeUnmanaged<global::BradleyAPC.ScientistSpawnGroup>(ref triggereringSpawnGroups);
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x000A55F4 File Offset: 0x000A37F4
	private List<global::BradleyAPC.ScientistSpawnGroup> GetTriggereringSpawnGroups()
	{
		List<global::BradleyAPC.ScientistSpawnGroup> list = Facepunch.Pool.Get<List<global::BradleyAPC.ScientistSpawnGroup>>();
		foreach (global::BradleyAPC.ScientistSpawnGroup scientistSpawnGroup in this.ScientistSpawns)
		{
			if (!scientistSpawnGroup.Spawned && base.healthFraction <= scientistSpawnGroup.BradleyHealth)
			{
				list.Add(scientistSpawnGroup);
			}
		}
		return list;
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x000A5664 File Offset: 0x000A3864
	private void AddMountedScientistsToSpawn(List<global::GameObjectRef> scientists)
	{
		if (this.mountedScientistPrefabs.Count == 0)
		{
			return;
		}
		scientists.AddRange(this.mountedScientistPrefabs);
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x000A5680 File Offset: 0x000A3880
	private void ClearMountedScientists()
	{
		this.mountedScientistPrefabs.Clear();
	}

	// Token: 0x06001B74 RID: 7028 RVA: 0x000A5690 File Offset: 0x000A3890
	private void AddSpawnGroupSpawns(List<global::BradleyAPC.ScientistSpawnGroup> spawnGroups, List<global::GameObjectRef> scientists)
	{
		if (spawnGroups == null)
		{
			return;
		}
		foreach (global::BradleyAPC.ScientistSpawnGroup scientistSpawnGroup in spawnGroups)
		{
			if (scientistSpawnGroup != null)
			{
				scientists.AddRange(scientistSpawnGroup.SpawnPrefabs);
			}
		}
	}

	// Token: 0x06001B75 RID: 7029 RVA: 0x000A56EC File Offset: 0x000A38EC
	private void SetSpawnGroupsAsSpawned(List<global::BradleyAPC.ScientistSpawnGroup> spawnGroups)
	{
		if (spawnGroups == null)
		{
			return;
		}
		foreach (global::BradleyAPC.ScientistSpawnGroup scientistSpawnGroup in spawnGroups)
		{
			if (scientistSpawnGroup != null)
			{
				scientistSpawnGroup.Spawned = true;
			}
		}
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x000A5744 File Offset: 0x000A3944
	private void UpdateDeployed()
	{
		if (this.mountingScientists)
		{
			return;
		}
		bool flag = false;
		float num = global::BradleyAPC.UseSmokeGrenades ? 8f : 5f;
		if (this.timeSinceScientistDeploy > num && this.AliveScientistCount() == 0)
		{
			flag = true;
		}
		else if (this.targetList.Count == 0 && this.timeSinceValidTarget > global::BradleyAPC.MountAfterNotTargetsDuration)
		{
			flag = true;
		}
		else if (base.SecondsSinceAttacked > global::BradleyAPC.MountAfterNotAttackedDuration && this.timeSinceScientistDeploy > global::BradleyAPC.MountAfterNotAttackedDuration)
		{
			flag = true;
		}
		else if (this.UnableToFireAtPlayers())
		{
			flag = true;
		}
		if (flag)
		{
			base.StartCoroutine(this.RecallSpawnedScientists());
		}
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x000A57EC File Offset: 0x000A39EC
	private bool UnableToFireAtPlayers()
	{
		if (this.deployedTimeSinceBradleyAttackedTarget < global::BradleyAPC.MountAfterNotFiredDuration)
		{
			return false;
		}
		foreach (global::ScientistNPC scientistNPC in this.activeScientists)
		{
			if (!(scientistNPC == null) && scientistNPC.SecondsSinceDealtDamage < global::BradleyAPC.MountAfterNotFiredDuration)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x000A586C File Offset: 0x000A3A6C
	private void UpdateMountScientists()
	{
		if (this.ActiveScientistCount() > 0)
		{
			return;
		}
		this.AIRoot.SetActive(false);
		this.SetMountingScientists(false);
		this.inDeployedState = false;
		this.SetDeployingScientists(false);
		this.activeScientists.Clear();
		this.timeSinceScientistDeploy = 0f;
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x000A58C0 File Offset: 0x000A3AC0
	public int ActiveScientistCount()
	{
		int num = 0;
		using (List<global::ScientistNPC>.Enumerator enumerator = this.activeScientists.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!(enumerator.Current == null))
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x000A591C File Offset: 0x000A3B1C
	public int AliveScientistCount()
	{
		if (this.inDeployedState)
		{
			return this.ActiveScientistCount();
		}
		return this.numberOfScientistsToSpawn;
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x000A5934 File Offset: 0x000A3B34
	private bool CanDeployScientists(global::BaseEntity attacker, List<global::GameObjectRef> scientistPrefabs, List<Vector3> spawnPositions)
	{
		object obj = Interface.CallHook("CanDeployScientists", this, attacker, scientistPrefabs, spawnPositions);
		if (obj is bool)
		{
			return (bool)obj;
		}
		int count = scientistPrefabs.Count;
		if (!this.inDeployedState && Vector3.Distance(attacker.transform.position, base.transform.position) > global::BradleyAPC.DeployAttackDistanceMax)
		{
			return false;
		}
		spawnPositions.Clear();
		bool flag = false;
		int num = 0;
		int num2 = 0;
		int layerMask = 8454144;
		while (!flag)
		{
			RaycastHit raycastHit;
			NavMeshHit navMeshHit;
			if (UnityEngine.Physics.Raycast(this.ScientistSpawnPoints[num2 % this.ScientistSpawnPoints.Count].transform.position + Vector3.up * 1f, Vector3.down, out raycastHit, 2f, layerMask) && NavMesh.SamplePosition(raycastHit.point + Vector3.up * 0.3f, out navMeshHit, 6f, global::BradleyAPC.walkableAreaMask))
			{
				spawnPositions.Add(raycastHit.point + Vector3.up * 0.1f);
				num2++;
				if (num2 >= count)
				{
					break;
				}
			}
			else
			{
				num++;
				if (num > count * 2)
				{
					flag = true;
				}
			}
		}
		return !flag;
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x000A5A6C File Offset: 0x000A3C6C
	private IEnumerator DeployScientists(global::BasePlayer triggerPlayer, List<global::GameObjectRef> scientistPrefabs, List<Vector3> spawnPositions)
	{
		if (base.isClient || spawnPositions == null || spawnPositions.Count == 0)
		{
			Facepunch.Pool.FreeUnmanaged<global::GameObjectRef>(ref scientistPrefabs);
			yield break;
		}
		this.deployedTimeSinceBradleyAttackedTarget = 0f;
		this.timeSinceScientistDeploy = 0f;
		this.timeSinceValidTarget = 0f;
		this.AIRoot.SetActive(true);
		this.SetMountingScientists(false);
		this.inDeployedState = true;
		this.SetDeployingScientists(true);
		if (global::BradleyAPC.UseSmokeGrenades)
		{
			this.DropSmokeGrenade(spawnPositions[0], 6f);
			yield return new WaitForSeconds(3f);
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		int index = 0;
		foreach (Vector3 spawnPos in spawnPositions)
		{
			global::ScientistNPC scientist = this.SpawnScientist(scientistPrefabs[index], spawnPos, this.RoadSpawned);
			int num = index;
			index = num + 1;
			yield return new WaitForEndOfFrame();
			this.InitScientist(scientist, spawnPos, triggerPlayer, this.RoadSpawned, index % 2 == 0);
			yield return new WaitForSeconds(global::BradleyAPC.DeployInterval);
			scientist = null;
			spawnPos = default(Vector3);
		}
		List<Vector3>.Enumerator enumerator = default(List<Vector3>.Enumerator);
		this.SetDeployingScientists(false);
		Facepunch.Pool.FreeUnmanaged<global::GameObjectRef>(ref scientistPrefabs);
		yield break;
		yield break;
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x000A5A90 File Offset: 0x000A3C90
	private void SetDeployingScientists(bool flag)
	{
		this.deployingScientists = flag;
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x000A5A9C File Offset: 0x000A3C9C
	private void SetMountingScientists(bool flag)
	{
		this.mountingScientists = flag;
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x000A5AA8 File Offset: 0x000A3CA8
	private global::ScientistNPC SpawnScientist(global::GameObjectRef scientistPrefab, Vector3 spawnPos, bool roadSpawned)
	{
		global::ScientistNPC scientistNPC = global::GameManager.server.CreateEntity(scientistPrefab.resourcePath, spawnPos, Quaternion.identity, true) as global::ScientistNPC;
		scientistNPC.VirtualInfoZone = this.AIRoot.GetComponent<global::AIInformationZone>();
		scientistNPC.GetComponent<global::ScientistBrain>().MovementTickStartDelay = 0f;
		NavMeshAgent component = scientistNPC.GetComponent<NavMeshAgent>();
		if (component != null)
		{
			global::BaseNavigator component2 = scientistNPC.GetComponent<global::NPCPlayerNavigator>();
			component.agentTypeID = (roadSpawned ? global::BaseNavigator.GetNavMeshAgentID("Animal") : global::BaseNavigator.GetNavMeshAgentID("Humanoid"));
			component2.DefaultArea = (roadSpawned ? "Walkable" : "HumanNPC");
		}
		scientistNPC.Spawn();
		scientistNPC.EquipTest();
		this.activeScientists.Add(scientistNPC);
		return scientistNPC;
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x000A5B58 File Offset: 0x000A3D58
	private void InitScientist(global::ScientistNPC scientist, Vector3 spawnPos, global::BasePlayer triggerPlayer, bool roadSpawned, bool startChasing)
	{
		if (scientist == null)
		{
			return;
		}
		scientist.transform.position = spawnPos;
		if (!scientist.Brain.Navigator.PlaceOnNavMesh(0.2f))
		{
			this.activeScientists.Remove(scientist);
			scientist.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		if (triggerPlayer != null)
		{
			scientist.Brain.Events.Memory.Entity.Set(triggerPlayer, 0);
			scientist.Brain.Senses.Memory.SetKnown(triggerPlayer, scientist, null);
			scientist.Brain.Events.Memory.Position.Set(scientist.Brain.Navigator.transform.position, 7);
			scientist.Brain.Events.Memory.Position.Set(scientist.Brain.Navigator.transform.position, 4);
			scientist.Brain.Events.Memory.Entity.Set(this, 7);
			global::AttackEntity attackEntity = scientist.GetAttackEntity();
			if (this.SetScientistChaseBasedOnWeapon && attackEntity != null && !attackEntity.CanUseAtLongRange)
			{
				startChasing = true;
			}
			scientist.Brain.Navigator.CanPathFindToChaseTargetIfNoMovePoint = startChasing;
			scientist.Brain.Navigator.CanUseRandomMovePointIfNonFound = !startChasing;
			if (startChasing)
			{
				scientist.Brain.SwitchToState(global::AIState.Chase, 6);
			}
			else
			{
				scientist.Brain.SwitchToState(global::AIState.TakeCover, 4);
			}
			scientist.Brain.Think(0f);
		}
		Interface.CallHook("OnScientistInitialized", this, scientist, spawnPos);
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x000A5CF4 File Offset: 0x000A3EF4
	private void DropSmokeGrenade(Vector3 position, float duration)
	{
		global::SmokeGrenade component = global::GameManager.server.CreateEntity(this.SmokeGrenadePrefab.resourcePath, position, Quaternion.identity, true).GetComponent<global::SmokeGrenade>();
		component.smokeDuration = duration;
		component.Spawn();
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x000A5D24 File Offset: 0x000A3F24
	private void KillSpawnedScientists()
	{
		foreach (global::ScientistNPC scientistNPC in this.activeScientists)
		{
			if (!(scientistNPC == null))
			{
				if (global::BradleyAPC.KillScientistsOnBradleyDeath)
				{
					scientistNPC.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				else
				{
					scientistNPC.Brain.LoadAIDesignAtIndex(1);
				}
			}
		}
		this.activeScientists.Clear();
		this.numberOfScientistsToSpawn = 0;
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x000A5DA8 File Offset: 0x000A3FA8
	private IEnumerator RecallSpawnedScientists()
	{
		if (!this.inDeployedState || this.mountingScientists)
		{
			yield break;
		}
		int num = 0;
		foreach (global::ScientistNPC scientistNPC in this.activeScientists)
		{
			if (!(scientistNPC == null) && scientistNPC.IsAlive())
			{
				num++;
			}
		}
		this.numberOfScientistsToSpawn = 0;
		this.SetMountingScientists(true);
		if (num > 0 && global::BradleyAPC.UseSmokeGrenades)
		{
			this.DropSmokeGrenade(this.ScientistSpawnPoints[0].transform.position, 10f);
			yield return new WaitForSeconds(3f);
		}
		using (List<global::ScientistNPC>.Enumerator enumerator = this.activeScientists.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::ScientistNPC scientistNPC2 = enumerator.Current;
				if (!(scientistNPC2 == null))
				{
					scientistNPC2.Brain.SwitchToState(global::AIState.MoveToVector3, 8);
					scientistNPC2.Brain.Think(0f);
				}
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x000A5DB8 File Offset: 0x000A3FB8
	public void OnScientistMounted(global::ScientistNPC scientist)
	{
		if (scientist == null)
		{
			return;
		}
		global::GameObjectRef item;
		if (this.scientistPrefabLookUp.TryGetValue(scientist.prefabID, out item))
		{
			this.mountedScientistPrefabs.Add(item);
		}
		this.activeScientists.Remove(scientist);
		this.numberOfScientistsToSpawn++;
		Interface.CallHook("OnScientistRecalled", this, scientist);
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x000A5E18 File Offset: 0x000A4018
	public void AddOrUpdateTarget(global::BaseEntity ent, Vector3 pos, float damageFrom = 0f)
	{
		if (ConVar.AI.ignoreplayers && !ent.IsNpc)
		{
			return;
		}
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer == null)
		{
			return;
		}
		if (Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer))
		{
			return;
		}
		if (ent is global::ScientistNPC)
		{
			return;
		}
		global::BradleyAPC.TargetInfo targetInfo = null;
		foreach (global::BradleyAPC.TargetInfo targetInfo2 in this.targetList)
		{
			if (targetInfo2.entity == ent)
			{
				targetInfo = targetInfo2;
				break;
			}
		}
		if (targetInfo == null)
		{
			targetInfo = Facepunch.Pool.Get<global::BradleyAPC.TargetInfo>();
			targetInfo.Setup(ent, UnityEngine.Time.time - 1f);
			this.targetList.Add(targetInfo);
		}
		targetInfo.lastSeenPosition = pos;
		targetInfo.damageReceivedFrom += damageFrom;
	}

	// Token: 0x06001B86 RID: 7046 RVA: 0x000A5EE8 File Offset: 0x000A40E8
	public void UpdateTargetList()
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(base.transform.position, this.searchRange, list, 133120, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			if ((!ConVar.AI.ignoreplayers || baseEntity.IsNpc) && baseEntity is global::BasePlayer)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (!Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer) && !basePlayer.IsDead() && !(basePlayer is global::HumanNPC) && !(basePlayer is global::NPCPlayer) && (!basePlayer.InSafeZone() || basePlayer.IsHostile()) && this.VisibilityTest(baseEntity))
				{
					bool flag = false;
					foreach (global::BradleyAPC.TargetInfo targetInfo in this.targetList)
					{
						if (targetInfo.entity == baseEntity)
						{
							targetInfo.lastSeenTime = UnityEngine.Time.time;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						global::BradleyAPC.TargetInfo targetInfo2 = Facepunch.Pool.Get<global::BradleyAPC.TargetInfo>();
						targetInfo2.Setup(baseEntity, UnityEngine.Time.time);
						this.targetList.Add(targetInfo2);
					}
				}
			}
		}
		for (int i = this.targetList.Count - 1; i >= 0; i--)
		{
			global::BradleyAPC.TargetInfo targetInfo3 = this.targetList[i];
			global::BasePlayer basePlayer2 = targetInfo3.entity as global::BasePlayer;
			if (targetInfo3.entity == null || UnityEngine.Time.time - targetInfo3.lastSeenTime > this.memoryDuration || basePlayer2.IsDead() || (basePlayer2.InSafeZone() && !basePlayer2.IsHostile()) || (ConVar.AI.ignoreplayers && !basePlayer2.IsNpc) || Rust.Ai.SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer2))
			{
				this.targetList.Remove(targetInfo3);
				Facepunch.Pool.Free<global::BradleyAPC.TargetInfo>(ref targetInfo3);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		this.targetList.Sort(new Comparison<global::BradleyAPC.TargetInfo>(this.SortTargets));
		if (this.targetList.Count > 0)
		{
			this.timeSinceValidTarget = 0f;
		}
	}

	// Token: 0x06001B87 RID: 7047 RVA: 0x000A6154 File Offset: 0x000A4354
	public int SortTargets(global::BradleyAPC.TargetInfo t1, global::BradleyAPC.TargetInfo t2)
	{
		return t2.GetPriorityScore(this).CompareTo(t1.GetPriorityScore(this));
	}

	// Token: 0x06001B88 RID: 7048 RVA: 0x000A6178 File Offset: 0x000A4378
	public Vector3 GetAimPoint(global::BaseEntity ent)
	{
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null)
		{
			return basePlayer.eyes.position;
		}
		return ent.CenterPoint();
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x000A61A8 File Offset: 0x000A43A8
	public bool VisibilityTest(global::BaseEntity ent)
	{
		if (ent == null)
		{
			return false;
		}
		if (Vector3.Distance(ent.transform.position, base.transform.position) >= this.viewDistance)
		{
			return false;
		}
		bool flag;
		if (ent is global::BasePlayer)
		{
			global::BasePlayer basePlayer = ent as global::BasePlayer;
			Vector3 position = this.mainTurret.transform.position;
			flag = (base.IsVisible(basePlayer.eyes.position, position, float.PositiveInfinity) || base.IsVisible(basePlayer.transform.position + Vector3.up * 0.1f, position, float.PositiveInfinity));
			if (!flag && basePlayer.isMounted && basePlayer.GetMounted().VehicleParent() != null && basePlayer.GetMounted().VehicleParent().AlwaysAllowBradleyTargeting)
			{
				flag = base.IsVisible(basePlayer.GetMounted().VehicleParent().bounds.center, position, float.PositiveInfinity);
			}
			if (flag)
			{
				flag = !UnityEngine.Physics.SphereCast(new Ray(position, Vector3Ex.Direction(basePlayer.eyes.position, position)), 0.05f, Vector3.Distance(basePlayer.eyes.position, position), 10551297);
			}
		}
		else
		{
			Debug.LogWarning("Standard vis test!");
			flag = base.IsVisible(ent.CenterPoint(), float.PositiveInfinity);
		}
		object obj = Interface.CallHook("CanBradleyApcTarget", this, ent);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return flag;
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x000A6320 File Offset: 0x000A4520
	public void UpdateTargetVisibilities()
	{
		foreach (global::BradleyAPC.TargetInfo targetInfo in this.targetList)
		{
			if (targetInfo.IsValid() && this.VisibilityTest(targetInfo.entity))
			{
				targetInfo.lastSeenTime = UnityEngine.Time.time;
				targetInfo.lastSeenPosition = targetInfo.entity.transform.position;
			}
		}
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000A63A4 File Offset: 0x000A45A4
	public void DoWeaponAiming()
	{
		this.desiredAimVector = ((this.mainGunTarget != null) ? (this.GetAimPoint(this.mainGunTarget) - this.mainTurretEyePos.transform.position).normalized : this.desiredAimVector);
		global::BaseEntity baseEntity = null;
		if (this.targetList.Count > 0)
		{
			if (this.targetList.Count > 1 && this.targetList[1].IsValid() && this.targetList[1].IsVisible())
			{
				baseEntity = this.targetList[1].entity;
			}
			else if (this.targetList[0].IsValid() && this.targetList[0].IsVisible())
			{
				baseEntity = this.targetList[0].entity;
			}
		}
		this.desiredTopTurretAimVector = ((baseEntity != null) ? (this.GetAimPoint(baseEntity) - this.topTurretEyePos.transform.position).normalized : base.transform.forward);
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x000A64CC File Offset: 0x000A46CC
	public void DoWeapons()
	{
		if (this.mainGunTarget != null && Vector3.Dot(this.turretAimVector, (this.GetAimPoint(this.mainGunTarget) - this.mainTurretEyePos.transform.position).normalized) >= 0.99f)
		{
			bool flag = this.VisibilityTest(this.mainGunTarget);
			float num = Vector3.Distance(this.mainGunTarget.transform.position, base.transform.position);
			if (UnityEngine.Time.time > this.nextCoaxTime && flag && num <= 40f)
			{
				this.numCoaxBursted++;
				this.FireGun(this.GetAimPoint(this.mainGunTarget), 3f, true);
				this.nextCoaxTime = UnityEngine.Time.time + this.coaxFireRate;
				if (this.numCoaxBursted >= this.coaxBurstLength)
				{
					this.nextCoaxTime = UnityEngine.Time.time + 1f;
					this.numCoaxBursted = 0;
				}
			}
			if (num >= 10f && flag)
			{
				this.FireGunTest();
			}
		}
		if (this.targetList.Count > 1)
		{
			global::BaseEntity entity = this.targetList[1].entity;
			if (entity != null && UnityEngine.Time.time > this.nextTopTurretTime && this.VisibilityTest(entity))
			{
				this.FireGun(this.GetAimPoint(this.targetList[1].entity), 3f, false);
				this.nextTopTurretTime = UnityEngine.Time.time + this.topTurretFireRate;
			}
		}
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x000A6658 File Offset: 0x000A4858
	public void FireGun(Vector3 targetPos, float aimCone, bool isCoax)
	{
		this.deployedTimeSinceBradleyAttackedTarget = 0f;
		Transform transform = isCoax ? this.coaxMuzzle : this.topTurretMuzzle;
		Vector3 vector = transform.transform.position - transform.forward * 0.25f;
		Vector3 normalized = (targetPos - vector).normalized;
		Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(aimCone, normalized, true);
		targetPos = vector + modifiedAimConeDirection * 300f;
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(vector, modifiedAimConeDirection), 0f, list, 300f, 1220225809, QueryTriggerInteraction.UseGlobal, null);
		for (int i = 0; i < list.Count; i++)
		{
			RaycastHit hit = list[i];
			global::BaseEntity entity = hit.GetEntity();
			if ((!(entity != null) || (!(entity == this) && !entity.EqualNetID(this))) && !(entity is global::ScientistNPC))
			{
				global::BaseCombatEntity baseCombatEntity = entity as global::BaseCombatEntity;
				if (baseCombatEntity != null)
				{
					this.ApplyDamage(baseCombatEntity, hit.point, modifiedAimConeDirection);
				}
				if (!(entity != null) || entity.ShouldBlockProjectiles())
				{
					targetPos = hit.point;
					break;
				}
			}
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_FireGun"), isCoax, targetPos);
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
	}

	// Token: 0x06001B8E RID: 7054 RVA: 0x000A67AC File Offset: 0x000A49AC
	public void ApplyDamage(global::BaseCombatEntity entity, Vector3 point, Vector3 normal)
	{
		float damageAmount = this.bulletDamage * UnityEngine.Random.Range(0.9f, 1.1f);
		global::HitInfo info = new global::HitInfo(this, entity, Rust.DamageType.Bullet, damageAmount, point);
		entity.OnAttacked(info);
		if (entity is global::BasePlayer || entity is global::BaseNpc)
		{
			global::Effect.server.ImpactEffect(new global::HitInfo
			{
				HitPositionWorld = point,
				HitNormalWorld = -normal,
				HitMaterial = global::StringPool.Get("Flesh")
			}, null);
		}
	}

	// Token: 0x06001B8F RID: 7055 RVA: 0x000A6824 File Offset: 0x000A4A24
	public void AimWeaponAt(Transform weaponYaw, Transform weaponPitch, Vector3 direction, float minPitch = -360f, float maxPitch = 360f, float maxYaw = 360f, Transform parentOverride = null)
	{
		Vector3 forward = weaponYaw.parent.InverseTransformDirection(direction);
		Quaternion localRotation = Quaternion.LookRotation(forward);
		Vector3 eulerAngles = localRotation.eulerAngles;
		for (int i = 0; i < 3; i++)
		{
			eulerAngles[i] -= ((eulerAngles[i] > 180f) ? 360f : 0f);
		}
		Quaternion localRotation2 = Quaternion.Euler(0f, Mathf.Clamp(eulerAngles.y, -maxYaw, maxYaw), 0f);
		Quaternion localRotation3 = Quaternion.Euler(Mathf.Clamp(eulerAngles.x, minPitch, maxPitch), 0f, 0f);
		if (weaponYaw == null && weaponPitch != null)
		{
			weaponPitch.transform.localRotation = localRotation3;
			return;
		}
		if (weaponPitch == null && weaponYaw != null)
		{
			weaponYaw.transform.localRotation = localRotation;
			return;
		}
		weaponYaw.transform.localRotation = localRotation2;
		weaponPitch.transform.localRotation = localRotation3;
	}

	// Token: 0x06001B90 RID: 7056 RVA: 0x000A6928 File Offset: 0x000A4B28
	public void LateUpdate()
	{
		float num = UnityEngine.Time.time - this.lastLateUpdate;
		this.lastLateUpdate = UnityEngine.Time.time;
		if (base.isServer)
		{
			float num2 = 2.0943952f;
			this.turretAimVector = Vector3.RotateTowards(this.turretAimVector, this.desiredAimVector, num2 * num, 0f);
		}
		else
		{
			this.turretAimVector = Vector3.Lerp(this.turretAimVector, this.desiredAimVector, UnityEngine.Time.deltaTime * 10f);
		}
		this.AimWeaponAt(this.mainTurret, this.coaxPitch, this.turretAimVector, -90f, 90f, 360f, null);
		this.AimWeaponAt(this.mainTurret, this.CannonPitch, this.turretAimVector, -90f, 7f, 360f, null);
		this.topTurretAimVector = Vector3.Lerp(this.topTurretAimVector, this.desiredTopTurretAimVector, UnityEngine.Time.deltaTime * 5f);
		this.AimWeaponAt(this.topTurretYaw, this.topTurretPitch, this.topTurretAimVector, -360f, 360f, 360f, this.mainTurret);
	}

	// Token: 0x04000BDC RID: 3036
	[Header("Sound")]
	public global::BlendedLoopEngineSound engineSound;

	// Token: 0x04000BDD RID: 3037
	public global::SoundDefinition treadLoopDef;

	// Token: 0x04000BDE RID: 3038
	public AnimationCurve treadGainCurve;

	// Token: 0x04000BDF RID: 3039
	public AnimationCurve treadPitchCurve;

	// Token: 0x04000BE0 RID: 3040
	public AnimationCurve treadFreqCurve;

	// Token: 0x04000BE1 RID: 3041
	private global::Sound treadLoop;

	// Token: 0x04000BE2 RID: 3042
	private global::SoundModulation.Modulator treadGain;

	// Token: 0x04000BE3 RID: 3043
	private global::SoundModulation.Modulator treadPitch;

	// Token: 0x04000BE4 RID: 3044
	public global::SoundDefinition chasisLurchSoundDef;

	// Token: 0x04000BE5 RID: 3045
	public float chasisLurchAngleDelta = 2f;

	// Token: 0x04000BE6 RID: 3046
	public float chasisLurchSpeedDelta = 2f;

	// Token: 0x04000BE7 RID: 3047
	public float lastAngle;

	// Token: 0x04000BE8 RID: 3048
	public float lastSpeed;

	// Token: 0x04000BE9 RID: 3049
	public global::SoundDefinition turretTurnLoopDef;

	// Token: 0x04000BEA RID: 3050
	public float turretLoopGainSpeed = 3f;

	// Token: 0x04000BEB RID: 3051
	public float turretLoopPitchSpeed = 3f;

	// Token: 0x04000BEC RID: 3052
	public float turretLoopMinAngleDelta;

	// Token: 0x04000BED RID: 3053
	public float turretLoopMaxAngleDelta = 10f;

	// Token: 0x04000BEE RID: 3054
	public float turretLoopPitchMin = 0.5f;

	// Token: 0x04000BEF RID: 3055
	public float turretLoopPitchMax = 1f;

	// Token: 0x04000BF0 RID: 3056
	public float turretLoopGainThreshold = 0.0001f;

	// Token: 0x04000BF1 RID: 3057
	private global::Sound turretTurnLoop;

	// Token: 0x04000BF2 RID: 3058
	private global::SoundModulation.Modulator turretTurnLoopGain;

	// Token: 0x04000BF3 RID: 3059
	private global::SoundModulation.Modulator turretTurnLoopPitch;

	// Token: 0x04000BF4 RID: 3060
	public float enginePitch = 0.9f;

	// Token: 0x04000BF5 RID: 3061
	public float rpmMultiplier = 0.6f;

	// Token: 0x04000BF6 RID: 3062
	private global::TreadAnimator treadAnimator;

	// Token: 0x04000BF7 RID: 3063
	[Header("Wheels")]
	public WheelCollider[] leftWheels;

	// Token: 0x04000BF8 RID: 3064
	public WheelCollider[] rightWheels;

	// Token: 0x04000BF9 RID: 3065
	[Header("Movement Config")]
	public float moveForceMax = 2000f;

	// Token: 0x04000BFA RID: 3066
	public float brakeForce = 100f;

	// Token: 0x04000BFB RID: 3067
	public float turnForce = 2000f;

	// Token: 0x04000BFC RID: 3068
	public float sideStiffnessMax = 1f;

	// Token: 0x04000BFD RID: 3069
	public float sideStiffnessMin = 0.5f;

	// Token: 0x04000BFE RID: 3070
	public Transform centerOfMass;

	// Token: 0x04000BFF RID: 3071
	public float stoppingDist = 5f;

	// Token: 0x04000C00 RID: 3072
	[Header("Control")]
	public float throttle = 1f;

	// Token: 0x04000C01 RID: 3073
	public float turning;

	// Token: 0x04000C02 RID: 3074
	public float rightThrottle;

	// Token: 0x04000C03 RID: 3075
	public float leftThrottle;

	// Token: 0x04000C04 RID: 3076
	public bool brake;

	// Token: 0x04000C05 RID: 3077
	[Header("Other")]
	public Rigidbody myRigidBody;

	// Token: 0x04000C06 RID: 3078
	public Collider myCollider;

	// Token: 0x04000C07 RID: 3079
	public Vector3 destination;

	// Token: 0x04000C08 RID: 3080
	public Vector3 finalDestination;

	// Token: 0x04000C09 RID: 3081
	public Transform followTest;

	// Token: 0x04000C0A RID: 3082
	public global::TriggerHurtEx impactDamager;

	// Token: 0x04000C0B RID: 3083
	[Header("Weapons")]
	public Transform mainTurretEyePos;

	// Token: 0x04000C0C RID: 3084
	public Transform mainTurret;

	// Token: 0x04000C0D RID: 3085
	public Transform CannonPitch;

	// Token: 0x04000C0E RID: 3086
	public Transform CannonMuzzle;

	// Token: 0x04000C0F RID: 3087
	public Transform coaxPitch;

	// Token: 0x04000C10 RID: 3088
	public Transform coaxMuzzle;

	// Token: 0x04000C11 RID: 3089
	public Transform topTurretEyePos;

	// Token: 0x04000C12 RID: 3090
	public Transform topTurretYaw;

	// Token: 0x04000C13 RID: 3091
	public Transform topTurretPitch;

	// Token: 0x04000C14 RID: 3092
	public Transform topTurretMuzzle;

	// Token: 0x04000C15 RID: 3093
	public global::GameObjectRef SmokeGrenadePrefab;

	// Token: 0x04000C16 RID: 3094
	public Vector3 turretAimVector = Vector3.forward;

	// Token: 0x04000C17 RID: 3095
	public Vector3 desiredAimVector = Vector3.forward;

	// Token: 0x04000C18 RID: 3096
	public Vector3 topTurretAimVector = Vector3.forward;

	// Token: 0x04000C19 RID: 3097
	public Vector3 desiredTopTurretAimVector = Vector3.forward;

	// Token: 0x04000C1A RID: 3098
	[Header("Effects")]
	public global::GameObjectRef explosionEffect;

	// Token: 0x04000C1B RID: 3099
	public global::GameObjectRef servergibs;

	// Token: 0x04000C1C RID: 3100
	public global::GameObjectRef fireBall;

	// Token: 0x04000C1D RID: 3101
	public global::GameObjectRef crateToDrop;

	// Token: 0x04000C1E RID: 3102
	public global::GameObjectRef debrisFieldMarker;

	// Token: 0x04000C1F RID: 3103
	[Header("Loot")]
	public int maxCratesToSpawn;

	// Token: 0x04000C20 RID: 3104
	[Header("Spline")]
	public float splineMovementSpeed = 2f;

	// Token: 0x04000C21 RID: 3105
	public Vector3 splineOffset;

	// Token: 0x04000C22 RID: 3106
	[Header("Other")]
	public int patrolPathIndex;

	// Token: 0x04000C23 RID: 3107
	public global::IAIPath patrolPath;

	// Token: 0x04000C24 RID: 3108
	public bool DoAI = true;

	// Token: 0x04000C25 RID: 3109
	public global::GameObjectRef mainCannonMuzzleFlash;

	// Token: 0x04000C26 RID: 3110
	public global::GameObjectRef mainCannonProjectile;

	// Token: 0x04000C27 RID: 3111
	public float recoilScale = 200f;

	// Token: 0x04000C28 RID: 3112
	public NavMeshPath navMeshPath;

	// Token: 0x04000C29 RID: 3113
	public int navMeshPathIndex;

	// Token: 0x04000C2A RID: 3114
	private global::SimpleSplineTranslator splineTranslator;

	// Token: 0x04000C2B RID: 3115
	private LayerMask obstacleHitMask;

	// Token: 0x04000C2C RID: 3116
	private TimeSince timeSinceSeemingStuck;

	// Token: 0x04000C2D RID: 3117
	private TimeSince timeSinceStuckReverseStart;

	// Token: 0x04000C2E RID: 3118
	public const string PREFAB_PATH = "assets/prefabs/npc/m2bradley/bradleyapc.prefab";

	// Token: 0x04000C2F RID: 3119
	public float nextFireTime = 10f;

	// Token: 0x04000C30 RID: 3120
	public int numBursted;

	// Token: 0x04000C31 RID: 3121
	public float nextPatrolTime;

	// Token: 0x04000C32 RID: 3122
	public float nextEngagementPathTime;

	// Token: 0x04000C33 RID: 3123
	public float currentSpeedZoneLimit;

	// Token: 0x04000C34 RID: 3124
	[Header("Pathing")]
	public List<Vector3> currentPath;

	// Token: 0x04000C35 RID: 3125
	public int currentPathIndex;

	// Token: 0x04000C36 RID: 3126
	public bool pathLooping;

	// Token: 0x04000C37 RID: 3127
	private bool followingSpine;

	// Token: 0x04000C38 RID: 3128
	private int splineId = -1;

	// Token: 0x04000C39 RID: 3129
	private global::WorldSpline spline;

	// Token: 0x04000C3A RID: 3130
	private int entryDirection = 1;

	// Token: 0x04000C3B RID: 3131
	private TimeSince lastJoinedSpline;

	// Token: 0x04000C3C RID: 3132
	private float lastDist;

	// Token: 0x04000C3D RID: 3133
	[Header("Scientists")]
	public GameObject AIRoot;

	// Token: 0x04000C3E RID: 3134
	public global::GameObjectRef MonumentScientistPrefab;

	// Token: 0x04000C3F RID: 3135
	public global::GameObjectRef RoadScientistPrefab;

	// Token: 0x04000C40 RID: 3136
	public int ScientistSpawnCount = 4;

	// Token: 0x04000C41 RID: 3137
	public float ScientistSpawnRadius = 3f;

	// Token: 0x04000C42 RID: 3138
	public List<GameObject> ScientistSpawnPoints = new List<GameObject>();

	// Token: 0x04000C43 RID: 3139
	public List<global::BradleyAPC.ScientistSpawnGroup> ScientistSpawns = new List<global::BradleyAPC.ScientistSpawnGroup>();

	// Token: 0x04000C44 RID: 3140
	public bool SetScientistChaseBasedOnWeapon = true;

	// Token: 0x04000C45 RID: 3141
	[ServerVar]
	public static float DeployHealthRangeMin = 0.4f;

	// Token: 0x04000C46 RID: 3142
	[ServerVar]
	public static float DeployHealthRangeMax = 0.5f;

	// Token: 0x04000C47 RID: 3143
	[ServerVar]
	public static float DeployAttackDistanceMax = 50f;

	// Token: 0x04000C48 RID: 3144
	[ServerVar]
	public static float DeployInterval = 1f;

	// Token: 0x04000C49 RID: 3145
	[ServerVar]
	public static float DeployOnDamageCheckInterval = 1f;

	// Token: 0x04000C4A RID: 3146
	[ServerVar]
	public static float ScientistRedeploymentMinInterval = 60f;

	// Token: 0x04000C4B RID: 3147
	[ServerVar]
	public static float MountAfterNotAttackedDuration = 180f;

	// Token: 0x04000C4C RID: 3148
	[ServerVar]
	public static float MountAfterNotTargetsDuration = 60f;

	// Token: 0x04000C4D RID: 3149
	[ServerVar]
	public static float MountAfterNotFiredDuration = 60f;

	// Token: 0x04000C4E RID: 3150
	[ServerVar]
	public static bool UseSmokeGrenades = true;

	// Token: 0x04000C4F RID: 3151
	[ServerVar]
	public static bool KillScientistsOnBradleyDeath = false;

	// Token: 0x04000C50 RID: 3152
	[HideInInspector]
	public bool RoadSpawned = true;

	// Token: 0x04000C51 RID: 3153
	private List<global::ScientistNPC> activeScientists = new List<global::ScientistNPC>();

	// Token: 0x04000C52 RID: 3154
	private List<global::GameObjectRef> mountedScientistPrefabs = new List<global::GameObjectRef>();

	// Token: 0x04000C53 RID: 3155
	private List<Vector3> scientistSpawnPositions = new List<Vector3>();

	// Token: 0x04000C54 RID: 3156
	private int numberOfScientistsToSpawn;

	// Token: 0x04000C55 RID: 3157
	private TimeSince timeSinceScientistDeploy;

	// Token: 0x04000C56 RID: 3158
	private TimeSince timeSinceDeployCheck;

	// Token: 0x04000C57 RID: 3159
	private TimeSince timeSinceValidTarget;

	// Token: 0x04000C58 RID: 3160
	private TimeSince deployedTimeSinceBradleyAttackedTarget;

	// Token: 0x04000C59 RID: 3161
	private static int walkableAreaMask;

	// Token: 0x04000C5A RID: 3162
	private bool mountingScientists;

	// Token: 0x04000C5B RID: 3163
	private bool inDeployedState;

	// Token: 0x04000C5C RID: 3164
	private bool deployingScientists;

	// Token: 0x04000C5D RID: 3165
	private Dictionary<uint, global::GameObjectRef> scientistPrefabLookUp = new Dictionary<uint, global::GameObjectRef>();

	// Token: 0x04000C5E RID: 3166
	[Header("Targeting")]
	public float viewDistance = 100f;

	// Token: 0x04000C5F RID: 3167
	public float searchRange = 100f;

	// Token: 0x04000C60 RID: 3168
	public float searchFrequency = 2f;

	// Token: 0x04000C61 RID: 3169
	public float memoryDuration = 20f;

	// Token: 0x04000C62 RID: 3170
	public static float sightUpdateRate = 0.5f;

	// Token: 0x04000C63 RID: 3171
	public List<global::BradleyAPC.TargetInfo> targetList = new List<global::BradleyAPC.TargetInfo>();

	// Token: 0x04000C64 RID: 3172
	public global::BaseCombatEntity mainGunTarget;

	// Token: 0x04000C65 RID: 3173
	[Header("Coax")]
	public float coaxFireRate = 0.06667f;

	// Token: 0x04000C66 RID: 3174
	public int coaxBurstLength = 10;

	// Token: 0x04000C67 RID: 3175
	public float coaxAimCone = 3f;

	// Token: 0x04000C68 RID: 3176
	public float bulletDamage = 15f;

	// Token: 0x04000C69 RID: 3177
	[Header("TopTurret")]
	public float topTurretFireRate = 0.25f;

	// Token: 0x04000C6A RID: 3178
	public float nextCoaxTime;

	// Token: 0x04000C6B RID: 3179
	public int numCoaxBursted;

	// Token: 0x04000C6C RID: 3180
	public float nextTopTurretTime = 0.3f;

	// Token: 0x04000C6D RID: 3181
	public global::GameObjectRef gun_fire_effect;

	// Token: 0x04000C6E RID: 3182
	public global::GameObjectRef bulletEffect;

	// Token: 0x04000C6F RID: 3183
	public float lastLateUpdate;

	// Token: 0x02000164 RID: 356
	[Serializable]
	public class ScientistSpawnGroup
	{
		// Token: 0x04000C70 RID: 3184
		public float BradleyHealth;

		// Token: 0x04000C71 RID: 3185
		public List<global::GameObjectRef> SpawnPrefabs;

		// Token: 0x04000C72 RID: 3186
		public bool Spawned;
	}

	// Token: 0x02000165 RID: 357
	[Serializable]
	public class TargetInfo : Facepunch.Pool.IPooled
	{
		// Token: 0x06001B95 RID: 7061 RVA: 0x000A6CD8 File Offset: 0x000A4ED8
		public void EnterPool()
		{
			this.entity = null;
			this.lastSeenPosition = Vector3.zero;
			this.lastSeenTime = 0f;
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x000A6CF8 File Offset: 0x000A4EF8
		public void Setup(global::BaseEntity ent, float time)
		{
			this.entity = ent;
			this.lastSeenTime = time;
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x000A6D08 File Offset: 0x000A4F08
		public void LeavePool()
		{
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x000A6D0C File Offset: 0x000A4F0C
		public float GetPriorityScore(global::BradleyAPC apc)
		{
			global::BasePlayer basePlayer = this.entity as global::BasePlayer;
			if (basePlayer)
			{
				float value = Vector3.Distance(this.entity.transform.position, apc.transform.position);
				float num = (1f - Mathf.InverseLerp(10f, 80f, value)) * 50f;
				float value2 = (basePlayer.GetHeldEntity() == null) ? 0f : basePlayer.GetHeldEntity().hostileScore;
				float num2 = Mathf.InverseLerp(4f, 20f, value2) * 100f;
				float num3 = Mathf.InverseLerp(10f, 3f, UnityEngine.Time.time - this.lastSeenTime) * 100f;
				float num4 = Mathf.InverseLerp(0f, 100f, this.damageReceivedFrom) * 50f;
				return num + num2 + num4 + num3;
			}
			return 0f;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000A6DF4 File Offset: 0x000A4FF4
		public bool IsVisible()
		{
			return this.lastSeenTime != -1f && UnityEngine.Time.time - this.lastSeenTime < global::BradleyAPC.sightUpdateRate * 2f;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x000A6E20 File Offset: 0x000A5020
		public bool IsValid()
		{
			return this.entity != null;
		}

		// Token: 0x04000C73 RID: 3187
		public float damageReceivedFrom;

		// Token: 0x04000C74 RID: 3188
		public global::BaseEntity entity;

		// Token: 0x04000C75 RID: 3189
		public float lastSeenTime;

		// Token: 0x04000C76 RID: 3190
		public Vector3 lastSeenPosition;
	}
}
