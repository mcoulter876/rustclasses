using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018B1 RID: 6321
	[Serializable]
	public class State_Growl : State_PlayAnimationRM
	{
		// Token: 0x060091C0 RID: 37312 RVA: 0x0033EA34 File Offset: 0x0033CC34
		public override EFSMStateStatus OnStateEnter()
		{
			base.Blackboard.Increment("AlreadyGrowled", 30f);
			return base.OnStateEnter();
		}

		// Token: 0x04008BB9 RID: 35769
		public const string AlreadyGrowled = "AlreadyGrowled";
	}
}
