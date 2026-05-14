using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C3 RID: 5827
	public class LAM_BasicPoseAdjust : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085BC RID: 34236 RVA: 0x002F1684 File Offset: 0x002EF884
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._AdjustPowerX = helper.RequestVariable("Adjust X Positioning", 1f);
			this._AdjustPowerZ = helper.RequestVariable("Adjust Z Positioning", 1f);
			List<LegsAnimator.Leg> list = new List<LegsAnimator.Leg>();
			if (helper.customStringList == null || helper.customStringList.Count == 0)
			{
				for (int i = 0; i < base.LA.Legs.Count; i++)
				{
					list.Add(base.LA.Legs[i]);
				}
			}
			else
			{
				for (int j = 0; j < helper.customStringList.Count; j++)
				{
					if (helper.customStringList[j] == "1")
					{
						list.Add(base.LA.Legs[j]);
					}
				}
			}
			if (list.Count == 0)
			{
				helper.Enabled = false;
				Debug.Log("[Legs Animator] Fade On Animation Module: No legs definition!");
				return;
			}
			this.legs = list.ToArray();
		}

		// Token: 0x060085BD RID: 34237 RVA: 0x002F1784 File Offset: 0x002EF984
		public override void OnAfterAnimatorCaptureUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (this.legs == null)
			{
				return;
			}
			float effectBlend = base.EffectBlend;
			for (int i = 0; i < this.legs.Length; i++)
			{
				LegsAnimator.Leg leg = this.legs[i];
				Vector3 vector = base.LA.ToRootLocalSpace(leg._AnimatorEndBonePos);
				Vector3 vector2 = vector;
				vector2.x *= this._AdjustPowerX.GetFloat();
				vector2.z *= this._AdjustPowerZ.GetFloat();
				if (effectBlend < 1f)
				{
					vector2 = Vector3.LerpUnclamped(vector, vector2, effectBlend);
				}
				leg.OverrideAnimatorAnklePosition(base.LA.RootToWorldSpace(vector2));
			}
		}

		// Token: 0x04007ECB RID: 32459
		private LegsAnimator.Variable _AdjustPowerX;

		// Token: 0x04007ECC RID: 32460
		private LegsAnimator.Variable _AdjustPowerZ;

		// Token: 0x04007ECD RID: 32461
		[NonSerialized]
		private LegsAnimator.Leg[] legs;
	}
}
