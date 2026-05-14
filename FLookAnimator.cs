using System;
using System.Collections;
using System.Collections.Generic;
using FIMSpace.FTools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FLook
{
	// Token: 0x0200170E RID: 5902
	[DefaultExecutionOrder(-10)]
	[AddComponentMenu("FImpossible Creations/Look Animator 2")]
	public class FLookAnimator : MonoBehaviour, IDropHandler, IEventSystemHandler, global::IFHierarchyIcon, IClientComponent
	{
		// Token: 0x0600881D RID: 34845 RVA: 0x00304BF4 File Offset: 0x00302DF4
		private void OnEnable()
		{
			FLookAnimator.components.TryAdd(this);
		}

		// Token: 0x0600881E RID: 34846 RVA: 0x00304C04 File Offset: 0x00302E04
		private void OnDisable()
		{
			this.wasUpdating = false;
			this.animatePhysicsWorking = false;
			FLookAnimator.components.Remove(this);
		}

		// Token: 0x0600881F RID: 34847 RVA: 0x00304C20 File Offset: 0x00302E20
		public static void TickAll()
		{
			for (int i = FLookAnimator.components.Count - 1; i >= 0; i--)
			{
				FLookAnimator flookAnimator = FLookAnimator.components[i];
				if (flookAnimator.IsUnityNull<FLookAnimator>())
				{
					FLookAnimator.components.RemoveAt(i);
				}
				else
				{
					flookAnimator.Tick();
				}
			}
		}

		// Token: 0x06008820 RID: 34848 RVA: 0x00304C6C File Offset: 0x00302E6C
		public static void LateTickAll()
		{
			for (int i = FLookAnimator.components.Count - 1; i >= 0; i--)
			{
				FLookAnimator flookAnimator = FLookAnimator.components[i];
				if (flookAnimator.IsUnityNull<FLookAnimator>())
				{
					FLookAnimator.components.RemoveAt(i);
				}
				else
				{
					flookAnimator.LateTick();
				}
			}
		}

		// Token: 0x06008821 RID: 34849 RVA: 0x00304CB8 File Offset: 0x00302EB8
		public static void FixedTickAll()
		{
			for (int i = FLookAnimator.components.Count - 1; i >= 0; i--)
			{
				FLookAnimator flookAnimator = FLookAnimator.components[i];
				if (flookAnimator.IsUnityNull<FLookAnimator>())
				{
					FLookAnimator.components.RemoveAt(i);
				}
				else
				{
					flookAnimator.FixedTick();
				}
			}
		}

		// Token: 0x06008822 RID: 34850 RVA: 0x00304D04 File Offset: 0x00302F04
		public void SwitchLooking(bool? enableLooking = null, float transitionTime = 0.2f, Action callback = null)
		{
			bool enableAnimation = true;
			if (enableLooking == null)
			{
				if (this.LookAnimatorAmount > 0.5f)
				{
					enableAnimation = false;
				}
			}
			else
			{
				bool? flag = enableLooking;
				bool flag2 = false;
				if (flag.GetValueOrDefault() == flag2 & flag != null)
				{
					enableAnimation = false;
				}
			}
			base.StopAllCoroutines();
			base.StartCoroutine(this.SwitchLookingTransition(transitionTime, enableAnimation, callback));
		}

		// Token: 0x06008823 RID: 34851 RVA: 0x00304D60 File Offset: 0x00302F60
		public void SwitchLooking(bool enable = true)
		{
			this.SwitchLooking(new bool?(enable), 0.5f, null);
		}

		// Token: 0x06008824 RID: 34852 RVA: 0x00304D74 File Offset: 0x00302F74
		public void SetLookTarget(Transform transform)
		{
			this.ObjectToFollow = transform;
			this.MomentLookTransform = null;
		}

		// Token: 0x06008825 RID: 34853 RVA: 0x00304D84 File Offset: 0x00302F84
		public void SetLookPosition(Vector3 targetPosition)
		{
			this.FollowMode = FLookAnimator.EFFollowMode.FollowJustPosition;
			this.FollowOffset = targetPosition;
		}

		// Token: 0x06008826 RID: 34854 RVA: 0x00304D94 File Offset: 0x00302F94
		public Vector2 GetUnclampedLookAngles()
		{
			return this.unclampedLookAngles;
		}

		// Token: 0x06008827 RID: 34855 RVA: 0x00304DA4 File Offset: 0x00302FA4
		public Vector2 GetLookAngles()
		{
			return this.animatedLookAngles;
		}

		// Token: 0x06008828 RID: 34856 RVA: 0x00304DB4 File Offset: 0x00302FB4
		public Vector2 GetTargetLookAngles()
		{
			return this.targetLookAngles;
		}

		// Token: 0x06008829 RID: 34857 RVA: 0x00304DC4 File Offset: 0x00302FC4
		public FLookAnimator.EFHeadLookState GetCurrentLookState()
		{
			return this.LookState;
		}

		// Token: 0x0600882A RID: 34858 RVA: 0x00304DCC File Offset: 0x00302FCC
		public Vector2 ComputeAnglesTowards(Vector3 worldPosition)
		{
			Vector3 vector = (worldPosition - this.GetLookStartMeasurePosition()).normalized;
			if (this.usingAxisCorrection)
			{
				vector = this.axisCorrectionMatrix.inverse.MultiplyVector(vector).normalized;
				vector = this.WrapVector(Quaternion.LookRotation(vector, this.axisCorrectionMatrix.MultiplyVector(this.ModelUpAxis).normalized).eulerAngles);
			}
			else
			{
				vector = this.BaseTransform.InverseTransformDirection(vector);
				vector = this.WrapVector(Quaternion.LookRotation(vector, this.BaseTransform.TransformDirection(this.ModelUpAxis)).eulerAngles);
			}
			return vector;
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x0600882B RID: 34859 RVA: 0x00304E7C File Offset: 0x0030307C
		// (set) Token: 0x0600882C RID: 34860 RVA: 0x00304E84 File Offset: 0x00303084
		public Transform MomentLookTransform { get; private set; }

		// Token: 0x0600882D RID: 34861 RVA: 0x00304E90 File Offset: 0x00303090
		public GameObject SetMomentLookTarget(Transform parent = null, Vector3? position = null, float? destroyTimer = null, bool worldPosition = false)
		{
			Transform momentLookTransform = this.MomentLookTransform;
			if (this.MomentLookTransform)
			{
				Transform parent2 = this.MomentLookTransform.parent;
			}
			GameObject gameObject;
			if (destroyTimer == null)
			{
				if (!this.generatedMomentTarget)
				{
					this.generatedMomentTarget = new GameObject(base.transform.gameObject.name + "-MomentLookTarget " + Time.frameCount.ToString());
				}
				else
				{
					this.generatedMomentTarget.name = base.transform.gameObject.name + "-MomentLookTarget " + Time.frameCount.ToString();
				}
				gameObject = this.generatedMomentTarget;
			}
			else
			{
				gameObject = new GameObject(base.transform.gameObject.name + "-MomentLookTarget " + Time.frameCount.ToString());
			}
			if (parent != null)
			{
				gameObject.transform.SetParent(parent);
				if (position != null)
				{
					if (worldPosition)
					{
						gameObject.transform.position = position.Value;
					}
					else
					{
						gameObject.transform.localPosition = position.Value;
					}
				}
				else
				{
					gameObject.transform.localPosition = Vector3.zero;
				}
			}
			else if (position != null)
			{
				gameObject.transform.position = position.Value;
			}
			this.MomentLookTransform = gameObject.transform;
			this.wasMomentLookTransform = true;
			this.TargetChangedMeasures();
			if (destroyTimer != null)
			{
				UnityEngine.Object.Destroy(gameObject, destroyTimer.Value);
			}
			return gameObject;
		}

		// Token: 0x0600882E RID: 34862 RVA: 0x00305018 File Offset: 0x00303218
		public void SetMomentLookTransform(Transform transform, float timeToLeft = 0f)
		{
			this.MomentLookTransform = transform;
			this.wasMomentLookTransform = true;
			this.TargetChangedMeasures();
			if (timeToLeft > 0f)
			{
				base.StartCoroutine(this.CResetMomentLookTransform(null, timeToLeft));
			}
		}

		// Token: 0x0600882F RID: 34863 RVA: 0x00305048 File Offset: 0x00303248
		public void ForceDestroyMomentTarget()
		{
			if (this.generatedMomentTarget)
			{
				UnityEngine.Object.Destroy(this.generatedMomentTarget);
				return;
			}
			if (this.MomentLookTransform)
			{
				this.MomentLookTransform = null;
			}
		}

		// Token: 0x06008830 RID: 34864 RVA: 0x00305078 File Offset: 0x00303278
		private void InitBirdMode()
		{
			if (this.birdModeInitialized)
			{
				return;
			}
			this.lagTimer = 0f;
			this.birdTargetPositionMemory = this.GetLookAtPosition();
			this.BirdTargetPosition = this.birdTargetPositionMemory;
			this.birdModeInitialized = true;
		}

		// Token: 0x06008831 RID: 34865 RVA: 0x003050B0 File Offset: 0x003032B0
		private void CalculateBirdMode()
		{
			this.lagTimer -= this.delta;
			if (this.lagTimer < 0f)
			{
				this.birdTargetPositionMemory = this.smoothLookPosition;
			}
			if (this.LagRotation >= 1f)
			{
				this.BirdTargetPosition = this.birdTargetPositionMemory;
			}
			else
			{
				this.BirdTargetPosition = Vector3.Lerp(this.smoothLookPosition, this.birdTargetPositionMemory, this.LagRotation);
			}
			if (this.lagTimer < 0f)
			{
				this.lagTimer = UnityEngine.Random.Range(this.LagEvery * 0.85f, this.LagEvery * 1.15f);
			}
			if (this.DelayPosition > 0f)
			{
				for (int i = 0; i < this.LookBones.Count; i++)
				{
					this.LookBones[i].Transform.localPosition = this.LookBones[i].initLocalPos;
				}
				float num = Vector3.Distance(Vector3.Scale(this.LookBones[0].targetDelayPosition, new Vector3(1f, 0f, 1f)), Vector3.Scale(this.LeadBone.position, new Vector3(1f, 0f, 1f)));
				float num2 = Mathf.Abs(this.LookBones[0].targetDelayPosition.y - this.LeadBone.position.y);
				if (num > this.DelayMaxDistance || num2 > this.DelayMaxDistance / 1.65f)
				{
					for (int j = this.LookBones.Count - 1; j >= 0; j--)
					{
						this.LookBones[j].targetDelayPosition = this.LookBones[j].Transform.position;
					}
				}
				for (int k = this.LookBones.Count - 1; k >= 0; k--)
				{
					this.LookBones[k].animatedDelayPosition = Vector3.Lerp(this.LookBones[k].animatedDelayPosition, this.LookBones[k].targetDelayPosition, this.delta * Mathf.Lerp(5f, 30f, this.DelayGoSpeed));
					this.LookBones[k].Transform.position = Vector3.Lerp(this.LookBones[k].Transform.position, this.LookBones[k].animatedDelayPosition, this.LookBones[k].lookWeight * this.DelayPosition * this.finalMotionWeight);
				}
			}
		}

		// Token: 0x06008832 RID: 34866 RVA: 0x00305348 File Offset: 0x00303548
		public void SetAutoWeightsDefault()
		{
			this.CalculateRotationWeights(this.FaloffValue);
			if (!this.BigAngleAutomation)
			{
				for (int i = 1; i < this.LookBones.Count; i++)
				{
					this.LookBones[i].lookWeight = this.targetWeights[i];
					this.LookBones[i].motionWeight = this.targetWeights[i];
				}
				return;
			}
			for (int j = 1; j < this.LookBones.Count; j++)
			{
				this.LookBones[j].lookWeight = this.targetWeights[j];
			}
		}

		// Token: 0x06008833 RID: 34867 RVA: 0x003053E4 File Offset: 0x003035E4
		public void UpdateAutomationWeights()
		{
			float t = Mathf.InverseLerp(45f, 170f, Mathf.Abs(this.unclampedLookAngles.y));
			for (int i = 0; i < this.LookBones.Count; i++)
			{
				this.LookBones[i].motionWeight = Mathf.LerpUnclamped(this.LookBones[i].lookWeight, this.LookBones[i].lookWeightB, t);
			}
		}

		// Token: 0x06008834 RID: 34868 RVA: 0x00305460 File Offset: 0x00303660
		public void RefreshBoneMotionWeights()
		{
			for (int i = 1; i < this.LookBones.Count; i++)
			{
				this.LookBones[i].motionWeight = this.LookBones[i].lookWeight;
			}
		}

		// Token: 0x06008835 RID: 34869 RVA: 0x003054A8 File Offset: 0x003036A8
		public float[] CalculateRotationWeights(float falloff)
		{
			if (this.LookBones.Count > 1)
			{
				float num = 0f;
				if (this.baseWeights == null)
				{
					this.baseWeights = new float[this.LookBones.Count];
				}
				if (this.baseWeights.Length != this.LookBones.Count)
				{
					this.baseWeights = new float[this.LookBones.Count];
				}
				if (this.targetWeights == null)
				{
					this.targetWeights = new float[this.LookBones.Count];
				}
				if (this.targetWeights.Length != this.LookBones.Count)
				{
					this.targetWeights = new float[this.LookBones.Count];
				}
				if (this.BackBonesFalloff.length < 2 || !this.CurveSpread)
				{
					this.CalculateWeights(this.baseWeights);
					for (int i = 0; i < this.baseWeights.Length; i++)
					{
						num += this.baseWeights[i];
					}
					float b = 1f / (float)(this.LookBones.Count - 1);
					for (int j = 1; j < this.LookBones.Count; j++)
					{
						this.targetWeights[j] = Mathf.LerpUnclamped(this.baseWeights[j - 1], b, falloff * 1.25f);
					}
				}
				else
				{
					num = 0f;
					float num2 = 1f;
					float num3 = 1f / (float)(this.LookBones.Count - 1);
					for (int k = 1; k < this.LookBones.Count; k++)
					{
						this.targetWeights[k] = this.BackBonesFalloff.Evaluate(num3 * (float)k) / num2;
						num += this.targetWeights[k];
					}
					for (int l = 1; l < this.LookBones.Count; l++)
					{
						this.targetWeights[l] /= num;
					}
				}
			}
			return this.targetWeights;
		}

		// Token: 0x06008836 RID: 34870 RVA: 0x00305690 File Offset: 0x00303890
		private void CalculateWeights(float[] weights)
		{
			float num = 1f;
			float num2 = 0.75f;
			float num3 = num;
			weights[0] = num * num2 * 0.65f;
			num3 -= weights[0];
			for (int i = 1; i < weights.Length - 1; i++)
			{
				float num4 = num3 / (1f + (1f - num2)) * num2;
				weights[i] = num4;
				num3 -= num4;
			}
			weights[weights.Length - 1] = num3;
		}

		// Token: 0x06008837 RID: 34871 RVA: 0x003056F8 File Offset: 0x003038F8
		public Transform GetHeadReference()
		{
			if (this.HeadReference != null)
			{
				return this.HeadReference;
			}
			return this.LeadBone;
		}

		// Token: 0x06008838 RID: 34872 RVA: 0x00305718 File Offset: 0x00303918
		public Transform GetEyesTarget()
		{
			if (this.EyesTarget == null)
			{
				return this.GetLookAtTransform();
			}
			return this.EyesTarget;
		}

		// Token: 0x06008839 RID: 34873 RVA: 0x00305738 File Offset: 0x00303938
		[Obsolete("Now please use GetEyesTarget() or GetLookAtTransform() methods")]
		public Transform GetCurrentTarget()
		{
			return this.GetEyesTarget();
		}

		// Token: 0x0600883A RID: 34874 RVA: 0x00305740 File Offset: 0x00303940
		public Vector3 GetEyesTargetPosition()
		{
			if (this.EyesTarget == null)
			{
				return this.GetLookAtPosition();
			}
			return this.EyesTarget.position;
		}

		// Token: 0x0600883B RID: 34875 RVA: 0x00305764 File Offset: 0x00303964
		private void InitEyesModule()
		{
			this.eyes = new Transform[0];
			if (this.LeftEye != null || this.RightEye != null)
			{
				if (this.LeftEye != null && this.RightEye != null)
				{
					this.eyes = new Transform[]
					{
						this.LeftEye,
						this.RightEye
					};
				}
				else if (this.LeftEye != null)
				{
					this.eyes = new Transform[]
					{
						this.LeftEye
					};
				}
				else
				{
					this.eyes = new Transform[]
					{
						this.RightEye
					};
				}
			}
			this.eyeForwards = new Vector3[this.eyes.Length];
			this.eyesInitLocalRotations = new Quaternion[this.eyes.Length];
			this.eyesLerpRotations = new Quaternion[this.eyes.Length];
			for (int i = 0; i < this.eyeForwards.Length; i++)
			{
				Vector3 position = this.eyes[i].position + Vector3.Scale(this.BaseTransform.forward, this.eyes[i].transform.lossyScale);
				Vector3 position2 = this.eyes[i].position;
				this.eyeForwards[i] = (this.eyes[i].InverseTransformPoint(position) - this.eyes[i].InverseTransformPoint(position2)).normalized;
				this.eyesInitLocalRotations[i] = this.eyes[i].localRotation;
				this.eyesLerpRotations[i] = this.eyes[i].rotation;
			}
			this.headForward = Quaternion.FromToRotation(this.GetHeadReference().InverseTransformDirection(this.BaseTransform.forward), Vector3.forward) * Vector3.forward;
		}

		// Token: 0x0600883C RID: 34876 RVA: 0x0030593C File Offset: 0x00303B3C
		private void UpdateEyesLogics()
		{
			if (this.CustomEyesLogics)
			{
				return;
			}
			if (this.EyesNoKeyframes)
			{
				for (int i = 0; i < this.eyeForwards.Length; i++)
				{
					this.eyes[i].localRotation = this.eyesInitLocalRotations[i];
				}
			}
			Transform transform = this.EyesTarget;
			if (transform == null)
			{
				if (this.MomentLookTransform != null)
				{
					transform = this.MomentLookTransform;
				}
				else
				{
					transform = this.ObjectToFollow;
				}
			}
			bool flag = false;
			if (transform == null)
			{
				flag = true;
			}
			else if (this.EyesTarget == null && this.LookState != FLookAnimator.EFHeadLookState.ClampedAngle && this.LookState != FLookAnimator.EFHeadLookState.Following)
			{
				flag = true;
			}
			if (flag)
			{
				this.EyesOutOfRangeBlend = Mathf.Max(0f, this.EyesOutOfRangeBlend - this.delta);
			}
			else
			{
				this.EyesOutOfRangeBlend = Mathf.Min(1f, this.EyesOutOfRangeBlend + this.delta);
			}
			this._eyesBlend = this.EyesBlend * this.EyesOutOfRangeBlend * this.LookAnimatorAmount;
			if (this._eyesBlend <= 0f)
			{
				return;
			}
			if (transform != null)
			{
				Vector3 lookStartMeasurePosition = this.GetLookStartMeasurePosition();
				Vector3 eulerAngles = Quaternion.LookRotation(transform.position - lookStartMeasurePosition).eulerAngles;
				Vector3 eulerAngles2 = (this.GetHeadReference().rotation * Quaternion.FromToRotation(this.headForward, Vector3.forward)).eulerAngles;
				Vector2 vector = new Vector3(Mathf.DeltaAngle(eulerAngles.x, eulerAngles2.x), Mathf.DeltaAngle(eulerAngles.y, eulerAngles2.y));
				if (vector.x > this.EyesYRange.y)
				{
					eulerAngles.x = eulerAngles2.x - this.EyesYRange.y;
				}
				else if (vector.x < this.EyesYRange.x)
				{
					eulerAngles.x = eulerAngles2.x - this.EyesYRange.x;
				}
				if (vector.y > -this.EyesXRange.x)
				{
					eulerAngles.y = eulerAngles2.y - this.EyesXRange.y;
				}
				else if (vector.y < -this.EyesXRange.y)
				{
					eulerAngles.y = eulerAngles2.y + this.EyesXRange.y;
				}
				for (int j = 0; j < this.eyes.Length; j++)
				{
					Quaternion rotation = this.eyes[j].rotation;
					Quaternion quaternion = Quaternion.Euler(eulerAngles);
					float d = 1f;
					if (this.eyes[j] == this.LeftEye)
					{
						if (this.InvertLeftEye)
						{
							d = -1f;
						}
					}
					else if (this.eyes[j] == this.RightEye && this.InvertRightEye)
					{
						d = -1f;
					}
					quaternion *= Quaternion.FromToRotation(this.eyeForwards[j], Vector3.forward * d);
					quaternion *= this.eyesInitLocalRotations[j];
					this.eyes[j].rotation = quaternion;
					this.eyes[j].rotation *= Quaternion.Inverse(this.eyesInitLocalRotations[j]);
					if (this.EyesOffsetRotation != Vector3.zero)
					{
						this.eyes[j].rotation *= Quaternion.Euler(this.EyesOffsetRotation);
					}
					if (j == 0)
					{
						if (this.LeftEyeOffsetRotation != Vector3.zero)
						{
							this.eyes[j].rotation *= Quaternion.Euler(this.LeftEyeOffsetRotation);
						}
					}
					else if (j == 1 && this.RightEyeOffsetRotation != Vector3.zero)
					{
						this.eyes[j].rotation *= Quaternion.Euler(this.RightEyeOffsetRotation);
					}
					quaternion = this.eyes[j].rotation;
					this.eyesLerpRotations[j] = Quaternion.Slerp(this.eyesLerpRotations[j], quaternion, this.delta * Mathf.Lerp(2f, 40f, this.EyesSpeed));
					this.eyes[j].rotation = Quaternion.Slerp(rotation, this.eyesLerpRotations[j], this._eyesBlend);
				}
			}
		}

		// Token: 0x0600883D RID: 34877 RVA: 0x00305DBC File Offset: 0x00303FBC
		private void NoddingChangeTargetCalculations(float angleAmount)
		{
			if ((this.nodProgress < this.nodDuration / 10f || this.nodProgress > this.nodDuration * 0.85f) && this.NoddingTransitions != 0f)
			{
				this.nodProgress = 0f;
				this.nodDuration = Mathf.Lerp(1f, 0.45f, this.RotationSpeed / 2.5f);
				if (this.ChangeTargetSmoothing > 0f)
				{
					this.nodDuration *= Mathf.Lerp(1f, 1.55f, this.ChangeTargetSmoothing);
				}
				this.nodDuration *= Mathf.Lerp(0.8f, 1.4f, Mathf.InverseLerp(10f, 140f, angleAmount));
				this.nodPower = Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(8f, 55f, angleAmount));
			}
		}

		// Token: 0x0600883E RID: 34878 RVA: 0x00305EB0 File Offset: 0x003040B0
		private void NoddingCalculations()
		{
			if (this.nodProgress < this.nodDuration)
			{
				if (this.nodProgress < this.nodDuration)
				{
					this.nodProgress += this.delta;
				}
				else
				{
					this.nodProgress = this.nodDuration;
				}
				float num = this.nodProgress / this.nodDuration;
				num = global::FEasing.EaseOutCubic(0f, 1f, num, 1f);
				if (num >= 1f)
				{
					this.nodValue = 0f;
					return;
				}
				this.nodValue = Mathf.Sin(num * 3.1415927f);
			}
		}

		// Token: 0x0600883F RID: 34879 RVA: 0x00305F44 File Offset: 0x00304144
		public void SetRotationSmoothing(float smoothingDuration = 0.5f, float smoothingPower = 2f)
		{
			if (smoothingDuration <= 0f)
			{
				return;
			}
			this.smoothingTimer = smoothingDuration;
			this.smoothingTime = smoothingDuration;
			this.smoothingPower = smoothingPower;
		}

		// Token: 0x06008840 RID: 34880 RVA: 0x00305F64 File Offset: 0x00304164
		private void UpdateSmoothing()
		{
			if (this.smoothingTimer > 0f)
			{
				this.smoothingTimer -= this.delta;
				this.smoothingEffect = 1f + this.smoothingTimer / this.smoothingTime * this.smoothingPower;
				return;
			}
			this.smoothingEffect = 1f;
		}

		// Token: 0x06008841 RID: 34881 RVA: 0x00305FC0 File Offset: 0x003041C0
		private void AnimateBonesUnsynced(Quaternion diffOnMain, Quaternion backTarget, float d)
		{
			if (this.nodValue > 0f && this.BackBonesNod != 0f)
			{
				backTarget *= Quaternion.Euler(this.NodAxis * (this.nodValue * this.nodPower * -this.NoddingTransitions * 40f) * this.BackBonesNod);
			}
			Quaternion targetLook;
			for (int i = 1; i < this.LookBones.Count; i++)
			{
				this.LookBones[i].Transform.localRotation = this.LookBones[i].localStaticRotation;
				targetLook = backTarget * this.LookBones[i].correctionOffsetQ * Quaternion.Inverse(diffOnMain * this.LookBones[i].animatedStaticRotation);
				this.LookBones[i].CalculateMotion(targetLook, this.WeightsMultiplier, d, this.finalMotionWeight);
			}
			this.LookBones[0].Transform.localRotation = this.LookBones[0].localStaticRotation;
			if (this.nodValue <= 0f)
			{
				targetLook = this.targetLookRotation * this.LookBones[0].correctionOffsetQ * Quaternion.Inverse(diffOnMain * this.LookBones[0].animatedStaticRotation);
			}
			else
			{
				targetLook = this.targetLookRotation * this.LookBones[0].correctionOffsetQ * Quaternion.Euler(this.NodAxis * (this.nodValue * this.nodPower * -this.NoddingTransitions * 40f)) * Quaternion.Inverse(diffOnMain * this.LookBones[0].animatedStaticRotation);
			}
			this.LookBones[0].CalculateMotion(targetLook, this.WeightsMultiplier, d, this.finalMotionWeight);
		}

		// Token: 0x06008842 RID: 34882 RVA: 0x003061C4 File Offset: 0x003043C4
		private void AnimateBonesSynced(Quaternion diffOnMain, Quaternion backTarget, float d)
		{
			if (this.nodValue > 0f && this.BackBonesNod != 0f)
			{
				backTarget *= Quaternion.Euler(this.NodAxis * (this.nodValue * this.nodPower * -this.NoddingTransitions * 40f) * this.BackBonesNod);
			}
			Quaternion targetLook;
			for (int i = this.LookBones.Count - 1; i >= 1; i--)
			{
				targetLook = backTarget * this.LookBones[i].correctionOffsetQ * Quaternion.Inverse(diffOnMain * this.LookBones[i].animatedStaticRotation);
				this.LookBones[i].CalculateMotion(targetLook, this.WeightsMultiplier, d, this.finalMotionWeight);
			}
			if (this.nodValue <= 0f)
			{
				targetLook = this.targetLookRotation * this.LookBones[0].correctionOffsetQ * Quaternion.Inverse(diffOnMain * this.LookBones[0].animatedStaticRotation);
			}
			else
			{
				targetLook = this.targetLookRotation * (this.LookBones[0].correctionOffsetQ * Quaternion.Euler(this.NodAxis * (this.nodValue * this.nodPower * -this.NoddingTransitions * 40f))) * Quaternion.Inverse(diffOnMain * this.LookBones[0].animatedStaticRotation);
			}
			this.LookBones[0].CalculateMotion(targetLook, this.WeightsMultiplier, d, this.finalMotionWeight);
		}

		// Token: 0x06008843 RID: 34883 RVA: 0x00306374 File Offset: 0x00304574
		private void AnimateBonesParental(float d)
		{
			float num = this.nodValue * this.nodPower * -this.NoddingTransitions * 40f;
			float num2 = num * this.BackBonesNod;
			bool flag = false;
			if (this.BackBonesAddOffset != Vector3.zero || this.NoddingTransitions != 0f)
			{
				flag = true;
			}
			for (int i = this.LookBones.Count - 1; i >= 1; i--)
			{
				Quaternion quaternion = Quaternion.identity;
				if (flag || this.LookBones[i].correctionOffset != Vector3.zero)
				{
					if (this.ParentalOffsetsV == 2)
					{
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.x + this.LookBones[i].correctionOffset.x + this.NodAxis.x * num2, this.LookBones[i].right);
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.y + this.LookBones[i].correctionOffset.y + this.NodAxis.y * num2, this.LookBones[i].up);
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.z + this.LookBones[i].correctionOffset.z + this.NodAxis.z * num2, this.LookBones[i].forward);
					}
					else if (this.ParentalOffsetsV == 1)
					{
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.x + this.LookBones[i].correctionOffset.x + this.NodAxis.x * num2, this.LookBones[i].Transform.right);
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.y + this.LookBones[i].correctionOffset.y + this.NodAxis.y * num2, this.LookBones[i].Transform.up);
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.z + this.LookBones[i].correctionOffset.z + this.NodAxis.z * num2, this.LookBones[i].Transform.forward);
					}
					else
					{
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.x + this.LookBones[i].correctionOffset.x + this.NodAxis.x * num2, this.BaseTransform.right);
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.y + this.LookBones[i].correctionOffset.y + this.NodAxis.y * num2, this.BaseTransform.up);
						quaternion *= Quaternion.AngleAxis(this.BackBonesAddOffset.z + this.LookBones[i].correctionOffset.z + this.NodAxis.z * num2, this.BaseTransform.forward);
					}
				}
				this.LookBones[i].CalculateMotion(this.targetLookRotation * quaternion, this.WeightsMultiplier, d, this.finalMotionWeight);
			}
			Quaternion quaternion2 = Quaternion.identity;
			if (this.LookBones[0].correctionOffset != Vector3.zero || this.NoddingTransitions != 0f)
			{
				if (this.ParentalOffsetsV == 2)
				{
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.x + this.NodAxis.x * num, this.LookBones[0].Transform.right);
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.y + this.NodAxis.y * num, this.LookBones[0].Transform.up);
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.z + this.NodAxis.z * num, this.LookBones[0].Transform.forward);
				}
				else if (this.ParentalOffsetsV == 1)
				{
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.x + this.NodAxis.x * num, this.LookBones[0].right);
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.y + this.NodAxis.y * num, this.LookBones[0].up);
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.z + this.NodAxis.z * num, this.LookBones[0].forward);
				}
				else
				{
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.x + this.NodAxis.x * num, this.BaseTransform.right);
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.y + this.NodAxis.y * num, this.BaseTransform.up);
					quaternion2 *= Quaternion.AngleAxis(this.LookBones[0].correctionOffset.z + this.NodAxis.z * num, this.BaseTransform.forward);
				}
			}
			this.LookBones[0].CalculateMotion(this.targetLookRotation * quaternion2, this.WeightsMultiplier, d, this.finalMotionWeight);
		}

		// Token: 0x06008844 RID: 34884 RVA: 0x003069FC File Offset: 0x00304BFC
		private void CalculateLookAnimation()
		{
			this._stopLooking = false;
			if (this.FollowMode != FLookAnimator.EFFollowMode.FollowJustPosition && this.ObjectToFollow == null && this.MomentLookTransform == null)
			{
				this._stopLooking = true;
			}
			this.LookPositionUpdate();
			this.LookWhenAboveGoBackCalculations();
			if (this._stopLooking)
			{
				this.finalLookPosition = base.transform.TransformPoint(this.lookFreezeFocusPoint);
			}
			else if (!this.BirdMode)
			{
				this.finalLookPosition = this.smoothLookPosition;
			}
			else
			{
				this.finalLookPosition = this.BirdTargetPosition;
			}
			Vector3 vector2;
			if (this.FixingPreset != FLookAnimator.EFAxisFixOrder.Parental)
			{
				if (this.LookState == FLookAnimator.EFHeadLookState.OutOfMaxDistance)
				{
					this.targetLookAngles = Vector3.MoveTowards(this.targetLookAngles, Vector3.zero, 1f + this.RotationSpeed);
				}
				else
				{
					Vector3 vector = (this.finalLookPosition - this.GetLookStartMeasurePosition()).normalized;
					if (this.usingAxisCorrection)
					{
						vector = this.axisCorrectionMatrix.inverse.MultiplyVector(vector).normalized;
						vector = this.WrapVector(Quaternion.LookRotation(vector, this.axisCorrectionMatrix.MultiplyVector(this.ModelUpAxis).normalized).eulerAngles);
					}
					else
					{
						vector = this.BaseTransform.InverseTransformDirection(vector);
						vector = this.WrapVector(Quaternion.LookRotation(vector, this.BaseTransform.TransformDirection(this.ModelUpAxis)).eulerAngles);
					}
					this.targetLookAngles = vector;
				}
				Vector2 angles = this.targetLookAngles;
				angles = this.LimitAnglesCalculations(angles);
				this.AnimateAnglesTowards(angles);
				if (this.usingAxisCorrection)
				{
					Quaternion rhs = Quaternion.FromToRotation(Vector3.right, Vector3.Cross(Vector3.up, this.ModelForwardAxis));
					vector2 = (Quaternion.Euler(this.finalLookAngles) * rhs * this.BaseTransform.rotation).eulerAngles;
				}
				else
				{
					vector2 = this.finalLookAngles + this.BaseTransform.eulerAngles;
				}
				vector2 += this.RotationOffset;
				vector2 = this.ConvertFlippedAxes(vector2);
			}
			else
			{
				vector2 = this.LookRotationParental((this.finalLookPosition - this.GetLookStartMeasurePosition()).normalized).eulerAngles;
			}
			if (!this._stopLooking)
			{
				this.lookFreezeFocusPoint = this.BaseTransform.InverseTransformPoint(this.finalLookPosition);
			}
			this.targetLookRotation = Quaternion.Euler(vector2);
			this.SetTargetBonesRotations();
		}

		// Token: 0x06008845 RID: 34885 RVA: 0x00306C68 File Offset: 0x00304E68
		private void SetTargetBonesRotations()
		{
			if (this.FixingPreset == FLookAnimator.EFAxisFixOrder.Parental)
			{
				if (this.UltraSmoother <= 0f)
				{
					this.AnimateBonesParental(1f);
					return;
				}
				this.AnimateBonesParental(this.delta * Mathf.Lerp(21f, 3f, this.UltraSmoother));
				return;
			}
			else
			{
				Quaternion backTarget = this.targetLookRotation * Quaternion.Euler(this.BackBonesAddOffset);
				Quaternion diffOnMain = this.BaseTransform.rotation * Quaternion.Inverse(this.rootStaticRotation);
				if (this.UseBoneOffsetRotation)
				{
					if (this.UltraSmoother <= 0f)
					{
						this.AnimateBonesSynced(diffOnMain, backTarget, 1f);
						return;
					}
					this.AnimateBonesSynced(diffOnMain, backTarget, this.delta * Mathf.Lerp(21f, 3f, this.UltraSmoother));
					return;
				}
				else
				{
					if (this.UltraSmoother <= 0f)
					{
						this.AnimateBonesUnsynced(diffOnMain, backTarget, 1f);
						return;
					}
					this.AnimateBonesUnsynced(diffOnMain, backTarget, this.delta * Mathf.Lerp(21f, 3f, this.UltraSmoother));
					return;
				}
			}
		}

		// Token: 0x06008846 RID: 34886 RVA: 0x00306D74 File Offset: 0x00304F74
		private Quaternion LookRotationParental(Vector3 direction)
		{
			if (!this.SyncWithAnimator)
			{
				for (int i = 0; i < this.LookBones.Count; i++)
				{
					this.LookBones[i].Transform.localRotation = this.LookBones[i].localStaticRotation;
				}
			}
			if (this.ParentalReferenceBone == null)
			{
				this._parentalBackParentRot = this.LeadBone.parent.rotation;
			}
			else
			{
				this._parentalBackParentRot = this.ParentalReferenceBone.rotation;
			}
			Vector3 vector = Quaternion.Inverse(this._parentalBackParentRot) * direction.normalized;
			this._parentalAngles.y = FLookAnimator.AngleAroundAxis(this.parentalReferenceLookForward, vector, this.parentalReferenceUp);
			Vector3 axis = Vector3.Cross(this.parentalReferenceUp, vector);
			Vector3 firstDirection = vector - Vector3.Project(vector, this.parentalReferenceUp);
			this._parentalAngles.x = FLookAnimator.AngleAroundAxis(firstDirection, vector, axis);
			this._parentalAngles = this.LimitAnglesCalculations(this._parentalAngles);
			this._parentalAngles = this.AnimateAnglesTowards(this._parentalAngles);
			Vector3 referenceRightDir = Vector3.Cross(this.parentalReferenceUp, this.parentalReferenceLookForward);
			if (this.NoddingTransitions != 0f)
			{
				float num = this.nodValue * this.nodPower * 40f;
				this._parentalAngles.x = this._parentalAngles.x + num * this.BackBonesNod;
			}
			if (this.RotationOffset != Vector3.zero)
			{
				this._parentalAngles += new Vector2(this.RotationOffset.x, this.RotationOffset.y);
			}
			return this.ParentalRotationMaths(referenceRightDir, this._parentalAngles.x, this._parentalAngles.y);
		}

		// Token: 0x06008847 RID: 34887 RVA: 0x00306F38 File Offset: 0x00305138
		private Quaternion ParentalRotationMaths(Vector3 referenceRightDir, float xAngle, float yAngle)
		{
			Vector3 vector = Quaternion.AngleAxis(yAngle, this.parentalReferenceUp) * Quaternion.AngleAxis(xAngle, referenceRightDir) * this.parentalReferenceLookForward;
			Vector3 dynamicReferenceUp = this.parentalReferenceUp;
			Vector3.OrthoNormalize(ref vector, ref dynamicReferenceUp);
			Vector3 forward = vector;
			this.DynamicReferenceUp = dynamicReferenceUp;
			Vector3.OrthoNormalize(ref forward, ref this.DynamicReferenceUp);
			return this._parentalBackParentRot * Quaternion.LookRotation(forward, this.DynamicReferenceUp) * Quaternion.Inverse(this._parentalBackParentRot * Quaternion.LookRotation(this.parentalReferenceLookForward, this.parentalReferenceUp));
		}

		// Token: 0x06008848 RID: 34888 RVA: 0x00306FCC File Offset: 0x003051CC
		private void UpdateCorrectionMatrix()
		{
			if (this.ModelUpAxis != Vector3.up || this.ModelForwardAxis != Vector3.forward)
			{
				this.usingAxisCorrection = true;
				this.axisCorrectionMatrix = Matrix4x4.TRS(this.BaseTransform.position, Quaternion.LookRotation(this.BaseTransform.TransformDirection(this.ModelForwardAxis), this.BaseTransform.TransformDirection(this.ModelUpAxis)), this.BaseTransform.lossyScale);
				return;
			}
			this.usingAxisCorrection = false;
		}

		// Token: 0x06008849 RID: 34889 RVA: 0x00307054 File Offset: 0x00305254
		private IEnumerator AnimatePhysicsClock()
		{
			this.animatePhysicsWorking = true;
			for (;;)
			{
				yield return UnityEngine.CoroutineEx.waitForFixedUpdate;
				this.triggerAnimatePhysics = true;
			}
			yield break;
		}

		// Token: 0x0600884A RID: 34890 RVA: 0x00307064 File Offset: 0x00305264
		private IEnumerator SwitchLookingTransition(float transitionTime, bool enableAnimation, Action callback = null)
		{
			float time = 0f;
			float startBlend = this.LookAnimatorAmount;
			while (time < transitionTime)
			{
				time += this.delta;
				float t = time / transitionTime;
				if (enableAnimation)
				{
					this.LookAnimatorAmount = Mathf.Lerp(startBlend, 1f, t);
				}
				else
				{
					this.LookAnimatorAmount = Mathf.Lerp(startBlend, 0f, t);
				}
				yield return null;
			}
			if (callback != null)
			{
				callback();
			}
			yield break;
		}

		// Token: 0x0600884B RID: 34891 RVA: 0x00307088 File Offset: 0x00305288
		private IEnumerator CResetMomentLookTransform(Transform transform, float time)
		{
			yield return null;
			yield return null;
			yield return UnityEngine.CoroutineEx.waitForSeconds(time);
			yield return null;
			this.MomentLookTransform = transform;
			yield break;
		}

		// Token: 0x0600884C RID: 34892 RVA: 0x003070A8 File Offset: 0x003052A8
		public Vector2 LimitAnglesCalculations(Vector2 angles)
		{
			if (this.LookState == FLookAnimator.EFHeadLookState.OutOfMaxDistance)
			{
				angles = Vector2.MoveTowards(angles, Vector2.zero, 2.75f + this.RotationSpeed);
				return angles;
			}
			this.unclampedLookAngles = angles;
			if (this.LookState != FLookAnimator.EFHeadLookState.OutOfMaxRotation)
			{
				if (Mathf.Abs(angles.y) > this.StopLookingAbove)
				{
					this.LookState = FLookAnimator.EFHeadLookState.OutOfMaxRotation;
					return angles;
				}
			}
			else
			{
				if (Mathf.Abs(angles.y) > this.StopLookingAbove * this.StopLookingAboveFactor)
				{
					angles = Vector3.MoveTowards(angles, Vector2.zero, 2.75f + this.RotationSpeed);
					return angles;
				}
				this.LookState = FLookAnimator.EFHeadLookState.Null;
			}
			if (this.LookState == FLookAnimator.EFHeadLookState.Null)
			{
				this.LookState = FLookAnimator.EFHeadLookState.Following;
			}
			if (this.LookState == FLookAnimator.EFHeadLookState.Following || this.LookState == FLookAnimator.EFHeadLookState.ClampedAngle)
			{
				if (angles.y < this.XRotationLimits.x)
				{
					angles.y = this.GetClampedAngle(this.unclampedLookAngles.y, this.XRotationLimits.x, this.XElasticRange, -1f);
					if (angles.y < this.unclampedLookAngles.y)
					{
						angles.y = this.unclampedLookAngles.y;
					}
					this.LookState = FLookAnimator.EFHeadLookState.ClampedAngle;
				}
				else if (angles.y > this.XRotationLimits.y)
				{
					angles.y = this.GetClampedAngle(this.unclampedLookAngles.y, this.XRotationLimits.y, this.XElasticRange, 1f);
					if (angles.y > this.unclampedLookAngles.y)
					{
						angles.y = this.unclampedLookAngles.y;
					}
					this.LookState = FLookAnimator.EFHeadLookState.ClampedAngle;
				}
				else
				{
					this.LookState = FLookAnimator.EFHeadLookState.Following;
				}
				if (angles.x < this.YRotationLimits.x)
				{
					angles.x = this.GetClampedAngle(angles.x, this.YRotationLimits.x, this.YElasticRange, -1f);
					if (angles.x < this.unclampedLookAngles.x)
					{
						angles.x = this.unclampedLookAngles.x;
					}
					this.LookState = FLookAnimator.EFHeadLookState.ClampedAngle;
				}
				else if (angles.x > this.YRotationLimits.y)
				{
					angles.x = this.GetClampedAngle(angles.x, this.YRotationLimits.y, this.YElasticRange, 1f);
					if (angles.x > this.unclampedLookAngles.x)
					{
						angles.x = this.unclampedLookAngles.x;
					}
					this.LookState = FLookAnimator.EFHeadLookState.ClampedAngle;
				}
				else if (this.LookState != FLookAnimator.EFHeadLookState.ClampedAngle)
				{
					this.LookState = FLookAnimator.EFHeadLookState.Following;
				}
			}
			if (this.StartLookElasticRangeX > 0f)
			{
				float t = Mathf.Abs(angles.y) / this.StartLookElasticRangeX;
				angles.y = Mathf.Lerp(0f, angles.y, t);
			}
			if (this.StartLookElasticRangeY > 0f)
			{
				float t2 = Mathf.Abs(angles.x) / this.StartLookElasticRangeY;
				angles.x = Mathf.Lerp(0f, angles.x, t2);
			}
			if (this.HoldRotateToOppositeUntil > 0f)
			{
				int num = 0;
				if (this._rememberSideLookHorizontalAngle > 0f && this.unclampedLookAngles.y < 0f)
				{
					num = 1;
				}
				else if (this._rememberSideLookHorizontalAngle < 0f && this.unclampedLookAngles.y > 0f)
				{
					num = -1;
				}
				if (num != 0)
				{
					if (num < 0)
					{
						if (this.unclampedLookAngles.y < 180f - this.HoldRotateToOppositeUntil)
						{
							this._rememberSideLookHorizontalAngle = angles.y;
						}
						else
						{
							angles.y = this._rememberSideLookHorizontalAngle;
						}
					}
					else if (-this.unclampedLookAngles.y < 180f - this.HoldRotateToOppositeUntil)
					{
						this._rememberSideLookHorizontalAngle = angles.y;
					}
					else
					{
						angles.y = this._rememberSideLookHorizontalAngle;
					}
				}
				else
				{
					this._rememberSideLookHorizontalAngle = angles.y;
				}
			}
			if (this.LookWhenAbove > 0f)
			{
				this.whenAboveGoBackAngles = angles;
				float num2 = Mathf.Abs(Mathf.DeltaAngle(this._preLookAboveLookAngles.y, angles.y));
				if (num2 < this.animatedLookWhenAbove)
				{
					angles.y = this._preLookAboveLookAngles.y;
				}
				else
				{
					angles.y = Mathf.LerpUnclamped(this._preLookAboveLookAngles.y, angles.y, (num2 - this.animatedLookWhenAbove) / num2);
					this._preLookAboveLookAngles.y = angles.y;
				}
				float num3 = (this.animatedLookWhenAboveVertical > 0f) ? this.animatedLookWhenAboveVertical : this.animatedLookWhenAbove;
				num2 = Mathf.Abs(Mathf.DeltaAngle(this._preLookAboveLookAngles.x, angles.x));
				if (num2 < num3)
				{
					angles.x = this._preLookAboveLookAngles.x;
				}
				else
				{
					angles.x = Mathf.LerpUnclamped(this._preLookAboveLookAngles.x, angles.x, (num2 - num3) / num2);
					this._preLookAboveLookAngles.x = angles.x;
				}
			}
			return angles;
		}

		// Token: 0x0600884D RID: 34893 RVA: 0x0030759C File Offset: 0x0030579C
		public Vector2 AnimateAnglesTowards(Vector2 angles)
		{
			if (!this.usingAxisCorrection)
			{
				Vector3 vector = (this.BaseTransform.rotation * Quaternion.Inverse(this.lastBaseRotation)).eulerAngles;
				vector = this.WrapVector(vector) * this.BaseRotationCompensation;
				this.animatedLookAngles -= vector;
			}
			if (!this.instantRotation)
			{
				switch (this.AnimationStyle)
				{
				case FLookAnimator.EFAnimationStyle.SmoothDamp:
				{
					float num;
					if (this.RotationSpeed < 0.8f)
					{
						num = Mathf.Lerp(0.4f, 0.18f, this.RotationSpeed / 0.8f);
					}
					else if (this.RotationSpeed < 1.7f)
					{
						num = Mathf.Lerp(0.18f, 0.1f, (this.RotationSpeed - 0.8f) / 0.90000004f);
					}
					else if (this.RotationSpeed < 2.15f)
					{
						num = Mathf.Lerp(0.1f, 0.05f, (this.RotationSpeed - 1.7f) / 0.45000005f);
					}
					else
					{
						num = Mathf.Lerp(0.05f, 0.02f, (this.RotationSpeed - 2.15f) / 0.3499999f);
					}
					num *= this.smoothingEffect;
					float maxSpeed;
					if (this.MaxRotationSpeed >= 2.5f)
					{
						maxSpeed = float.PositiveInfinity;
					}
					else if (this.MaxRotationSpeed < 0.8f)
					{
						maxSpeed = Mathf.Lerp(100f, 430f, this.MaxRotationSpeed / 0.8f);
					}
					else if (this.MaxRotationSpeed < 1.7f)
					{
						maxSpeed = Mathf.Lerp(430f, 685f, (this.MaxRotationSpeed - 0.8f) / 0.90000004f);
					}
					else
					{
						maxSpeed = Mathf.Lerp(685f, 1250f, (this.MaxRotationSpeed - 1.7f) / 0.79999995f);
					}
					this.animatedLookAngles = Vector3.SmoothDamp(this.animatedLookAngles, angles, ref this._velo_animatedLookAngles, num, maxSpeed, this.delta);
					break;
				}
				case FLookAnimator.EFAnimationStyle.FastLerp:
				{
					float num2;
					if (this.RotationSpeed < 0.8f)
					{
						num2 = Mathf.Lerp(2.85f, 4.5f, this.RotationSpeed / 0.8f);
					}
					else if (this.RotationSpeed < 1.7f)
					{
						num2 = Mathf.Lerp(4.5f, 10f, (this.RotationSpeed - 0.8f) / 0.90000004f);
					}
					else if (this.RotationSpeed < 2.15f)
					{
						num2 = Mathf.Lerp(10f, 14f, (this.RotationSpeed - 1.7f) / 0.45000005f);
					}
					else
					{
						num2 = Mathf.Lerp(14f, 25f, (this.RotationSpeed - 2.15f) / 0.3499999f);
					}
					num2 /= this.smoothingEffect;
					Vector3 a = Vector3.Lerp(this.animatedLookAngles, angles, num2 * this.delta);
					if (this.MaxRotationSpeed < 2.5f)
					{
						float num3;
						if (this.MaxRotationSpeed < 1.1f)
						{
							num3 = Mathf.Lerp(5f, 9f, this.MaxRotationSpeed / 1.1f);
						}
						else if (this.MaxRotationSpeed < 1.7f)
						{
							num3 = Mathf.Lerp(9f, 20f, (this.MaxRotationSpeed - 1.1f) / 0.6f);
						}
						else
						{
							num3 = Mathf.Lerp(20f, 45f, (this.MaxRotationSpeed - 1.7f) / 0.79999995f);
						}
						float num4 = Vector3.Distance(a, this.animatedLookAngles);
						if (num4 > num3)
						{
							num2 /= 1f + (num4 - num3) / 3f;
						}
						a = Vector3.Lerp(this.animatedLookAngles, angles, num2 * this.delta);
					}
					this.animatedLookAngles = a;
					break;
				}
				case FLookAnimator.EFAnimationStyle.Linear:
					this.animatedLookAngles = Vector3.MoveTowards(this.animatedLookAngles, angles, this.delta * (0.2f + this.RotationSpeed) * 300f);
					break;
				}
			}
			else
			{
				this.animatedLookAngles = angles;
			}
			this.finalLookAngles = Vector3.LerpUnclamped(Vector3.zero, this.animatedLookAngles, this.finalMotionWeight);
			return this.finalLookAngles;
		}

		// Token: 0x0600884E RID: 34894 RVA: 0x003079C4 File Offset: 0x00305BC4
		public Vector3 GetDistanceMeasurePosition()
		{
			return this.BaseTransform.position + this.BaseTransform.TransformVector(this.DistanceMeasurePoint);
		}

		// Token: 0x0600884F RID: 34895 RVA: 0x003079E8 File Offset: 0x00305BE8
		public Vector3 GetLookStartMeasurePosition()
		{
			this._LOG_NoRefs();
			if (!this.AnchorStartLookPoint)
			{
				if (!Application.isPlaying)
				{
					this.LookBones[0].finalRotation = this.LeadBone.transform.rotation;
				}
				return this.LeadBone.position + this.LookBones[0].finalRotation * this.StartLookPointOffset;
			}
			if (this.usingAxisCorrection)
			{
				if (!Application.isPlaying)
				{
					this.UpdateCorrectionMatrix();
				}
				if (this.leadBoneInitLocalOffset == Vector3.zero)
				{
					return this.LeadBone.position + this.axisCorrectionMatrix.MultiplyVector(this.StartLookPointOffset);
				}
				return this.axisCorrectionMatrix.MultiplyPoint(this.leadBoneInitLocalOffset) + this.axisCorrectionMatrix.MultiplyVector(this.StartLookPointOffset);
			}
			else
			{
				if (this.leadBoneInitLocalOffset == Vector3.zero)
				{
					return this.LeadBone.position + this.BaseTransform.TransformVector(this.StartLookPointOffset);
				}
				return this.BaseTransform.TransformPoint(this.leadBoneInitLocalOffset) + this.BaseTransform.TransformVector(this.StartLookPointOffset);
			}
		}

		// Token: 0x06008850 RID: 34896 RVA: 0x00307B28 File Offset: 0x00305D28
		public void RefreshLookStartPositionAnchor()
		{
			if (!this.usingAxisCorrection)
			{
				this.leadBoneInitLocalOffset = this.BaseTransform.InverseTransformPoint(this.LeadBone.position);
			}
			else
			{
				this.leadBoneInitLocalOffset = this.axisCorrectionMatrix.inverse.MultiplyPoint(this.LeadBone.position);
			}
			this.RefreshStartLookPoint = false;
		}

		// Token: 0x06008851 RID: 34897 RVA: 0x00307B88 File Offset: 0x00305D88
		private float GetDistanceMeasure(Vector3 targetPosition)
		{
			if (this.Distance2D)
			{
				Vector3 distanceMeasurePosition = this.GetDistanceMeasurePosition();
				return Vector2.Distance(new Vector2(distanceMeasurePosition.x, distanceMeasurePosition.z), new Vector2(targetPosition.x, targetPosition.z));
			}
			return Vector3.Distance(this.GetDistanceMeasurePosition(), targetPosition);
		}

		// Token: 0x06008852 RID: 34898 RVA: 0x00307BD8 File Offset: 0x00305DD8
		private void UpdateLookAnimatorAmountWeight()
		{
			if (!this._stopLooking && (this.LookState == FLookAnimator.EFHeadLookState.OutOfMaxDistance || this.LookState == FLookAnimator.EFHeadLookState.OutOfMaxRotation || this.LookState == FLookAnimator.EFHeadLookState.Null))
			{
				this._stopLooking = true;
			}
			float num = this.BirdMode ? this.RotationSpeed : 1f;
			if (this._stopLooking)
			{
				this.animatedMotionWeight = Mathf.SmoothDamp(this.animatedMotionWeight, 0f, ref this._velo_animatedMotionWeight, Mathf.Lerp(0.5f, 0.25f, this.RotationSpeed / 2.5f), float.PositiveInfinity, this.delta * num);
			}
			else
			{
				if (this.previousState == FLookAnimator.EFHeadLookState.OutOfMaxRotation)
				{
					this.OnRangeStateChanged();
				}
				this.animatedMotionWeight = Mathf.SmoothDamp(this.animatedMotionWeight, 1f, ref this._velo_animatedMotionWeight, Mathf.Lerp(0.3f, 0.125f, this.RotationSpeed / 2.5f), float.PositiveInfinity, this.delta * num);
			}
			this.finalMotionWeight = this.animatedMotionWeight * this.LookAnimatorAmount;
			if (this.finalMotionWeight > 0.999f)
			{
				this.finalMotionWeight = 1f;
			}
		}

		// Token: 0x06008853 RID: 34899 RVA: 0x00307CF0 File Offset: 0x00305EF0
		private void EndUpdate()
		{
			this.preActiveLookTarget = this.activeLookTarget;
			this.preWeightFaloff = this.FaloffValue;
			this.lastBaseRotation = this.BaseTransform.rotation;
			this.preLookDir = this.GetCurrentHeadForwardDirection();
		}

		// Token: 0x06008854 RID: 34900 RVA: 0x00307D28 File Offset: 0x00305F28
		private void LookPositionUpdate()
		{
			if (this.LookAtPositionSmoother > 0f)
			{
				this.smoothLookPosition = Vector3.SmoothDamp(this.smoothLookPosition, this.activeLookPosition, ref this._velo_smoothLookPosition, this.LookAtPositionSmoother / 2f, float.PositiveInfinity, this.delta);
				return;
			}
			this.smoothLookPosition = this.activeLookPosition;
		}

		// Token: 0x06008855 RID: 34901 RVA: 0x00307D84 File Offset: 0x00305F84
		private void TargetingUpdate()
		{
			this.activeLookTarget = this.GetLookAtTransform();
			this.activeLookPosition = this.GetLookAtPosition();
			if (this.preActiveLookTarget != this.activeLookTarget)
			{
				this.OnTargetChanged();
			}
		}

		// Token: 0x06008856 RID: 34902 RVA: 0x00307DB8 File Offset: 0x00305FB8
		public Vector3 GetLookAtPosition()
		{
			this._LOG_NoRefs();
			if (this.FollowMode == FLookAnimator.EFFollowMode.FollowJustPosition)
			{
				return this.FollowOffset;
			}
			Transform lookAtTransform = this.activeLookTarget;
			if (lookAtTransform == null)
			{
				lookAtTransform = this.GetLookAtTransform();
			}
			if (!lookAtTransform)
			{
				return this.LeadBone.position + this.BaseTransform.TransformVector(this.ModelForwardAxis) * Vector3.Distance(this.LeadBone.position, this.BaseTransform.position);
			}
			if (this.FollowMode == FLookAnimator.EFFollowMode.ToFollowSpaceOffset)
			{
				return lookAtTransform.position + lookAtTransform.TransformVector(this.FollowOffset);
			}
			if (this.FollowMode == FLookAnimator.EFFollowMode.WorldOffset)
			{
				return lookAtTransform.position + this.FollowOffset;
			}
			if (this.FollowMode == FLookAnimator.EFFollowMode.LocalOffset)
			{
				return lookAtTransform.position + this.BaseTransform.TransformVector(this.FollowOffset);
			}
			return lookAtTransform.position;
		}

		// Token: 0x06008857 RID: 34903 RVA: 0x00307EA4 File Offset: 0x003060A4
		public Transform GetLookAtTransform()
		{
			if (this.MomentLookTransform)
			{
				if (!this.wasMomentLookTransform)
				{
					this.OnTargetChanged();
					this.wasMomentLookTransform = true;
				}
				return this.MomentLookTransform;
			}
			if (!this.MomentLookTransform)
			{
				if (this.wasMomentLookTransform)
				{
					this.OnTargetChanged();
					this.wasMomentLookTransform = false;
				}
				if (this.ObjectToFollow)
				{
					return this.ObjectToFollow;
				}
			}
			return null;
		}

		// Token: 0x06008858 RID: 34904 RVA: 0x00307F14 File Offset: 0x00306114
		public Vector3 GetForwardPosition()
		{
			return this.LeadBone.position + this.BaseTransform.TransformDirection(this.ModelForwardAxis);
		}

		// Token: 0x06008859 RID: 34905 RVA: 0x00307F38 File Offset: 0x00306138
		protected void TargetChangedMeasures()
		{
			Vector3 currentHeadForwardDirection = this.GetCurrentHeadForwardDirection();
			Vector3 normalized = this.preLookDir.normalized;
			Vector3 vector = Quaternion.LookRotation(currentHeadForwardDirection).eulerAngles;
			Vector3 vector2 = (normalized == Vector3.zero) ? Vector3.zero : Quaternion.LookRotation(normalized).eulerAngles;
			Vector3 eulerAngles = Quaternion.LookRotation(base.transform.TransformVector(this.ModelForwardAxis)).eulerAngles;
			Vector2 vector3 = new Vector3(Mathf.DeltaAngle(vector.x, eulerAngles.x), Mathf.DeltaAngle(vector.y, eulerAngles.y));
			float num = this.StopLookingAbove;
			if (Mathf.Abs(this.XRotationLimits.x) > this.StopLookingAbove)
			{
				num = Mathf.Abs(this.XRotationLimits.x);
			}
			if (Mathf.Abs(vector3.y) > num)
			{
				vector = eulerAngles;
			}
			else
			{
				if (vector3.y < this.XRotationLimits.x)
				{
					vector.y = eulerAngles.y + this.XRotationLimits.y;
				}
				if (vector3.y > this.XRotationLimits.y)
				{
					vector.y = eulerAngles.y + this.XRotationLimits.x;
				}
				if (vector3.x < this.YRotationLimits.x)
				{
					vector.x = eulerAngles.x + this.XRotationLimits.x;
				}
				if (vector3.x > this.YRotationLimits.y)
				{
					vector.x = eulerAngles.x + this.XRotationLimits.y;
				}
			}
			Vector2 vector4 = new Vector3(Mathf.DeltaAngle(vector.x, vector2.x), Mathf.DeltaAngle(vector.y, vector2.y));
			float num2 = Mathf.Abs(vector4.x) + Mathf.Abs(vector4.y);
			if (this.ChangeTargetSmoothing > 0f && num2 > 20f)
			{
				this.SetRotationSmoothing(Mathf.Lerp(0.15f + this.ChangeTargetSmoothing * 0.25f, 0.4f + this.ChangeTargetSmoothing * 0.2f, Mathf.InverseLerp(20f, 180f, num2)), Mathf.Lerp(0.7f, 3f, this.ChangeTargetSmoothing));
			}
			this.NoddingChangeTargetCalculations(num2);
		}

		// Token: 0x0600885A RID: 34906 RVA: 0x00308194 File Offset: 0x00306394
		private void MaxDistanceCalculations()
		{
			if (this.MaximumDistance > 0f)
			{
				if (this.isLooking)
				{
					if (this.GetDistanceMeasure(this.activeLookPosition) > this.MaximumDistance + this.MaximumDistance * this.MaxOutDistanceFactor)
					{
						this.LookState = FLookAnimator.EFHeadLookState.OutOfMaxDistance;
						this.OnRangeStateChanged();
						if (this.DestroyMomentTargetOnMaxDistance)
						{
							this.ForceDestroyMomentTarget();
							return;
						}
					}
				}
				else if (this.LookState == FLookAnimator.EFHeadLookState.OutOfMaxDistance && this.GetDistanceMeasure(this.activeLookPosition) <= this.MaximumDistance)
				{
					this.LookState = FLookAnimator.EFHeadLookState.Null;
					this.OnRangeStateChanged();
					return;
				}
			}
			else if (this.LookState == FLookAnimator.EFHeadLookState.OutOfMaxDistance)
			{
				this.LookState = FLookAnimator.EFHeadLookState.Null;
			}
		}

		// Token: 0x0600885B RID: 34907 RVA: 0x00308230 File Offset: 0x00306430
		protected virtual void OnTargetChanged()
		{
			this.TargetChangedMeasures();
		}

		// Token: 0x0600885C RID: 34908 RVA: 0x00308238 File Offset: 0x00306438
		protected virtual void OnRangeStateChanged()
		{
			this.TargetChangedMeasures();
		}

		// Token: 0x0600885D RID: 34909 RVA: 0x00308240 File Offset: 0x00306440
		private void BeginStateCheck()
		{
			if (this.activeLookTarget == null)
			{
				this.LookState = FLookAnimator.EFHeadLookState.Null;
			}
			else if (this.LookState == FLookAnimator.EFHeadLookState.Null)
			{
				this.LookState = FLookAnimator.EFHeadLookState.Following;
			}
			this.previousState = this.LookState;
			this.isLooking = (this.LookState != FLookAnimator.EFHeadLookState.OutOfMaxDistance && this.LookState != FLookAnimator.EFHeadLookState.OutOfMaxRotation);
		}

		// Token: 0x0600885E RID: 34910 RVA: 0x003082A0 File Offset: 0x003064A0
		private void LookWhenAboveGoBackCalculations()
		{
			if (this.whenAboveGoBackDuration > 0f)
			{
				if (this.WhenAboveGoBackAfter > 0f)
				{
					this.animatedLookWhenAbove = Mathf.SmoothDamp(this.animatedLookWhenAbove, 0f, ref this._whenAboveGoBackVelo, this.whenAboveGoBackDuration, float.PositiveInfinity, this.delta);
					if (this.animatedLookWhenAbove <= 0.001f)
					{
						this.whenAboveGoBackDuration = 0f;
					}
					if (this.LookWhenAboveVertical <= 0f)
					{
						this.animatedLookWhenAboveVertical = this.animatedLookWhenAbove;
						return;
					}
					this.animatedLookWhenAboveVertical = Mathf.SmoothDamp(this.animatedLookWhenAboveVertical, 0f, ref this._whenAboveGoBackVerticalVelo, this.whenAboveGoBackDuration, float.PositiveInfinity, this.delta);
					return;
				}
			}
			else
			{
				if (this.animatedLookWhenAbove < this.LookWhenAbove)
				{
					this.animatedLookWhenAbove = Mathf.SmoothDamp(this.animatedLookWhenAbove, this.LookWhenAbove, ref this._whenAboveGoBackVelo, this.whenAboveGoBackDuration, float.PositiveInfinity, this.delta);
				}
				if (this.LookWhenAboveVertical <= 0f)
				{
					this.animatedLookWhenAboveVertical = this.animatedLookWhenAbove;
				}
				else if (this.animatedLookWhenAboveVertical < this.LookWhenAboveVertical)
				{
					this.animatedLookWhenAboveVertical = Mathf.SmoothDamp(this.animatedLookWhenAboveVertical, this.LookWhenAboveVertical, ref this._whenAboveGoBackVerticalVelo, this.whenAboveGoBackDuration, float.PositiveInfinity, this.delta);
				}
				if (this.WhenAboveGoBackAfter > 0f)
				{
					float value = Mathf.Abs(this._preLookAboveLookAngles.x - this.whenAboveGoBackAngles.x) + Mathf.Abs(this._preLookAboveLookAngles.y - this.whenAboveGoBackAngles.y);
					this.whenAboveGoBackTimer += this.delta * Mathf.Lerp(0f, 1f, Mathf.InverseLerp(this.LookWhenAbove / 5f, this.LookWhenAbove, value));
					if (this.whenAboveGoBackTimer > this.WhenAboveGoBackAfter)
					{
						this.whenAboveGoBackTimer = 0f;
						this.whenAboveGoBackDuration = this.WhenAboveGoBackDuration;
					}
				}
			}
		}

		// Token: 0x0600885F RID: 34911 RVA: 0x00308498 File Offset: 0x00306698
		private void PreCalibrateBones()
		{
			if (!this.Calibration)
			{
				return;
			}
			for (int i = 0; i < this.LookBones.Count; i++)
			{
				this.LookBones[i].Transform.localRotation = this.LookBones[i].initLocalRot;
			}
		}

		// Token: 0x06008860 RID: 34912 RVA: 0x003084EC File Offset: 0x003066EC
		private void CalibrateBones()
		{
			if (this.OverrideRotations > 0f)
			{
				for (int i = 0; i < this.LookBones.Count; i++)
				{
					this.LookBones[i].Transform.localRotation = Quaternion.LerpUnclamped(this.LookBones[i].Transform.localRotation, this.LookBones[i].initLocalRot, this.OverrideRotations * this.LookAnimatorAmount);
				}
			}
			if (this.ConstantParentalAxisUpdate)
			{
				this.RefreshParentalLookReferenceAxis();
			}
			if (this.RotationSpeed >= 2.5f)
			{
				this.instantRotation = true;
			}
			else
			{
				this.instantRotation = false;
			}
			if (this.refreshReferencePose)
			{
				this.RefreshReferencePose();
			}
			if (this._preBackBonesCount != this.BackBonesCount)
			{
				if (this.BackBonesCount > this._preBackBonesCount)
				{
					for (int j = this._preBackBonesCount; j < this.LookBones.Count; j++)
					{
						this.LookBones[j].RefreshStaticRotation(true);
					}
				}
				this.preWeightFaloff = this.FaloffValue - 0.001f;
				this._preBackBonesCount = this.BackBonesCount;
			}
			for (int k = 0; k < this.CompensationBones.Count; k++)
			{
				if (!(this.CompensationBones[k].Transform == null))
				{
					this.CompensationBones[k].RefreshCompensationFrame();
					this.CompensationBones[k].CheckForZeroKeyframes();
				}
			}
			if (!this.BigAngleAutomation)
			{
				if (this.AutoBackbonesWeights)
				{
					if (this.FaloffValue != this.preWeightFaloff)
					{
						this.SetAutoWeightsDefault();
					}
				}
				else
				{
					this.RefreshBoneMotionWeights();
				}
				this.LookBones[0].motionWeight = this.LookBones[0].lookWeight;
			}
			else
			{
				this.UpdateAutomationWeights();
			}
			switch (this.DeltaType)
			{
			case FLookAnimator.EFDeltaType.DeltaTime:
				this.delta = Time.deltaTime;
				break;
			case FLookAnimator.EFDeltaType.SmoothDeltaTime:
				this.delta = Time.smoothDeltaTime;
				break;
			case FLookAnimator.EFDeltaType.UnscaledDeltaTime:
				this.delta = Time.unscaledDeltaTime;
				break;
			case FLookAnimator.EFDeltaType.FixedDeltaTime:
				this.delta = Time.fixedDeltaTime;
				break;
			}
			this.delta *= this.SimulationSpeed;
			if (this.RefreshStartLookPoint)
			{
				this.RefreshLookStartPositionAnchor();
			}
			this.changeTargetSmootherWeight = Mathf.Min(1f, this.changeTargetSmootherWeight + this.delta * 0.6f);
			this.changeTargetSmootherBones = Mathf.Min(1f, this.changeTargetSmootherBones + this.delta * 0.6f);
		}

		// Token: 0x06008861 RID: 34913 RVA: 0x0030876C File Offset: 0x0030696C
		private void ChangeBonesRotations()
		{
			for (int i = 0; i < this.LookBones.Count; i++)
			{
				this.LookBones[i].Transform.rotation = this.LookBones[i].finalRotation;
			}
			this.LookBones[0].Transform.rotation = this.LookBones[0].finalRotation;
			if (this.BigAngleAutomationCompensation)
			{
				float t = Mathf.InverseLerp(45f, 170f, Mathf.Abs(this.unclampedLookAngles.y));
				this.targetCompensationWeight = Mathf.Lerp(this.CompensationWeight, this.CompensationWeightB, t);
				this.targetCompensationPosWeight = Mathf.Lerp(this.CompensatePositions, this.CompensatePositionsB, t);
			}
			else
			{
				this.targetCompensationWeight = this.CompensationWeight;
				this.targetCompensationPosWeight = this.CompensatePositions;
			}
			for (int j = 0; j < this.CompensationBones.Count; j++)
			{
				if (!(this.CompensationBones[j].Transform == null))
				{
					this.CompensationBones[j].SetRotationCompensation(this.targetCompensationWeight);
					this.CompensationBones[j].SetPositionCompensation(this.targetCompensationPosWeight);
				}
			}
			if (this.UseBoneOffsetRotation)
			{
				for (int k = 0; k < this.LookBones.Count; k++)
				{
					this.LookBones[k].lastFinalLocalRotation = this.LookBones[k].Transform.localRotation;
				}
			}
		}

		// Token: 0x06008862 RID: 34914 RVA: 0x003088F4 File Offset: 0x00306AF4
		private void CheckOverrideReference()
		{
			if (this.overrideRefInitialized)
			{
				return;
			}
			GameObject gameObject = new GameObject(this.LookBones[0].Transform.name + "-Overr");
			gameObject.transform.SetParent(this.LookBones[0].Transform);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localPosition = Vector3.zero;
			this.headOv = new FIMSpace.FTools.UniRotateBone(gameObject.transform, this.BaseTransform);
			this.headOv.RefreshCustomAxis(Vector3.up, Vector3.forward);
			this.overrideRefInitialized = true;
		}

		// Token: 0x06008863 RID: 34915 RVA: 0x003089A0 File Offset: 0x00306BA0
		private void PostAnimatingTweaks()
		{
			if (this.OverrideHeadForPerfectLookDirection > 0f)
			{
				this.CheckOverrideReference();
				Quaternion rotation = this.LookBones[0].Transform.rotation;
				this.headOv.transform.localRotation = this.headOv.initialLocalRotation;
				Vector3 direction = this.activeLookPosition - this.headOv.transform.position;
				Vector2 customLookAngles = this.headOv.GetCustomLookAngles(direction, this.headOv);
				this.headOv.transform.rotation = this.headOv.RotateCustomAxis(customLookAngles.x + this.RotationOffset.x, customLookAngles.y + this.RotationOffset.y, this.headOv) * this.headOv.transform.rotation;
				this.LookBones[0].Transform.rotation = Quaternion.Lerp(rotation, this.headOv.transform.rotation, this.OverrideHeadForPerfectLookDirection);
			}
		}

		// Token: 0x06008864 RID: 34916 RVA: 0x00308AB0 File Offset: 0x00306CB0
		private void ResetBones(bool onlyIfNull = false)
		{
			if (this.UseBoneOffsetRotation)
			{
				for (int i = 0; i < this.LookBones.Count; i++)
				{
					this.LookBones[i].animatedTargetRotation = Quaternion.identity;
					this.LookBones[i].targetRotation = this.LookBones[i].animatedTargetRotation;
					this.LookBones[i].finalRotation = this.LookBones[i].animatedTargetRotation;
				}
				return;
			}
			for (int j = 0; j < this.LookBones.Count; j++)
			{
				this.LookBones[j].animatedTargetRotation = this.LookBones[j].Transform.rotation;
				this.LookBones[j].targetRotation = this.LookBones[j].animatedTargetRotation;
				this.LookBones[j].finalRotation = this.LookBones[j].animatedTargetRotation;
			}
		}

		// Token: 0x06008865 RID: 34917 RVA: 0x00308BB8 File Offset: 0x00306DB8
		internal void RefreshLookBones()
		{
			if (this.LookBones == null)
			{
				this.LookBones = new List<FLookAnimator.LookBone>();
				this.LookBones.Add(new FLookAnimator.LookBone(null));
			}
			if (this.LookBones.Count == 0)
			{
				this.LookBones.Add(new FLookAnimator.LookBone(null));
			}
			if (this.LookBones.Count > this.BackBonesCount + 1)
			{
				this.LookBones.RemoveRange(this.BackBonesCount + 1, this.LookBones.Count - (this.BackBonesCount + 1));
			}
			if (this.LeadBone)
			{
				if (this.LookBones[0].Transform != this.LeadBone)
				{
					this.LookBones[0] = new FLookAnimator.LookBone(this.LeadBone);
					if (this.BaseTransform)
					{
						this.LookBones[0].RefreshBoneDirections(this.BaseTransform);
					}
				}
				for (int i = 1; i < 1 + this.BackBonesCount; i++)
				{
					if (i >= this.LookBones.Count)
					{
						FLookAnimator.LookBone lookBone = new FLookAnimator.LookBone(this.LookBones[i - 1].Transform.parent);
						this.LookBones.Add(lookBone);
						if (this.BaseTransform)
						{
							lookBone.RefreshBoneDirections(this.BaseTransform);
						}
					}
					else if (this.LookBones[i] == null || this.LookBones[i].Transform == null)
					{
						this.LookBones[i] = new FLookAnimator.LookBone(this.LookBones[i - 1].Transform.parent);
						if (this.BaseTransform)
						{
							this.LookBones[i].RefreshBoneDirections(this.BaseTransform);
						}
					}
				}
				return;
			}
			while (this.LookBones.Count > 1)
			{
				this.LookBones.RemoveAt(this.LookBones.Count - 1);
			}
		}

		// Token: 0x06008866 RID: 34918 RVA: 0x00308DB8 File Offset: 0x00306FB8
		private void RefreshReferencePose()
		{
			for (int i = 0; i < this.LookBones.Count; i++)
			{
				this.LookBones[i].RefreshStaticRotation(!this.MonitorAnimator);
			}
			if (this.MonitorAnimator)
			{
				base.StopCoroutine(this.CRefreshReferencePose());
				base.StartCoroutine(this.CRefreshReferencePose());
			}
			this.refreshReferencePose = false;
		}

		// Token: 0x06008867 RID: 34919 RVA: 0x00308E20 File Offset: 0x00307020
		private IEnumerator CRefreshReferencePose()
		{
			yield return null;
			yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(0.05f);
			if (this._monitorTransitionStart == null)
			{
				this._monitorTransitionStart = new List<Quaternion>();
			}
			if (this._monitorTransitionStart.Count != this.LookBones.Count)
			{
				for (int i = 0; i < this.LookBones.Count; i++)
				{
					this._monitorTransitionStart.Add(this.LookBones[i].animatedStaticRotation);
				}
			}
			for (int j = 0; j < this.LookBones.Count; j++)
			{
				this.LookBones[j].RefreshStaticRotation(false);
			}
			float elapsed = 0f;
			while (elapsed < this.monitorTransitionTime)
			{
				elapsed += this.delta;
				float t = global::FEasing.EaseInOutCubic(0f, 1f, elapsed / this.monitorTransitionTime, 1f);
				for (int k = 0; k < this.LookBones.Count; k++)
				{
					this.LookBones[k].animatedStaticRotation = Quaternion.Slerp(this._monitorTransitionStart[k], this.LookBones[k].targetStaticRotation, t);
				}
				yield return null;
			}
			for (int l = 0; l < this.LookBones.Count; l++)
			{
				this.LookBones[l].animatedStaticRotation = this.LookBones[l].targetStaticRotation;
			}
			yield break;
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06008868 RID: 34920 RVA: 0x00308E30 File Offset: 0x00307030
		// (set) Token: 0x06008869 RID: 34921 RVA: 0x00308E38 File Offset: 0x00307038
		public FLookAnimator.EFHeadLookState LookState { get; protected set; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600886A RID: 34922 RVA: 0x00308E44 File Offset: 0x00307044
		// (set) Token: 0x0600886B RID: 34923 RVA: 0x00308E4C File Offset: 0x0030704C
		public bool initialized { get; protected set; }

		// Token: 0x0600886C RID: 34924 RVA: 0x00308E58 File Offset: 0x00307058
		public void InitializeBaseVariables()
		{
			this._LOG_NoRefs();
			this.LookState = FLookAnimator.EFHeadLookState.Null;
			if (this.AutoBackbonesWeights)
			{
				this.SetAutoWeightsDefault();
			}
			this.ComputeBonesRotationsFixVariables();
			this.InitBirdMode();
			this.ResetBones(false);
			this.smoothLookPosition = this.GetForwardPosition();
			this.lookFreezeFocusPoint = this.BaseTransform.InverseTransformPoint(this.smoothLookPosition);
			this.refreshReferencePose = true;
			this.RefreshStartLookPoint = true;
			this.rootStaticRotation = this.BaseTransform.rotation;
			this._preBackBonesCount = this.BackBonesCount;
			this.lastBaseRotation = this.BaseTransform.rotation;
			for (int i = 0; i < this.LookBones.Count; i++)
			{
				if (this.LookBones[i].correctionOffset == Vector3.zero)
				{
					this.LookBones[i].correctionOffset = Vector3.zero;
				}
				this.LookBones[i].lastKeyframeRotation = this.LookBones[i].Transform.localRotation;
				this.LookBones[i].RefreshBoneDirections(this.BaseTransform);
			}
			this.CheckOverrideReference();
			if (this.UseEyes)
			{
				this.InitEyesModule();
			}
			this.initialized = true;
		}

		// Token: 0x0600886D RID: 34925 RVA: 0x00308F98 File Offset: 0x00307198
		public void FindBaseTransform()
		{
			this.BaseTransform = base.transform;
			if (!base.GetComponentInChildren<Animator>() && !base.GetComponentInChildren<Animation>())
			{
				Debug.LogWarning(base.gameObject.name + " don't have animator. '" + base.name + "' is it root transform for your character?");
			}
		}

		// Token: 0x0600886E RID: 34926 RVA: 0x00308FF0 File Offset: 0x003071F0
		public Vector3 TryFindHeadPositionInTarget(Transform other)
		{
			FLookAnimator component = other.GetComponent<FLookAnimator>();
			if (component && component.LeadBone)
			{
				return component.GetLookStartMeasurePosition();
			}
			Animator componentInChildren = other.GetComponentInChildren<Animator>();
			if (componentInChildren && componentInChildren.isHuman)
			{
				if (componentInChildren.GetBoneTransform(HumanBodyBones.LeftEye))
				{
					return componentInChildren.GetBoneTransform(HumanBodyBones.LeftEye).position;
				}
				if (componentInChildren.GetBoneTransform(HumanBodyBones.Head))
				{
					return componentInChildren.GetBoneTransform(HumanBodyBones.Head).position;
				}
			}
			Renderer componentInChildren2 = other.GetComponentInChildren<Renderer>();
			if (!componentInChildren2 && other.childCount > 0)
			{
				componentInChildren2 = other.GetChild(0).GetComponentInChildren<Renderer>();
			}
			if (componentInChildren2)
			{
				return other.position + other.TransformVector(Vector3.up * (componentInChildren2.bounds.max.y * 0.9f)) + other.TransformVector(Vector3.forward * (componentInChildren2.bounds.max.z * 0.75f));
			}
			return other.position;
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x0600886F RID: 34927 RVA: 0x00309108 File Offset: 0x00307308
		public string EditorIconPath
		{
			get
			{
				if (PlayerPrefs.GetInt("AnimsH", 1) == 0)
				{
					return "";
				}
				return "Look Animator/LookAnimator_SmallIcon";
			}
		}

		// Token: 0x06008870 RID: 34928 RVA: 0x00309124 File Offset: 0x00307324
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x06008871 RID: 34929 RVA: 0x00309128 File Offset: 0x00307328
		private float GetClampedAngle(float current, float limit, float elastic, float sign = 1f)
		{
			if (elastic <= 0f)
			{
				return limit;
			}
			float num = 0f;
			if (elastic > 0f)
			{
				num = global::FEasing.EaseOutCubic(0f, elastic, (current * sign - limit * sign) / (180f + limit * sign), 1f);
			}
			return limit + num * sign;
		}

		// Token: 0x06008872 RID: 34930 RVA: 0x00309178 File Offset: 0x00307378
		private void ComputeBonesRotationsFixVariables()
		{
			if (this.BaseTransform != null)
			{
				Quaternion rotation = this.BaseTransform.rotation;
				this.BaseTransform.rotation = Quaternion.identity;
				this.FromAuto = this.LeadBone.rotation * -Vector3.forward;
				float angle = Quaternion.Angle(Quaternion.identity, this.LeadBone.rotation);
				this.OffsetAuto = Quaternion.AngleAxis(angle, (this.LeadBone.rotation * Quaternion.Inverse(Quaternion.FromToRotation(this.FromAuto, this.ModelForwardAxis))).eulerAngles.normalized).eulerAngles;
				this.BaseTransform.rotation = rotation;
				this.RefreshParentalLookReferenceAxis();
				this.headForward = Quaternion.FromToRotation(this.LeadBone.InverseTransformDirection(this.BaseTransform.TransformDirection(this.ModelForwardAxis.normalized)), Vector3.forward) * Vector3.forward;
				return;
			}
			Debug.LogWarning("Base Transform isn't defined, so we can't use auto correction!");
		}

		// Token: 0x06008873 RID: 34931 RVA: 0x0030928C File Offset: 0x0030748C
		private void RefreshParentalLookReferenceAxis()
		{
			this.parentalReferenceLookForward = Quaternion.Inverse(this.LeadBone.parent.rotation) * this.BaseTransform.rotation * this.ModelForwardAxis.normalized;
			this.parentalReferenceUp = Quaternion.Inverse(this.LeadBone.parent.rotation) * this.BaseTransform.rotation * this.ModelUpAxis.normalized;
		}

		// Token: 0x06008874 RID: 34932 RVA: 0x00309310 File Offset: 0x00307510
		public Vector3 GetCurrentHeadForwardDirection()
		{
			return this.LeadBone.rotation * Quaternion.FromToRotation(this.headForward, Vector3.forward) * Vector3.forward;
		}

		// Token: 0x06008875 RID: 34933 RVA: 0x0030933C File Offset: 0x0030753C
		private void _LOG_NoRefs()
		{
		}

		// Token: 0x06008876 RID: 34934 RVA: 0x00309340 File Offset: 0x00307540
		private void _Debug_Rays()
		{
			if (!this.DebugRays)
			{
				return;
			}
			Debug.DrawRay(this.GetLookStartMeasurePosition() + Vector3.up * 0.01f, Quaternion.Euler(this.finalLookAngles) * this.BaseTransform.TransformDirection(this.ModelForwardAxis), Color.cyan);
		}

		// Token: 0x06008877 RID: 34935 RVA: 0x0030939C File Offset: 0x0030759C
		private Vector3 WrapVector(Vector3 v)
		{
			return new Vector3(FLogicMethods.WrapAngle(v.x), FLogicMethods.WrapAngle(v.y), FLogicMethods.WrapAngle(v.z));
		}

		// Token: 0x06008878 RID: 34936 RVA: 0x003093C4 File Offset: 0x003075C4
		private Vector3 ConvertFlippedAxes(Vector3 rotations)
		{
			if (this.FixingPreset != FLookAnimator.EFAxisFixOrder.Parental)
			{
				if (this.FixingPreset == FLookAnimator.EFAxisFixOrder.FromBased)
				{
					rotations += this.OffsetAuto;
					rotations = (Quaternion.Euler(rotations) * Quaternion.FromToRotation(this.FromAuto, this.ModelForwardAxis)).eulerAngles;
				}
				else
				{
					if (this.FixingPreset == FLookAnimator.EFAxisFixOrder.FullManual)
					{
						rotations.x *= this.RotCorrectionMultiplier.x;
						rotations.y *= this.RotCorrectionMultiplier.y;
						rotations.z *= this.RotCorrectionMultiplier.z;
						return (Quaternion.Euler(rotations) * Quaternion.FromToRotation(this.ManualFromAxis, this.ManualToAxis)).eulerAngles;
					}
					if (this.FixingPreset == FLookAnimator.EFAxisFixOrder.ZYX)
					{
						return Quaternion.Euler(rotations.z, rotations.y - 90f, -rotations.x - 90f).eulerAngles;
					}
				}
			}
			return rotations;
		}

		// Token: 0x06008879 RID: 34937 RVA: 0x003094C8 File Offset: 0x003076C8
		public static float AngleAroundAxis(Vector3 firstDirection, Vector3 secondDirection, Vector3 axis)
		{
			firstDirection -= Vector3.Project(firstDirection, axis);
			secondDirection -= Vector3.Project(secondDirection, axis);
			return Vector3.Angle(firstDirection, secondDirection) * (float)((Vector3.Dot(axis, Vector3.Cross(firstDirection, secondDirection)) < 0f) ? -1 : 1);
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x0600887A RID: 34938 RVA: 0x00309514 File Offset: 0x00307714
		public bool UseBoneOffsetRotation
		{
			get
			{
				return this.SyncWithAnimator;
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x0600887B RID: 34939 RVA: 0x0030951C File Offset: 0x0030771C
		// (set) Token: 0x0600887C RID: 34940 RVA: 0x0030952C File Offset: 0x0030772C
		[Obsolete("Use LookAnimatorAmount instead, but remember that it works in reversed way -> LookAnimatorAmount 1 = BlendToOriginal 0  and  LookAnimatorAmount 0 = BlendToOriginal 1, simply you can replace it by using '1 - LookAnimatorAmount'")]
		public float BlendToOriginal
		{
			get
			{
				return 1f - this.LookAnimatorAmount;
			}
			set
			{
				this.LookAnimatorAmount = 1f - value;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x0600887D RID: 34941 RVA: 0x0030953C File Offset: 0x0030773C
		// (set) Token: 0x0600887E RID: 34942 RVA: 0x00309544 File Offset: 0x00307744
		[Obsolete("Now using StartLookPointOffset as more responsive naming")]
		public Vector3 LookReferenceOffset
		{
			get
			{
				return this.StartLookPointOffset;
			}
			set
			{
				this.StartLookPointOffset = value;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x0600887F RID: 34943 RVA: 0x00309550 File Offset: 0x00307750
		// (set) Token: 0x06008880 RID: 34944 RVA: 0x00309558 File Offset: 0x00307758
		[Obsolete("Now using AnchorStartLookPoint as more responsive naming")]
		public bool AnchorReferencePoint
		{
			get
			{
				return this.AnchorStartLookPoint;
			}
			set
			{
				this.AnchorStartLookPoint = value;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06008881 RID: 34945 RVA: 0x00309564 File Offset: 0x00307764
		// (set) Token: 0x06008882 RID: 34946 RVA: 0x0030956C File Offset: 0x0030776C
		[Obsolete("Now using RefreshStartLookPoint as more responsive naming")]
		public bool RefreshAnchor
		{
			get
			{
				return this.RefreshStartLookPoint;
			}
			set
			{
				this.RefreshStartLookPoint = value;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06008883 RID: 34947 RVA: 0x00309578 File Offset: 0x00307778
		// (set) Token: 0x06008884 RID: 34948 RVA: 0x00309580 File Offset: 0x00307780
		[Obsolete("Now using LookWhenAbove as more responsive naming")]
		public float MinHeadLookAngle
		{
			get
			{
				return this.LookWhenAbove;
			}
			set
			{
				this.LookWhenAbove = value;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06008885 RID: 34949 RVA: 0x0030958C File Offset: 0x0030778C
		// (set) Token: 0x06008886 RID: 34950 RVA: 0x00309594 File Offset: 0x00307794
		[Obsolete("Now using StopLookingAbove as more responsive naming")]
		public float MaxRotationDiffrence
		{
			get
			{
				return this.StopLookingAbove;
			}
			set
			{
				this.StopLookingAbove = value;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06008887 RID: 34951 RVA: 0x003095A0 File Offset: 0x003077A0
		// (set) Token: 0x06008888 RID: 34952 RVA: 0x003095A8 File Offset: 0x003077A8
		[Obsolete("Now using SyncWithAnimator as more responsive naming")]
		public bool AnimateWithSource
		{
			get
			{
				return this.SyncWithAnimator;
			}
			set
			{
				this.SyncWithAnimator = value;
			}
		}

		// Token: 0x06008889 RID: 34953 RVA: 0x003095B4 File Offset: 0x003077B4
		private void Reset()
		{
			this.FindBaseTransform();
		}

		// Token: 0x0600888A RID: 34954 RVA: 0x003095BC File Offset: 0x003077BC
		private void Awake()
		{
			this._LOG_NoRefs();
		}

		// Token: 0x0600888B RID: 34955 RVA: 0x003095C4 File Offset: 0x003077C4
		protected virtual void Start()
		{
			this.initialized = false;
			if (!this.StartAfterTPose)
			{
				this.InitializeBaseVariables();
				return;
			}
			this.startAfterTPoseCounter = 0;
		}

		// Token: 0x0600888C RID: 34956 RVA: 0x003095E4 File Offset: 0x003077E4
		public void ResetLook()
		{
			this.ResetBones(false);
			this.finalMotionWeight = 0f;
			this._velo_animatedMotionWeight = 0f;
			this.animatedMotionWeight = 0f;
		}

		// Token: 0x0600888D RID: 34957 RVA: 0x00309610 File Offset: 0x00307810
		private void Tick()
		{
			using (TimeWarning.New("FLookAnimator:Tick", 0))
			{
				if (!this.initialized)
				{
					if (this.StartAfterTPose)
					{
						this.startAfterTPoseCounter++;
						if (this.startAfterTPoseCounter > 6)
						{
							this.InitializeBaseVariables();
						}
					}
					this.updateLookAnimator = false;
				}
				else if (this.OptimizeWithAnimator != null && !this.OptimizeWithAnimator.enabled)
				{
					this.updateLookAnimator = false;
					this.wasUpdating = false;
				}
				else
				{
					if (!this.wasUpdating)
					{
						this.ResetLook();
						this.wasUpdating = true;
					}
					if (this.AnimatePhysics)
					{
						if (!this.animatePhysicsWorking)
						{
							base.StartCoroutine(this.AnimatePhysicsClock());
						}
						if (!this.triggerAnimatePhysics)
						{
							this.updateLookAnimator = false;
							return;
						}
						this.triggerAnimatePhysics = false;
					}
					if (this.finalMotionWeight < 0.01f)
					{
						this.animatedLookAngles = Vector3.zero;
						if (this.LookAnimatorAmount <= 0f)
						{
							this.updateLookAnimator = false;
							return;
						}
					}
					this.UpdateCorrectionMatrix();
					this.updateLookAnimator = true;
					if (!this.AnimatePhysics)
					{
						this.PreCalibrateBones();
					}
				}
			}
		}

		// Token: 0x0600888E RID: 34958 RVA: 0x00309740 File Offset: 0x00307940
		private void FixedTick()
		{
			using (TimeWarning.New("FLookAnimator:FixedTick", 0))
			{
				if (this.updateLookAnimator)
				{
					if (this.AnimatePhysics)
					{
						this.PreCalibrateBones();
					}
				}
			}
		}

		// Token: 0x0600888F RID: 34959 RVA: 0x00309790 File Offset: 0x00307990
		public virtual void LateTick()
		{
			using (TimeWarning.New("FLookAnimator:LateTick", 0))
			{
				if (this.updateLookAnimator)
				{
					this.CalibrateBones();
					this.TargetingUpdate();
					this.BeginStateCheck();
					this.UpdateSmoothing();
					this.MaxDistanceCalculations();
					this.NoddingCalculations();
					this.CalculateLookAnimation();
					this.UpdateLookAnimatorAmountWeight();
					this.ChangeBonesRotations();
					this._Debug_Rays();
					if (this.BirdMode)
					{
						this.CalculateBirdMode();
					}
					if (this.UseEyes)
					{
						this.UpdateEyesLogics();
					}
					this.EndUpdate();
					this.PostAnimatingTweaks();
				}
			}
		}

		// Token: 0x04008226 RID: 33318
		private static ListHashSet<FLookAnimator> components = new ListHashSet<FLookAnimator>();

		// Token: 0x04008228 RID: 33320
		private GameObject generatedMomentTarget;

		// Token: 0x04008229 RID: 33321
		private bool wasMomentLookTransform;

		// Token: 0x0400822A RID: 33322
		[Tooltip("Enabling laggy movement for head and delaying position")]
		public bool BirdMode;

		// Token: 0x0400822B RID: 33323
		private bool birdModeInitialized;

		// Token: 0x0400822C RID: 33324
		[Tooltip("Bird mode laggy movement for neck amount, lowering this value will cause crossfade motion of laggy movement and basic follow rotation")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float LagRotation = 0.85f;

		// Token: 0x0400822D RID: 33325
		[Tooltip("How often should be acquired new target position for laggy movement, time to trigger it will be slightly randomized")]
		[global::FPD_Suffix(0.1f, 1f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float LagEvery = 0.285f;

		// Token: 0x0400822E RID: 33326
		[global::FPD_Percentage(0f, 1f, false, true, "%", false)]
		[Tooltip("Bird mode keeping previous position until distance is reached")]
		public float DelayPosition;

		// Token: 0x0400822F RID: 33327
		[Tooltip("How far distance to go back should have head to move (remind movement of pigeons to yourself)")]
		public float DelayMaxDistance = 0.25111f;

		// Token: 0x04008230 RID: 33328
		[Range(0f, 1f)]
		[Tooltip("How quick head and neck should go back to right position after reaching distance")]
		public float DelayGoSpeed = 0.6f;

		// Token: 0x04008231 RID: 33329
		public Vector3 BirdTargetPosition = Vector3.forward;

		// Token: 0x04008232 RID: 33330
		private Vector3 birdTargetPositionMemory = Vector3.forward;

		// Token: 0x04008233 RID: 33331
		private float lagTimer;

		// Token: 0x04008234 RID: 33332
		private float preWeightFaloff = -1f;

		// Token: 0x04008235 RID: 33333
		private float[] baseWeights;

		// Token: 0x04008236 RID: 33334
		private float[] targetWeights;

		// Token: 0x04008237 RID: 33335
		public bool UseEyes;

		// Token: 0x04008238 RID: 33336
		[Tooltip("Target on which eyes will look, set to null if target should be the same as for head target")]
		public Transform EyesTarget;

		// Token: 0x04008239 RID: 33337
		[Tooltip("Eyes transforms / bones (origin should be in center of the sphere")]
		[Space(4f)]
		public Transform LeftEye;

		// Token: 0x0400823A RID: 33338
		public bool InvertLeftEye;

		// Token: 0x0400823B RID: 33339
		[Tooltip("Eyes transforms / bones (origin should be in center of the sphere")]
		public Transform RightEye;

		// Token: 0x0400823C RID: 33340
		public bool InvertRightEye;

		// Token: 0x0400823D RID: 33341
		[Tooltip("Look clamping reference rotation transform, mostly parent of eye objects. If nothing is assigned then algorithm will use 'Lead Bone' as reference.")]
		public Transform HeadReference;

		// Token: 0x0400823E RID: 33342
		public Vector3 EyesOffsetRotation;

		// Token: 0x0400823F RID: 33343
		public Vector3 LeftEyeOffsetRotation = Vector3.zero;

		// Token: 0x04008240 RID: 33344
		public Vector3 RightEyeOffsetRotation = Vector3.zero;

		// Token: 0x04008241 RID: 33345
		[Range(0f, 1f)]
		[Tooltip("How fast eyes should follow target")]
		public float EyesSpeed = 0.5f;

		// Token: 0x04008242 RID: 33346
		[global::FPD_Percentage(0f, 1f, false, true, "%", false)]
		public float EyesBlend = 1f;

		// Token: 0x04008243 RID: 33347
		[Range(0f, 180f)]
		[Tooltip("In what angle eyes should go back to deafult position")]
		public Vector2 EyesXRange = new Vector2(-60f, 60f);

		// Token: 0x04008244 RID: 33348
		public Vector2 EyesYRange = new Vector2(-50f, 50f);

		// Token: 0x04008245 RID: 33349
		[Tooltip("If your eyes don't have baked keyframes in animation this value should be enabled, otherwise eyes would go crazy")]
		public bool EyesNoKeyframes = true;

		// Token: 0x04008246 RID: 33350
		public bool CustomEyesLogics;

		// Token: 0x04008247 RID: 33351
		private float EyesOutOfRangeBlend = 1f;

		// Token: 0x04008248 RID: 33352
		private Transform[] eyes;

		// Token: 0x04008249 RID: 33353
		private Vector3[] eyeForwards;

		// Token: 0x0400824A RID: 33354
		private Quaternion[] eyesInitLocalRotations;

		// Token: 0x0400824B RID: 33355
		private Quaternion[] eyesLerpRotations;

		// Token: 0x0400824C RID: 33356
		private float _eyesBlend;

		// Token: 0x0400824D RID: 33357
		private Vector3 headForward;

		// Token: 0x0400824E RID: 33358
		[Tooltip("When switching targets character will make small nod to make it look more natural, set higher value for toony effect")]
		[Range(-1f, 1f)]
		public float NoddingTransitions;

		// Token: 0x0400824F RID: 33359
		public Vector3 NodAxis = Vector3.right;

		// Token: 0x04008250 RID: 33360
		[Tooltip("Set zero to use only leading bone, set -1 to 1 to spread this motion over backbones")]
		[Range(-1f, 1f)]
		public float BackBonesNod = 0.15f;

		// Token: 0x04008251 RID: 33361
		private float nodProgress;

		// Token: 0x04008252 RID: 33362
		private float nodValue;

		// Token: 0x04008253 RID: 33363
		private float nodPower;

		// Token: 0x04008254 RID: 33364
		private float nodDuration = 1f;

		// Token: 0x04008255 RID: 33365
		private float smoothingTimer;

		// Token: 0x04008256 RID: 33366
		private float smoothingPower = 1f;

		// Token: 0x04008257 RID: 33367
		private float smoothingTime = 1f;

		// Token: 0x04008258 RID: 33368
		private float smoothingEffect = 1f;

		// Token: 0x04008259 RID: 33369
		public int ParentalOffsetsV = 2;

		// Token: 0x0400825A RID: 33370
		private Vector3 lookFreezeFocusPoint;

		// Token: 0x0400825B RID: 33371
		private Vector3 smoothLookPosition = Vector3.zero;

		// Token: 0x0400825C RID: 33372
		private Vector3 _velo_smoothLookPosition = Vector3.zero;

		// Token: 0x0400825D RID: 33373
		private Vector3 finalLookPosition = Vector3.zero;

		// Token: 0x0400825E RID: 33374
		private bool usingAxisCorrection;

		// Token: 0x0400825F RID: 33375
		private Matrix4x4 axisCorrectionMatrix;

		// Token: 0x04008260 RID: 33376
		private float delta;

		// Token: 0x04008261 RID: 33377
		[Tooltip("If your neck bones are rotated in a wrong way, you can try putting here parent game object of last back bone in chain")]
		public Transform ParentalReferenceBone;

		// Token: 0x04008262 RID: 33378
		private Quaternion _parentalBackParentRot;

		// Token: 0x04008263 RID: 33379
		private Vector2 _parentalAngles = Vector2.zero;

		// Token: 0x04008264 RID: 33380
		private bool animatePhysicsWorking;

		// Token: 0x04008265 RID: 33381
		private bool triggerAnimatePhysics;

		// Token: 0x04008266 RID: 33382
		private int startAfterTPoseCounter;

		// Token: 0x04008267 RID: 33383
		private Vector3 unclampedLookAngles = Vector3.zero;

		// Token: 0x04008268 RID: 33384
		private Vector3 targetLookAngles = Vector3.zero;

		// Token: 0x04008269 RID: 33385
		private Vector3 animatedLookAngles = Vector3.zero;

		// Token: 0x0400826A RID: 33386
		private Vector3 finalLookAngles = Vector3.zero;

		// Token: 0x0400826B RID: 33387
		private Quaternion lastBaseRotation;

		// Token: 0x0400826C RID: 33388
		private Vector3 _preLookAboveLookAngles = Vector3.zero;

		// Token: 0x0400826D RID: 33389
		private Vector3 _velo_animatedLookAngles = Vector3.zero;

		// Token: 0x0400826E RID: 33390
		private float _rememberSideLookHorizontalAngle;

		// Token: 0x0400826F RID: 33391
		private Vector3 leadBoneInitLocalOffset = Vector3.zero;

		// Token: 0x04008270 RID: 33392
		private FLookAnimator.EFHeadLookState previousState;

		// Token: 0x04008271 RID: 33393
		private bool _stopLooking;

		// Token: 0x04008272 RID: 33394
		private Transform activeLookTarget;

		// Token: 0x04008273 RID: 33395
		private Vector3 activeLookPosition;

		// Token: 0x04008274 RID: 33396
		private Transform preActiveLookTarget;

		// Token: 0x04008275 RID: 33397
		private bool isLooking;

		// Token: 0x04008276 RID: 33398
		[Tooltip("If moment transform should be destroyed when max distance range is exceed")]
		public bool DestroyMomentTargetOnMaxDistance = true;

		// Token: 0x04008277 RID: 33399
		private float whenAboveGoBackDuration;

		// Token: 0x04008278 RID: 33400
		private float whenAboveGoBackTimer;

		// Token: 0x04008279 RID: 33401
		private float _whenAboveGoBackVelo;

		// Token: 0x0400827A RID: 33402
		private float _whenAboveGoBackVerticalVelo;

		// Token: 0x0400827B RID: 33403
		private Vector2 whenAboveGoBackAngles;

		// Token: 0x0400827C RID: 33404
		[Tooltip("If you want to remove animator's keyframes and replace them by look animation")]
		[Range(0f, 1f)]
		public float OverrideRotations;

		// Token: 0x0400827D RID: 33405
		private bool overrideRefInitialized;

		// Token: 0x0400827E RID: 33406
		private FIMSpace.FTools.UniRotateBone headOv;

		// Token: 0x0400827F RID: 33407
		private int lastClipHash;

		// Token: 0x04008280 RID: 33408
		private bool refreshReferencePose;

		// Token: 0x04008281 RID: 33409
		private float monitorTransitionTime = 0.8f;

		// Token: 0x04008282 RID: 33410
		private List<Quaternion> _monitorTransitionStart;

		// Token: 0x04008283 RID: 33411
		public int BackBonesCount;

		// Token: 0x04008284 RID: 33412
		public int _preBackBonesCount;

		// Token: 0x04008285 RID: 33413
		public List<FLookAnimator.LookBone> LookBones;

		// Token: 0x04008287 RID: 33415
		[Tooltip("When target to follow is null then head will stop moving instead of going back to look in forward direction")]
		public bool NoTargetHeadStops;

		// Token: 0x04008288 RID: 33416
		private Quaternion targetLookRotation;

		// Token: 0x0400828A RID: 33418
		private float finalMotionWeight = 1f;

		// Token: 0x0400828B RID: 33419
		private float animatedMotionWeight = 1f;

		// Token: 0x0400828C RID: 33420
		private float _velo_animatedMotionWeight = 1f;

		// Token: 0x0400828D RID: 33421
		private float changeTargetSmootherWeight;

		// Token: 0x0400828E RID: 33422
		private float changeTargetSmootherBones;

		// Token: 0x0400828F RID: 33423
		private Vector3 preLookDir;

		// Token: 0x04008290 RID: 33424
		public bool _editor_hideEyes;

		// Token: 0x04008291 RID: 33425
		public string _editor_displayName = "Look Animator 2";

		// Token: 0x04008292 RID: 33426
		public FLookAnimator.EEditorLookCategory _Editor_Category;

		// Token: 0x04008293 RID: 33427
		[Tooltip("Lead / Head bone - head of look chain")]
		public Transform LeadBone;

		// Token: 0x04008294 RID: 33428
		[Tooltip("Base root transform - object which moves / rotates - character transform / game object")]
		public Transform BaseTransform;

		// Token: 0x04008295 RID: 33429
		[Tooltip("Faloff value of how weight of animation should be spread over bones")]
		public float FaloffValue = 0.35f;

		// Token: 0x04008296 RID: 33430
		public float FaloffValueB = 1.1f;

		// Token: 0x04008297 RID: 33431
		[Tooltip("When character is looking far back in big angle or far high, you can automate weights falloff value")]
		public bool BigAngleAutomation;

		// Token: 0x04008298 RID: 33432
		[Tooltip("When character is looking far back in big angle or far high, you can automate compensation values")]
		public bool BigAngleAutomationCompensation;

		// Token: 0x04008299 RID: 33433
		[Tooltip("If bone weights spread should be computed automatically or by hand")]
		public bool AutoBackbonesWeights = true;

		// Token: 0x0400829A RID: 33434
		[Tooltip("When you want use curve for more custom falloff or define it by simple slider - 'FaloffValue'")]
		public bool CurveSpread;

		// Token: 0x0400829B RID: 33435
		[Tooltip("Configurable rotation weight placed over back bones - when you will use for example spine bones, here you can define how much will they rotate towards target in reference to other animated bones")]
		public AnimationCurve BackBonesFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0.1f);

		// Token: 0x0400829C RID: 33436
		[Header("bone is rotated by script (drag & drop here)", order = 3)]
		[Header("If you don't want arms to be rotated when spine", order = 1)]
		public List<FLookAnimator.CompensationBone> CompensationBones = new List<FLookAnimator.CompensationBone>();

		// Token: 0x0400829D RID: 33437
		[Range(0f, 1f)]
		public float CompensationWeight = 0.5f;

		// Token: 0x0400829E RID: 33438
		[Range(0f, 1f)]
		public float CompensationWeightB = 0.5f;

		// Token: 0x0400829F RID: 33439
		[Range(0f, 1f)]
		public float CompensatePositions;

		// Token: 0x040082A0 RID: 33440
		[Range(0f, 1f)]
		public float CompensatePositionsB;

		// Token: 0x040082A1 RID: 33441
		private float targetCompensationWeight = 0.5f;

		// Token: 0x040082A2 RID: 33442
		private float targetCompensationPosWeight;

		// Token: 0x040082A3 RID: 33443
		[Tooltip("Making script start after first frame so initialization will not catch TPose initial bones rotations, which can cause some wrong offsets for rotations")]
		public bool StartAfterTPose = true;

		// Token: 0x040082A4 RID: 33444
		[Tooltip("Update with waiting for fixed update clock")]
		public bool AnimatePhysics;

		// Token: 0x040082A5 RID: 33445
		[Tooltip("If you want look animator to stop computing when choosed animator is not enabled")]
		public Animator OptimizeWithAnimator;

		// Token: 0x040082A6 RID: 33446
		[Tooltip("Object which will be main target of look.\n\nYou can use feature called 'Moment Target' to look at other object for a moment then look back on ObjectToFollow - check LookAnimator.SetMomentLookTarget()")]
		public Transform ObjectToFollow;

		// Token: 0x040082A7 RID: 33447
		[Tooltip("Position offset on 'ObjectToFollow'")]
		public Vector3 FollowOffset;

		// Token: 0x040082A8 RID: 33448
		[Tooltip("If 'FollowOffset' should be world position translation\n\nor target object local space translation\n\nor we don't want to use ObjectToFollow and use just 'FollowOffset' position.")]
		public FLookAnimator.EFFollowMode FollowMode;

		// Token: 0x040082A9 RID: 33449
		[Tooltip("How fast character should rotate towards focus direction.\n\nRotationSpeed = 2.5 -> Instant rotation\n\nIt is speed of transition for look direction (no bones rotations smoothing)")]
		[Range(0f, 2.5f)]
		public float RotationSpeed = 0.65f;

		// Token: 0x040082AA RID: 33450
		private bool instantRotation;

		// Token: 0x040082AB RID: 33451
		[Tooltip("This variable is making rotation animation become very smooth (but also slower).\nIt is enabling smooth rotation transition in bone rotations")]
		[Range(0f, 1f)]
		public float UltraSmoother;

		// Token: 0x040082AC RID: 33452
		[Range(25f, 180f)]
		[Tooltip("If target is too much after transform's back we smooth rotating head back to default animation's rotation")]
		[Header("Look forward if this angle is exceeded", order = 1)]
		public float StopLookingAbove = 180f;

		// Token: 0x040082AD RID: 33453
		[Range(0.1f, 1f)]
		[Tooltip("If object in rotation range should be detected only when is nearer than 'StopLookingAbove' to avoid stuttery target changes")]
		public float StopLookingAboveFactor = 1f;

		// Token: 0x040082AE RID: 33454
		[Tooltip("If your character moves head too fast when loosing / changing target, here you can adjust it")]
		[Range(0f, 1f)]
		public float ChangeTargetSmoothing;

		// Token: 0x040082AF RID: 33455
		[Tooltip("Switch to enable advanced settings for back bones falloff")]
		public bool AdvancedFalloff;

		// Token: 0x040082B0 RID: 33456
		[Tooltip("Max distance to target object to lost interest in it.\nValue = 0 -> Not using distance limits.\nWhen you have moment target - after exceeding distance moment target will be forgotten!")]
		public float MaximumDistance;

		// Token: 0x040082B1 RID: 33457
		[global::FPD_Suffix(0f, 45f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("When Character is looking at something on his back but more on his right he look to right, when target suddenly goes more on his left and again to right very frequently you can set with this variable range from which rotating head to opposide shoulder side should be triggered to prevent strange looking behaviour when looking at dynamic objects")]
		public float HoldRotateToOppositeUntil;

		// Token: 0x040082B2 RID: 33458
		[Range(0f, 1f)]
		[Tooltip("If object in range should be detected only when is nearer than 'MaxDistance' to avoid stuttery target changes")]
		public float MaxOutDistanceFactor;

		// Token: 0x040082B3 RID: 33459
		[Tooltip("If distance should be measured not using Up (y) axis")]
		public bool Distance2D;

		// Token: 0x040082B4 RID: 33460
		[Tooltip("Offsetting point from which we want to measure distance to target")]
		public Vector3 DistanceMeasurePoint;

		// Token: 0x040082B5 RID: 33461
		[Tooltip("Minimum angle needed to trigger head follow movement. Can be useful to make eyes move first and then head when angle is bigger")]
		[global::FPD_Suffix(0f, 45f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float LookWhenAbove;

		// Token: 0x040082B6 RID: 33462
		private float animatedLookWhenAbove;

		// Token: 0x040082B7 RID: 33463
		[Tooltip("Separated start look angle for vertical look axis\n\nWhen Zero it will have same value as 'LookWhenAbove'")]
		[global::FPD_Suffix(0f, 45f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float LookWhenAboveVertical;

		// Token: 0x040082B8 RID: 33464
		private float animatedLookWhenAboveVertical;

		// Token: 0x040082B9 RID: 33465
		[Tooltip("Head going back looking in front of target after this amount of seconds")]
		[global::FPD_Suffix(0f, 3f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float WhenAboveGoBackAfter;

		// Token: 0x040082BA RID: 33466
		[Tooltip("Head going back looking in front of target after this amount of seconds")]
		[global::FPD_Suffix(0f, 3f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float WhenAboveGoBackAfterVertical;

		// Token: 0x040082BB RID: 33467
		[Tooltip("Head going back looking in front of target after this amount of seconds")]
		[global::FPD_Suffix(0.05f, 1f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float WhenAboveGoBackDuration = 0.2f;

		// Token: 0x040082BC RID: 33468
		[Tooltip("Rotating towards target slower when target don't need much angle to look at")]
		[global::FPD_Suffix(0f, 90f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float StartLookElasticRangeX;

		// Token: 0x040082BD RID: 33469
		[Tooltip("Separated elastic start angle for vertical look axis\n\nIf zero then value will be same like 'StartLookElasticRange'")]
		[global::FPD_Suffix(0f, 90f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float StartLookElasticRangeY;

		// Token: 0x040082BE RID: 33470
		[Header("Limits for rotation | Horizontal: X Vertical: Y")]
		public Vector2 XRotationLimits = new Vector2(-80f, 80f);

		// Token: 0x040082BF RID: 33471
		[Tooltip("Making clamp ranges elastic, so when it starts to reach clamp value it slows like muscles needs more effort")]
		[global::FPD_Suffix(0f, 60f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float XElasticRange = 20f;

		// Token: 0x040082C0 RID: 33472
		[Tooltip("When head want go back to default state of looking, it will blend with default animation instead of changing values of rotation variables to go back")]
		public bool LimitHolder = true;

		// Token: 0x040082C1 RID: 33473
		public Vector2 YRotationLimits = new Vector2(-50f, 50f);

		// Token: 0x040082C2 RID: 33474
		[global::FPD_Suffix(0f, 45f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("Making clamp ranges elastic, so when it starts to reach clamp value it slows like muscles needs more effort")]
		public float YElasticRange = 15f;

		// Token: 0x040082C3 RID: 33475
		[Tooltip("You can use this variable to blend intensity of look animator motion over skeleton animation\n\nValue = 1: Animation with Look Animator motion\nValue = 0: Only skeleton animation")]
		[global::FPD_Percentage(0f, 1f, false, true, "%", false)]
		public float LookAnimatorAmount = 1f;

		// Token: 0x040082C4 RID: 33476
		[Tooltip("If head look seems to be calculated like it is not looking from center of head but far from bottom or over it - you can adjust it - check scene view gizmos")]
		public Vector3 StartLookPointOffset;

		// Token: 0x040082C5 RID: 33477
		[Tooltip("Freezes reference start look position in x and z axes to avoid re-reaching max rotation limits when hips etc. are rotating in animation clip.\n\nIf your character is crouching or so, you would like to have this parameter disabled")]
		public bool AnchorStartLookPoint = true;

		// Token: 0x040082C6 RID: 33478
		[Tooltip("In some cases you'll want to refresh anchor position during gameplay to make it more fitting to character's animation poses")]
		public bool RefreshStartLookPoint = true;

		// Token: 0x040082C7 RID: 33479
		[Tooltip("[When some of your bones are rotating making circles]\n\nDon't set hard rotations for bones, use animation rotation and add rotation offset to bones so animation's rotations are animated correctly (useful when using attack animations for example)")]
		public bool SyncWithAnimator = true;

		// Token: 0x040082C8 RID: 33480
		[Tooltip("When using above action, we need to keep remembered rotations of animation clip from first frame, with monitoring we will remember root rotations from each new animation played")]
		public bool MonitorAnimator;

		// Token: 0x040082C9 RID: 33481
		private Quaternion rootStaticRotation;

		// Token: 0x040082CA RID: 33482
		[global::FPD_Percentage(0f, 3f, true, true, "%", false)]
		[Tooltip("When you want create strange effects - this variable will overrotate bones")]
		public float WeightsMultiplier = 1f;

		// Token: 0x040082CB RID: 33483
		[Range(0.1f, 2.5f)]
		[Tooltip("If speed of looking toward target should be limited then lower this value")]
		public float MaxRotationSpeed = 2.5f;

		// Token: 0x040082CC RID: 33484
		[Range(0f, 1f)]
		[Tooltip("When character is rotating and head is rotating with it instead of keep focusing on target, change this value higher")]
		public float BaseRotationCompensation;

		// Token: 0x040082CD RID: 33485
		[Tooltip("If your skeleton have not animated keyframes in animation clip then bones would start doing circles with this option disabled\n\nIn most cases all keyframes are filled, if you're sure for baked keyframes you can disable this option to avoid some not needed calculations")]
		public bool DetectZeroKeyframes = true;

		// Token: 0x040082CE RID: 33486
		[Tooltip("Target position to look can be smoothed out instead of immediate position changes")]
		[Range(0f, 1f)]
		public float LookAtPositionSmoother;

		// Token: 0x040082CF RID: 33487
		[Tooltip("Delta Time for Look Animator calculations")]
		public FLookAnimator.EFDeltaType DeltaType;

		// Token: 0x040082D0 RID: 33488
		[Tooltip("Multiplier for delta time resulting in changed speed of calculations for Look Animator")]
		public float SimulationSpeed = 1f;

		// Token: 0x040082D1 RID: 33489
		[Tooltip("It will make head animation stiff but perfectly looking at target")]
		[Range(0f, 1f)]
		public float OverrideHeadForPerfectLookDirection;

		// Token: 0x040082D2 RID: 33490
		[Tooltip("Resetting bones before animators update to avoid bones twisting if bones are not animated using unity animator")]
		public bool Calibration = true;

		// Token: 0x040082D3 RID: 33491
		[Tooltip("With crazy flipped axes from models done in different modelling softwares, sometimes you have to change axes order for Quaternion.LookRotation to work correctly")]
		public FLookAnimator.EFAxisFixOrder FixingPreset;

		// Token: 0x040082D4 RID: 33492
		[Tooltip("If your model is not facing 'Z' axis (blue) you can adjust it with this value")]
		public Vector3 ModelForwardAxis = Vector3.forward;

		// Token: 0x040082D5 RID: 33493
		[Tooltip("If your model is not pointing up 'Y' axis (green) you can adjust it with this value")]
		public Vector3 ModelUpAxis = Vector3.up;

		// Token: 0x040082D6 RID: 33494
		[Tooltip("Defines model specific bones orientation in order to fix Quaternion.LookRotation axis usage")]
		public Vector3 ManualFromAxis = Vector3.forward;

		// Token: 0x040082D7 RID: 33495
		public Vector3 ManualToAxis = Vector3.forward;

		// Token: 0x040082D8 RID: 33496
		public Vector3 FromAuto;

		// Token: 0x040082D9 RID: 33497
		public Vector3 OffsetAuto;

		// Token: 0x040082DA RID: 33498
		public Vector3 parentalReferenceLookForward;

		// Token: 0x040082DB RID: 33499
		public Vector3 parentalReferenceUp;

		// Token: 0x040082DC RID: 33500
		public Vector3 DynamicReferenceUp;

		// Token: 0x040082DD RID: 33501
		[Tooltip("Additional degrees of rotations for head look - for simple correction, sometimes you have just to rotate head in y axis by 90 degrees")]
		public Vector3 RotationOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x040082DE RID: 33502
		[Tooltip("Additional degrees of rotations for backones - for example when you have wolf and his neck is going up in comparison to keyfarmed animation\nVariable name 'BackBonesAddOffset'")]
		public Vector3 BackBonesAddOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x040082DF RID: 33503
		[Tooltip("[ADVANCED] Axes multiplier for custom fixing flipped armature rotations")]
		public Vector3 RotCorrectionMultiplier = new Vector3(1f, 1f, 1f);

		// Token: 0x040082E0 RID: 33504
		[Tooltip("View debug rays in scene window")]
		public bool DebugRays;

		// Token: 0x040082E1 RID: 33505
		[Tooltip("Animation curve mode for rotating toward target")]
		public FLookAnimator.EFAnimationStyle AnimationStyle;

		// Token: 0x040082E2 RID: 33506
		[Tooltip("Updating reference axis for parental look rotation mode every frame")]
		public bool ConstantParentalAxisUpdate = true;

		// Token: 0x040082E3 RID: 33507
		private bool updateLookAnimator = true;

		// Token: 0x040082E4 RID: 33508
		private bool wasUpdating;

		// Token: 0x0200170F RID: 5903
		[Serializable]
		public class CompensationBone
		{
			// Token: 0x06008892 RID: 34962 RVA: 0x00309BC4 File Offset: 0x00307DC4
			public CompensationBone(Transform t)
			{
				this.Transform = t;
				if (t)
				{
					this.lastKeyframeLocalPosition = t.localPosition;
					this.lastKeyframeLocalRotation = t.localRotation;
				}
			}

			// Token: 0x06008893 RID: 34963 RVA: 0x00309BF4 File Offset: 0x00307DF4
			public void RefreshCompensationFrame()
			{
				this.compensatedPosition = this.Transform.position;
				this.compensatedRotation = this.Transform.rotation;
			}

			// Token: 0x06008894 RID: 34964 RVA: 0x00309C18 File Offset: 0x00307E18
			public void CheckForZeroKeyframes()
			{
				if (this.lastFinalLocalRotation.QIsSame(this.Transform.localRotation))
				{
					this.Transform.localRotation = this.lastKeyframeLocalRotation;
					this.compensatedRotation = this.Transform.rotation;
				}
				else
				{
					this.lastKeyframeLocalRotation = this.Transform.localRotation;
				}
				if (this.lastFinalLocalPosition.VIsSame(this.Transform.localPosition))
				{
					this.Transform.localPosition = this.lastKeyframeLocalPosition;
					this.compensatedPosition = this.Transform.position;
					return;
				}
				this.lastKeyframeLocalPosition = this.Transform.localPosition;
			}

			// Token: 0x06008895 RID: 34965 RVA: 0x00309CC0 File Offset: 0x00307EC0
			public void SetRotationCompensation(float weight)
			{
				if (weight > 0f)
				{
					if (weight >= 1f)
					{
						this.Transform.rotation = this.compensatedRotation;
					}
					else
					{
						this.Transform.rotation = Quaternion.LerpUnclamped(this.Transform.rotation, this.compensatedRotation, weight);
					}
					this.lastFinalLocalRotation = this.Transform.localRotation;
				}
			}

			// Token: 0x06008896 RID: 34966 RVA: 0x00309D24 File Offset: 0x00307F24
			public void SetPositionCompensation(float weight)
			{
				if (weight > 0f)
				{
					if (weight >= 1f)
					{
						this.Transform.position = this.compensatedPosition;
					}
					else
					{
						this.Transform.position = Vector3.LerpUnclamped(this.Transform.position, this.compensatedPosition, weight);
					}
					this.lastFinalLocalPosition = this.Transform.localPosition;
				}
			}

			// Token: 0x040082E5 RID: 33509
			public Transform Transform;

			// Token: 0x040082E6 RID: 33510
			private Vector3 compensatedPosition;

			// Token: 0x040082E7 RID: 33511
			private Quaternion compensatedRotation;

			// Token: 0x040082E8 RID: 33512
			private Quaternion lastFinalLocalRotation;

			// Token: 0x040082E9 RID: 33513
			private Quaternion lastKeyframeLocalRotation;

			// Token: 0x040082EA RID: 33514
			private Vector3 lastFinalLocalPosition;

			// Token: 0x040082EB RID: 33515
			private Vector3 lastKeyframeLocalPosition;
		}

		// Token: 0x02001710 RID: 5904
		[Serializable]
		public class LookBone
		{
			// Token: 0x17000C76 RID: 3190
			// (get) Token: 0x06008897 RID: 34967 RVA: 0x00309D88 File Offset: 0x00307F88
			public Quaternion correctionOffsetQ
			{
				get
				{
					return Quaternion.Euler(this.correctionOffset);
				}
			}

			// Token: 0x06008898 RID: 34968 RVA: 0x00309D98 File Offset: 0x00307F98
			public LookBone(Transform t)
			{
				this.Transform = t;
				this.correctionOffset = Vector3.zero;
				if (t != null)
				{
					this.initLocalPos = t.localPosition;
					this.initLocalRot = t.localRotation;
				}
			}

			// Token: 0x06008899 RID: 34969 RVA: 0x00309E18 File Offset: 0x00308018
			public void RefreshBoneDirections(Transform baseTransform)
			{
				if (this.Transform == null)
				{
					return;
				}
				this.forward = Quaternion.FromToRotation(this.Transform.InverseTransformDirection(baseTransform.forward), Vector3.forward) * Vector3.forward;
				this.up = Quaternion.FromToRotation(this.Transform.InverseTransformDirection(baseTransform.up), Vector3.up) * Vector3.up;
				this.right = Quaternion.FromToRotation(this.Transform.InverseTransformDirection(baseTransform.right), Vector3.right) * Vector3.right;
			}

			// Token: 0x0600889A RID: 34970 RVA: 0x00309EB8 File Offset: 0x003080B8
			public void RefreshStaticRotation(bool hard = true)
			{
				this.targetStaticRotation = this.Transform.rotation;
				if (this.initLocalPos == Vector3.zero)
				{
					this.initLocalPos = this.Transform.localPosition;
				}
				if (hard)
				{
					this.animatedStaticRotation = this.targetStaticRotation;
				}
				this.localStaticRotation = this.Transform.localRotation;
			}

			// Token: 0x0600889B RID: 34971 RVA: 0x00309F1C File Offset: 0x0030811C
			internal void CalculateMotion(Quaternion targetLook, float overallWeightMultiplier, float delta, float mainWeight)
			{
				this.targetRotation = this.GetTargetRot(targetLook, this.motionWeight * overallWeightMultiplier);
				if (delta < 1f)
				{
					this.animatedTargetRotation = Quaternion.LerpUnclamped(this.animatedTargetRotation, this.targetRotation, delta);
				}
				else
				{
					this.animatedTargetRotation = this.targetRotation;
				}
				this.finalRotation = Quaternion.LerpUnclamped(this.Transform.rotation, this.animatedTargetRotation * this.Transform.rotation, mainWeight);
			}

			// Token: 0x0600889C RID: 34972 RVA: 0x00309F9C File Offset: 0x0030819C
			internal Quaternion GetTargetRot(Quaternion targetLook, float weight)
			{
				return Quaternion.LerpUnclamped(Quaternion.identity, targetLook, weight);
			}

			// Token: 0x040082EC RID: 33516
			public Transform Transform;

			// Token: 0x040082ED RID: 33517
			public Quaternion animatedStaticRotation;

			// Token: 0x040082EE RID: 33518
			public Quaternion targetStaticRotation;

			// Token: 0x040082EF RID: 33519
			public Quaternion localStaticRotation;

			// Token: 0x040082F0 RID: 33520
			public Quaternion animatedTargetRotation;

			// Token: 0x040082F1 RID: 33521
			public Quaternion targetRotation;

			// Token: 0x040082F2 RID: 33522
			public Vector3 correctionOffset;

			// Token: 0x040082F3 RID: 33523
			public Quaternion finalRotation;

			// Token: 0x040082F4 RID: 33524
			public Quaternion lastKeyframeRotation;

			// Token: 0x040082F5 RID: 33525
			public Quaternion lastFinalLocalRotation;

			// Token: 0x040082F6 RID: 33526
			public Vector3 forward;

			// Token: 0x040082F7 RID: 33527
			public Vector3 right;

			// Token: 0x040082F8 RID: 33528
			public Vector3 up;

			// Token: 0x040082F9 RID: 33529
			public Vector3 initLocalPos = Vector3.zero;

			// Token: 0x040082FA RID: 33530
			public Quaternion initLocalRot = Quaternion.identity;

			// Token: 0x040082FB RID: 33531
			public Vector3 targetDelayPosition;

			// Token: 0x040082FC RID: 33532
			public Vector3 animatedDelayPosition;

			// Token: 0x040082FD RID: 33533
			public float lookWeight = 1f;

			// Token: 0x040082FE RID: 33534
			public float lookWeightB = 1f;

			// Token: 0x040082FF RID: 33535
			public float motionWeight = 1f;
		}

		// Token: 0x02001711 RID: 5905
		public enum EEditorLookCategory
		{
			// Token: 0x04008301 RID: 33537
			Setup,
			// Token: 0x04008302 RID: 33538
			Tweak,
			// Token: 0x04008303 RID: 33539
			Limit,
			// Token: 0x04008304 RID: 33540
			Features,
			// Token: 0x04008305 RID: 33541
			Corrections
		}

		// Token: 0x02001712 RID: 5906
		public enum EFAxisFixOrder
		{
			// Token: 0x04008307 RID: 33543
			Parental,
			// Token: 0x04008308 RID: 33544
			FromBased,
			// Token: 0x04008309 RID: 33545
			FullManual,
			// Token: 0x0400830A RID: 33546
			ZYX
		}

		// Token: 0x02001713 RID: 5907
		public enum EFHeadLookState
		{
			// Token: 0x0400830C RID: 33548
			Null,
			// Token: 0x0400830D RID: 33549
			Following,
			// Token: 0x0400830E RID: 33550
			OutOfMaxRotation,
			// Token: 0x0400830F RID: 33551
			ClampedAngle,
			// Token: 0x04008310 RID: 33552
			OutOfMaxDistance
		}

		// Token: 0x02001714 RID: 5908
		public enum EFFollowMode
		{
			// Token: 0x04008312 RID: 33554
			FollowObject,
			// Token: 0x04008313 RID: 33555
			LocalOffset,
			// Token: 0x04008314 RID: 33556
			WorldOffset,
			// Token: 0x04008315 RID: 33557
			ToFollowSpaceOffset,
			// Token: 0x04008316 RID: 33558
			FollowJustPosition
		}

		// Token: 0x02001715 RID: 5909
		public enum EFDeltaType
		{
			// Token: 0x04008318 RID: 33560
			DeltaTime,
			// Token: 0x04008319 RID: 33561
			SmoothDeltaTime,
			// Token: 0x0400831A RID: 33562
			UnscaledDeltaTime,
			// Token: 0x0400831B RID: 33563
			FixedDeltaTime
		}

		// Token: 0x02001716 RID: 5910
		public enum EFAnimationStyle
		{
			// Token: 0x0400831D RID: 33565
			SmoothDamp,
			// Token: 0x0400831E RID: 33566
			FastLerp,
			// Token: 0x0400831F RID: 33567
			Linear
		}
	}
}
