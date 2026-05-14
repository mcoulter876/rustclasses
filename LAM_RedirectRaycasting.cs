using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D2 RID: 5842
	[CreateAssetMenu(fileName = "LAM_RedirectRaycasting", menuName = "FImpossible Creations/Legs Animator/Control Module - Redirect Raycasting", order = 1)]
	public class LAM_RedirectRaycasting : LegsAnimatorControlModuleBase
	{
		// Token: 0x06008606 RID: 34310 RVA: 0x002F4830 File Offset: 0x002F2A30
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			base.OnInit(helper);
			this._LocalDirection = helper.RequestVariable("Rotate Raycast", new Vector3(75f, 0f, 0f));
		}

		// Token: 0x06008607 RID: 34311 RVA: 0x002F4864 File Offset: 0x002F2A64
		public override void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			Quaternion lhs = Quaternion.Euler(this._LocalDirection.GetVector3());
			Matrix4x4 mx = Matrix4x4.TRS(base.LA.BaseTransform.position, lhs * base.LA.BaseTransform.rotation, base.LA.BaseTransform.lossyScale);
			base.LA.User_OverwriteCastMatrix(mx);
		}

		// Token: 0x04007F5B RID: 32603
		private LegsAnimator.Variable _LocalDirection;
	}
}
