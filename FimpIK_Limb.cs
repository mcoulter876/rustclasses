using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001675 RID: 5749
	[Serializable]
	public class FimpIK_Limb : FIK_ProcessorBase
	{
		// Token: 0x06008173 RID: 33139 RVA: 0x002DB774 File Offset: 0x002D9974
		public override void Update()
		{
			if (!base.Initialized)
			{
				return;
			}
			this.Refresh();
			float num = this.IKPositionWeight * this.IKWeight;
			this.StartIKBone.sqrMagn = (this.MiddleIKBone.transform.position - this.StartIKBone.transform.position).sqrMagnitude;
			this.MiddleIKBone.sqrMagn = (this.EndIKBone.transform.position - this.MiddleIKBone.transform.position).sqrMagnitude;
			this.targetElbowNormal = this.GetDefaultFlexNormal();
			if (this.ExtraHintAdjustementOffset != Vector3.zero)
			{
				this.targetElbowNormal = Vector3.Lerp(this.targetElbowNormal, this.CalculateElbowNormalToPosition(this.EndIKBone.transform.position + this.EndIKBone.transform.rotation * this.ExtraHintAdjustementOffset), this.ExtraHintAdjustementOffset.magnitude).normalized;
			}
			Vector3 vector = this.GetOrientationDirection(this.IKTargetPosition, this.InverseHint ? (-this.targetElbowNormal) : this.targetElbowNormal);
			if (vector == Vector3.zero)
			{
				vector = this.MiddleIKBone.transform.position - this.StartIKBone.transform.position;
			}
			if (num > 0f)
			{
				Quaternion quaternion = this.StartIKBone.GetRotation(vector, this.targetElbowNormal) * base.StartBoneRotationOffset;
				if (num < 1f)
				{
					quaternion = Quaternion.LerpUnclamped(this.StartIKBone.srcRotation, quaternion, num);
				}
				this.StartIKBone.transform.rotation = quaternion;
				Quaternion quaternion2 = this.MiddleIKBone.GetRotation(this.IKTargetPosition - this.MiddleIKBone.transform.position, this.MiddleIKBone.GetCurrentOrientationNormal());
				if (num < 1f)
				{
					quaternion2 = Quaternion.LerpUnclamped(this.MiddleIKBone.srcRotation, quaternion2, num);
				}
				this.MiddleIKBone.transform.rotation = quaternion2;
			}
			this.postIKAnimatorEndBoneRot = this.EndIKBone.transform.rotation;
			this.EndBoneRotation();
		}

		// Token: 0x06008174 RID: 33140 RVA: 0x002DB9B4 File Offset: 0x002D9BB4
		private Vector3 GetAutomaticFlexNormal()
		{
			Vector3 currentOrientationNormal = this.StartIKBone.GetCurrentOrientationNormal();
			switch (this.AutoHintMode)
			{
			case FimpIK_Limb.FIK_HintMode.MiddleForward:
				return Vector3.LerpUnclamped(currentOrientationNormal.normalized, this.MiddleIKBone.srcRotation * this.MiddleIKBone.right, 0.5f);
			case FimpIK_Limb.FIK_HintMode.MiddleBack:
				return this.MiddleIKBone.srcRotation * -this.MiddleIKBone.right;
			case FimpIK_Limb.FIK_HintMode.OnGoal:
				return Vector3.LerpUnclamped(currentOrientationNormal, this.lateEndBoneRotation * this.EndIKBone.right, 0.5f);
			case FimpIK_Limb.FIK_HintMode.EndForward:
			{
				Vector3 vector = Vector3.Cross(this.MiddleIKBone.srcPosition + this.EndIKBone.srcRotation * this.EndIKBone.forward - this.StartIKBone.srcPosition, this.IKTargetPosition - this.StartIKBone.srcPosition);
				if (vector == Vector3.zero)
				{
					return currentOrientationNormal;
				}
				return vector;
			}
			case FimpIK_Limb.FIK_HintMode.Leg:
			{
				Vector3 a = this.IKTargetRotation * (this.EndIKBone.forward * this.internalRotationWeightMul * 2f);
				if (this.hasRoot)
				{
					a += this.Root.forward * 0.06f;
					Vector3 position = this.Root.InverseTransformPoint(this.IKTargetPosition);
					position.y = 0f;
					a += (this.Root.TransformPoint(position) - this.Root.position) * 0.025f;
				}
				float d = Vector3.Distance(this.MiddleIKBone.transform.position, this.EndIKBone.transform.position) * 0.1f;
				Vector3 b = this.CalculateElbowNormalToPosition(this.MiddleIKBone.srcPosition + a * d);
				return Vector3.LerpUnclamped(currentOrientationNormal.normalized, b, 0.85f);
			}
			case FimpIK_Limb.FIK_HintMode.UnityHumanoidIK:
				if (this.HumanoidAnimator)
				{
					this.HumanoidAnimator.logWarnings = false;
					return this.CalculateElbowNormalToPosition(this.HumanoidAnimator.GetIKHintPosition(this.IsRight ? AvatarIKHint.RightKnee : AvatarIKHint.LeftKnee));
				}
				break;
			}
			return currentOrientationNormal;
		}

		// Token: 0x06008175 RID: 33141 RVA: 0x002DBC08 File Offset: 0x002D9E08
		public void OnDrawGizmos()
		{
			bool initialized = base.Initialized;
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06008176 RID: 33142 RVA: 0x002DBC14 File Offset: 0x002D9E14
		// (set) Token: 0x06008177 RID: 33143 RVA: 0x002DBC1C File Offset: 0x002D9E1C
		public Quaternion EndBoneMapping { get; protected set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06008178 RID: 33144 RVA: 0x002DBC28 File Offset: 0x002D9E28
		public FimpIK_Limb.IKBone FeetIKBone
		{
			get
			{
				return this.IKBones[3];
			}
		}

		// Token: 0x06008179 RID: 33145 RVA: 0x002DBC34 File Offset: 0x002D9E34
		public virtual void SetRootReference(Transform mainParentTransform)
		{
			this.Root = mainParentTransform;
			this.EndBoneMapping = Quaternion.FromToRotation(this.EndIKBone.right, Vector3.right);
			this.EndBoneMapping *= Quaternion.FromToRotation(this.EndIKBone.up, Vector3.up);
			if (mainParentTransform)
			{
				this.hasRoot = true;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600817A RID: 33146 RVA: 0x002DBC98 File Offset: 0x002D9E98
		// (set) Token: 0x0600817B RID: 33147 RVA: 0x002DBCA0 File Offset: 0x002D9EA0
		public float ScaleReference { get; protected set; }

		// Token: 0x0600817C RID: 33148 RVA: 0x002DBCAC File Offset: 0x002D9EAC
		public void RefreshLength()
		{
			this.ScaleReference = (this.StartIKBone.transform.position - this.MiddleIKBone.transform.position).magnitude;
		}

		// Token: 0x0600817D RID: 33149 RVA: 0x002DBCEC File Offset: 0x002D9EEC
		public void RefreshScaleReference()
		{
			this.ScaleReference = (this.StartIKBone.transform.position - this.MiddleIKBone.transform.position).magnitude;
		}

		// Token: 0x0600817E RID: 33150 RVA: 0x002DBD2C File Offset: 0x002D9F2C
		private float GetCurrentLegToAnkleLength()
		{
			return Mathf.Epsilon + (this.StartIKBone.transform.position - this.MiddleIKBone.transform.position).magnitude + (this.MiddleIKBone.transform.position - this.EndIKBone.transform.position).magnitude;
		}

		// Token: 0x0600817F RID: 33151 RVA: 0x002DBD9C File Offset: 0x002D9F9C
		public float GetStretchValue(Vector3 targetPos)
		{
			return (this.StartIKBone.transform.position - targetPos).magnitude / this.GetCurrentLegToAnkleLength();
		}

		// Token: 0x06008180 RID: 33152 RVA: 0x002DBDD0 File Offset: 0x002D9FD0
		public Vector3 GetNotStretchedPositionTowards(Vector3 targetPos, float maxStretch)
		{
			Vector3 vector = targetPos - this.StartIKBone.transform.position;
			return this.StartIKBone.transform.position + vector.normalized * (this.GetCurrentLegToAnkleLength() * maxStretch);
		}

		// Token: 0x06008181 RID: 33153 RVA: 0x002DBE20 File Offset: 0x002DA020
		public void ApplyMaxStretchingPreprocessing(float maxStretch, float allowIKRotationFadeout = 2f)
		{
			if (maxStretch < 1.1f)
			{
				float magnitude = (this.StartIKBone.transform.position - this.IKTargetPosition).magnitude;
				float currentLegToAnkleLength = this.GetCurrentLegToAnkleLength();
				float num = magnitude / currentLegToAnkleLength;
				if (num > maxStretch)
				{
					if (this.hasFeet && this.FeetStretchWeight > 0f)
					{
						if (this.maxFeetAngle > 0f)
						{
							Vector3 lhs = this.IKTargetPosition - this.StartIKBone.transform.position;
							lhs.Normalize();
							Vector3 rhs = this.FeetIKBone.transform.position - this.EndIKBone.transform.position;
							rhs.Normalize();
							float num2 = Vector3.Dot(lhs, rhs);
							num2 = Mathf.Clamp01(num2);
							float magnitude2 = (this.FeetIKBone.transform.position - this.EndIKBone.transform.position).magnitude;
							float num3 = magnitude - currentLegToAnkleLength * Mathf.Min(maxStretch, 1f);
							num3 /= magnitude2 * this.FeetFadeQuicker;
							float num4 = num3;
							num3 *= this.maxFeetAngleFactor * this.FeetStretchSensitivity;
							if (num3 > 1f)
							{
								num3 = 1f;
							}
							if (num4 < 1f)
							{
								num4 = 1f;
							}
							else
							{
								if (num4 > 2f)
								{
									num4 = 2f;
								}
								num4 -= 1f;
								num4 *= num4;
								num4 = 1f - num4;
							}
							float num5 = Mathf.Min(this.FeetStretchLimit, (1f - num2) * (90f / this.maxFeetAngle) * num3 * this.FeetStretchWeight);
							if (num > 1.09f)
							{
								num4 *= 1f - Mathf.InverseLerp(1.09f, 1.23f, num);
							}
							if (num5 != 0f)
							{
								this.OffsetHeel(num5, num4);
							}
							magnitude = (this.StartIKBone.transform.position - this.IKTargetPosition).magnitude;
							num = magnitude / currentLegToAnkleLength;
						}
						if (num > maxStretch)
						{
							float d = maxStretch * currentLegToAnkleLength;
							this.IKTargetPosition = this.StartIKBone.transform.position + (this.IKTargetPosition - this.StartIKBone.transform.position).normalized * d;
						}
					}
					else
					{
						float d2 = maxStretch * currentLegToAnkleLength;
						this.IKTargetPosition = this.StartIKBone.transform.position + (this.IKTargetPosition - this.StartIKBone.transform.position).normalized * d2;
					}
					if (allowIKRotationFadeout > 0f)
					{
						float num6 = num - maxStretch;
						num6 = Mathf.Clamp01(num6 * allowIKRotationFadeout);
						this.internalRotationWeightMul = 1f - num6;
						return;
					}
				}
				else
				{
					this.internalRotationWeightMul = 1f;
				}
			}
		}

		// Token: 0x06008182 RID: 33154 RVA: 0x002DC10C File Offset: 0x002DA30C
		private void PrepareFeet()
		{
			Vector3 to = this.EndIKBone.transform.position - this.MiddleIKBone.transform.position;
			to.Normalize();
			this.ankleToFeet = this.FeetIKBone.transform.position - this.EndIKBone.transform.position;
			this.ankleToFeet.Normalize();
			this.maxFeetAngle = Vector3.Angle(this.ankleToFeet, to);
			this.maxFeetAngleFactor = 90f / this.maxFeetAngle;
		}

		// Token: 0x06008183 RID: 33155 RVA: 0x002DC1A0 File Offset: 0x002DA3A0
		internal void OffsetHeel(float heelRot, float feetCompensate = 1f)
		{
			if (!this.hasFeet)
			{
				return;
			}
			if (this.disableFeet)
			{
				return;
			}
			Quaternion iktargetRotation = this.IKTargetRotation;
			Vector3 vector = this.FeetIKBone.transform.position - this.EndIKBone.transform.position;
			Vector3 vector2 = Quaternion.Inverse(iktargetRotation) * vector;
			Vector3 axis;
			if (this.UseEndBoneMapping)
			{
				axis = this.IKTargetRotation * Vector3.right;
			}
			else
			{
				axis = this.IKTargetRotation * this.EndIKBone.right;
			}
			Quaternion quaternion = Quaternion.AngleAxis(heelRot * this.maxFeetAngle, axis);
			Quaternion quaternion2 = quaternion * iktargetRotation;
			this.IKTargetRotation = quaternion2;
			vector2 = quaternion2 * vector2 - vector;
			if (feetCompensate > 0f)
			{
				Quaternion quaternion3 = Quaternion.Inverse(quaternion) * this.FeetIKBone.transform.rotation;
				if (feetCompensate >= 1f)
				{
					this.FeetIKBone.transform.rotation = quaternion3;
				}
				else
				{
					this.FeetIKBone.transform.rotation = Quaternion.Lerp(this.FeetIKBone.transform.rotation, quaternion3, feetCompensate);
				}
			}
			this.IKTargetPosition -= vector2;
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06008184 RID: 33156 RVA: 0x002DC2D8 File Offset: 0x002DA4D8
		// (set) Token: 0x06008185 RID: 33157 RVA: 0x002DC2E0 File Offset: 0x002DA4E0
		public Transform Root { get; protected set; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06008186 RID: 33158 RVA: 0x002DC2EC File Offset: 0x002DA4EC
		public FimpIK_Limb.IKBone StartIKBone
		{
			get
			{
				return this.IKBones[0];
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06008187 RID: 33159 RVA: 0x002DC2F8 File Offset: 0x002DA4F8
		public FimpIK_Limb.IKBone MiddleIKBone
		{
			get
			{
				return this.IKBones[1];
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06008188 RID: 33160 RVA: 0x002DC304 File Offset: 0x002DA504
		public FimpIK_Limb.IKBone EndIKBone
		{
			get
			{
				return this.IKBones[2];
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06008189 RID: 33161 RVA: 0x002DC310 File Offset: 0x002DA510
		// (set) Token: 0x0600818A RID: 33162 RVA: 0x002DC318 File Offset: 0x002DA518
		public FimpIK_Limb.IKBone EndParentIKBone { get; private set; }

		// Token: 0x0600818B RID: 33163 RVA: 0x002DC324 File Offset: 0x002DA524
		public FimpIK_Limb.IKBone GetBone(int index)
		{
			return this.IKBones[index];
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x0600818C RID: 33164 RVA: 0x002DC330 File Offset: 0x002DA530
		public int BonesCount
		{
			get
			{
				return this.IKBones.Length;
			}
		}

		// Token: 0x0600818D RID: 33165 RVA: 0x002DC33C File Offset: 0x002DA53C
		public override void Init(Transform root)
		{
			if (base.Initialized)
			{
				return;
			}
			Vector3 lhs = Vector3.Cross(this.MiddleIKBone.transform.position - this.StartIKBone.transform.position, this.EndIKBone.transform.position - this.MiddleIKBone.transform.position);
			if (lhs != Vector3.zero)
			{
				this.targetElbowNormal = lhs;
			}
			base.fullLength = 0f;
			this.StartIKBone.Init(root, this.MiddleIKBone.transform.position, this.targetElbowNormal);
			this.MiddleIKBone.Init(root, this.EndIKBone.transform.position, this.targetElbowNormal);
			this.EndIKBone.Init(root, this.EndIKBone.transform.position + (this.EndIKBone.transform.position - this.MiddleIKBone.transform.position), this.targetElbowNormal);
			base.fullLength = base.Bones[0].BoneLength + base.Bones[1].BoneLength;
			this.RefreshDefaultFlexNormal();
			if (this.EndIKBone.transform.parent != this.MiddleIKBone.transform)
			{
				this.everyIsChild = false;
			}
			else if (this.MiddleIKBone.transform.parent != this.StartIKBone.transform)
			{
				this.everyIsChild = false;
			}
			else
			{
				this.everyIsChild = true;
			}
			this.SetRootReference(root);
			if (Application.isPlaying)
			{
				base.Initialized = true;
			}
			if (this.hasFeet)
			{
				this.PrepareFeet();
			}
			if (this.everyIsChild)
			{
				this.EndParentIKBone = this.MiddleIKBone;
				return;
			}
			this.EndParentIKBone = new FimpIK_Limb.IKBone(this.EndIKBone.transform.parent);
		}

		// Token: 0x0600818E RID: 33166 RVA: 0x002DC528 File Offset: 0x002DA728
		public void SetBones(Transform startBone, Transform midBone, Transform endBone)
		{
			this.IKBones = new FimpIK_Limb.IKBone[3];
			this.IKBones[0] = new FimpIK_Limb.IKBone(startBone);
			this.IKBones[1] = new FimpIK_Limb.IKBone(midBone);
			this.IKBones[2] = new FimpIK_Limb.IKBone(endBone);
			base.Bones = new FIK_IKBoneBase[]
			{
				this.IKBones[0],
				this.IKBones[1],
				this.IKBones[2]
			};
			this.IKBones[0].SetChild(this.IKBones[1]);
			this.IKBones[1].SetChild(this.IKBones[2]);
			this.IKTargetPosition = endBone.position;
			this.IKTargetRotation = endBone.rotation;
		}

		// Token: 0x0600818F RID: 33167 RVA: 0x002DC5DC File Offset: 0x002DA7DC
		public void SetLegWithFeet(Transform startBone, Transform midBone, Transform endBone, Transform feet)
		{
			this.IKBones = new FimpIK_Limb.IKBone[4];
			this.IKBones[0] = new FimpIK_Limb.IKBone(startBone);
			this.IKBones[1] = new FimpIK_Limb.IKBone(midBone);
			this.IKBones[2] = new FimpIK_Limb.IKBone(endBone);
			this.IKBones[3] = new FimpIK_Limb.IKBone(feet);
			base.Bones = new FIK_IKBoneBase[]
			{
				this.IKBones[0],
				this.IKBones[1],
				this.IKBones[2],
				this.IKBones[3]
			};
			this.IKBones[0].SetChild(this.IKBones[1]);
			this.IKBones[1].SetChild(this.IKBones[2]);
			this.IKBones[2].SetChild(this.IKBones[3]);
			this.IKTargetPosition = endBone.position;
			this.IKTargetRotation = endBone.rotation;
			this.hasFeet = true;
		}

		// Token: 0x06008190 RID: 33168 RVA: 0x002DC6C4 File Offset: 0x002DA8C4
		public void SetBones(Transform startBone, Transform endBone)
		{
			this.SetBones(startBone, endBone.parent, endBone);
		}

		// Token: 0x06008191 RID: 33169 RVA: 0x002DC6D4 File Offset: 0x002DA8D4
		protected virtual void Refresh()
		{
			this.RefreshAnimatorCoords();
			if (!this.everyIsChild)
			{
				this.MiddleIKBone.RefreshOrientations(this.EndIKBone.transform.position, this.targetElbowNormal);
			}
		}

		// Token: 0x06008192 RID: 33170 RVA: 0x002DC708 File Offset: 0x002DA908
		protected virtual void EndBoneRotation()
		{
			float num = this.FootRotationWeight * this.IKWeight * this.internalRotationWeightMul;
			if (num > 0f)
			{
				if (this.UseEndBoneMapping)
				{
					if (num < 1f)
					{
						this.EndIKBone.transform.rotation = Quaternion.SlerpUnclamped(this.postIKAnimatorEndBoneRot, this.IKTargetRotation * this.EndBoneMapping, num);
					}
					else
					{
						this.EndIKBone.transform.rotation = this.IKTargetRotation * this.EndBoneMapping;
					}
				}
				else if (num < 1f)
				{
					this.EndIKBone.transform.rotation = Quaternion.SlerpUnclamped(this.postIKAnimatorEndBoneRot, this.IKTargetRotation, num);
				}
				else
				{
					this.EndIKBone.transform.rotation = this.IKTargetRotation;
				}
			}
			this.lateEndBoneRotation = this.EndIKBone.transform.rotation;
		}

		// Token: 0x06008193 RID: 33171 RVA: 0x002DC7F0 File Offset: 0x002DA9F0
		public override void PreCalibrate()
		{
			base.PreCalibrate();
			this.RefreshScaleReference();
		}

		// Token: 0x06008194 RID: 33172 RVA: 0x002DC800 File Offset: 0x002DAA00
		public void RefreshAnimatorCoords()
		{
			this.StartIKBone.CaptureSourceAnimation();
			this.MiddleIKBone.CaptureSourceAnimation();
			this.EndIKBone.CaptureSourceAnimation();
			if (!this.everyIsChild && this.MiddleIKBone != this.EndParentIKBone)
			{
				this.EndParentIKBone.CaptureSourceAnimation();
			}
		}

		// Token: 0x06008195 RID: 33173 RVA: 0x002DC850 File Offset: 0x002DAA50
		protected Vector3 GetDefaultFlexNormal()
		{
			if (this.ManualHintPositionWeight <= 0f)
			{
				return this.GetAutomaticFlexNormal();
			}
			if (this.ManualHintPositionWeight >= 1f)
			{
				return this.CalculateElbowNormalToPosition(this.IKManualHintPosition);
			}
			return Vector3.LerpUnclamped(this.GetAutomaticFlexNormal().normalized, this.CalculateElbowNormalToPosition(this.IKManualHintPosition), this.ManualHintPositionWeight);
		}

		// Token: 0x06008196 RID: 33174 RVA: 0x002DC8B0 File Offset: 0x002DAAB0
		public Vector3 CalculateElbowNormalToPosition(Vector3 targetElbowPos)
		{
			return Vector3.Cross(targetElbowPos - this.StartIKBone.transform.position, this.EndIKBone.transform.position - this.StartIKBone.transform.position);
		}

		// Token: 0x06008197 RID: 33175 RVA: 0x002DC900 File Offset: 0x002DAB00
		public void RefreshDefaultFlexNormal()
		{
			Vector3 lhs = Vector3.Cross(this.MiddleIKBone.transform.position - this.StartIKBone.transform.position, this.EndIKBone.transform.position - this.MiddleIKBone.transform.position);
			if (lhs != Vector3.zero)
			{
				this.targetElbowNormal = lhs;
			}
		}

		// Token: 0x06008198 RID: 33176 RVA: 0x002DC974 File Offset: 0x002DAB74
		protected Vector3 GetOrientationDirection(Vector3 ikPosition, Vector3 orientationNormal)
		{
			Vector3 vector = ikPosition - this.StartIKBone.transform.position;
			if (vector == Vector3.zero)
			{
				return Vector3.zero;
			}
			float sqrMagnitude = vector.sqrMagnitude;
			float num = Mathf.Sqrt(sqrMagnitude);
			float num2 = (sqrMagnitude + this.StartIKBone.sqrMagn - this.MiddleIKBone.sqrMagn) / 2f / num;
			float y = Mathf.Sqrt(Mathf.Clamp(this.StartIKBone.sqrMagn - num2 * num2, 0f, float.PositiveInfinity));
			Vector3 upwards = Vector3.Cross(vector / num, orientationNormal);
			return Quaternion.LookRotation(vector, upwards) * new Vector3(0f, y, num2);
		}

		// Token: 0x04007B4F RID: 31567
		[Tooltip("3-Bones limb array")]
		[NonSerialized]
		private FimpIK_Limb.IKBone[] IKBones;

		// Token: 0x04007B50 RID: 31568
		[Tooltip("Blend value for goal position")]
		[Space(4f)]
		[Range(0f, 1f)]
		public float IKPositionWeight = 1f;

		// Token: 0x04007B51 RID: 31569
		[Range(0f, 1f)]
		[Tooltip("Blend value for end bone rotation")]
		public float FootRotationWeight = 1f;

		// Token: 0x04007B52 RID: 31570
		[Tooltip("Flex style algorithm for different limbs")]
		public FimpIK_Limb.FIK_HintMode AutoHintMode = FimpIK_Limb.FIK_HintMode.MiddleForward;

		// Token: 0x04007B53 RID: 31571
		protected Vector3 targetElbowNormal = Vector3.right;

		// Token: 0x04007B54 RID: 31572
		protected Quaternion lateEndBoneRotation;

		// Token: 0x04007B55 RID: 31573
		protected Quaternion postIKAnimatorEndBoneRot;

		// Token: 0x04007B56 RID: 31574
		public Vector3 ExtraHintAdjustementOffset = Vector3.zero;

		// Token: 0x04007B57 RID: 31575
		public bool InverseHint;

		// Token: 0x04007B5A RID: 31578
		[NonSerialized]
		public float FeetStretchWeight = 1f;

		// Token: 0x04007B5B RID: 31579
		[NonSerialized]
		public float FeetStretchSensitivity = 1f;

		// Token: 0x04007B5C RID: 31580
		[NonSerialized]
		public float FeetStretchLimit = 1f;

		// Token: 0x04007B5D RID: 31581
		[NonSerialized]
		public float FeetFadeQuicker = 1f;

		// Token: 0x04007B5E RID: 31582
		[NonSerialized]
		public bool disableFeet;

		// Token: 0x04007B5F RID: 31583
		private float maxFeetAngle;

		// Token: 0x04007B60 RID: 31584
		private float maxFeetAngleFactor;

		// Token: 0x04007B61 RID: 31585
		private Vector3 ankleToFeet;

		// Token: 0x04007B64 RID: 31588
		[NonSerialized]
		public Animator HumanoidAnimator;

		// Token: 0x04007B65 RID: 31589
		[NonSerialized]
		public bool IsRight;

		// Token: 0x04007B66 RID: 31590
		private bool everyIsChild = true;

		// Token: 0x04007B67 RID: 31591
		private bool hasFeet;

		// Token: 0x04007B68 RID: 31592
		private bool hasRoot;

		// Token: 0x04007B69 RID: 31593
		[Range(0f, 1f)]
		[HideInInspector]
		public float ManualHintPositionWeight;

		// Token: 0x04007B6A RID: 31594
		[HideInInspector]
		public Vector3 IKManualHintPosition = Vector3.zero;

		// Token: 0x04007B6B RID: 31595
		[NonSerialized]
		public bool UseEndBoneMapping = true;

		// Token: 0x04007B6C RID: 31596
		private float internalRotationWeightMul = 1f;

		// Token: 0x02001676 RID: 5750
		public class IKBone : FIK_IKBoneBase
		{
			// Token: 0x17000B29 RID: 2857
			// (get) Token: 0x0600819A RID: 33178 RVA: 0x002DCAC0 File Offset: 0x002DACC0
			// (set) Token: 0x0600819B RID: 33179 RVA: 0x002DCAC8 File Offset: 0x002DACC8
			public Vector3 right { get; private set; }

			// Token: 0x17000B2A RID: 2858
			// (get) Token: 0x0600819C RID: 33180 RVA: 0x002DCAD4 File Offset: 0x002DACD4
			// (set) Token: 0x0600819D RID: 33181 RVA: 0x002DCADC File Offset: 0x002DACDC
			public Vector3 up { get; private set; }

			// Token: 0x17000B2B RID: 2859
			// (get) Token: 0x0600819E RID: 33182 RVA: 0x002DCAE8 File Offset: 0x002DACE8
			// (set) Token: 0x0600819F RID: 33183 RVA: 0x002DCAF0 File Offset: 0x002DACF0
			public Vector3 forward { get; private set; }

			// Token: 0x17000B2C RID: 2860
			// (get) Token: 0x060081A0 RID: 33184 RVA: 0x002DCAFC File Offset: 0x002DACFC
			// (set) Token: 0x060081A1 RID: 33185 RVA: 0x002DCB04 File Offset: 0x002DAD04
			public Vector3 srcPosition { get; private set; }

			// Token: 0x17000B2D RID: 2861
			// (get) Token: 0x060081A2 RID: 33186 RVA: 0x002DCB10 File Offset: 0x002DAD10
			// (set) Token: 0x060081A3 RID: 33187 RVA: 0x002DCB18 File Offset: 0x002DAD18
			public Quaternion srcRotation { get; private set; }

			// Token: 0x060081A4 RID: 33188 RVA: 0x002DCB24 File Offset: 0x002DAD24
			public IKBone(Transform t) : base(t)
			{
			}

			// Token: 0x060081A5 RID: 33189 RVA: 0x002DCB30 File Offset: 0x002DAD30
			public void Init(Transform root, Vector3 childPosition, Vector3 orientationNormal)
			{
				this.RefreshOrientations(childPosition, orientationNormal);
				this.sqrMagn = (childPosition - base.transform.position).sqrMagnitude;
				this.LastKeyLocalRotation = base.transform.localRotation;
				this.right = base.transform.InverseTransformDirection(root.right);
				this.up = base.transform.InverseTransformDirection(root.up);
				this.forward = base.transform.InverseTransformDirection(root.forward);
				this.CaptureSourceAnimation();
			}

			// Token: 0x060081A6 RID: 33190 RVA: 0x002DCBC0 File Offset: 0x002DADC0
			public void RefreshOrientations(Vector3 childPosition, Vector3 orientationNormal)
			{
				if (orientationNormal == Vector3.zero)
				{
					return;
				}
				Vector3 vector = childPosition - base.transform.position;
				vector.Normalize();
				if (vector == Vector3.zero)
				{
					return;
				}
				Quaternion rotation = Quaternion.LookRotation(vector, orientationNormal);
				this.targetToLocalSpace = FimpIK_Limb.IKBone.RotationToLocal(base.transform.rotation, rotation);
				this.defaultLocalPoleNormal = Quaternion.Inverse(base.transform.rotation) * orientationNormal;
			}

			// Token: 0x060081A7 RID: 33191 RVA: 0x002DCC40 File Offset: 0x002DAE40
			public void CaptureSourceAnimation()
			{
				this.srcPosition = base.transform.position;
				this.srcRotation = base.transform.rotation;
			}

			// Token: 0x060081A8 RID: 33192 RVA: 0x002DCC64 File Offset: 0x002DAE64
			public static Quaternion RotationToLocal(Quaternion parent, Quaternion rotation)
			{
				return Quaternion.Inverse(Quaternion.Inverse(parent) * rotation);
			}

			// Token: 0x060081A9 RID: 33193 RVA: 0x002DCC78 File Offset: 0x002DAE78
			public Quaternion GetRotation(Vector3 direction, Vector3 orientationNormal)
			{
				return Quaternion.LookRotation(direction, orientationNormal) * this.targetToLocalSpace;
			}

			// Token: 0x060081AA RID: 33194 RVA: 0x002DCC8C File Offset: 0x002DAE8C
			public Vector3 GetCurrentOrientationNormal()
			{
				return base.transform.rotation * this.defaultLocalPoleNormal;
			}

			// Token: 0x04007B6D RID: 31597
			[SerializeField]
			private Quaternion targetToLocalSpace;

			// Token: 0x04007B6E RID: 31598
			[SerializeField]
			private Vector3 defaultLocalPoleNormal;
		}

		// Token: 0x02001677 RID: 5751
		public enum FIK_HintMode
		{
			// Token: 0x04007B75 RID: 31605
			Default,
			// Token: 0x04007B76 RID: 31606
			MiddleForward,
			// Token: 0x04007B77 RID: 31607
			MiddleBack,
			// Token: 0x04007B78 RID: 31608
			OnGoal,
			// Token: 0x04007B79 RID: 31609
			EndForward,
			// Token: 0x04007B7A RID: 31610
			Leg,
			// Token: 0x04007B7B RID: 31611
			UnityHumanoidIK
		}
	}
}
