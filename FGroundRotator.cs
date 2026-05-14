using System;
using FIMSpace.Basics;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E4 RID: 5860
	public class FGroundRotator : FGroundFitter_Base
	{
		// Token: 0x0600866A RID: 34410 RVA: 0x002F76F0 File Offset: 0x002F58F0
		protected override void Reset()
		{
			base.Reset();
			this.RelativeLookUp = false;
			this.RelativeLookUpBias = 0f;
			this.GlueToGround = false;
		}

		// Token: 0x0600866B RID: 34411 RVA: 0x002F7714 File Offset: 0x002F5914
		protected override void Start()
		{
			base.Start();
			this.initLocalRotation = this.TransformToRotate.localRotation;
			this.mappingForward = base.transform.InverseTransformDirection(this.RootTransform.forward);
			this.mappingUp = base.transform.InverseTransformDirection(this.RootTransform.up);
			this.mappingRight = base.transform.InverseTransformDirection(this.RootTransform.right);
		}

		// Token: 0x0600866C RID: 34412 RVA: 0x002F778C File Offset: 0x002F598C
		private void Update()
		{
			if (this.UpdateClock == FIMSpace.Basics.EFUpdateClock.FixedUpdate)
			{
				return;
			}
			this.TransformToRotate.localRotation = this.initLocalRotation;
		}

		// Token: 0x0600866D RID: 34413 RVA: 0x002F77AC File Offset: 0x002F59AC
		private void FixedUpdate()
		{
			if (this.UpdateClock != FIMSpace.Basics.EFUpdateClock.FixedUpdate)
			{
				return;
			}
			this.TransformToRotate.localRotation = this.initLocalRotation;
		}

		// Token: 0x0600866E RID: 34414 RVA: 0x002F77CC File Offset: 0x002F59CC
		private void LateUpdate()
		{
			this.deltaTime = Time.deltaTime;
			this.FitToGround();
		}

		// Token: 0x0600866F RID: 34415 RVA: 0x002F77E0 File Offset: 0x002F59E0
		internal override void RotationCalculations()
		{
			this.targetRotationToApply = this.helperRotation;
			this.targetRotationToApply *= this.RootTransform.rotation;
			Vector3 eulerAngles = this.targetRotationToApply.eulerAngles;
			this.targetRotationToApply = Quaternion.Euler(Mathf.Clamp(FLogicMethods.WrapAngle(eulerAngles.x), -this.MaxForwardRotation, this.MaxForwardRotation) * (1f - this.MildForwardValue), eulerAngles.y, Mathf.Clamp(FLogicMethods.WrapAngle(eulerAngles.z), -this.MaxHorizontalRotation, this.MaxHorizontalRotation) * (1f - this.MildHorizontalValue));
			eulerAngles = this.targetRotationToApply.eulerAngles;
			eulerAngles = this.RootTransform.rotation.QToLocal(Quaternion.Euler(eulerAngles)).eulerAngles;
			Quaternion quaternion = this.TransformToRotate.rotation;
			if (eulerAngles.x != 0f)
			{
				quaternion *= Quaternion.AngleAxis(eulerAngles.x, this.mappingRight);
			}
			if (eulerAngles.y != 0f)
			{
				quaternion *= Quaternion.AngleAxis(eulerAngles.y, this.mappingUp);
			}
			if (eulerAngles.z != 0f)
			{
				quaternion *= Quaternion.AngleAxis(eulerAngles.z, this.mappingForward);
			}
			this.TransformToRotate.rotation = quaternion;
		}

		// Token: 0x04007FCB RID: 32715
		[Tooltip("Root transform should be first object in the hierarchy of your movement game object")]
		public Transform RootTransform;

		// Token: 0x04007FCC RID: 32716
		public FIMSpace.Basics.EFUpdateClock UpdateClock;

		// Token: 0x04007FCD RID: 32717
		private Quaternion initLocalRotation;

		// Token: 0x04007FCE RID: 32718
		private Vector3 mappingRight;

		// Token: 0x04007FCF RID: 32719
		private Vector3 mappingUp;

		// Token: 0x04007FD0 RID: 32720
		private Vector3 mappingForward;
	}
}
