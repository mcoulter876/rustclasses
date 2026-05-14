using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018EA RID: 6378
	[Serializable]
	public class Trans_TargetIsInSafeZone : FSMTransitionBase
	{
		// Token: 0x060092AA RID: 37546 RVA: 0x003425B4 File Offset: 0x003407B4
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetIsInSafeZone", 0))
			{
				global::BaseEntity baseEntity;
				result = (base.Senses.FindTarget(out baseEntity) && baseEntity.InSafeZone());
			}
			return result;
		}
	}
}
