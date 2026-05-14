using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using ProtoBuf;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018F2 RID: 6386
	[global::SoftRequireComponent(typeof(NavMeshAgent))]
	public class LimitedTurnNavAgent : global::EntityComponent<global::BaseEntity>
	{
		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060092D8 RID: 37592 RVA: 0x003438C8 File Offset: 0x00341AC8
		// (set) Token: 0x060092D9 RID: 37593 RVA: 0x003438EC File Offset: 0x00341AEC
		public bool IsSwimming
		{
			get
			{
				return base.baseEntity.flags.HasFlag(global::BaseEntity.Flags.Reserved1);
			}
			private set
			{
				base.baseEntity.SetFlag(global::BaseEntity.Flags.Reserved1, value, false, true);
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060092DA RID: 37594 RVA: 0x00343904 File Offset: 0x00341B04
		// (set) Token: 0x060092DB RID: 37595 RVA: 0x00343928 File Offset: 0x00341B28
		public bool IsJumping
		{
			get
			{
				return base.baseEntity.flags.HasFlag(global::BaseEntity.Flags.Reserved2);
			}
			set
			{
				base.baseEntity.SetFlag(global::BaseEntity.Flags.Reserved2, value, false, true);
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060092DC RID: 37596 RVA: 0x00343940 File Offset: 0x00341B40
		public Vector3 NavPosition
		{
			get
			{
				return this.agent.nextPosition;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060092DD RID: 37597 RVA: 0x00343950 File Offset: 0x00341B50
		public bool IsSprinting
		{
			get
			{
				return this.curSpeed >= this.sprintSpeed;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060092DE RID: 37598 RVA: 0x00343964 File Offset: 0x00341B64
		public bool isPaused
		{
			get
			{
				return this.movementLock.IsLocked;
			}
		}

		// Token: 0x060092DF RID: 37599 RVA: 0x00343974 File Offset: 0x00341B74
		public LockState.LockHandle Pause()
		{
			if (!this.movementLock.IsLocked)
			{
				this.OnPaused();
			}
			return this.movementLock.AddLock();
		}

		// Token: 0x060092E0 RID: 37600 RVA: 0x00343994 File Offset: 0x00341B94
		public bool Unpause(ref LockState.LockHandle handle)
		{
			bool result = this.movementLock.RemoveLock(ref handle);
			if (!this.movementLock.IsLocked)
			{
				this.OnUnpaused();
			}
			return result;
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060092E1 RID: 37601 RVA: 0x003439B8 File Offset: 0x00341BB8
		public bool IsNavmeshReady
		{
			get
			{
				return this.isNavMeshReady;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060092E2 RID: 37602 RVA: 0x003439C0 File Offset: 0x00341BC0
		public Vector3? lastValidDestination
		{
			get
			{
				if (this.lastValidPath.Count <= 0)
				{
					return null;
				}
				List<Vector3> lastValidPath = this.lastValidPath;
				return new Vector3?(lastValidPath[lastValidPath.Count - 1]);
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060092E3 RID: 37603 RVA: 0x00343A00 File Offset: 0x00341C00
		// (set) Token: 0x060092E4 RID: 37604 RVA: 0x00343A08 File Offset: 0x00341C08
		public List<Vector3> lastValidPath { get; private set; } = new List<Vector3>();

		// Token: 0x060092E5 RID: 37605 RVA: 0x00343A14 File Offset: 0x00341C14
		public void Move(Vector3 offset)
		{
			using (TimeWarning.New("LimitedTurnNavAgent:Move", 0))
			{
				this.agent.Move(offset);
				this.lastFrameCall = new int?(UnityEngine.Time.frameCount);
				if (this.canSwim)
				{
					Vector3 nextPosition = this.agent.nextPosition;
					global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(nextPosition, false, false, null);
					this.IsSwimming = (waterInfo.currentDepth > this.desiredSwimDepth.Value);
					if (this.IsSwimming)
					{
						nextPosition.y = base.baseEntity.transform.position.y;
						nextPosition.y = Mathf.MoveTowards(nextPosition.y, waterInfo.surfaceLevel - this.desiredSwimDepth.Value, 1f * UnityEngine.Time.deltaTime);
						nextPosition.y = Mathf.Max(nextPosition.y, waterInfo.terrainHeight);
						base.baseEntity.ServerNavMeshPos = nextPosition;
					}
					else
					{
						base.baseEntity.ServerNavMeshPos = this.agent.nextPosition;
					}
				}
				else
				{
					this.IsSwimming = false;
					base.baseEntity.ServerNavMeshPos = this.agent.nextPosition;
				}
				if (this.canOpenDoors)
				{
					using (PooledList<global::NPCDoorTriggerBox> pooledList = Facepunch.Pool.Get<PooledList<global::NPCDoorTriggerBox>>())
					{
						global::NPCDoorTriggerBox.AllDoors.GetNeighboors(base.baseEntity.transform.position, pooledList);
						foreach (global::NPCDoorTriggerBox npcdoorTriggerBox in pooledList)
						{
							npcdoorTriggerBox.TryOpenDoorFor(base.baseEntity);
						}
					}
				}
			}
		}

		// Token: 0x060092E6 RID: 37606 RVA: 0x00343BF4 File Offset: 0x00341DF4
		public void ResetPath()
		{
			using (TimeWarning.New("LimitedTurnNavAgent:ResetPath", 0))
			{
				this.shouldStopAtDestination = true;
				this.acceleration.Reset();
				this.deceleration.Reset();
				this.currentDeviation = 0f;
				this.SetSpeed(0f);
				if (this.agent.hasPath)
				{
					this.agent.ResetPath();
				}
			}
		}

		// Token: 0x060092E7 RID: 37607 RVA: 0x00343C74 File Offset: 0x00341E74
		public bool CanReach(Vector3 location, bool updateLastValidPath = false)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:CanReach", 0))
			{
				Vector3 vector;
				if (!this.IsPositionOnNavmesh(location, out vector))
				{
					this.DebugShowFailedPath(new Vector3?(location), null);
					result = false;
				}
				else if (!this.CalculatePathCustom(vector, LimitedTurnNavAgent.path))
				{
					result = false;
				}
				else
				{
					bool flag = LimitedTurnNavAgent.path.status == NavMeshPathStatus.PathComplete;
					if (!flag)
					{
						this.DebugShowFailedPath(new Vector3?(vector), LimitedTurnNavAgent.path);
					}
					else if (updateLastValidPath)
					{
						LimitedTurnNavAgent.path.GetCornersNonAllocAsList(this.lastValidPath);
					}
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x060092E8 RID: 37608 RVA: 0x00343D10 File Offset: 0x00341F10
		public bool SetDestination(Vector3 newDestination, bool allowPartialPaths = false)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:SetDestination", 0))
			{
				if (this.shouldStopAtDestination && this.agent.hasPath && Vector3.Distance(this.agent.destination, newDestination) < 1f)
				{
					result = true;
				}
				else if (!this.CalculatePathCustom(newDestination, LimitedTurnNavAgent.path))
				{
					result = false;
				}
				else if (!allowPartialPaths && LimitedTurnNavAgent.path.status != NavMeshPathStatus.PathComplete)
				{
					result = false;
				}
				else
				{
					this.SetPath(LimitedTurnNavAgent.path);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060092E9 RID: 37609 RVA: 0x00343DAC File Offset: 0x00341FAC
		public override void InitShared()
		{
			base.InitShared();
			if (LimitedTurnNavAgent.path == null)
			{
				LimitedTurnNavAgent.path = new NavMeshPath();
			}
		}

		// Token: 0x060092EA RID: 37610 RVA: 0x00343DC8 File Offset: 0x00341FC8
		private void OnPaused()
		{
			if (this.agent.enabled && this.agent.isOnNavMesh)
			{
				this.ResetPath();
			}
		}

		// Token: 0x060092EB RID: 37611 RVA: 0x00343DEC File Offset: 0x00341FEC
		private void OnUnpaused()
		{
		}

		// Token: 0x060092EC RID: 37612 RVA: 0x00343DF0 File Offset: 0x00341FF0
		public bool SetPath(NavMeshPath newPath)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:SetPath", 0))
			{
				if (this.agent.path == newPath)
				{
					result = true;
				}
				else if (!this.agent.SetPath(newPath))
				{
					result = false;
				}
				else
				{
					this.cachedPathLength = newPath.GetPathLength();
					newPath.GetCornersNonAllocAsList(this.lastValidPath);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060092ED RID: 37613 RVA: 0x00343E64 File Offset: 0x00342064
		private void DebugShowFailedPath(Vector3? destination, NavMeshPath failedPath = null)
		{
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060092EE RID: 37614 RVA: 0x00343E68 File Offset: 0x00342068
		private float AngularSpeed
		{
			get
			{
				if (this.overrideAngularSpeed == null)
				{
					return this.agent.angularSpeed;
				}
				return this.overrideAngularSpeed.Value;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060092EF RID: 37615 RVA: 0x00343E90 File Offset: 0x00342090
		public float RemainingDistance
		{
			get
			{
				return this.agent.remainingDistance;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060092F0 RID: 37616 RVA: 0x00343EA0 File Offset: 0x003420A0
		public bool IsFollowingPath
		{
			get
			{
				return this.agent.hasPath && this.agent.remainingDistance > (this.shouldStopAtDestination ? 0.05f : this.maxTurnRadius);
			}
		}

		// Token: 0x060092F1 RID: 37617 RVA: 0x00343ED4 File Offset: 0x003420D4
		private float GetSpeedForGait(LimitedTurnNavAgent.Speeds gait)
		{
			switch (gait)
			{
			case LimitedTurnNavAgent.Speeds.Sneak:
				return this.sneakSpeed;
			case LimitedTurnNavAgent.Speeds.Walk:
				return this.walkSpeed;
			case LimitedTurnNavAgent.Speeds.Jog:
				return this.jogSpeed;
			case LimitedTurnNavAgent.Speeds.Run:
				return this.runSpeed;
			case LimitedTurnNavAgent.Speeds.Sprint:
				return this.sprintSpeed;
			case LimitedTurnNavAgent.Speeds.FullSprint:
				return this.fullSprintSpeed;
			default:
				return this.walkSpeed;
			}
		}

		// Token: 0x060092F2 RID: 37618 RVA: 0x00343F34 File Offset: 0x00342134
		public void SetSpeed(LimitedTurnNavAgent.Speeds gait)
		{
			this.SetSpeed(this.GetSpeedForGait(gait));
		}

		// Token: 0x060092F3 RID: 37619 RVA: 0x00343F44 File Offset: 0x00342144
		public bool IsSpeedGTE(LimitedTurnNavAgent.Speeds minGait)
		{
			return this.curSpeed >= this.GetSpeedForGait(minGait) - 0.01f;
		}

		// Token: 0x060092F4 RID: 37620 RVA: 0x00343F60 File Offset: 0x00342160
		public void SetSpeed(float speed)
		{
			this.desiredSpeed = speed;
		}

		// Token: 0x060092F5 RID: 37621 RVA: 0x00343F6C File Offset: 0x0034216C
		public void SetSpeedRatio(float ratio, LimitedTurnNavAgent.Speeds minSpeed = LimitedTurnNavAgent.Speeds.Sneak, LimitedTurnNavAgent.Speeds maxSpeed = LimitedTurnNavAgent.Speeds.Sprint, int offset = 0)
		{
			int num = Mathf.FloorToInt(Mathf.Lerp((float)minSpeed, (float)maxSpeed, ratio));
			num = Mathf.Clamp(num + offset, (int)minSpeed, (int)maxSpeed);
			this.SetSpeed((LimitedTurnNavAgent.Speeds)num);
		}

		// Token: 0x060092F6 RID: 37622 RVA: 0x00343F9C File Offset: 0x0034219C
		private void OnEnable()
		{
			LimitedTurnNavAgent.steeringComponents.TryAdd(this);
		}

		// Token: 0x060092F7 RID: 37623 RVA: 0x00343FAC File Offset: 0x003421AC
		private void OnDisable()
		{
			LimitedTurnNavAgent.steeringComponents.Remove(this);
		}

		// Token: 0x060092F8 RID: 37624 RVA: 0x00343FBC File Offset: 0x003421BC
		public static void TickSteering()
		{
			for (int i = LimitedTurnNavAgent.steeringComponents.Count - 1; i >= 0; i--)
			{
				LimitedTurnNavAgent limitedTurnNavAgent = LimitedTurnNavAgent.steeringComponents[i];
				if (limitedTurnNavAgent.IsUnityNull<LimitedTurnNavAgent>() || !limitedTurnNavAgent.baseEntity.IsValid())
				{
					LimitedTurnNavAgent.steeringComponents.RemoveAt(i);
				}
				else
				{
					limitedTurnNavAgent.Tick();
				}
			}
		}

		// Token: 0x060092F9 RID: 37625 RVA: 0x00344014 File Offset: 0x00342214
		private void Tick()
		{
			using (TimeWarning.New("LimitedTurnNavAgent:Tick", 0))
			{
				try
				{
					if (ConVar.AI.move)
					{
						if (!this.isNavMeshReady)
						{
							this.isNavMeshReady = (this.agent != null && this.agent.enabled);
							if (this.isNavMeshReady && !this.agent.isOnNavMesh)
							{
								if (base.baseEntity.ServerNavMeshPos != base.baseEntity.ServerWorldPosition)
								{
									Vector3 serverWorldPosition = base.baseEntity.ServerWorldPosition;
									this.isNavMeshReady = this.agent.Warp(base.baseEntity.ServerNavMeshPos);
									base.baseEntity.ServerWorldPosition = serverWorldPosition;
								}
								else
								{
									this.isNavMeshReady = false;
								}
							}
							if (!this.isNavMeshReady)
							{
								return;
							}
							this.agent.updateRotation = false;
							this.agent.updatePosition = false;
							this.agent.updateUpAxis = false;
							this.agent.isStopped = true;
						}
						if (this.movementLock.IsLocked)
						{
							if (this.previousLocalPosition != null)
							{
								this.curSpeed = (base.baseEntity.transform.localPosition - this.previousLocalPosition.Value).magnitude / UnityEngine.Time.deltaTime;
							}
						}
						else if (this.IsSwimming && this.curSpeed > this.swimSprintSpeed)
						{
							if (ConVar.AI.logIssues)
							{
								Debug.LogError(string.Format("Speed is too high: {0}/{1}", this.curSpeed, this.swimSprintSpeed));
							}
							this.curSpeed = this.swimSpeed;
						}
						else if (!this.IsSwimming && this.curSpeed > this.fullSprintSpeed)
						{
							if (ConVar.AI.logIssues)
							{
								Debug.LogError(string.Format("Speed is too high: {0}/{1}", this.curSpeed, this.fullSprintSpeed));
							}
							this.curSpeed = this.fullSprintSpeed;
						}
						if (!this.movementLock.IsLocked)
						{
							if (this.steeringMode == LimitedTurnNavAgent.SteeringMode.LimitedTurnRate && (!this.shouldStopAtDestination || this.IsFollowingPath))
							{
								this.SteerTowardsWaypoint();
							}
							else if (this.steeringMode == LimitedTurnNavAgent.SteeringMode.FaceTarget && this.IsFollowingPath)
							{
								this.curSpeed = this.desiredSpeed;
								this.agent.isStopped = true;
								Vector3 vector = this.agent.steeringTarget - this.agent.nextPosition;
								Vector3 vector2 = vector.normalized;
								Vector3 vector3 = vector2 * (this.curSpeed * UnityEngine.Time.deltaTime);
								vector3 = Vector3.ClampMagnitude(vector3, vector.magnitude);
								this.Move(vector3);
								if (this.overrideDirection == null)
								{
									SenseComponent senseComponent;
									Vector3 a;
									if (!this.IsSprinting && base.baseEntity.TryGetComponent<SenseComponent>(out senseComponent) && senseComponent.FindTargetLKP(out a, true, false, false))
									{
										Vector3 forward = (a - base.transform.position).NormalizeXZ();
										if (forward.magnitude > 0.001f)
										{
											this.SetRotation(Quaternion.LookRotation(forward));
										}
									}
									else if (vector3.magnitude > 0.001f)
									{
										vector2 = base.baseEntity.NavMeshToWorldSpace.MultiplyVector(vector2);
										Vector3 forward2 = vector2.XZ3D();
										if (forward2.magnitude > 0.001f)
										{
											this.SetRotation(Quaternion.LookRotation(forward2));
										}
									}
								}
							}
							else
							{
								this.curSpeed = Mathf.Max(this.desiredSpeed, this.curSpeed - 10f * UnityEngine.Time.deltaTime);
								this.ResetPath();
							}
						}
						SenseComponent senseComponent2;
						Vector3 a2;
						if (this.overrideDirection != null)
						{
							this.SetDirection(this.overrideDirection.Value);
						}
						else if (this.steeringMode == LimitedTurnNavAgent.SteeringMode.FaceTarget && !this.IsSprinting && base.baseEntity.TryGetComponent<SenseComponent>(out senseComponent2) && senseComponent2.FindTargetLKP(out a2, true, false, true))
						{
							Vector3 direction = (a2 - base.transform.position).NormalizeXZ();
							this.SetDirection(direction);
						}
					}
				}
				finally
				{
					this.previousLocalPosition = new Vector3?(base.baseEntity.transform.localPosition);
				}
			}
		}

		// Token: 0x060092FA RID: 37626 RVA: 0x00344478 File Offset: 0x00342678
		private void SetDirection(Vector3 direction)
		{
			Vector3 forward = direction.XZ3D();
			if (forward.magnitude > 0.001f)
			{
				this.SetRotation(Quaternion.LookRotation(forward));
			}
		}

		// Token: 0x060092FB RID: 37627 RVA: 0x003444A8 File Offset: 0x003426A8
		private void SetRotation(Quaternion rotation)
		{
			base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, rotation, this.AngularSpeed * UnityEngine.Time.deltaTime);
		}

		// Token: 0x060092FC RID: 37628 RVA: 0x003444D4 File Offset: 0x003426D4
		private static float GetBrakingDistance(float speed, float brakingDeceleration)
		{
			float num = speed / Mathf.Max(brakingDeceleration, 0.001f);
			return 0.5f * brakingDeceleration * num * num;
		}

		// Token: 0x060092FD RID: 37629 RVA: 0x003444FC File Offset: 0x003426FC
		private float AdjustSpeedForSwimming(float speed)
		{
			if (!this.IsSwimming || speed <= 0f)
			{
				return speed;
			}
			if (speed >= this.sprintSpeed)
			{
				return this.swimSprintSpeed;
			}
			return this.swimSpeed;
		}

		// Token: 0x060092FE RID: 37630 RVA: 0x00344528 File Offset: 0x00342728
		private void SteerTowardsWaypoint()
		{
			using (TimeWarning.New("SteerTowardsWaypoint", 0))
			{
				Transform transform = base.baseEntity.transform;
				Vector3 vector = (this.agent.steeringTarget - transform.position).normalized;
				if (Mathf.Abs(this.cachedPathLength - Vector3.Distance(transform.position, this.agent.destination)) < 5f)
				{
					vector = Quaternion.AngleAxis(this.currentDeviation, Vector3.up) * vector;
				}
				float num = this.AdjustSpeedForSwimming(this.desiredSpeed);
				if (this.shouldStopAtDestination && this.agent.remainingDistance - this.maxTurnRadius < LimitedTurnNavAgent.GetBrakingDistance(this.curSpeed, this.deceleration.Value))
				{
					this.curSpeed = Mathf.Max(1f, this.curSpeed - this.deceleration.Value * UnityEngine.Time.deltaTime);
				}
				else if (this.curSpeed > num)
				{
					float num2 = (this.curSpeed - num) / this.deceleration.Value;
					float num3 = (this.curSpeed > this.walkSpeed && num2 > 1f) ? 10f : this.deceleration.Value;
					this.curSpeed = Mathf.Max(num, this.curSpeed - num3 * UnityEngine.Time.deltaTime);
				}
				else if (this.curSpeed < num)
				{
					this.curSpeed = Mathf.Min(num, this.curSpeed + this.acceleration.Value * UnityEngine.Time.deltaTime);
				}
				this.agent.isStopped = true;
				if (vector.magnitude >= 0.01f)
				{
					float num4 = this.shouldStopAtDestination ? Mathx.RemapValClamped(this.agent.remainingDistance, this.maxTurnRadius * 2f, 0f, this.maxTurnRadius, 0.001f) : this.maxTurnRadius;
					float num5 = this.curSpeed / num4;
					Vector3 vector2 = Vector3.RotateTowards(transform.forward, vector, num5 * UnityEngine.Time.deltaTime, 0f);
					Vector3 offset = vector2 * (this.curSpeed * UnityEngine.Time.deltaTime);
					transform.rotation = Quaternion.LookRotation(vector2.WithY(0f));
					this.Move(offset);
				}
			}
		}

		// Token: 0x060092FF RID: 37631 RVA: 0x00344790 File Offset: 0x00342990
		public bool IsPositionOnNavmesh(Vector3 position, out Vector3 sample)
		{
			return this.SamplePosition(position, out sample, 0.5f);
		}

		// Token: 0x06009300 RID: 37632 RVA: 0x003447A0 File Offset: 0x003429A0
		public bool SampleGroundPositionWithPhysics(Vector3 position, out RaycastHit hitInfo, float maxDistance = 2f, float radius = 0f, int layerMask = 1503731969)
		{
			bool result;
			using (TimeWarning.New("SampleGroundPositionWithPhysics", 0))
			{
				Vector3 origin = position + Vector3.up * radius * 1.5f;
				float maxDistance2 = maxDistance + radius * 1.5f;
				if (!global::GamePhysics.TraceRealm(global::GamePhysics.Realm.Server, new Ray(origin, Vector3.down), radius, out hitInfo, maxDistance2, layerMask, QueryTriggerInteraction.Ignore, null))
				{
					hitInfo.point = position;
					result = false;
				}
				else
				{
					if (radius > 0f && hitInfo.distance <= 0f)
					{
						hitInfo.point = position;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06009301 RID: 37633 RVA: 0x00344844 File Offset: 0x00342A44
		public bool IsPositionOnFavoredTerrain(Vector3 position)
		{
			bool result;
			using (TimeWarning.New("IsPositionOnFavoredTerrain", 0))
			{
				result = (this.IsPositionAtTopologyRequirement(position, this.preferedTopology) && this.IsPositionABiomeRequirement(position, this.preferedBiome));
			}
			return result;
		}

		// Token: 0x06009302 RID: 37634 RVA: 0x0034489C File Offset: 0x00342A9C
		public bool IsPositionAtTopologyRequirement(Vector3 position, TerrainTopology.Enum topologyRequirement)
		{
			bool result;
			using (TimeWarning.New("IsPositionAtTopologyRequirement", 0))
			{
				if (global::TerrainMeta.TopologyMap == null)
				{
					result = false;
				}
				else
				{
					TerrainTopology.Enum topology = (TerrainTopology.Enum)global::TerrainMeta.TopologyMap.GetTopology(position);
					if ((topologyRequirement & topology) == (TerrainTopology.Enum)0)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06009303 RID: 37635 RVA: 0x003448FC File Offset: 0x00342AFC
		public bool IsPositionABiomeRequirement(Vector3 position, TerrainBiome.Enum biomeRequirement)
		{
			bool result;
			using (TimeWarning.New("IsPositionABiomeRequirement", 0))
			{
				if (biomeRequirement == (TerrainBiome.Enum)0)
				{
					result = true;
				}
				else if (global::TerrainMeta.BiomeMap == null)
				{
					result = false;
				}
				else
				{
					TerrainBiome.Enum biomeMaxType = (TerrainBiome.Enum)global::TerrainMeta.BiomeMap.GetBiomeMaxType(position, -1);
					if ((biomeRequirement & biomeMaxType) == (TerrainBiome.Enum)0)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06009304 RID: 37636 RVA: 0x00344964 File Offset: 0x00342B64
		public bool IsInWater(Vector3 position)
		{
			bool result;
			using (TimeWarning.New("IsInWater", 0))
			{
				if (base.baseEntity.GetParentEntity() != null)
				{
					result = false;
				}
				else if (global::WaterLevel.GetWaterDepth(position, false, false, null) >= 0.3f)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06009305 RID: 37637 RVA: 0x003449C8 File Offset: 0x00342BC8
		public bool SamplePosition(Vector3 position, out Vector3 sample, float maxDistance)
		{
			bool result;
			using (TimeWarning.New("SamplePosition", 0))
			{
				sample = position;
				NavMeshHit navMeshHit;
				if (!NavMesh.SamplePosition(position, out navMeshHit, maxDistance, this.agent.areaMask))
				{
					result = false;
				}
				else
				{
					sample = navMeshHit.position;
					result = navMeshHit.hit;
				}
			}
			return result;
		}

		// Token: 0x06009306 RID: 37638 RVA: 0x00344A34 File Offset: 0x00342C34
		public bool Raycast(Vector3 startPosition, Vector3 targetPosition, out NavMeshHit hitInfo)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:RaycastAgent", 0))
			{
				result = NavMesh.Raycast(startPosition, targetPosition, out hitInfo, this.agent.areaMask);
			}
			return result;
		}

		// Token: 0x06009307 RID: 37639 RVA: 0x00344A80 File Offset: 0x00342C80
		public bool Raycast(Vector3 targetPosition, out NavMeshHit hitInfo)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:Raycast", 0))
			{
				result = this.agent.Raycast(targetPosition, out hitInfo);
			}
			return result;
		}

		// Token: 0x06009308 RID: 37640 RVA: 0x00344AC4 File Offset: 0x00342CC4
		public bool CalculatePathCustom(Vector3 startPosition, Vector3 destination, NavMeshPath path)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:CalculatePathCustom", 0))
			{
				result = NavMesh.CalculatePath(startPosition, destination, this.agent.areaMask, path);
			}
			return result;
		}

		// Token: 0x06009309 RID: 37641 RVA: 0x00344B10 File Offset: 0x00342D10
		public bool CalculatePathCustom(Vector3 destination, NavMeshPath path)
		{
			bool result;
			using (TimeWarning.New("LimitedTurnNavAgent:CalculatePathCustomAgent", 0))
			{
				result = this.agent.CalculatePath(destination, path);
			}
			return result;
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x0600930A RID: 37642 RVA: 0x00344B54 File Offset: 0x00342D54
		// (set) Token: 0x0600930B RID: 37643 RVA: 0x00344B5C File Offset: 0x00342D5C
		public Vector3? overrideDirection
		{
			get
			{
				return this._overrideDirection;
			}
			set
			{
				if (value == this._overrideDirection)
				{
					return;
				}
				this._overrideDirection = value;
				if (base.baseEntity.isServer)
				{
					base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}

		// Token: 0x0600930C RID: 37644 RVA: 0x00344BC8 File Offset: 0x00342DC8
		public override void SaveComponent(global::BaseNetworkable.SaveInfo info)
		{
			base.SaveComponent(info);
			if (!base.baseEntity.isServer || info.forDisk)
			{
				return;
			}
			info.msg.npcMovementState = Facepunch.Pool.Get<NPCMovementState>();
			info.msg.npcMovementState.overrideDirection = ((this.overrideDirection != null) ? this.overrideDirection.Value : Vector3.zero);
		}

		// Token: 0x04008C65 RID: 35941
		[SerializeField]
		private NavMeshAgent agent;

		// Token: 0x04008C66 RID: 35942
		[SerializeField]
		private LimitedTurnNavAgent.SteeringMode steeringMode = LimitedTurnNavAgent.SteeringMode.LimitedTurnRate;

		// Token: 0x04008C67 RID: 35943
		[Header("Speed")]
		[SerializeField]
		private float sneakSpeed = 0.6f;

		// Token: 0x04008C68 RID: 35944
		[SerializeField]
		private float walkSpeed = 0.89f;

		// Token: 0x04008C69 RID: 35945
		[SerializeField]
		private float jogSpeed = 2.45f;

		// Token: 0x04008C6A RID: 35946
		[SerializeField]
		private float runSpeed = 4.4f;

		// Token: 0x04008C6B RID: 35947
		[SerializeField]
		private float sprintSpeed = 6f;

		// Token: 0x04008C6C RID: 35948
		[SerializeField]
		private float fullSprintSpeed = 9f;

		// Token: 0x04008C6D RID: 35949
		[SerializeField]
		public bool canSwim;

		// Token: 0x04008C6E RID: 35950
		[SerializeField]
		private float swimSpeed = 0.6f;

		// Token: 0x04008C6F RID: 35951
		[SerializeField]
		private float swimSprintSpeed = 0.89f;

		// Token: 0x04008C70 RID: 35952
		public global::ResettableFloat desiredSwimDepth = new global::ResettableFloat(0.7f);

		// Token: 0x04008C71 RID: 35953
		public global::ResettableFloat acceleration = new global::ResettableFloat(10f);

		// Token: 0x04008C72 RID: 35954
		public global::ResettableFloat deceleration = new global::ResettableFloat(2f);

		// Token: 0x04008C73 RID: 35955
		[SerializeField]
		private float maxTurnRadius = 2f;

		// Token: 0x04008C74 RID: 35956
		[SerializeField]
		private bool canOpenDoors;

		// Token: 0x04008C75 RID: 35957
		[SerializeField]
		private TerrainTopology.Enum preferedTopology = TerrainTopology.Enum.Field | TerrainTopology.Enum.Forest | TerrainTopology.Enum.Forestside | TerrainTopology.Enum.Lakeside | TerrainTopology.Enum.Mainland;

		// Token: 0x04008C76 RID: 35958
		[SerializeField]
		private TerrainBiome.Enum preferedBiome = TerrainBiome.Enum.Arid | TerrainBiome.Enum.Temperate | TerrainBiome.Enum.Tundra | TerrainBiome.Enum.Arctic;

		// Token: 0x04008C77 RID: 35959
		public const global::BaseEntity.Flags FLAG_IS_SWIMMING = global::BaseEntity.Flags.Reserved1;

		// Token: 0x04008C78 RID: 35960
		public const global::BaseEntity.Flags FLAG_IS_JUMPING = global::BaseEntity.Flags.Reserved2;

		// Token: 0x04008C79 RID: 35961
		private const float emergencyDeceleration = 10f;

		// Token: 0x04008C7A RID: 35962
		private static NavMeshPath path;

		// Token: 0x04008C7B RID: 35963
		[NonSerialized]
		public UnityEvent onPathFailed = new UnityEvent();

		// Token: 0x04008C7C RID: 35964
		private LockState movementLock = new LockState();

		// Token: 0x04008C7D RID: 35965
		private bool isNavMeshReady;

		// Token: 0x04008C7F RID: 35967
		private int? lastFrameCall;

		// Token: 0x04008C80 RID: 35968
		[NonSerialized]
		public float currentDeviation;

		// Token: 0x04008C81 RID: 35969
		[NonSerialized]
		public bool shouldStopAtDestination = true;

		// Token: 0x04008C82 RID: 35970
		[NonSerialized]
		public float? overrideAngularSpeed;

		// Token: 0x04008C83 RID: 35971
		private float cachedPathLength;

		// Token: 0x04008C84 RID: 35972
		private Vector3? previousLocalPosition;

		// Token: 0x04008C85 RID: 35973
		private float curSpeed;

		// Token: 0x04008C86 RID: 35974
		private float desiredSpeed;

		// Token: 0x04008C87 RID: 35975
		private static ListHashSet<LimitedTurnNavAgent> steeringComponents = new ListHashSet<LimitedTurnNavAgent>();

		// Token: 0x04008C88 RID: 35976
		private Vector3? _overrideDirection;

		// Token: 0x020018F3 RID: 6387
		public enum Speeds
		{
			// Token: 0x04008C8A RID: 35978
			Sneak,
			// Token: 0x04008C8B RID: 35979
			Walk,
			// Token: 0x04008C8C RID: 35980
			Jog,
			// Token: 0x04008C8D RID: 35981
			Run,
			// Token: 0x04008C8E RID: 35982
			Sprint,
			// Token: 0x04008C8F RID: 35983
			FullSprint
		}

		// Token: 0x020018F4 RID: 6388
		public enum SteeringMode
		{
			// Token: 0x04008C91 RID: 35985
			FaceTarget,
			// Token: 0x04008C92 RID: 35986
			LimitedTurnRate
		}
	}
}
