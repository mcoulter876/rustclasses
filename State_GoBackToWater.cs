using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001857 RID: 6231
	[Serializable]
	public class State_GoBackToWater : State_MoveToTarget
	{
		// Token: 0x06009036 RID: 36918 RVA: 0x00333344 File Offset: 0x00331544
		public override EFSMStateStatus OnStateEnter()
		{
			if (base.Agent.IsSwimming)
			{
				return EFSMStateStatus.Success;
			}
			using (TimeWarning.New("State_GoBackToWater GetCoarseVectorToShore and GetHeight", 0))
			{
				ValueTuple<Vector3, float> coarseVectorToShore = global::TerrainTexturing.Instance.GetCoarseVectorToShore(this.Owner.transform.position);
				Vector3 item = coarseVectorToShore.Item1;
				float item2 = coarseVectorToShore.Item2;
				Vector3 vector = item * item2;
				Vector3 vector2 = this.Owner.transform.position + vector.normalized * (vector.magnitude + 10f);
				vector2.y = global::TerrainMeta.HeightMap.GetHeight(vector2);
				using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
				{
					global::Eqs.SamplePositionsInDonutShape(vector2, pooledList, 10f, 8);
					pooledList.Shuffle((uint)Environment.TickCount);
					this.nearestWaterPoint = vector2;
					foreach (Vector3 position in pooledList)
					{
						Vector3 position2;
						if (base.Agent.SamplePosition(position, out position2, 10f) && base.Agent.IsInWater(position2))
						{
							this.nearestWaterPoint = position2;
							break;
						}
					}
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x06009037 RID: 36919 RVA: 0x003334CC File Offset: 0x003316CC
		protected override bool GetMoveDestination(out Vector3 destination)
		{
			destination = this.nearestWaterPoint;
			return true;
		}

		// Token: 0x04008A50 RID: 35408
		private Vector3 nearestWaterPoint;
	}
}
