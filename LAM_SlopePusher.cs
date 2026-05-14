using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D4 RID: 5844
	public class LAM_SlopePusher : LegsAnimatorControlModuleBase
	{
		// Token: 0x0600860D RID: 34317 RVA: 0x002F4BC0 File Offset: 0x002F2DC0
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._powerV = helper.RequestVariable("Offset Power", 0.6f);
			this._thresV = helper.RequestVariable("Push Threshold", 0.5f);
			this._rapidV = helper.RequestVariable("Offset Rapidity", 0.5f);
			this._pushBackV = helper.RequestVariable("Push Back", 0f);
		}

		// Token: 0x0600860E RID: 34318 RVA: 0x002F4C3C File Offset: 0x002F2E3C
		public override void Leg_LateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
			Vector3 vector = Vector3.zero;
			if (leg.A_WasAligning)
			{
				float num = base.LA.ScaleReferenceNoScale * 0.25f * this._thresV.GetFloat();
				if (leg.groundHitRootSpacePos.y > num)
				{
					float d = Mathf.InverseLerp(5f, 50f, leg.raycastSlopeAngle);
					float num2 = (leg.groundHitRootSpacePos.y - num) / (num * 1.5f);
					Vector2 normalized = new Vector2(leg.groundHitRootSpacePos.x, leg.groundHitRootSpacePos.z).normalized;
					vector -= new Vector3(normalized.x, -0.033f, normalized.y) * (num2 * num) * this._powerV.GetFloat() * 2f * d;
				}
				if (this._pushBackV.GetFloat() > 0f && base.LA.DesiredMovementDirection != Vector3.zero)
				{
					float num3 = this._powerV.GetFloat();
					if (num3 <= 0f)
					{
						num3 = 1f;
					}
					float num4 = -Vector3.Dot(vector.normalized, base.LA.DesiredMovementDirection.normalized);
					if (num4 < 0f)
					{
						vector *= Mathf.Max(-1f, num4 * 2f) * (this._pushBackV.GetFloat() / num3);
					}
				}
			}
			this.offsetV = Vector3.SmoothDamp(this.offsetV, vector, ref this._Sd_offsetV, 0.2f - this._rapidV.GetFloat() * 0.199f, 1000000f, base.LA.DeltaTime);
			base.LA._Hips_Modules_ExtraWOffset += base.LA.RootToWorldSpaceVec(this.offsetV);
		}

		// Token: 0x04007F60 RID: 32608
		private LegsAnimator.Variable _powerV;

		// Token: 0x04007F61 RID: 32609
		private LegsAnimator.Variable _thresV;

		// Token: 0x04007F62 RID: 32610
		private LegsAnimator.Variable _rapidV;

		// Token: 0x04007F63 RID: 32611
		private LegsAnimator.Variable _pushBackV;

		// Token: 0x04007F64 RID: 32612
		private Vector3 offsetV = Vector3.zero;

		// Token: 0x04007F65 RID: 32613
		private Vector3 _Sd_offsetV = Vector3.zero;
	}
}
