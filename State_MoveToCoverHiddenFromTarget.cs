using System;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001889 RID: 6281
	[Serializable]
	public class State_MoveToCoverHiddenFromTarget : FSMStateBase
	{
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06009124 RID: 37156 RVA: 0x003391B8 File Offset: 0x003373B8
		private static NavMeshPath Path
		{
			get
			{
				NavMeshPath result;
				if ((result = State_MoveToCoverHiddenFromTarget._path) == null)
				{
					result = (State_MoveToCoverHiddenFromTarget._path = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06009125 RID: 37157 RVA: 0x003391D0 File Offset: 0x003373D0
		private NpcShootingComponent Shooting
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shooting) == null)
				{
					result = (this._shooting = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06009126 RID: 37158 RVA: 0x003391FC File Offset: 0x003373FC
		private NpcZoneComponent NpcZoneComponent
		{
			get
			{
				NpcZoneComponent result;
				if ((result = this._npcZoneComponent) == null)
				{
					result = (this._npcZoneComponent = this.Owner.GetComponent<NpcZoneComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06009127 RID: 37159 RVA: 0x00339228 File Offset: 0x00337428
		private global::AIInformationZone InfoZone
		{
			get
			{
				global::AIInformationZone result;
				if ((result = this._infoZone) == null)
				{
					result = (this._infoZone = global::AIInformationZone.GetForPoint(this.Owner.transform.position, true));
				}
				return result;
			}
		}

		// Token: 0x06009128 RID: 37160 RVA: 0x00339260 File Offset: 0x00337460
		public override EFSMStateStatus OnStateEnter()
		{
			Vector3 vector;
			if (!base.Senses.FindTargetLKP(out vector, true, false, true))
			{
				return EFSMStateStatus.Failure;
			}
			Matrix4x4 worldToNavMeshSpace = this.Owner.WorldToNavMeshSpace;
			Vector3 vector2 = worldToNavMeshSpace.MultiplyPoint(vector);
			Vector3 serverNavMeshPos = this.Owner.ServerNavMeshPos;
			EFSMStateStatus result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				global::Eqs.SamplePositionsInMultiDonutShape(serverNavMeshPos, pooledList, this.searchRadius * 0.5f, this.searchRadius, 2, 8);
				float num = Vector3.Distance(vector2, serverNavMeshPos);
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					foreach (Vector3 vector3 in pooledList)
					{
						float num2 = 0f;
						if (num < 20f)
						{
							num2 += Mathx.RemapValClamped(Vector3.Distance(vector3, vector2), 0f, this.searchRadius, 0f, 1f);
						}
						else if (num > 50f)
						{
							num2 += Mathx.RemapValClamped(Vector3.Distance(vector3, vector2), 0f, this.searchRadius, 0f, 1f);
						}
						else if (this.lastChosenHidingSpotNS != null)
						{
							num2 += Mathx.RemapValClamped(Vector3.Distance(vector3, this.lastChosenHidingSpotNS.Value), 0f, this.searchRadius, 0f, 1f);
						}
						NavMeshAgent navMeshAgent;
						NavMeshHit navMeshHit;
						if (this.Owner.TryGetComponent<NavMeshAgent>(out navMeshAgent) && navMeshAgent.FindClosestEdge(out navMeshHit) && Vector3.Distance(navMeshHit.position, this.Owner.ServerNavMeshPos) < 1.5f)
						{
							num2 += 2f;
						}
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector3, num2));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item = valueTuple.Item1;
						Vector3 vector4;
						if (base.Agent.SamplePosition(item, out vector4, 3.5f))
						{
							Vector3 vector5 = navMeshToWorldSpace.MultiplyPoint(vector4);
							if (this.NpcZoneComponent.IsPointInsideZone(vector5) && !base.Agent.IsInWater(vector5) && !base.Senses.CanBeSeenAtFrom(vector5 + 1.1f * Vector3.up, vector, "navigation") && base.Agent.CalculatePathCustom(vector4, State_MoveToCoverHiddenFromTarget.Path) && State_MoveToCoverHiddenFromTarget.Path.status == NavMeshPathStatus.PathComplete)
							{
								float pathLength = State_MoveToCoverHiddenFromTarget.Path.GetPathLength();
								if (pathLength >= 0.5f && pathLength <= this.searchRadius * 3f && base.Agent.SetDestination(vector4, false))
								{
									base.Agent.SetSpeed(this.speed);
									this.remainingWalkBeforeSprintTime = new double?((double)this.walkDurationBeforeSprint);
									this.lastChosenHidingSpotNS = new Vector3?(vector4);
									return base.OnStateEnter();
								}
							}
						}
					}
					if (this.InfoZone == null)
					{
						result = EFSMStateStatus.Failure;
					}
					else
					{
						global::AICoverPoint bestCoverPoint = this.InfoZone.GetBestCoverPoint(this.Owner.transform.position, vector, 0f, this.searchRadius, this.Owner, true);
						if (bestCoverPoint != null && this.NpcZoneComponent.IsPointInsideZone(bestCoverPoint.transform.position))
						{
							Vector3 newDestination = worldToNavMeshSpace.MultiplyPoint(bestCoverPoint.transform.position);
							if (base.Agent.SetDestination(newDestination, false))
							{
								this.heldCover = bestCoverPoint;
								this.heldCover.SetUsedBy(this.Owner);
								base.Agent.SetSpeed(this.speed);
								this.remainingWalkBeforeSprintTime = new double?((double)this.walkDurationBeforeSprint);
								return base.OnStateEnter();
							}
						}
						result = EFSMStateStatus.Failure;
					}
				}
			}
			return result;
		}

		// Token: 0x06009129 RID: 37161 RVA: 0x003396BC File Offset: 0x003378BC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath)
			{
				return EFSMStateStatus.Success;
			}
			if (this.remainingWalkBeforeSprintTime != null)
			{
				this.remainingWalkBeforeSprintTime -= (double)deltaTime;
				double? num = this.remainingWalkBeforeSprintTime;
				double num2 = 0.0;
				if (num.GetValueOrDefault() <= num2 & num != null)
				{
					base.Agent.SetSpeed(LimitedTurnNavAgent.Speeds.Sprint);
					this.remainingWalkBeforeSprintTime = null;
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x0600912A RID: 37162 RVA: 0x00339760 File Offset: 0x00337960
		public override void OnStateExit()
		{
			if (this.heldCover != null)
			{
				this.heldCover.ClearIfUsedBy(this.Owner);
				this.heldCover = null;
			}
			this.remainingWalkBeforeSprintTime = null;
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x04008AF3 RID: 35571
		public float searchRadius = 8f;

		// Token: 0x04008AF4 RID: 35572
		public float walkDurationBeforeSprint = 1f;

		// Token: 0x04008AF5 RID: 35573
		public LimitedTurnNavAgent.Speeds speed = LimitedTurnNavAgent.Speeds.Walk;

		// Token: 0x04008AF6 RID: 35574
		private static NavMeshPath _path;

		// Token: 0x04008AF7 RID: 35575
		private NpcShootingComponent _shooting;

		// Token: 0x04008AF8 RID: 35576
		private NpcZoneComponent _npcZoneComponent;

		// Token: 0x04008AF9 RID: 35577
		private double? remainingWalkBeforeSprintTime;

		// Token: 0x04008AFA RID: 35578
		private Vector3? lastChosenHidingSpotNS;

		// Token: 0x04008AFB RID: 35579
		private global::AIInformationZone _infoZone;

		// Token: 0x04008AFC RID: 35580
		private global::AICoverPoint heldCover;
	}
}
