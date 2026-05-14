using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D3 RID: 5843
	public class LAM_RotationStability : LegsAnimatorControlModuleBase
	{
		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06008609 RID: 34313 RVA: 0x002F48D4 File Offset: 0x002F2AD4
		public override bool AskForSpineBone
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600860A RID: 34314 RVA: 0x002F48D8 File Offset: 0x002F2AD8
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			base.OnInit(helper);
			this._powerV = helper.RequestVariable("Rotation Power", 0.4f);
			this._compenV = helper.RequestVariable("Compensate Spine", 0.5f);
			this._sideV = helper.RequestVariable("Side Multiplier", -1f);
			this._forwV = helper.RequestVariable("Forward Multiplier", 1f);
		}

		// Token: 0x0600860B RID: 34315 RVA: 0x002F4958 File Offset: 0x002F2B58
		public override void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			float num = this._powerV.GetFloat() * base.EffectBlend;
			if (num != 0f)
			{
				Vector3 vector = Vector3.zero;
				vector += base.LA._Get_Hips_StabilityLocalOffset;
				vector += base.LA._Get_Hips_StabilityLocalAdjustement;
				vector.x /= base.LA.ScaleReferenceNoScale;
				vector.z += vector.y * 0.4f;
				vector.z /= base.LA.ScaleReferenceNoScale;
				vector.x *= 60f;
				vector.z *= 60f;
				Quaternion quaternion = Quaternion.identity;
				float num2 = 1f / Mathf.Max(0.15f, base.LA.StabilizeCenterOfMass) * 0.5f;
				quaternion *= Quaternion.AngleAxis(vector.z * num * this._forwV.GetFloat() * num2, base.LA.BaseTransform.right);
				quaternion *= Quaternion.AngleAxis(vector.x * num * this._sideV.GetFloat() * num2, base.LA.BaseTransform.forward);
				base.LA._LastHipsRotationOffsetOutsideInfo *= quaternion;
				for (int i = 0; i < base.LA.HipsHubs.Count; i++)
				{
					base.LA.HipsHubs[i]._LastHipsRotationOffsetOutsideInfo *= quaternion;
				}
				if (base.LA.SpineBone != null)
				{
					Quaternion b = Quaternion.identity;
					if (base.LA.SpineBone != null)
					{
						b = base.LA.SpineBone.rotation;
					}
					base.LA.Hips.rotation = quaternion * base.LA.Hips.rotation;
					base.LA.SpineBone.rotation = Quaternion.Lerp(base.LA.SpineBone.rotation, b, this._compenV.GetFloat());
					return;
				}
				base.LA.Hips.rotation = quaternion * base.LA.Hips.rotation;
			}
		}

		// Token: 0x04007F5C RID: 32604
		private LegsAnimator.Variable _powerV;

		// Token: 0x04007F5D RID: 32605
		private LegsAnimator.Variable _compenV;

		// Token: 0x04007F5E RID: 32606
		private LegsAnimator.Variable _sideV;

		// Token: 0x04007F5F RID: 32607
		private LegsAnimator.Variable _forwV;
	}
}
