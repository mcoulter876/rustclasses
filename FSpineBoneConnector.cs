using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FSpine
{
	// Token: 0x02001709 RID: 5897
	[AddComponentMenu("FImpossible Creations/Spine Animator Utilities/FSpine Bone Connector")]
	public class FSpineBoneConnector : MonoBehaviour, IDropHandler, IEventSystemHandler, global::IFHierarchyIcon
	{
		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x0600880C RID: 34828 RVA: 0x0030478C File Offset: 0x0030298C
		public string EditorIconPath
		{
			get
			{
				return "Spine Animator/Spine Bone Connector Icon";
			}
		}

		// Token: 0x0600880D RID: 34829 RVA: 0x00304794 File Offset: 0x00302994
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x0600880E RID: 34830 RVA: 0x00304798 File Offset: 0x00302998
		private void Start()
		{
			if (!this.TargetBone)
			{
				Debug.LogError("No target bone in " + base.name + " for Spine Bone Connector Component!");
				UnityEngine.Object.Destroy(this);
			}
			if (this.TargetSpineAnimator)
			{
				this.TargetSpineAnimator.AddConnector(this);
			}
			else
			{
				Debug.LogError("No target SpineAnimator in " + base.name + " for Spine Bone Connector Component!");
				UnityEngine.Object.Destroy(this);
			}
			if (!this.PositionAnimated)
			{
				this.animatorStatePosition = this.TargetBone.InverseTransformVector(base.transform.position - this.TargetBone.position);
			}
			if (!this.RotationAnimated)
			{
				this.animatorStateRotation = base.transform.localRotation;
			}
			this.targetBoneStateRotation = this.TargetBone.localRotation;
		}

		// Token: 0x0600880F RID: 34831 RVA: 0x0030486C File Offset: 0x00302A6C
		internal void RememberAnimatorState()
		{
			if (this.PositionAnimated)
			{
				this.animatorStatePosition = this.TargetBone.InverseTransformVector(base.transform.position - this.TargetBone.position);
			}
			if (this.RotationAnimated)
			{
				this.animatorStateRotation = base.transform.localRotation;
			}
		}

		// Token: 0x06008810 RID: 34832 RVA: 0x003048C8 File Offset: 0x00302AC8
		internal void RefreshAnimatorState()
		{
			if (!base.enabled)
			{
				return;
			}
			base.transform.position = this.TargetBone.position + this.TargetBone.TransformVector(this.animatorStatePosition);
			base.transform.rotation = this.TargetBone.rotation * (this.animatorStateRotation * (this.Mirror ? this.targetBoneStateRotation : Quaternion.Inverse(this.targetBoneStateRotation))) * Quaternion.Euler(this.RotationCorrection);
		}

		// Token: 0x04008214 RID: 33300
		[Space(5f)]
		public FSpineAnimator TargetSpineAnimator;

		// Token: 0x04008215 RID: 33301
		public Transform TargetBone;

		// Token: 0x04008216 RID: 33302
		[global::FPD_Width(130)]
		[Space(3f)]
		public bool PositionAnimated;

		// Token: 0x04008217 RID: 33303
		[global::FPD_Width(130)]
		public bool RotationAnimated = true;

		// Token: 0x04008218 RID: 33304
		[Space(3f)]
		public Vector3 RotationCorrection;

		// Token: 0x04008219 RID: 33305
		public bool Mirror;

		// Token: 0x0400821A RID: 33306
		private Vector3 animatorStatePosition;

		// Token: 0x0400821B RID: 33307
		private Quaternion animatorStateRotation;

		// Token: 0x0400821C RID: 33308
		private Quaternion targetBoneStateRotation;
	}
}
