using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001888 RID: 6280
	[Serializable]
	public class State_DogFight : FSMStateBase
	{
		// Token: 0x0600911F RID: 37151 RVA: 0x00338E90 File Offset: 0x00337090
		public override EFSMStateStatus OnStateEnter()
		{
			if (this.CalculatePathDestination() == EFSMStateStatus.Failure)
			{
				return EFSMStateStatus.Failure;
			}
			base.Agent.shouldStopAtDestination = false;
			this.shouldGoRightNext = (UnityEngine.Random.value > 0.5f);
			return base.OnStateEnter();
		}

		// Token: 0x06009120 RID: 37152 RVA: 0x00338EC4 File Offset: 0x003370C4
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (base.Agent.IsFollowingPath)
			{
				return base.OnStateUpdate(deltaTime);
			}
			if (this.CalculatePathDestination() == EFSMStateStatus.Failure)
			{
				return EFSMStateStatus.Failure;
			}
			return EFSMStateStatus.None;
		}

		// Token: 0x06009121 RID: 37153 RVA: 0x00338EE8 File Offset: 0x003370E8
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x06009122 RID: 37154 RVA: 0x00338EFC File Offset: 0x003370FC
		private EFSMStateStatus CalculatePathDestination()
		{
			Vector3 a;
			if (!base.Senses.FindTargetPosition(out a))
			{
				return EFSMStateStatus.Failure;
			}
			Vector3 position = this.Owner.transform.position;
			Vector3 normalized = (a - position).normalized;
			Vector3 point = this.shouldGoRightNext ? Vector3.Cross(normalized, Vector3.up).normalized : Vector3.Cross(Vector3.up, normalized).normalized;
			this.shouldGoRightNext = !this.shouldGoRightNext;
			Vector3 lhs = Quaternion.AngleAxis(UnityEngine.Random.Range(-50f, 50f), Vector3.up) * point;
			float radius;
			if (UnityEngine.Random.value > 0.95f && Vector3.Distance(a, position) > 8f)
			{
				radius = UnityEngine.Random.Range(3f, 4f);
				base.Agent.SetSpeed(LimitedTurnNavAgent.Speeds.Sprint);
			}
			else
			{
				radius = UnityEngine.Random.Range(1f, 2f);
				base.Agent.SetSpeed(LimitedTurnNavAgent.Speeds.Walk);
			}
			EFSMStateStatus result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				global::Eqs.SamplePositionsInDonutShape(position, pooledList, radius, 8);
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					foreach (Vector3 vector in pooledList)
					{
						float item = Mathx.RemapValClamped(Vector3.Dot(lhs, (vector - position).normalized), -1f, 1f, 0f, 1f);
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector, item));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					Matrix4x4 worldToNavMeshSpace = this.Owner.WorldToNavMeshSpace;
					Matrix4x4 navMeshToWorldSpace = this.Owner.NavMeshToWorldSpace;
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item2 = valueTuple.Item1;
						Vector3 position2 = worldToNavMeshSpace.MultiplyPoint(item2);
						Vector3 vector2;
						if (base.Agent.SamplePosition(position2, out vector2, 3.5f))
						{
							Vector3 position3 = navMeshToWorldSpace.MultiplyPoint(vector2);
							if (!base.Agent.IsInWater(position3) && base.Agent.SetDestination(vector2, false))
							{
								return EFSMStateStatus.None;
							}
						}
					}
					result = EFSMStateStatus.Failure;
				}
			}
			return result;
		}

		// Token: 0x04008AF2 RID: 35570
		private bool shouldGoRightNext;
	}
}
