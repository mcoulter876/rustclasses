using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200187C RID: 6268
	public class Trans_TargetSurprised : FSMTransitionBase
	{
		// Token: 0x060090E1 RID: 37089 RVA: 0x00337568 File Offset: 0x00335768
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetSurprised", 0))
			{
				global::BaseEntity entity;
				SenseComponent.VisibilityStatus visibilityStatus;
				if (!base.Senses.FindTarget(out entity))
				{
					result = true;
				}
				else if (!base.Senses.GetVisibilityStatus(entity, out visibilityStatus))
				{
					result = true;
				}
				else
				{
					result = visibilityStatus.TryConsumeSurprise();
				}
			}
			return result;
		}
	}
}
