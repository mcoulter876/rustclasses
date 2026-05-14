using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C5 RID: 5829
	[CreateAssetMenu(fileName = "LAM_DirectionalMovement", menuName = "FImpossible Creations/Legs Animator/Module - 360 Movement Animation", order = 2)]
	public class LAM_DirectionalMovement : LegsAnimatorControlModuleBase
	{
		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060085C2 RID: 34242 RVA: 0x002F19F8 File Offset: 0x002EFBF8
		private LegsAnimator.Variable HipsRedirVar
		{
			get
			{
				return this._useHelper.RequestVariable("Redirect Hips", 0.8f);
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x060085C3 RID: 34243 RVA: 0x002F1A14 File Offset: 0x002EFC14
		private LegsAnimator.Variable FeetRedirVar
		{
			get
			{
				return this._useHelper.RequestVariable("Redirect Feet", 0.8f);
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x060085C4 RID: 34244 RVA: 0x002F1A30 File Offset: 0x002EFC30
		private LegsAnimator.Variable KneesRedirVar
		{
			get
			{
				return this._useHelper.RequestVariable("Redirect Knees", 0.4f);
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x060085C5 RID: 34245 RVA: 0x002F1A4C File Offset: 0x002EFC4C
		private LegsAnimator.Variable TrDurationVar
		{
			get
			{
				return this._useHelper.RequestVariable("Transitions Duration", 0.25f);
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060085C6 RID: 34246 RVA: 0x002F1A68 File Offset: 0x002EFC68
		private LegsAnimator.Variable LimitRaiseVar
		{
			get
			{
				return this._useHelper.RequestVariable("Limit Leg Raise", 0.1f);
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060085C7 RID: 34247 RVA: 0x002F1A84 File Offset: 0x002EFC84
		private LegsAnimator.Variable FixFeetVar
		{
			get
			{
				return this._useHelper.RequestVariable("Fix Backward Feet", 1f);
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060085C8 RID: 34248 RVA: 0x002F1AA0 File Offset: 0x002EFCA0
		private LegsAnimator.Variable AdjustStretchVar
		{
			get
			{
				return this._useHelper.RequestVariable("Adjust Stretched", 0.2f);
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060085C9 RID: 34249 RVA: 0x002F1ABC File Offset: 0x002EFCBC
		private LegsAnimator.Variable RestoreSpineVar
		{
			get
			{
				return this._useHelper.RequestVariable("Restore Spine", 0.5f);
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060085CA RID: 34250 RVA: 0x002F1AD8 File Offset: 0x002EFCD8
		private LegsAnimator.Variable ExtraSmootherVar
		{
			get
			{
				return this._useHelper.RequestVariable("Extra Smoother", 0f);
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060085CB RID: 34251 RVA: 0x002F1AF4 File Offset: 0x002EFCF4
		private LegsAnimator.Variable ReAdjVar
		{
			get
			{
				return this._useHelper.RequestVariable("Re-adjust with hips offset", false);
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060085CC RID: 34252 RVA: 0x002F1B0C File Offset: 0x002EFD0C
		private LegsAnimator.Variable FadeOffInAirVar
		{
			get
			{
				return this._useHelper.RequestVariable("Disable When Jumping", false);
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060085CD RID: 34253 RVA: 0x002F1B24 File Offset: 0x002EFD24
		private LegsAnimator.Variable XDirAnimVarVar
		{
			get
			{
				return this._useHelper.RequestVariable("Animator World X Dir", "");
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060085CE RID: 34254 RVA: 0x002F1B3C File Offset: 0x002EFD3C
		private LegsAnimator.Variable ZDirAnimVarVar
		{
			get
			{
				return this._useHelper.RequestVariable("Animator World Z Dir", "");
			}
		}

		// Token: 0x060085CF RID: 34255 RVA: 0x002F1B54 File Offset: 0x002EFD54
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._useHelper = helper;
			this._play_HipsRedir = this.HipsRedirVar;
			this._play_TrDur = this.TrDurationVar;
			this._play_LimitRaise = this.LimitRaiseVar;
			this._play_FeetRedir = this.FeetRedirVar;
			this._play_KneesRedir = this.KneesRedirVar;
			this._play_FixFeet = this.FixFeetVar;
			this._play_AdjustStretch = this.AdjustStretchVar;
			this._play_RestoreSpine = this.RestoreSpineVar;
			this._play_Smoother = this.ExtraSmootherVar;
			this._play_offInAir = this.FadeOffInAirVar;
			this._play_reAdj = this.ReAdjVar;
			this._wasUpdated = false;
			this.legRedirectHelpers = new List<LAM_DirectionalMovement.LegRedirectHelper>();
			for (int i = 0; i < base.LA.Legs.Count; i++)
			{
				LAM_DirectionalMovement.LegRedirectHelper item = new LAM_DirectionalMovement.LegRedirectHelper(this, base.LA.Legs[i]);
				this.legRedirectHelpers.Add(item);
			}
			for (int j = 0; j < base.LA.Legs.Count; j++)
			{
				if (base.LA.Legs[j].OppositeLegIndex >= 0)
				{
					this.legRedirectHelpers[j].oppositeHelper = this.legRedirectHelpers[base.LA.Legs[j].OppositeLegIndex];
				}
			}
			if (this.SpineBone == null && base.LA.Hips.childCount > 0)
			{
				if (base.LA.Hips.childCount == 1)
				{
					this.SpineBone = base.LA.Hips.GetChild(0);
				}
				else
				{
					for (int k = 0; k < base.LA.Hips.childCount; k++)
					{
						if (base.LA.Hips.GetChild(k).name.ToLower().Contains("spin"))
						{
							this.SpineBone = base.LA.Hips.GetChild(k);
							break;
						}
					}
					if (this.SpineBone == null)
					{
						this.SpineBone = base.LA.Hips.GetChild(0);
					}
				}
			}
			if (base.LA.Mecanim)
			{
				LegsAnimator.Variable xdirAnimVarVar = this.XDirAnimVarVar;
				if (!string.IsNullOrWhiteSpace(xdirAnimVarVar.GetString()))
				{
					this._hash_xDir = Animator.StringToHash(xdirAnimVarVar.GetString());
					LegsAnimator.Variable zdirAnimVarVar = this.ZDirAnimVarVar;
					this._hash_zDir = Animator.StringToHash(zdirAnimVarVar.GetString());
				}
			}
		}

		// Token: 0x060085D0 RID: 34256 RVA: 0x002F1DD0 File Offset: 0x002EFFD0
		public override void OnPreLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			this._mainBlend = base.LA._MainBlend * base.ModuleBlend;
			if (this._play_offInAir.GetBool())
			{
				this._mainBlend *= base.LA.IsGroundedBlend;
			}
			float @float = this._play_TrDur.GetFloat();
			if (this._mainBlend < 0.001f)
			{
				return;
			}
			if (this.useOverridingDirection)
			{
				if (this.overrideDirectionFadeSpeed < 0.0001f)
				{
					this.overrideDirectionBlend = 1f;
				}
				else
				{
					this.overrideDirectionBlend = Mathf.MoveTowards(this.overrideDirectionBlend, 1f, base.Owner.DeltaTime * this.overrideDirectionFadeSpeed);
				}
			}
			else if (this.overrideDirectionFadeSpeed < 0.0001f)
			{
				this.overrideDirectionBlend = 0f;
			}
			else
			{
				this.overrideDirectionBlend = Mathf.MoveTowards(this.overrideDirectionBlend, 0f, base.Owner.DeltaTime * this.overrideDirectionFadeSpeed);
			}
			Vector3 calc_WorldDir;
			if (this._hash_zDir != -1)
			{
				calc_WorldDir = new Vector3(base.LA.Mecanim.GetFloat(this._hash_xDir), 0f, base.LA.Mecanim.GetFloat(this._hash_zDir)).normalized;
			}
			else
			{
				calc_WorldDir = base.LA.DesiredMovementDirection;
				calc_WorldDir.y = 0f;
				if (calc_WorldDir.magnitude < 0.1f)
				{
					calc_WorldDir = Vector3.zero;
				}
			}
			this._calc_WorldDir = calc_WorldDir;
			if (this.overrideDirectionBlend > 0.0001f)
			{
				if (this.overrideDirectionBlend >= 1f)
				{
					this._calc_WorldDir = this.overridingDirection;
				}
				else
				{
					this._calc_WorldDir = Vector3.Slerp(this._calc_WorldDir, this.overridingDirection, this.overrideDirectionBlend);
				}
			}
			this._calc_LocalDir = base.LA.ToRootLocalSpaceVec(this._calc_WorldDir);
			this._var_raiseLimit = this._play_LimitRaise.GetFloat();
			this._var_fixFeet = this._play_FixFeet.GetFloat();
			if (this._calc_LocalDir.sqrMagnitude < 1E-05f)
			{
				this._localTargetAngle = 0f;
			}
			this._localTargetAngle = FEngineering.GetAngleRad(this._calc_LocalDir.x, this._calc_LocalDir.z);
			float num;
			if (@float <= 0f)
			{
				num = 1000f;
			}
			else
			{
				num = 3f * Mathf.Lerp(5f, 0.5f, @float / 0.6f);
			}
			this._calc_deltaSpeed = base.LA.DeltaTime * num;
			this._calc_deltaSpeedSlow = base.LA.DeltaTime * (num * 0.6f);
			this._calc_smoothedTargetAngle = Mathf.LerpAngle(this._calc_smoothedTargetAngle, this._localTargetAngle, this._calc_deltaSpeedSlow);
			this._calc_angleDiffFactor = Mathf.InverseLerp(0.0001f, 0.25f, Mathf.Abs((this._localTargetAngle - this._calc_smoothedTargetAngle) / 3.1415927f));
			this._localTargetAngle *= 57.29578f;
			this._wrappedAngle = LAM_DirectionalMovement.FormatAngleToPM180(this._localTargetAngle);
			this._smoothedWrappedAngle = Mathf.LerpAngle(this._smoothedWrappedAngle, this._wrappedAngle, this._calc_deltaSpeed * 1.25f);
			this._smoothedWrappedAngle = LAM_DirectionalMovement.FormatAngleToPM180(this._smoothedWrappedAngle);
			if (this._smoothedWrappedAngle < -179.9f && this._wrappedAngle > 0f)
			{
				this._smoothedWrappedAngle = -this._smoothedWrappedAngle;
			}
			if (this._smoothedWrappedAngle > 179.9f && this._wrappedAngle < 0f)
			{
				this._smoothedWrappedAngle = -this._smoothedWrappedAngle;
			}
			float wrappedAngle = this._wrappedAngle;
			float b;
			if (this._wrappedAngle < 90f)
			{
				b = Mathf.InverseLerp(0f, 90f, wrappedAngle);
			}
			else
			{
				b = Mathf.InverseLerp(180f, 90f, wrappedAngle);
			}
			this._calc_sideFactorR = Mathf.Lerp(this._calc_sideFactorR, b, this._calc_deltaSpeed * 2f);
			if (this._wrappedAngle > -90f)
			{
				b = Mathf.InverseLerp(0f, -90f, wrappedAngle);
			}
			else
			{
				b = Mathf.InverseLerp(-180f, -90f, wrappedAngle);
			}
			this._calc_sideFactorL = Mathf.Lerp(this._calc_sideFactorL, b, this._calc_deltaSpeed * 2f);
			if (this._wrappedAngle < 0f)
			{
				this._calc_sideFactor = this._calc_sideFactorL;
			}
			else
			{
				this._calc_sideFactor = this._calc_sideFactorR;
			}
			this._calc_toNegativeXProgress = 0f;
			float wrappedAngle2 = this._wrappedAngle;
			if (wrappedAngle2 < -90f)
			{
				this._calc_toNegativeXProgress = Mathf.InverseLerp(-90f, -135f, wrappedAngle2);
			}
			else if (wrappedAngle2 > 90f)
			{
				this._calc_toNegativeXProgress = Mathf.InverseLerp(90f, 135f, wrappedAngle2);
			}
			this._calc_LocalRotDir = Quaternion.Euler(0f, this._localTargetAngle, 0f);
			this._wasUpdated = true;
		}

		// Token: 0x060085D1 RID: 34257 RVA: 0x002F228C File Offset: 0x002F048C
		public override void OnAfterAnimatorCaptureUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (!this._wasUpdated)
			{
				return;
			}
			float smoother = this._play_Smoother.GetFloat() + 1f;
			for (int i = 0; i < base.LA.Legs.Count; i++)
			{
				LegsAnimator.Leg leg = base.LA.Legs[i];
				Vector3 animatorEndBonePos = leg._AnimatorEndBonePos;
				Vector3 localPos = base.LA.ToRootLocalSpace(animatorEndBonePos);
				LAM_DirectionalMovement.LegRedirectHelper legRedirectHelper = this.legRedirectHelpers[leg.PlaymodeIndex];
				legRedirectHelper.ComputeIKOffset(localPos, smoother);
				Vector3 vector = legRedirectHelper.LastComputedWorldSpaceLegPos;
				if (this._mainBlend < 1f)
				{
					vector = Vector3.LerpUnclamped(animatorEndBonePos, vector, this._mainBlend);
				}
				Vector3 vector2 = this._calc_ikOff;
				if (base.LA.Legs[i].Side == LegsAnimator.ELegSide.Left)
				{
					vector2.x = -vector2.x;
				}
				else if (base.LA.Legs[i].Side == LegsAnimator.ELegSide.Right)
				{
					vector2.z = -vector2.z;
				}
				vector2 = base.LA.RootToWorldSpaceVec(vector2);
				vector += vector2;
				leg.OverrideAnimatorAnklePosition(vector);
			}
		}

		// Token: 0x060085D2 RID: 34258 RVA: 0x002F23B8 File Offset: 0x002F05B8
		public void OverrideMoveDirection(Vector3? direction)
		{
			if (direction == null)
			{
				this.useOverridingDirection = false;
				return;
			}
			this.useOverridingDirection = true;
			this.overridingDirection = direction.Value;
		}

		// Token: 0x060085D3 RID: 34259 RVA: 0x002F23E0 File Offset: 0x002F05E0
		public override void OnLateUpdatePreApply(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (!this._wasUpdated)
			{
				return;
			}
			float @float = this._play_HipsRedir.GetFloat();
			float float2 = this._play_FeetRedir.GetFloat();
			float float3 = this._play_KneesRedir.GetFloat();
			float float4 = this._play_AdjustStretch.GetFloat();
			float num = Mathf.Abs(this._wrappedAngle);
			float d = Mathf.InverseLerp(0f, 45f, num);
			float wrappedAngle = this._wrappedAngle;
			float num2 = wrappedAngle;
			if (float2 > 0f)
			{
				if (wrappedAngle < -90f)
				{
					if (wrappedAngle > -135f)
					{
						num2 = Mathf.Lerp(-90f, 40f, Mathf.InverseLerp(-90f, -135f, wrappedAngle));
					}
					else
					{
						num2 = Mathf.Lerp(40f, 0f, Mathf.InverseLerp(-135f, -180f, wrappedAngle));
					}
				}
				else if (wrappedAngle > 90f)
				{
					if (wrappedAngle < 135f)
					{
						num2 = Mathf.Lerp(90f, -40f, Mathf.InverseLerp(90f, 135f, wrappedAngle));
					}
					else
					{
						num2 = Mathf.Lerp(-40f, 0f, Mathf.InverseLerp(135f, 180f, wrappedAngle));
					}
				}
			}
			Vector3 a = Vector3.zero;
			float num3 = 0f;
			float num4 = 0f;
			float num5;
			if (num > 135f)
			{
				num5 = Mathf.InverseLerp(180f, 135f, num);
			}
			else
			{
				num5 = Mathf.InverseLerp(90f, 135f, num);
			}
			num5 = Mathf.Lerp(1f, -0.5f, num5);
			for (int i = 0; i < base.LA.Legs.Count; i++)
			{
				LegsAnimator.Leg leg = base.LA.Legs[i];
				if (float2 > 0f)
				{
					float num6 = num2;
					float num7 = 1f - float2;
					num7 = num7 * num7 * num7;
					Quaternion quaternion = Quaternion.AngleAxis(num6 * (1f - num7) * 0.8f * this._mainBlend, base.LA.BaseTransform.up);
					quaternion = this.legRedirectHelpers[i].FootRedirectSmoother(quaternion);
					leg.OverrideFinalIKRot(quaternion * leg.GetFinalIKRot());
				}
				if (float3 > 0f)
				{
					if (leg.Side == LegsAnimator.ELegSide.Left)
					{
						leg.IKProcessor.StartBoneRotationOffset = Quaternion.Euler(0f, -this._calc_sideFactorR * Mathf.Min(35f, 50f * float3) * num5, 0f);
					}
					else if (leg.Side == LegsAnimator.ELegSide.Right)
					{
						leg.IKProcessor.StartBoneRotationOffset = Quaternion.Euler(0f, -this._calc_sideFactorL * Mathf.Min(35f, 50f * float3) * num5, 0f);
					}
				}
				else
				{
					leg.IKProcessor.StartBoneRotationOffset = Quaternion.identity;
				}
				if (float4 > 0.01f)
				{
					float stretchValue = leg.IKProcessor.GetStretchValue(this.legRedirectHelpers[i].LastComputedWorldSpaceLegPos);
					if (stretchValue > 0.9f)
					{
						float num8 = Mathf.InverseLerp(0.9f, 1.125f, stretchValue);
						if (leg.Side == LegsAnimator.ELegSide.Left)
						{
							num3 += num8;
						}
						else
						{
							num4 += num8;
						}
						Vector3 vector = leg._PreviousFinalIKPos - base.LA.BaseTransform.position;
						vector = base.LA.ToRootLocalSpaceVec(vector);
						vector.y *= -0.8f;
						vector = base.LA.RootToWorldSpaceVec(vector);
						a += vector * (num8 * 1f);
					}
				}
			}
			Vector3 vector2 = this.Animation360Angles.AnglesOn0;
			Vector3 vector3 = this.Animation360Angles.HipsOffsetOn0;
			Vector3 vector4 = this.Animation360Angles.IKsOffsetOn0;
			if (num > 0f)
			{
				if (num < 90f)
				{
					float t = LAM_DirectionalMovement.InverseLerpDoubleSide(0f, 45f, num, 90f);
					LAM_DirectionalMovement.LerpIt(ref vector2, this.Animation360Angles.AnglesOn45, t);
					LAM_DirectionalMovement.LerpIt(ref vector3, this.Animation360Angles.HipsOffsetOn45, t);
					LAM_DirectionalMovement.LerpIt(ref vector4, this.Animation360Angles.IKsOffsetOn45, t);
				}
				if (num > 45f && num < 135f)
				{
					float t2 = LAM_DirectionalMovement.InverseLerpDoubleSide(45f, 90f, num, 135f);
					LAM_DirectionalMovement.LerpIt(ref vector2, this.Animation360Angles.AnglesOn90, t2);
					LAM_DirectionalMovement.LerpIt(ref vector3, this.Animation360Angles.HipsOffsetOn90, t2);
					LAM_DirectionalMovement.LerpIt(ref vector4, this.Animation360Angles.IKsOffsetOn90, t2);
				}
				if (num > 90f)
				{
					float t3 = LAM_DirectionalMovement.InverseLerpDoubleSide(90f, 135f, num, 180f);
					LAM_DirectionalMovement.LerpIt(ref vector2, this.Animation360Angles.AnglesOn135, t3);
					LAM_DirectionalMovement.LerpIt(ref vector3, this.Animation360Angles.HipsOffsetOn135, t3);
					LAM_DirectionalMovement.LerpIt(ref vector4, this.Animation360Angles.IKsOffsetOn135, t3);
				}
				if (num > 135f)
				{
					float t4 = Mathf.InverseLerp(135f, 180f, num);
					LAM_DirectionalMovement.LerpIt(ref vector2, this.Animation360Angles.AnglesOn180, t4);
					LAM_DirectionalMovement.LerpIt(ref vector3, this.Animation360Angles.HipsOffsetOn180, t4);
					LAM_DirectionalMovement.LerpIt(ref vector4, this.Animation360Angles.IKsOffsetOn180, t4);
				}
				if (this._wrappedAngle < 0f)
				{
					vector2.y = -vector2.y;
					vector2.z = -vector2.z;
					vector3.x = -vector3.x;
					vector4.z = -vector4.z;
				}
				vector2 *= @float;
				vector3 *= 0.7f * @float;
				vector2 = Vector3.Scale(vector2, this.User_MultiplyHipsOffsets);
			}
			vector4 *= @float * this._mainBlend * base.LA.ScaleReference;
			this._calc_ikOff = vector4;
			float num9 = 0.25f + float4 * 0.75f;
			this._calc_lStretch = Mathf.Lerp(this._calc_lStretch, num3, this._calc_deltaSpeed);
			this._calc_rStretch = Mathf.Lerp(this._calc_rStretch, num4, this._calc_deltaSpeed);
			vector2.y -= this._calc_lStretch * this.User_StretchRotatorAnglePower * @float * num9;
			vector2.y += this._calc_rStretch * this.User_StretchRotatorAnglePower * @float * num9;
			this._calc_hipsRotationOffsets.x = Mathf.LerpAngle(this._calc_hipsRotationOffsets.x, vector2.x, this._calc_deltaSpeed);
			this._calc_hipsRotationOffsets.y = Mathf.LerpAngle(this._calc_hipsRotationOffsets.y, vector2.y, this._calc_deltaSpeed);
			this._calc_hipsRotationOffsets.z = Mathf.LerpAngle(this._calc_hipsRotationOffsets.z, vector2.z, this._calc_deltaSpeed);
			this._calc_hipsPositionOffsets = Vector3.Lerp(this._calc_hipsPositionOffsets, vector3, this._calc_deltaSpeed);
			vector3 *= this.User_StretchPositionMultiplier;
			Quaternion b = Quaternion.identity;
			float num10 = this._play_RestoreSpine.GetFloat();
			if (this.SpineBone != null)
			{
				b = this.SpineBone.rotation;
			}
			else
			{
				num10 = 0f;
			}
			Quaternion lhs = Quaternion.AngleAxis(this._calc_hipsRotationOffsets.y * this._mainBlend, base.LA.BaseTransform.up);
			lhs *= Quaternion.AngleAxis(this._calc_hipsRotationOffsets.z * this._mainBlend, base.LA.BaseTransform.forward);
			lhs *= Quaternion.AngleAxis(this._calc_hipsRotationOffsets.x * this._mainBlend, base.LA.BaseTransform.right);
			base.LA.Hips.rotation = lhs * base.LA.Hips.rotation;
			if (num10 > 0f)
			{
				this.SpineBone.rotation = Quaternion.Slerp(this.SpineBone.rotation, b, Mathf.Lerp(1f, num10, this._mainBlend));
			}
			this._calc_hipsStretchOffset = Vector3.SmoothDamp(this._calc_hipsStretchOffset, d * a, ref this._sd_hipsStretchOff, 0.2f + 0.3f * this._play_TrDur.GetFloat(), 100000f, base.LA.DeltaTime);
			Vector3 vector5 = base.LA.RootToWorldSpaceVec(this._calc_hipsPositionOffsets * 0.5f * base.LA.ScaleReference) * this._mainBlend;
			base.LA._Hips_Modules_ExtraWOffset += vector5 + this._calc_hipsStretchOffset * float4 * this._mainBlend;
			if (this._play_reAdj.GetBool())
			{
				for (int j = 0; j < base.LA.Legs.Count; j++)
				{
					base.LA.Legs[j].OverrideFinalIKPos(base.LA.Legs[j].GetFinalIKPos() - vector5);
				}
			}
		}

		// Token: 0x060085D4 RID: 34260 RVA: 0x002F2D18 File Offset: 0x002F0F18
		public override void OnPostLateUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (this._mainBlend < 0.001f)
			{
				return;
			}
			if (!this._wasUpdated)
			{
				return;
			}
			if (this._var_fixFeet > 0f)
			{
				for (int i = 0; i < base.LA.Legs.Count; i++)
				{
					LegsAnimator.Leg leg = base.LA.Legs[i];
					Quaternion rotation = leg.IKProcessor.EndIKBone.transform.rotation;
					Quaternion quaternion = leg.IKProcessor.EndIKBone.transform.parent.rotation * leg.IKProcessor.EndIKBone.InitialLocalRotation;
					quaternion = Quaternion.LerpUnclamped(rotation, quaternion, (1f - leg.A_AligningHelperBlend) * this._var_fixFeet * base.LA.IsMovingBlend * this._calc_toNegativeXProgress);
					leg.IKProcessor.EndIKBone.transform.rotation = quaternion;
				}
			}
		}

		// Token: 0x060085D5 RID: 34261 RVA: 0x002F2E08 File Offset: 0x002F1008
		public static float FormatAngleToPM180(float angle)
		{
			float num = angle % 360f;
			if (num > 180f)
			{
				num -= 360f;
			}
			if (num < -180f)
			{
				num += 360f;
			}
			return num;
		}

		// Token: 0x060085D6 RID: 34262 RVA: 0x002F2E40 File Offset: 0x002F1040
		private static float InverseLerpDoubleSide(float from, float to, float t, float toRange)
		{
			if (t > to)
			{
				return Mathf.InverseLerp(toRange, to, t);
			}
			return Mathf.InverseLerp(from, to, t);
		}

		// Token: 0x060085D7 RID: 34263 RVA: 0x002F2E58 File Offset: 0x002F1058
		private static void LerpIt(ref Vector3 val, Vector3 to, float t)
		{
			val = Vector3.LerpUnclamped(val, to, t);
		}

		// Token: 0x04007ED4 RID: 32468
		private LegsAnimator.LegsAnimatorCustomModuleHelper _useHelper;

		// Token: 0x04007ED5 RID: 32469
		private LegsAnimator.Variable _play_HipsRedir;

		// Token: 0x04007ED6 RID: 32470
		private LegsAnimator.Variable _play_FeetRedir;

		// Token: 0x04007ED7 RID: 32471
		private LegsAnimator.Variable _play_KneesRedir;

		// Token: 0x04007ED8 RID: 32472
		private LegsAnimator.Variable _play_TrDur;

		// Token: 0x04007ED9 RID: 32473
		private LegsAnimator.Variable _play_LimitRaise;

		// Token: 0x04007EDA RID: 32474
		private LegsAnimator.Variable _play_FixFeet;

		// Token: 0x04007EDB RID: 32475
		private LegsAnimator.Variable _play_AdjustStretch;

		// Token: 0x04007EDC RID: 32476
		private LegsAnimator.Variable _play_RestoreSpine;

		// Token: 0x04007EDD RID: 32477
		private LegsAnimator.Variable _play_Smoother;

		// Token: 0x04007EDE RID: 32478
		private LegsAnimator.Variable _play_reAdj;

		// Token: 0x04007EDF RID: 32479
		private LegsAnimator.Variable _play_offInAir;

		// Token: 0x04007EE0 RID: 32480
		private int _hash_xDir = -1;

		// Token: 0x04007EE1 RID: 32481
		private int _hash_zDir = -1;

		// Token: 0x04007EE2 RID: 32482
		private Vector3 _calc_WorldDir = Vector3.zero;

		// Token: 0x04007EE3 RID: 32483
		private Vector3 _calc_LocalDir = Vector3.zero;

		// Token: 0x04007EE4 RID: 32484
		private Quaternion _calc_LocalRotDir = Quaternion.identity;

		// Token: 0x04007EE5 RID: 32485
		private float _localTargetAngle;

		// Token: 0x04007EE6 RID: 32486
		private float _wrappedAngle;

		// Token: 0x04007EE7 RID: 32487
		private float _smoothedWrappedAngle;

		// Token: 0x04007EE8 RID: 32488
		private float _calc_smoothedTargetAngle;

		// Token: 0x04007EE9 RID: 32489
		private float _calc_angleDiffFactor;

		// Token: 0x04007EEA RID: 32490
		private float _calc_toNegativeXProgress;

		// Token: 0x04007EEB RID: 32491
		internal float _calc_backAngleOff;

		// Token: 0x04007EEC RID: 32492
		private float _calc_sideFactorL;

		// Token: 0x04007EED RID: 32493
		private float _calc_sideFactorR;

		// Token: 0x04007EEE RID: 32494
		internal float _calc_sideFactor;

		// Token: 0x04007EEF RID: 32495
		private float _calc_deltaSpeed;

		// Token: 0x04007EF0 RID: 32496
		private float _calc_deltaSpeedSlow;

		// Token: 0x04007EF1 RID: 32497
		private float _var_raiseLimit;

		// Token: 0x04007EF2 RID: 32498
		private float _var_fixFeet;

		// Token: 0x04007EF3 RID: 32499
		private Vector3 _calc_hipsPositionOffsets = Vector3.zero;

		// Token: 0x04007EF4 RID: 32500
		private Vector3 _calc_hipsRotationOffsets = Vector3.zero;

		// Token: 0x04007EF5 RID: 32501
		private Vector3 _calc_hipsStretchOffset = Vector3.zero;

		// Token: 0x04007EF6 RID: 32502
		private Vector3 _sd_hipsStretchOff = Vector3.zero;

		// Token: 0x04007EF7 RID: 32503
		private Vector3 _calc_ikOff = Vector3.zero;

		// Token: 0x04007EF8 RID: 32504
		private List<LAM_DirectionalMovement.LegRedirectHelper> legRedirectHelpers;

		// Token: 0x04007EF9 RID: 32505
		[NonSerialized]
		public Transform SpineBone;

		// Token: 0x04007EFA RID: 32506
		[NonSerialized]
		public Vector3 User_MultiplyHipsOffsets = Vector3.one;

		// Token: 0x04007EFB RID: 32507
		[global::FPD_Header("Angles setup to drive procedural animation", 6f, 4f, 2)]
		public LAM_DirectionalMovement.AnglesSetup Animation360Angles;

		// Token: 0x04007EFC RID: 32508
		[NonSerialized]
		public float User_StretchRotatorAnglePower = 30f;

		// Token: 0x04007EFD RID: 32509
		[NonSerialized]
		public float User_StretchPositionMultiplier = 1f;

		// Token: 0x04007EFE RID: 32510
		private float _mainBlend = 1f;

		// Token: 0x04007EFF RID: 32511
		private bool _wasUpdated;

		// Token: 0x04007F00 RID: 32512
		private Vector3 overridingDirection = Vector3.zero;

		// Token: 0x04007F01 RID: 32513
		private bool useOverridingDirection;

		// Token: 0x04007F02 RID: 32514
		[NonSerialized]
		public float overrideDirectionFadeSpeed = 6f;

		// Token: 0x04007F03 RID: 32515
		private float overrideDirectionBlend;

		// Token: 0x04007F04 RID: 32516
		private float _calc_lStretch;

		// Token: 0x04007F05 RID: 32517
		private float _calc_rStretch;

		// Token: 0x020016C6 RID: 5830
		[Serializable]
		public class AnglesSetup
		{
			// Token: 0x04007F06 RID: 32518
			public Vector3 AnglesOn0 = new Vector3(0f, 0f, 0f);

			// Token: 0x04007F07 RID: 32519
			[Tooltip(" Hips rotations on reaching 45 angle movement")]
			public Vector3 AnglesOn45 = new Vector3(-10f, 14f, -5f);

			// Token: 0x04007F08 RID: 32520
			[Tooltip(" Hips rotations on reaching 90 angle movement")]
			public Vector3 AnglesOn90 = new Vector3(-7f, 40f, -3f);

			// Token: 0x04007F09 RID: 32521
			[Tooltip(" Hips rotations on reaching 135 angle movement")]
			public Vector3 AnglesOn135 = new Vector3(-8f, -25f, -4f);

			// Token: 0x04007F0A RID: 32522
			[Tooltip(" Hips rotations on reaching 180 angle movement")]
			public Vector3 AnglesOn180 = new Vector3(-20f, 0f, 0f);

			// Token: 0x04007F0B RID: 32523
			[Space(8f)]
			public Vector3 HipsOffsetOn0 = new Vector3(0f, 0f, 0f);

			// Token: 0x04007F0C RID: 32524
			[Tooltip(" Hips position offset on reaching 45 angle movement")]
			public Vector3 HipsOffsetOn45 = new Vector3(-0.05f, 0f, -0.05f);

			// Token: 0x04007F0D RID: 32525
			[Tooltip(" Hips position offset on reaching 90 angle movement")]
			public Vector3 HipsOffsetOn90 = new Vector3(-0.1f, 0f, 0.05f);

			// Token: 0x04007F0E RID: 32526
			[Tooltip(" Hips position offset on reaching 135 angle movement")]
			public Vector3 HipsOffsetOn135 = new Vector3(-0.1f, 0f, 0.1f);

			// Token: 0x04007F0F RID: 32527
			[Tooltip(" Hips position offset on reaching 180 angle movement")]
			public Vector3 HipsOffsetOn180 = new Vector3(0f, 0.05f, 0.2f);

			// Token: 0x04007F10 RID: 32528
			[Space(8f)]
			public Vector3 IKsOffsetOn0 = new Vector3(0f, 0f, 0f);

			// Token: 0x04007F11 RID: 32529
			[Tooltip(" Foot IK position offset on reaching 45 angle movement (x on left leg goes negative)")]
			public Vector3 IKsOffsetOn45 = new Vector3(0f, 0f, -0.04f);

			// Token: 0x04007F12 RID: 32530
			[Tooltip(" Foot IK position offset on reaching 90 angle movement (x on left leg goes negative)")]
			public Vector3 IKsOffsetOn90 = new Vector3(0f, 0f, -0.08f);

			// Token: 0x04007F13 RID: 32531
			[Tooltip(" Foot IK position offset on reaching 135 angle movement (x on left leg goes negative)")]
			public Vector3 IKsOffsetOn135 = new Vector3(0f, 0f, 0.08f);

			// Token: 0x04007F14 RID: 32532
			[Tooltip(" Foot IK position offset on reaching 180 angle movement (x on left leg goes negative)")]
			public Vector3 IKsOffsetOn180 = new Vector3(0f, 0f, 0f);
		}

		// Token: 0x020016C7 RID: 5831
		private class LegRedirectHelper
		{
			// Token: 0x060085DA RID: 34266 RVA: 0x002F30C8 File Offset: 0x002F12C8
			public LegRedirectHelper(LAM_DirectionalMovement parent, LegsAnimator.Leg leg)
			{
				this.parent = parent;
				this.leg = leg;
				this.LastComputedWorldSpaceLegPos = leg.BoneEnd.position;
				this.computedPosLocal = leg.Owner.ToRootLocalSpace(this.LastComputedWorldSpaceLegPos);
			}

			// Token: 0x17000C2E RID: 3118
			// (get) Token: 0x060085DB RID: 34267 RVA: 0x002F3128 File Offset: 0x002F1328
			private LegsAnimator LA
			{
				get
				{
					return this.parent.LA;
				}
			}

			// Token: 0x17000C2F RID: 3119
			// (get) Token: 0x060085DC RID: 34268 RVA: 0x002F3138 File Offset: 0x002F1338
			// (set) Token: 0x060085DD RID: 34269 RVA: 0x002F3140 File Offset: 0x002F1340
			public Vector3 LastComputedWorldSpaceLegPos { get; private set; }

			// Token: 0x060085DE RID: 34270 RVA: 0x002F314C File Offset: 0x002F134C
			public Vector3 ComputeIKOffset(Vector3 localPos, float smoother = 1f)
			{
				float @float = this.parent._play_TrDur.GetFloat();
				Vector3 vector = this.parent._calc_LocalRotDir * localPos;
				float num = Vector3.Magnitude(vector - this.computedPosLocal);
				float num2 = num / this.leg.Owner.ScaleReferenceNoScale;
				float num3 = 0f;
				if (num > 0.2f)
				{
					num3 = Mathf.InverseLerp(0.2f, 1f, num);
					num3 *= 0.1f;
					if (@float < 0.1f)
					{
						num3 *= @float / 0.1f;
					}
				}
				if (this.parent._calc_toNegativeXProgress > 0f)
				{
					Vector3 point = localPos;
					point.x *= -1f;
					Vector3 b = this.parent._calc_LocalRotDir * point;
					vector = Vector3.Lerp(vector, b, this.parent._calc_toNegativeXProgress);
				}
				float num4 = 0f;
				if (smoother < 3f)
				{
					if (smoother > 0f)
					{
						if (num2 < 0.1f / smoother)
						{
							this.computedPosLocal = vector;
						}
						else
						{
							num4 = Mathf.InverseLerp(1.5f * smoother, 0.1f / smoother, num2) * 6f;
						}
						num4 = Mathf.Max(0f, num4);
					}
					else
					{
						this.computedPosLocal = vector;
					}
				}
				this.computedPosLocal = Vector3.Lerp(this.computedPosLocal, vector, this.LA.DeltaTime * (Mathf.Lerp(20f, 4f, (this.parent._calc_angleDiffFactor * @float + num3) * 1.5f) + num4));
				this.computedPosLocal.y = Mathf.Lerp(this.computedPosLocal.y, vector.y, 0.5f);
				if (this.parent._var_raiseLimit > 0f)
				{
					float c_AnimatedAnkleFlatHeight = this.leg.C_AnimatedAnkleFlatHeight;
					float num5 = 0f;
					if (this.leg.Side == LegsAnimator.ELegSide.Left)
					{
						num5 = Mathf.Lerp(0f, 0.5f, this.parent._calc_sideFactorR);
					}
					else if (this.leg.Side == LegsAnimator.ELegSide.Right)
					{
						num5 = Mathf.Lerp(0f, 0.5f, this.parent._calc_sideFactorL);
					}
					if (this.parent._calc_toNegativeXProgress > 0f)
					{
						num5 = Mathf.Lerp(num5, 1f, this.parent._calc_toNegativeXProgress);
					}
					this.computedPosLocal.y = Mathf.Lerp(this.computedPosLocal.y, c_AnimatedAnkleFlatHeight, num5 * this.parent._var_raiseLimit);
				}
				this.LastComputedWorldSpaceLegPos = this.LA.RootToWorldSpace(this.computedPosLocal);
				return this.computedPosLocal;
			}

			// Token: 0x060085DF RID: 34271 RVA: 0x002F33E8 File Offset: 0x002F15E8
			internal Quaternion FootRedirectSmoother(Quaternion target)
			{
				this._footRedirCache = Quaternion.Lerp(this._footRedirCache, target, this.parent._calc_deltaSpeedSlow);
				return this._footRedirCache;
			}

			// Token: 0x04007F15 RID: 32533
			private LAM_DirectionalMovement parent;

			// Token: 0x04007F16 RID: 32534
			private LegsAnimator.Leg leg;

			// Token: 0x04007F17 RID: 32535
			internal LAM_DirectionalMovement.LegRedirectHelper oppositeHelper;

			// Token: 0x04007F19 RID: 32537
			private Vector3 computedPosLocal = Vector3.zero;

			// Token: 0x04007F1A RID: 32538
			private Quaternion _footRedirCache = Quaternion.identity;
		}
	}
}
