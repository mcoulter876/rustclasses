using System;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016CB RID: 5835
	public class LAM_HardGlueOnStop : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085E8 RID: 34280 RVA: 0x002F3B68 File Offset: 0x002F1D68
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._beforeV = helper.RequestVariable("Hard Glue Before Move", 0f);
		}

		// Token: 0x060085E9 RID: 34281 RVA: 0x002F3B88 File Offset: 0x002F1D88
		public override void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (!base.LA.IsMoving && base.LA.IsGrounded && base.LA.StoppedTime < this.ForceForSeconds)
			{
				for (int i = 0; i < base.LA.Legs.Count; i++)
				{
					LegsAnimator.Leg leg = base.LA.Legs[i];
					if (leg.AnkleH.LastKeyframeRootPos.z > -base.LA.ScaleReferenceNoScale * this.FrontMargin)
					{
						leg.G_CustomForceAttach = true;
					}
				}
			}
			if (this._beforeV.GetFloat() > 0f && base.LA.IsMoving && base.LA.IsGrounded && base.LA.MovingTime < this._beforeV.GetFloat())
			{
				for (int j = 0; j < base.LA.Legs.Count; j++)
				{
					LegsAnimator.Leg leg2 = base.LA.Legs[j];
					if (leg2.IKProcessor.GetStretchValue(leg2.IKProcessor.IKTargetPosition) < 1.01f)
					{
						leg2.G_CustomForceAttach = true;
					}
				}
			}
		}

		// Token: 0x04007F2C RID: 32556
		public float FrontMargin = 0.3f;

		// Token: 0x04007F2D RID: 32557
		public float ForceForSeconds = 0.6f;

		// Token: 0x04007F2E RID: 32558
		private LegsAnimator.Variable _beforeV;
	}
}
