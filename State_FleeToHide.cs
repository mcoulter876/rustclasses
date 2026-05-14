using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001899 RID: 6297
	[Serializable]
	public class State_FleeToHide : State_Flee
	{
		// Token: 0x06009172 RID: 37234 RVA: 0x0033BB94 File Offset: 0x00339D94
		public override EFSMStateStatus OnStateEnter()
		{
			base.Blackboard.Remove("HitDuringCharge");
			Vector3 a;
			if (!base.Senses.FindTargetPosition(out a))
			{
				return EFSMStateStatus.Success;
			}
			Vector3 rhs = (a - this.Owner.transform.position).NormalizeXZ();
			this.clockWise = (Vector3.Dot(this.Owner.transform.right, rhs) > 0f);
			return base.OnStateEnter();
		}

		// Token: 0x06009173 RID: 37235 RVA: 0x0033BC08 File Offset: 0x00339E08
		protected override EFSMStateStatus MoveAwayFromTarget()
		{
			Vector3 b;
			if (!base.Senses.FindTargetPosition(out b))
			{
				return EFSMStateStatus.Success;
			}
			float magnitude = (this.Owner.transform.position - b).magnitude;
			Vector3 vector = this.Owner.transform.forward;
			float num = 15f;
			if (magnitude > 6f)
			{
				vector = (this.Owner.transform.position - b).NormalizeXZ();
				num = 55f;
			}
			vector = Quaternion.AngleAxis(num * (this.clockWise ? 1f : -1f), Vector3.up) * vector;
			EFSMStateStatus result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				global::Eqs.SamplePositionsInDonutShape(base.Agent.NavPosition, pooledList, this.distance, 8);
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					foreach (Vector3 vector2 in pooledList)
					{
						float item = Vector3.Dot(vector, (vector2 - this.Owner.transform.position).normalized);
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector2, item));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item2 = valueTuple.Item1;
						Vector3 vector3;
						if (base.Agent.SamplePosition(item2, out vector3, 10f) && (base.Agent.canSwim || !base.Agent.IsInWater(vector3)) && base.Agent.SetDestination(vector3, false))
						{
							return EFSMStateStatus.None;
						}
					}
					result = EFSMStateStatus.Failure;
				}
			}
			return result;
		}

		// Token: 0x04008B4B RID: 35659
		public const string HitDuringChargeKey = "HitDuringCharge";

		// Token: 0x04008B4C RID: 35660
		private bool clockWise;
	}
}
