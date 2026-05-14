using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001877 RID: 6263
	public class Trans_CanSeeTarget : FSMTransitionBase
	{
		// Token: 0x060090D6 RID: 37078 RVA: 0x003371FC File Offset: 0x003353FC
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_CanSeeTarget", 0))
			{
				global::BaseEntity entity;
				SenseComponent.VisibilityStatus visibilityStatus;
				if (!base.Senses.FindTarget(out entity))
				{
					result = false;
				}
				else if (!base.Senses.GetVisibilityStatus(entity, out visibilityStatus))
				{
					result = false;
				}
				else
				{
					result = (visibilityStatus.IsVisible && visibilityStatus.IsAware);
				}
			}
			return result;
		}
	}
}
