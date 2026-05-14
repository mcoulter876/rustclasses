using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016DC RID: 5852
	public class LAM_FadeLegsSystemOnAnimator : LAM_FadeOnAnimatorStatusBase
	{
		// Token: 0x06008628 RID: 34344 RVA: 0x002F5948 File Offset: 0x002F3B48
		protected override void OnFadeAction(LegsAnimator.LegsAnimatorCustomModuleHelper helper, float fadeValue)
		{
			helper.Parent.LegsAnimatorBlend = Mathf.Max(0.001f, fadeValue);
		}
	}
}
