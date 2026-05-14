using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200185C RID: 6236
	[Serializable]
	public class State_TryAmbushUnderwater : FSMStateBase
	{
		// Token: 0x0600904E RID: 36942 RVA: 0x00333D70 File Offset: 0x00331F70
		public override EFSMStateStatus OnStateEnter()
		{
			base.Agent.desiredSwimDepth.Value = 3f;
			this.divePosition = this.Owner.transform.position;
			return this.FindNewUnderwaterWaitingPosition();
		}

		// Token: 0x0600904F RID: 36943 RVA: 0x00333DA4 File Offset: 0x00331FA4
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath)
			{
				return this.FindNewUnderwaterWaitingPosition();
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x06009050 RID: 36944 RVA: 0x00333DC4 File Offset: 0x00331FC4
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.Agent.desiredSwimDepth.Reset();
			base.OnStateExit();
		}

		// Token: 0x06009051 RID: 36945 RVA: 0x00333DE8 File Offset: 0x00331FE8
		private EFSMStateStatus FindNewUnderwaterWaitingPosition()
		{
			EFSMStateStatus result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				float radius = UnityEngine.Random.Range(this.distanceRange.x, this.distanceRange.y);
				global::Eqs.SamplePositionsInDonutShape(base.Agent.NavPosition, pooledList, radius, 8);
				if (Vector3.Distance(this.divePosition, this.Owner.transform.position) > this.maxDistFromDivingPoint)
				{
					using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
					{
						Vector3 normalized = (this.divePosition - this.Owner.transform.position).normalized;
						foreach (Vector3 vector in pooledList)
						{
							float item = Vector3.Dot(normalized, (vector - this.Owner.transform.position).normalized);
							pooledScoreList.Add(new ValueTuple<Vector3, float>(vector, item));
						}
						pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
						pooledScoreList.Reorder(pooledList);
						goto IL_118;
					}
				}
				pooledList.Shuffle((uint)Environment.TickCount);
				IL_118:
				foreach (Vector3 position in pooledList)
				{
					Vector3 vector2;
					if (base.Agent.SamplePosition(position, out vector2, 10f) && base.Agent.IsInWater(vector2) && base.Agent.SetDestination(vector2, false))
					{
						base.Agent.SetSpeed(base.Agent.IsSwimming ? LimitedTurnNavAgent.Speeds.Sneak : LimitedTurnNavAgent.Speeds.Run);
						return EFSMStateStatus.None;
					}
				}
				result = EFSMStateStatus.Failure;
			}
			return result;
		}

		// Token: 0x04008A61 RID: 35425
		[SerializeField]
		private Vector2 distanceRange = new Vector2(10f, 20f);

		// Token: 0x04008A62 RID: 35426
		[SerializeField]
		private float maxDistFromDivingPoint = 50f;

		// Token: 0x04008A63 RID: 35427
		private const float desiredDepth = 3f;

		// Token: 0x04008A64 RID: 35428
		private Vector3 divePosition;
	}
}
