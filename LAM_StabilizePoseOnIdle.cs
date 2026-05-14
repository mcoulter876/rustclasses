using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D5 RID: 5845
	public class LAM_StabilizePoseOnIdle : LegsAnimatorControlModuleBase
	{
		// Token: 0x06008610 RID: 34320 RVA: 0x002F4E48 File Offset: 0x002F3048
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._blendV = helper.RequestVariable("Blend", 1f);
			this._adjSpeed = helper.RequestVariable("Adjusting Speed", 1f);
		}

		// Token: 0x06008611 RID: 34321 RVA: 0x002F4E80 File Offset: 0x002F3080
		public override void OnReInitialize(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.currentHeightAdjust = Vector3.zero;
			this.sd_currentHeightAdjust = Vector3.zero;
		}

		// Token: 0x06008612 RID: 34322 RVA: 0x002F4E98 File Offset: 0x002F3098
		public override void OnLateUpdatePreApply(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (base.LA.Legs.Count < 2)
			{
				return;
			}
			bool flag = false;
			if (!base.LA.IsMoving)
			{
				flag = true;
				if (base.LA.UseGluing)
				{
					for (int i = 0; i < base.LA.Legs.Count; i++)
					{
						if (!base.LA.Legs[i].G_Attached)
						{
							flag = false;
							break;
						}
					}
				}
			}
			if (flag)
			{
				LegsAnimator.Leg leg = base.LA.Legs[0];
				Vector3 vector = leg._PreviousFinalIKPos + leg.AnkleH.Bone.TransformVector(leg.AnkleToFeetEnd * 0.6f);
				for (int j = 1; j < base.LA.Legs.Count; j++)
				{
					leg = base.LA.Legs[j];
					Vector3 b = leg._PreviousFinalIKPos + leg.AnkleH.Bone.TransformVector(leg.AnkleToFeetEnd * 0.6f);
					vector = Vector3.LerpUnclamped(vector, b, 0.5f);
				}
				vector = base.LA.ToRootLocalSpace(vector);
				vector.y = 0f;
				Vector3 b2 = base.LA.ToRootLocalSpace(base.LA._LastAppliedHipsFinalPosition);
				b2.y = 0f;
				vector -= b2;
				vector = base.LA.RootToWorldSpaceVec(vector);
				this.currentHeightAdjust = Vector3.SmoothDamp(this.currentHeightAdjust, vector, ref this.sd_currentHeightAdjust, 0.05f + this._adjSpeed.GetFloat() * 0.3f, 1000000f, base.LA.DeltaTime);
			}
			else
			{
				this.currentHeightAdjust = Vector3.SmoothDamp(this.currentHeightAdjust, Vector3.zero, ref this.sd_currentHeightAdjust, 0.05f + this._adjSpeed.GetFloat() * 0.3f, 1000000f, base.LA.DeltaTime);
			}
			base.LA.Hips.position += this.currentHeightAdjust * base.EffectBlend * this._blendV.GetFloat() * base.LA._MainBlend;
			(base.LA.BaseTransform.position + this.currentHeightAdjust + Vector3.up * 2.4f).y = base.LA._LastAppliedHipsFinalPosition.y + 2f;
		}

		// Token: 0x04007F66 RID: 32614
		private Vector3 currentHeightAdjust = Vector3.zero;

		// Token: 0x04007F67 RID: 32615
		private Vector3 sd_currentHeightAdjust = Vector3.zero;

		// Token: 0x04007F68 RID: 32616
		private LegsAnimator.Variable _blendV;

		// Token: 0x04007F69 RID: 32617
		private LegsAnimator.Variable _adjSpeed;
	}
}
