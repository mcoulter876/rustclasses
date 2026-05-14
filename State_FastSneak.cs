using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200189E RID: 6302
	[Serializable]
	public class State_FastSneak : State_CircleDynamic
	{
		// Token: 0x06009184 RID: 37252 RVA: 0x0033C8D0 File Offset: 0x0033AAD0
		public override EFSMStateStatus OnStateEnter()
		{
			base.Agent.deceleration.Value = 10f;
			return base.OnStateEnter();
		}

		// Token: 0x06009185 RID: 37253 RVA: 0x0033C8F0 File Offset: 0x0033AAF0
		protected override void SetSpeed(global::BaseEntity target, float distToTarget, float normalizedDist)
		{
			global::BasePlayer basePlayer;
			if (!target.ToNonNpcPlayer(out basePlayer))
			{
				base.SetSpeed(target, distToTarget, normalizedDist);
				return;
			}
			if (distToTarget > 50f)
			{
				base.Agent.SetSpeed(8.25f);
				return;
			}
			if (basePlayer.modelState.sprinting && distToTarget < 20f)
			{
				base.Agent.SetSpeed(6.875f);
				return;
			}
			if (basePlayer.modelState.sprinting)
			{
				base.Agent.SetSpeed(8.25f);
				return;
			}
			if (basePlayer.modelState.ducked || basePlayer.estimatedSpeed < 0.1f)
			{
				base.Agent.SetSpeed(1.7f);
				return;
			}
			base.Agent.SetSpeed(3.5f);
		}
	}
}
