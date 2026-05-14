using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018AA RID: 6314
	[Serializable]
	public class State_Flee : FSMStateBase
	{
		// Token: 0x060091A6 RID: 37286 RVA: 0x0033DD0C File Offset: 0x0033BF0C
		public override EFSMStateStatus OnStateEnter()
		{
			base.Blackboard.Remove("HitByFire");
			Vector3 b;
			if (!base.Senses.FindTargetPosition(out b))
			{
				return EFSMStateStatus.Success;
			}
			this.attempts = 0;
			base.Agent.SetSpeed(this.speed);
			base.Agent.shouldStopAtDestination = false;
			this.startDistance = Vector3.Distance(this.Owner.transform.position, b);
			return this.MoveAwayFromTarget();
		}

		// Token: 0x060091A7 RID: 37287 RVA: 0x0033DD80 File Offset: 0x0033BF80
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x060091A8 RID: 37288 RVA: 0x0033DD94 File Offset: 0x0033BF94
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (base.Agent.IsFollowingPath)
			{
				return base.OnStateUpdate(deltaTime);
			}
			Vector3 a;
			if (!base.Senses.FindTargetPosition(out a))
			{
				return EFSMStateStatus.Success;
			}
			if (Vector3.Distance(a, this.Owner.transform.position) > this.desiredDistance + this.startDistance)
			{
				return EFSMStateStatus.Success;
			}
			this.attempts++;
			if (this.attempts >= this.maxAttempts)
			{
				return EFSMStateStatus.Success;
			}
			return this.MoveAwayFromTarget();
		}

		// Token: 0x060091A9 RID: 37289 RVA: 0x0033DE14 File Offset: 0x0033C014
		protected virtual EFSMStateStatus MoveAwayFromTarget()
		{
			Vector3 b;
			if (!base.Senses.FindTargetPosition(out b))
			{
				return EFSMStateStatus.Success;
			}
			EFSMStateStatus result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				global::Eqs.SamplePositionsInDonutShape(base.Agent.NavPosition, pooledList, this.distance, 8);
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					Vector3 lhs = (this.Owner.transform.position - b).NormalizeXZ();
					foreach (Vector3 vector in pooledList)
					{
						float item = Vector3.Dot(lhs, (vector - this.Owner.transform.position).normalized);
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector, item));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item2 = valueTuple.Item1;
						Vector3 vector2;
						if (base.Agent.SamplePosition(item2, out vector2, 10f) && (base.Agent.canSwim || !base.Agent.IsInWater(vector2)) && base.Agent.SetDestination(vector2, false))
						{
							return EFSMStateStatus.None;
						}
					}
					result = EFSMStateStatus.Failure;
				}
			}
			return result;
		}

		// Token: 0x04008B9B RID: 35739
		[SerializeField]
		public float desiredDistance = 50f;

		// Token: 0x04008B9C RID: 35740
		[SerializeField]
		public float distance = 20f;

		// Token: 0x04008B9D RID: 35741
		[SerializeField]
		private LimitedTurnNavAgent.Speeds speed = LimitedTurnNavAgent.Speeds.Sprint;

		// Token: 0x04008B9E RID: 35742
		[SerializeField]
		private int maxAttempts = 3;

		// Token: 0x04008B9F RID: 35743
		private int attempts;

		// Token: 0x04008BA0 RID: 35744
		protected float startDistance;
	}
}
