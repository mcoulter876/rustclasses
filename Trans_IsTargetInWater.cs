using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018E7 RID: 6375
	[Serializable]
	public class Trans_IsTargetInWater : FSMTransitionBase
	{
		// Token: 0x060092A4 RID: 37540 RVA: 0x0034245C File Offset: 0x0034065C
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_IsTargetInWater", 0))
			{
				global::BaseEntity entity;
				global::BasePlayer basePlayer;
				SenseComponent.VisibilityStatus visibilityStatus;
				if (!base.Senses.FindTarget(out entity))
				{
					result = false;
				}
				else if (!entity.ToNonNpcPlayer(out basePlayer))
				{
					result = false;
				}
				else if (!base.Senses.GetVisibilityStatus(entity, out visibilityStatus))
				{
					result = false;
				}
				else
				{
					result = visibilityStatus.isInWaterCached;
				}
			}
			return result;
		}
	}
}
