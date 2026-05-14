using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016D6 RID: 5846
	public class LAM_StepFurther : LegsAnimatorControlModuleBase
	{
		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06008614 RID: 34324 RVA: 0x002F515C File Offset: 0x002F335C
		// (set) Token: 0x06008615 RID: 34325 RVA: 0x002F5164 File Offset: 0x002F3364
		public bool UsingCustomVelo { get; set; }

		// Token: 0x06008616 RID: 34326 RVA: 0x002F5170 File Offset: 0x002F3370
		public void ProvideVelocity(Vector3 velocity)
		{
			this.UsingCustomVelo = true;
			this.customVelo = this.velo;
		}

		// Token: 0x06008617 RID: 34327 RVA: 0x002F5188 File Offset: 0x002F3388
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			base.OnInit(helper);
			this.UsingCustomVelo = false;
			this._powerV = helper.RequestVariable("Predict Forward Offset", 0.1f);
			this._hipsV = helper.RequestVariable("Predict Forward Hips Offset", 0f);
			this._mulV = helper.RequestVariable("Extra Multiplier", 1f);
			this.lastPos = base.LA.transform.position;
		}

		// Token: 0x06008618 RID: 34328 RVA: 0x002F520C File Offset: 0x002F340C
		public override void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			Vector3 vector;
			if (!this.UsingCustomVelo)
			{
				if (base.LA.Rigidbody && !base.LA.Rigidbody.isKinematic)
				{
					vector = base.LA.ToRootLocalSpaceVec(base.LA.Rigidbody.velocity);
				}
				else if (base.LA.usingCustomDesiredMovementDirection)
				{
					vector = base.LA.ToRootLocalSpaceVec(base.LA.DesiredMovementDirection * base.LA.IsMovingBlend);
				}
				else if (base.LA.DeltaTime > 0f)
				{
					vector = base.LA.ToRootLocalSpaceVec((base.LegsAnim.BaseTransform.position - this.lastPos) / base.LA.DeltaTime);
				}
				else
				{
					vector = Vector3.zero;
				}
			}
			else
			{
				vector = base.LA.ToRootLocalSpaceVec(this.customVelo);
			}
			this.lastPos = base.LegsAnim.BaseTransform.position;
			vector.y = 0f;
			vector = base.LA.RootToWorldSpaceVec(vector);
			this.velo = Vector3.SmoothDamp(this.velo, vector, ref this._sd_velo, 0.1f, 1000000f, base.LA.DeltaTime);
			this.finalVelo = this.velo * (this._powerV.GetFloat() * this._mulV.GetFloat() * base.EffectBlend);
		}

		// Token: 0x06008619 RID: 34329 RVA: 0x002F5390 File Offset: 0x002F3590
		public override void Leg_LatePreRaycastingUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
			if (this._powerV.GetFloat() > 0f)
			{
				leg.OverrideFinalAndSourceIKPos(leg.GetFinalIKPos() + this.finalVelo);
				leg.OverrideControlPositionsWithCurrentIKState();
			}
			if (leg.PlaymodeIndex == 0 && this._hipsV.GetFloat() > 0f)
			{
				base.LA._Hips_Modules_ExtraWOffset += this.velo * (this._hipsV.GetFloat() * base.EffectBlend);
			}
		}

		// Token: 0x04007F6A RID: 32618
		private LegsAnimator.Variable _hipsV;

		// Token: 0x04007F6B RID: 32619
		private LegsAnimator.Variable _powerV;

		// Token: 0x04007F6C RID: 32620
		private LegsAnimator.Variable _mulV;

		// Token: 0x04007F6E RID: 32622
		private Vector3 customVelo = Vector3.zero;

		// Token: 0x04007F6F RID: 32623
		private Vector3 velo = Vector3.zero;

		// Token: 0x04007F70 RID: 32624
		private Vector3 finalVelo = Vector3.zero;

		// Token: 0x04007F71 RID: 32625
		private Vector3 _sd_velo = Vector3.zero;

		// Token: 0x04007F72 RID: 32626
		private Vector3 lastPos;
	}
}
