using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200189F RID: 6303
	[Serializable]
	public class Trans_IsTargetDown : FSMTransitionBase
	{
		// Token: 0x06009187 RID: 37255 RVA: 0x0033C9B4 File Offset: 0x0033ABB4
		protected override bool EvaluateInternal()
		{
			global::BaseEntity entity;
			global::BasePlayer basePlayer;
			return base.Senses.FindTarget(out entity) && entity.ToNonNpcPlayer(out basePlayer) && basePlayer.IsWounded();
		}
	}
}
