using System;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B2 RID: 6322
	[Serializable]
	public class State_Bark : State_PlayAnimation
	{
		// Token: 0x060091C2 RID: 37314 RVA: 0x0033EA5C File Offset: 0x0033CC5C
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity targetEntity;
			if (!base.Senses.FindTarget(out targetEntity))
			{
				return EFSMStateStatus.Failure;
			}
			base.Blackboard.Add("WolfNearbyAlreadyBarked", 30f);
			using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
			{
				base.Senses.GetInitialAllies(pooledList);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					baseEntity.GetComponent<BlackboardComponent>().Add("WolfNearbyAlreadyBarked", 30f);
					Wolf2FSM otherWolf = baseEntity.GetComponent<Wolf2FSM>();
					this.Owner.Invoke(delegate()
					{
						otherWolf.Bark(targetEntity);
					}, Mathf.Max(0f, this.Animation.length + UnityEngine.Random.Range(-0.5f, 0.5f)));
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x04008BBA RID: 35770
		public const string WolfNearbyAlreadyBarked = "WolfNearbyAlreadyBarked";
	}
}
