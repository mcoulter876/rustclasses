using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200187A RID: 6266
	public class Trans_TargetLost : FSMTransitionBase
	{
		// Token: 0x060090DD RID: 37085 RVA: 0x00337474 File Offset: 0x00335674
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetLost", 0))
			{
				global::BaseEntity entity;
				SenseComponent.VisibilityStatus visibilityStatus;
				if (!base.Senses.FindTarget(out entity))
				{
					result = false;
				}
				else if (!base.Senses.GetVisibilityStatus(entity, out visibilityStatus) || visibilityStatus.IsVisible)
				{
					result = false;
				}
				else
				{
					result = (visibilityStatus.timeNotVisible >= this.minLostDuration);
				}
			}
			return result;
		}

		// Token: 0x04008AC9 RID: 35529
		public float minLostDuration = 10f;
	}
}
