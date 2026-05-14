using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016CF RID: 5839
	public class LAM_InsectLegsHelper : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085FA RID: 34298 RVA: 0x002F42D4 File Offset: 0x002F24D4
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper hlp)
		{
			this._onOneSideV = hlp.RequestVariable(this.minSideS, 2);
			this._onStepCulldownV = hlp.RequestVariable(this.stepculldS, 0.025f);
			this._legSideCulldownV = hlp.RequestVariable(this.sideculldV, 0.015f);
			this._afterFullCulldownV = hlp.RequestVariable(this.waitV, 0f);
			this._modeV = hlp.RequestVariable(this.modeV, 0);
			this.legHelpers = new List<LAM_InsectLegsHelper.LegHelper>();
			for (int i = 0; i < base.LA.Legs.Count; i++)
			{
				LAM_InsectLegsHelper.LegHelper item = new LAM_InsectLegsHelper.LegHelper(base.LA.Legs[i]);
				this.legHelpers.Add(item);
			}
			if (this._onOneSideV.GetInt() >= base.LA.Legs.Count)
			{
				this._onOneSideV.SetValue(base.LA.Legs.Count / 2);
			}
		}

		// Token: 0x060085FB RID: 34299 RVA: 0x002F43F0 File Offset: 0x002F25F0
		private bool AllowDetach(LAM_InsectLegsHelper.LegHelper leg)
		{
			if (this.mainCulldown > 0f)
			{
				return false;
			}
			if (leg.legRef.Side == LegsAnimator.ELegSide.Left)
			{
				if (this.sideLCulldown > 0f)
				{
					return false;
				}
			}
			else if (leg.legRef.Side == LegsAnimator.ELegSide.Right && this.sideRCulldown > 0f)
			{
				return false;
			}
			if (this._onOneSideV.GetFloat() > 0f)
			{
				int num = 0;
				for (int i = 0; i < this.legHelpers.Count; i++)
				{
					LegsAnimator.Leg legRef = this.legHelpers[i].legRef;
					if (legRef.Side == leg.legRef.Side && (!legRef.G_DuringAttaching || legRef.G_Attached))
					{
						num++;
					}
				}
				if ((float)num < this._onOneSideV.GetFloat())
				{
					return false;
				}
			}
			return Time.time - leg.FullyAttachedAt >= this._afterFullCulldownV.GetFloat();
		}

		// Token: 0x060085FC RID: 34300 RVA: 0x002F44D8 File Offset: 0x002F26D8
		public override void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (this.legHelpers == null)
			{
				return;
			}
			this.mainCulldown -= base.LA.DeltaTime;
			this.sideLCulldown -= base.LA.DeltaTime;
			this.sideRCulldown -= base.LA.DeltaTime;
		}

		// Token: 0x060085FD RID: 34301 RVA: 0x002F4538 File Offset: 0x002F2738
		public override void Leg_LateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper hlp, LegsAnimator.Leg leg)
		{
			if (this._modeV.GetInt() == 2)
			{
				this.CheckConditionsV2(hlp, leg);
				return;
			}
			LAM_InsectLegsHelper.LegHelper legHelper = this.legHelpers[leg.PlaymodeIndex];
			if (leg.G_DuringAttaching && !legHelper.WasAttaching)
			{
				this.mainCulldown = this._onStepCulldownV.GetFloat();
				if (leg.Side == LegsAnimator.ELegSide.Left)
				{
					this.sideRCulldown = this._legSideCulldownV.GetFloat();
				}
				else if (leg.Side == LegsAnimator.ELegSide.Right)
				{
					this.sideLCulldown = this._legSideCulldownV.GetFloat();
				}
			}
			if (leg.G_Attached)
			{
				if (legHelper.FullyAttachedAt == -1f)
				{
					legHelper.FullyAttachedAt = Time.time;
				}
			}
			else
			{
				legHelper.FullyAttachedAt = -1f;
			}
			legHelper.legRef.G_CustomForceNOTDetach = !this.AllowDetach(legHelper);
			legHelper.WasAttaching = leg.G_DuringAttaching;
		}

		// Token: 0x060085FE RID: 34302 RVA: 0x002F4614 File Offset: 0x002F2814
		private void CheckConditionsV2(LegsAnimator.LegsAnimatorCustomModuleHelper hlp, LegsAnimator.Leg leg)
		{
			LAM_InsectLegsHelper.LegHelper legHelper = this.legHelpers[leg.PlaymodeIndex];
			if (leg.G_Attached)
			{
				if (legHelper.FullyAttachedAt == -1f)
				{
					legHelper.FullyAttachedAt = Time.time;
					legHelper.DetachTrigger = false;
				}
			}
			else
			{
				legHelper.FullyAttachedAt = -1f;
			}
			bool g_CustomForceNOTDetach = leg.G_CustomForceNOTDetach;
			leg.G_CustomForceNOTDetach = false;
			bool flag = false;
			bool flag2 = false;
			if (leg.G_Attached && leg.Glue_CheckDetachement() && leg.Glue_CheckIdleDetachementConfirm())
			{
				flag2 = true;
			}
			if (flag2 && !legHelper.WasAttaching && !legHelper.DetachTrigger && this.AllowDetach(legHelper))
			{
				flag = true;
				g_CustomForceNOTDetach = false;
				legHelper.DetachTrigger = true;
				leg.G_CustomForceDetach = true;
				this.mainCulldown = this._onStepCulldownV.GetFloat();
				if (leg.Side == LegsAnimator.ELegSide.Left)
				{
					this.sideRCulldown = this._legSideCulldownV.GetFloat();
				}
				else if (leg.Side == LegsAnimator.ELegSide.Right)
				{
					this.sideLCulldown = this._legSideCulldownV.GetFloat();
				}
			}
			leg.G_CustomForceNOTDetach = g_CustomForceNOTDetach;
			if (!flag)
			{
				legHelper.legRef.G_CustomForceNOTDetach = !this.AllowDetach(legHelper);
			}
			legHelper.WasAttaching = leg.G_DuringAttaching;
		}

		// Token: 0x04007F47 RID: 32583
		private LegsAnimator.Variable _onOneSideV;

		// Token: 0x04007F48 RID: 32584
		private LegsAnimator.Variable _onStepCulldownV;

		// Token: 0x04007F49 RID: 32585
		private LegsAnimator.Variable _legSideCulldownV;

		// Token: 0x04007F4A RID: 32586
		private LegsAnimator.Variable _afterFullCulldownV;

		// Token: 0x04007F4B RID: 32587
		private LegsAnimator.Variable _modeV;

		// Token: 0x04007F4C RID: 32588
		private readonly string minSideS = "Minimum Standing Legs On One Side";

		// Token: 0x04007F4D RID: 32589
		private readonly string stepculldS = "On Step Culldown";

		// Token: 0x04007F4E RID: 32590
		private readonly string sideculldV = "Leg Side Culldown";

		// Token: 0x04007F4F RID: 32591
		private readonly string waitV = "On Full Attach Culldown";

		// Token: 0x04007F50 RID: 32592
		private readonly string modeV = "Mode";

		// Token: 0x04007F51 RID: 32593
		private float mainCulldown;

		// Token: 0x04007F52 RID: 32594
		private float sideLCulldown;

		// Token: 0x04007F53 RID: 32595
		private float sideRCulldown;

		// Token: 0x04007F54 RID: 32596
		private List<LAM_InsectLegsHelper.LegHelper> legHelpers;

		// Token: 0x020016D0 RID: 5840
		private class LegHelper
		{
			// Token: 0x17000C31 RID: 3121
			// (get) Token: 0x06008600 RID: 34304 RVA: 0x002F4774 File Offset: 0x002F2974
			// (set) Token: 0x06008601 RID: 34305 RVA: 0x002F477C File Offset: 0x002F297C
			public LegsAnimator.Leg legRef { get; private set; }

			// Token: 0x06008602 RID: 34306 RVA: 0x002F4788 File Offset: 0x002F2988
			public LegHelper(LegsAnimator.Leg leg)
			{
				this.legRef = leg;
				this.WasAttaching = false;
				this.DetachTrigger = false;
				this.FullyAttachedAt = -1f;
			}

			// Token: 0x04007F55 RID: 32597
			public bool WasAttaching;

			// Token: 0x04007F56 RID: 32598
			public bool DetachTrigger;

			// Token: 0x04007F58 RID: 32600
			public float FullyAttachedAt = -1f;
		}
	}
}
