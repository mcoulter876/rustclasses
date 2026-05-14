using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C0 RID: 5824
	public abstract class LegsAnimatorControlModuleBase : ScriptableObject
	{
		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06008597 RID: 34199 RVA: 0x002F0FA0 File Offset: 0x002EF1A0
		protected Transform Transform
		{
			get
			{
				return this.Owner.BaseTransform;
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06008598 RID: 34200 RVA: 0x002F0FB0 File Offset: 0x002EF1B0
		protected LegsAnimator LA
		{
			get
			{
				return this.Owner;
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06008599 RID: 34201 RVA: 0x002F0FB8 File Offset: 0x002EF1B8
		protected LegsAnimator LegsAnim
		{
			get
			{
				return this.Owner;
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x0600859A RID: 34202 RVA: 0x002F0FC0 File Offset: 0x002EF1C0
		// (set) Token: 0x0600859B RID: 34203 RVA: 0x002F0FC8 File Offset: 0x002EF1C8
		private protected LegsAnimator Owner { protected get; private set; }

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x0600859C RID: 34204 RVA: 0x002F0FD4 File Offset: 0x002EF1D4
		// (set) Token: 0x0600859D RID: 34205 RVA: 0x002F0FDC File Offset: 0x002EF1DC
		private protected bool Initialized { protected get; private set; }

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x0600859E RID: 34206 RVA: 0x002F0FE8 File Offset: 0x002EF1E8
		public virtual bool AskForSpineBone
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x0600859F RID: 34207 RVA: 0x002F0FEC File Offset: 0x002EF1EC
		public virtual bool AskForChestBone
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060085A0 RID: 34208 RVA: 0x002F0FF0 File Offset: 0x002EF1F0
		// (set) Token: 0x060085A1 RID: 34209 RVA: 0x002F0FF8 File Offset: 0x002EF1F8
		public float ModuleBlend { get; set; }

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060085A2 RID: 34210 RVA: 0x002F1004 File Offset: 0x002EF204
		public float EffectBlend
		{
			get
			{
				return this.ModuleBlend * this.LA._MainBlend;
			}
		}

		// Token: 0x060085A3 RID: 34211 RVA: 0x002F1018 File Offset: 0x002EF218
		public void Base_Init(LegsAnimator legs, LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.ModuleBlend = 1f;
			this.Owner = legs;
			this.OnInit(helper);
			this.Initialized = true;
		}

		// Token: 0x060085A4 RID: 34212 RVA: 0x002F103C File Offset: 0x002EF23C
		public virtual void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085A5 RID: 34213 RVA: 0x002F1040 File Offset: 0x002EF240
		public virtual void OnReInitialize(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085A6 RID: 34214 RVA: 0x002F1044 File Offset: 0x002EF244
		public virtual void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085A7 RID: 34215 RVA: 0x002F1048 File Offset: 0x002EF248
		public virtual void OnAfterAnimatorCaptureUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085A8 RID: 34216 RVA: 0x002F104C File Offset: 0x002EF24C
		public virtual void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085A9 RID: 34217 RVA: 0x002F1050 File Offset: 0x002EF250
		public virtual void OnLateUpdatePreApply(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085AA RID: 34218 RVA: 0x002F1054 File Offset: 0x002EF254
		public virtual void OnPostLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085AB RID: 34219 RVA: 0x002F1058 File Offset: 0x002EF258
		public virtual void OnValidateAfterManualChanges(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
		}

		// Token: 0x060085AC RID: 34220 RVA: 0x002F105C File Offset: 0x002EF25C
		public virtual void Leg_LatePreRaycastingUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
		}

		// Token: 0x060085AD RID: 34221 RVA: 0x002F1060 File Offset: 0x002EF260
		public virtual void Leg_LateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
		}
	}
}
