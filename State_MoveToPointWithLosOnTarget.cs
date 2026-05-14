using System;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200188A RID: 6282
	[Serializable]
	public class State_MoveToPointWithLosOnTarget : FSMStateBase
	{
		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x0600912C RID: 37164 RVA: 0x003397D8 File Offset: 0x003379D8
		private static NavMeshPath Path
		{
			get
			{
				NavMeshPath result;
				if ((result = State_MoveToPointWithLosOnTarget._path) == null)
				{
					result = (State_MoveToPointWithLosOnTarget._path = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x0600912D RID: 37165 RVA: 0x003397F0 File Offset: 0x003379F0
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

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600912E RID: 37166 RVA: 0x0033981C File Offset: 0x00337A1C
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

		// Token: 0x0600912F RID: 37167 RVA: 0x00339848 File Offset: 0x00337A48
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity entity;
			if (!base.Senses.FindTarget(out entity))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 vector;
			if (!base.Senses.FindLKP(entity, out vector, true, false, true))
			{
				return EFSMStateStatus.Failure;
			}
			SenseComponent.VisibilityStatus visibilityStatus;
			bool flag = this.NpcZoneComponent.IsPointInsideZone(vector) || (base.Senses.GetVisibilityStatus(entity, out visibilityStatus) && visibilityStatus.timeNotVisible < 30f);
			EFSMStateStatus result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				Vector3 serverNavMeshPos = this.Owner.ServerNavMeshPos;
				if (flag)
				{
					global::Eqs.SamplePositionsInMultiDonutShape(serverNavMeshPos, pooledList, this.searchRadius * 0.5f, this.searchRadius, 2, 8);
				}
				else
				{
					global::Eqs.SamplePositionsInMultiDonutShape(serverNavMeshPos, pooledList, this.searchRadius, this.searchRadius, 1, 4);
				}
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					foreach (Vector3 vector2 in pooledList)
					{
						float num = 0f;
						if (this.lastChosenPeekNS != null)
						{
							num += Mathx.RemapValClamped(Vector3.Distance(vector2, this.lastChosenPeekNS.Value), 0f, this.searchRadius, 0f, 1f);
						}
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector2, num));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					Matrix4x4 worldToNavMeshSpace = this.Owner.WorldToNavMeshSpace;
					Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item = valueTuple.Item1;
						Vector3 vector3;
						if (base.Agent.SamplePosition(item, out vector3, 3.5f))
						{
							Vector3 vector4 = navMeshToWorldSpace.MultiplyPoint(vector3);
							if (this.NpcZoneComponent.IsPointInsideZone(vector4) && (this.lastChosenPeekNS == null || Vector3.Distance(vector3, this.lastChosenPeekNS.Value) >= 2f) && !base.Agent.IsInWater(vector4) && this.Shooting.CanShootFromAt(vector4 + base.Senses.EyeOffset, vector, "navigation") && base.Agent.CalculatePathCustom(vector3, State_MoveToPointWithLosOnTarget.Path) && State_MoveToPointWithLosOnTarget.Path.status == NavMeshPathStatus.PathComplete && State_MoveToPointWithLosOnTarget.Path.GetPathLength() <= this.searchRadius * 3f && base.Agent.SetDestination(vector3, false))
							{
								base.Agent.SetSpeed(LimitedTurnNavAgent.Speeds.Walk);
								this.lastChosenPeekNS = new Vector3?(vector3);
								return base.OnStateEnter();
							}
						}
					}
					result = EFSMStateStatus.Failure;
				}
			}
			return result;
		}

		// Token: 0x06009130 RID: 37168 RVA: 0x00339B6C File Offset: 0x00337D6C
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath)
			{
				return EFSMStateStatus.Success;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009131 RID: 37169 RVA: 0x00339B84 File Offset: 0x00337D84
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x04008AFD RID: 35581
		public float searchRadius = 8f;

		// Token: 0x04008AFE RID: 35582
		private static NavMeshPath _path;

		// Token: 0x04008AFF RID: 35583
		private NpcZoneComponent _npcZoneComponent;

		// Token: 0x04008B00 RID: 35584
		private NpcShootingComponent _shooting;

		// Token: 0x04008B01 RID: 35585
		private Vector3? lastChosenPeekNS;
	}
}
