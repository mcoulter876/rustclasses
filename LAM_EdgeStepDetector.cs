using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C8 RID: 5832
	public class LAM_EdgeStepDetector : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085E0 RID: 34272 RVA: 0x002F3410 File Offset: 0x002F1610
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.initTime = Time.time;
			this.iterationsV = helper.RequestVariable("Iterations", 5);
		}

		// Token: 0x060085E1 RID: 34273 RVA: 0x002F3434 File Offset: 0x002F1634
		public override void OnReInitialize(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.initTime = Time.time;
		}

		// Token: 0x060085E2 RID: 34274 RVA: 0x002F3444 File Offset: 0x002F1644
		public override void Leg_LatePreRaycastingUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
			if (Time.time - this.initTime < 0.1f)
			{
				return;
			}
			if (leg.User_RaycastHittedSource)
			{
				leg.User_RestoreRaycasting();
				return;
			}
			Vector3 b = base.LegsAnim.ToRootLocalSpace(leg.ParentHub.LastKeyframePosition);
			Vector3 vector = base.LegsAnim.ToRootLocalSpace(leg.lastRaycastingOrigin);
			b.y = vector.y;
			b.z = vector.z;
			RaycastHit hit = default(RaycastHit);
			float num = Vector3.Distance(leg.lastRaycastingOrigin, leg.lastRaycastingEndPoint);
			float num2 = (float)this.iterationsV.GetInt();
			for (float num3 = 1f; num3 <= num2; num3 += 1f)
			{
				Vector3 vector2 = Vector3.LerpUnclamped(vector, b, 0.1f + num3 / num2);
				vector2 = base.LegsAnim.RootToWorldSpace(vector2);
				if (Physics.Raycast(vector2, -base.LegsAnim.Up, out hit, num * 1.01f, base.LegsAnim.GroundMask, QueryTriggerInteraction.Ignore))
				{
					break;
				}
			}
			if (hit.transform == null)
			{
				leg.User_RestoreRaycasting();
				return;
			}
			leg.User_OverrideRaycastHit(hit, false);
		}

		// Token: 0x04007F1B RID: 32539
		private LegsAnimator.Variable iterationsV;

		// Token: 0x04007F1C RID: 32540
		private float initTime;
	}
}
