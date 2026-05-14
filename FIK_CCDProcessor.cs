using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001673 RID: 5747
	[Serializable]
	public class FIK_CCDProcessor : FIK_ProcessorBase
	{
		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x0600815A RID: 33114 RVA: 0x002DA6E0 File Offset: 0x002D88E0
		public FIK_CCDProcessor.CCDIKBone StartIKBone
		{
			get
			{
				return this.IKBones[0];
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x0600815B RID: 33115 RVA: 0x002DA6EC File Offset: 0x002D88EC
		public FIK_CCDProcessor.CCDIKBone EndIKBone
		{
			get
			{
				return this.IKBones[this.IKBones.Length - 1];
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x0600815C RID: 33116 RVA: 0x002DA700 File Offset: 0x002D8900
		// (set) Token: 0x0600815D RID: 33117 RVA: 0x002DA708 File Offset: 0x002D8908
		public float ActiveLength { get; private set; }

		// Token: 0x0600815E RID: 33118 RVA: 0x002DA714 File Offset: 0x002D8914
		public FIK_CCDProcessor(Transform[] bonesChain)
		{
			this.IKBones = new FIK_CCDProcessor.CCDIKBone[bonesChain.Length];
			FIK_IKBoneBase[] bones = new FIK_CCDProcessor.CCDIKBone[this.IKBones.Length];
			base.Bones = bones;
			for (int i = 0; i < bonesChain.Length; i++)
			{
				this.IKBones[i] = new FIK_CCDProcessor.CCDIKBone(bonesChain[i]);
				base.Bones[i] = this.IKBones[i];
			}
			this.IKTargetPosition = base.EndBone.transform.position;
			this.IKTargetRotation = base.EndBone.transform.rotation;
		}

		// Token: 0x0600815F RID: 33119 RVA: 0x002DA7DC File Offset: 0x002D89DC
		public override void Init(Transform root)
		{
			if (base.Initialized)
			{
				return;
			}
			base.fullLength = 0f;
			for (int i = 0; i < base.Bones.Length; i++)
			{
				FIK_CCDProcessor.CCDIKBone ccdikbone = this.IKBones[i];
				FIK_CCDProcessor.CCDIKBone child = null;
				FIK_CCDProcessor.CCDIKBone parent = null;
				if (i > 0)
				{
					parent = this.IKBones[i - 1];
				}
				if (i < base.Bones.Length - 1)
				{
					child = this.IKBones[i + 1];
				}
				if (i < base.Bones.Length - 1)
				{
					this.IKBones[i].Init(child, parent);
					base.fullLength += ccdikbone.BoneLength;
					ccdikbone.ForwardOrientation = Quaternion.Inverse(ccdikbone.transform.rotation) * (this.IKBones[i + 1].transform.position - ccdikbone.transform.position);
				}
				else
				{
					this.IKBones[i].Init(child, parent);
					ccdikbone.ForwardOrientation = Quaternion.Inverse(ccdikbone.transform.rotation) * (this.IKBones[this.IKBones.Length - 1].transform.position - this.IKBones[0].transform.position);
				}
			}
			base.Initialized = true;
		}

		// Token: 0x06008160 RID: 33120 RVA: 0x002DA920 File Offset: 0x002D8B20
		public override void Update()
		{
			if (!base.Initialized)
			{
				return;
			}
			if (this.IKWeight <= 0f)
			{
				return;
			}
			FIK_CCDProcessor.CCDIKBone ccdikbone = this.IKBones[0];
			if (this.ContinousSolving)
			{
				while (ccdikbone != null)
				{
					ccdikbone.LastKeyLocalRotation = ccdikbone.transform.localRotation;
					ccdikbone.transform.localPosition = ccdikbone.LastIKLocPosition;
					ccdikbone.transform.localRotation = ccdikbone.LastIKLocRotation;
					ccdikbone = ccdikbone.IKChild;
				}
			}
			else if (this.SyncWithAnimator > 0f)
			{
				while (ccdikbone != null)
				{
					ccdikbone.LastKeyLocalRotation = ccdikbone.transform.localRotation;
					ccdikbone = ccdikbone.IKChild;
				}
			}
			if (this.ReactionQuality < 0)
			{
				this.ReactionQuality = 1;
			}
			Vector3 b = Vector3.zero;
			if (this.ReactionQuality > 1)
			{
				b = this.GetGoalPivotOffset();
			}
			int num = 0;
			while (num < this.ReactionQuality && (num < 1 || b.sqrMagnitude != 0f || this.Smoothing <= 0f || this.GetVelocityDifference() >= this.Smoothing * this.Smoothing))
			{
				this.LastLocalDirection = this.RefreshLocalDirection();
				Vector3 a = this.IKTargetPosition + b;
				ccdikbone = this.IKBones[this.IKBones.Length - 2];
				if (!this.Use2D)
				{
					if (!this.Invert)
					{
						while (ccdikbone != null)
						{
							float num2 = ccdikbone.MotionWeight * this.IKWeight;
							if (num2 > 0f)
							{
								Quaternion quaternion = Quaternion.FromToRotation(base.Bones[base.Bones.Length - 1].transform.position - ccdikbone.transform.position, a - ccdikbone.transform.position) * ccdikbone.transform.rotation;
								if (num2 < 1f)
								{
									ccdikbone.transform.rotation = Quaternion.Lerp(ccdikbone.transform.rotation, quaternion, num2);
								}
								else
								{
									ccdikbone.transform.rotation = quaternion;
								}
							}
							ccdikbone.AngleLimiting();
							ccdikbone = ccdikbone.IKParent;
						}
					}
					else
					{
						while (ccdikbone != null)
						{
							ccdikbone.AngleLimiting();
							ccdikbone = ccdikbone.IKParent;
						}
						for (ccdikbone = this.IKBones[0]; ccdikbone != null; ccdikbone = ccdikbone.IKChild)
						{
							float num3 = ccdikbone.MotionWeight * this.IKWeight;
							if (num3 > 0f)
							{
								Quaternion quaternion2 = Quaternion.FromToRotation(base.Bones[base.Bones.Length - 1].transform.position - ccdikbone.transform.position, a - ccdikbone.transform.position) * ccdikbone.transform.rotation;
								if (num3 < 1f)
								{
									ccdikbone.transform.rotation = Quaternion.Lerp(ccdikbone.transform.rotation, quaternion2, num3);
								}
								else
								{
									ccdikbone.transform.rotation = quaternion2;
								}
							}
						}
					}
				}
				else if (!this.Invert)
				{
					while (ccdikbone != null)
					{
						float num4 = ccdikbone.MotionWeight * this.IKWeight;
						if (num4 > 0f)
						{
							Vector3 vector = base.Bones[base.Bones.Length - 1].transform.position - ccdikbone.transform.position;
							Vector3 vector2 = a - ccdikbone.transform.position;
							ccdikbone.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(Mathf.Atan2(vector.x, vector.y) * 57.29578f, Mathf.Atan2(vector2.x, vector2.y) * 57.29578f) * num4, Vector3.back) * ccdikbone.transform.rotation;
						}
						ccdikbone.AngleLimiting();
						ccdikbone = ccdikbone.IKParent;
					}
				}
				else
				{
					while (ccdikbone != null)
					{
						ccdikbone.AngleLimiting();
						ccdikbone = ccdikbone.IKParent;
					}
					for (ccdikbone = this.IKBones[0]; ccdikbone != null; ccdikbone = ccdikbone.IKChild)
					{
						float num5 = ccdikbone.MotionWeight * this.IKWeight;
						if (num5 > 0f)
						{
							Vector3 vector3 = base.Bones[base.Bones.Length - 1].transform.position - ccdikbone.transform.position;
							Vector3 vector4 = a - ccdikbone.transform.position;
							ccdikbone.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(Mathf.Atan2(vector3.x, vector3.y) * 57.29578f, Mathf.Atan2(vector4.x, vector4.y) * 57.29578f) * num5, Vector3.back) * ccdikbone.transform.rotation;
						}
					}
				}
				num++;
			}
			this.LastLocalDirection = this.RefreshLocalDirection();
			if (this.StretchToTarget > 0f)
			{
				float num6 = (this.IKTargetPosition - this.EndIKBone.transform.position).magnitude;
				this.ActiveLength = Mathf.Epsilon;
				ccdikbone = this.IKBones[0];
				int num7 = 0;
				float num8 = Mathf.Max(1f, this.StretchToTarget);
				while (ccdikbone.IKChild != null && num6 > 0f)
				{
					Vector3 normalized = (this.IKTargetPosition - ccdikbone.transform.position).normalized;
					Vector3 position = ccdikbone.transform.position;
					Vector3 position2 = ccdikbone.IKChild.transform.position;
					Vector3 normalized2 = (position2 - position).normalized;
					float num9 = Vector3.Dot(normalized2, normalized);
					if (num9 > 0f)
					{
						float num10 = ccdikbone.BoneLength * num8 * num9;
						if (num10 > num6)
						{
							num10 = num6;
						}
						Vector3 b2 = position2 + normalized2 * num10;
						ccdikbone.IKChild.transform.position = Vector3.Lerp(position2, b2, this.StretchToTarget);
						ccdikbone.transform.rotation = ccdikbone.transform.rotation * Quaternion.FromToRotation(position2 - position, ccdikbone.Child.transform.position - ccdikbone.transform.position);
						num6 -= Vector3.Distance(position2, b2);
					}
					ccdikbone = ccdikbone.IKChild;
					num7++;
				}
			}
			for (ccdikbone = this.IKBones[0]; ccdikbone != null; ccdikbone = ccdikbone.IKChild)
			{
				ccdikbone.LastIKLocRotation = ccdikbone.transform.localRotation;
				ccdikbone.LastIKLocPosition = ccdikbone.transform.localPosition;
				Quaternion lhs = ccdikbone.LastIKLocRotation * Quaternion.Inverse(ccdikbone.InitialLocalRotation);
				ccdikbone.transform.localRotation = Quaternion.Lerp(ccdikbone.LastIKLocRotation, lhs * ccdikbone.LastKeyLocalRotation, this.SyncWithAnimator);
				if (this.IKWeight < 1f)
				{
					ccdikbone.transform.localRotation = Quaternion.Lerp(ccdikbone.LastKeyLocalRotation, ccdikbone.transform.localRotation, this.IKWeight);
				}
			}
		}

		// Token: 0x06008161 RID: 33121 RVA: 0x002DB024 File Offset: 0x002D9224
		protected Vector3 GetGoalPivotOffset()
		{
			if (!this.GoalPivotOffsetDetected())
			{
				return Vector3.zero;
			}
			Vector3 normalized = (this.IKTargetPosition - this.IKBones[0].transform.position).normalized;
			Vector3 rhs = new Vector3(normalized.y, normalized.z, normalized.x);
			if (this.IKBones[this.IKBones.Length - 2].AngleLimit < 180f || this.IKBones[this.IKBones.Length - 2].TwistAngleLimit < 180f)
			{
				rhs = this.IKBones[this.IKBones.Length - 2].transform.rotation * this.IKBones[this.IKBones.Length - 2].ForwardOrientation;
			}
			return Vector3.Cross(normalized, rhs) * this.IKBones[this.IKBones.Length - 2].BoneLength * 0.5f;
		}

		// Token: 0x06008162 RID: 33122 RVA: 0x002DB11C File Offset: 0x002D931C
		private bool GoalPivotOffsetDetected()
		{
			if (!base.Initialized)
			{
				return false;
			}
			Vector3 a = base.Bones[base.Bones.Length - 1].transform.position - base.Bones[0].transform.position;
			Vector3 a2 = this.IKTargetPosition - base.Bones[0].transform.position;
			float magnitude = a.magnitude;
			float magnitude2 = a2.magnitude;
			return magnitude2 != 0f && magnitude != 0f && magnitude >= magnitude2 && magnitude >= base.fullLength - base.Bones[base.Bones.Length - 2].BoneLength * 0.1f && magnitude2 <= magnitude && Vector3.Dot(a / magnitude, a2 / magnitude2) >= 0.999f;
		}

		// Token: 0x06008163 RID: 33123 RVA: 0x002DB1FC File Offset: 0x002D93FC
		private Vector3 RefreshLocalDirection()
		{
			this.LocalDirection = base.Bones[0].transform.InverseTransformDirection(base.Bones[base.Bones.Length - 1].transform.position - base.Bones[0].transform.position);
			return this.LocalDirection;
		}

		// Token: 0x06008164 RID: 33124 RVA: 0x002DB25C File Offset: 0x002D945C
		private float GetVelocityDifference()
		{
			return Vector3.SqrMagnitude(this.LocalDirection - this.LastLocalDirection);
		}

		// Token: 0x06008165 RID: 33125 RVA: 0x002DB274 File Offset: 0x002D9474
		public void AutoLimitAngle(float angleLimit = 60f, float twistAngleLimit = 50f)
		{
			if (this.IKBones == null)
			{
				return;
			}
			float num = 1f / (float)this.IKBones.Length;
			if (this.Invert)
			{
				for (int i = 0; i < this.IKBones.Length; i++)
				{
					this.IKBones[i].AngleLimit = angleLimit * Mathf.Min(1f, (1f - (float)(i + 1) * num) * 3f);
					this.IKBones[i].TwistAngleLimit = twistAngleLimit * Mathf.Min(1f, (1f - (float)(i + 1) * num) * 4.5f);
				}
				return;
			}
			for (int j = 0; j < this.IKBones.Length; j++)
			{
				this.IKBones[j].AngleLimit = angleLimit * Mathf.Min(1f, (float)(j + 1) * num * 3f);
				this.IKBones[j].TwistAngleLimit = twistAngleLimit * Mathf.Min(1f, (float)(j + 1) * num * 4.5f);
			}
		}

		// Token: 0x06008166 RID: 33126 RVA: 0x002DB36C File Offset: 0x002D956C
		public void AutoWeightBones(float baseValue = 1f)
		{
			float num = baseValue / ((float)base.Bones.Length * 1.3f);
			if (this.Invert)
			{
				for (int i = 0; i < base.Bones.Length; i++)
				{
					base.Bones[i].MotionWeight = 1f - (baseValue - num * (float)i);
				}
				return;
			}
			for (int j = 0; j < base.Bones.Length; j++)
			{
				base.Bones[j].MotionWeight = baseValue - num * (float)j;
			}
		}

		// Token: 0x06008167 RID: 33127 RVA: 0x002DB3E8 File Offset: 0x002D95E8
		public void AutoWeightBones(AnimationCurve weightCurve)
		{
			if (this.Invert)
			{
				for (int i = 0; i < base.Bones.Length; i++)
				{
					base.Bones[i].MotionWeight = Mathf.Clamp(1f - weightCurve.Evaluate((float)i / (float)base.Bones.Length), 0f, 1f);
				}
				return;
			}
			for (int j = 0; j < base.Bones.Length; j++)
			{
				base.Bones[j].MotionWeight = Mathf.Clamp(weightCurve.Evaluate((float)j / (float)base.Bones.Length), 0f, 1f);
			}
		}

		// Token: 0x04007B3A RID: 31546
		public FIK_CCDProcessor.CCDIKBone[] IKBones;

		// Token: 0x04007B3B RID: 31547
		public bool ContinousSolving = true;

		// Token: 0x04007B3C RID: 31548
		[Range(0f, 1f)]
		public float SyncWithAnimator = 1f;

		// Token: 0x04007B3D RID: 31549
		[Range(1f, 12f)]
		public int ReactionQuality = 2;

		// Token: 0x04007B3E RID: 31550
		[Range(0f, 1f)]
		public float Smoothing;

		// Token: 0x04007B3F RID: 31551
		[Range(0f, 1.5f)]
		public float StretchToTarget;

		// Token: 0x04007B40 RID: 31552
		public AnimationCurve StretchCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		// Token: 0x04007B41 RID: 31553
		public bool Use2D;

		// Token: 0x04007B42 RID: 31554
		public bool Invert;

		// Token: 0x02001674 RID: 5748
		[Serializable]
		public class CCDIKBone : FIK_IKBoneBase
		{
			// Token: 0x17000B1E RID: 2846
			// (get) Token: 0x06008168 RID: 33128 RVA: 0x002DB488 File Offset: 0x002D9688
			// (set) Token: 0x06008169 RID: 33129 RVA: 0x002DB490 File Offset: 0x002D9690
			public FIK_CCDProcessor.CCDIKBone IKParent { get; private set; }

			// Token: 0x17000B1F RID: 2847
			// (get) Token: 0x0600816A RID: 33130 RVA: 0x002DB49C File Offset: 0x002D969C
			// (set) Token: 0x0600816B RID: 33131 RVA: 0x002DB4A4 File Offset: 0x002D96A4
			public FIK_CCDProcessor.CCDIKBone IKChild { get; private set; }

			// Token: 0x0600816C RID: 33132 RVA: 0x002DB4B0 File Offset: 0x002D96B0
			public CCDIKBone(Transform t) : base(t)
			{
			}

			// Token: 0x0600816D RID: 33133 RVA: 0x002DB4E8 File Offset: 0x002D96E8
			public void Init(FIK_CCDProcessor.CCDIKBone child, FIK_CCDProcessor.CCDIKBone parent)
			{
				this.LastIKLocPosition = base.transform.localPosition;
				this.IKParent = parent;
				if (child != null)
				{
					this.SetChild(child);
				}
				this.IKChild = child;
			}

			// Token: 0x0600816E RID: 33134 RVA: 0x002DB514 File Offset: 0x002D9714
			public override void SetChild(FIK_IKBoneBase child)
			{
				base.SetChild(child);
			}

			// Token: 0x0600816F RID: 33135 RVA: 0x002DB520 File Offset: 0x002D9720
			public void AngleLimiting()
			{
				Quaternion quaternion = Quaternion.Inverse(this.LastKeyLocalRotation) * base.transform.localRotation;
				Quaternion quaternion2 = quaternion;
				if (this.HingeLimits.VIsZero())
				{
					if (this.AngleLimit < 180f)
					{
						quaternion2 = this.LimitSpherical(quaternion2);
					}
					if (this.TwistAngleLimit < 180f)
					{
						quaternion2 = this.LimitZ(quaternion2);
					}
				}
				else
				{
					quaternion2 = this.LimitHinge(quaternion2);
				}
				if (quaternion2.QIsSame(quaternion))
				{
					return;
				}
				base.transform.localRotation = this.LastKeyLocalRotation * quaternion2;
			}

			// Token: 0x06008170 RID: 33136 RVA: 0x002DB5B4 File Offset: 0x002D97B4
			private Quaternion LimitSpherical(Quaternion rotation)
			{
				if (rotation.QIsZero())
				{
					return rotation;
				}
				Vector3 vector = rotation * this.ForwardOrientation;
				Quaternion rotation2 = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(this.ForwardOrientation, vector), this.AngleLimit);
				return Quaternion.FromToRotation(vector, rotation2 * this.ForwardOrientation) * rotation;
			}

			// Token: 0x06008171 RID: 33137 RVA: 0x002DB610 File Offset: 0x002D9810
			private Quaternion LimitZ(Quaternion currentRotation)
			{
				Vector3 vector = new Vector3(this.ForwardOrientation.y, this.ForwardOrientation.z, this.ForwardOrientation.x);
				Vector3 vector2 = currentRotation * this.ForwardOrientation;
				Vector3 toDirection = vector;
				Vector3.OrthoNormalize(ref vector2, ref toDirection);
				vector = currentRotation * vector;
				Vector3.OrthoNormalize(ref vector2, ref vector);
				Quaternion quaternion = Quaternion.FromToRotation(vector, toDirection) * currentRotation;
				if (this.TwistAngleLimit <= 0f)
				{
					return quaternion;
				}
				return Quaternion.RotateTowards(quaternion, currentRotation, this.TwistAngleLimit);
			}

			// Token: 0x06008172 RID: 33138 RVA: 0x002DB698 File Offset: 0x002D9898
			private Quaternion LimitHinge(Quaternion rotation)
			{
				Quaternion quaternion = Quaternion.FromToRotation(rotation * this.ForwardOrientation, this.ForwardOrientation) * rotation * Quaternion.Inverse(this.PreviousHingeRotation);
				float num = Quaternion.Angle(Quaternion.identity, quaternion);
				Vector3 vector = new Vector3(this.ForwardOrientation.z, this.ForwardOrientation.x, this.ForwardOrientation.y);
				Vector3 rhs = Vector3.Cross(vector, this.ForwardOrientation);
				if (Vector3.Dot(quaternion * vector, rhs) > 0f)
				{
					num = -num;
				}
				this.PreviousHingeAngle = Mathf.Clamp(this.PreviousHingeAngle + num, this.HingeLimits.x, this.HingeLimits.y);
				this.PreviousHingeRotation = Quaternion.AngleAxis(this.PreviousHingeAngle, this.ForwardOrientation);
				return this.PreviousHingeRotation;
			}

			// Token: 0x04007B46 RID: 31558
			[Range(0f, 180f)]
			public float AngleLimit = 45f;

			// Token: 0x04007B47 RID: 31559
			[Range(0f, 180f)]
			public float TwistAngleLimit = 5f;

			// Token: 0x04007B48 RID: 31560
			public Vector3 ForwardOrientation;

			// Token: 0x04007B49 RID: 31561
			public float FrameWorldLength = 1f;

			// Token: 0x04007B4A RID: 31562
			public Vector2 HingeLimits = Vector2.zero;

			// Token: 0x04007B4B RID: 31563
			public Quaternion PreviousHingeRotation;

			// Token: 0x04007B4C RID: 31564
			public float PreviousHingeAngle;

			// Token: 0x04007B4D RID: 31565
			public Vector3 LastIKLocPosition;

			// Token: 0x04007B4E RID: 31566
			public Quaternion LastIKLocRotation;
		}
	}
}
