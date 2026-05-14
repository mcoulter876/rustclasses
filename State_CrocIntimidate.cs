using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001854 RID: 6228
	[Serializable]
	public class State_CrocIntimidate : FSMStateBase
	{
		// Token: 0x06009027 RID: 36903 RVA: 0x00332E18 File Offset: 0x00331018
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			global::BaseCombatEntity baseCombatEntity = this.Owner as global::BaseCombatEntity;
			if (baseCombatEntity == null)
			{
				return EFSMStateStatus.Failure;
			}
			this.remainingDuration = Mathx.RemapValClamped(baseCombatEntity.healthFraction, 1f, 0.3f, 5f, 0f);
			if (this.remainingDuration == 0f)
			{
				return EFSMStateStatus.Success;
			}
			return result;
		}

		// Token: 0x06009028 RID: 36904 RVA: 0x00332E74 File Offset: 0x00331074
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (this.remainingDuration > 0f)
			{
				this.remainingDuration -= deltaTime;
				if (this.remainingDuration <= 0f)
				{
					return EFSMStateStatus.Success;
				}
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x04008A46 RID: 35398
		private float remainingDuration;
	}
}
