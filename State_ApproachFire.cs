using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018BA RID: 6330
	[Serializable]
	public class State_ApproachFire : State_CircleDynamic
	{
		// Token: 0x060091DC RID: 37340 RVA: 0x0033F1EC File Offset: 0x0033D3EC
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus result = base.OnStateEnter();
			base.Agent.deceleration.Value = 6f;
			this.distanceSpeedRange.x = 16f;
			return result;
		}

		// Token: 0x060091DD RID: 37341 RVA: 0x0033F21C File Offset: 0x0033D41C
		public override void OnStateExit()
		{
			base.Agent.deceleration.Reset();
			base.OnStateExit();
		}
	}
}
