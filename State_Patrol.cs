using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001882 RID: 6274
	[Serializable]
	public class State_Patrol : FSMStateBase
	{
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x060090F2 RID: 37106 RVA: 0x00337A68 File Offset: 0x00335C68
		private global::NPCHumanoidAnimController ClientAnim
		{
			get
			{
				global::NPCHumanoidAnimController result;
				if ((result = this._clientAnim) == null)
				{
					result = (this._clientAnim = this.Owner.GetComponentInChildren<global::NPCHumanoidAnimController>());
				}
				return result;
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x060090F3 RID: 37107 RVA: 0x00337A94 File Offset: 0x00335C94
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

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x060090F4 RID: 37108 RVA: 0x00337AC0 File Offset: 0x00335CC0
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

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x060090F5 RID: 37109 RVA: 0x00337AEC File Offset: 0x00335CEC
		private static NavMeshPath Path
		{
			get
			{
				NavMeshPath result;
				if ((result = State_Patrol._path) == null)
				{
					result = (State_Patrol._path = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x060090F6 RID: 37110 RVA: 0x00337B04 File Offset: 0x00335D04
		public override EFSMStateStatus OnStateEnter()
		{
			this.Reset();
			if (this.spawnPositionNS == null)
			{
				this.spawnPositionNS = new Vector3?(this.Owner.ServerNavMeshPos);
			}
			if (!this.TrySetPatrolDestination())
			{
				return EFSMStateStatus.Failure;
			}
			this.ClientAnim.IsRelaxed = true;
			this.ClientAnim.IsAiming = false;
			this.Shooting.AllowShooting = false;
			return base.OnStateEnter();
		}

		// Token: 0x060090F7 RID: 37111 RVA: 0x00337B70 File Offset: 0x00335D70
		private bool TrySetPatrolDestination()
		{
			Vector3 serverNavMeshPos = this.Owner.ServerNavMeshPos;
			bool flag = Vector3.Distance(this.spawnPositionNS.Value, serverNavMeshPos) > this.homeRadius;
			bool result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				float radius = UnityEngine.Random.Range(this.distanceRange.x, this.distanceRange.y);
				global::Eqs.SamplePositionsInDonutShape(serverNavMeshPos, pooledList, radius, 8);
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					Vector3 normalized = (this.spawnPositionNS.Value - serverNavMeshPos).normalized;
					foreach (Vector3 vector in pooledList)
					{
						float num = 0f;
						if (flag)
						{
							num += Mathx.RemapValClamped(Vector3.Dot(normalized, (vector - serverNavMeshPos).normalized), -1f, 1f, 0f, 1f);
						}
						else
						{
							num += UnityEngine.Random.value;
						}
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector, num));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item = valueTuple.Item1;
						Vector3 vector2;
						if (base.Agent.SamplePosition(item, out vector2, 3.5f))
						{
							Vector3 vector3 = navMeshToWorldSpace.MultiplyPoint(vector2);
							if (this.NpcZoneComponent.IsPointInsideZone(vector3) && !base.Agent.IsInWater(vector3) && base.Agent.CalculatePathCustom(vector2, State_Patrol.Path))
							{
								if (State_Patrol.Path.status != NavMeshPathStatus.PathComplete)
								{
									Vector3 vector4 = navMeshToWorldSpace.MultiplyPoint(State_Patrol.Path.GetDestination());
									if (!this.NpcZoneComponent.IsPointInsideZone(vector4) || base.Agent.IsInWater(vector4))
									{
										continue;
									}
								}
								base.Agent.SetPath(State_Patrol.Path);
								base.Agent.SetSpeed(this.speed);
								if (base.Agent.lastValidPath.Count >= 2)
								{
									List<Vector3> lastValidPath = base.Agent.lastValidPath;
									Vector3 a = lastValidPath[lastValidPath.Count - 1];
									List<Vector3> lastValidPath2 = base.Agent.lastValidPath;
									Vector3 vector5 = (a - lastValidPath2[lastValidPath2.Count - 2]).NormalizeXZ() * 3f;
									Vector3 direction = navMeshToWorldSpace.MultiplyVector(vector5);
									List<Vector3> lastValidPath3 = base.Agent.lastValidPath;
									Vector3 a2 = navMeshToWorldSpace.MultiplyPoint(lastValidPath3[lastValidPath3.Count - 1]);
									RaycastHit raycastHit;
									if (base.Senses.Trace(a2 + base.Senses.EyeOffset, direction, out raycastHit, 1218519041, "patrol"))
									{
										this.desiredEndDirection = new Vector3?(raycastHit.normal.WithY(0f));
									}
								}
								return true;
							}
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060090F8 RID: 37112 RVA: 0x00337EEC File Offset: 0x003360EC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath)
			{
				return EFSMStateStatus.Success;
			}
			if (this.desiredEndDirection != null && base.Agent.overrideDirection == null && base.Agent.RemainingDistance < 2.5f)
			{
				base.Agent.overrideDirection = new Vector3?(this.desiredEndDirection.Value);
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x060090F9 RID: 37113 RVA: 0x00337F60 File Offset: 0x00336160
		public override void OnStateExit()
		{
			this.ClientAnim.IsRelaxed = false;
			this.ClientAnim.IsAiming = true;
			this.Shooting.AllowShooting = true;
			this.desiredEndDirection = null;
			base.Agent.overrideDirection = null;
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x060090FA RID: 37114 RVA: 0x00337FC4 File Offset: 0x003361C4
		private void Reset()
		{
			base.Senses.ClearTarget(true);
			base.Blackboard.Clear();
			global::BaseCombatEntity baseCombatEntity = this.Owner as global::BaseCombatEntity;
			if (baseCombatEntity != null && baseCombatEntity.healthFraction < 1f && baseCombatEntity.SecondsSinceAttacked > 120f)
			{
				baseCombatEntity.SetHealth(this.Owner.MaxHealth());
			}
		}

		// Token: 0x04008ACE RID: 35534
		[SerializeField]
		private Vector2 distanceRange = new Vector2(4f, 6f);

		// Token: 0x04008ACF RID: 35535
		[SerializeField]
		private float homeRadius = 10f;

		// Token: 0x04008AD0 RID: 35536
		[SerializeField]
		private LimitedTurnNavAgent.Speeds speed;

		// Token: 0x04008AD1 RID: 35537
		private global::NPCHumanoidAnimController _clientAnim;

		// Token: 0x04008AD2 RID: 35538
		private NpcShootingComponent _shooting;

		// Token: 0x04008AD3 RID: 35539
		private NpcZoneComponent _npcZoneComponent;

		// Token: 0x04008AD4 RID: 35540
		private Vector3? spawnPositionNS;

		// Token: 0x04008AD5 RID: 35541
		private Vector3? desiredEndDirection;

		// Token: 0x04008AD6 RID: 35542
		private static NavMeshPath _path;
	}
}
