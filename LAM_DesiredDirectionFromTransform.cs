using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C4 RID: 5828
	public class LAM_DesiredDirectionFromTransform : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085BF RID: 34239 RVA: 0x002F182C File Offset: 0x002EFA2C
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._Reaction = helper.RequestVariable("Reaction Speed", 0.8f);
			this._IsMov = helper.RequestVariable("Control 'IsMoving'", false);
			this._Thres = helper.RequestVariable("Not Moving Threshold", 0.2f);
			this.previousPosition = base.LA.BaseTransform.position;
		}

		// Token: 0x060085C0 RID: 34240 RVA: 0x002F189C File Offset: 0x002EFA9C
		public override void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			Vector3 a = base.LA.BaseTransform.position - this.previousPosition;
			this.previousPosition = base.LA.BaseTransform.position;
			Vector3 vector = a / base.LA.DeltaTime;
			vector = base.LA.ToRootLocalSpaceVec(vector);
			vector.y = 0f;
			vector = base.LA.RootToWorldSpaceVec(vector);
			float magnitude = this.calculatedVelo.magnitude;
			vector = Vector3.Slerp(vector, vector.normalized, Mathf.InverseLerp(0f, magnitude, base.LA.ScaleReference));
			this.calculatedVelo = Vector3.SmoothDamp(this.calculatedVelo, vector, ref this._sd_average, 5E-05f + (1f - this._Reaction.GetFloat()) * 0.15f, 100000f, base.LA.DeltaTime);
			if (this._IsMov.GetBool())
			{
				base.LA.User_SetIsMoving(magnitude > base.LA.ScaleReference * this._Thres.GetFloat());
			}
			base.LA.User_SetDesiredMovementDirection(this.calculatedVelo);
		}

		// Token: 0x04007ECE RID: 32462
		private LegsAnimator.Variable _Reaction;

		// Token: 0x04007ECF RID: 32463
		private LegsAnimator.Variable _Thres;

		// Token: 0x04007ED0 RID: 32464
		private LegsAnimator.Variable _IsMov;

		// Token: 0x04007ED1 RID: 32465
		private Vector3 calculatedVelo = Vector3.zero;

		// Token: 0x04007ED2 RID: 32466
		private Vector3 _sd_average = Vector3.zero;

		// Token: 0x04007ED3 RID: 32467
		private Vector3 previousPosition = Vector3.zero;
	}
}
