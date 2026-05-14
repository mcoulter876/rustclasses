using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200187D RID: 6269
	public class Trans_TargetCamping : FSMTransitionBase
	{
		// Token: 0x060090E3 RID: 37091 RVA: 0x003375D4 File Offset: 0x003357D4
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetCamping", 0))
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
					result = visibilityStatus.IsCamping;
				}
			}
			return result;
		}
	}
}
