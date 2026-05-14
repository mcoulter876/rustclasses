using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016CD RID: 5837
	[CreateAssetMenu(fileName = "Module Settings-Impulses On Stop And On Land", menuName = "FImpossible Creations/Legs Animator/Module - Impulses on Stop and Land Setup", order = 4)]
	public class LAM_ImpulsesOnStopAndOnLand : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085F0 RID: 34288 RVA: 0x002F3EEC File Offset: 0x002F20EC
		private void Reset()
		{
			this.OnStartMoveImpulse = new LegsAnimator.PelvisImpulseSettings();
			this.OnStartMoveImpulse.PowerMultiplier = 0f;
			this.OnStartMoveImpulse.LocalTranslation = new Vector3(0f, -0.05f, -0.001f);
		}

		// Token: 0x060085F1 RID: 34289 RVA: 0x002F3F28 File Offset: 0x002F2128
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.lastGrounded = true;
			this.lastMoving = false;
			this._powerMulVar = helper.RequestVariable(this.powerMulStrN, 1f);
			this._durMulVar = helper.RequestVariable(this.durMulStrN, 1f);
			this._spdAffectsLand = helper.RequestVariable(this.spdLandPower, false);
		}

		// Token: 0x060085F2 RID: 34290 RVA: 0x002F3F94 File Offset: 0x002F2194
		public override void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			LegsAnimator la = base.LA;
			if (la.IsInAir && la.InAirTime > 0f)
			{
				this.lastUngroundedTime = la.InAirTime;
			}
			if (la.IsGrounded != this.lastGrounded && this.OnLandImpulse.PowerMultiplier != 0f && la.IsGrounded && this.lastUngroundedTime > 0.1f)
			{
				this.Impact_OnLanding(la);
			}
			if (la.IsMoving && la.MovingTime > 0f)
			{
				this.lastMovingTime = la.MovingTime;
			}
			if (la.IsMoving != this.lastMoving && this.OnStopImpulse.PowerMultiplier != 0f)
			{
				if (!la.IsMoving)
				{
					if (this.lastMovingTime > 0.3f && la.GroundedTime > 0.25f)
					{
						this.Impact_OnEndsMove(la);
					}
				}
				else if (this.OnStartMoveImpulse.PowerMultiplier != 0f && la.GroundedTime > 0.1f)
				{
					this.Impact_OnStartMove(la);
				}
			}
			this.lastGrounded = la.IsGrounded;
			this.lastMoving = la.IsMoving;
		}

		// Token: 0x060085F3 RID: 34291 RVA: 0x002F40B0 File Offset: 0x002F22B0
		protected virtual void Impact_OnStartMove(LegsAnimator l)
		{
			l.User_AddImpulse(this.OnStartMoveImpulse, this._powerMulVar.GetFloat() * this.customMul, this._durMulVar.GetFloat());
		}

		// Token: 0x060085F4 RID: 34292 RVA: 0x002F40DC File Offset: 0x002F22DC
		protected virtual void Impact_OnEndsMove(LegsAnimator l)
		{
			l.User_AddImpulse(this.OnStopImpulse, this._powerMulVar.GetFloat() * this.customMul, this._durMulVar.GetFloat());
		}

		// Token: 0x060085F5 RID: 34293 RVA: 0x002F4108 File Offset: 0x002F2308
		protected virtual void Impact_OnLanding(LegsAnimator l)
		{
			if (this._spdAffectsLand.GetBool())
			{
				l.User_AddImpulse(this.OnLandImpulse, this._powerMulVar.GetFloat() * this.customMul, this._durMulVar.GetFloat());
				return;
			}
			l.User_AddImpulse(this.OnLandImpulse, this._powerMulVar.GetFloat() * ((this.customMul <= 0f) ? 1f : this.customMul), this._durMulVar.GetFloat());
		}

		// Token: 0x04007F35 RID: 32565
		[global::FPD_Header("Triggering hips push impulses", 6f, 4f, 2)]
		public LegsAnimator.PelvisImpulseSettings OnStopImpulse;

		// Token: 0x04007F36 RID: 32566
		public LegsAnimator.PelvisImpulseSettings OnLandImpulse;

		// Token: 0x04007F37 RID: 32567
		[global::FPD_Header("Set Zero Power to Not Use", 6f, 4f, 2)]
		public LegsAnimator.PelvisImpulseSettings OnStartMoveImpulse;

		// Token: 0x04007F38 RID: 32568
		private readonly string powerMulStrN = "Power Multiplier";

		// Token: 0x04007F39 RID: 32569
		private readonly string durMulStrN = "Duration Multiplier";

		// Token: 0x04007F3A RID: 32570
		private readonly string spdLandPower = "Speed Affects Land";

		// Token: 0x04007F3B RID: 32571
		private bool lastGrounded = true;

		// Token: 0x04007F3C RID: 32572
		private bool lastMoving;

		// Token: 0x04007F3D RID: 32573
		private float lastMovingTime;

		// Token: 0x04007F3E RID: 32574
		private float lastUngroundedTime;

		// Token: 0x04007F3F RID: 32575
		private LegsAnimator.Variable _powerMulVar;

		// Token: 0x04007F40 RID: 32576
		private LegsAnimator.Variable _durMulVar;

		// Token: 0x04007F41 RID: 32577
		private LegsAnimator.Variable _spdAffectsLand;

		// Token: 0x04007F42 RID: 32578
		protected float customMul = 1f;
	}
}
