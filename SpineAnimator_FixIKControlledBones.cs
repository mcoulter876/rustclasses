using System;
using UnityEngine;

namespace FIMSpace.FSpine
{
	// Token: 0x0200170D RID: 5901
	[DefaultExecutionOrder(-12)]
	[AddComponentMenu("FImpossible Creations/Spine Animator Utilities/Spine Animator IK Controlled Bone Fixer")]
	public class SpineAnimator_FixIKControlledBones : MonoBehaviour
	{
		// Token: 0x06008818 RID: 34840 RVA: 0x00304AE8 File Offset: 0x00302CE8
		private void Start()
		{
			this.initLocalPos = base.transform.localPosition;
			this.initLocalRot = base.transform.localRotation;
		}

		// Token: 0x06008819 RID: 34841 RVA: 0x00304B0C File Offset: 0x00302D0C
		public void Calibration()
		{
			if (!this.Calibrate)
			{
				return;
			}
			base.transform.localPosition = this.initLocalPos;
			base.transform.localRotation = this.initLocalRot;
		}

		// Token: 0x0600881A RID: 34842 RVA: 0x00304B3C File Offset: 0x00302D3C
		public void UpdateOnAnimator()
		{
			if (!base.enabled)
			{
				return;
			}
			this.localRotation = this.SkeletonParentBone.rotation.QToLocal(base.transform.rotation);
			this.localPosition = this.SkeletonParentBone.InverseTransformPoint(base.transform.position);
		}

		// Token: 0x0600881B RID: 34843 RVA: 0x00304B90 File Offset: 0x00302D90
		public void UpdateAfterProcedural()
		{
			if (!base.enabled)
			{
				return;
			}
			base.transform.rotation = this.SkeletonParentBone.rotation.QToWorld(this.localRotation);
			base.transform.position = this.SkeletonParentBone.TransformPoint(this.localPosition);
		}

		// Token: 0x04008220 RID: 33312
		public Transform SkeletonParentBone;

		// Token: 0x04008221 RID: 33313
		[Tooltip("If bones are twisting with this option off you should turn it on (calibrating bone if it's animation don't use keyframes)")]
		public bool Calibrate = true;

		// Token: 0x04008222 RID: 33314
		private Quaternion initLocalRot;

		// Token: 0x04008223 RID: 33315
		private Vector3 initLocalPos;

		// Token: 0x04008224 RID: 33316
		private Quaternion localRotation;

		// Token: 0x04008225 RID: 33317
		private Vector3 localPosition;
	}
}
