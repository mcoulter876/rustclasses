using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C2 RID: 5826
	public class LAM_AutoGroundAlignBodyMatrix : LegsAnimatorControlModuleBase
	{
		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060085B5 RID: 34229 RVA: 0x002F1230 File Offset: 0x002EF430
		public override bool AskForSpineBone
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060085B6 RID: 34230 RVA: 0x002F1234 File Offset: 0x002EF434
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this.animatedAverageNormal = base.LA.Up;
			this.lastOrientation = base.LA.BaseTransform.rotation;
			this._blendV = helper.RequestVariable("Matrix Blend", 1f);
			this._rotateV = helper.RequestVariable("Rotate Hips", 1f);
			this._alignSpdV = helper.RequestVariable("Aligning Speed", 0.7f);
			this._alignDownV = helper.RequestVariable("Spine Restore", 0.5f);
			this._AxisBlendV = helper.RequestVariable("Rotation Axis Blend", Vector3.one);
		}

		// Token: 0x060085B7 RID: 34231 RVA: 0x002F12F0 File Offset: 0x002EF4F0
		public override void Leg_LatePreRaycastingUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper, LegsAnimator.Leg leg)
		{
			this._blend = base.EffectBlend;
			if (!leg.RaycastHitted)
			{
				return;
			}
			this.averageNormal += leg.LastGroundHit.normal;
		}

		// Token: 0x060085B8 RID: 34232 RVA: 0x002F1334 File Offset: 0x002EF534
		public override void OnUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			Quaternion lhs = this.lastOrientation;
			float num = this._blend * this._blendV.GetFloat();
			if (num < 1f)
			{
				lhs = Quaternion.SlerpUnclamped(Quaternion.identity, this.lastOrientation, num);
			}
			Matrix4x4 mx = Matrix4x4.TRS(base.LA.BaseTransform.position, lhs * base.LA.BaseTransform.rotation, base.LA.BaseTransform.lossyScale);
			base.LA.User_OverwriteCastMatrix(mx);
		}

		// Token: 0x060085B9 RID: 34233 RVA: 0x002F13C0 File Offset: 0x002EF5C0
		public override void OnAfterAnimatorCaptureUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			float num = this._blend * this._rotateV.GetFloat();
			if (num < 0.001f)
			{
				return;
			}
			Vector3 eulerAngles = this.lastOrientation.eulerAngles;
			eulerAngles.x = LAM_DirectionalMovement.FormatAngleToPM180(eulerAngles.x);
			eulerAngles.y = LAM_DirectionalMovement.FormatAngleToPM180(eulerAngles.y);
			eulerAngles.z = LAM_DirectionalMovement.FormatAngleToPM180(eulerAngles.z);
			Quaternion quaternion = Quaternion.identity;
			quaternion *= Quaternion.AngleAxis(eulerAngles.x * num, Vector3.right);
			quaternion *= Quaternion.AngleAxis(eulerAngles.y * num, Vector3.up);
			quaternion *= Quaternion.AngleAxis(eulerAngles.z * num, Vector3.forward);
			base.LA._LastHipsRotationOffsetOutsideInfo *= quaternion;
			if (base.LA.SpineBone)
			{
				Quaternion rotation = base.LA.SpineBone.rotation;
				base.LA.HipsSetup.bone.rotation = quaternion * base.LA.HipsSetup.bone.rotation;
				base.LA.SpineBone.rotation = Quaternion.Slerp(base.LA.SpineBone.rotation, rotation, this._alignDownV.GetFloat());
				return;
			}
			base.LA.HipsSetup.bone.rotation = quaternion * base.LA.HipsSetup.bone.rotation;
		}

		// Token: 0x060085BA RID: 34234 RVA: 0x002F1548 File Offset: 0x002EF748
		public override void OnLateUpdatePreApply(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (this.averageNormal == Vector3.zero)
			{
				this.averageNormal = base.LA.Up;
			}
			else
			{
				this.averageNormal.Normalize();
			}
			if (this._alignSpdV.GetFloat() < 0.999f)
			{
				float num = Mathf.LerpUnclamped(5f, 20f, this._alignSpdV.GetFloat());
				this.animatedAverageNormal = Vector3.Slerp(this.animatedAverageNormal, this.averageNormal, base.LA.DeltaTime * num);
			}
			else
			{
				this.animatedAverageNormal = this.averageNormal;
			}
			this.lastOrientation = Quaternion.FromToRotation(Vector3.up, this.animatedAverageNormal);
			Vector3 vector = this._AxisBlendV.GetVector3();
			if (vector != Vector3.one)
			{
				Vector3 eulerAngles = this.lastOrientation.eulerAngles;
				vector = helper.Parent.BaseTransform.TransformDirection(vector);
				this.lastOrientation = Quaternion.Euler(eulerAngles.x * vector.x, eulerAngles.y * vector.y, eulerAngles.z * vector.z);
			}
			this.averageNormal = Vector3.zero;
		}

		// Token: 0x04007EC2 RID: 32450
		private Vector3 averageNormal;

		// Token: 0x04007EC3 RID: 32451
		private Vector3 animatedAverageNormal;

		// Token: 0x04007EC4 RID: 32452
		private Quaternion lastOrientation;

		// Token: 0x04007EC5 RID: 32453
		private LegsAnimator.Variable _blendV;

		// Token: 0x04007EC6 RID: 32454
		private LegsAnimator.Variable _rotateV;

		// Token: 0x04007EC7 RID: 32455
		private LegsAnimator.Variable _alignSpdV;

		// Token: 0x04007EC8 RID: 32456
		private LegsAnimator.Variable _alignDownV;

		// Token: 0x04007EC9 RID: 32457
		private LegsAnimator.Variable _AxisBlendV;

		// Token: 0x04007ECA RID: 32458
		private float _blend = 1f;
	}
}
