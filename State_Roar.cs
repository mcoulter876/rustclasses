using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001897 RID: 6295
	[Serializable]
	public class State_Roar : State_PlayAnimation
	{
		// Token: 0x0600916D RID: 37229 RVA: 0x0033B98C File Offset: 0x00339B8C
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (!base.Senses.FindTarget(out baseEntity))
			{
				return EFSMStateStatus.Failure;
			}
			base.Blackboard.Add("AlreadyRoared", 30f);
			return base.OnStateEnter();
		}

		// Token: 0x04008B47 RID: 35655
		public const string AlreadyRoared = "AlreadyRoared";
	}
}
