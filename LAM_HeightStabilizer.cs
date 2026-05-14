using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016CC RID: 5836
	public class LAM_HeightStabilizer : LegsAnimatorControlModuleBase
	{
		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x060085EB RID: 34283 RVA: 0x002F3CD4 File Offset: 0x002F1ED4
		public override bool AskForSpineBone
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060085EC RID: 34284 RVA: 0x002F3CD8 File Offset: 0x002F1ED8
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			base.OnInit(helper);
			this._powerV = helper.RequestVariable("Blend", 1f);
			this._reactV = helper.RequestVariable("Reaction Speed", 0.7f);
			this._thresV = helper.RequestVariable("Blend Y", 0.5f);
			this._extrV = helper.RequestVariable("Extra Push Down Blend", 0.1f);
		}

		// Token: 0x060085ED RID: 34285 RVA: 0x002F3D58 File Offset: 0x002F1F58
		public override void OnReInitialize(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.adjustement = Vector3.zero;
			this.sd_adjustement = Vector3.zero;
		}

		// Token: 0x060085EE RID: 34286 RVA: 0x002F3D70 File Offset: 0x002F1F70
		public override void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			Vector3 lastAppliedHipsFinalPosition = base.LA._LastAppliedHipsFinalPosition;
			Vector3 b = base.LA.ToRootLocalSpace(lastAppliedHipsFinalPosition);
			Vector3 lastKeyframeLocalPosition = base.LA.HipsSetup.LastKeyframeLocalPosition;
			b.y = 0f;
			lastKeyframeLocalPosition.y = 0f;
			Vector3 vector = lastKeyframeLocalPosition - b;
			float magnitude = vector.magnitude;
			vector.y -= magnitude * this._thresV.GetFloat();
			vector *= this._powerV.GetFloat();
			vector.y -= Mathf.InverseLerp(base.LA.ScaleReferenceNoScale * 0.001f, base.LA.ScaleReferenceNoScale * (0.15f + this._extrV.GetFloat() * 0.1f), magnitude) * this._extrV.GetFloat() * 0.25f;
			vector *= base.EffectBlend;
			this.adjustement = Vector3.SmoothDamp(this.adjustement, vector, ref this.sd_adjustement, Mathf.Lerp(0.4f, 0.005f, this._reactV.GetFloat()), 1000000f, base.LA.DeltaTime);
			base.LA._Hips_Modules_ExtraWOffset += base.LA.RootToWorldSpaceVec(this.adjustement);
		}

		// Token: 0x04007F2F RID: 32559
		private LegsAnimator.Variable _powerV;

		// Token: 0x04007F30 RID: 32560
		private LegsAnimator.Variable _reactV;

		// Token: 0x04007F31 RID: 32561
		private LegsAnimator.Variable _thresV;

		// Token: 0x04007F32 RID: 32562
		private LegsAnimator.Variable _extrV;

		// Token: 0x04007F33 RID: 32563
		private Vector3 adjustement = Vector3.zero;

		// Token: 0x04007F34 RID: 32564
		private Vector3 sd_adjustement = Vector3.zero;
	}
}
