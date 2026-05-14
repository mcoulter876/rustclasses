using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018AC RID: 6316
	[Serializable]
	public class State_Roam : FSMStateBase
	{
		// Token: 0x060091AE RID: 37294 RVA: 0x0033E110 File Offset: 0x0033C310
		public override EFSMStateStatus OnStateEnter()
		{
			this.Reset();
			if (this.spawnPosition == null)
			{
				this.spawnPosition = new Vector3?(this.Owner.transform.position);
			}
			if (!this.TrySetRoamDestination())
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateEnter();
		}

		// Token: 0x060091AF RID: 37295 RVA: 0x0033E150 File Offset: 0x0033C350
		private bool TrySetRoamDestination()
		{
			bool result;
			using (PooledList<Vector3> pooledList = Pool.Get<PooledList<Vector3>>())
			{
				float num = UnityEngine.Random.Range(this.distanceRange.x, this.distanceRange.y);
				global::Eqs.SamplePositionsInDonutShape(base.Agent.NavPosition, pooledList, num, 8);
				bool flag = Vector3.Distance(this.spawnPosition.Value, this.Owner.transform.position) > this.homeRadius;
				using (global::Eqs.PooledScoreList pooledScoreList = Pool.Get<global::Eqs.PooledScoreList>())
				{
					Vector3 normalized = (this.spawnPosition.Value - this.Owner.transform.position).normalized;
					foreach (Vector3 vector in pooledList)
					{
						float num2 = 0f;
						if (flag)
						{
							num2 += Mathx.RemapValClamped(Vector3.Dot(normalized, (vector - this.Owner.transform.position).normalized), -1f, 1f, 0f, 1f);
							if (base.Agent.IsPositionOnFavoredTerrain(vector))
							{
								num2 += 0.25f;
							}
						}
						else
						{
							num2 += UnityEngine.Random.value;
							if (base.Agent.IsPositionOnFavoredTerrain(vector))
							{
								num2 += 10f;
							}
						}
						pooledScoreList.Add(new ValueTuple<Vector3, float>(vector, num2));
					}
					pooledScoreList.SortByScoreDesc(this.Owner, "navigation");
					foreach (ValueTuple<Vector3, float> valueTuple in pooledScoreList)
					{
						Vector3 item = valueTuple.Item1;
						Vector3 vector2;
						if (base.Agent.SamplePosition(item, out vector2, 10f) && (base.Agent.canSwim || !base.Agent.IsInWater(vector2)) && base.Agent.SetDestination(vector2, false))
						{
							float ratio = Mathf.InverseLerp(0f, this.distanceRange.y, num);
							base.Agent.SetSpeedRatio(ratio, this.minSpeed, this.maxSpeed, 0);
							return true;
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060091B0 RID: 37296 RVA: 0x0033E3FC File Offset: 0x0033C5FC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath)
			{
				return EFSMStateStatus.Success;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x060091B1 RID: 37297 RVA: 0x0033E414 File Offset: 0x0033C614
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x060091B2 RID: 37298 RVA: 0x0033E428 File Offset: 0x0033C628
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

		// Token: 0x04008BA6 RID: 35750
		[SerializeField]
		private Vector2 distanceRange = new Vector2(10f, 20f);

		// Token: 0x04008BA7 RID: 35751
		[SerializeField]
		private float homeRadius = 50f;

		// Token: 0x04008BA8 RID: 35752
		[SerializeField]
		private LimitedTurnNavAgent.Speeds minSpeed;

		// Token: 0x04008BA9 RID: 35753
		[SerializeField]
		private LimitedTurnNavAgent.Speeds maxSpeed = LimitedTurnNavAgent.Speeds.Sprint;

		// Token: 0x04008BAA RID: 35754
		[SerializeField]
		protected bool favourWater;

		// Token: 0x04008BAB RID: 35755
		private Vector3? spawnPosition;
	}
}
