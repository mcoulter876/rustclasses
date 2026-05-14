using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D1 RID: 5841
	public class LAM_ParamChanger_UnglueOnAngle : LegsAnimatorControlModuleBase
	{
		// Token: 0x06008603 RID: 34307 RVA: 0x002F47BC File Offset: 0x002F29BC
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._UnglueAngleOnMoving = helper.RequestVariable("Unglue Angle On Moving", 70f);
			this.initialUnglueOn = base.LA.UnglueOn;
		}

		// Token: 0x06008604 RID: 34308 RVA: 0x002F47EC File Offset: 0x002F29EC
		public override void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			base.LA.UnglueOn = Mathf.Lerp(this.initialUnglueOn, this._UnglueAngleOnMoving.GetFloat(), base.LA.IsMovingBlend);
		}

		// Token: 0x04007F59 RID: 32601
		private LegsAnimator.Variable _UnglueAngleOnMoving;

		// Token: 0x04007F5A RID: 32602
		private float initialUnglueOn = 30f;
	}
}
