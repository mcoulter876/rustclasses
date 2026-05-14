using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016DB RID: 5851
	public class LAM_FadeGluingOnAnimatorParam : LegsAnimatorControlModuleBase
	{
		// Token: 0x06008625 RID: 34341 RVA: 0x002F588C File Offset: 0x002F3A8C
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			string @string = helper.RequestVariable("Disable Gluing On Bool Param", "Animator Param Name").GetString();
			this._hash = Animator.StringToHash(@string);
		}

		// Token: 0x06008626 RID: 34342 RVA: 0x002F58BC File Offset: 0x002F3ABC
		public override void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (helper.Parent.Mecanim.GetBool(this._hash))
			{
				helper.Parent.MainGlueBlend = Mathf.MoveTowards(helper.Parent.MainGlueBlend, 0.001f, Time.deltaTime * 7f);
				return;
			}
			helper.Parent.MainGlueBlend = Mathf.MoveTowards(helper.Parent.MainGlueBlend, 1f, Time.deltaTime * 7f);
		}

		// Token: 0x04007F7D RID: 32637
		private int _hash = -1;
	}
}
