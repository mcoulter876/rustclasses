using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018A8 RID: 6312
	[global::SoftRequireComponent(typeof(LimitedTurnNavAgent), typeof(SenseComponent), typeof(BlackboardComponent))]
	[Serializable]
	public class State_ApproachFood : State_MoveToTarget
	{
		// Token: 0x0600919F RID: 37279 RVA: 0x0033DA80 File Offset: 0x0033BC80
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindFood(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			if (baseEntity.WaterFactor() > 0f || !base.Agent.CanReach(baseEntity.transform.position, false))
			{
				base.Blackboard.Add("TriedToApproachUnreachableFood", 30f);
				SingletonComponent<global::NpcFoodManager>.Instance.Remove(baseEntity);
				return EFSMStateStatus.Failure;
			}
			return base.OnStateEnter();
		}

		// Token: 0x060091A0 RID: 37280 RVA: 0x0033DAF0 File Offset: 0x0033BCF0
		protected override bool GetMoveDestination(out Vector3 destination)
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindFood(out baseEntity))
			{
				destination = Vector3.zero;
				return false;
			}
			destination = baseEntity.transform.position;
			return true;
		}

		// Token: 0x04008B96 RID: 35734
		public const string TriedToApproachUnreachableFood = "TriedToApproachUnreachableFood";
	}
}
