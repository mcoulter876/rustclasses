using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FSpine
{
	// Token: 0x020016FF RID: 5887
	[DefaultExecutionOrder(-11)]
	[AddComponentMenu("FImpossible Creations/Spine Animator 2")]
	public class FSpineAnimator : MonoBehaviour, IDropHandler, IEventSystemHandler, global::IFHierarchyIcon, IClientComponent
	{
		// Token: 0x06008793 RID: 34707 RVA: 0x003009B4 File Offset: 0x002FEBB4
		private void OnEnable()
		{
			FSpineAnimator.components.TryAdd(this);
		}

		// Token: 0x06008794 RID: 34708 RVA: 0x003009C4 File Offset: 0x002FEBC4
		private void OnDisable()
		{
			FSpineAnimator.components.Remove(this);
		}

		// Token: 0x06008795 RID: 34709 RVA: 0x003009D4 File Offset: 0x002FEBD4
		public static void TickAll()
		{
			for (int i = FSpineAnimator.components.Count - 1; i >= 0; i--)
			{
				FSpineAnimator fspineAnimator = FSpineAnimator.components[i];
				if (fspineAnimator.IsUnityNull<FSpineAnimator>())
				{
					FSpineAnimator.components.RemoveAt(i);
				}
				else
				{
					fspineAnimator.Tick();
				}
			}
		}

		// Token: 0x06008796 RID: 34710 RVA: 0x00300A20 File Offset: 0x002FEC20
		public static void LateTickAll()
		{
			for (int i = FSpineAnimator.components.Count - 1; i >= 0; i--)
			{
				FSpineAnimator fspineAnimator = FSpineAnimator.components[i];
				if (fspineAnimator.IsUnityNull<FSpineAnimator>())
				{
					FSpineAnimator.components.RemoveAt(i);
				}
				else
				{
					fspineAnimator.LateTick();
				}
			}
		}

		// Token: 0x06008797 RID: 34711 RVA: 0x00300A6C File Offset: 0x002FEC6C
		public static void FixedTickAll()
		{
			for (int i = FSpineAnimator.components.Count - 1; i >= 0; i--)
			{
				FSpineAnimator fspineAnimator = FSpineAnimator.components[i];
				if (fspineAnimator.IsUnityNull<FSpineAnimator>())
				{
					FSpineAnimator.components.RemoveAt(i);
				}
				else
				{
					fspineAnimator.FixedTick();
				}
			}
		}

		// Token: 0x06008798 RID: 34712 RVA: 0x00300AB8 File Offset: 0x002FECB8
		private void RemovePivotOffset()
		{
			if (!Application.isPlaying && this.mainPivotOffsetTransform)
			{
				this.RestoreBasePivotChildren();
			}
		}

		// Token: 0x06008799 RID: 34713 RVA: 0x00300AD4 File Offset: 0x002FECD4
		public void UpdatePivotOffsetState()
		{
			if (this.SpineBones.Count <= 1)
			{
				return;
			}
			if (this.MainPivotOffset == Vector3.zero)
			{
				if (this.mainPivotOffsetTransform && this.mainPivotOffsetTransform.childCount > 0)
				{
					this.mainPivotOffsetTransform.localPosition = this.MainPivotOffset;
					this.RestoreBasePivotChildren();
					return;
				}
			}
			else
			{
				if (!this.mainPivotOffsetTransform)
				{
					this.mainPivotOffsetTransform = new GameObject("Main Pivot Offset-Spine Animator-" + base.name).transform;
					this.mainPivotOffsetTransform.SetParent(this.GetBaseTransform(), false);
					this.mainPivotOffsetTransform.localPosition = Vector3.zero;
					this.mainPivotOffsetTransform.localRotation = Quaternion.identity;
					this.mainPivotOffsetTransform.localScale = Vector3.one;
				}
				if (this.mainPivotOffsetTransform.childCount == 0)
				{
					for (int i = this.GetBaseTransform().childCount - 1; i >= 0; i--)
					{
						if (!(this.GetBaseTransform().GetChild(i) == this.mainPivotOffsetTransform))
						{
							this.GetBaseTransform().GetChild(i).SetParent(this.mainPivotOffsetTransform, true);
						}
					}
				}
				this.mainPivotOffsetTransform.localPosition = this.MainPivotOffset;
			}
		}

		// Token: 0x0600879A RID: 34714 RVA: 0x00300C14 File Offset: 0x002FEE14
		private void RestoreBasePivotChildren()
		{
			if (this._editor_isQuitting)
			{
				return;
			}
			for (int i = this.mainPivotOffsetTransform.childCount - 1; i >= 0; i--)
			{
				this.mainPivotOffsetTransform.GetChild(i).SetParent(this.mainPivotOffsetTransform.parent, true);
			}
		}

		// Token: 0x0600879B RID: 34715 RVA: 0x00300C60 File Offset: 0x002FEE60
		private void PreMotionBoneOffsets()
		{
			if (!this.UseCorrections)
			{
				return;
			}
			if (this.ManualAffectChain)
			{
				if (!this.callSpineReposeCalculations)
				{
					return;
				}
				this.PreMotionNoHead();
				this.PreMotionHead();
			}
		}

		// Token: 0x0600879C RID: 34716 RVA: 0x00300C88 File Offset: 0x002FEE88
		private void PreMotionNoHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				for (int i = 1 - this.chainIndexOffset; i < this.SpineBones.Count - this.chainIndexOffset; i++)
				{
					this.SegmentPreOffsetWithPivot(i);
				}
				return;
			}
			for (int j = 1 - this.chainIndexOffset; j < this.SpineBones.Count - this.chainIndexOffset; j++)
			{
				this.SegmentPreOffset(j);
			}
		}

		// Token: 0x0600879D RID: 34717 RVA: 0x00300D00 File Offset: 0x002FEF00
		private void PreMotionHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				this.SegmentPreOffsetWithPivot(this.leadingBoneIndex);
				return;
			}
			this.SegmentPreOffset(this.leadingBoneIndex);
		}

		// Token: 0x0600879E RID: 34718 RVA: 0x00300D30 File Offset: 0x002FEF30
		private void SegmentPreOffset(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].transform.position += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].transform.rotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x0600879F RID: 34719 RVA: 0x00300DD4 File Offset: 0x002FEFD4
		private void SegmentPreOffsetWithPivot(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].transform.position += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].transform.position += this.SpineBones[i].ProceduralRotation * (this.SegmentsPivotOffset * (this.SpineBones[i].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.z));
			this.SpineBones[i].transform.rotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x060087A0 RID: 34720 RVA: 0x00300EE4 File Offset: 0x002FF0E4
		private void PostMotionBoneOffsets()
		{
			if (!this.UseCorrections)
			{
				return;
			}
			if (!this.ManualAffectChain)
			{
				this.PostMotionHead();
				this.PostMotionNoHead();
			}
		}

		// Token: 0x060087A1 RID: 34721 RVA: 0x00300F04 File Offset: 0x002FF104
		private void PostMotionNoHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				for (int i = 1 - this.chainIndexOffset; i < this.SpineBones.Count - this.chainIndexOffset; i++)
				{
					this.SegmentPostOffsetWithPivot(i);
				}
				return;
			}
			for (int j = 1 - this.chainIndexOffset; j < this.SpineBones.Count - this.chainIndexOffset; j++)
			{
				this.SegmentPostOffset(j);
			}
		}

		// Token: 0x060087A2 RID: 34722 RVA: 0x00300F7C File Offset: 0x002FF17C
		private void PostMotionHead()
		{
			if (this.SegmentsPivotOffset.sqrMagnitude != 0f)
			{
				this.SegmentPostOffsetWithPivot(this.leadingBoneIndex);
				return;
			}
			this.SegmentPostOffset(this.leadingBoneIndex);
		}

		// Token: 0x060087A3 RID: 34723 RVA: 0x00300FAC File Offset: 0x002FF1AC
		private void SegmentPostOffset(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].FinalPosition += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].FinalRotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x060087A4 RID: 34724 RVA: 0x00301048 File Offset: 0x002FF248
		private void SegmentPostOffsetWithPivot(int i)
		{
			if (this.SpineBones[i].ManualPosOffset.sqrMagnitude != 0f)
			{
				this.SpineBones[i].FinalPosition += this.SpineBones[i].ProceduralRotation * this.SpineBones[i].ManualPosOffset;
			}
			this.SpineBones[i].FinalPosition += this.SpineBones[i].ProceduralRotation * (this.SegmentsPivotOffset * (this.SpineBones[i].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.z));
			this.SpineBones[i].FinalRotation *= this.SpineBones[i].ManualRotOffset;
		}

		// Token: 0x060087A5 RID: 34725 RVA: 0x00301148 File Offset: 0x002FF348
		private void BeginPhysicsUpdate()
		{
			this.gravityScale = this.GravityPower * this.delta;
			if (!this.UseCollisions)
			{
				return;
			}
			if (!this.collisionInitialized)
			{
				this.InitColliders();
			}
			else
			{
				this.RefreshCollidersDataList();
			}
			this.CollidersDataToCheck.Clear();
			for (int i = 0; i < this.IncludedCollidersData.Count; i++)
			{
				if (this.IncludedCollidersData[i].Collider == null)
				{
					this.forceRefreshCollidersData = true;
					return;
				}
				if (this.IncludedCollidersData[i].Collider.gameObject.activeInHierarchy)
				{
					this.IncludedCollidersData[i].RefreshColliderData();
					this.CollidersDataToCheck.Add(this.IncludedCollidersData[i]);
				}
			}
		}

		// Token: 0x060087A6 RID: 34726 RVA: 0x00301214 File Offset: 0x002FF414
		public void RefreshCollidersDataList()
		{
			if (this.IncludedColliders.Count != this.IncludedCollidersData.Count || this.forceRefreshCollidersData)
			{
				this.IncludedCollidersData.Clear();
				for (int i = this.IncludedColliders.Count - 1; i >= 0; i--)
				{
					if (this.IncludedColliders[i] == null)
					{
						this.IncludedColliders.RemoveAt(i);
					}
					else
					{
						FImp_ColliderData_Base colliderDataFor = FImp_ColliderData_Base.GetColliderDataFor(this.IncludedColliders[i]);
						this.IncludedCollidersData.Add(colliderDataFor);
					}
				}
				this.forceRefreshCollidersData = false;
			}
		}

		// Token: 0x060087A7 RID: 34727 RVA: 0x003012AC File Offset: 0x002FF4AC
		private float GetColliderSphereRadiusFor(int i)
		{
			int index = i - 1;
			if (this.LastBoneLeading)
			{
				if (i == this.SpineBones.Count - 1)
				{
					return 0f;
				}
				index = i + 1;
			}
			else if (i == 0)
			{
				return 0f;
			}
			float a = 1f;
			if (this.SpineBones.Count > 1)
			{
				a = Vector3.Distance(this.SpineBones[1].transform.position, this.SpineBones[0].transform.position);
			}
			float num = Mathf.Lerp(a, (this.SpineBones[i].transform.position - this.SpineBones[index].transform.position).magnitude * 0.5f, this.DifferenceScaleFactor);
			float num2 = (float)(this.SpineBones.Count - 1);
			if (num2 <= 0f)
			{
				num2 = 1f;
			}
			float num3 = 1f / num2;
			return 0.5f * num * this.CollidersScaleMul * this.CollidersScale.Evaluate(num3 * (float)i);
		}

		// Token: 0x060087A8 RID: 34728 RVA: 0x003013C4 File Offset: 0x002FF5C4
		public void AddCollider(Collider collider)
		{
			if (this.IncludedColliders.Contains(collider))
			{
				return;
			}
			this.IncludedColliders.Add(collider);
		}

		// Token: 0x060087A9 RID: 34729 RVA: 0x003013E4 File Offset: 0x002FF5E4
		private void InitColliders()
		{
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				this.SpineBones[i].CollisionRadius = this.GetColliderSphereRadiusFor(i);
			}
			this.IncludedCollidersData = new List<FImp_ColliderData_Base>();
			this.RefreshCollidersDataList();
			this.collisionInitialized = true;
		}

		// Token: 0x060087AA RID: 34730 RVA: 0x00301438 File Offset: 0x002FF638
		public void CheckForColliderDuplicates()
		{
			for (int i = 0; i < this.IncludedColliders.Count; i++)
			{
				Collider col = this.IncludedColliders[i];
				if (this.IncludedColliders.Count((Collider o) => o == col) > 1)
				{
					this.IncludedColliders.RemoveAll((Collider o) => o == col);
					this.IncludedColliders.Add(col);
				}
			}
		}

		// Token: 0x060087AB RID: 34731 RVA: 0x003014B8 File Offset: 0x002FF6B8
		public void PushIfSegmentInsideCollider(FSpineAnimator.SpineBone bone, ref Vector3 targetPoint)
		{
			Vector3 pointOffset;
			if (this.UseTruePosition)
			{
				Vector3 b = targetPoint;
				pointOffset = bone.FinalPosition - b + bone.transform.TransformVector(bone.ColliderOffset + this.OffsetAllColliders);
			}
			else
			{
				pointOffset = bone.transform.TransformVector(bone.ColliderOffset + this.OffsetAllColliders);
			}
			if (!this.DetailedCollision)
			{
				for (int i = 0; i < this.CollidersDataToCheck.Count; i++)
				{
					if (this.CollidersDataToCheck[i].PushIfInside(ref targetPoint, bone.GetCollisionRadiusScaled(), pointOffset))
					{
						return;
					}
				}
				return;
			}
			for (int j = 0; j < this.CollidersDataToCheck.Count; j++)
			{
				this.CollidersDataToCheck[j].PushIfInside(ref targetPoint, bone.GetCollisionRadiusScaled(), pointOffset);
			}
		}

		// Token: 0x060087AC RID: 34732 RVA: 0x0030158C File Offset: 0x002FF78C
		private void CalculateBonesCoordinates()
		{
			if (this.LastBoneLeading)
			{
				for (int i = this.SpineBones.Count - 2; i >= 0; i--)
				{
					this.CalculateTargetBoneRotation(i);
					this.CalculateTargetBonePosition(i);
					this.SpineBones[i].CalculateDifferencePose(this.ModelUpAxis, this.ModelRightAxis);
					this.SpineBones[i].ApplyDifferencePose();
				}
				return;
			}
			for (int j = 1; j < this.SpineBones.Count; j++)
			{
				this.CalculateTargetBoneRotation(j);
				this.CalculateTargetBonePosition(j);
				this.SpineBones[j].CalculateDifferencePose(this.ModelUpAxis, this.ModelRightAxis);
				this.SpineBones[j].ApplyDifferencePose();
			}
		}

		// Token: 0x060087AD RID: 34733 RVA: 0x00301648 File Offset: 0x002FF848
		private void CalculateTargetBonePosition(int index)
		{
			FSpineAnimator.SpineBone spineBone = this.SpineBones[index - this.chainIndexDirection];
			FSpineAnimator.SpineBone spineBone2 = this.SpineBones[index];
			Vector3 vector = spineBone.ProceduralPosition - spineBone2.ProceduralRotation * this.ModelForwardAxisScaled * (spineBone2.BoneLength * this.DistancesMultiplier);
			if (spineBone2.Collide)
			{
				vector += this.gravityScale;
			}
			if (this.Springiness > 0f && !this.LastBoneLeading)
			{
				Vector3 a = spineBone2.ProceduralPosition - spineBone2.PreviousPosition;
				Vector3 vector2 = spineBone2.ProceduralPosition;
				spineBone2.PreviousPosition = spineBone2.ProceduralPosition;
				vector2 += a * (1f - Mathf.Lerp(0.05f, 0.25f, this.Springiness));
				float magnitude = (spineBone.ProceduralPosition - vector2).magnitude;
				Matrix4x4 localToWorldMatrix = spineBone.transform.localToWorldMatrix;
				localToWorldMatrix.SetColumn(3, spineBone.ProceduralPosition);
				Vector3 a2 = localToWorldMatrix.MultiplyPoint3x4(spineBone2.transform.localPosition);
				Vector3 a3 = a2 - vector2;
				vector2 += a3 * Mathf.Lerp(0.05f, 0.2f, this.Springiness);
				a3 = a2 - vector2;
				float magnitude2 = a3.magnitude;
				float num = magnitude * (1f - Mathf.Lerp(0f, 0.2f, this.Springiness)) * 2f;
				if (magnitude2 > num)
				{
					vector2 += a3 * ((magnitude2 - num) / magnitude2);
				}
				if (this.MaxStretching < 1f)
				{
					float num2 = Vector3.Distance(spineBone2.ProceduralPosition, vector2);
					if (num2 > 0f)
					{
						float num3 = spineBone2.BoneLength * 4f * this.MaxStretching;
						if (num2 > num3)
						{
							vector2 = Vector3.Lerp(vector2, vector, Mathf.InverseLerp(num2, 0f, num3));
						}
					}
				}
				vector = Vector3.Lerp(vector, vector2, Mathf.Lerp(0.3f, 0.9f, this.Springiness));
			}
			if (this.PosSmoother > 0f && this.MaxStretching < 1f)
			{
				float num4 = Vector3.Distance(spineBone2.ProceduralPosition, vector);
				if (num4 > 0f)
				{
					float num5 = spineBone2.BoneLength * 4f * this.MaxStretching;
					if (num4 > num5)
					{
						spineBone2.ProceduralPosition = Vector3.Lerp(spineBone2.ProceduralPosition, vector, Mathf.InverseLerp(num4, 0f, num5));
					}
				}
			}
			if (this.UseCollisions && spineBone2.Collide)
			{
				this.PushIfSegmentInsideCollider(spineBone2, ref vector);
			}
			if (this.PosSmoother == 0f)
			{
				spineBone2.ProceduralPosition = vector;
				return;
			}
			spineBone2.ProceduralPosition = Vector3.LerpUnclamped(spineBone2.ProceduralPosition, vector, Mathf.LerpUnclamped(1f, this.unifiedDelta, this.PosSmoother));
		}

		// Token: 0x060087AE RID: 34734 RVA: 0x00301928 File Offset: 0x002FFB28
		private void CalculateTargetBoneRotation(int index)
		{
			FSpineAnimator.SpineBone spineBone = this.SpineBones[index - this.chainIndexDirection];
			FSpineAnimator.SpineBone spineBone2 = this.SpineBones[index];
			Quaternion b;
			if (this.Slithery >= 1f)
			{
				b = spineBone.ProceduralRotation;
			}
			else if (this.Slithery > 0f)
			{
				b = Quaternion.LerpUnclamped(spineBone2.ReferenceRotation, spineBone.ProceduralRotation, this.Slithery);
			}
			else
			{
				b = spineBone2.ReferenceRotation;
			}
			Vector3 vector = spineBone.ProceduralPosition - spineBone2.ProceduralPosition;
			if (vector == Vector3.zero)
			{
				vector = spineBone2.transform.rotation * spineBone2.DefaultForward;
			}
			if (this.RotationsFade != Vector2.one)
			{
				vector.x *= this.RotationsFade.x;
				vector.z *= this.RotationsFade.x;
				vector.y *= this.RotationsFade.y;
			}
			Quaternion quaternion = Quaternion.LookRotation(vector, spineBone.ProceduralRotation * this.ModelUpAxis);
			quaternion = Quaternion.Euler(0f, (Quaternion.Inverse(base.transform.rotation) * quaternion).eulerAngles.y, 0f);
			quaternion = base.transform.rotation * quaternion;
			if (this.AngleLimit < 91f)
			{
				float num = Quaternion.Angle(quaternion, b);
				if (num > this.AngleLimit)
				{
					float t = Mathf.InverseLerp(0f, num, num - this.AngleLimit);
					Quaternion b2 = Quaternion.LerpUnclamped(quaternion, b, t);
					float num2 = Mathf.Min(1f, num / (this.AngleLimit / 0.75f));
					num2 = Mathf.Sqrt(Mathf.Pow(num2, 4f)) * num2;
					if (this.LimitSmoother == 0f)
					{
						quaternion = Quaternion.LerpUnclamped(quaternion, b2, num2);
					}
					else
					{
						quaternion = Quaternion.LerpUnclamped(quaternion, b2, this.unifiedDelta * (1f - this.LimitSmoother) * 50f * num2);
					}
				}
			}
			if (this.GoBackSpeed <= 0f)
			{
				if (this.StraightenSpeed > 0f)
				{
					float num3 = (spineBone2.ReferencePosition - spineBone2.PreviousReferencePosition).magnitude / spineBone2.GetUnscalledBoneLength();
					if (num3 > 0.5f)
					{
						num3 = 0.5f;
					}
					float b3 = num3 * (1f + this.StraightenSpeed / 5f);
					spineBone2.StraightenFactor = Mathf.Lerp(spineBone2.StraightenFactor, b3, this.unifiedDelta * (7f + this.StraightenSpeed));
					if (num3 > 0.0001f)
					{
						quaternion = Quaternion.Lerp(quaternion, b, this.unifiedDelta * spineBone2.StraightenFactor * (this.StraightenSpeed + 5f) * (this.TurboStraighten ? 6f : 1f));
					}
				}
			}
			else
			{
				float num4 = 0f;
				if (this.StraightenSpeed > 0f)
				{
					if (this.previousPos != this.RoundPosDiff(this.SpineBones[this.leadingBoneIndex].ProceduralPosition, 1))
					{
						spineBone2.TargetStraightenFactor = 1f;
					}
					else if (spineBone2.TargetStraightenFactor > 0f)
					{
						spineBone2.TargetStraightenFactor -= this.delta * (5f + this.StraightenSpeed);
					}
					spineBone2.StraightenFactor = Mathf.Lerp(spineBone2.StraightenFactor, spineBone2.TargetStraightenFactor, this.unifiedDelta * (1f + this.StraightenSpeed));
					if (spineBone2.StraightenFactor > 0.025f)
					{
						num4 = spineBone2.StraightenFactor * this.StraightenSpeed * (this.TurboStraighten ? 6f : 1f);
					}
				}
				quaternion = Quaternion.Lerp(quaternion, b, this.unifiedDelta * (Mathf.Lerp(0f, 55f, this.GoBackSpeed) + num4));
			}
			if (this.RotSmoother == 0f)
			{
				spineBone2.ProceduralRotation = quaternion;
				return;
			}
			spineBone2.ProceduralRotation = Quaternion.LerpUnclamped(spineBone2.ProceduralRotation, quaternion, Mathf.LerpUnclamped(0f, Mathf.LerpUnclamped(1f, this.unifiedDelta, this.RotSmoother), this.MotionInfluence));
		}

		// Token: 0x060087AF RID: 34735 RVA: 0x00301D68 File Offset: 0x002FFF68
		private void UpdateChainIndexHelperVariables()
		{
			if (this.chainReverseFlag != this.LastBoneLeading)
			{
				this.chainReverseFlag = this.LastBoneLeading;
				if (this.LastBoneLeading)
				{
					this.leadingBoneIndex = this.SpineBones.Count - 1;
					this.chainIndexDirection = -1;
					this.chainIndexOffset = 1;
					this.headBone = this.backHead;
				}
				else
				{
					this.leadingBoneIndex = 0;
					this.chainIndexDirection = 1;
					this.chainIndexOffset = 0;
					this.headBone = this.frontHead;
				}
				if (this.LastBoneLeading)
				{
					for (int i = 0; i < this.SpineBones.Count; i++)
					{
						this.SpineBones[i].SetDistanceForFrameBackward();
					}
					return;
				}
				for (int j = 0; j < this.SpineBones.Count; j++)
				{
					this.SpineBones[j].SetDistanceForFrameForward();
				}
			}
		}

		// Token: 0x060087B0 RID: 34736 RVA: 0x00301E44 File Offset: 0x00300044
		private void RefreshReferencePose()
		{
			if (this.HeadAnchor && !this.AnimateAnchor)
			{
				this.SpineBones[this.leadingBoneIndex].transform.localRotation = this.SpineBones[this.leadingBoneIndex].InitialLocalRotation;
			}
			if (this.LastBoneLeading)
			{
				this.headBone.SetCoordsForFrameBackward();
				if (!this.HeadAnchor)
				{
					this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.SnapshotPosition);
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.BaseTransform.rotation;
				}
				else
				{
					this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.transform.position);
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.BaseTransform.rotation;
				}
				if (this.LeadBoneRotationOffset.sqrMagnitude != 0f && this.LeadBoneOffsetReference)
				{
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= Quaternion.Euler(this.LeadBoneRotationOffset);
				}
				if (this.ReverseForward)
				{
					this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= this.Rotate180;
				}
				for (int i = this.SpineBones.Count - 2; i >= 0; i--)
				{
					this.SpineBones[i].ReferenceRotation = this.SpineBones[i + 1].ReferenceRotation;
					this.SpineBones[i].UpdateReferencePosition(this.SpineBones[i + 1].ReferencePosition - this.SpineBones[i].ReferenceRotation * this.ModelForwardAxis * (this.SpineBones[i].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.x));
				}
				return;
			}
			this.headBone.SetCoordsForFrameForward();
			if (!this.HeadAnchor)
			{
				this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.SnapshotPosition);
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.BaseTransform.rotation;
			}
			else
			{
				this.SpineBones[this.leadingBoneIndex].UpdateReferencePosition(this.headBone.transform.position);
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation = this.headBone.GetLocalRotationDiff();
			}
			if (this.LeadBoneRotationOffset.sqrMagnitude != 0f && this.LeadBoneOffsetReference)
			{
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= Quaternion.Euler(this.LeadBoneRotationOffset);
			}
			if (this.ReverseForward)
			{
				this.SpineBones[this.leadingBoneIndex].ReferenceRotation *= this.Rotate180;
			}
			for (int j = 1; j < this.SpineBones.Count; j++)
			{
				this.SpineBones[j].ReferenceRotation = this.SpineBones[j - 1].ReferenceRotation;
				this.SpineBones[j].UpdateReferencePosition(this.SpineBones[j - 1].ReferencePosition - this.SpineBones[j].ReferenceRotation * this.ModelForwardAxis * (this.SpineBones[j].BoneLength * this.DistancesMultiplier * this.BaseTransform.lossyScale.x));
			}
		}

		// Token: 0x060087B1 RID: 34737 RVA: 0x0030223C File Offset: 0x0030043C
		private void ReposeSpine()
		{
			this.UpdateChainIndexHelperVariables();
			this.RefreshReferencePose();
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				this.SpineBones[i].ProceduralPosition = this.SpineBones[i].ReferencePosition;
				this.SpineBones[i].ProceduralRotation = this.SpineBones[i].ReferenceRotation;
				this.SpineBones[i].PreviousPosition = this.SpineBones[i].ReferencePosition;
				this.SpineBones[i].FinalPosition = this.SpineBones[i].ReferencePosition;
				this.SpineBones[i].FinalRotation = this.SpineBones[i].ReferenceRotation;
			}
		}

		// Token: 0x060087B2 RID: 34738 RVA: 0x0030231C File Offset: 0x0030051C
		private void BeginBaseBonesUpdate()
		{
			if (this.HeadAnchor != null)
			{
				this.SpineBones[this.leadingBoneIndex].ProceduralRotation = this.headBone.GetLocalRotationDiff();
				this.SpineBones[this.leadingBoneIndex].ProceduralPosition = this.SpineBones[this.leadingBoneIndex].transform.position;
			}
			else
			{
				this.SpineBones[this.leadingBoneIndex].ProceduralPosition = this.SpineBones[this.leadingBoneIndex].ReferencePosition;
				this.SpineBones[this.leadingBoneIndex].ProceduralRotation = this.SpineBones[this.leadingBoneIndex].ReferenceRotation;
			}
			if (this.LeadBoneRotationOffset.sqrMagnitude != 0f && !this.LeadBoneOffsetReference)
			{
				this.SpineBones[this.leadingBoneIndex].ProceduralRotation *= Quaternion.Euler(this.LeadBoneRotationOffset);
			}
			this.SpineBones[this.leadingBoneIndex].CalculateDifferencePose(this.ModelUpAxis, this.ModelRightAxis);
			this.SpineBones[this.leadingBoneIndex].ApplyDifferencePose();
		}

		// Token: 0x060087B3 RID: 34739 RVA: 0x00302464 File Offset: 0x00300664
		private IEnumerator LateFixed()
		{
			WaitForFixedUpdate fixedWait = UnityEngine.CoroutineEx.waitForFixedUpdate;
			this.lateFixedIsRunning = true;
			do
			{
				yield return fixedWait;
				this.PreCalibrateBones();
				this.fixedAllow = true;
			}
			while (this.lateFixedIsRunning);
			yield break;
		}

		// Token: 0x060087B4 RID: 34740 RVA: 0x00302474 File Offset: 0x00300674
		public void OnDestroy()
		{
			this.RemovePivotOffset();
		}

		// Token: 0x060087B5 RID: 34741 RVA: 0x0030247C File Offset: 0x0030067C
		private void OnValidate()
		{
			if (!this._CheckedPivot)
			{
				if (this.MainPivotOffset != Vector3.zero)
				{
					this.PivotOffsetOnStart = false;
				}
				this._CheckedPivot = true;
			}
			if (this.SpineBones == null)
			{
				this.SpineBones = new List<FSpineAnimator.SpineBone>();
			}
			if (!this.PivotOffsetOnStart)
			{
				this.UpdatePivotOffsetState();
			}
			if (this.UseCollisions)
			{
				this.CheckForColliderDuplicates();
			}
			if (this.UpdateRate < 0f)
			{
				this.UpdateRate = 0f;
			}
			this.ModelRightAxis = Vector3.Cross(this.ModelForwardAxis, this.ModelUpAxis);
		}

		// Token: 0x060087B6 RID: 34742 RVA: 0x00302510 File Offset: 0x00300710
		public void AddConnector(FSpineBoneConnector connector)
		{
			if (this.connectors == null)
			{
				this.connectors = new List<FSpineBoneConnector>();
			}
			if (!this.connectors.Contains(connector))
			{
				this.connectors.Add(connector);
			}
		}

		// Token: 0x060087B7 RID: 34743 RVA: 0x00302540 File Offset: 0x00300740
		public void Init()
		{
			if (this.SpineBones.Count == 0)
			{
				if (this.SpineTransforms.Count <= 2)
				{
					Debug.Log("[SPINE ANIMATOR] could not initialize Spine Animator inside '" + base.name + "' because there are no bones to animate!");
					return;
				}
				this.CreateSpineChain(this.SpineTransforms[0], this.SpineTransforms[this.SpineTransforms.Count - 1]);
				Debug.Log("[SPINE ANIMATOR] Auto Bone Conversion from old version of Spine Animator! Please select your objects with Spine Animator to pre-convert it instead of automatically doing it when game Starts! (" + base.name + ")");
			}
			if (this.initialized)
			{
				Debug.Log("[Spine Animator] " + base.name + " is already initialized!");
				return;
			}
			if (this.BaseTransform == null)
			{
				this.BaseTransform = this.FindBaseTransform();
			}
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				Vector3 b;
				if (i == this.SpineBones.Count - 1)
				{
					if (this.SpineBones[i].transform.childCount > 0)
					{
						b = this.SpineBones[i].transform.GetChild(0).position;
					}
					else
					{
						b = this.SpineBones[i - 1].transform.position + (this.SpineBones[i - 1].transform.position - this.SpineBones[i].transform.position);
					}
				}
				else
				{
					b = this.SpineBones[i + 1].transform.position;
				}
				if (Vector3.Distance(this.SpineBones[i].transform.position, b) < 0.01f)
				{
					float magnitude = (this.SpineBones[this.SpineBones.Count - 1].transform.position - this.SpineBones[this.SpineBones.Count - 2].transform.parent.position).magnitude;
					Vector3 direction = this.SpineBones[i].transform.position - this.BaseTransform.position;
					Vector3 vector = this.BaseTransform.InverseTransformDirection(direction);
					vector.y = 0f;
					vector.Normalize();
					this.SpineBones[i + 1].DefaultForward = vector;
					this.SpineBones[i + 1].transform.position = this.SpineBones[i + 1].transform.position + this.BaseTransform.TransformDirection(vector) * magnitude * -0.125f;
				}
			}
			this.referenceDistance = 0f;
			for (int j = 0; j < this.SpineBones.Count; j++)
			{
				this.SpineBones[j].PrepareBone(this.BaseTransform, this.SpineBones, j);
				this.referenceDistance += this.SpineBones[j].BoneLength;
			}
			this.referenceDistance /= (float)this.SpineBones.Count;
			this.frontHead = new FSpineAnimator.HeadBone(this.SpineBones[0].transform);
			this.frontHead.PrepareBone(this.BaseTransform, this.SpineBones, 0);
			this.backHead = new FSpineAnimator.HeadBone(this.SpineBones[this.SpineBones.Count - 1].transform);
			this.backHead.PrepareBone(this.BaseTransform, this.SpineBones, this.SpineBones.Count - 1);
			if (this.LastBoneLeading)
			{
				this.headBone = this.backHead;
			}
			else
			{
				this.headBone = this.frontHead;
			}
			this.CollidersDataToCheck = new List<FImp_ColliderData_Base>();
			this.chainReverseFlag = !this.LastBoneLeading;
			this.UpdateChainIndexHelperVariables();
			this.ReposeSpine();
			this.initialized = true;
		}

		// Token: 0x060087B8 RID: 34744 RVA: 0x00302954 File Offset: 0x00300B54
		public void CreateSpineChain(Transform start, Transform end)
		{
			if (start == null || end == null)
			{
				Debug.Log("[SPINE ANIMATOR] Can't create spine chain if one of the bones is null!");
				return;
			}
			List<Transform> list = new List<Transform>();
			Transform transform = end;
			while (transform != null && !(transform == start))
			{
				list.Add(transform);
				transform = transform.parent;
			}
			if (transform == null)
			{
				Debug.Log(string.Concat(new string[]
				{
					"[SPINE ANIMATOR] '",
					start.name,
					"' is not child of '",
					end.name,
					"' !"
				}));
				return;
			}
			list.Add(start);
			list.Reverse();
			this.SpineBones = new List<FSpineAnimator.SpineBone>();
			for (int i = 0; i < list.Count; i++)
			{
				FSpineAnimator.SpineBone item = new FSpineAnimator.SpineBone(list[i]);
				this.SpineBones.Add(item);
			}
		}

		// Token: 0x060087B9 RID: 34745 RVA: 0x00302A30 File Offset: 0x00300C30
		private void PreCalibrateBones()
		{
			for (int i = 0; i < this.SpineBones.Count; i++)
			{
				this.SpineBones[i].transform.localPosition = this.SpineBones[i].InitialLocalPosition;
				this.SpineBones[i].transform.localRotation = this.SpineBones[i].InitialLocalRotation;
			}
			if (this.BonesFixers.Count > 0)
			{
				for (int j = 0; j < this.BonesFixers.Count; j++)
				{
					this.BonesFixers[j].Calibration();
				}
			}
		}

		// Token: 0x060087BA RID: 34746 RVA: 0x00302AD8 File Offset: 0x00300CD8
		private void CalibrateBones()
		{
			if (this.BonesFixers.Count > 0)
			{
				for (int i = 0; i < this.BonesFixers.Count; i++)
				{
					this.BonesFixers[i].UpdateOnAnimator();
				}
			}
			if (this.connectors != null)
			{
				for (int j = 0; j < this.connectors.Count; j++)
				{
					this.connectors[j].RememberAnimatorState();
				}
			}
			this.ModelForwardAxisScaled = Vector3.Scale(this.ModelForwardAxis, this.BaseTransform.localScale);
			this.ModelUpAxisScaled = Vector3.Scale(this.ModelUpAxis, this.BaseTransform.localScale);
		}

		// Token: 0x060087BB RID: 34747 RVA: 0x00302B84 File Offset: 0x00300D84
		private void DeltaTimeCalculations()
		{
			switch (this.DeltaType)
			{
			case FSpineAnimator.EFDeltaType.DeltaTime:
				this.delta = Time.deltaTime;
				break;
			case FSpineAnimator.EFDeltaType.SmoothDeltaTime:
				this.delta = Time.smoothDeltaTime;
				break;
			case FSpineAnimator.EFDeltaType.UnscaledDeltaTime:
				this.delta = Time.unscaledDeltaTime;
				break;
			case FSpineAnimator.EFDeltaType.FixedDeltaTime:
				this.delta = Time.fixedDeltaTime;
				break;
			case FSpineAnimator.EFDeltaType.SafeDelta:
				this.delta = Mathf.Lerp(this.delta, this.GetClampedSmoothDelta(), 0.05f);
				break;
			}
			this.unifiedDelta = Mathf.Pow(this.delta, 0.1f) * 0.04f;
		}

		// Token: 0x060087BC RID: 34748 RVA: 0x00302C20 File Offset: 0x00300E20
		private void StableUpdateRateCalculations()
		{
			this.updateLoops = 1;
			float num = 1f / this.UpdateRate;
			this.elapsedDeltaHelper += this.delta;
			this.updateLoops = 0;
			while (this.elapsedDeltaHelper >= num)
			{
				this.elapsedDeltaHelper -= num;
				int num2 = this.updateLoops + 1;
				this.updateLoops = num2;
				if (num2 >= 3)
				{
					this.elapsedDeltaHelper = 0f;
					return;
				}
			}
		}

		// Token: 0x060087BD RID: 34749 RVA: 0x00302C94 File Offset: 0x00300E94
		private void ApplyNewBonesCoordinates()
		{
			if (this.SpineAnimatorAmount >= 1f)
			{
				this.SpineBones[this.leadingBoneIndex].transform.position = this.SpineBones[this.leadingBoneIndex].FinalPosition;
				this.SpineBones[this.leadingBoneIndex].transform.rotation = this.SpineBones[this.leadingBoneIndex].FinalRotation;
				for (int i = 1 - this.chainIndexOffset; i < this.SpineBones.Count - this.chainIndexOffset; i++)
				{
					this.SpineBones[i].transform.position = this.SpineBones[i].FinalPosition;
					this.SpineBones[i].transform.rotation = this.SpineBones[i].FinalRotation;
					this.SpineBones[i].RefreshFinalLocalPose();
				}
				this.SpineBones[this.leadingBoneIndex].RefreshFinalLocalPose();
				return;
			}
			this.SpineBones[this.leadingBoneIndex].transform.position = Vector3.LerpUnclamped(this.SpineBones[this.leadingBoneIndex].transform.position, this.SpineBones[this.leadingBoneIndex].FinalPosition, this.SpineAnimatorAmount * this.SpineBones[this.leadingBoneIndex].MotionWeight);
			this.SpineBones[this.leadingBoneIndex].transform.rotation = Quaternion.LerpUnclamped(this.SpineBones[this.leadingBoneIndex].transform.rotation, this.SpineBones[this.leadingBoneIndex].FinalRotation, this.SpineAnimatorAmount * this.SpineBones[this.leadingBoneIndex].MotionWeight);
			for (int j = 1 - this.chainIndexOffset; j < this.SpineBones.Count - this.chainIndexOffset; j++)
			{
				this.SpineBones[j].transform.position = Vector3.LerpUnclamped(this.SpineBones[j].transform.position, this.SpineBones[j].FinalPosition, this.SpineAnimatorAmount * this.SpineBones[j].MotionWeight);
				this.SpineBones[j].transform.rotation = Quaternion.LerpUnclamped(this.SpineBones[j].transform.rotation, this.SpineBones[j].FinalRotation, this.SpineAnimatorAmount * this.SpineBones[j].MotionWeight);
				this.SpineBones[j].RefreshFinalLocalPose();
			}
			this.SpineBones[this.leadingBoneIndex].RefreshFinalLocalPose();
		}

		// Token: 0x060087BE RID: 34750 RVA: 0x00302F90 File Offset: 0x00301190
		private void EndUpdate()
		{
			this.previousPos = this.SpineBones[this.leadingBoneIndex].ProceduralPosition;
			if (this.connectors != null)
			{
				for (int i = 0; i < this.connectors.Count; i++)
				{
					this.connectors[i].RefreshAnimatorState();
				}
			}
			if (this.BonesFixers.Count > 0)
			{
				for (int j = 0; j < this.BonesFixers.Count; j++)
				{
					this.BonesFixers[j].UpdateAfterProcedural();
				}
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060087BF RID: 34751 RVA: 0x00303020 File Offset: 0x00301220
		public string EditorIconPath
		{
			get
			{
				if (PlayerPrefs.GetInt("AnimsH", 1) == 0)
				{
					return "";
				}
				return "Spine Animator/SpineAnimator_SmallIcon";
			}
		}

		// Token: 0x060087C0 RID: 34752 RVA: 0x0030303C File Offset: 0x0030123C
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x060087C1 RID: 34753 RVA: 0x00303040 File Offset: 0x00301240
		public Transform FindBaseTransform()
		{
			Transform result = base.transform;
			Transform transform = base.transform.parent;
			FSpineAnimator fspineAnimator = null;
			if (transform != null)
			{
				for (int i = 0; i < 32; i++)
				{
					Transform parent = transform.parent;
					fspineAnimator = transform.GetComponent<FSpineAnimator>();
					if (fspineAnimator)
					{
						break;
					}
					transform = parent;
					if (parent == null)
					{
						break;
					}
				}
			}
			if (fspineAnimator != null)
			{
				if (fspineAnimator.BaseTransform != null)
				{
					result = fspineAnimator.BaseTransform;
				}
				else
				{
					result = fspineAnimator.transform;
				}
				if (fspineAnimator.transform != base.transform)
				{
					this.UpdateAsLast = true;
				}
			}
			return result;
		}

		// Token: 0x060087C2 RID: 34754 RVA: 0x003030E0 File Offset: 0x003012E0
		public FSpineAnimator.SpineBone GetLeadingBone()
		{
			if (this.SpineBones == null || this.SpineBones.Count == 0)
			{
				return null;
			}
			if (this.LastBoneLeading)
			{
				return this.SpineBones[this.SpineBones.Count - 1];
			}
			return this.SpineBones[0];
		}

		// Token: 0x060087C3 RID: 34755 RVA: 0x00303134 File Offset: 0x00301334
		public FSpineAnimator.SpineBone GetEndBone()
		{
			if (this.SpineBones == null || this.SpineBones.Count == 0)
			{
				return null;
			}
			if (this.LastBoneLeading)
			{
				return this.SpineBones[0];
			}
			return this.SpineBones[this.SpineBones.Count - 1];
		}

		// Token: 0x060087C4 RID: 34756 RVA: 0x00303188 File Offset: 0x00301388
		public Transform GetHeadBone()
		{
			if (this.SpineBones.Count <= 0)
			{
				return base.transform;
			}
			if (this.LastBoneLeading)
			{
				return this.SpineBones[this.SpineBones.Count - 1].transform;
			}
			return this.SpineBones[0].transform;
		}

		// Token: 0x060087C5 RID: 34757 RVA: 0x003031E4 File Offset: 0x003013E4
		public FSpineAnimator.SpineBone GetLeadBone()
		{
			if (this.LastBoneLeading)
			{
				return this.SpineBones[this.SpineBones.Count - 1];
			}
			return this.SpineBones[0];
		}

		// Token: 0x060087C6 RID: 34758 RVA: 0x00303214 File Offset: 0x00301414
		public Transform GetBaseTransform()
		{
			if (this.BaseTransform == null)
			{
				return base.transform;
			}
			return this.BaseTransform;
		}

		// Token: 0x060087C7 RID: 34759 RVA: 0x00303234 File Offset: 0x00301434
		private Vector3 RoundPosDiff(Vector3 pos, int digits = 1)
		{
			return new Vector3((float)Math.Round((double)pos.x, digits), (float)Math.Round((double)pos.y, digits), (float)Math.Round((double)pos.z, digits));
		}

		// Token: 0x060087C8 RID: 34760 RVA: 0x00303268 File Offset: 0x00301468
		private Vector3 RoundToBiggestValue(Vector3 vec)
		{
			int num = 0;
			if (Mathf.Abs(vec.y) > Mathf.Abs(vec.x))
			{
				num = 1;
				if (Mathf.Abs(vec.z) > Mathf.Abs(vec.y))
				{
					num = 2;
				}
			}
			else if (Mathf.Abs(vec.z) > Mathf.Abs(vec.x))
			{
				num = 2;
			}
			if (num == 0)
			{
				vec = new Vector3(Mathf.Round(vec.x), 0f, 0f);
			}
			else if (num == 1)
			{
				vec = new Vector3(0f, Mathf.Round(vec.y), 0f);
			}
			else
			{
				vec = new Vector3(0f, 0f, Mathf.Round(vec.z));
			}
			return vec;
		}

		// Token: 0x060087C9 RID: 34761 RVA: 0x00303328 File Offset: 0x00301528
		private float GetClampedSmoothDelta()
		{
			return Mathf.Clamp(Time.smoothDeltaTime, 0f, 0.1f);
		}

		// Token: 0x060087CA RID: 34762 RVA: 0x00303340 File Offset: 0x00301540
		public List<Transform> GetOldSpineTransforms()
		{
			return this.SpineTransforms;
		}

		// Token: 0x060087CB RID: 34763 RVA: 0x00303348 File Offset: 0x00301548
		public void ClearOldSpineTransforms()
		{
			if (this.SpineTransforms != null)
			{
				this.SpineTransforms.Clear();
			}
		}

		// Token: 0x060087CC RID: 34764 RVA: 0x00303360 File Offset: 0x00301560
		public void User_ChangeParameter(FSpineAnimator.EParamChange parameter, float to, float transitionDuration, float executionDelay = 0f)
		{
			if (transitionDuration <= 0f && executionDelay <= 0f)
			{
				this.SetValue(parameter, to);
				return;
			}
			base.StartCoroutine(this.IEChangeValue(parameter, to, transitionDuration, executionDelay));
		}

		// Token: 0x060087CD RID: 34765 RVA: 0x00303390 File Offset: 0x00301590
		public void User_ChangeParameterAndRestore(FSpineAnimator.EParamChange parameter, float to, float transitionDuration, float restoreAfter = 0f)
		{
			float value = this.GetValue(parameter);
			base.StartCoroutine(this.IEChangeValue(parameter, to, transitionDuration, 0f));
			base.StartCoroutine(this.IEChangeValue(parameter, value, transitionDuration, transitionDuration + restoreAfter));
		}

		// Token: 0x060087CE RID: 34766 RVA: 0x003033D0 File Offset: 0x003015D0
		public void User_ResetBones()
		{
			this._ResetBones();
		}

		// Token: 0x060087CF RID: 34767 RVA: 0x003033D8 File Offset: 0x003015D8
		private IEnumerator IEChangeValue(FSpineAnimator.EParamChange param, float to, float duration, float executionDelay)
		{
			if (executionDelay > 0f)
			{
				yield return UnityEngine.CoroutineEx.waitForSeconds(executionDelay);
			}
			if (duration > 0f)
			{
				float elapsed = 0f;
				float startVal = this.GetValue(param);
				while (elapsed < duration)
				{
					elapsed += Time.deltaTime;
					float num = elapsed / duration;
					if (num > 1f)
					{
						num = 1f;
					}
					this.SetValue(param, Mathf.LerpUnclamped(startVal, to, num));
					yield return null;
				}
			}
			this.SetValue(param, to);
			yield break;
		}

		// Token: 0x060087D0 RID: 34768 RVA: 0x00303404 File Offset: 0x00301604
		private float GetValue(FSpineAnimator.EParamChange param)
		{
			switch (param)
			{
			case FSpineAnimator.EParamChange.GoBackSpeed:
				return this.GoBackSpeed;
			case FSpineAnimator.EParamChange.SpineAnimatorAmount:
				return this.SpineAnimatorAmount;
			case FSpineAnimator.EParamChange.AngleLimit:
				return this.AngleLimit;
			case FSpineAnimator.EParamChange.StraightenSpeed:
				return this.StraightenSpeed;
			case FSpineAnimator.EParamChange.PositionSmoother:
				return this.PosSmoother;
			case FSpineAnimator.EParamChange.RotationSmoother:
				return this.RotSmoother;
			default:
				return 0f;
			}
		}

		// Token: 0x060087D1 RID: 34769 RVA: 0x00303460 File Offset: 0x00301660
		private void SetValue(FSpineAnimator.EParamChange param, float val)
		{
			switch (param)
			{
			case FSpineAnimator.EParamChange.GoBackSpeed:
				this.GoBackSpeed = val;
				return;
			case FSpineAnimator.EParamChange.SpineAnimatorAmount:
				this.SpineAnimatorAmount = val;
				return;
			case FSpineAnimator.EParamChange.AngleLimit:
				this.AngleLimit = val;
				return;
			case FSpineAnimator.EParamChange.StraightenSpeed:
				this.StraightenSpeed = val;
				return;
			case FSpineAnimator.EParamChange.PositionSmoother:
				this.PosSmoother = val;
				return;
			case FSpineAnimator.EParamChange.RotationSmoother:
				this.RotSmoother = val;
				return;
			default:
				return;
			}
		}

		// Token: 0x060087D2 RID: 34770 RVA: 0x003034BC File Offset: 0x003016BC
		private void _ResetBones()
		{
			if (!this.LastBoneLeading)
			{
				for (int i = this.SpineBones.Count - 1; i >= 0; i--)
				{
					this.SpineBones[i].ProceduralPosition = this.SpineBones[i].ReferencePosition;
					this.SpineBones[i].ProceduralRotation = this.SpineBones[i].ReferenceRotation;
					this.SpineBones[i].PreviousPosition = this.SpineBones[i].ReferencePosition;
					this.SpineBones[i].FinalPosition = this.SpineBones[i].ReferencePosition;
					this.SpineBones[i].FinalRotation = this.SpineBones[i].ReferenceRotation;
				}
			}
			else
			{
				for (int j = 0; j < this.SpineBones.Count; j++)
				{
					this.SpineBones[j].ProceduralPosition = this.SpineBones[j].ReferencePosition;
					this.SpineBones[j].ProceduralRotation = this.SpineBones[j].ReferenceRotation;
					this.SpineBones[j].PreviousPosition = this.SpineBones[j].ReferencePosition;
					this.SpineBones[j].FinalPosition = this.SpineBones[j].ReferencePosition;
					this.SpineBones[j].FinalRotation = this.SpineBones[j].ReferenceRotation;
				}
			}
			float goBackSpeed = this.GoBackSpeed;
			this.GoBackSpeed = 10f;
			this.Tick();
			this.FixedTick();
			this.delta = 0.25f;
			this.LateTick();
			this.GoBackSpeed = goBackSpeed;
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060087D3 RID: 34771 RVA: 0x003036A0 File Offset: 0x003018A0
		// (set) Token: 0x060087D4 RID: 34772 RVA: 0x003036B0 File Offset: 0x003018B0
		[Obsolete("Use SpineAnimatorAmount instead, but remember that it works in reversed way -> SpineAnimatorAmount 1 = BlendToOriginal 0  and  SpineAnimatorAmount 0 = BlendToOriginal 1")]
		public float BlendToOriginal
		{
			get
			{
				return 1f - this.SpineAnimatorAmount;
			}
			set
			{
				this.SpineAnimatorAmount = 1f - value;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060087D5 RID: 34773 RVA: 0x003036C0 File Offset: 0x003018C0
		// (set) Token: 0x060087D6 RID: 34774 RVA: 0x003036C8 File Offset: 0x003018C8
		public bool EndBoneIsHead
		{
			get
			{
				return this.LastBoneLeading;
			}
			set
			{
				this.LastBoneLeading = this.EndBoneIsHead;
			}
		}

		// Token: 0x060087D7 RID: 34775 RVA: 0x003036D8 File Offset: 0x003018D8
		private void Reset()
		{
			this.BaseTransform = this.FindBaseTransform();
			this._CheckedPivot = true;
		}

		// Token: 0x060087D8 RID: 34776 RVA: 0x003036F0 File Offset: 0x003018F0
		private void Start()
		{
			if (this.UpdateAsLast)
			{
				base.enabled = false;
				base.enabled = true;
			}
			if (this.BaseTransform == null)
			{
				this.BaseTransform = base.transform;
			}
			this.initialized = false;
			if (this.PivotOffsetOnStart && this.mainPivotOffsetTransform == null)
			{
				this.UpdatePivotOffsetState();
			}
			if (!this.StartAfterTPose)
			{
				this.Init();
				return;
			}
			this.initAfterTPoseCounter = 0;
		}

		// Token: 0x060087D9 RID: 34777 RVA: 0x00303768 File Offset: 0x00301968
		internal void Tick()
		{
			using (TimeWarning.New("FSpineAnimator:Tick", 0))
			{
				if (!this.initialized)
				{
					if (!this.StartAfterTPose)
					{
						this.updateSpineAnimator = false;
						return;
					}
					if (this.initAfterTPoseCounter <= 5)
					{
						this.initAfterTPoseCounter++;
						this.updateSpineAnimator = false;
						return;
					}
					this.Init();
				}
				if (this.OptimizeWithAnimator != null && !this.OptimizeWithAnimator.enabled)
				{
					this.updateSpineAnimator = false;
				}
				else
				{
					if (this.delta <= Mathf.Epsilon)
					{
						this.updateSpineAnimator = false;
					}
					if (this.SpineBones.Count == 0)
					{
						Debug.LogError("[SPINE ANIMATOR] No spine bones defined in " + base.name + " !");
						this.initialized = false;
						this.updateSpineAnimator = false;
					}
					else
					{
						if (this.BaseTransform == null)
						{
							this.BaseTransform = base.transform;
						}
						this.UpdateChainIndexHelperVariables();
						if (this.SpineAnimatorAmount <= 0.01f)
						{
							this.wasBlendedOut = true;
							this.updateSpineAnimator = false;
						}
						else
						{
							if (this.wasBlendedOut)
							{
								this.ReposeSpine();
								this.wasBlendedOut = false;
							}
							this.updateSpineAnimator = true;
							if (this.AnimatePhysics == FSpineAnimator.EFixedMode.None)
							{
								this.PreCalibrateBones();
								this.callSpineReposeCalculations = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x060087DA RID: 34778 RVA: 0x003038D4 File Offset: 0x00301AD4
		internal void FixedTick()
		{
			using (TimeWarning.New("FSpineAnimator:FixedTick", 0))
			{
				if (this.updateSpineAnimator)
				{
					if (this.AnimatePhysics == FSpineAnimator.EFixedMode.Basic)
					{
						this.PreCalibrateBones();
						this.callSpineReposeCalculations = true;
						this.fixedUpdated = true;
					}
				}
			}
		}

		// Token: 0x060087DB RID: 34779 RVA: 0x00303934 File Offset: 0x00301B34
		internal void LateTick()
		{
			using (TimeWarning.New("FSpineAnimator:LateTick", 0))
			{
				if (this.updateSpineAnimator)
				{
					if (this.AnimatePhysics == FSpineAnimator.EFixedMode.Late)
					{
						if (!this.lateFixedIsRunning)
						{
							base.StartCoroutine(this.LateFixed());
						}
						if (this.fixedAllow)
						{
							this.fixedAllow = false;
							this.callSpineReposeCalculations = true;
						}
					}
					else
					{
						if (this.lateFixedIsRunning)
						{
							this.lateFixedIsRunning = false;
						}
						if (this.AnimatePhysics == FSpineAnimator.EFixedMode.Basic)
						{
							if (!this.fixedUpdated)
							{
								return;
							}
							this.fixedUpdated = false;
						}
					}
					this.CalibrateBones();
					this.DeltaTimeCalculations();
					if (this.UpdateRate > 0f)
					{
						this.StableUpdateRateCalculations();
						this.unifiedDelta = this.delta;
						if (this.UseCorrections && this.ManualAffectChain)
						{
							if (this.updateLoops > 0)
							{
								this.PreMotionNoHead();
							}
							this.PreMotionHead();
						}
						this.RefreshReferencePose();
						this.BeginBaseBonesUpdate();
						for (int i = 0; i < this.updateLoops; i++)
						{
							this.BeginPhysicsUpdate();
							if (this.callSpineReposeCalculations)
							{
								this.CalculateBonesCoordinates();
							}
						}
						if (this.UseCorrections && !this.ManualAffectChain && this.callSpineReposeCalculations)
						{
							if (this.updateLoops > 0)
							{
								this.PostMotionNoHead();
							}
							this.PostMotionHead();
						}
						if (this.callSpineReposeCalculations)
						{
							this.callSpineReposeCalculations = false;
						}
					}
					else
					{
						this.RefreshReferencePose();
						this.PreMotionBoneOffsets();
						this.BeginPhysicsUpdate();
						this.BeginBaseBonesUpdate();
						if (this.callSpineReposeCalculations)
						{
							this.CalculateBonesCoordinates();
							this.PostMotionBoneOffsets();
							this.callSpineReposeCalculations = false;
						}
					}
					this.ApplyNewBonesCoordinates();
					this.EndUpdate();
				}
			}
		}

		// Token: 0x0400816B RID: 33131
		private static ListHashSet<FSpineAnimator> components = new ListHashSet<FSpineAnimator>();

		// Token: 0x0400816C RID: 33132
		private bool collisionInitialized;

		// Token: 0x0400816D RID: 33133
		private bool forceRefreshCollidersData;

		// Token: 0x0400816E RID: 33134
		[Tooltip("You can use this variable to blend intensity of spine animator motion over skeleton animation\n\nValue = 1: Animation with spine Animator motion\nValue = 0: Only skeleton animation")]
		[global::FPD_Percentage(0f, 1f, false, true, "%", false)]
		public float SpineAnimatorAmount = 1f;

		// Token: 0x0400816F RID: 33135
		private Quaternion Rotate180 = Quaternion.Euler(0f, 180f, 0f);

		// Token: 0x04008170 RID: 33136
		private int initAfterTPoseCounter;

		// Token: 0x04008171 RID: 33137
		private bool fixedUpdated;

		// Token: 0x04008172 RID: 33138
		private bool lateFixedIsRunning;

		// Token: 0x04008173 RID: 33139
		private bool fixedAllow = true;

		// Token: 0x04008174 RID: 33140
		private bool chainReverseFlag;

		// Token: 0x04008175 RID: 33141
		public FSpineAnimator.EFSpineEditorCategory _Editor_Category;

		// Token: 0x04008176 RID: 33142
		public bool _Editor_PivotoffsetXYZ;

		// Token: 0x04008177 RID: 33143
		private bool _editor_isQuitting;

		// Token: 0x04008178 RID: 33144
		private int leadingBoneIndex;

		// Token: 0x04008179 RID: 33145
		private int chainIndexDirection = 1;

		// Token: 0x0400817A RID: 33146
		private int chainIndexOffset = 1;

		// Token: 0x0400817B RID: 33147
		protected float delta = 0.016f;

		// Token: 0x0400817C RID: 33148
		protected float unifiedDelta = 0.016f;

		// Token: 0x0400817D RID: 33149
		protected float elapsedDeltaHelper;

		// Token: 0x0400817E RID: 33150
		protected int updateLoops = 1;

		// Token: 0x0400817F RID: 33151
		private bool initialized;

		// Token: 0x04008180 RID: 33152
		private Vector3 previousPos;

		// Token: 0x04008181 RID: 33153
		private bool wasBlendedOut;

		// Token: 0x04008182 RID: 33154
		private List<FSpineBoneConnector> connectors;

		// Token: 0x04008183 RID: 33155
		private float referenceDistance = 0.1f;

		// Token: 0x04008184 RID: 33156
		public Vector3 ModelForwardAxis = Vector3.forward;

		// Token: 0x04008185 RID: 33157
		public Vector3 ModelForwardAxisScaled = Vector3.forward;

		// Token: 0x04008186 RID: 33158
		public Vector3 ModelUpAxis = Vector3.up;

		// Token: 0x04008187 RID: 33159
		public Vector3 ModelUpAxisScaled = Vector3.up;

		// Token: 0x04008188 RID: 33160
		internal Vector3 ModelRightAxis = Vector3.right;

		// Token: 0x04008189 RID: 33161
		internal Vector3 ModelRightAxisScaled = Vector3.right;

		// Token: 0x0400818A RID: 33162
		public List<FSpineAnimator.SpineBone> SpineBones;

		// Token: 0x0400818B RID: 33163
		public List<Transform> SpineTransforms;

		// Token: 0x0400818C RID: 33164
		private FSpineAnimator.HeadBone frontHead;

		// Token: 0x0400818D RID: 33165
		private FSpineAnimator.HeadBone backHead;

		// Token: 0x0400818E RID: 33166
		private FSpineAnimator.HeadBone headBone;

		// Token: 0x0400818F RID: 33167
		[Tooltip("Main character object - by default it is game object to which Spine Animator is attached.\n\nYou can use it to control spine of character from different game object.")]
		public Transform BaseTransform;

		// Token: 0x04008190 RID: 33168
		public Transform ForwardReference;

		// Token: 0x04008191 RID: 33169
		[Tooltip("If your spine lead bone is in beggining of your hierarchy chain then toggle it.\n\nComponent's gizmos can help you out to define which bone should be leading (check head gizmo when you switch this toggle).")]
		public bool LastBoneLeading = true;

		// Token: 0x04008192 RID: 33170
		[Tooltip("Sometimes spine chain can face in different direction than desired or you want your characters to move backward with spine motion.")]
		public bool ReverseForward;

		// Token: 0x04008193 RID: 33171
		[Tooltip("If you're using 'Animate Physics' on animator you should set this variable to be enabled.")]
		public FSpineAnimator.EFixedMode AnimatePhysics;

		// Token: 0x04008194 RID: 33172
		public Transform AnchorRoot;

		// Token: 0x04008195 RID: 33173
		[Tooltip("Connecting lead bone position to given transform, useful when it is tail and you already animating spine with other Spine Animator component.")]
		public Transform HeadAnchor;

		// Token: 0x04008196 RID: 33174
		[Tooltip("Letting head anchor to animate rotation")]
		public bool AnimateAnchor = true;

		// Token: 0x04008197 RID: 33175
		[Tooltip("If you need to offset leading bone rotation.")]
		public Vector3 LeadBoneRotationOffset = Vector3.zero;

		// Token: 0x04008198 RID: 33176
		[Tooltip("If Lead Bone Rotation Offset should affect reference pose or bone rotation")]
		public bool LeadBoneOffsetReference = true;

		// Token: 0x04008199 RID: 33177
		[Tooltip("List of bone positioning/rotation fixers if using paws positioning with IK controlls disconnected out of arms/legs in the hierarchy")]
		public List<SpineAnimator_FixIKControlledBones> BonesFixers = new List<SpineAnimator_FixIKControlledBones>();

		// Token: 0x0400819A RID: 33178
		[Tooltip("Useful when you use few spine animators and want to rely on animated position and rotation by other spine animator.")]
		public bool UpdateAsLast;

		// Token: 0x0400819B RID: 33179
		public bool QueueToLastUpdate;

		// Token: 0x0400819C RID: 33180
		[Tooltip("If corrections should affect spine chain children.")]
		public bool ManualAffectChain;

		// Token: 0x0400819D RID: 33181
		[Tooltip("Often when you drop model to scene, it's initial pose is much different than animations, which causes problems, this toggle solves it at start.")]
		public bool StartAfterTPose = true;

		// Token: 0x0400819E RID: 33182
		[Tooltip("If you want spine animator to stop computing when choosed animator is not enabled")]
		public Animator OptimizeWithAnimator;

		// Token: 0x0400819F RID: 33183
		[Tooltip("Delta Time for Spine Animator calculations")]
		public FSpineAnimator.EFDeltaType DeltaType = FSpineAnimator.EFDeltaType.SafeDelta;

		// Token: 0x040081A0 RID: 33184
		[Tooltip("Making update rate stable for target rate.\nIf this value is = 0 then update rate is unlimited.")]
		public float UpdateRate;

		// Token: 0x040081A1 RID: 33185
		[Tooltip("In some cases you need to use chain corrections, it will cost a bit more in performance, not much but always.")]
		public bool UseCorrections;

		// Token: 0x040081A2 RID: 33186
		[Tooltip("Sometimes offsetting model's pivot position gives better results using spine animator, offset forward axis so front legs are in centrum and see the difference (generating additional transform inside hierarchy)")]
		public Vector3 MainPivotOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x040081A3 RID: 33187
		[Tooltip("Generating offset runtime only, allows you to adjust it on prefabs on scene")]
		public bool PivotOffsetOnStart = true;

		// Token: 0x040081A4 RID: 33188
		[Range(0f, 1f)]
		[Tooltip("If animation of changing segments position should be smoothed - creating a little gumy effect.")]
		public float PosSmoother;

		// Token: 0x040081A5 RID: 33189
		[Range(0f, 1f)]
		[Tooltip("If animation of changing segments rotation should be smoothed - making it more soft, but don't overuse it!")]
		public float RotSmoother;

		// Token: 0x040081A6 RID: 33190
		[Range(0f, 1f)]
		[Tooltip("We stretching segments to bigger value than bones are by default to create some extra effect which looks good but sometimes it can stretch to much if you using position smoothing, you can adjust it here.")]
		public float MaxStretching = 1f;

		// Token: 0x040081A7 RID: 33191
		[Tooltip("Making algorithm referencing back to static rotation if value = 0f | at 1 motion have more range and is more slithery.")]
		[Range(0f, 1f)]
		public float Slithery = 1f;

		// Token: 0x040081A8 RID: 33192
		[Tooltip("Limiting rotation angle difference between each segment of spine.")]
		[Range(1f, 91f)]
		public float AngleLimit = 40f;

		// Token: 0x040081A9 RID: 33193
		[Tooltip("Smoothing how fast limiting should make segments go back to marginal pose.")]
		[Range(0f, 1f)]
		public float LimitSmoother = 0.35f;

		// Token: 0x040081AA RID: 33194
		[Range(0f, 15f)]
		[Tooltip("How fast spine should be rotated to straight pose when your character moves.")]
		public float StraightenSpeed = 7.5f;

		// Token: 0x040081AB RID: 33195
		public bool TurboStraighten;

		// Token: 0x040081AC RID: 33196
		[Tooltip("Spine going back to straight position constantly with choosed speed intensity.")]
		[Range(0f, 1f)]
		public float GoBackSpeed;

		// Token: 0x040081AD RID: 33197
		[Range(0f, 1f)]
		[Tooltip("Elastic spring effect good for tails to make them more 'meaty'.")]
		public float Springiness;

		// Token: 0x040081AE RID: 33198
		[Range(0f, 1f)]
		[Tooltip("How much effect on spine chain should have character movement.")]
		public float MotionInfluence = 1f;

		// Token: 0x040081AF RID: 33199
		[Tooltip("Useful when your creature jumps on moving platform, so when platform moves spine is not reacting, by default world space is used (null).")]
		public Transform MotionSpace;

		// Token: 0x040081B0 RID: 33200
		[Tooltip("Fade rotations to sides or rotation up/down with this parameter - can be helpful for character jump handling")]
		public Vector2 RotationsFade = Vector2.one;

		// Token: 0x040081B1 RID: 33201
		[SerializeField]
		[HideInInspector]
		private Transform mainPivotOffsetTransform;

		// Token: 0x040081B2 RID: 33202
		[Tooltip("<! Most models can not need this !> Offset for bones rotations, thanks to that animation is able to rotate to segments in a correct way, like from center of mass.")]
		public Vector3 SegmentsPivotOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x040081B3 RID: 33203
		[Tooltip("Multiplies distance value between bones segments - can be useful for use with humanoid skeletons")]
		public float DistancesMultiplier = 1f;

		// Token: 0x040081B4 RID: 33204
		[Tooltip("Pushing segments in world direction (should have included ground collider to collide with).")]
		public Vector3 GravityPower = Vector3.zero;

		// Token: 0x040081B5 RID: 33205
		protected Vector3 gravityScale = Vector3.zero;

		// Token: 0x040081B6 RID: 33206
		[Tooltip("[Experimental] Using some simple calculations to make spine bend on colliders.")]
		public bool UseCollisions;

		// Token: 0x040081B7 RID: 33207
		public List<Collider> IncludedColliders;

		// Token: 0x040081B8 RID: 33208
		protected List<FImp_ColliderData_Base> IncludedCollidersData;

		// Token: 0x040081B9 RID: 33209
		protected List<FImp_ColliderData_Base> CollidersDataToCheck;

		// Token: 0x040081BA RID: 33210
		[Tooltip("If disabled Colliders can be offsetted a bit in wrong way - check pink spheres in scene view (playmode, with true positions disabled colliders are fitting to stiff reference pose) - but it gives more stable collision projection! But to avoid stuttery you can increase position smoothing.")]
		public bool UseTruePosition;

		// Token: 0x040081BB RID: 33211
		public Vector3 OffsetAllColliders = Vector3.zero;

		// Token: 0x040081BC RID: 33212
		public AnimationCurve CollidersScale = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x040081BD RID: 33213
		public float CollidersScaleMul = 6.5f;

		// Token: 0x040081BE RID: 33214
		[Range(0f, 1f)]
		public float DifferenceScaleFactor;

		// Token: 0x040081BF RID: 33215
		[Tooltip("If you want to continue checking collision if segment collides with one collider (very useful for example when you using gravity power with ground)")]
		public bool DetailedCollision = true;

		// Token: 0x040081C0 RID: 33216
		[SerializeField]
		[HideInInspector]
		private bool _CheckedPivot;

		// Token: 0x040081C1 RID: 33217
		private bool updateSpineAnimator;

		// Token: 0x040081C2 RID: 33218
		private bool callSpineReposeCalculations = true;

		// Token: 0x02001700 RID: 5888
		public enum EFSpineEditorCategory
		{
			// Token: 0x040081C4 RID: 33220
			Setup,
			// Token: 0x040081C5 RID: 33221
			Tweak,
			// Token: 0x040081C6 RID: 33222
			Adjust,
			// Token: 0x040081C7 RID: 33223
			Physical
		}

		// Token: 0x02001701 RID: 5889
		public enum EFDeltaType
		{
			// Token: 0x040081C9 RID: 33225
			DeltaTime,
			// Token: 0x040081CA RID: 33226
			SmoothDeltaTime,
			// Token: 0x040081CB RID: 33227
			UnscaledDeltaTime,
			// Token: 0x040081CC RID: 33228
			FixedDeltaTime,
			// Token: 0x040081CD RID: 33229
			SafeDelta
		}

		// Token: 0x02001702 RID: 5890
		public enum EParamChange
		{
			// Token: 0x040081CF RID: 33231
			GoBackSpeed,
			// Token: 0x040081D0 RID: 33232
			SpineAnimatorAmount,
			// Token: 0x040081D1 RID: 33233
			AngleLimit,
			// Token: 0x040081D2 RID: 33234
			StraightenSpeed,
			// Token: 0x040081D3 RID: 33235
			PositionSmoother,
			// Token: 0x040081D4 RID: 33236
			RotationSmoother
		}

		// Token: 0x02001703 RID: 5891
		public class HeadBone
		{
			// Token: 0x17000C5F RID: 3167
			// (get) Token: 0x060087DE RID: 34782 RVA: 0x00303CD0 File Offset: 0x00301ED0
			// (set) Token: 0x060087DF RID: 34783 RVA: 0x00303CD8 File Offset: 0x00301ED8
			public Vector3 InitialLocalPosition { get; private set; }

			// Token: 0x17000C60 RID: 3168
			// (get) Token: 0x060087E0 RID: 34784 RVA: 0x00303CE4 File Offset: 0x00301EE4
			// (set) Token: 0x060087E1 RID: 34785 RVA: 0x00303CEC File Offset: 0x00301EEC
			public Quaternion InitialLocalRotation { get; private set; }

			// Token: 0x060087E2 RID: 34786 RVA: 0x00303CF8 File Offset: 0x00301EF8
			public HeadBone(Transform t)
			{
				this.transform = t;
			}

			// Token: 0x060087E3 RID: 34787 RVA: 0x00303D08 File Offset: 0x00301F08
			public void PrepareBone(Transform baseTransform, List<FSpineAnimator.SpineBone> bones, int index)
			{
				this.TakePoseSnapshot(baseTransform, bones, index);
				this.InitialLocalPosition = this.transform.localPosition;
				this.InitialLocalRotation = this.transform.localRotation;
			}

			// Token: 0x060087E4 RID: 34788 RVA: 0x00303D38 File Offset: 0x00301F38
			internal Quaternion GetLocalRotationDiff()
			{
				return this.transform.rotation * Quaternion.Inverse(this.snapshotPoseLocalRotation);
			}

			// Token: 0x060087E5 RID: 34789 RVA: 0x00303D58 File Offset: 0x00301F58
			public void SetCoordsForFrameForward()
			{
				this.SnapshotPosition = this.baseTransform.TransformPoint(this.snapshotPoseBaseTrSpacePosition);
				this.SnapshotRotation = this.baseTransform.rotation * this.snapshotPoseBaseTrSpaceRotationF;
			}

			// Token: 0x060087E6 RID: 34790 RVA: 0x00303D90 File Offset: 0x00301F90
			public void SetCoordsForFrameBackward()
			{
				this.SnapshotPosition = this.baseTransform.TransformPoint(this.snapshotPoseBaseTrSpacePosition);
				this.SnapshotRotation = this.baseTransform.rotation * this.snapshotPoseBaseTrSpaceRotationB;
			}

			// Token: 0x060087E7 RID: 34791 RVA: 0x00303DC8 File Offset: 0x00301FC8
			public void TakePoseSnapshot(Transform targetSpace, List<FSpineAnimator.SpineBone> bones, int index)
			{
				this.baseTransform = targetSpace;
				this.snapshotPoseBaseTrSpacePosition = targetSpace.InverseTransformPoint(this.transform.position);
				Vector3 a;
				Vector3 a2;
				if (index == bones.Count - 1)
				{
					Vector3 b = targetSpace.InverseTransformPoint(this.transform.position) - targetSpace.InverseTransformPoint(bones[index - 1].transform.position);
					a = this.snapshotPoseBaseTrSpacePosition + b;
					a2 = targetSpace.InverseTransformPoint(bones[index - 1].transform.position);
				}
				else if (index == 0)
				{
					a = targetSpace.InverseTransformPoint(bones[index + 1].transform.position);
					Vector3 b2 = targetSpace.InverseTransformPoint(this.transform.position) - targetSpace.InverseTransformPoint(bones[index + 1].transform.position);
					a2 = this.snapshotPoseBaseTrSpacePosition + b2;
				}
				else
				{
					a = targetSpace.InverseTransformPoint(bones[index + 1].transform.position);
					a2 = targetSpace.InverseTransformPoint(bones[index - 1].transform.position);
				}
				this.snapshotPoseBaseTrSpaceRotationF = Quaternion.Inverse(targetSpace.rotation) * Quaternion.LookRotation(a - this.snapshotPoseBaseTrSpacePosition);
				this.snapshotPoseBaseTrSpaceRotationB = Quaternion.Inverse(targetSpace.rotation) * Quaternion.LookRotation(a2 - this.snapshotPoseBaseTrSpacePosition);
				this.snapshotPoseLocalRotation = Quaternion.Inverse(targetSpace.rotation) * this.transform.rotation;
			}

			// Token: 0x040081D5 RID: 33237
			public Transform baseTransform;

			// Token: 0x040081D6 RID: 33238
			public Transform transform;

			// Token: 0x040081D9 RID: 33241
			private Vector3 snapshotPoseBaseTrSpacePosition;

			// Token: 0x040081DA RID: 33242
			public Vector3 SnapshotPosition;

			// Token: 0x040081DB RID: 33243
			private Quaternion snapshotPoseBaseTrSpaceRotationF;

			// Token: 0x040081DC RID: 33244
			private Quaternion snapshotPoseBaseTrSpaceRotationB;

			// Token: 0x040081DD RID: 33245
			public Quaternion snapshotPoseLocalRotation;

			// Token: 0x040081DE RID: 33246
			public Quaternion SnapshotRotation;
		}

		// Token: 0x02001704 RID: 5892
		[Serializable]
		public class SpineBone
		{
			// Token: 0x17000C61 RID: 3169
			// (get) Token: 0x060087E8 RID: 34792 RVA: 0x00303F5C File Offset: 0x0030215C
			// (set) Token: 0x060087E9 RID: 34793 RVA: 0x00303F64 File Offset: 0x00302164
			public float BoneLength { get; private set; }

			// Token: 0x17000C62 RID: 3170
			// (get) Token: 0x060087EA RID: 34794 RVA: 0x00303F70 File Offset: 0x00302170
			// (set) Token: 0x060087EB RID: 34795 RVA: 0x00303F78 File Offset: 0x00302178
			public Vector3 BoneLocalOffset { get; private set; }

			// Token: 0x17000C63 RID: 3171
			// (get) Token: 0x060087EC RID: 34796 RVA: 0x00303F84 File Offset: 0x00302184
			// (set) Token: 0x060087ED RID: 34797 RVA: 0x00303F8C File Offset: 0x0030218C
			public Vector3 InitialLocalPosition { get; private set; }

			// Token: 0x17000C64 RID: 3172
			// (get) Token: 0x060087EE RID: 34798 RVA: 0x00303F98 File Offset: 0x00302198
			// (set) Token: 0x060087EF RID: 34799 RVA: 0x00303FA0 File Offset: 0x003021A0
			public Quaternion InitialLocalRotation { get; private set; }

			// Token: 0x060087F0 RID: 34800 RVA: 0x00303FAC File Offset: 0x003021AC
			public void UpdateReferencePosition(Vector3 pos)
			{
				this.PreviousReferencePosition = this.ReferencePosition;
				this.ReferencePosition = pos;
			}

			// Token: 0x060087F1 RID: 34801 RVA: 0x00303FC4 File Offset: 0x003021C4
			public void ZeroKeyframeCheck()
			{
				if (this.lastFinalLocalRotation.QIsSame(this.transform.localRotation))
				{
					this.transform.localRotation = this.lastKeyframeRotation;
				}
				else
				{
					this.lastKeyframeRotation = this.transform.localRotation;
				}
				if (this.lastFinalLocalPosition.VIsSame(this.transform.localPosition))
				{
					this.transform.localPosition = this.lastKeyframePosition;
					return;
				}
				this.lastKeyframePosition = this.transform.localPosition;
			}

			// Token: 0x060087F2 RID: 34802 RVA: 0x00304048 File Offset: 0x00302248
			public void RefreshFinalLocalPose()
			{
				this.lastFinalLocalPosition = this.transform.localPosition;
				this.lastFinalLocalRotation = this.transform.localRotation;
			}

			// Token: 0x060087F3 RID: 34803 RVA: 0x0030406C File Offset: 0x0030226C
			public SpineBone(Transform t)
			{
				this.transform = t;
				this.ManualPosOffset = Vector3.zero;
				this.ColliderOffset = Vector3.zero;
				this.Collide = true;
				this.CollisionRadius = 1f;
			}

			// Token: 0x060087F4 RID: 34804 RVA: 0x003040EC File Offset: 0x003022EC
			public void PrepareBone(Transform baseTransform, List<FSpineAnimator.SpineBone> bones, int index)
			{
				this.InitialLocalPosition = this.transform.localPosition;
				this.InitialLocalRotation = this.transform.localRotation;
				Vector3 position;
				if (index == bones.Count - 1)
				{
					if (bones[index].transform.childCount > 0)
					{
						position = bones[index].transform.GetChild(0).position;
					}
					else
					{
						position = bones[index - 1].transform.position;
					}
				}
				else
				{
					position = bones[index + 1].transform.position;
				}
				if (index == 0)
				{
					position = bones[index + 1].transform.position;
				}
				if (Vector3.Distance(baseTransform.InverseTransformPoint(position), baseTransform.InverseTransformPoint(bones[index].transform.position)) < 0.01f)
				{
					int num = index + 2;
					if (num < bones.Count)
					{
						this.DefaultForward = this.transform.InverseTransformPoint(bones[num].transform.position);
					}
					else
					{
						this.DefaultForward = this.transform.InverseTransformPoint(position - baseTransform.position);
					}
				}
				else
				{
					this.DefaultForward = this.transform.InverseTransformPoint(position);
				}
				this.boneLengthB = (baseTransform.InverseTransformPoint(this.transform.position) - baseTransform.InverseTransformPoint(position)).magnitude;
				this.boneLocalOffsetB = baseTransform.InverseTransformPoint(position);
				this.boneLengthF = (baseTransform.InverseTransformPoint(this.transform.position) - baseTransform.InverseTransformPoint(position)).magnitude;
				this.boneLocalOffsetF = baseTransform.InverseTransformPoint(position);
				if (this.ManualPosOffset.sqrMagnitude == 0f)
				{
					this.ManualPosOffset = Vector3.zero;
				}
				if (this.ManualRotOffset.eulerAngles.sqrMagnitude == 0f)
				{
					this.ManualRotOffset = Quaternion.identity;
				}
				this.SetDistanceForFrameForward();
				this.PrepareAxes(baseTransform, bones, index);
			}

			// Token: 0x060087F5 RID: 34805 RVA: 0x003042E4 File Offset: 0x003024E4
			public void SetDistanceForFrameForward()
			{
				this.BoneLength = this.boneLengthF;
				this.BoneLocalOffset = this.boneLocalOffsetF;
			}

			// Token: 0x060087F6 RID: 34806 RVA: 0x00304300 File Offset: 0x00302500
			public void SetDistanceForFrameBackward()
			{
				this.BoneLength = this.boneLengthB;
				this.BoneLocalOffset = this.boneLocalOffsetB;
			}

			// Token: 0x060087F7 RID: 34807 RVA: 0x0030431C File Offset: 0x0030251C
			public float GetUnscalledBoneLength()
			{
				if (this.boneLengthF > this.boneLengthB)
				{
					return this.boneLengthF;
				}
				return this.boneLengthB;
			}

			// Token: 0x060087F8 RID: 34808 RVA: 0x0030433C File Offset: 0x0030253C
			private void PrepareAxes(Transform baseTransform, List<FSpineAnimator.SpineBone> bonesList, int index)
			{
				Transform transform;
				Vector3 position;
				Vector3 position2;
				if (index == bonesList.Count - 1)
				{
					if (this.transform.childCount == 1)
					{
						transform = this.transform;
						Transform child = this.transform.GetChild(0);
						position = transform.position;
						position2 = child.position;
					}
					else
					{
						transform = this.transform;
						Transform transform2 = this.transform;
						position = bonesList[index - 1].transform.position;
						position2 = this.transform.position;
					}
				}
				else
				{
					transform = this.transform;
					Transform transform3 = bonesList[index + 1].transform;
					position = transform.position;
					position2 = transform3.position;
				}
				Vector3 direction = transform.InverseTransformDirection(position2) - transform.InverseTransformDirection(position);
				Vector3 normalized = Vector3.ProjectOnPlane(baseTransform.up, this.transform.TransformDirection(direction).normalized).normalized;
				Vector3 direction2 = transform.InverseTransformDirection(position + normalized) - transform.InverseTransformDirection(position);
				Vector3 b = Vector3.Cross(this.transform.TransformDirection(direction), this.transform.TransformDirection(direction2));
				this.right = (transform.InverseTransformDirection(position + b) - transform.InverseTransformDirection(position)).normalized;
				this.up = direction2.normalized;
				this.forward = direction.normalized;
			}

			// Token: 0x060087F9 RID: 34809 RVA: 0x00304494 File Offset: 0x00302694
			internal void CalculateDifferencePose(Vector3 upAxis, Vector3 rightAxis)
			{
				this.HelperDiffPosition = this.ProceduralPosition - this.ReferencePosition;
				Quaternion lhs = this.ProceduralRotation * Quaternion.FromToRotation(this.up, upAxis) * Quaternion.FromToRotation(this.right, rightAxis);
				Quaternion rotation = this.ReferenceRotation * Quaternion.FromToRotation(this.up, upAxis) * Quaternion.FromToRotation(this.right, rightAxis);
				this.HelperDiffRoation = lhs * Quaternion.Inverse(rotation);
			}

			// Token: 0x060087FA RID: 34810 RVA: 0x0030451C File Offset: 0x0030271C
			internal void ApplyDifferencePose()
			{
				this.FinalPosition = this.transform.position + this.HelperDiffPosition;
				this.FinalRotation = this.HelperDiffRoation * this.transform.rotation;
			}

			// Token: 0x060087FB RID: 34811 RVA: 0x00304558 File Offset: 0x00302758
			public void Editor_SetLength(float length)
			{
				if (!Application.isPlaying)
				{
					this.BoneLength = length;
				}
			}

			// Token: 0x060087FC RID: 34812 RVA: 0x00304568 File Offset: 0x00302768
			public float GetCollisionRadiusScaled()
			{
				return this.CollisionRadius * this.transform.lossyScale.x;
			}

			// Token: 0x040081DF RID: 33247
			public Transform transform;

			// Token: 0x040081E0 RID: 33248
			public Vector3 ProceduralPosition;

			// Token: 0x040081E1 RID: 33249
			public Quaternion ProceduralRotation;

			// Token: 0x040081E2 RID: 33250
			public Vector3 HelperDiffPosition;

			// Token: 0x040081E3 RID: 33251
			public Quaternion HelperDiffRoation;

			// Token: 0x040081E4 RID: 33252
			public Vector3 PreviousPosition;

			// Token: 0x040081E5 RID: 33253
			public Vector3 DefaultForward;

			// Token: 0x040081E6 RID: 33254
			public float StraightenFactor;

			// Token: 0x040081E7 RID: 33255
			public float TargetStraightenFactor;

			// Token: 0x040081E9 RID: 33257
			private float boneLengthB = 0.1f;

			// Token: 0x040081EA RID: 33258
			private float boneLengthF = 0.1f;

			// Token: 0x040081EC RID: 33260
			private Vector3 boneLocalOffsetB;

			// Token: 0x040081ED RID: 33261
			private Vector3 boneLocalOffsetF;

			// Token: 0x040081EE RID: 33262
			public float MotionWeight = 1f;

			// Token: 0x040081EF RID: 33263
			public Quaternion FinalRotation;

			// Token: 0x040081F0 RID: 33264
			public Vector3 FinalPosition;

			// Token: 0x040081F1 RID: 33265
			public Vector3 ManualPosOffset;

			// Token: 0x040081F2 RID: 33266
			public Quaternion ManualRotOffset;

			// Token: 0x040081F5 RID: 33269
			public Vector3 ReferencePosition;

			// Token: 0x040081F6 RID: 33270
			public Vector3 PreviousReferencePosition;

			// Token: 0x040081F7 RID: 33271
			public Quaternion ReferenceRotation;

			// Token: 0x040081F8 RID: 33272
			private Quaternion lastKeyframeRotation;

			// Token: 0x040081F9 RID: 33273
			private Vector3 lastKeyframePosition;

			// Token: 0x040081FA RID: 33274
			private Vector3 lastFinalLocalPosition;

			// Token: 0x040081FB RID: 33275
			private Quaternion lastFinalLocalRotation;

			// Token: 0x040081FC RID: 33276
			public Vector3 forward;

			// Token: 0x040081FD RID: 33277
			public Vector3 right;

			// Token: 0x040081FE RID: 33278
			public Vector3 up;

			// Token: 0x040081FF RID: 33279
			public bool Collide = true;

			// Token: 0x04008200 RID: 33280
			public float CollisionRadius = 1f;

			// Token: 0x04008201 RID: 33281
			public Vector3 ColliderOffset = Vector3.zero;
		}

		// Token: 0x02001705 RID: 5893
		public enum EFixedMode
		{
			// Token: 0x04008203 RID: 33283
			None,
			// Token: 0x04008204 RID: 33284
			Basic,
			// Token: 0x04008205 RID: 33285
			Late
		}
	}
}
