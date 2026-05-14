using System;
using System.Collections.Generic;
using ConVar;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai
{
	// Token: 0x02001842 RID: 6210
	public class AiLocationManager : FacepunchBehaviour, IServerComponent
	{
		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06008FDF RID: 36831 RVA: 0x00330458 File Offset: 0x0032E658
		public AiLocationSpawner.SquadSpawnerLocation LocationType
		{
			get
			{
				if (this.MainSpawner != null)
				{
					return this.MainSpawner.Location;
				}
				return this.LocationWhenMainSpawnerIsNull;
			}
		}

		// Token: 0x06008FE0 RID: 36832 RVA: 0x0033047C File Offset: 0x0032E67C
		private void Awake()
		{
			AiLocationManager.Managers.Add(this);
			if (this.SnapCoverPointsToGround)
			{
				foreach (global::AICoverPoint aicoverPoint in this.CoverPointGroup.GetComponentsInChildren<global::AICoverPoint>())
				{
					NavMeshHit navMeshHit;
					if (NavMesh.SamplePosition(aicoverPoint.transform.position, out navMeshHit, 4f, -1))
					{
						aicoverPoint.transform.position = navMeshHit.position;
					}
				}
			}
		}

		// Token: 0x06008FE1 RID: 36833 RVA: 0x003304E8 File Offset: 0x0032E6E8
		private void OnDestroy()
		{
			AiLocationManager.Managers.Remove(this);
		}

		// Token: 0x06008FE2 RID: 36834 RVA: 0x003304F8 File Offset: 0x0032E6F8
		public global::PathInterestNode GetFirstPatrolPointInRange(Vector3 from, float minRange = 10f, float maxRange = 100f)
		{
			if (this.PatrolPointGroup == null)
			{
				return null;
			}
			if (this.patrolPoints == null)
			{
				this.patrolPoints = new List<global::PathInterestNode>(this.PatrolPointGroup.GetComponentsInChildren<global::PathInterestNode>());
			}
			if (this.patrolPoints.Count == 0)
			{
				return null;
			}
			float num = minRange * minRange;
			float num2 = maxRange * maxRange;
			foreach (global::PathInterestNode pathInterestNode in this.patrolPoints)
			{
				float sqrMagnitude = (pathInterestNode.transform.position - from).sqrMagnitude;
				if (sqrMagnitude >= num && sqrMagnitude <= num2)
				{
					return pathInterestNode;
				}
			}
			return null;
		}

		// Token: 0x06008FE3 RID: 36835 RVA: 0x003305B8 File Offset: 0x0032E7B8
		public global::PathInterestNode GetRandomPatrolPointInRange(Vector3 from, float minRange = 10f, float maxRange = 100f, global::PathInterestNode currentPatrolPoint = null)
		{
			if (this.PatrolPointGroup == null)
			{
				return null;
			}
			if (this.patrolPoints == null)
			{
				this.patrolPoints = new List<global::PathInterestNode>(this.PatrolPointGroup.GetComponentsInChildren<global::PathInterestNode>());
			}
			if (this.patrolPoints.Count == 0)
			{
				return null;
			}
			float num = minRange * minRange;
			float num2 = maxRange * maxRange;
			for (int i = 0; i < 20; i++)
			{
				global::PathInterestNode pathInterestNode = this.patrolPoints[UnityEngine.Random.Range(0, this.patrolPoints.Count)];
				if (UnityEngine.Time.time < pathInterestNode.NextVisitTime)
				{
					if (pathInterestNode == currentPatrolPoint)
					{
						return null;
					}
				}
				else
				{
					float sqrMagnitude = (pathInterestNode.transform.position - from).sqrMagnitude;
					if (sqrMagnitude >= num && sqrMagnitude <= num2)
					{
						pathInterestNode.NextVisitTime = UnityEngine.Time.time + ConVar.AI.npc_patrol_point_cooldown;
						return pathInterestNode;
					}
				}
			}
			return null;
		}

		// Token: 0x040089BD RID: 35261
		public static List<AiLocationManager> Managers = new List<AiLocationManager>();

		// Token: 0x040089BE RID: 35262
		[SerializeField]
		public AiLocationSpawner MainSpawner;

		// Token: 0x040089BF RID: 35263
		[SerializeField]
		public AiLocationSpawner.SquadSpawnerLocation LocationWhenMainSpawnerIsNull = AiLocationSpawner.SquadSpawnerLocation.None;

		// Token: 0x040089C0 RID: 35264
		public Transform CoverPointGroup;

		// Token: 0x040089C1 RID: 35265
		public Transform PatrolPointGroup;

		// Token: 0x040089C2 RID: 35266
		public CoverPointVolume DynamicCoverPointVolume;

		// Token: 0x040089C3 RID: 35267
		public bool SnapCoverPointsToGround;

		// Token: 0x040089C4 RID: 35268
		private List<global::PathInterestNode> patrolPoints;
	}
}
