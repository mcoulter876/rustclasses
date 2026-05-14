using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001671 RID: 5745
	[Serializable]
	public abstract class FIK_ProcessorBase
	{
		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06008145 RID: 33093 RVA: 0x002DA490 File Offset: 0x002D8690
		// (set) Token: 0x06008146 RID: 33094 RVA: 0x002DA498 File Offset: 0x002D8698
		public float fullLength { get; protected set; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06008147 RID: 33095 RVA: 0x002DA4A4 File Offset: 0x002D86A4
		// (set) Token: 0x06008148 RID: 33096 RVA: 0x002DA4AC File Offset: 0x002D86AC
		public bool Initialized { get; protected set; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06008149 RID: 33097 RVA: 0x002DA4B8 File Offset: 0x002D86B8
		// (set) Token: 0x0600814A RID: 33098 RVA: 0x002DA4C0 File Offset: 0x002D86C0
		public FIK_IKBoneBase[] Bones { get; protected set; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x0600814B RID: 33099 RVA: 0x002DA4CC File Offset: 0x002D86CC
		public FIK_IKBoneBase StartBone
		{
			get
			{
				return this.Bones[0];
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x0600814C RID: 33100 RVA: 0x002DA4D8 File Offset: 0x002D86D8
		public FIK_IKBoneBase EndBone
		{
			get
			{
				return this.Bones[this.Bones.Length - 1];
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x0600814D RID: 33101 RVA: 0x002DA4EC File Offset: 0x002D86EC
		// (set) Token: 0x0600814E RID: 33102 RVA: 0x002DA4F4 File Offset: 0x002D86F4
		public Quaternion StartBoneRotationOffset { get; set; } = Quaternion.identity;

		// Token: 0x0600814F RID: 33103 RVA: 0x002DA500 File Offset: 0x002D8700
		public virtual void Init(Transform root)
		{
			this.StartBoneRotationOffset = Quaternion.identity;
		}

		// Token: 0x06008150 RID: 33104 RVA: 0x002DA510 File Offset: 0x002D8710
		public virtual void PreCalibrate()
		{
			if (!this.CallPreCalibrate)
			{
				return;
			}
			for (FIK_IKBoneBase fik_IKBoneBase = this.Bones[0]; fik_IKBoneBase != null; fik_IKBoneBase = fik_IKBoneBase.Child)
			{
				fik_IKBoneBase.transform.localRotation = fik_IKBoneBase.InitialLocalRotation;
			}
		}

		// Token: 0x06008151 RID: 33105 RVA: 0x002DA54C File Offset: 0x002D874C
		public virtual void Update()
		{
		}

		// Token: 0x06008152 RID: 33106 RVA: 0x002DA550 File Offset: 0x002D8750
		public static float EaseInOutQuint(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value * value * value + start;
			}
			value -= 2f;
			return end * 0.5f * (value * value * value * value * value + 2f) + start;
		}

		// Token: 0x04007B28 RID: 31528
		[Range(0f, 1f)]
		public float IKWeight = 1f;

		// Token: 0x04007B29 RID: 31529
		public Vector3 IKTargetPosition;

		// Token: 0x04007B2A RID: 31530
		public Quaternion IKTargetRotation;

		// Token: 0x04007B2B RID: 31531
		public Vector3 LastLocalDirection;

		// Token: 0x04007B2C RID: 31532
		public Vector3 LocalDirection;

		// Token: 0x04007B31 RID: 31537
		[NonSerialized]
		public bool CallPreCalibrate = true;
	}
}
