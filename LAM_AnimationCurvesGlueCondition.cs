using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C1 RID: 5825
	public class LAM_AnimationCurvesGlueCondition : LegsAnimatorControlModuleBase
	{
		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060085AF RID: 34223 RVA: 0x002F106C File Offset: 0x002EF26C
		private LegsAnimator.Variable FloorValueBelowVar
		{
			get
			{
				return this._useHelper.RequestVariable("Floor Value Below", 0.01f);
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060085B0 RID: 34224 RVA: 0x002F1088 File Offset: 0x002EF288
		private LegsAnimator.Variable IgnoreMidConditionsVar
		{
			get
			{
				return this._useHelper.RequestVariable("Ignore Mid Conditions", false);
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060085B1 RID: 34225 RVA: 0x002F10A0 File Offset: 0x002EF2A0
		private LegsAnimator.Variable AllowHeightGlueOnLevelVar
		{
			get
			{
				return this._useHelper.RequestVariable("Allow Height Glue On Level", -1f);
			}
		}

		// Token: 0x060085B2 RID: 34226 RVA: 0x002F10BC File Offset: 0x002EF2BC
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (base.LA.Mecanim == null)
			{
				return;
			}
			if (helper.customStringList == null)
			{
				return;
			}
			this._useHelper = helper;
			this._play_FloorValueBelow = this.FloorValueBelowVar;
			this._play_IgnoreMidConditions = this.IgnoreMidConditionsVar;
			this._play_AllowHeightGlueOnLevels = this.AllowHeightGlueOnLevelVar;
			this.animatorHashes = new List<int>();
			int num = 0;
			while (num < base.LA.Legs.Count && num < helper.customStringList.Count)
			{
				this.animatorHashes.Add(Animator.StringToHash(helper.customStringList[num]));
				num++;
			}
			this.initialized = true;
		}

		// Token: 0x060085B3 RID: 34227 RVA: 0x002F1168 File Offset: 0x002EF368
		public override void Leg_LateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
			if (!this.initialized)
			{
				return;
			}
			if (leg.G_CustomForceAttach)
			{
				return;
			}
			float num = base.LA.Mecanim.GetFloat(this.animatorHashes[leg.PlaymodeIndex]);
			if (num <= this._play_AllowHeightGlueOnLevels.GetFloat() && leg.A_PreWasAligning)
			{
				num = this._play_FloorValueBelow.GetFloat() - 0.01f;
			}
			if (num <= this._play_FloorValueBelow.GetFloat())
			{
				leg.G_CustomForceAttach = (base.LA.GroundedTime > 0.2f);
				if (this._play_IgnoreMidConditions.GetBool())
				{
					leg.G_CustomForceNOTDetach = true;
					return;
				}
			}
			else
			{
				leg.G_CustomForceNOTAttach = true;
				if (this._play_IgnoreMidConditions.GetBool())
				{
					leg.G_CustomForceDetach = true;
				}
			}
		}

		// Token: 0x04007EBC RID: 32444
		private LegsAnimator.LegsAnimatorCustomModuleHelper _useHelper;

		// Token: 0x04007EBD RID: 32445
		private LegsAnimator.Variable _play_FloorValueBelow;

		// Token: 0x04007EBE RID: 32446
		private LegsAnimator.Variable _play_IgnoreMidConditions;

		// Token: 0x04007EBF RID: 32447
		private LegsAnimator.Variable _play_AllowHeightGlueOnLevels;

		// Token: 0x04007EC0 RID: 32448
		private List<int> animatorHashes;

		// Token: 0x04007EC1 RID: 32449
		private bool initialized;
	}
}
