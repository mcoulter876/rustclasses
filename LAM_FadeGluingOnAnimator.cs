using System;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016DA RID: 5850
	public class LAM_FadeGluingOnAnimator : LAM_FadeOnAnimatorStatusBase
	{
		// Token: 0x06008623 RID: 34339 RVA: 0x002F5874 File Offset: 0x002F3A74
		protected override void OnFadeAction(LegsAnimator.LegsAnimatorCustomModuleHelper helper, float fadeValue)
		{
			helper.Parent.MainGlueBlend = fadeValue;
		}
	}
}
