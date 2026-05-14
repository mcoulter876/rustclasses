using System;
using Facepunch;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018AE RID: 6318
	[Serializable]
	public class State_Howl : State_PlayAnimation
	{
		// Token: 0x060091BB RID: 37307 RVA: 0x0033E8E4 File Offset: 0x0033CAE4
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity targetEntity;
			if (!base.Senses.FindTarget(out targetEntity))
			{
				return EFSMStateStatus.Failure;
			}
			if (!base.Agent.CanReach(targetEntity.transform.position, true))
			{
				base.Agent.ResetPath();
				return EFSMStateStatus.Failure;
			}
			base.Blackboard.Add("WolfNearbyAlreadyHowled", 30f);
			using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
			{
				base.Senses.GetInitialAllies(pooledList);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					baseEntity.GetComponent<BlackboardComponent>().Add("WolfNearbyAlreadyHowled", 30f);
					Wolf2FSM otherWolf = baseEntity.GetComponent<Wolf2FSM>();
					this.Owner.Invoke(delegate()
					{
						otherWolf.Howl(targetEntity);
					}, 1f);
				}
			}
			return base.OnStateEnter();
		}

		// Token: 0x04008BB5 RID: 35765
		public const string WolfNearbyAlreadyHowled = "WolfNearbyAlreadyHowled";
	}
}
