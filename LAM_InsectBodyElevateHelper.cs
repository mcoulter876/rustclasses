using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016CE RID: 5838
	public class LAM_InsectBodyElevateHelper : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085F7 RID: 34295 RVA: 0x002F41C8 File Offset: 0x002F23C8
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._AdjustPowerV = helper.RequestVariable("Adjust Power", 1f);
			this._AdjustingSpeedV = helper.RequestVariable("Adjusting Speed", 1f);
		}

		// Token: 0x060085F8 RID: 34296 RVA: 0x002F4200 File Offset: 0x002F2400
		public override void OnLateUpdatePreApply(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			float num = base.LA.HipsSetup._Hips_LastHipsOffset;
			if (num < 0f)
			{
				num = -num;
			}
			else
			{
				num = 0f;
			}
			if (this._AdjustingSpeedV.GetFloat() >= 1f)
			{
				this.currentHeightAdjust = num;
			}
			else
			{
				this.currentHeightAdjust = Mathf.SmoothDamp(this.currentHeightAdjust, num, ref this.sd_currentHeightAdjust, Mathf.Lerp(0.16f, 0.005f, this._AdjustingSpeedV.GetFloat()));
			}
			base.LA.Hips.position += base.LA.Up * this.currentHeightAdjust * base.EffectBlend * this._AdjustPowerV.GetFloat();
		}

		// Token: 0x04007F43 RID: 32579
		private float currentHeightAdjust;

		// Token: 0x04007F44 RID: 32580
		private float sd_currentHeightAdjust;

		// Token: 0x04007F45 RID: 32581
		private LegsAnimator.Variable _AdjustPowerV;

		// Token: 0x04007F46 RID: 32582
		private LegsAnimator.Variable _AdjustingSpeedV;
	}
}
