using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001672 RID: 5746
	[Serializable]
	public abstract class FIK_IKBoneBase
	{
		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06008154 RID: 33108 RVA: 0x002DA5D4 File Offset: 0x002D87D4
		// (set) Token: 0x06008155 RID: 33109 RVA: 0x002DA5DC File Offset: 0x002D87DC
		public FIK_IKBoneBase Child { get; private set; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06008156 RID: 33110 RVA: 0x002DA5E8 File Offset: 0x002D87E8
		// (set) Token: 0x06008157 RID: 33111 RVA: 0x002DA5F0 File Offset: 0x002D87F0
		public Transform transform { get; protected set; }

		// Token: 0x06008158 RID: 33112 RVA: 0x002DA5FC File Offset: 0x002D87FC
		public FIK_IKBoneBase(Transform t)
		{
			this.transform = t;
			if (this.transform)
			{
				this.InitialLocalPosition = this.transform.localPosition;
				this.InitialLocalRotation = this.transform.localRotation;
				this.LastKeyLocalRotation = t.localRotation;
			}
		}

		// Token: 0x06008159 RID: 33113 RVA: 0x002DA674 File Offset: 0x002D8874
		public virtual void SetChild(FIK_IKBoneBase child)
		{
			if (child == null)
			{
				return;
			}
			this.Child = child;
			this.sqrMagn = (child.transform.position - this.transform.position).sqrMagnitude;
			this.BoneLength = (child.transform.position - this.transform.position).sqrMagnitude;
		}

		// Token: 0x04007B34 RID: 31540
		public float sqrMagn = 0.1f;

		// Token: 0x04007B35 RID: 31541
		public float BoneLength = 0.1f;

		// Token: 0x04007B36 RID: 31542
		public float MotionWeight = 1f;

		// Token: 0x04007B37 RID: 31543
		public Vector3 InitialLocalPosition;

		// Token: 0x04007B38 RID: 31544
		public Quaternion InitialLocalRotation;

		// Token: 0x04007B39 RID: 31545
		public Quaternion LastKeyLocalRotation;
	}
}
