using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FIMSpace.AnimationTools;
using FIMSpace.FTools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x02001698 RID: 5784
	[AddComponentMenu("FImpossible Creations/Legs Animator")]
	[HelpURL("https://assetstore.unity.com/packages/tools/animation/legs-animator-154245")]
	[DefaultExecutionOrder(-1301)]
	public class LegsAnimator : MonoBehaviour, IDropHandler, IEventSystemHandler, global::IFHierarchyIcon
	{
		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06008316 RID: 33558 RVA: 0x002E3D34 File Offset: 0x002E1F34
		// (set) Token: 0x06008317 RID: 33559 RVA: 0x002E3D3C File Offset: 0x002E1F3C
		public Vector3 DesiredMovementDirection { get; private set; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06008318 RID: 33560 RVA: 0x002E3D48 File Offset: 0x002E1F48
		// (set) Token: 0x06008319 RID: 33561 RVA: 0x002E3D50 File Offset: 0x002E1F50
		public bool usingCustomDesiredMovementDirection { get; private set; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600831A RID: 33562 RVA: 0x002E3D5C File Offset: 0x002E1F5C
		public bool IsRagdolled
		{
			get
			{
				return this._ragdolled;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x0600831B RID: 33563 RVA: 0x002E3D64 File Offset: 0x002E1F64
		// (set) Token: 0x0600831C RID: 33564 RVA: 0x002E3D6C File Offset: 0x002E1F6C
		public float RagdolledTime { get; private set; }

		// Token: 0x0600831D RID: 33565 RVA: 0x002E3D78 File Offset: 0x002E1F78
		public void User_SetIsRagdolled(bool isRagdolled)
		{
			if (isRagdolled != this._ragdolled)
			{
				if (this._ragdolled)
				{
					this.OnLegsReactivate();
				}
				this._ragdolled = isRagdolled;
			}
		}

		// Token: 0x0600831E RID: 33566 RVA: 0x002E3D98 File Offset: 0x002E1F98
		public void User_SetDesiredMovementDirection(Vector3 worldDirection)
		{
			this.usingCustomDesiredMovementDirection = true;
			this.DesiredMovementDirection = worldDirection;
		}

		// Token: 0x0600831F RID: 33567 RVA: 0x002E3DA8 File Offset: 0x002E1FA8
		public void User_SetDesiredMovementDirection(Vector3 worldDirection, bool removeYspeed)
		{
			if (removeYspeed)
			{
				worldDirection = this.ToRootLocalSpaceVec(worldDirection);
				worldDirection.y = 0f;
				worldDirection = this.RootToWorldSpaceVec(worldDirection);
			}
			this.User_SetDesiredMovementDirection(worldDirection);
		}

		// Token: 0x06008320 RID: 33568 RVA: 0x002E3DD4 File Offset: 0x002E1FD4
		public void User_SetDesiredMovementDirectionOff()
		{
			this.usingCustomDesiredMovementDirection = false;
		}

		// Token: 0x06008321 RID: 33569 RVA: 0x002E3DE0 File Offset: 0x002E1FE0
		public virtual void Controll_DefineHashes()
		{
			if (this.Mecanim == null)
			{
				return;
			}
			if (!string.IsNullOrWhiteSpace(this.GroundedParameter))
			{
				this._hash_Grounded = Animator.StringToHash(this.GroundedParameter);
			}
			else
			{
				this._hash_Grounded = -1;
			}
			if (!string.IsNullOrWhiteSpace(this.MovingParameter))
			{
				this._hash_Moving = Animator.StringToHash(this.MovingParameter);
				if (this.Mecanim.runtimeAnimatorController != null)
				{
					for (int i = 0; i < this.Mecanim.parameterCount; i++)
					{
						if (this.Mecanim.GetParameter(i).nameHash == this._hash_Moving && this.Mecanim.GetParameter(i).type == AnimatorControllerParameterType.Float)
						{
							this._hash_MovingIsFloat = true;
							break;
						}
					}
				}
			}
			else
			{
				this._hash_Moving = -1;
			}
			if (!string.IsNullOrWhiteSpace(this.SlidingParameter))
			{
				this._hash_Sliding = Animator.StringToHash(this.SlidingParameter);
			}
			else
			{
				this._hash_Sliding = -1;
			}
			if (!string.IsNullOrWhiteSpace(this.RagdolledParameter))
			{
				this._hash_Ragdolled = Animator.StringToHash(this.RagdolledParameter);
				return;
			}
			this._hash_Ragdolled = -1;
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06008322 RID: 33570 RVA: 0x002E3EF8 File Offset: 0x002E20F8
		// (set) Token: 0x06008323 RID: 33571 RVA: 0x002E3F00 File Offset: 0x002E2100
		public bool Helper_WasMoving { get; private set; }

		// Token: 0x06008324 RID: 33572 RVA: 0x002E3F0C File Offset: 0x002E210C
		protected virtual void Controll_Update()
		{
			if (this._hash_Ragdolled != -1)
			{
				this.User_SetIsRagdolled(this.Mecanim.GetBool(this._hash_Ragdolled));
			}
			if (this.IsRagdolled)
			{
				if (this.RagdolledTime < 0f)
				{
					this.RagdolledTime = 0f;
				}
				this.RagdolledTime += this.DeltaTime;
				this.RagdolledDisablerBlend = Mathf.MoveTowards(this.RagdolledDisablerBlend, 0f, this.DeltaTime * 6f);
				this.UpdateBeingRagdolled();
			}
			else
			{
				if (this.RagdolledTime > 0f)
				{
					this.RagdolledTime = 0f;
				}
				this.RagdolledTime -= this.DeltaTime;
				bool flag = false;
				if (this.MinNonRagdolledForBlendOut > 0f)
				{
					if (-this.RagdolledTime > this.MinNonRagdolledForBlendOut)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					float ragdolledDisablerBlend = this.RagdolledDisablerBlend;
					this.RagdolledDisablerBlend = Mathf.MoveTowards(this.RagdolledDisablerBlend, 1f, this.DeltaTime * 4f);
					if (ragdolledDisablerBlend != this.RagdolledDisablerBlend)
					{
						this.UpdateBeingRagdolled();
					}
				}
				else
				{
					this.RagdolledDisablerBlend = Mathf.MoveTowards(this.RagdolledDisablerBlend, 0f, this.DeltaTime * 6f);
				}
			}
			if (this.IsMoving || this.IsMovingBlend > 0.5f)
			{
				this.Helper_WasMoving = true;
			}
			else
			{
				this.Helper_WasMoving = false;
			}
			if (this._hash_Grounded != -1)
			{
				this.User_SetIsGrounded(this.Mecanim.GetBool(this._hash_Grounded));
			}
			if (this._hash_Moving != -1)
			{
				if (this._hash_MovingIsFloat)
				{
					this.User_SetIsMoving(this.Mecanim.GetFloat(this._hash_Moving) > this.ScaleReference * this.User_IsMovingMecanim_NotMovingFloat_Threshold);
				}
				else
				{
					this.User_SetIsMoving(this.Mecanim.GetBool(this._hash_Moving));
				}
			}
			if (this._hash_Sliding != -1)
			{
				this.User_SetIsSliding(this.Mecanim.GetBool(this._hash_Sliding));
			}
			if (this.GlueMode == LegsAnimator.EGlueMode.Automatic)
			{
				if (this.GroundedTime < 0.1f)
				{
					this._glueModeExecuted = LegsAnimator.EGlueMode.Moving;
				}
				else if (this.IsMoving)
				{
					this._glueModeExecuted = LegsAnimator.EGlueMode.Moving;
				}
				else
				{
					this._glueModeExecuted = LegsAnimator.EGlueMode.Idle;
				}
			}
			else
			{
				this._glueModeExecuted = this.GlueMode;
			}
			if (this.IsGrounded && this.GroundedTime < 0.2f)
			{
				this._glueModeExecuted = LegsAnimator.EGlueMode.Moving;
			}
			if (this.IsGrounded)
			{
				if (this.GroundedTime < 0f)
				{
					this.GroundedTime = 0f;
				}
				this.GroundedTime += this.DeltaTime;
			}
			else
			{
				if (this.GroundedTime > 0f)
				{
					this.GroundedTime = 0f;
				}
				this.GroundedTime -= this.DeltaTime;
			}
			if (this.IsMoving)
			{
				if (this.MovingTime < 0f)
				{
					this.MovingTime = 0f;
				}
				this.MovingTime += this.DeltaTime;
			}
			else
			{
				if (this.MovingTime > 0f)
				{
					this.MovingTime = 0f;
				}
				this.MovingTime -= this.DeltaTime;
			}
			if (this.GluingFloorLevelUseOnMoving)
			{
				this._glueingFloorLevel = Mathf.LerpUnclamped(this.GluingFloorLevel, this.GluingFloorLevelOnMoving, this.IsMovingBlend);
			}
			else
			{
				this._glueingFloorLevel = this.GluingFloorLevel;
			}
			if (this.UseStepPointsOverlapRadiusOnMoving)
			{
				this._stepPointsOverlapRadius = Mathf.LerpUnclamped(this.StepPointsOverlapRadius, this.StepPointsOverlapRadiusOnMoving, this.IsMovingBlend);
				return;
			}
			this._stepPointsOverlapRadius = this.StepPointsOverlapRadius;
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06008325 RID: 33573 RVA: 0x002E4280 File Offset: 0x002E2480
		// (set) Token: 0x06008326 RID: 33574 RVA: 0x002E4288 File Offset: 0x002E2488
		public float _stepPointsOverlapRadius { get; private set; }

		// Token: 0x06008327 RID: 33575 RVA: 0x002E4294 File Offset: 0x002E2494
		private void BaseObject_MotionUpdate()
		{
			this.MotionInfluence.Update();
		}

		// Token: 0x06008328 RID: 33576 RVA: 0x002E42A4 File Offset: 0x002E24A4
		private void MotionInfluence_Init()
		{
			this.MotionInfluence.Init(this.BaseTransform);
		}

		// Token: 0x06008329 RID: 33577 RVA: 0x002E42B8 File Offset: 0x002E24B8
		protected virtual void Control_OnLand()
		{
			if (this.StepEventOnLanding)
			{
				float num = float.MaxValue;
				LegsAnimator.Leg leg = null;
				for (int i = 0; i < this.Legs.Count; i++)
				{
					float y = this.ToRootLocalSpace(this.Legs[i]._PreviousFinalIKPos).y;
					if (y < num)
					{
						num = y;
						leg = this.Legs[i];
						this.Legs[i].StepEventSentInCustomWay();
					}
				}
				if (leg != null)
				{
					this.Events_OnStep(leg, 1f, LegsAnimator.EStepType.OnLanding);
				}
			}
		}

		// Token: 0x0600832A RID: 33578 RVA: 0x002E433C File Offset: 0x002E253C
		protected virtual void Control_OnLooseGround()
		{
		}

		// Token: 0x0600832B RID: 33579 RVA: 0x002E4340 File Offset: 0x002E2540
		protected virtual void Control_OnStopMoving()
		{
		}

		// Token: 0x0600832C RID: 33580 RVA: 0x002E4344 File Offset: 0x002E2544
		protected virtual void Control_OnStartMoving()
		{
		}

		// Token: 0x0600832D RID: 33581 RVA: 0x002E4348 File Offset: 0x002E2548
		private void RefreshTargetMovementDirectionHelper()
		{
			if (!this.usingCustomDesiredMovementDirection)
			{
				if (!this.IsMoving)
				{
					this.DesiredMovementDirection = Vector3.zero;
					return;
				}
				if (this.Rigidbody)
				{
					if (this.Rigidbody.velocity.magnitude < this.ScaleReference * 0.1f)
					{
						this.DesiredMovementDirection = Vector3.zero;
						return;
					}
					this.DesiredMovementDirection = this.Rigidbody.velocity.normalized;
				}
			}
		}

		// Token: 0x0600832E RID: 33582 RVA: 0x002E43C4 File Offset: 0x002E25C4
		private void UpdateBeingRagdolled()
		{
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].Leg_UpdateParams();
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x0600832F RID: 33583 RVA: 0x002E43F8 File Offset: 0x002E25F8
		// (set) Token: 0x06008330 RID: 33584 RVA: 0x002E4400 File Offset: 0x002E2600
		private protected bool UseEvents { protected get; private set; }

		// Token: 0x06008331 RID: 33585 RVA: 0x002E440C File Offset: 0x002E260C
		private void Events_TriggerStepUnityEvent()
		{
			this.Event_OnStep.Invoke();
		}

		// Token: 0x06008332 RID: 33586 RVA: 0x002E441C File Offset: 0x002E261C
		private void Events_OnStep(LegsAnimator.Leg leg, float stepFactor = 1f, LegsAnimator.EStepType type = LegsAnimator.EStepType.IdleGluing)
		{
			if (!this.StepEventOnLanding && this.IsGroundedBlend * this.RagdolledDisablerBlend < 0.99f)
			{
				return;
			}
			this.Events_TriggerStepUnityEvent();
			if (this._StepReceiver != null)
			{
				Vector3 position = leg._PreviousFinalIKPos + leg.BoneEnd.TransformVector((leg.AnkleToFeetEnd + leg.AnkleToHeel) * 0.5f);
				Quaternion rotation = Quaternion.LookRotation(leg._PreviousFinalIKRot * leg.IKProcessor.EndIKBone.forward, leg._PreviousFinalIKRot * leg.IKProcessor.EndIKBone.up);
				this._StepReceiver.LegAnimatorStepEvent(leg, stepFactor, leg.Side == LegsAnimator.ELegSide.Right, position, rotation, type);
			}
		}

		// Token: 0x06008333 RID: 33587 RVA: 0x002E44E0 File Offset: 0x002E26E0
		private void Events_OnRaise(LegsAnimator.Leg leg, float distanceToNewLegPosition = 1f, LegsAnimator.EStepType type = LegsAnimator.EStepType.IdleGluing)
		{
			if (!this.StepEventOnLanding && this.IsGroundedBlend * this.RagdolledDisablerBlend < 0.99f)
			{
				return;
			}
			if (this._RaiseReceiver != null)
			{
				Vector3 position = leg._PreviousFinalIKPos + leg.BoneEnd.TransformVector((leg.AnkleToFeetEnd + leg.AnkleToHeel) * 0.5f);
				Quaternion rotation = Quaternion.LookRotation(leg._PreviousFinalIKRot * leg.IKProcessor.EndIKBone.forward, leg._PreviousFinalIKRot * leg.IKProcessor.EndIKBone.up);
				this._RaiseReceiver.LegAnimatorRaiseEvent(leg, distanceToNewLegPosition, leg.Side == LegsAnimator.ELegSide.Right, position, rotation, type);
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06008334 RID: 33588 RVA: 0x002E459C File Offset: 0x002E279C
		// (set) Token: 0x06008335 RID: 33589 RVA: 0x002E45A4 File Offset: 0x002E27A4
		public bool JustGrounded { get; private set; }

		// Token: 0x06008336 RID: 33590 RVA: 0x002E45B0 File Offset: 0x002E27B0
		private void ExtraControls_Update()
		{
			if (this.IsGrounded && this.GroundedTime < 0.2f)
			{
				this.JustGrounded = true;
			}
			else
			{
				this.JustGrounded = false;
			}
			if (this.ReposeGluingAfter > 0f)
			{
				if (this.MotionInfluence.rootOffset.magnitude > this.ScaleReference * 0.05f || this.IsMoving)
				{
					this.reposeGluingTimer = 0f;
					this.reposedGluing = false;
				}
				else
				{
					this.reposeGluingTimer += this.DeltaTime;
				}
				if (!this.reposedGluing && this.reposeGluingTimer > this.ReposeGluingAfter)
				{
					this.IK_TriggerReglue(true);
					this.reposedGluing = true;
				}
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06008337 RID: 33591 RVA: 0x002E4664 File Offset: 0x002E2864
		// (set) Token: 0x06008338 RID: 33592 RVA: 0x002E466C File Offset: 0x002E286C
		public Vector3 IK_CustomIKRotatorVector { get; private set; } = Vector3.zero;

		// Token: 0x06008339 RID: 33593 RVA: 0x002E4678 File Offset: 0x002E2878
		public void DisableCustomIKRotatorVector()
		{
		}

		// Token: 0x0600833A RID: 33594 RVA: 0x002E467C File Offset: 0x002E287C
		public void SetCustomIKRotatorVector(Vector3 localVector)
		{
			this.IK_CustomIKRotatorVector = localVector;
		}

		// Token: 0x0600833B RID: 33595 RVA: 0x002E4688 File Offset: 0x002E2888
		private void InitializeModules()
		{
			bool usingControlModules = false;
			if (this.CustomModules == null)
			{
				return;
			}
			for (int i = this.CustomModules.Count - 1; i >= 0; i--)
			{
				if (this.CustomModules[i] == null)
				{
					this.CustomModules.RemoveAt(i);
				}
				else if (this.CustomModules[i].ModuleReference == null)
				{
					this.CustomModules.RemoveAt(i);
				}
				else
				{
					this.CustomModules[i].PreparePlaymodeModule(this);
					usingControlModules = true;
				}
			}
			this.UsingControlModules = usingControlModules;
		}

		// Token: 0x0600833C RID: 33596 RVA: 0x002E4718 File Offset: 0x002E2918
		private void DisposeModules()
		{
			if (this.CustomModules == null)
			{
				return;
			}
			for (int i = this.CustomModules.Count - 1; i >= 0; i--)
			{
				if (this.CustomModules[i] == null)
				{
					this.CustomModules.RemoveAt(i);
				}
				else if (this.CustomModules[i].ModuleReference == null)
				{
					this.CustomModules.RemoveAt(i);
				}
				else
				{
					this.CustomModules[i].DisposeModule();
				}
			}
		}

		// Token: 0x0600833D RID: 33597 RVA: 0x002E479C File Offset: 0x002E299C
		public T GetModule<T>() where T : LegsAnimatorControlModuleBase
		{
			if (this.CustomModules == null)
			{
				return default(T);
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].ModuleReference is T)
				{
					return this.CustomModules[i].PlaymodeModule as T;
				}
			}
			return default(T);
		}

		// Token: 0x0600833E RID: 33598 RVA: 0x002E4810 File Offset: 0x002E2A10
		public LegsAnimator.LegsAnimatorCustomModuleHelper GetModuleHelper<T>() where T : LegsAnimatorControlModuleBase
		{
			if (this.CustomModules == null)
			{
				return null;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].ModuleReference is T)
				{
					return this.CustomModules[i];
				}
			}
			return null;
		}

		// Token: 0x0600833F RID: 33599 RVA: 0x002E4864 File Offset: 0x002E2A64
		private void Modules_OnReInitialize()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnReInitialize(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008340 RID: 33600 RVA: 0x002E48D0 File Offset: 0x002E2AD0
		private void Modules_Update()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnUpdate(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008341 RID: 33601 RVA: 0x002E493C File Offset: 0x002E2B3C
		private void Modules_UpdateAfterManualChanges()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnValidateAfterManualChanges(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008342 RID: 33602 RVA: 0x002E49A8 File Offset: 0x002E2BA8
		private void Modules_LegBeforeRaycastingUpdate(LegsAnimator.Leg leg)
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.Leg_LatePreRaycastingUpdate(this.CustomModules[i], leg);
				}
			}
		}

		// Token: 0x06008343 RID: 33603 RVA: 0x002E4A14 File Offset: 0x002E2C14
		private void Modules_AfterAnimatorCaptureUpdate()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnAfterAnimatorCaptureUpdate(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008344 RID: 33604 RVA: 0x002E4A80 File Offset: 0x002E2C80
		private void Modules_PreLateUpdate()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnPreLateUpdate(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008345 RID: 33605 RVA: 0x002E4AEC File Offset: 0x002E2CEC
		private void Modules_LateUpdatePreApply()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnLateUpdatePreApply(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008346 RID: 33606 RVA: 0x002E4B58 File Offset: 0x002E2D58
		private void Modules_PostLateUpdate()
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.OnPostLateUpdate(this.CustomModules[i]);
				}
			}
		}

		// Token: 0x06008347 RID: 33607 RVA: 0x002E4BC4 File Offset: 0x002E2DC4
		private void Modules_Leg_LateUpdate(LegsAnimator.Leg leg)
		{
			if (!this.UsingControlModules)
			{
				return;
			}
			if (this.DisableCustomModules)
			{
				return;
			}
			for (int i = 0; i < this.CustomModules.Count; i++)
			{
				if (this.CustomModules[i].Enabled)
				{
					this.CustomModules[i].PlaymodeModule.Leg_LateUpdate(this.CustomModules[i], leg);
				}
			}
		}

		// Token: 0x06008348 RID: 33608 RVA: 0x002E4C30 File Offset: 0x002E2E30
		private void Hips_Calc_UpdateImpulses()
		{
			this._ImpulsesDoLocal = false;
			this._ImpulsesDoWorld = false;
			this._ImpulsesDoHips = false;
			if (this.Impulses.Count == 0)
			{
				return;
			}
			if ((double)this.ImpulsesDurationMultiplier < 0.001)
			{
				this.ImpulsesDurationMultiplier = 1f;
			}
			this._ImpulsesWorldPush = Vector3.zero;
			this._ImpulsesWorldPushInherit = Vector3.zero;
			this._ImpulsesLocalPush = Vector3.zero;
			this._ImpulsesLocalPushInherit = Vector3.zero;
			this._ImpulsesHipsRotation = Vector3.zero;
			Vector3 normalized = this.DesiredMovementDirection.normalized;
			for (int i = 0; i < this.Impulses.Count; i++)
			{
				LegsAnimator.ImpulseExecutor impulseExecutor = this.Impulses[i];
				impulseExecutor.Update(this.DeltaTime / this.ImpulsesDurationMultiplier);
				if (impulseExecutor.WorldTranslation != Vector3.zero)
				{
					Vector3 vector = impulseExecutor.CurrentWorldOffset * this.ImpulsesPowerMultiplier;
					if (impulseExecutor.Elastic <= 0f)
					{
						this._ImpulsesWorldPush += vector;
					}
					else if (impulseExecutor.Elastic >= 1f)
					{
						this._ImpulsesWorldPushInherit += vector;
					}
					else
					{
						this._ImpulsesWorldPush += (1f - impulseExecutor.Elastic) * vector;
						this._ImpulsesWorldPushInherit += impulseExecutor.Elastic * vector;
					}
				}
				if (impulseExecutor.LocalTranslation != Vector3.zero)
				{
					Vector3 vector2 = impulseExecutor.CurrentLocalOffset * (this.ImpulsesPowerMultiplier * this.ScaleReferenceNoScale);
					vector2.y *= impulseExecutor.CurrentLocalYAxisMultiplier;
					bool flag = true;
					if (impulseExecutor.AlignDesired && this.DesiredMovementDirection != Vector3.zero)
					{
						flag = false;
						vector2 = this.BaseTransform.rotation * Quaternion.FromToRotation(this.BaseTransform.forward.normalized, normalized) * vector2;
						if (impulseExecutor.Elastic <= 0f)
						{
							this._ImpulsesWorldPush += vector2;
						}
						else if (impulseExecutor.Elastic >= 1f)
						{
							this._ImpulsesWorldPushInherit += vector2;
						}
						else
						{
							this._ImpulsesWorldPush += (1f - impulseExecutor.Elastic) * vector2;
							this._ImpulsesWorldPushInherit += impulseExecutor.Elastic * vector2;
						}
					}
					if (flag)
					{
						if (impulseExecutor.Elastic <= 0f)
						{
							this._ImpulsesLocalPush += vector2;
						}
						else if (impulseExecutor.Elastic >= 1f)
						{
							this._ImpulsesLocalPushInherit += vector2;
						}
						else
						{
							this._ImpulsesLocalPush += (1f - impulseExecutor.Elastic) * vector2;
							this._ImpulsesLocalPushInherit += impulseExecutor.Elastic * vector2;
						}
					}
				}
				if (impulseExecutor.HipsRotation != Vector3.zero)
				{
					Vector3 hipsRotation = impulseExecutor.HipsRotation;
					if (impulseExecutor.AlignDesired && Vector3.Dot(this.BaseTransform.forward.normalized, normalized) < 0f)
					{
						hipsRotation.z = -hipsRotation.z;
					}
					this._ImpulsesHipsRotation += hipsRotation * (this.ImpulsesPowerMultiplier * impulseExecutor.Evaluation * impulseExecutor.Power);
				}
				this.Impulses[i] = impulseExecutor;
			}
			for (int j = this.Impulses.Count - 1; j >= 0; j--)
			{
				if (this.Impulses[j].Finished)
				{
					this.Impulses.RemoveAt(j);
				}
			}
			if (this._ImpulsesWorldPush != Vector3.zero || this._ImpulsesWorldPushInherit != Vector3.zero)
			{
				this._ImpulsesDoWorld = true;
			}
			if (this._ImpulsesLocalPush != Vector3.zero || this._ImpulsesLocalPushInherit != Vector3.zero)
			{
				this._ImpulsesDoLocal = true;
			}
			if (this._ImpulsesHipsRotation != Vector3.zero)
			{
				this._ImpulsesDoHips = true;
			}
		}

		// Token: 0x06008349 RID: 33609 RVA: 0x002E50A4 File Offset: 0x002E32A4
		private void Hips_Calc_ApplyImpulsesInherit()
		{
			if (this._ImpulsesDoLocal)
			{
				this._Hips_StabilityLocalOffset += this._ImpulsesLocalPushInherit * this._MainBlend;
			}
			if (this._ImpulsesDoWorld)
			{
				this._Hips_StabilityLocalOffset += this.ToRootLocalSpaceVec(this._ImpulsesWorldPushInherit * this._MainBlend);
			}
			if (this._ImpulsesDoHips || this._ImpulsesRotationElastic != Vector3.zero)
			{
				this._Hips_RotationMuscle.Update(this.DeltaTime, this._ImpulsesHipsRotation);
				this._ImpulsesRotationElastic = this._Hips_RotationMuscle.ProceduralEulerAngles;
				this._Hips_Modules_ExtraRotOffset += this._ImpulsesRotationElastic;
			}
		}

		// Token: 0x0600834A RID: 33610 RVA: 0x002E5168 File Offset: 0x002E3368
		private void Hips_Calc_ApplyImpulses()
		{
			if (this._ImpulsesDoLocal)
			{
				this._LastAppliedHipsFinalPosition += this.RootToWorldSpaceVec(this._ImpulsesLocalPush * this._MainBlend);
			}
			if (this._ImpulsesDoWorld)
			{
				this._LastAppliedHipsFinalPosition += this._ImpulsesWorldPush * this._MainBlend;
			}
		}

		// Token: 0x0600834B RID: 33611 RVA: 0x002E51D0 File Offset: 0x002E33D0
		public float GetLandingBoost()
		{
			float result = this.HipsHeightStepSpeed;
			if (this.IsGrounded && this.GroundedTime < 0.2f)
			{
				result = Mathf.Max(this.HipsHeightStepSpeed, Mathf.LerpUnclamped(this.HipsHeightStepSpeed, 0.95f, 0.9f));
			}
			return result;
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x0600834C RID: 33612 RVA: 0x002E521C File Offset: 0x002E341C
		private float HipsBlendWeight
		{
			get
			{
				return this._MainBlend * this.HipsAdjustingBlend * this.HipsHeightStepBlend;
			}
		}

		// Token: 0x0600834D RID: 33613 RVA: 0x002E5234 File Offset: 0x002E3434
		private void Hips_Calc_BodyAdjust()
		{
			if (this.HipsHeightStepBlend <= 0f)
			{
				return;
			}
			float num = this.HipsSetup.CalculateBodyAdjust();
			Vector3 b = Vector3.zero;
			if (num != 0f && !float.IsNaN(num))
			{
				b = this.Up * num;
				this.Hips.position += b;
			}
			if (!this._hipsHubs_using)
			{
				return;
			}
			if (this.HipsHubsBlend < 0.0001f)
			{
				return;
			}
			for (int i = 0; i < this.HipsHubs.Count; i++)
			{
				this.HipsHubs[i]._PreHipsAdjustPosition = this.HipsHubs[i].bone.position;
				float num2 = this.HipsHubs[i].CalculateBodyAdjust();
				if (num2 != 0f && !float.IsNaN(num2))
				{
					Vector3 vector = this.Up * num2;
					vector -= b;
					this.HipsHubs[i].bone.position += vector;
				}
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x0600834E RID: 33614 RVA: 0x002E534C File Offset: 0x002E354C
		public float HipsAdjustingBlend
		{
			get
			{
				if (!this.UseHips)
				{
					return 0f;
				}
				return 1f;
			}
		}

		// Token: 0x0600834F RID: 33615 RVA: 0x002E5364 File Offset: 0x002E3564
		public void Hips_PreLateUpdate()
		{
			if (!this._updateHipsAdjustements)
			{
				return;
			}
			this.HipsSetup.Calibrate();
			this.HipsHubs_CaptureAnimation();
		}

		// Token: 0x06008350 RID: 33616 RVA: 0x002E5380 File Offset: 0x002E3580
		public void Hips_LateUpdate()
		{
			if (!this._updateHipsAdjustements)
			{
				return;
			}
			this.Hips_Calc_BodyAdjust();
		}

		// Token: 0x06008351 RID: 33617 RVA: 0x002E5394 File Offset: 0x002E3594
		public void Hips_PostLateUpdate()
		{
			if (!this._updateHipsAdjustements)
			{
				return;
			}
			this.Hips_Calc_Stabilize();
			this.Hips_Calc_UpdateImpulses();
			this.Hips_Calc_ApplyImpulsesInherit();
			this.Hips_Calc_Elasticity();
			this.Hips_Calc_Apply();
			this.Hips_Calc_ApplyImpulses();
			this.Hips_ApplyTransformations();
		}

		// Token: 0x06008352 RID: 33618 RVA: 0x002E53CC File Offset: 0x002E35CC
		protected virtual void Hips_ApplyTransformations()
		{
			if (float.IsNaN(this._LastAppliedHipsFinalPosition.x) || float.IsNaN(this._LastAppliedHipsFinalPosition.y) || float.IsNaN(this._LastAppliedHipsFinalPosition.z))
			{
				this._LastAppliedHipsFinalPosition = this.RootToWorldSpace(this.HipsSetup.InitHipsPositionRootSpace);
				if (float.IsNaN(this._LastAppliedHipsFinalPosition.x) || float.IsNaN(this._LastAppliedHipsFinalPosition.y) || float.IsNaN(this._LastAppliedHipsFinalPosition.z))
				{
					this._LastAppliedHipsFinalPosition = Vector3.zero;
				}
			}
			if (this._Hips_Modules_ExtraRotOffset != Vector3.zero)
			{
				float num = this._MainBlend * this.ImpulsesPowerMultiplier;
				Vector3 hips_Modules_ExtraRotOffset = this._Hips_Modules_ExtraRotOffset;
				Quaternion quaternion = Quaternion.identity;
				if (hips_Modules_ExtraRotOffset.z != 0f)
				{
					quaternion *= Quaternion.AngleAxis(hips_Modules_ExtraRotOffset.z * num, this.BaseTransform.right);
				}
				if (hips_Modules_ExtraRotOffset.x != 0f)
				{
					quaternion *= Quaternion.AngleAxis(hips_Modules_ExtraRotOffset.x * num, this.BaseTransform.forward);
				}
				if (hips_Modules_ExtraRotOffset.y != 0f)
				{
					quaternion *= Quaternion.AngleAxis(hips_Modules_ExtraRotOffset.y * num, this.BaseTransform.up);
				}
				this._LastAppliedHipsFinalRotationOffset = quaternion;
				Quaternion rotation = quaternion * this.Hips.rotation;
				this.Hips.SetPositionAndRotation(this._LastAppliedHipsFinalPosition, rotation);
			}
			else
			{
				this.Hips.position = this._LastAppliedHipsFinalPosition;
			}
			this._LastAppliedHipsFinalOffset = this._LastAppliedHipsFinalPosition - this.HipsSetup.LastKeyframePosition;
			this.HipsHubs_ApplyTransformations();
			this.Hips_Finalize();
		}

		// Token: 0x06008353 RID: 33619 RVA: 0x002E5584 File Offset: 0x002E3784
		protected virtual void Hips_Finalize()
		{
			this._LastHipsRotationOffsetOutsideInfo = Quaternion.identity;
		}

		// Token: 0x06008354 RID: 33620 RVA: 0x002E5594 File Offset: 0x002E3794
		private void Hips_Calc_Apply()
		{
			this._LastAppliedHipsFinalOffset = Vector3.zero;
			this._LastAppliedHipsFinalRotationOffset = Quaternion.identity;
			this._LastAppliedHipsFinalPosition = this.Hips.position;
			this._LastAppliedHipsStabilityOffset = this._Hips_FinalStabilityOffset * this._MainBlendPlusGrounded * this.HipsAdjustingBlend;
			this._LastAppliedHipsFinalPosition += this._LastAppliedHipsStabilityOffset;
			this._LastAppliedHipsFinalPosition += this._Hips_Modules_ExtraWOffset;
			this._Hips_Modules_ExtraWOffset = Vector3.zero;
		}

		// Token: 0x06008355 RID: 33621 RVA: 0x002E5624 File Offset: 0x002E3824
		protected void Hips_PreCalibrate()
		{
			this._updateHipsAdjustements = true;
			this.HipsSetup.PreCalibrate();
			if (this.Calibrate != LegsAnimator.ECalibrateMode.None && this.SpineBone != null)
			{
				if (this._spineBoneCalibrate.Transform == null)
				{
					this._spineBoneCalibrate = new LegsAnimator.CalibrateTransform(this.SpineBone);
				}
				this._spineBoneCalibrate.Calibrate();
				if (this.ChestBone != null)
				{
					if (this._ChestBoneCalibrate.Transform == null)
					{
						this._ChestBoneCalibrate = new LegsAnimator.CalibrateTransform(this.ChestBone);
					}
					this._ChestBoneCalibrate.Calibrate();
				}
			}
			this.Hips_Calc_PreRefreshVariables();
			this.HipsHubs_PreCalibrate();
		}

		// Token: 0x06008356 RID: 33622 RVA: 0x002E56D4 File Offset: 0x002E38D4
		private void Hips_Calc_Elasticity()
		{
			if (this.HipsSetup.HipsElasticityBlend > 0f)
			{
				Vector3 vector = this.HipsSetup.HipsMuscle.Update(this.DeltaTime, this._Hips_StabilityLocalOffset);
				if (vector.y > 0f)
				{
					vector.y *= 1f - this.ImpulsesDampUpPushes;
				}
				if (this.HipsSetup.HipsElasticityBlend < 1f)
				{
					this._Hips_FinalStabilityOffset = Vector3.LerpUnclamped(this._Hips_StabilityLocalOffset, vector, this.HipsSetup.HipsElasticityBlend);
				}
				else
				{
					this._Hips_FinalStabilityOffset = vector;
				}
			}
			else
			{
				this._Hips_FinalStabilityOffset = this._Hips_StabilityLocalOffset;
			}
			this._Hips_FinalStabilityOffset = this.RootToWorldSpaceVec(this._Hips_FinalStabilityOffset);
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06008357 RID: 33623 RVA: 0x002E578C File Offset: 0x002E398C
		// (set) Token: 0x06008358 RID: 33624 RVA: 0x002E5794 File Offset: 0x002E3994
		public List<LegsAnimator.HipsReference> HipsHubs { get; private set; }

		// Token: 0x06008359 RID: 33625 RVA: 0x002E57A0 File Offset: 0x002E39A0
		private void HipsHubs_Init()
		{
			this._hipsHubs_using = false;
			this.HipsHubs = new List<LegsAnimator.HipsReference>();
			for (int i = 0; i < this.ExtraHipsHubs.Count; i++)
			{
				if (!(this.ExtraHipsHubs[i] == null))
				{
					LegsAnimator.HipsReference hipsReference = new LegsAnimator.HipsReference();
					hipsReference.Initialize(this, this.ExtraHipsHubs[i], this.BaseTransform);
					hipsReference.CopyMuscleSettingsFrom(this.HipsSetup);
					this.HipsHubs.Add(hipsReference);
				}
			}
			if (this.ExtraHipsHubs.Count > 0)
			{
				this._hipsHubs_using = true;
			}
			this.HipsSetup.PrepareLegs();
			for (int j = 0; j < this.HipsHubs.Count; j++)
			{
				this.HipsHubs[j].PrepareHubBones();
			}
		}

		// Token: 0x0600835A RID: 33626 RVA: 0x002E5868 File Offset: 0x002E3A68
		private void HipsHubs_PreCalibrate()
		{
			if (!this._hipsHubs_using)
			{
				return;
			}
			for (int i = 0; i < this.HipsHubs.Count; i++)
			{
				this.HipsHubs[i].PreCalibrate();
			}
		}

		// Token: 0x0600835B RID: 33627 RVA: 0x002E58A8 File Offset: 0x002E3AA8
		private void HipsHubs_CaptureAnimation()
		{
			if (!this._hipsHubs_using)
			{
				return;
			}
			for (int i = 0; i < this.HipsHubs.Count; i++)
			{
				this.HipsHubs[i].Calibrate();
			}
		}

		// Token: 0x0600835C RID: 33628 RVA: 0x002E58E8 File Offset: 0x002E3AE8
		private void HipsHubs_ApplyTransformations()
		{
			if (!this._hipsHubs_using)
			{
				return;
			}
			if (this.HipsHubsHandling == LegsAnimator.EHipsHubsHandling.FixDisconnected)
			{
				for (int i = 0; i < this.HipsHubs.Count; i++)
				{
					this.HipsHubs_ApplyBasic(this.HipsHubs[i]);
				}
				return;
			}
			for (int j = 0; j < this.HipsHubs.Count; j++)
			{
				this.HipsHubs_ApplyDetailed(this.HipsHubs[j]);
			}
		}

		// Token: 0x0600835D RID: 33629 RVA: 0x002E5958 File Offset: 0x002E3B58
		private void HipsHubs_ApplyBasic(LegsAnimator.HipsReference hub)
		{
			hub.bone.position += this._LastAppliedHipsFinalOffset * this.HipsHubsBlend;
			Quaternion quaternion = this._LastAppliedHipsFinalRotationOffset * this._LastHipsRotationOffsetOutsideInfo * hub.bone.rotation;
			if (this.HipsHubsBlend > 0.999f)
			{
				hub.bone.rotation = quaternion;
				return;
			}
			hub.bone.rotation = Quaternion.Lerp(hub.bone.rotation, quaternion, this.HipsHubsBlend);
		}

		// Token: 0x0600835E RID: 33630 RVA: 0x002E59EC File Offset: 0x002E3BEC
		private void HipsHubs_ApplyDetailed(LegsAnimator.HipsReference hub)
		{
			if (this.HipsHubsBlend < 0.0001f)
			{
				return;
			}
			float num = this.HipsHubsBlend * this._MainBlend * this.IsGroundedBlend;
			float num2 = Mathf.LerpUnclamped(1f, this.StabilizeOnIsMoving, this.IsMovingBlend);
			Vector3 vector = Vector3.zero;
			vector += hub.CalculateCenterOfMassStability(num2);
			Vector3 vector2 = hub.CalculateGlueMovePush() * this.PushHipsOnLegMove;
			vector2 = hub.SmoothPushOffset(vector2, Mathf.LerpUnclamped(0.125f, 0.025f, this.PushReactionSpeed));
			vector += this._MainBlendPlusGrounded * this.RootToWorldSpaceVec(vector2);
			Vector3 a = hub.CalculateStretchPreventerOffset();
			vector += this._MainBlendPlusGrounded * a * this.HipsStretchPreventer * num2;
			vector = hub.AnimateOffset(vector);
			hub.HipsMuscle.Update(this.DeltaTime, vector);
			vector = hub.HipsMuscle.ProceduralPosition;
			vector += hub.ExtraNonElasticOffset;
			hub.ExtraNonElasticOffset = Vector3.zero;
			Vector3 zero = Vector3.zero;
			if (this.HipsSetup._Hips_LastHipsOffset > 0f)
			{
				zero.y -= this.HipsSetup._Hips_LastHipsOffset * 0.1f;
			}
			if (hub._Hips_LastHipsOffset < 0f)
			{
				zero.y += hub._Hips_LastHipsOffset * 0.1f;
			}
			Vector3 b = hub.CalculateStretchReadjust();
			Vector3 b2 = this.RootToWorldSpaceVec(vector + zero + b);
			Vector3 a2 = hub.bone.position + b2;
			hub.bone.localPosition = hub.LastKeyframeLocalPosition;
			hub.bone.position += this.RootToWorldSpaceVec(zero);
			Quaternion rotation = hub.bone.rotation;
			float num3 = 1f;
			if (num3 > 0f && hub.HubBackBones.Count > 0)
			{
				float num4 = (float)hub.HubBackBones.Count - 1f;
				if (num4 == 0f)
				{
					num4 = 1f;
				}
				float num5 = 0f;
				for (int i = hub.HubBackBones.Count - 1; i >= 0; i--)
				{
					LegsAnimator.HipsReference.HipsHubBackbone hipsHubBackbone = hub.HubBackBones[i];
					Vector3 normalized = (hipsHubBackbone.frontBone.position - hipsHubBackbone.bone.position).normalized;
					Vector3 vector3 = (a2 - hipsHubBackbone.bone.position).normalized;
					float num6 = Vector3.Dot(normalized, vector3);
					float num7 = 0f;
					if (num6 < 0.985f)
					{
						Vector3 vector4 = this.ToRootLocalSpaceVec(normalized);
						Vector3 vector5 = this.ToRootLocalSpaceVec(vector3);
						vector4.y = 0f;
						vector5.y = 0f;
						float value = Vector3.Dot(vector4.normalized, vector5.normalized);
						num7 = Mathf.InverseLerp(0.985f, 0.5f, value);
						vector3 = Vector3.Slerp(vector3, normalized, num7);
					}
					vector3 = hipsHubBackbone.AnimateTargetDirection(vector3);
					Vector3 toDirection = Vector3.LerpUnclamped(normalized, vector3, num3 * num / num4 * this.HubsBackBonesBlend.Evaluate(num5 / num4) * (1f - num7));
					Quaternion lhs = Quaternion.FromToRotation(normalized, toDirection);
					hipsHubBackbone.bone.rotation = lhs * hipsHubBackbone.bone.rotation;
					num5 += 1f;
				}
			}
			Quaternion lhs2 = Quaternion.Inverse(hub._LastHipsRotationOffsetOutsideInfo);
			hub.bone.rotation = lhs2 * Quaternion.SlerpUnclamped(hub.bone.rotation, rotation, 0.75f * this.HipsHubsBlend);
			hub._LastHipsRotationOffsetOutsideInfo = Quaternion.identity;
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600835F RID: 33631 RVA: 0x002E5DB4 File Offset: 0x002E3FB4
		public Vector3 _Get_Hips_StabilityLocalOffset
		{
			get
			{
				return this._Hips_StabilityLocalOffset;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06008360 RID: 33632 RVA: 0x002E5DBC File Offset: 0x002E3FBC
		public Vector3 _Get_Hips_StabilityLocalAdjustement
		{
			get
			{
				return this.HipsSetup._Get_Hips_StabilityLocalAdjustement;
			}
		}

		// Token: 0x06008361 RID: 33633 RVA: 0x002E5DCC File Offset: 0x002E3FCC
		private void Initialize_Stability()
		{
			this._Hips_RotationMuscle = new FIMSpace.FTools.FMuscle_Eulers();
			this._Hips_RotationMuscle.Initialize(Vector3.zero);
		}

		// Token: 0x06008362 RID: 33634 RVA: 0x002E5DEC File Offset: 0x002E3FEC
		private void Hips_Calc_PreRefreshVariables()
		{
			this._Hips_StabilityLocalOffset = Vector3.zero;
			this._Hips_Modules_ExtraRotOffset = Vector3.zero;
		}

		// Token: 0x06008363 RID: 33635 RVA: 0x002E5E04 File Offset: 0x002E4004
		private void Hips_Calc_Stabilize()
		{
			float mainBlendPlusGrounded = this._MainBlendPlusGrounded;
			float num = Mathf.LerpUnclamped(1f, this.StabilizeOnIsMoving, this.IsMovingBlend);
			this.HipsSetup.CalculateCenterOfMassStability(num);
			float pushDuration = 0f;
			if (this.PushReactionSpeed < 1f)
			{
				pushDuration = Mathf.LerpUnclamped(0.125f, 0.025f, this.PushReactionSpeed);
			}
			Vector3 pushLocalOffset = this.HipsSetup.CalculateGlueMovePush();
			Vector3 a = this.HipsSetup.SmoothPushOffset(pushLocalOffset, pushDuration);
			if (this.HipsStretchPreventer > 0f)
			{
				Vector3 a2 = this.HipsSetup.CalculateStretchPreventerOffset();
				this._Hips_StabilityLocalOffset += this._MainBlendPlusGrounded * a2 * this.HipsStretchPreventer * num;
			}
			if (this.MotionInfluence.AdvancedInfluence || this.MotionInfluence.AxisMotionInfluence.x > 0f)
			{
				this._Hips_StabilityLocalOffset += this.MotionInfluence.CalculateInversedInfluence();
			}
			this._Hips_StabilityLocalOffset += this._Get_Hips_StabilityLocalAdjustement;
			this._Hips_StabilityLocalOffset += a * this.PushHipsOnLegMove;
			if (this.ExtraPelvisOffset != Vector3.zero && this.IsGroundedBlend > 0f)
			{
				this.Hips.position += this.RootToWorldSpaceVec(this.ExtraPelvisOffset * mainBlendPlusGrounded);
			}
		}

		// Token: 0x06008364 RID: 33636 RVA: 0x002E5F88 File Offset: 0x002E4188
		private void ValueTowards(ref Vector3 value, Vector3 target, ref Vector3 sd, float duration)
		{
			this.ValueTowards(ref value, target, ref sd, duration, this.DeltaTime);
		}

		// Token: 0x06008365 RID: 33637 RVA: 0x002E5F9C File Offset: 0x002E419C
		private void ValueTowards(ref Vector3 value, Vector3 target, ref Vector3 sd, float duration, float delta)
		{
			if (duration < 1f)
			{
				value = Vector3.SmoothDamp(value, target, ref sd, duration, 10000000f, delta);
				return;
			}
			value = target;
		}

		// Token: 0x06008366 RID: 33638 RVA: 0x002E5FCC File Offset: 0x002E41CC
		public LegsAnimator.Leg Setup_TryAutoLegSetup(LegsAnimator.Leg scheme, Transform toSetup, bool apply = true)
		{
			if (scheme == null)
			{
				return null;
			}
			if (toSetup == null)
			{
				return null;
			}
			Transform bottomMostChildTransform = FIMSpace.AnimationTools.SkeletonRecognize.GetBottomMostChildTransform(scheme.BoneStart);
			int depth = FIMSpace.AnimationTools.SkeletonRecognize.SkeletonInfo.GetDepth(bottomMostChildTransform, scheme.BoneStart);
			Transform bottomMostChildTransform2 = FIMSpace.AnimationTools.SkeletonRecognize.GetBottomMostChildTransform(toSetup);
			int depth2 = FIMSpace.AnimationTools.SkeletonRecognize.SkeletonInfo.GetDepth(bottomMostChildTransform2, toSetup);
			if (bottomMostChildTransform2 == null)
			{
				return null;
			}
			if (bottomMostChildTransform == null)
			{
				return null;
			}
			if (depth2 != depth)
			{
				return null;
			}
			if (depth == 0)
			{
				return null;
			}
			if (depth2 == 0)
			{
				return null;
			}
			int depth3 = FIMSpace.AnimationTools.SkeletonRecognize.SkeletonInfo.GetDepth(bottomMostChildTransform, scheme.BoneEnd);
			Transform transform = bottomMostChildTransform2;
			for (int i = 0; i < depth3; i++)
			{
				if (transform.parent == null)
				{
					return null;
				}
				transform = transform.parent;
			}
			depth3 = FIMSpace.AnimationTools.SkeletonRecognize.SkeletonInfo.GetDepth(bottomMostChildTransform, scheme.BoneMid);
			Transform transform2 = bottomMostChildTransform2;
			for (int j = 0; j < depth3; j++)
			{
				if (transform.parent == null)
				{
					return null;
				}
				transform2 = transform2.parent;
			}
			if (toSetup == transform2)
			{
				return null;
			}
			if (toSetup == transform)
			{
				return null;
			}
			if (transform2 == transform)
			{
				return null;
			}
			float num = scheme.LegLimbLength();
			LegsAnimator.Leg leg = new LegsAnimator.Leg();
			leg.BoneStart = toSetup;
			leg.BoneMid = transform2;
			leg.BoneEnd = transform;
			leg.Owner = this;
			if (leg.LegLimbLength() < num * 0.2f)
			{
				return null;
			}
			bool flag = true;
			for (int k = 0; k < this.Legs.Count; k++)
			{
				if (this.Legs[k].BoneStart == leg.BoneStart)
				{
					flag = false;
					break;
				}
				if (this.Legs[k].BoneStart == leg.BoneMid)
				{
					flag = false;
					break;
				}
				if (this.Legs[k].BoneMid == leg.BoneStart)
				{
					flag = false;
					break;
				}
				if (this.Legs[k].BoneMid == leg.BoneMid)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
			if (apply)
			{
				this.Legs.Add(leg);
				leg.DefineLegSide(this, null);
				leg.RefreshLegAnkleToHeelAndFeetAndAxes(this.BaseTransform);
			}
			return leg;
		}

		// Token: 0x06008367 RID: 33639 RVA: 0x002E6208 File Offset: 0x002E4408
		public void Setup_TryAutoLegsSetup(LegsAnimator.Leg scheme, Transform parentOfLegs)
		{
			if (parentOfLegs == null)
			{
				return;
			}
			for (int i = 0; i < parentOfLegs.childCount; i++)
			{
				this.Setup_TryAutoLegSetup(scheme, parentOfLegs.GetChild(i), true);
			}
		}

		// Token: 0x06008368 RID: 33640 RVA: 0x002E6240 File Offset: 0x002E4440
		public void Legs_AddNewLeg()
		{
			LegsAnimator.Leg leg = new LegsAnimator.Leg();
			leg.Owner = this;
			this.Legs.Add(leg);
		}

		// Token: 0x06008369 RID: 33641 RVA: 0x002E6268 File Offset: 0x002E4468
		public void Legs_RefreshLegsOwner()
		{
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].Owner = this;
			}
		}

		// Token: 0x0600836A RID: 33642 RVA: 0x002E62A0 File Offset: 0x002E44A0
		public int Leg_GetIndex(LegsAnimator.Leg leg)
		{
			for (int i = 0; i < this.Legs.Count; i++)
			{
				if (leg == this.Legs[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600836B RID: 33643 RVA: 0x002E62D8 File Offset: 0x002E44D8
		public LegsAnimator.Leg Leg_GetLeg(int index)
		{
			if (index < 0)
			{
				return null;
			}
			if (index >= this.Legs.Count)
			{
				return null;
			}
			return this.Legs[index];
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600836C RID: 33644 RVA: 0x002E62FC File Offset: 0x002E44FC
		public LegsAnimator.LegStepAnimatingParameters LegAnimatingSettings
		{
			get
			{
				return this.BaseLegAnimating;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600836D RID: 33645 RVA: 0x002E6304 File Offset: 0x002E4504
		public float GlueBlend
		{
			get
			{
				if (!this.UseGluing)
				{
					return 0f;
				}
				return this._MainBlend * this.MainGlueBlend * this.AdditionalGlueBlend;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x0600836E RID: 33646 RVA: 0x002E6328 File Offset: 0x002E4528
		// (set) Token: 0x0600836F RID: 33647 RVA: 0x002E6330 File Offset: 0x002E4530
		public LegsAnimator.EGlueMode _glueModeExecuted { get; set; }

		// Token: 0x06008370 RID: 33648 RVA: 0x002E633C File Offset: 0x002E453C
		protected virtual void Finder_EnsureLegsCount(int legsCount)
		{
			for (int i = 0; i < legsCount; i++)
			{
				if (this.Legs.Count <= i)
				{
					this.Legs_AddNewLeg();
				}
			}
		}

		// Token: 0x06008371 RID: 33649 RVA: 0x002E636C File Offset: 0x002E456C
		public virtual void Finder_AutoFindLegsIfHuman(Animator anim)
		{
			if (!anim)
			{
				return;
			}
			if (!anim.isHuman)
			{
				return;
			}
			this.Finder_EnsureLegsCount(2);
			if (this.Legs[0].BoneStart == null)
			{
				this.Legs[0].BoneStart = anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
				this.Legs[0].Side = LegsAnimator.ELegSide.Left;
			}
			if (this.Legs[0].BoneMid == null)
			{
				this.Legs[0].BoneMid = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
			}
			if (this.Legs[0].BoneEnd == null)
			{
				this.Legs[0].BoneEnd = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
			}
			if (this.Legs[1].BoneStart == null)
			{
				this.Legs[1].BoneStart = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);
				this.Legs[1].Side = LegsAnimator.ELegSide.Right;
			}
			if (this.Legs[1].BoneMid == null)
			{
				this.Legs[1].BoneMid = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
			}
			if (this.Legs[1].BoneEnd == null)
			{
				this.Legs[1].BoneEnd = anim.GetBoneTransform(HumanBodyBones.RightFoot);
			}
			if (this.Legs[0].OppositeLegIndex < 0)
			{
				this.Legs[1].AssignOppositeLegIndex(0);
			}
			if (this.Legs[0].Side == LegsAnimator.ELegSide.Undefined)
			{
				this.Legs[0].Side = LegsAnimator.ELegSide.Left;
			}
			if (this.Legs[1].Side == LegsAnimator.ELegSide.Undefined)
			{
				this.Legs[1].Side = LegsAnimator.ELegSide.Right;
			}
			if (this.SpineBone == null)
			{
				this.SpineBone = anim.GetBoneTransform(HumanBodyBones.Spine);
			}
			this.Finders_RefreshAllLegsAnkleAxes();
			this.User_RefreshHelperVariablesOnParametersChange();
		}

		// Token: 0x06008372 RID: 33650 RVA: 0x002E6574 File Offset: 0x002E4774
		public Animator Finding_TryFindMecanim()
		{
			if (!this.Mecanim)
			{
				this.Mecanim = FTransformMethods.FindComponentInAllChildren<Animator>(this.BaseTransform);
				if (!this.Mecanim)
				{
					this.Mecanim = this.BaseTransform.GetComponentInParent<Animator>();
				}
			}
			return this.Mecanim;
		}

		// Token: 0x06008373 RID: 33651 RVA: 0x002E65C4 File Offset: 0x002E47C4
		public virtual void Finder_AutoDefineOppositeLegs()
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < this.Legs.Count; i++)
			{
				if (this.Legs[i].BoneEnd == null)
				{
					return;
				}
				list.Add(this.BaseTransform.InverseTransformPoint(this.Legs[i].BoneEnd.position));
			}
			for (int j = 0; j < this.Legs.Count; j++)
			{
				if (this.Legs[j].OppositeLegIndex <= -1)
				{
					int num = -1;
					float num2 = float.MaxValue;
					for (int k = 0; k < this.Legs.Count; k++)
					{
						if (j != k && Mathf.Sign(list[j].x) != Mathf.Sign(list[k].x))
						{
							float num3 = Mathf.Abs(list[j].z - list[k].z);
							if (this.Legs[k].Side == LegsAnimator.ELegSide.Undefined)
							{
								if (list[k].x < 0f)
								{
									this.Legs[k].Side = LegsAnimator.ELegSide.Left;
								}
								else
								{
									this.Legs[k].Side = LegsAnimator.ELegSide.Right;
								}
							}
							if (num3 < num2)
							{
								num2 = num3;
								num = k;
							}
						}
					}
					if (num != -1)
					{
						this.Legs[j].AssignOppositeLegIndex(num);
					}
				}
			}
		}

		// Token: 0x06008374 RID: 33652 RVA: 0x002E674C File Offset: 0x002E494C
		public virtual void Finding_LegBonesByNamesAndParenting()
		{
			this.Finding_TryFindMecanim();
			if (this.Legs == null)
			{
				this.Legs = new List<LegsAnimator.Leg>();
			}
			if (this.Mecanim && this.Mecanim.isHuman)
			{
				this.Finder_AutoFindLegsIfHuman(this.Mecanim);
				return;
			}
			if (this.Legs.Count < 2)
			{
				this.Finder_EnsureLegsCount(2);
			}
		}

		// Token: 0x06008375 RID: 33653 RVA: 0x002E67B0 File Offset: 0x002E49B0
		public virtual void Finding_SearchForHips()
		{
			if (this.Hips)
			{
				return;
			}
			this.Finding_TryFindMecanim();
			if (this.Mecanim && this.Mecanim.isHuman)
			{
				this.Hips = this.Mecanim.GetBoneTransform(HumanBodyBones.Hips);
				return;
			}
		}

		// Token: 0x06008376 RID: 33654 RVA: 0x002E6800 File Offset: 0x002E4A00
		public Transform Finders_QuickHipsSearch()
		{
			Transform transform = this.BaseTransform;
			Animator animator = FTransformMethods.FindComponentInAllChildren<Animator>(transform);
			if (animator && animator.isHuman)
			{
				this.Finder_AutoFindLegsIfHuman(animator);
				return animator.GetBoneTransform(HumanBodyBones.Hips);
			}
			Transform transform2 = FTransformMethods.FindChildByNameInDepth("pelv", transform, true, null);
			if (transform2)
			{
				SkinnedMeshRenderer componentInChildren = transform.GetComponentInChildren<SkinnedMeshRenderer>();
				if (!componentInChildren)
				{
					return transform2;
				}
				if (transform2 == componentInChildren.rootBone || componentInChildren.bones.Contains(transform2) || transform2.childCount >= 3)
				{
					return transform2;
				}
			}
			transform2 = FTransformMethods.FindChildByNameInDepth("hips", transform, true, null);
			if (transform2)
			{
				if (transform2.childCount >= 3)
				{
					return transform2;
				}
				if (transform2.parent != null)
				{
					transform2 = transform2.parent;
					if (transform2.childCount >= 3)
					{
						return transform2;
					}
					if (transform2.parent != null)
					{
						transform2 = transform2.parent;
						if (transform2.childCount >= 3)
						{
							return transform2;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06008377 RID: 33655 RVA: 0x002E68EC File Offset: 0x002E4AEC
		private void Finding_UpperLegsWithPelvis()
		{
			if (!this.Hips)
			{
				return;
			}
			this.Finder_EnsureLegsCount(2);
			LegsAnimator.Leg leg = this.Legs[0];
			LegsAnimator.Leg leg2 = this.Legs[1];
			if (this.Legs[0].Side == LegsAnimator.ELegSide.Right)
			{
				leg = this.Legs[1];
				leg2 = this.Legs[0];
			}
			if (leg == null)
			{
				return;
			}
			if (leg.BoneStart == null)
			{
				Transform transform = null;
				Vector3 vector = this.BaseTransform.InverseTransformPoint(this.Hips.position);
				int num = 0;
				while (num < this.Hips.childCount && !transform)
				{
					Vector3 vector2 = this.BaseTransform.InverseTransformPoint(this.Hips.GetChild(num).position);
					if (vector2.x < vector.x && vector2.y < vector.y)
					{
						transform = this.Hips.GetChild(num);
					}
					num++;
				}
				leg.BoneStart = transform;
			}
			if (leg2 == null)
			{
				return;
			}
			if (leg2.BoneStart == null)
			{
				Transform transform2 = null;
				Vector3 vector3 = this.BaseTransform.InverseTransformPoint(this.Hips.position);
				int num2 = 0;
				while (num2 < this.Hips.childCount && !transform2)
				{
					Vector3 vector4 = this.BaseTransform.InverseTransformPoint(this.Hips.GetChild(num2).position);
					if (vector4.x > vector3.x && vector4.y < vector3.y)
					{
						transform2 = this.Hips.GetChild(num2);
					}
					num2++;
				}
				leg2.BoneStart = transform2;
			}
		}

		// Token: 0x06008378 RID: 33656 RVA: 0x002E6AA4 File Offset: 0x002E4CA4
		private Transform Finding_FindUpperLeg(Transform foot)
		{
			Transform result = null;
			if (!this.Hips)
			{
				Transform transform = null;
				Transform parent = foot.parent;
				if (parent && parent.parent)
				{
					parent = parent.parent;
					if (parent)
					{
						if (parent.childCount > 2)
						{
							transform = parent;
						}
						if (!transform && parent.parent)
						{
							parent = parent.parent;
							if (parent.childCount > 2)
							{
								transform = parent;
							}
							if (!transform && parent.parent)
							{
								parent = parent.parent;
								if (parent.childCount > 2)
								{
									transform = parent;
								}
								if (!transform && parent.parent)
								{
									parent = parent.parent;
									if (parent.childCount > 2)
									{
										transform = parent;
									}
								}
							}
						}
					}
				}
				result = parent;
				if (transform)
				{
					this.Hips = transform;
				}
			}
			return result;
		}

		// Token: 0x06008379 RID: 33657 RVA: 0x002E6B8C File Offset: 0x002E4D8C
		private void Finding_FindLowerLegsWithUpper()
		{
			this.Finder_EnsureLegsCount(2);
			LegsAnimator.Leg leg = this.Legs[0];
			LegsAnimator.Leg leg2 = this.Legs[1];
			if (this.Legs[0].Side == LegsAnimator.ELegSide.Right)
			{
				leg = this.Legs[1];
				leg2 = this.Legs[0];
			}
			if (leg.BoneStart != null)
			{
				if (leg.BoneStart.childCount > 0 && !leg.BoneMid)
				{
					leg.BoneMid = this.Finders_GetRelevantChildOf(leg.BoneStart);
				}
				if (leg.BoneMid && leg.BoneMid.childCount > 0 && leg.BoneEnd == null)
				{
					leg.BoneEnd = this.Finders_GetRelevantChildOf(leg.BoneMid);
				}
			}
			if (leg2.BoneStart != null)
			{
				if (leg2.BoneStart.childCount > 0 && !leg2.BoneMid)
				{
					leg2.BoneMid = this.Finders_GetRelevantChildOf(leg2.BoneStart);
				}
				if (leg2.BoneMid && leg2.BoneMid.childCount > 0 && leg2.BoneEnd == null)
				{
					leg2.BoneEnd = this.Finders_GetRelevantChildOf(leg2.BoneMid);
				}
			}
		}

		// Token: 0x0600837A RID: 33658 RVA: 0x002E6CD4 File Offset: 0x002E4ED4
		public Transform Finders_GetRelevantChildOf(Transform parent)
		{
			Transform transform = null;
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (transform == null)
				{
					transform = child;
				}
				else if (child.childCount > transform.childCount)
				{
					transform = child;
				}
			}
			return transform;
		}

		// Token: 0x0600837B RID: 33659 RVA: 0x002E6D1C File Offset: 0x002E4F1C
		protected static bool? Finders_IsRightOrLeft(Transform child, Transform itsRoot)
		{
			Vector3 vector = itsRoot.InverseTransformPoint(child.position);
			if (vector.x < 0f)
			{
				return new bool?(false);
			}
			if (vector.x > 0f)
			{
				return new bool?(true);
			}
			return null;
		}

		// Token: 0x0600837C RID: 33660 RVA: 0x002E6D68 File Offset: 0x002E4F68
		public void Finders_RefreshAllLegsAnkleAxes()
		{
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].RefreshLegAnkleToHeelAndFeetAndAxes(this.BaseTransform);
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x0600837D RID: 33661 RVA: 0x002E6DA4 File Offset: 0x002E4FA4
		protected virtual bool UseCustomIK
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600837E RID: 33662 RVA: 0x002E6DA8 File Offset: 0x002E4FA8
		protected virtual void CustomIK_Initialize()
		{
		}

		// Token: 0x0600837F RID: 33663 RVA: 0x002E6DAC File Offset: 0x002E4FAC
		protected virtual void CustomIK_ApplyIK()
		{
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06008380 RID: 33664 RVA: 0x002E6DB0 File Offset: 0x002E4FB0
		public virtual string EditorIconPath
		{
			get
			{
				if (PlayerPrefs.GetInt("AnimsH", 1) == 0)
				{
					return "";
				}
				return "Legs Animator/SPR_LegsCrop";
			}
		}

		// Token: 0x06008381 RID: 33665 RVA: 0x002E6DCC File Offset: 0x002E4FCC
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x06008382 RID: 33666 RVA: 0x002E6DD0 File Offset: 0x002E4FD0
		private void MeasurePerformanceUpdate(bool start)
		{
		}

		// Token: 0x06008383 RID: 33667 RVA: 0x002E6DD4 File Offset: 0x002E4FD4
		private void MeasurePerformancePreLateUpdate(bool start)
		{
		}

		// Token: 0x06008384 RID: 33668 RVA: 0x002E6DD8 File Offset: 0x002E4FD8
		private void MeasurePerformanceMain(bool start)
		{
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06008385 RID: 33669 RVA: 0x002E6DDC File Offset: 0x002E4FDC
		// (set) Token: 0x06008386 RID: 33670 RVA: 0x002E6DE4 File Offset: 0x002E4FE4
		public bool LegsInitialized { get; private set; }

		// Token: 0x06008387 RID: 33671 RVA: 0x002E6DF0 File Offset: 0x002E4FF0
		protected virtual void Initialize()
		{
			if (this.LegsInitialized)
			{
				return;
			}
			LegsAnimator.ReferencePose referencePose = null;
			if (this.SetupPose != null && this.SetupPose.IsSet(this))
			{
				referencePose = new LegsAnimator.ReferencePose();
				this.StoreSetupPose(referencePose);
				this.RestoreSetupPose(this.SetupPose);
			}
			this.GroundedTime = 0f;
			this.MovingTime = 0f;
			this.IsMovingBlend = 0f;
			this.IsGroundedBlend = 1f;
			this.RagdolledDisablerBlend = 1f;
			this._MainBlendNoRagdolling = 1f;
			this.DeltaTime = 0.05f;
			this.usingCustomDesiredMovementDirection = false;
			this.RagdolledDisablerBlend = 1f;
			this.RagdolledTime = -100f;
			this.DoBackCompatibilityChecks();
			this.Initialize_BaseTransform();
			this.RefreshMatrices();
			this._wasInstantTriggered = true;
			this.Legs_RefreshLegsOwner();
			this.User_RefreshHelperVariablesOnParametersChange();
			this.Controll_DefineHashes();
			this.Initialize_Stability();
			this.finalScaleReferenceSqrt = this.ScaleReference * this.ScaleReference;
			this.HipsSetup.Initialize(this, this.Hips, this.BaseTransform);
			this._LastAppliedHipsFinalPosition = this.Hips.position;
			this.HipsHubs_Init();
			if (this.CheckIfSomeOfTheLegsHasNullBone())
			{
				Debug.LogError("[Legs Animator] One of the legs has unassigned bone! (" + base.name + ")");
				this.AllowUpdate = false;
				this.LegsInitialized = false;
				return;
			}
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].InitLegBasics(this, i, (i + 1 < this.Legs.Count) ? this.Legs[i + 1] : null);
			}
			this.IK_Initialize();
			this.LegsInitialized = true;
			this.AllowUpdate = true;
			this.InitializeGetStepInfoReceiver();
			if (this.Mecanim)
			{
				this.AnimatePhysics = (this.Mecanim.updateMode == AnimatorUpdateMode.AnimatePhysics);
			}
			this.InitializeModules();
			this.PrepareValues(Time.deltaTime);
			this.User_UpdateParametersAfterManualChange();
			this.User_RefreshHelperVariablesOnParametersChange();
			if (referencePose != null)
			{
				this.RestoreSetupPose(referencePose);
			}
		}

		// Token: 0x06008388 RID: 33672 RVA: 0x002E6FF4 File Offset: 0x002E51F4
		public void InitializeGetStepInfoReceiver()
		{
			if (this.StepInfoReceiver != null)
			{
				this._StepReceiver = this.StepInfoReceiver.GetComponent<LegsAnimator.ILegStepReceiver>();
				this._RaiseReceiver = this.StepInfoReceiver.GetComponent<LegsAnimator.ILegRaiseReceiver>();
			}
		}

		// Token: 0x06008389 RID: 33673 RVA: 0x002E7028 File Offset: 0x002E5228
		public void Initialize_BaseTransform()
		{
			if (this.baseTransform == null)
			{
				this.baseTransform = base.transform;
			}
			this.InitialBaseScale = this.baseTransform.lossyScale;
			if (this.InitialBaseScale.y == 0f)
			{
				this.InitialBaseScale = Vector3.one;
			}
			this.User_RefreshHelperVariablesOnParametersChange();
			this.MotionInfluence_Init();
		}

		// Token: 0x0600838A RID: 33674 RVA: 0x002E708C File Offset: 0x002E528C
		public void Initialize_BaseTransform(Transform newTransform)
		{
			this.baseTransform = newTransform;
			this.Initialize_BaseTransform();
		}

		// Token: 0x0600838B RID: 33675 RVA: 0x002E709C File Offset: 0x002E529C
		public bool IsSetupValid()
		{
			if (this.Legs.Count == 0)
			{
				return false;
			}
			if (this.Hips == null)
			{
				return false;
			}
			bool result = true;
			for (int i = 0; i < this.Legs.Count; i++)
			{
				if (this.Legs[i].BoneStart == null)
				{
					result = false;
					break;
				}
				if (this.Legs[i].BoneEnd == null)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600838C RID: 33676 RVA: 0x002E711C File Offset: 0x002E531C
		protected virtual void OnLegsReactivate()
		{
			this.RefreshMatrices();
			this.MotionInfluence.Reset();
			this.Modules_OnReInitialize();
			this.HipsSetup.HipsMuscle.OverrideProceduralPosition(Vector3.zero);
			this.HipsSetup.HipsRotMuscle.OverrideProceduralRotation(Quaternion.identity);
			this._LastAppliedHipsStabilityOffset = Vector3.zero;
			this._LastAppliedHipsFinalPosition = this.Hips.position;
			this._Hips_StabilityLocalOffset = Vector3.zero;
			this._Hips_FinalStabilityOffset = Vector3.zero;
			this.HipsSetup.Reset();
			this._glueModeExecuted = LegsAnimator.EGlueMode.Moving;
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].Reset();
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600838D RID: 33677 RVA: 0x002E71D8 File Offset: 0x002E53D8
		public LegsAnimator.ReferencePose SetupPose
		{
			get
			{
				return this.setupPose;
			}
		}

		// Token: 0x0600838E RID: 33678 RVA: 0x002E71E0 File Offset: 0x002E53E0
		public void StoreSetupPose()
		{
			this.StoreSetupPose(this.setupPose);
		}

		// Token: 0x0600838F RID: 33679 RVA: 0x002E71F0 File Offset: 0x002E53F0
		public void StoreSetupPose(LegsAnimator.ReferencePose referencePose)
		{
			referencePose.TweakListsFor(this);
			referencePose.MainHipsPose.SavePose(this.Hips.transform, this);
			for (int i = 0; i < referencePose.HipsPoses.Count; i++)
			{
				referencePose.HipsPoses[i].SavePose(this.ExtraHipsHubs[i], this);
			}
			for (int j = 0; j < referencePose.LegPoses.Count; j++)
			{
				referencePose.LegPoses[j].SaveLegPose(this.Legs[j], this);
			}
		}

		// Token: 0x06008390 RID: 33680 RVA: 0x002E7284 File Offset: 0x002E5484
		public void RestoreSetupPose()
		{
			this.RestoreSetupPose(this.setupPose);
		}

		// Token: 0x06008391 RID: 33681 RVA: 0x002E7294 File Offset: 0x002E5494
		public void RestoreSetupPose(LegsAnimator.ReferencePose referencePose)
		{
			referencePose.MainHipsPose.RestorePose(this);
			for (int i = 0; i < referencePose.HipsPoses.Count; i++)
			{
				referencePose.HipsPoses[i].RestorePose(this);
			}
			for (int j = 0; j < referencePose.LegPoses.Count; j++)
			{
				referencePose.LegPoses[j].RestoreLegPose(this);
			}
		}

		// Token: 0x06008392 RID: 33682 RVA: 0x002E7300 File Offset: 0x002E5500
		public void ApplyCustomReferencePose(LegsAnimator.ReferencePose pose)
		{
			if (pose == null)
			{
				return;
			}
			if (!pose.IsSet(this))
			{
				return;
			}
			LegsAnimator.ReferencePose referencePose = new LegsAnimator.ReferencePose();
			this.StoreSetupPose(referencePose);
			this.RestoreSetupPose(pose);
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].IKProcessor.Init(this.BaseTransform);
			}
			this.RestoreSetupPose(referencePose);
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06008393 RID: 33683 RVA: 0x002E7368 File Offset: 0x002E5568
		public bool IsGrounded
		{
			get
			{
				return this._grounded;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06008394 RID: 33684 RVA: 0x002E7370 File Offset: 0x002E5570
		public bool IsInAir
		{
			get
			{
				return !this._grounded;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06008395 RID: 33685 RVA: 0x002E737C File Offset: 0x002E557C
		// (set) Token: 0x06008396 RID: 33686 RVA: 0x002E7384 File Offset: 0x002E5584
		public float IsGroundedBlend { get; private set; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06008397 RID: 33687 RVA: 0x002E7390 File Offset: 0x002E5590
		// (set) Token: 0x06008398 RID: 33688 RVA: 0x002E7398 File Offset: 0x002E5598
		public float RagdolledDisablerBlend { get; protected set; } = 1f;

		// Token: 0x06008399 RID: 33689 RVA: 0x002E73A4 File Offset: 0x002E55A4
		public void User_SetIsGrounded(bool grounded)
		{
			if (grounded != this._grounded)
			{
				if (grounded)
				{
					this.Control_OnLand();
				}
				else
				{
					this.Control_OnLooseGround();
				}
			}
			this._grounded = grounded;
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x0600839A RID: 33690 RVA: 0x002E73C8 File Offset: 0x002E55C8
		public bool IsMoving
		{
			get
			{
				return this._moving;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x0600839B RID: 33691 RVA: 0x002E73D0 File Offset: 0x002E55D0
		public bool IsIdling
		{
			get
			{
				return !this._moving;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x0600839C RID: 33692 RVA: 0x002E73DC File Offset: 0x002E55DC
		// (set) Token: 0x0600839D RID: 33693 RVA: 0x002E73E4 File Offset: 0x002E55E4
		public float IsMovingBlend { get; private set; }

		// Token: 0x0600839E RID: 33694 RVA: 0x002E73F0 File Offset: 0x002E55F0
		public void User_SetIsMoving(bool moving)
		{
			if (moving != this._moving)
			{
				if (moving)
				{
					this.Control_OnStartMoving();
				}
				else
				{
					this.Control_OnStopMoving();
				}
			}
			this._moving = moving;
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x0600839F RID: 33695 RVA: 0x002E7414 File Offset: 0x002E5614
		public bool IsSliding
		{
			get
			{
				return this._sliding;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x060083A0 RID: 33696 RVA: 0x002E741C File Offset: 0x002E561C
		public float IsSlidingBlend
		{
			get
			{
				return 1f - this.NotSlidingBlend;
			}
		}

		// Token: 0x060083A1 RID: 33697 RVA: 0x002E742C File Offset: 0x002E562C
		public void User_SetIsSliding(bool moving)
		{
			this._sliding = moving;
		}

		// Token: 0x060083A2 RID: 33698 RVA: 0x002E7438 File Offset: 0x002E5638
		public void User_FadeLeg(int legIndex, float blend, float duration)
		{
			if (!this.Legs.ContainsIndex(legIndex, true))
			{
				return;
			}
			base.StartCoroutine(this.IEFadeLegTo(this.Legs[legIndex], 0f, duration));
		}

		// Token: 0x060083A3 RID: 33699 RVA: 0x002E746C File Offset: 0x002E566C
		public void User_FadeToDisabled(float duration)
		{
			base.StopAllCoroutines();
			if (duration <= 0f)
			{
				this.LegsAnimatorBlend = 0f;
				base.enabled = false;
				return;
			}
			this._wasFadingOn = new bool?(false);
			base.StartCoroutine(this.IEFadeLegsAnimatorTo(0f, duration));
		}

		// Token: 0x060083A4 RID: 33700 RVA: 0x002E74BC File Offset: 0x002E56BC
		public void User_FadeEnabled(float duration)
		{
			if (!base.enabled)
			{
				base.enabled = true;
			}
			base.StopAllCoroutines();
			if (duration <= 0f)
			{
				this.LegsAnimatorBlend = 1f;
			}
			else
			{
				this._wasFadingOn = new bool?(true);
				base.StartCoroutine(this.IEFadeLegsAnimatorTo(1f, duration));
			}
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].LegBlendWeight = 1f;
			}
		}

		// Token: 0x060083A5 RID: 33701 RVA: 0x002E7540 File Offset: 0x002E5740
		public void User_MoveLegTo(int legIndex, Transform transform)
		{
			if (!this.Legs.ContainsIndex(legIndex, true))
			{
				return;
			}
			this.Legs[legIndex].User_OverrideRaycastHit(transform, true);
		}

		// Token: 0x060083A6 RID: 33702 RVA: 0x002E7568 File Offset: 0x002E5768
		public void User_MoveLegTo(int legIndex, Vector3 position, Vector3 normal)
		{
			this.User_MoveLegTo(legIndex, new RaycastHit
			{
				point = position,
				normal = normal
			});
		}

		// Token: 0x060083A7 RID: 33703 RVA: 0x002E7598 File Offset: 0x002E5798
		public void User_MoveLegTo(int legIndex, RaycastHit hit)
		{
			if (!this.Legs.ContainsIndex(legIndex, true))
			{
				return;
			}
			this.Legs[legIndex].User_OverrideRaycastHit(hit, true);
		}

		// Token: 0x060083A8 RID: 33704 RVA: 0x002E75C0 File Offset: 0x002E57C0
		public void User_MoveLegTo_Restore(int legIndex)
		{
			if (!this.Legs.ContainsIndex(legIndex, true))
			{
				return;
			}
			this.Legs[legIndex].User_RestoreRaycasting();
		}

		// Token: 0x060083A9 RID: 33705 RVA: 0x002E75E4 File Offset: 0x002E57E4
		protected IEnumerator IEFadeLegsAnimatorTo(float blend, float duration)
		{
			float startBlend = this.LegsAnimatorBlend;
			float elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += this.DeltaTime;
				this.LegsAnimatorBlend = Mathf.Lerp(startBlend, blend, elapsed / duration);
				yield return null;
				if (blend == 0f)
				{
					bool? wasFadingOn = this._wasFadingOn;
					bool flag = true;
					if (wasFadingOn.GetValueOrDefault() == flag & wasFadingOn != null)
					{
						this._wasFadingOn = null;
						yield break;
					}
				}
				else if (blend == 1f)
				{
					bool? wasFadingOn = this._wasFadingOn;
					bool flag = false;
					if (wasFadingOn.GetValueOrDefault() == flag & wasFadingOn != null)
					{
						this._wasFadingOn = null;
						yield break;
					}
				}
			}
			this.LegsAnimatorBlend = blend;
			if (blend <= 0f)
			{
				base.enabled = false;
			}
			yield break;
		}

		// Token: 0x060083AA RID: 33706 RVA: 0x002E7604 File Offset: 0x002E5804
		protected IEnumerator IEFadeLegTo(LegsAnimator.Leg leg, float blend, float duration)
		{
			float startBlend = leg.LegBlendWeight;
			float elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += this.DeltaTime;
				leg.LegBlendWeight = Mathf.Lerp(startBlend, blend, elapsed / duration);
				yield return null;
			}
			leg.LegBlendWeight = blend;
			yield break;
		}

		// Token: 0x060083AB RID: 33707 RVA: 0x002E7628 File Offset: 0x002E5828
		public void User_Teleport(Vector3 toPosition)
		{
			base.enabled = false;
			base.transform.position = toPosition;
			base.enabled = true;
			this.CheckActivation();
			this.PrepareValues(1f);
			this.UpdateStack(1f);
		}

		// Token: 0x060083AC RID: 33708 RVA: 0x002E7660 File Offset: 0x002E5860
		public void User_HipsPushDown(float power)
		{
			this.User_AddImpulse(new LegsAnimator.ImpulseExecutor(Vector3.down * power, 0.3f + power * 0.3f, 1f, null, false));
		}

		// Token: 0x060083AD RID: 33709 RVA: 0x002E768C File Offset: 0x002E588C
		public void User_HipsPushDownLong(float power)
		{
			this.User_AddImpulse(new LegsAnimator.ImpulseExecutor(Vector3.down * power, 0.5f + power * 0.5f, 1f, null, false));
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x060083AE RID: 33710 RVA: 0x002E76B8 File Offset: 0x002E58B8
		// (set) Token: 0x060083AF RID: 33711 RVA: 0x002E76C0 File Offset: 0x002E58C0
		public float DeltaTime { get; private set; }

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x060083B0 RID: 33712 RVA: 0x002E76CC File Offset: 0x002E58CC
		// (set) Token: 0x060083B1 RID: 33713 RVA: 0x002E76D4 File Offset: 0x002E58D4
		public float Scale { get; private set; }

		// Token: 0x060083B2 RID: 33714 RVA: 0x002E76E0 File Offset: 0x002E58E0
		protected void OnDisable()
		{
			this.legsWasDisabled = true;
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x060083B3 RID: 33715 RVA: 0x002E76EC File Offset: 0x002E58EC
		// (set) Token: 0x060083B4 RID: 33716 RVA: 0x002E76F4 File Offset: 0x002E58F4
		public Matrix4x4 CastMx { get; private set; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x060083B5 RID: 33717 RVA: 0x002E7700 File Offset: 0x002E5900
		// (set) Token: 0x060083B6 RID: 33718 RVA: 0x002E7708 File Offset: 0x002E5908
		public Matrix4x4 InvCastMx { get; private set; }

		// Token: 0x060083B7 RID: 33719 RVA: 0x002E7714 File Offset: 0x002E5914
		public void User_OverwriteCastMatrix(Matrix4x4 mx)
		{
			this.Up = mx.MultiplyVector(Vector3.up).normalized;
			this.CastMx = mx;
			this.InvCastMx = mx.inverse;
		}

		// Token: 0x060083B8 RID: 33720 RVA: 0x002E7750 File Offset: 0x002E5950
		private void RefreshMatrices()
		{
			if (this.LocalWorldUp)
			{
				this.Up = this.BaseTransform.up;
				this.CastMx = this.baseTransform.localToWorldMatrix;
				this.InvCastMx = this.baseTransform.worldToLocalMatrix;
				return;
			}
			Quaternion q = Quaternion.FromToRotation(Vector3.ProjectOnPlane(this.baseTransform.forward, this.Up), Vector3.forward);
			this.CastMx = Matrix4x4.TRS(this.BaseTransform.position, q, this.BaseTransform.lossyScale);
			this.InvCastMx = this.CastMx.inverse;
		}

		// Token: 0x060083B9 RID: 33721 RVA: 0x002E77F0 File Offset: 0x002E59F0
		public bool Util_OnLeftSide(Transform t)
		{
			return this.BaseTransform.InverseTransformPoint(t.position).x < 0f;
		}

		// Token: 0x060083BA RID: 33722 RVA: 0x002E7810 File Offset: 0x002E5A10
		public float Util_SideMul(Transform t)
		{
			if (!this.Util_OnLeftSide(t))
			{
				return 1f;
			}
			return -1f;
		}

		// Token: 0x060083BB RID: 33723 RVA: 0x002E7828 File Offset: 0x002E5A28
		public float HipsToGroundDistance()
		{
			if (this.Hips == null)
			{
				return 0.1f;
			}
			return Vector3.Distance(this.BaseTransform.position, this.Hips.position);
		}

		// Token: 0x060083BC RID: 33724 RVA: 0x002E785C File Offset: 0x002E5A5C
		public float HipsToGroundDistanceLocal()
		{
			if (this.Hips == null)
			{
				return 0.1f;
			}
			return this.BaseTransform.InverseTransformPoint(this.Hips.position).y;
		}

		// Token: 0x060083BD RID: 33725 RVA: 0x002E7890 File Offset: 0x002E5A90
		private void UpdateGroundedBlend()
		{
			if (this.IsGrounded)
			{
				if (this.UngroundFadeSpeed >= 1f)
				{
					this.IsGroundedBlend = 1f;
					return;
				}
				this.IsGroundedBlend = Mathf.MoveTowards(this.IsGroundedBlend, 1f, this.DeltaTime * Mathf.LerpUnclamped(20f, 60f, this.UngroundFadeSpeed));
				return;
			}
			else
			{
				if (this.UngroundFadeSpeed >= 1f)
				{
					this.IsGroundedBlend = 0f;
					return;
				}
				this.IsGroundedBlend = Mathf.Lerp(this.IsGroundedBlend, -0.01f, this.DeltaTime * Mathf.LerpUnclamped(6f, 20f, this.UngroundFadeSpeed));
				if (this.IsGroundedBlend < 0f)
				{
					this.IsGroundedBlend = 0f;
				}
				return;
			}
		}

		// Token: 0x060083BE RID: 33726 RVA: 0x002E7954 File Offset: 0x002E5B54
		private void UpdateMovingBlend()
		{
			if (this.IsMoving)
			{
				if (this.IsMovingFadeSpeed >= 1f)
				{
					this.IsMovingBlend = 1f;
					return;
				}
				this.IsMovingBlend = Mathf.MoveTowards(this.IsMovingBlend, 1f, this.DeltaTime * Mathf.LerpUnclamped(5f, 60f, this.IsMovingFadeSpeed));
				return;
			}
			else
			{
				if (this.IsMovingFadeSpeed >= 1f)
				{
					this.IsMovingBlend = 0f;
					return;
				}
				this.IsMovingBlend = Mathf.MoveTowards(this.IsMovingBlend, 0f, this.DeltaTime * Mathf.LerpUnclamped(5f, 60f, this.IsMovingFadeSpeed));
				return;
			}
		}

		// Token: 0x060083BF RID: 33727 RVA: 0x002E7A00 File Offset: 0x002E5C00
		private void UpdateSlidingBlend()
		{
			if (this.IsSliding)
			{
				this.NotSlidingBlend = Mathf.MoveTowards(this.NotSlidingBlend, 0f, this.DeltaTime * 6f);
				return;
			}
			this.NotSlidingBlend = Mathf.MoveTowards(this.NotSlidingBlend, 1f, this.DeltaTime * 6f);
		}

		// Token: 0x060083C0 RID: 33728 RVA: 0x002E7A5C File Offset: 0x002E5C5C
		public Vector3 ToRootLocalSpaceVec(Vector3 vec)
		{
			return this.InvCastMx.MultiplyVector(vec);
		}

		// Token: 0x060083C1 RID: 33729 RVA: 0x002E7A78 File Offset: 0x002E5C78
		internal float User_GetLocalRotationAngle(Vector3 worldMoveDirection, Vector3 currentWorldLookForwardDirection)
		{
			Vector3 from = this.ToRootLocalSpaceVec(worldMoveDirection);
			from.y = 0f;
			Vector3 to = this.ToRootLocalSpaceVec(currentWorldLookForwardDirection);
			to.y = 0f;
			from.Normalize();
			to.Normalize();
			return -Vector3.SignedAngle(from, to, Vector3.up);
		}

		// Token: 0x060083C2 RID: 33730 RVA: 0x002E7AC8 File Offset: 0x002E5CC8
		public Vector3 ToRootLocalSpace(Vector3 worldPos)
		{
			return this.InvCastMx.MultiplyPoint3x4(worldPos);
		}

		// Token: 0x060083C3 RID: 33731 RVA: 0x002E7AE4 File Offset: 0x002E5CE4
		public Vector3 RootToWorldSpaceVec(Vector3 vec)
		{
			return this.CastMx.MultiplyVector(vec);
		}

		// Token: 0x060083C4 RID: 33732 RVA: 0x002E7B00 File Offset: 0x002E5D00
		public void User_AddImpulse(LegsAnimator.PelvisImpulseSettings debugPushHipsImpulse, float multiplyPower = 1f, float multiplyDuration = 1f)
		{
			this.User_AddImpulse(new LegsAnimator.ImpulseExecutor(debugPushHipsImpulse, multiplyPower, multiplyDuration));
		}

		// Token: 0x060083C5 RID: 33733 RVA: 0x002E7B10 File Offset: 0x002E5D10
		public void User_AddImpulse(LegsAnimator.ImpulseExecutor newImpulse)
		{
			if (newImpulse.ImpulseDuration <= 0f)
			{
				return;
			}
			this.Impulses.Add(newImpulse);
		}

		// Token: 0x060083C6 RID: 33734 RVA: 0x002E7B2C File Offset: 0x002E5D2C
		public Vector3 RootToWorldSpace(Vector3 localPos)
		{
			return this.CastMx.MultiplyPoint3x4(localPos);
		}

		// Token: 0x060083C7 RID: 33735 RVA: 0x002E7B48 File Offset: 0x002E5D48
		public void User_OverwriteIKCoords(int legID, Vector3? position, Quaternion? rotation = null)
		{
			if (!this.Legs.ContainsIndex(legID, true))
			{
				return;
			}
			this.Legs[legID].OverrideTargetIKPosition(position);
			this.Legs[legID].OverrideTargetIKRotation(rotation);
		}

		// Token: 0x060083C8 RID: 33736 RVA: 0x002E7B80 File Offset: 0x002E5D80
		public void DoBackCompatibilityChecks()
		{
			if (this.ZeroStepsOnNoRaycast)
			{
				this.ZeroStepsOnNoRaycast = false;
				this.NoRaycastGroundBehaviour = LegsAnimator.ENoRaycastBehviour.ZeroFloorSteps;
			}
		}

		// Token: 0x060083C9 RID: 33737 RVA: 0x002E7B98 File Offset: 0x002E5D98
		public bool CheckIfSomeOfTheLegsHasNullBone()
		{
			bool result = false;
			for (int i = 0; i < this.Legs.Count; i++)
			{
				LegsAnimator.Leg leg = this.Legs[i];
				if (leg.BoneStart == null || leg.BoneMid == null || leg.BoneEnd == null)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x060083CA RID: 33738 RVA: 0x002E7BFC File Offset: 0x002E5DFC
		private void IK_Initialize()
		{
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].IK_Initialize(true);
			}
			if (this.UseCustomIK)
			{
				this.CustomIK_Initialize();
			}
		}

		// Token: 0x060083CB RID: 33739 RVA: 0x002E7C40 File Offset: 0x002E5E40
		private void IK_TriggerGlueReinitialize()
		{
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].Glue_Reset(true);
			}
		}

		// Token: 0x060083CC RID: 33740 RVA: 0x002E7C78 File Offset: 0x002E5E78
		private void IK_TriggerGlueInstantTransition()
		{
			this._wasInstantTriggered = true;
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].G_InstantReglue = true;
			}
		}

		// Token: 0x060083CD RID: 33741 RVA: 0x002E7CB4 File Offset: 0x002E5EB4
		public void IK_TriggerReglue(bool onlyIfFar = true)
		{
			for (LegsAnimator.Leg leg = this.Legs[0]; leg != null; leg = leg.NextLeg)
			{
				leg.G_RequestRepose = (onlyIfFar ? LegsAnimator.Leg.GlueReposeRequest.ReposeIfFar : LegsAnimator.Leg.GlueReposeRequest.Repose);
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x060083CE RID: 33742 RVA: 0x002E7CE8 File Offset: 0x002E5EE8
		public float DynamicYScale
		{
			get
			{
				return this.BaseTransform.lossyScale.y / this.InitialBaseScale.y;
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x060083CF RID: 33743 RVA: 0x002E7D08 File Offset: 0x002E5F08
		public float ScaleReference
		{
			get
			{
				return this.finalScaleReference * this.BaseTransform.lossyScale.x;
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x060083D0 RID: 33744 RVA: 0x002E7D24 File Offset: 0x002E5F24
		public float ScaleReferenceNoScale
		{
			get
			{
				return this.finalScaleReference;
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060083D1 RID: 33745 RVA: 0x002E7D2C File Offset: 0x002E5F2C
		public float ScaleReferenceSqrt
		{
			get
			{
				return this.finalScaleReferenceSqrt;
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x060083D2 RID: 33746 RVA: 0x002E7D34 File Offset: 0x002E5F34
		// (set) Token: 0x060083D3 RID: 33747 RVA: 0x002E7D3C File Offset: 0x002E5F3C
		public float FadeOff_lastCameraDistance { get; protected set; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x060083D4 RID: 33748 RVA: 0x002E7D48 File Offset: 0x002E5F48
		// (set) Token: 0x060083D5 RID: 33749 RVA: 0x002E7D50 File Offset: 0x002E5F50
		public Vector3 Up
		{
			get
			{
				return this._worldUpAxisVector;
			}
			set
			{
				this._worldUpAxisVector = value;
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x060083D6 RID: 33750 RVA: 0x002E7D5C File Offset: 0x002E5F5C
		// (set) Token: 0x060083D7 RID: 33751 RVA: 0x002E7D64 File Offset: 0x002E5F64
		public float GroundedTime { get; private set; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060083D8 RID: 33752 RVA: 0x002E7D70 File Offset: 0x002E5F70
		public float InAirTime
		{
			get
			{
				return -this.GroundedTime;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060083D9 RID: 33753 RVA: 0x002E7D7C File Offset: 0x002E5F7C
		// (set) Token: 0x060083DA RID: 33754 RVA: 0x002E7D84 File Offset: 0x002E5F84
		public float MovingTime { get; private set; }

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060083DB RID: 33755 RVA: 0x002E7D90 File Offset: 0x002E5F90
		public float StoppedTime
		{
			get
			{
				return -this.MovingTime;
			}
		}

		// Token: 0x060083DC RID: 33756 RVA: 0x002E7D9C File Offset: 0x002E5F9C
		public void User_RefreshHelperVariablesOnParametersChange()
		{
			if (!this.IsSetupValid())
			{
				return;
			}
			if (this.ScaleReferenceMode == LegsAnimator.ELegsScaleReference.PelvisToGroundDistance)
			{
				this.finalScaleReference = this.HipsToGroundDistanceLocal();
				return;
			}
			if (this.ScaleReferenceMode == LegsAnimator.ELegsScaleReference.FirstLegLength)
			{
				this.finalScaleReference = this.Legs[0].LegLimbLength() / Mathf.Max(0.001f, this.BaseTransform.lossyScale.x);
				return;
			}
			if (this.ScaleReferenceMode == LegsAnimator.ELegsScaleReference.Custom)
			{
				if (this.customScaleReferenceValue < 0f)
				{
					this.customScaleReferenceValue = 0.2f;
				}
				this.finalScaleReference = this.customScaleReferenceValue;
				return;
			}
			if (this.ScaleReferenceMode == LegsAnimator.ELegsScaleReference.PelvisLegAverage)
			{
				this.finalScaleReference = this.HipsToGroundDistanceLocal();
				this.finalScaleReference = Mathf.LerpUnclamped(this.finalScaleReference, this.Legs[0].LegLimbLength() / Mathf.Max(0.001f, this.BaseTransform.lossyScale.x), 0.5f);
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x060083DD RID: 33757 RVA: 0x002E7E88 File Offset: 0x002E6088
		public Transform BaseTransform
		{
			get
			{
				return this.baseTransform;
			}
		}

		// Token: 0x060083DE RID: 33758 RVA: 0x002E7E90 File Offset: 0x002E6090
		protected void Legs_PreCalibrate()
		{
			for (LegsAnimator.Leg leg = this.Legs[0]; leg != null; leg = leg.NextLeg)
			{
				leg.PreCalibrate();
			}
		}

		// Token: 0x060083DF RID: 33759 RVA: 0x002E7EBC File Offset: 0x002E60BC
		private void Legs_CheckAnimatorPose()
		{
			for (LegsAnimator.Leg leg = this.Legs[0]; leg != null; leg = leg.NextLeg)
			{
				leg.CheckAnimatorPose();
			}
		}

		// Token: 0x060083E0 RID: 33760 RVA: 0x002E7EE8 File Offset: 0x002E60E8
		private void Legs_BeginLateUpdate()
		{
			for (LegsAnimator.Leg leg = this.Legs[0]; leg != null; leg = leg.NextLeg)
			{
				leg.BeginLateUpdate();
			}
		}

		// Token: 0x060083E1 RID: 33761 RVA: 0x002E7F14 File Offset: 0x002E6114
		private void Legs_LateUpdate()
		{
			for (LegsAnimator.Leg leg = this.Legs[0]; leg != null; leg = leg.NextLeg)
			{
				leg.LateUpdate();
			}
		}

		// Token: 0x060083E2 RID: 33762 RVA: 0x002E7F40 File Offset: 0x002E6140
		private void Legs_LateUpdate_Apply()
		{
			for (LegsAnimator.Leg leg = this.Legs[0]; leg != null; leg = leg.NextLeg)
			{
				leg.LateUpdate_Apply();
			}
			if (this.UseCustomIK)
			{
				this.CustomIK_ApplyIK();
			}
		}

		// Token: 0x060083E3 RID: 33763 RVA: 0x002E7F7C File Offset: 0x002E617C
		private void Legs_MidLateUpdateAndRaycasting()
		{
			if (this.UseRaycastsForIsGrounded)
			{
				bool flag = false;
				for (int i = 0; i < this.Legs.Count; i++)
				{
					this.Legs[i].PreLateUpdate();
					if (!flag)
					{
						if (this.Legs[i].A_PreWasAligning)
						{
							flag = true;
						}
						else if (this.Legs[i].RaycastHitted && this.Legs[i].groundHitRootSpacePos.y > -this.ScaleReference * 0.05f)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					RaycastHit legGroundHit = this.Legs[0].legGroundHit;
					if (this.Legs[0].DoRaycasting(this._LastAppliedHipsFinalPosition, this._LastAppliedHipsFinalPosition - this.Up * (this.HipsSetup.LastHipsHeightDiff * this.BaseTransform.lossyScale.y * 1.01f + this.ScaleReference * 0.075f)))
					{
						flag = true;
					}
					this.Legs[0].legGroundHit = legGroundHit;
				}
				if (flag)
				{
					if (this._calc_rayGrounding < 0f)
					{
						this._calc_rayGrounding = 0f;
					}
					this._calc_rayGrounding += this.DeltaTime;
					if (this._calc_rayGrounding < 0.05f)
					{
						flag = this._grounded;
					}
				}
				else
				{
					if (this._calc_rayGrounding > 0f)
					{
						this._calc_rayGrounding = 0f;
					}
					this._calc_rayGrounding -= this.DeltaTime;
					if (this._calc_rayGrounding > 0.005f)
					{
						flag = this._grounded;
					}
				}
				if (flag != this._grounded)
				{
					if (flag)
					{
						if (Time.time - this._calc_lastGrounded <= 0.05f)
						{
							return;
						}
						this._calc_lastGrounded = Time.time;
					}
					this.User_SetIsGrounded(flag);
				}
				return;
			}
			for (int j = 0; j < this.Legs.Count; j++)
			{
				this.Legs[j].PreLateUpdate();
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060083E4 RID: 33764 RVA: 0x002E817C File Offset: 0x002E637C
		// (set) Token: 0x060083E5 RID: 33765 RVA: 0x002E8184 File Offset: 0x002E6384
		public float _MainBlend { get; protected set; }

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060083E6 RID: 33766 RVA: 0x002E8190 File Offset: 0x002E6390
		// (set) Token: 0x060083E7 RID: 33767 RVA: 0x002E8198 File Offset: 0x002E6398
		private protected bool _lastMainBlendChanged { protected get; private set; }

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060083E8 RID: 33768 RVA: 0x002E81A4 File Offset: 0x002E63A4
		// (set) Token: 0x060083E9 RID: 33769 RVA: 0x002E81AC File Offset: 0x002E63AC
		public float _MainBlendNoRagdolling { get; protected set; }

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060083EA RID: 33770 RVA: 0x002E81B8 File Offset: 0x002E63B8
		// (set) Token: 0x060083EB RID: 33771 RVA: 0x002E81C0 File Offset: 0x002E63C0
		public float _MainBlendPlusGrounded { get; protected set; }

		// Token: 0x060083EC RID: 33772 RVA: 0x002E81CC File Offset: 0x002E63CC
		public float GetCurrentCullingBlend()
		{
			return this.cullingBlend;
		}

		// Token: 0x060083ED RID: 33773 RVA: 0x002E81D4 File Offset: 0x002E63D4
		private void Start()
		{
			this._started = true;
			this.AllowUpdate = false;
			if (!this.DelayedInitialization)
			{
				this.Initialize();
			}
			base.StartCoroutine(this.IEStart());
		}

		// Token: 0x060083EE RID: 33774 RVA: 0x002E8200 File Offset: 0x002E6400
		private IEnumerator IEStart()
		{
			yield return null;
			yield return null;
			if (this.Rigidbody == null)
			{
				this.Rigidbody = this.BaseTransform.GetComponent<Rigidbody>();
				if (!this.Rigidbody)
				{
					this.Rigidbody = this.BaseTransform.GetComponentInChildren<Rigidbody>();
				}
				if (!this.Rigidbody)
				{
					this.Rigidbody = this.BaseTransform.GetComponentInParent<Rigidbody>();
				}
			}
			this.Initialize();
			yield break;
		}

		// Token: 0x060083EF RID: 33775 RVA: 0x002E8210 File Offset: 0x002E6410
		private void OnEnable()
		{
			if (this._started)
			{
				if (!this.LegsInitialized)
				{
					this.Initialize();
					return;
				}
				this._wasInstantTriggered = false;
			}
		}

		// Token: 0x060083F0 RID: 33776 RVA: 0x002E8230 File Offset: 0x002E6430
		private void ReInitialize()
		{
			this.LegsInitialized = false;
			this.DisposeModules();
			this.Start();
		}

		// Token: 0x060083F1 RID: 33777 RVA: 0x002E8248 File Offset: 0x002E6448
		private void CheckActivation()
		{
			if (this.FadeOffAtDistance < 0.01f)
			{
				this.cullingBlend = 1f;
			}
			else
			{
				bool flag = true;
				if (this.FadeOff_DistanceToCamera == null && Camera.main != null)
				{
					this.FadeOff_DistanceToCamera = Camera.main.transform;
				}
				if (this.FadeOff_DistanceToCamera != null)
				{
					this.FadeOff_lastCameraDistance = Vector3.Distance(this.BaseTransform.position, this.FadeOff_DistanceToCamera.position);
					if (this.FadeOff_lastCameraDistance > this.FadeOffAtDistance)
					{
						flag = false;
					}
				}
				if (flag)
				{
					if (this.cullingBlend < 1f)
					{
						this.cullingBlend = Mathf.Min(1f, Mathf.Lerp(this.cullingBlend, 1.05f, Time.unscaledDeltaTime * 6f));
						this.cullingBlend = Mathf.MoveTowards(this.cullingBlend, 1f, Time.unscaledDeltaTime);
					}
				}
				else
				{
					this.cullingBlend = Mathf.MoveTowards(this.cullingBlend, 0f, Time.unscaledDeltaTime * 1.5f);
				}
			}
			if (this.DisableIfInvisible != null)
			{
				bool flag2 = !this.DisableIfInvisible.isVisible;
				for (int i = 0; i < this.DisableIfInvisibleExtraRenderers.Count; i++)
				{
					if (this.DisableIfInvisibleExtraRenderers[i].isVisible)
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					this.legsWasDisabled = true;
					return;
				}
			}
			if (this.legsWasDisabled && this._MainBlendNoRagdolling > 0f && this.LegsInitialized)
			{
				this.OnLegsReactivate();
				this.legsWasDisabled = false;
			}
		}

		// Token: 0x060083F2 RID: 33778 RVA: 0x002E83D8 File Offset: 0x002E65D8
		private void Update()
		{
			if (!this.LegsInitialized)
			{
				return;
			}
			this.CheckActivation();
			float delta = this.UnscaledDeltaTime ? Time.unscaledDeltaTime : Time.deltaTime;
			this.PrepareValues(delta);
			if (!this.AllowUpdate)
			{
				return;
			}
			if (this.AnimatePhysics)
			{
				return;
			}
			if (this.legsWasDisabled)
			{
				return;
			}
			this.UpdateStack(delta);
		}

		// Token: 0x060083F3 RID: 33779 RVA: 0x002E8434 File Offset: 0x002E6634
		protected virtual void ExtraFixedUpdate()
		{
			if (!this.UseRigidbodyVelocityForIsMoving)
			{
				return;
			}
			if (!this.Rigidbody)
			{
				return;
			}
			Vector3 vector = this.ToRootLocalSpaceVec(this.Rigidbody.velocity);
			vector.y = 0f;
			bool moving = vector.magnitude > this.ScaleReferenceNoScale * 0.02f;
			this.User_SetIsMoving(moving);
		}

		// Token: 0x060083F4 RID: 33780 RVA: 0x002E8494 File Offset: 0x002E6694
		private void LateUpdate()
		{
			if (!this.AllowUpdate)
			{
				return;
			}
			if (this.legsWasDisabled)
			{
				return;
			}
			if (this.AnimatePhysics)
			{
				if (!this._fixedUpdated)
				{
					return;
				}
				this._fixedUpdated = false;
			}
			this.PreLateUpdateStack();
			this.LateUpdateStack();
		}

		// Token: 0x060083F5 RID: 33781 RVA: 0x002E84CC File Offset: 0x002E66CC
		protected virtual void PrepareValues(float delta)
		{
			this._MainBlendNoRagdolling = this.LegsAnimatorBlend * this.cullingBlend * this.protectedBlend;
			this._MainBlend = this._MainBlendNoRagdolling * this.RagdolledDisablerBlend;
			this._MainBlendPlusGrounded = this._MainBlend * this.IsGroundedBlend;
			if (this.Mecanim != null)
			{
				this.AnimatePhysics = (this.Mecanim.updateMode == AnimatorUpdateMode.AnimatePhysics);
			}
			if (this._lastMainBlend != this._MainBlend)
			{
				this._lastMainBlendChanged = true;
				for (int i = 0; i < this.Legs.Count; i++)
				{
					this.Legs[i].IK_UpdateParamsBase();
				}
			}
			else
			{
				this._lastMainBlendChanged = false;
			}
			this._lastMainBlend = this._MainBlend;
		}

		// Token: 0x060083F6 RID: 33782 RVA: 0x002E858C File Offset: 0x002E678C
		protected virtual void UpdateStack(float delta)
		{
			this.MeasurePerformanceUpdate(true);
			this.DeltaTime = delta;
			this.Scale = this.baseTransform.lossyScale.y;
			if (this._MainBlend > 0f)
			{
				if (!this._wasInstantTriggered)
				{
					this.IK_TriggerGlueInstantTransition();
				}
				this.RefreshTargetMovementDirectionHelper();
				this.Controll_Update();
				this.UpdateGroundedBlend();
				this.UpdateMovingBlend();
				this.UpdateSlidingBlend();
				this.Hips_PreCalibrate();
				this.Legs_PreCalibrate();
				this.ExtraControls_Update();
				this.Modules_Update();
			}
			else
			{
				this.Controll_Update();
				this.Legs_PreCalibrate();
				this.legsWasDisabled = true;
			}
			this.MeasurePerformanceUpdate(false);
		}

		// Token: 0x060083F7 RID: 33783 RVA: 0x002E862C File Offset: 0x002E682C
		protected virtual void PreLateUpdateStack()
		{
			this.MeasurePerformancePreLateUpdate(true);
			this.RefreshMatrices();
			this.Legs_CheckAnimatorPose();
			this.Modules_AfterAnimatorCaptureUpdate();
			this.BaseObject_MotionUpdate();
			this.Hips_PreLateUpdate();
			this.Hips_LateUpdate();
			this.Legs_BeginLateUpdate();
			this.MeasurePerformancePreLateUpdate(false);
		}

		// Token: 0x060083F8 RID: 33784 RVA: 0x002E8668 File Offset: 0x002E6868
		protected virtual void LateUpdateStack()
		{
			this.MeasurePerformanceMain(true);
			if (this._MainBlend > 0.001f)
			{
				this.Legs_MidLateUpdateAndRaycasting();
			}
			this.Modules_PreLateUpdate();
			this.Legs_LateUpdate();
			this.Hips_PostLateUpdate();
			this.Modules_LateUpdatePreApply();
			this.Legs_LateUpdate_Apply();
			this.Modules_PostLateUpdate();
			this.MeasurePerformanceMain(false);
		}

		// Token: 0x060083F9 RID: 33785 RVA: 0x002E86BC File Offset: 0x002E68BC
		public virtual void User_UpdateParametersAfterManualChange()
		{
			if (!this.AllowUpdate)
			{
				return;
			}
			this.Modules_UpdateAfterManualChanges();
			for (int i = 0; i < this.Legs.Count; i++)
			{
				this.Legs[i].Leg_UpdateParams();
			}
			if (this.Event_OnStep.GetPersistentEventCount() > 0 || this.StepInfoReceiver)
			{
				this.UseEvents = true;
				return;
			}
			this.UseEvents = false;
		}

		// Token: 0x060083FA RID: 33786 RVA: 0x002E872C File Offset: 0x002E692C
		public void OnAddedReset()
		{
			this.MotionInfluence = new MotionInfluenceProcessor();
			this.MotionInfluence.AxisMotionInfluence.x = 0f;
			this.BaseLegAnimating = new LegsAnimator.LegStepAnimatingParameters();
			this.LegAnimatingSettings.RefreshDefaultCurves();
			this.CustomModules = new List<LegsAnimator.LegsAnimatorCustomModuleHelper>();
		}

		// Token: 0x04007C5D RID: 31837
		[Tooltip("Optional reference to unity's Animator. Legs Animator can use animator's variables to read state of your character movement, like IsGrounded or IsMoving + other extra helpers for custom modules and special calculations.")]
		public Animator Mecanim;

		// Token: 0x04007C5E RID: 31838
		[Tooltip("Animator parameter to read value for auto-define grounded state of the character (you can use LegAnimator.User_SetIsGrounded() through code instead)")]
		public string GroundedParameter = "";

		// Token: 0x04007C5F RID: 31839
		[Tooltip("Animator parameter (bool or float - Bool recommended for quicker Not-Moving reaction) to read value for auto-define movement state of the character (you can use LegAnimator.User_SetIsMoving() through code instead)")]
		public string MovingParameter = "";

		// Token: 0x04007C60 RID: 31840
		private int _hash_Grounded = -1;

		// Token: 0x04007C61 RID: 31841
		private int _hash_Moving = -1;

		// Token: 0x04007C62 RID: 31842
		private bool _hash_MovingIsFloat;

		// Token: 0x04007C63 RID: 31843
		[Range(0f, 0.5f)]
		[HideInInspector]
		public float User_IsMovingMecanim_NotMovingFloat_Threshold = 0.1f;

		// Token: 0x04007C64 RID: 31844
		private int _hash_Sliding = -1;

		// Token: 0x04007C65 RID: 31845
		[Tooltip("Optional Rigidbody which is used for few helper calculations. If rigidbody is assigned, then rigidbody velocity will drive 'Desired Move Direction' value (! only if .IsMoving is true !), unless you use 'User_SetDesiredMovementDirection'")]
		public Rigidbody Rigidbody;

		// Token: 0x04007C66 RID: 31846
		[Tooltip("Use rigidboy velocity state to automatically drive Leg Animator's helper 'IsMoving' flag")]
		public bool UseRigidbodyVelocityForIsMoving;

		// Token: 0x04007C67 RID: 31847
		[Tooltip("Use leg raycasts to automatically define Leg Animator's helper 'IsGrounded' flag")]
		public bool UseRaycastsForIsGrounded;

		// Token: 0x04007C68 RID: 31848
		[Tooltip("Animator parameter to read value for auto-define sliding state of the character - auto fading off gluing (you can use LegAnimator.User_SetIsSliding() through code instead)")]
		public string SlidingParameter = "";

		// Token: 0x04007C69 RID: 31849
		[Tooltip("Optional bone for modules if needed")]
		public Transform SpineBone;

		// Token: 0x04007C6A RID: 31850
		[Tooltip("Optional bone for modules if needed")]
		public Transform ChestBone;

		// Token: 0x04007C6D RID: 31853
		private LegsAnimator.CalibrateTransform _spineBoneCalibrate;

		// Token: 0x04007C6E RID: 31854
		private LegsAnimator.CalibrateTransform _ChestBoneCalibrate;

		// Token: 0x04007C6F RID: 31855
		[Tooltip("Animator parameter to read value for auto-define calculations state of the character. The ragdolled parameter is disabling legs, and other algorithms which can conflict with physical animations. (you can use LegAnimator.User_SetIsRagdolled() through code instead)")]
		public string RagdolledParameter = "";

		// Token: 0x04007C70 RID: 31856
		private int _hash_Ragdolled = -1;

		// Token: 0x04007C71 RID: 31857
		private bool _ragdolled;

		// Token: 0x04007C73 RID: 31859
		[NonSerialized]
		public float MinNonRagdolledForBlendOut;

		// Token: 0x04007C75 RID: 31861
		[Range(0f, 1f)]
		[Tooltip("Calculating leg swing velocity in order to prevent gluing foot when swinging forward during movement forward (during forward swing, foot sometimes is touching ground which can result in gluing foot too soon, especially with ground level increased)\nWhen this value is high, foot will detect gluing less oftem.")]
		[Space(5f)]
		public float SwingHelper;

		// Token: 0x04007C76 RID: 31862
		[Tooltip("Local height value for the glue algorithm. You can try adjusting it's value during character movement and idling, to detect glue more effectively.")]
		public float GluingFloorLevel = 0.05f;

		// Token: 0x04007C77 RID: 31863
		public bool GluingFloorLevelUseOnMoving;

		// Token: 0x04007C78 RID: 31864
		public float GluingFloorLevelOnMoving;

		// Token: 0x04007C79 RID: 31865
		private float _glueingFloorLevel;

		// Token: 0x04007C7A RID: 31866
		[Tooltip("If you want to push out legs out of each other if their IK points are overlapping in one placement")]
		[Space(5f)]
		public float StepPointsOverlapRadius;

		// Token: 0x04007C7C RID: 31868
		public bool UseStepPointsOverlapRadiusOnMoving;

		// Token: 0x04007C7D RID: 31869
		public float StepPointsOverlapRadiusOnMoving;

		// Token: 0x04007C7E RID: 31870
		public MotionInfluenceProcessor MotionInfluence = new MotionInfluenceProcessor();

		// Token: 0x04007C7F RID: 31871
		public UnityEvent Event_OnStep = new UnityEvent();

		// Token: 0x04007C80 RID: 31872
		[Tooltip("Increase to execute step event sooner (speed up step confirmation). Useful if step events are executed too late.")]
		[Range(0f, 0.3f)]
		public float EventExecuteSooner = 0.05f;

		// Token: 0x04007C81 RID: 31873
		[Tooltip("If you want to send step events also during movement idle (in case you already use animation clip events for it)")]
		public bool SendOnMovingGlue;

		// Token: 0x04007C82 RID: 31874
		[Tooltip("When false, it will not allow to send step event when character is stopped")]
		public bool SendOnStopping;

		// Token: 0x04007C83 RID: 31875
		[Tooltip("Enabling triggering step events when character just switched grounded state")]
		public bool StepEventOnLanding;

		// Token: 0x04007C84 RID: 31876
		[Tooltip("Game Object with attached component implementing LegsAnimator.ILegStepInfoReceiver interface to receiver detailed info about leg step")]
		[Space(5f)]
		public Transform StepInfoReceiver;

		// Token: 0x04007C85 RID: 31877
		private LegsAnimator.ILegStepReceiver _StepReceiver;

		// Token: 0x04007C86 RID: 31878
		private LegsAnimator.ILegRaiseReceiver _RaiseReceiver;

		// Token: 0x04007C88 RID: 31880
		[Tooltip("Additional pelvis position push in local space. Can be accesed for custom pelvis offset animation or for constant model pose correction.")]
		public Vector3 ExtraPelvisOffset = Vector3.zero;

		// Token: 0x04007C89 RID: 31881
		[Tooltip("Time which needs to elapse after character stop, to trigger legs repose to most relevant pose in comparison to played idle animation")]
		[global::FPD_Suffix(0f, 2f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float ReposeGluingAfter;

		// Token: 0x04007C8A RID: 31882
		[Tooltip("Enable if you want to use gluing only when character is idling. Useful when it's too much work needed to setup dynamic gluing during movement for your character. (it will still use feet ground align)")]
		public bool GlueOnlyOnIdle;

		// Token: 0x04007C8B RID: 31883
		[Tooltip("Raycasting down direction will be synced with base transform up axis when this feature is enabled.")]
		public bool LocalWorldUp = true;

		// Token: 0x04007C8C RID: 31884
		private float reposeGluingTimer;

		// Token: 0x04007C8D RID: 31885
		private bool reposedGluing;

		// Token: 0x04007C8F RID: 31887
		private Quaternion IK_UseIKRotatorQuat = Quaternion.identity;

		// Token: 0x04007C91 RID: 31889
		[Tooltip("Completely turning off all custom modules scripts execution.")]
		public bool DisableCustomModules;

		// Token: 0x04007C92 RID: 31890
		[Tooltip("Custom coded legs animator modules to change component behaviour without affecting core code")]
		public List<LegsAnimator.LegsAnimatorCustomModuleHelper> CustomModules = new List<LegsAnimator.LegsAnimatorCustomModuleHelper>();

		// Token: 0x04007C93 RID: 31891
		private bool UsingControlModules;

		// Token: 0x04007C94 RID: 31892
		[Tooltip("Power multiplier for pelvis push events")]
		public float ImpulsesPowerMultiplier = 1f;

		// Token: 0x04007C95 RID: 31893
		public float ImpulsesDurationMultiplier = 1f;

		// Token: 0x04007C96 RID: 31894
		[Tooltip("Damping impulses which are pushing body above ground level")]
		[Range(0f, 1f)]
		public float ImpulsesDampUpPushes;

		// Token: 0x04007C97 RID: 31895
		public LegsAnimator.PelvisImpulseSettings DebugPushHipsImpulse = new LegsAnimator.PelvisImpulseSettings(Vector3.down, 0.6f, 1f);

		// Token: 0x04007C98 RID: 31896
		protected List<LegsAnimator.ImpulseExecutor> Impulses = new List<LegsAnimator.ImpulseExecutor>();

		// Token: 0x04007C99 RID: 31897
		private bool _ImpulsesDoWorld;

		// Token: 0x04007C9A RID: 31898
		private bool _ImpulsesDoLocal;

		// Token: 0x04007C9B RID: 31899
		private bool _ImpulsesDoHips;

		// Token: 0x04007C9C RID: 31900
		private Vector3 _ImpulsesWorldPush = Vector3.zero;

		// Token: 0x04007C9D RID: 31901
		private Vector3 _ImpulsesWorldPushInherit = Vector3.zero;

		// Token: 0x04007C9E RID: 31902
		private Vector3 _ImpulsesLocalPush = Vector3.zero;

		// Token: 0x04007C9F RID: 31903
		private Vector3 _ImpulsesLocalPushInherit = Vector3.zero;

		// Token: 0x04007CA0 RID: 31904
		private Vector3 _ImpulsesHipsRotation = Vector3.zero;

		// Token: 0x04007CA1 RID: 31905
		private Vector3 _ImpulsesRotationElastic = Vector3.zero;

		// Token: 0x04007CA2 RID: 31906
		private Vector3 _Hips_RotationElasticLocalOffset = Vector3.zero;

		// Token: 0x04007CA3 RID: 31907
		[Tooltip("Use hips step adjustements and the stability algorithms")]
		public bool UseHips = true;

		// Token: 0x04007CA4 RID: 31908
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		[Tooltip("Whole body lift effect blend")]
		public float HipsHeightStepBlend = 1f;

		// Token: 0x04007CA5 RID: 31909
		[Tooltip("How fast body should adjust up/down")]
		[Range(0f, 1f)]
		public float HipsHeightStepSpeed = 0.7f;

		// Token: 0x04007CA6 RID: 31910
		public LegsAnimator.EHipsAdjustStyle HipsAdjustStyle;

		// Token: 0x04007CA7 RID: 31911
		[Tooltip("Adjusting hips to keep body balance pose")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float StabilizeCenterOfMass = 0.45f;

		// Token: 0x04007CA8 RID: 31912
		[Tooltip("Blend stability pose reference from: initial pose to: current animator pose")]
		[Range(0f, 1f)]
		public float AnimationIsStablePose = 0.75f;

		// Token: 0x04007CA9 RID: 31913
		[Tooltip("How fast body should adjust to the stability pose / to stretch preventer pose")]
		[Range(0f, 1f)]
		public float StabilizingSpeed = 0.375f;

		// Token: 0x04007CAA RID: 31914
		[Range(0f, 1f)]
		[Tooltip("Simulating body behaviour when doing leg steps")]
		public float PushHipsOnLegMove = 0.1f;

		// Token: 0x04007CAB RID: 31915
		[Tooltip("If your setup contains more than 2 legs it can be helpful to prevent overlapping pushes of multiple legs")]
		public bool NormalizePush;

		// Token: 0x04007CAC RID: 31916
		[Tooltip("Related with 'Push Hips On Leg Move' parameter above. How rapidly the pelvis push effect should be animated.")]
		[Range(0f, 1f)]
		public float PushReactionSpeed = 0.3f;

		// Token: 0x04007CAD RID: 31917
		[Tooltip("If Push in Y axis seems to be too strong, you can calm it down with this parameter")]
		[Range(0f, 2f)]
		public float PushYBlend = 1f;

		// Token: 0x04007CAE RID: 31918
		[Space(3f)]
		[Tooltip("Auto adjust hips to prevent leg stretching poses")]
		[Range(0f, 1f)]
		public float HipsStretchPreventer = 0.15f;

		// Token: 0x04007CAF RID: 31919
		public float StretchPreventerSpeed = 0.8f;

		// Token: 0x04007CB0 RID: 31920
		[Space(7f)]
		[Tooltip("Some of the stabilizing features may be not wanted when your character is running, you can blend them automatically to desired amount with this slider (you need to implement IsGrounded/IsMoving controls to give Legs Animator information about your character movement state)")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float StabilizeOnIsMoving = 0.5f;

		// Token: 0x04007CB1 RID: 31921
		private Vector3 _LastAppliedHipsStabilityOffset = Vector3.zero;

		// Token: 0x04007CB2 RID: 31922
		internal Vector3 _LastAppliedHipsFinalPosition = Vector3.zero;

		// Token: 0x04007CB3 RID: 31923
		internal Vector3 _LastAppliedHipsFinalOffset = Vector3.zero;

		// Token: 0x04007CB4 RID: 31924
		internal Quaternion _LastAppliedHipsFinalRotationOffset = Quaternion.identity;

		// Token: 0x04007CB5 RID: 31925
		internal Quaternion _LastHipsRotationOffsetOutsideInfo = Quaternion.identity;

		// Token: 0x04007CB6 RID: 31926
		public Vector3 _Hips_Modules_ExtraWOffset = Vector3.zero;

		// Token: 0x04007CB7 RID: 31927
		public Vector3 _Hips_Modules_ExtraRotOffset = Vector3.zero;

		// Token: 0x04007CB8 RID: 31928
		private bool _updateHipsAdjustements = true;

		// Token: 0x04007CB9 RID: 31929
		[Tooltip("If this model is created out of multiple leg bones hubs, you can define it here")]
		public List<Transform> ExtraHipsHubs = new List<Transform>();

		// Token: 0x04007CBA RID: 31930
		[Tooltip("Enter on the selected option on the right to see description")]
		public LegsAnimator.EHipsHubsHandling HipsHubsHandling = LegsAnimator.EHipsHubsHandling.Detailed;

		// Token: 0x04007CBB RID: 31931
		[Range(0f, 1f)]
		public float HipsHubsBlend = 1f;

		// Token: 0x04007CBC RID: 31932
		[Tooltip("If leg hub is having backbones to compensate target rotation, you can controll the spine bend style with this curve")]
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 3f, 0f, 1f, 1f, 1f)]
		public AnimationCurve HubsBackBonesBlend = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x04007CBD RID: 31933
		[Tooltip("Adding elasticity effect to the hub spine backbones adjustement animation")]
		[Range(0f, 1f)]
		public float HubBackBonesElasticity = 0.1f;

		// Token: 0x04007CBF RID: 31935
		private bool _hipsHubs_using;

		// Token: 0x04007CC0 RID: 31936
		public LegsAnimator.HipsReference HipsSetup = new LegsAnimator.HipsReference();

		// Token: 0x04007CC1 RID: 31937
		public LegsAnimator.EStabilityMode StabilityAlgorithm = LegsAnimator.EStabilityMode.Universal;

		// Token: 0x04007CC2 RID: 31938
		private Vector3 _Hips_StabilityLocalOffset = Vector3.zero;

		// Token: 0x04007CC3 RID: 31939
		private FIMSpace.FTools.FMuscle_Eulers _Hips_RotationMuscle;

		// Token: 0x04007CC4 RID: 31940
		private Vector3 _Hips_FinalStabilityOffset = Vector3.zero;

		// Token: 0x04007CC5 RID: 31941
		public List<LegsAnimator.Leg> Legs = new List<LegsAnimator.Leg>();

		// Token: 0x04007CC6 RID: 31942
		public LegsAnimator.LegStepAnimatingParameters BaseLegAnimating = new LegsAnimator.LegStepAnimatingParameters();

		// Token: 0x04007CC7 RID: 31943
		[Tooltip("Using algorithm responsive for attaching feet to the ground when detected grounded foot in the played animation.")]
		public bool UseGluing = true;

		// Token: 0x04007CC8 RID: 31944
		[Tooltip("You can smoothly change Glue Blend down to transition into sliding if your character is walking on ice or sliding on steep ground.")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float MainGlueBlend = 1f;

		// Token: 0x04007CC9 RID: 31945
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float AdditionalGlueBlend = 1f;

		// Token: 0x04007CCA RID: 31946
		[Space(3f)]
		[Tooltip("If distance from the last attach point exceeds this distance (check scene gizmos) the leg will be detached.")]
		[Range(0f, 1f)]
		public float GlueRangeThreshold = 0.375f;

		// Token: 0x04007CCB RID: 31947
		[Range(0f, 1f)]
		[Tooltip("How quickly leg attachement transition should be proceeded.")]
		public float GlueFadeInSpeed = 0.85f;

		// Token: 0x04007CCC RID: 31948
		[Range(0f, 1f)]
		[Tooltip("If foot animation in original played clip is not reaching floor soon enough, increase it to attach for position slightly below current foot positioning.")]
		public float AllowGlueBelowFoot = 0.2f;

		// Token: 0x04007CCD RID: 31949
		[Tooltip("How quickly leg detachement transition should be proceeded.")]
		[Range(0f, 1f)]
		public float GlueFadeOutSpeed = 0.5f;

		// Token: 0x04007CCE RID: 31950
		[Space(5f)]
		[Tooltip("If leg rotation exceeds this angle during being attach, the leg will be detached.")]
		[global::FPD_Suffix(0f, 90f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float UnglueOn = 30f;

		// Token: 0x04007CCF RID: 31951
		[Space(1f)]
		[Tooltip("When leg glue target position is stretching leg too much it will shift leg target towards source animation leg position.")]
		[Range(0f, 1f)]
		public float AllowGlueDrag = 0.7f;

		// Token: 0x04007CD0 RID: 31952
		[NonSerialized]
		public float DontGlueAttachIfTooNearOppositeLeg;

		// Token: 0x04007CD1 RID: 31953
		[Tooltip("Enter on the value field on the right to see tooltip.")]
		public LegsAnimator.EGlueMode GlueMode = LegsAnimator.EGlueMode.Automatic;

		// Token: 0x04007CD3 RID: 31955
		[Tooltip("Making Gluing animations only local space, which can be helpful when character is standing on the moving platform.")]
		public bool OnlyLocalAnimation;

		// Token: 0x04007CD4 RID: 31956
		[Range(0f, 1f)]
		[Tooltip("Smoothing leg align motion when sudden uneven terrain step occurs")]
		public float SmoothSuddenSteps = 0.85f;

		// Token: 0x04007CD5 RID: 31957
		[Range(0f, 2f)]
		[Space(3f)]
		[Tooltip("Making leg rise a bit over ground when character leg overlaps collision (it's mostly visible on steep slopes)")]
		public float LegElevateBlend = 0.7f;

		// Token: 0x04007CD6 RID: 31958
		[Range(0f, 1f)]
		public float LegElevateHeightLimit = 0.6f;

		// Token: 0x04007CD7 RID: 31959
		[Space(6f)]
		[Tooltip("Overall foot rotation blend on the slope step align.")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float FootRotationBlend = 1f;

		// Token: 0x04007CD8 RID: 31960
		[Space(4f)]
		[Tooltip("How quickly foot should align it's rotation to the slopes")]
		[Range(0f, 1f)]
		public float FootAlignRapidity = 0.75f;

		// Token: 0x04007CD9 RID: 31961
		[Tooltip("If it's human leg limb with foot, then turn it on for the foot bone animation and alignments. But if it's something like spider leg, then disable it")]
		public bool AnimateFeet = true;

		// Token: 0x04007CDA RID: 31962
		[Tooltip("If feet rotation is above this value, feet rotation will be limited to avoid weird foot rotation pose")]
		[global::FPD_Suffix(0f, 90f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "°", true, 0)]
		public float LimitFeetYaw = 30f;

		// Token: 0x04007CDB RID: 31963
		[Range(-0.05f, 0.15f)]
		[Tooltip("Local space ANKLE-step height detection level. It's detail parameter to adjust feet aligning sooner/later when foot is near to ground.")]
		public float AnimationFloorLevel = 0.001f;

		// Token: 0x04007CDC RID: 31964
		public static LegsAnimator _Editor_LastSelectedLA;

		// Token: 0x04007CDE RID: 31966
		private bool _wasInstantTriggered = true;

		// Token: 0x04007CDF RID: 31967
		[SerializeField]
		[HideInInspector]
		private LegsAnimator.ReferencePose setupPose = new LegsAnimator.ReferencePose();

		// Token: 0x04007CE0 RID: 31968
		[SerializeField]
		[HideInInspector]
		public List<LegsAnimator.ReferencePose> ExtraSetupPoses = new List<LegsAnimator.ReferencePose>();

		// Token: 0x04007CE1 RID: 31969
		private bool _grounded = true;

		// Token: 0x04007CE4 RID: 31972
		private bool _moving;

		// Token: 0x04007CE6 RID: 31974
		private bool _sliding;

		// Token: 0x04007CE7 RID: 31975
		protected float NotSlidingBlend = 1f;

		// Token: 0x04007CE8 RID: 31976
		private bool? _wasFadingOn;

		// Token: 0x04007CEB RID: 31979
		protected bool legsWasDisabled;

		// Token: 0x04007CEE RID: 31982
		[Tooltip("Algorithm selector which controls how leg is bent - knee hint.")]
		public FIMSpace.FTools.FimpIK_Limb.FIK_HintMode IKHintMode;

		// Token: 0x04007CEF RID: 31983
		[Tooltip("Dragging Leg if stretched too much, for humanoids this vlaue should be high (around 0.9 - 1.1) for spider or similar creatures it should be lower.\nUsing feet bones can be really helpful to enchance the leg stretch length range!")]
		[Range(0.4f, 1.1f)]
		public float LimitLegStretch = 0.99f;

		// Token: 0x04007CF0 RID: 31984
		[Tooltip("Pushing feet up/down if required for model correction.")]
		public float FeetYOffset;

		// Token: 0x04007CF1 RID: 31985
		[Range(-1f, 1f)]
		[Tooltip("Adjust the visual size of feet in order to make foot aligning calculations more precise.")]
		public float FeetLengthAdjust;

		// Token: 0x04007CF2 RID: 31986
		[SerializeField]
		[Tooltip("When not assigned, component will use this transform as 'Base Transform', but if your movement controller core is located in different transform, assign it here to be fully synchronized.")]
		private Transform baseTransform;

		// Token: 0x04007CF3 RID: 31987
		[Tooltip("The anchor bone for all other limbs.\n! It needs to be parent of Leg Bones !")]
		public Transform Hips;

		// Token: 0x04007CF4 RID: 31988
		private Vector3 InitialBaseScale = Vector3.one;

		// Token: 0x04007CF5 RID: 31989
		[Tooltip("Define helper value for the algorithm, to define raycasting distance - scale for the algorithms to animate model in the correct way.\n\nCheck scene gizmos to adjust this value.")]
		public LegsAnimator.ELegsScaleReference ScaleReferenceMode = LegsAnimator.ELegsScaleReference.PelvisLegAverage;

		// Token: 0x04007CF6 RID: 31990
		[SerializeField]
		private float finalScaleReference = 0.5f;

		// Token: 0x04007CF7 RID: 31991
		[SerializeField]
		private float finalScaleReferenceSqrt = 0.1f;

		// Token: 0x04007CF8 RID: 31992
		[SerializeField]
		private float customScaleReferenceValue = 0.5f;

		// Token: 0x04007CF9 RID: 31993
		[Tooltip("Do component init after few frames of the game (can be useful when waiting for some of the components to be generated, or to initialize component not during T-pose)")]
		public bool DelayedInitialization;

		// Token: 0x04007CFA RID: 31994
		[Tooltip("Hard refresh bones on update: it's required when any of procedurally animated bones is not handled by keyframe animation.\nIf you're sure, your animations are always keyframe animated, you can disable this feature for small performance boost.")]
		public LegsAnimator.ECalibrateMode Calibrate = LegsAnimator.ECalibrateMode.Calibrate;

		// Token: 0x04007CFB RID: 31995
		[Tooltip("If your Unity Animator is using 'Animate Physics' update mode, you should enable this parameter.")]
		public bool AnimatePhysics;

		// Token: 0x04007CFC RID: 31996
		[Tooltip("If time.scale should or shouldn't affect legs animation")]
		public bool UnscaledDeltaTime;

		// Token: 0x04007CFD RID: 31997
		[Tooltip("Disable Legs Animator calculations when this renderer is not seen by any camera (including scene view camera!)")]
		public Renderer DisableIfInvisible;

		// Token: 0x04007CFE RID: 31998
		public List<Renderer> DisableIfInvisibleExtraRenderers = new List<Renderer>();

		// Token: 0x04007CFF RID: 31999
		[Tooltip("Smoothly fade out Legs Animator when far from the camera")]
		public float FadeOffAtDistance;

		// Token: 0x04007D00 RID: 32000
		[NonSerialized]
		public Transform FadeOff_DistanceToCamera;

		// Token: 0x04007D02 RID: 32002
		private Vector3 _worldUpAxisVector = Vector3.up;

		// Token: 0x04007D05 RID: 32005
		[Tooltip("Physics layer mask for leg raycasting. Which objects should be considered as steps.")]
		public LayerMask GroundMask = 1;

		// Token: 0x04007D06 RID: 32006
		public QueryTriggerInteraction RaycastHitTrigger = QueryTriggerInteraction.Ignore;

		// Token: 0x04007D07 RID: 32007
		[Tooltip("Maximum raycasting check range. Check Gizmos on the scene view")]
		[Range(0f, 2f)]
		public float CastDistance = 1f;

		// Token: 0x04007D08 RID: 32008
		public LegsAnimator.ERaycastStartHeight RaycastStartHeight;

		// Token: 0x04007D09 RID: 32009
		[Tooltip("Origin height point for raycasts. Check Gizmos on the scene view")]
		[Range(0.5f, 2.5f)]
		public float RaycastStartHeightMul = 1f;

		// Token: 0x04007D0A RID: 32010
		[Tooltip("How physical raycasting should be done. Enter on the selected style to see tooltip.")]
		public LegsAnimator.ERaycastStyle RaycastStyle;

		// Token: 0x04007D0B RID: 32011
		[Tooltip("Physics detection ray volume size. Sphere Cast can provide more smooth transitions on the edges but costs a bit more.")]
		public LegsAnimator.ERaycastMode RaycastShape;

		// Token: 0x04007D0C RID: 32012
		[Range(0f, 1f)]
		[Tooltip("Shift spherecast hit point result towards original XZ position instead of hit position. Can be helpful to prevent spider legs from being bent too much in narrow spaces.")]
		public float SpherecastRealign;

		// Token: 0x04007D0D RID: 32013
		[Tooltip("Shift spherecast hit point result towards original XZ position instead of hit position. Can be helpful to prevent spider legs from being bent too much in narrow spaces.")]
		public float SpherecastResize = 1f;

		// Token: 0x04007D0E RID: 32014
		[Tooltip("If foot will not find ground beneath, you can trigger different leg behavior in such scenario")]
		public LegsAnimator.ENoRaycastBehviour NoRaycastGroundBehaviour;

		// Token: 0x04007D0F RID: 32015
		[Tooltip("DEPRECATED - Used just for back compatibility - if true, switching NoRaycastGroundBehaviour to ZeroFloorSteps and changing this value to false.")]
		public bool ZeroStepsOnNoRaycast;

		// Token: 0x04007D10 RID: 32016
		public float NoRaycast_KeepAttachedUntilStretch = 1.1f;

		// Token: 0x04007D11 RID: 32017
		[Tooltip("How low whole body can be pulled down when one of the legs raycast hit is lower than default object position.")]
		[Range(0f, 1f)]
		public float BodyStepDown = 0.5f;

		// Token: 0x04007D12 RID: 32018
		[Space(3f)]
		[Tooltip("How high whole body can be pulled up when all legs raycast hits are higher than default object position. (rare case for special character controllers).\nIt can also help out extra spine hubs to adjust on higher steps (for quadrupeds).")]
		[Range(0f, 1f)]
		public float MaxBodyStepUp;

		// Token: 0x04007D13 RID: 32019
		[Tooltip("How fast should be applied fade-out when character starts being ungrounded. (jumping/falling)")]
		[Space(3f)]
		[Range(0f, 1f)]
		public float UngroundFadeSpeed = 0.1f;

		// Token: 0x04007D14 RID: 32020
		[Range(0f, 1f)]
		public float IsMovingFadeSpeed = 0.4f;

		// Token: 0x04007D15 RID: 32021
		private float _calc_rayGrounding;

		// Token: 0x04007D16 RID: 32022
		private float _calc_lastGrounded = -1f;

		// Token: 0x04007D18 RID: 32024
		private float _lastMainBlend = 1f;

		// Token: 0x04007D1C RID: 32028
		[Tooltip("Total blend of the plugin effects. When zero it disables most of the calculations (but not all)")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float LegsAnimatorBlend = 1f;

		// Token: 0x04007D1D RID: 32029
		protected float cullingBlend = 1f;

		// Token: 0x04007D1E RID: 32030
		protected float protectedBlend = 1f;

		// Token: 0x04007D1F RID: 32031
		protected bool AllowUpdate;

		// Token: 0x04007D20 RID: 32032
		protected bool _started;

		// Token: 0x04007D21 RID: 32033
		private bool _fixedUpdated;

		// Token: 0x02001699 RID: 5785
		private struct CalibrateTransform
		{
			// Token: 0x060083FC RID: 33788 RVA: 0x002E8C08 File Offset: 0x002E6E08
			public CalibrateTransform(Transform t)
			{
				this.Transform = t;
				this.initLocalRot = t.localRotation;
			}

			// Token: 0x060083FD RID: 33789 RVA: 0x002E8C20 File Offset: 0x002E6E20
			public void Calibrate()
			{
				this.Transform.localRotation = this.initLocalRot;
			}

			// Token: 0x04007D22 RID: 32034
			public Transform Transform;

			// Token: 0x04007D23 RID: 32035
			private Quaternion initLocalRot;
		}

		// Token: 0x0200169A RID: 5786
		public enum EStepType
		{
			// Token: 0x04007D25 RID: 32037
			IdleGluing,
			// Token: 0x04007D26 RID: 32038
			MovementGluing,
			// Token: 0x04007D27 RID: 32039
			OnLanding,
			// Token: 0x04007D28 RID: 32040
			OnStopping
		}

		// Token: 0x0200169B RID: 5787
		public interface ILegStepReceiver
		{
			// Token: 0x060083FE RID: 33790
			void LegAnimatorStepEvent(LegsAnimator.Leg leg, float power, bool isRight, Vector3 position, Quaternion rotation, LegsAnimator.EStepType type);
		}

		// Token: 0x0200169C RID: 5788
		public interface ILegRaiseReceiver
		{
			// Token: 0x060083FF RID: 33791
			void LegAnimatorRaiseEvent(LegsAnimator.Leg leg, float predictedDistance, bool isRight, Vector3 position, Quaternion rotation, LegsAnimator.EStepType type);
		}

		// Token: 0x0200169D RID: 5789
		[Serializable]
		public class LegsAnimatorCustomModuleHelper
		{
			// Token: 0x17000B9E RID: 2974
			// (get) Token: 0x06008400 RID: 33792 RVA: 0x002E8C34 File Offset: 0x002E6E34
			// (set) Token: 0x06008401 RID: 33793 RVA: 0x002E8C3C File Offset: 0x002E6E3C
			public LegsAnimatorControlModuleBase PlaymodeModule { get; private set; }

			// Token: 0x17000B9F RID: 2975
			// (get) Token: 0x06008402 RID: 33794 RVA: 0x002E8C48 File Offset: 0x002E6E48
			public LegsAnimatorControlModuleBase CurrentModule
			{
				get
				{
					return this.PlaymodeModule;
				}
			}

			// Token: 0x06008403 RID: 33795 RVA: 0x002E8C50 File Offset: 0x002E6E50
			public LegsAnimatorCustomModuleHelper(LegsAnimator get)
			{
				this.Parent = get;
			}

			// Token: 0x06008404 RID: 33796 RVA: 0x002E8C74 File Offset: 0x002E6E74
			public void PreparePlaymodeModule(LegsAnimator parent)
			{
				if (this.PlaymodeModule != null)
				{
					return;
				}
				if (this.ModuleReference == null)
				{
					return;
				}
				this.PlaymodeModule = UnityEngine.Object.Instantiate<LegsAnimatorControlModuleBase>(this.ModuleReference);
				this.PlaymodeModule.Base_Init(parent, this);
			}

			// Token: 0x06008405 RID: 33797 RVA: 0x002E8CB4 File Offset: 0x002E6EB4
			public void DisposeModule()
			{
				if (this.PlaymodeModule != null)
				{
					UnityEngine.Object.Destroy(this.PlaymodeModule);
				}
				this.PlaymodeModule = null;
			}

			// Token: 0x06008406 RID: 33798 RVA: 0x002E8CD8 File Offset: 0x002E6ED8
			public LegsAnimator.Variable RequestVariable(string name, object defaultValue)
			{
				if (this.variables == null)
				{
					this.variables = new List<LegsAnimator.Variable>();
				}
				int hashCode = name.GetHashCode();
				for (int i = 0; i < this.variables.Count; i++)
				{
					if (this.variables[i].GetNameHash == hashCode)
					{
						return this.variables[i];
					}
				}
				LegsAnimator.Variable variable = new LegsAnimator.Variable(name, defaultValue);
				this.variables.Add(variable);
				return variable;
			}

			// Token: 0x04007D29 RID: 32041
			public bool Enabled = true;

			// Token: 0x04007D2A RID: 32042
			public LegsAnimator Parent;

			// Token: 0x04007D2B RID: 32043
			public LegsAnimatorControlModuleBase ModuleReference;

			// Token: 0x04007D2D RID: 32045
			[SerializeField]
			[HideInInspector]
			public List<string> customStringList;

			// Token: 0x04007D2E RID: 32046
			[SerializeField]
			[HideInInspector]
			public List<UnityEngine.Object> customObjectList;

			// Token: 0x04007D2F RID: 32047
			[SerializeField]
			private List<LegsAnimator.Variable> variables = new List<LegsAnimator.Variable>();
		}

		// Token: 0x0200169E RID: 5790
		[Serializable]
		public class PelvisImpulseSettings
		{
			// Token: 0x06008407 RID: 33799 RVA: 0x002E8D4C File Offset: 0x002E6F4C
			public LegsAnimator.PelvisImpulseSettings Copy()
			{
				return (LegsAnimator.PelvisImpulseSettings)base.MemberwiseClone();
			}

			// Token: 0x06008408 RID: 33800 RVA: 0x002E8D5C File Offset: 0x002E6F5C
			public PelvisImpulseSettings()
			{
				this.ImpulseCurve = LegsAnimator.PelvisImpulseSettings.GetDefaultCurveInstance();
			}

			// Token: 0x06008409 RID: 33801 RVA: 0x002E8E14 File Offset: 0x002E7014
			public static AnimationCurve GetDefaultCurveInstance()
			{
				AnimationCurve animationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 0f);
				animationCurve.AddKey(new Keyframe(0.2f, 1f));
				animationCurve.SmoothTangents(1, 0.5f);
				return animationCurve;
			}

			// Token: 0x0600840A RID: 33802 RVA: 0x002E8E54 File Offset: 0x002E7054
			public PelvisImpulseSettings(Vector3 vector3, float duration, float power) : this()
			{
				this.LocalTranslation = vector3;
				this.ImpulseDuration = duration;
				this.PowerMultiplier = power;
			}

			// Token: 0x04007D30 RID: 32048
			public string OptionalName = "Impulse";

			// Token: 0x04007D31 RID: 32049
			[Space(3f)]
			public float PowerMultiplier = 1f;

			// Token: 0x04007D32 RID: 32050
			[Tooltip("Duration of translation impulse in seconds")]
			public float ImpulseDuration = 0.5f;

			// Token: 0x04007D33 RID: 32051
			[Space(5f)]
			public Vector3 WorldTranslation = Vector3.zero;

			// Token: 0x04007D34 RID: 32052
			public Vector3 LocalTranslation = new Vector3(0f, -0.2f, 0.1f);

			// Token: 0x04007D35 RID: 32053
			[Space(5f)]
			public Vector3 HipsRotate = Vector3.zero;

			// Token: 0x04007D36 RID: 32054
			[Space(5f)]
			[Range(0f, 1f)]
			public float InheritElasticness = 0.75f;

			// Token: 0x04007D37 RID: 32055
			[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0f, 1f, 1f, 1f)]
			public AnimationCurve ImpulseCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

			// Token: 0x04007D38 RID: 32056
			[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0f, 1f, 1f, 1f)]
			public AnimationCurve YAxisMultiplyCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);

			// Token: 0x04007D39 RID: 32057
			[Space(5f)]
			[Tooltip("Local Offset Z-forward will bo rotated to face the legs animator's current desired move direction value")]
			public bool AlignWithDesiredMoveDirection;
		}

		// Token: 0x0200169F RID: 5791
		public struct ImpulseExecutor
		{
			// Token: 0x17000BA0 RID: 2976
			// (get) Token: 0x0600840B RID: 33803 RVA: 0x002E8E74 File Offset: 0x002E7074
			public static AnimationCurve DefaultCurve
			{
				get
				{
					if (LegsAnimator.ImpulseExecutor._defaultCurve == null)
					{
						LegsAnimator.ImpulseExecutor._defaultCurve = LegsAnimator.PelvisImpulseSettings.GetDefaultCurveInstance();
					}
					return LegsAnimator.ImpulseExecutor._defaultCurve;
				}
			}

			// Token: 0x17000BA1 RID: 2977
			// (get) Token: 0x0600840C RID: 33804 RVA: 0x002E8E8C File Offset: 0x002E708C
			public static AnimationCurve DefaultCurve11
			{
				get
				{
					if (LegsAnimator.ImpulseExecutor._defaultCurve11 == null)
					{
						LegsAnimator.ImpulseExecutor._defaultCurve11 = AnimationCurve.Linear(0f, 1f, 1f, 1f);
					}
					return LegsAnimator.ImpulseExecutor._defaultCurve11;
				}
			}

			// Token: 0x0600840D RID: 33805 RVA: 0x002E8EB8 File Offset: 0x002E70B8
			public ImpulseExecutor(LegsAnimator.PelvisImpulseSettings settings, float powerMultiplier = 1f, float durationMultiplier = 1f)
			{
				this.Elapsed = 0f;
				this.PowerMultiplier = settings.PowerMultiplier * powerMultiplier;
				this.ImpulseDuration = settings.ImpulseDuration * durationMultiplier;
				this.WorldTranslation = settings.WorldTranslation;
				this.LocalTranslation = settings.LocalTranslation;
				this.InheritElasticness = settings.InheritElasticness;
				this.HipsRotation = settings.HipsRotate;
				this.ImpulseCurve = settings.ImpulseCurve;
				this.YAxisMultiplyCurve = settings.YAxisMultiplyCurve;
				this.AlignDesired = settings.AlignWithDesiredMoveDirection;
			}

			// Token: 0x0600840E RID: 33806 RVA: 0x002E8F40 File Offset: 0x002E7140
			public ImpulseExecutor(Vector3 localOffset, float duration, float elastic = 1f, AnimationCurve curve = null, bool alignWithDesiredDir = false)
			{
				this.Elapsed = 0f;
				this.PowerMultiplier = 1f;
				this.ImpulseDuration = duration;
				this.WorldTranslation = Vector3.zero;
				this.LocalTranslation = localOffset;
				this.InheritElasticness = elastic;
				this.ImpulseCurve = curve;
				if (curve == null)
				{
					this.ImpulseCurve = LegsAnimator.ImpulseExecutor.DefaultCurve;
				}
				this.YAxisMultiplyCurve = LegsAnimator.ImpulseExecutor.DefaultCurve11;
				this.HipsRotation = Vector3.zero;
				this.AlignDesired = alignWithDesiredDir;
			}

			// Token: 0x0600840F RID: 33807 RVA: 0x002E8FB8 File Offset: 0x002E71B8
			public ImpulseExecutor(Vector3 localOffset, Vector3 hipsRotation, float duration, float elastic = 1f, AnimationCurve curve = null, bool alignWithDesiredDir = false)
			{
				this.Elapsed = 0f;
				this.PowerMultiplier = 1f;
				this.ImpulseDuration = duration;
				this.WorldTranslation = Vector3.zero;
				this.HipsRotation = hipsRotation;
				this.LocalTranslation = localOffset;
				this.InheritElasticness = elastic;
				this.ImpulseCurve = curve;
				if (curve == null)
				{
					this.ImpulseCurve = LegsAnimator.ImpulseExecutor.DefaultCurve;
				}
				this.YAxisMultiplyCurve = LegsAnimator.ImpulseExecutor.DefaultCurve11;
				this.AlignDesired = alignWithDesiredDir;
			}

			// Token: 0x06008410 RID: 33808 RVA: 0x002E9030 File Offset: 0x002E7230
			public ImpulseExecutor(float duration, Vector3 worldOffset, float elastic = 1f, AnimationCurve curve = null, bool alignWithDesiredDir = false)
			{
				this.Elapsed = 0f;
				this.PowerMultiplier = 1f;
				this.ImpulseDuration = duration;
				this.WorldTranslation = worldOffset;
				this.HipsRotation = Vector3.zero;
				this.LocalTranslation = Vector3.zero;
				this.InheritElasticness = elastic;
				this.ImpulseCurve = curve;
				if (curve == null)
				{
					this.ImpulseCurve = LegsAnimator.ImpulseExecutor.DefaultCurve;
				}
				this.YAxisMultiplyCurve = LegsAnimator.ImpulseExecutor.DefaultCurve11;
				this.AlignDesired = alignWithDesiredDir;
			}

			// Token: 0x06008411 RID: 33809 RVA: 0x002E90A8 File Offset: 0x002E72A8
			public void Update(float delta)
			{
				this.Elapsed += delta;
			}

			// Token: 0x17000BA2 RID: 2978
			// (get) Token: 0x06008412 RID: 33810 RVA: 0x002E90B8 File Offset: 0x002E72B8
			public bool Finished
			{
				get
				{
					return this.Elapsed >= this.ImpulseDuration;
				}
			}

			// Token: 0x17000BA3 RID: 2979
			// (get) Token: 0x06008413 RID: 33811 RVA: 0x002E90CC File Offset: 0x002E72CC
			public float Progress
			{
				get
				{
					if (this.ImpulseDuration != 0f)
					{
						return this.Elapsed / this.ImpulseDuration;
					}
					return 1f;
				}
			}

			// Token: 0x17000BA4 RID: 2980
			// (get) Token: 0x06008414 RID: 33812 RVA: 0x002E90F0 File Offset: 0x002E72F0
			public float Evaluation
			{
				get
				{
					return this.ImpulseCurve.Evaluate(this.Progress);
				}
			}

			// Token: 0x17000BA5 RID: 2981
			// (get) Token: 0x06008415 RID: 33813 RVA: 0x002E9104 File Offset: 0x002E7304
			public float Elastic
			{
				get
				{
					return this.InheritElasticness;
				}
			}

			// Token: 0x17000BA6 RID: 2982
			// (get) Token: 0x06008416 RID: 33814 RVA: 0x002E910C File Offset: 0x002E730C
			public float Power
			{
				get
				{
					return this.PowerMultiplier;
				}
			}

			// Token: 0x17000BA7 RID: 2983
			// (get) Token: 0x06008417 RID: 33815 RVA: 0x002E9114 File Offset: 0x002E7314
			public Vector3 CurrentLocalOffset
			{
				get
				{
					return this.LocalTranslation * this.Evaluation * this.Power;
				}
			}

			// Token: 0x17000BA8 RID: 2984
			// (get) Token: 0x06008418 RID: 33816 RVA: 0x002E9134 File Offset: 0x002E7334
			public float CurrentLocalYAxisMultiplier
			{
				get
				{
					return this.YAxisMultiplyCurve.Evaluate(this.Progress);
				}
			}

			// Token: 0x17000BA9 RID: 2985
			// (get) Token: 0x06008419 RID: 33817 RVA: 0x002E9148 File Offset: 0x002E7348
			public Vector3 CurrentWorldOffset
			{
				get
				{
					return this.WorldTranslation * this.Evaluation * this.Power;
				}
			}

			// Token: 0x04007D3A RID: 32058
			public float Elapsed;

			// Token: 0x04007D3B RID: 32059
			public float PowerMultiplier;

			// Token: 0x04007D3C RID: 32060
			public float ImpulseDuration;

			// Token: 0x04007D3D RID: 32061
			public Vector3 WorldTranslation;

			// Token: 0x04007D3E RID: 32062
			public Vector3 LocalTranslation;

			// Token: 0x04007D3F RID: 32063
			public float InheritElasticness;

			// Token: 0x04007D40 RID: 32064
			public Vector3 HipsRotation;

			// Token: 0x04007D41 RID: 32065
			public bool AlignDesired;

			// Token: 0x04007D42 RID: 32066
			public AnimationCurve ImpulseCurve;

			// Token: 0x04007D43 RID: 32067
			public AnimationCurve YAxisMultiplyCurve;

			// Token: 0x04007D44 RID: 32068
			private static AnimationCurve _defaultCurve;

			// Token: 0x04007D45 RID: 32069
			private static AnimationCurve _defaultCurve11;
		}

		// Token: 0x020016A0 RID: 5792
		public enum EHipsAdjustStyle
		{
			// Token: 0x04007D47 RID: 32071
			SmoothDamp,
			// Token: 0x04007D48 RID: 32072
			FollowLegHeight
		}

		// Token: 0x020016A1 RID: 5793
		public enum EHipsHubsHandling
		{
			// Token: 0x04007D4A RID: 32074
			[Tooltip("Applying hips movement offset to the selected hub, in order to fix disconnected hips bones (rare case)")]
			FixDisconnected,
			// Token: 0x04007D4B RID: 32075
			[Tooltip("Detailed mode is computing hips hub offsets individually, giving more realistic effect but costs a bit more")]
			Detailed
		}

		// Token: 0x020016A2 RID: 5794
		[Serializable]
		public class HipsReference
		{
			// Token: 0x17000BAA RID: 2986
			// (get) Token: 0x0600841A RID: 33818 RVA: 0x002E9168 File Offset: 0x002E7368
			// (set) Token: 0x0600841B RID: 33819 RVA: 0x002E9170 File Offset: 0x002E7370
			public LegsAnimator Owner { get; private set; }

			// Token: 0x17000BAB RID: 2987
			// (get) Token: 0x0600841C RID: 33820 RVA: 0x002E917C File Offset: 0x002E737C
			// (set) Token: 0x0600841D RID: 33821 RVA: 0x002E9184 File Offset: 0x002E7384
			public List<LegsAnimator.Leg> ChildLegs { get; private set; }

			// Token: 0x17000BAC RID: 2988
			// (get) Token: 0x0600841E RID: 33822 RVA: 0x002E9190 File Offset: 0x002E7390
			// (set) Token: 0x0600841F RID: 33823 RVA: 0x002E9198 File Offset: 0x002E7398
			public Transform bone { get; private set; }

			// Token: 0x17000BAD RID: 2989
			// (get) Token: 0x06008420 RID: 33824 RVA: 0x002E91A4 File Offset: 0x002E73A4
			// (set) Token: 0x06008421 RID: 33825 RVA: 0x002E91AC File Offset: 0x002E73AC
			public FIMSpace.FTools.UniRotateBone UniRotate { get; private set; }

			// Token: 0x06008422 RID: 33826 RVA: 0x002E91B8 File Offset: 0x002E73B8
			public void Initialize(LegsAnimator owner, Transform bone, Transform root)
			{
				this.Owner = owner;
				this.bone = bone;
				this.root = root;
				this.initLocalPos = bone.localPosition;
				this.initLocalRot = bone.localRotation;
				this.ExtraNonElasticOffset = Vector3.zero;
				this._Hips_StabilityLocalAdjustement = Vector3.zero;
				this._Hips_sd_StabilAdjustm = Vector3.zero;
				this.InitHipsPositionRootSpace = root.InverseTransformPoint(bone.position);
				this.InitialHipsHeightLocal = this.InitHipsPositionRootSpace.y;
				if (this.HipsMuscle == null)
				{
					this.HipsMuscle = new FIMSpace.FTools.FMuscle_Vector3();
				}
				if (this.HipsRotMuscle == null)
				{
					this.HipsRotMuscle = new FIMSpace.FTools.FMuscle_Quaternion();
				}
				this.HipsMuscle.Initialize(Vector3.zero);
				this.HipsRotMuscle.Initialize(Quaternion.identity);
				this.UniRotate = new FIMSpace.FTools.UniRotateBone(bone, root);
				this.Calibrate();
			}

			// Token: 0x06008423 RID: 33827 RVA: 0x002E9290 File Offset: 0x002E7490
			internal void PrepareLegs()
			{
				this.ChildLegs = new List<LegsAnimator.Leg>();
				if (!this.Owner._hipsHubs_using)
				{
					this.ChildLegs = this.Owner.Legs;
				}
				else
				{
					for (int i = 0; i < this.Owner.Legs.Count; i++)
					{
						bool? flag = this.IsFirstParent(this.Owner.Legs[i], this.bone);
						bool? flag2 = flag;
						bool flag3 = true;
						if (flag2.GetValueOrDefault() == flag3 & flag2 != null)
						{
							this.ChildLegs.Add(this.Owner.Legs[i]);
						}
						else if (flag == null && this == this.Owner.HipsSetup)
						{
							this.ChildLegs.Add(this.Owner.Legs[i]);
						}
					}
				}
				for (int j = 0; j < this.ChildLegs.Count; j++)
				{
					this.ChildLegs[j].AssignParentHub(this);
				}
			}

			// Token: 0x17000BAE RID: 2990
			// (get) Token: 0x06008424 RID: 33828 RVA: 0x002E93A0 File Offset: 0x002E75A0
			// (set) Token: 0x06008425 RID: 33829 RVA: 0x002E93A8 File Offset: 0x002E75A8
			public List<LegsAnimator.HipsReference.HipsHubBackbone> HubBackBones { get; private set; }

			// Token: 0x06008426 RID: 33830 RVA: 0x002E93B4 File Offset: 0x002E75B4
			internal void PrepareHubBones()
			{
				this.PrepareLegs();
				this.HubBackBones = new List<LegsAnimator.HipsReference.HipsHubBackbone>();
				Transform frontBone = this.bone;
				Transform parent = this.bone.parent;
				while (parent != null)
				{
					bool flag = false;
					for (int i = 0; i < this.Owner.HipsHubs.Count; i++)
					{
						if (parent == this.Owner.HipsHubs[i].bone)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
					LegsAnimator.HipsReference.HipsHubBackbone hipsHubBackbone = new LegsAnimator.HipsReference.HipsHubBackbone(this.Owner, parent);
					hipsHubBackbone.frontBone = frontBone;
					this.HubBackBones.Add(hipsHubBackbone);
					if (parent == this.Owner.HipsSetup.bone)
					{
						break;
					}
					frontBone = parent;
					parent = parent.parent;
				}
			}

			// Token: 0x06008427 RID: 33831 RVA: 0x002E9480 File Offset: 0x002E7680
			private bool? IsFirstParent(LegsAnimator.Leg leg, Transform hub)
			{
				if (leg.BoneStart == null)
				{
					return new bool?(false);
				}
				Transform transform = leg.BoneStart;
				while (transform != null)
				{
					if (transform == hub)
					{
						return new bool?(true);
					}
					if (transform == this.Owner.Hips)
					{
						return new bool?(false);
					}
					for (int i = 0; i < this.Owner.ExtraHipsHubs.Count; i++)
					{
						if (transform == this.Owner.ExtraHipsHubs[i])
						{
							return new bool?(false);
						}
					}
					transform = transform.parent;
				}
				return null;
			}

			// Token: 0x06008428 RID: 33832 RVA: 0x002E952C File Offset: 0x002E772C
			public void Reset()
			{
				this.Calibrate();
				this._Hips_LastHipsOffset = 0f;
			}

			// Token: 0x06008429 RID: 33833 RVA: 0x002E9540 File Offset: 0x002E7740
			public void PreCalibrate()
			{
				this.UniRotate.PreCalibrate();
				if (this.Owner.Calibrate != LegsAnimator.ECalibrateMode.FixedCalibrate)
				{
					this.UniRotate.PreCalibrate();
				}
				else
				{
					this.bone.localPosition = this.LastKeyframeLocalPosition;
					this.bone.localRotation = this.LastKeyframeLocalRotation;
				}
				if (this.HubBackBones != null)
				{
					for (int i = 0; i < this.HubBackBones.Count; i++)
					{
						this.HubBackBones[i].PreCalibrate();
					}
				}
			}

			// Token: 0x0600842A RID: 33834 RVA: 0x002E95C4 File Offset: 0x002E77C4
			public void Calibrate()
			{
				this.LastKeyframePosition = this.bone.position;
				this.LastKeyframeLocalPosition = this.bone.localPosition;
				this.LastKeyframeLocalRotation = this.bone.localRotation;
				this.LastKeyframeRotation = this.bone.rotation;
				this.LastRootLocalPos = this.Owner.ToRootLocalSpace(this.LastKeyframePosition);
				this.LastHipsHeightDiff = this.GetHeightDiff(this.LastRootLocalPos.y);
				if (this.HubBackBones != null)
				{
					for (int i = 0; i < this.HubBackBones.Count; i++)
					{
						this.HubBackBones[i].Calibrate();
					}
				}
			}

			// Token: 0x0600842B RID: 33835 RVA: 0x002E9674 File Offset: 0x002E7874
			public float GetHeightDiff(float rootSpaceHeight)
			{
				return Mathf.InverseLerp(0f, this.InitialHipsHeightLocal, rootSpaceHeight);
			}

			// Token: 0x0600842C RID: 33836 RVA: 0x002E9688 File Offset: 0x002E7888
			public void CopyMuscleSettingsFrom(LegsAnimator.HipsReference hipsSetup)
			{
				this.HipsMuscle.Acceleration = hipsSetup.HipsMuscle.Acceleration;
				this.HipsMuscle.AccelerationLimit = hipsSetup.HipsMuscle.AccelerationLimit;
				this.HipsMuscle.Damping = hipsSetup.HipsMuscle.Damping;
				this.HipsMuscle.BrakePower = hipsSetup.HipsMuscle.BrakePower;
			}

			// Token: 0x17000BAF RID: 2991
			// (get) Token: 0x0600842D RID: 33837 RVA: 0x002E96F0 File Offset: 0x002E78F0
			public Vector3 _Get_Hips_StabilityLocalAdjustement
			{
				get
				{
					return this._Hips_StabilityLocalAdjustement;
				}
			}

			// Token: 0x0600842E RID: 33838 RVA: 0x002E96F8 File Offset: 0x002E78F8
			public Vector3 CalculateCenterOfMassStability(float stabilizingMultiplier)
			{
				if (this.Owner.StabilizeCenterOfMass > 0f)
				{
					Vector3 vector = new Vector3(0f, 0f, 0f);
					float num = (float)this.ChildLegs.Count;
					if (this.Owner.StabilityAlgorithm == LegsAnimator.EStabilityMode.Biped_Deprecated)
					{
						for (int i = 0; i < this.ChildLegs.Count; i++)
						{
							LegsAnimator.Leg leg = this.ChildLegs[i];
							Vector3 b = leg.AnkleH.Bone.TransformVector(leg.AnkleToFeetEnd * 0.6f);
							Vector3 previousFinalIKPosForStability = leg._PreviousFinalIKPosForStability;
							Vector3 a = this.Owner.ToRootLocalSpace(previousFinalIKPosForStability + b);
							Vector3 initialPosInRootSpace = leg.InitialPosInRootSpace;
							initialPosInRootSpace.y += this._Hips_LastHipsOffset;
							Vector3 b2;
							if (this.Owner.AnimationIsStablePose >= 1f)
							{
								b2 = leg.AnkleH.LastKeyframeRootPos;
							}
							else if (this.Owner.AnimationIsStablePose <= 0f)
							{
								b2 = initialPosInRootSpace;
							}
							else
							{
								b2 = Vector3.LerpUnclamped(initialPosInRootSpace, leg.AnkleH.LastKeyframeRootPos, this.Owner.AnimationIsStablePose);
							}
							Vector3 a2 = a - b2;
							a2.y *= 0.25f;
							vector += a2 * leg.BlendWeight * 0.5f * (stabilizingMultiplier * this.Owner.StabilizeCenterOfMass);
						}
						vector.y /= num;
					}
					else if (this.Owner.StabilityAlgorithm == LegsAnimator.EStabilityMode.Universal)
					{
						Vector3 lastRootLocalPos = this.LastRootLocalPos;
						for (int j = 0; j < this.ChildLegs.Count; j++)
						{
							LegsAnimator.Leg leg2 = this.ChildLegs[j];
							Vector3 initialPosInRootSpace2 = leg2.InitialPosInRootSpace;
							initialPosInRootSpace2.y += this._Hips_LastHipsOffset;
							Vector3 b3;
							if (this.Owner.AnimationIsStablePose >= 1f)
							{
								b3 = leg2.AnkleH.LastKeyframeRootPos;
							}
							else if (this.Owner.AnimationIsStablePose <= 0f)
							{
								b3 = initialPosInRootSpace2;
							}
							else
							{
								b3 = Vector3.LerpUnclamped(initialPosInRootSpace2, leg2.AnkleH.LastKeyframeRootPos, this.Owner.AnimationIsStablePose);
							}
							Vector3 a3 = lastRootLocalPos - b3;
							Vector3 b4 = this.Owner.ToRootLocalSpace(leg2._PreviousFinalIKPosForStability);
							Vector3 b5 = lastRootLocalPos - b4;
							Vector3 a4 = a3 - b5;
							a4.y *= 0.25f;
							vector += a4 * leg2.BlendWeight * (stabilizingMultiplier * this.Owner.StabilizeCenterOfMass) / num;
						}
					}
					if (vector.y > 0f)
					{
						vector.y = 0f;
					}
					if (this.Owner.StabilizingSpeed < 1f)
					{
						float duration = 0f;
						if (this.Owner.StabilizingSpeed < 1f)
						{
							duration = 0.001f + (1f - this.Owner.StabilizingSpeed) * 0.4f;
						}
						this.Owner.ValueTowards(ref this._Hips_StabilityLocalAdjustement, vector, ref this._Hips_sd_StabilAdjustm, duration);
					}
					else
					{
						this._Hips_StabilityLocalAdjustement = vector;
					}
				}
				else
				{
					this._Hips_StabilityLocalAdjustement = Vector3.zero;
				}
				return this._Hips_StabilityLocalAdjustement;
			}

			// Token: 0x0600842F RID: 33839 RVA: 0x002E9A48 File Offset: 0x002E7C48
			public Vector3 CalculateStretchPreventerOffset()
			{
				if (this.Owner.HipsStretchPreventer < 0.0001f)
				{
					return Vector3.zero;
				}
				Vector3 vector = Vector3.zero;
				float num = 0f;
				Vector3 vector2 = this.LastRootLocalPos;
				vector2.y = 0f;
				vector2 = this.Owner.baseTransform.TransformPoint(vector2);
				for (int i = 0; i < this.ChildLegs.Count; i++)
				{
					LegsAnimator.Leg leg = this.ChildLegs[i];
					float stretchValue = leg.IKProcessor.GetStretchValue(leg._PreviousFinalIKPosForStability);
					if (stretchValue > this.Owner.LimitLegStretch * 0.975f)
					{
						num += 1f;
						float num2 = stretchValue - this.Owner.LimitLegStretch * 0.975f;
						Vector3 vector3 = vector2 - leg._PreviousFinalIKPosForStability;
						vector3 = this.Owner.ToRootLocalSpaceVec(vector3);
						if (vector3.y > 0f)
						{
							vector3.y = 0f;
						}
						vector3.x *= -0.6f;
						vector3.z *= -0.6f;
						vector += vector3 * Mathf.Clamp(num2 * 3f, 0f, 0.5f);
					}
				}
				if (this.Owner.StretchPreventerSpeed < 1f)
				{
					float num3 = Mathf.Lerp(8f, 40f, this.Owner.StretchPreventerSpeed) * this.Owner.DeltaTime;
					if (num > 0f)
					{
						this._stretchPreventerOff = Vector3.Lerp(this._stretchPreventerOff, vector / num, num3);
					}
					else
					{
						this._stretchPreventerOff = Vector3.Lerp(this._stretchPreventerOff, Vector3.zero, num3 * 0.7f);
					}
				}
				else
				{
					this._stretchPreventerOff = vector;
				}
				return this._stretchPreventerOff;
			}

			// Token: 0x06008430 RID: 33840 RVA: 0x002E9C1C File Offset: 0x002E7E1C
			public Vector3 CalculateGlueMovePush()
			{
				Vector3 vector = Vector3.zero;
				if (this.Owner.GlueBlend < 0.0001f)
				{
					return vector;
				}
				for (int i = 0; i < this.ChildLegs.Count; i++)
				{
					LegsAnimator.Leg leg = this.ChildLegs[i];
					if ((leg.G_Attached || leg.G_DuringLegAdjustMovement) && leg.G_LastLegMoveDistanceFactor > 0.055f && leg.G_GlueInternalTransition > 0f && leg.G_GlueInternalTransition < 1f && leg.G_HandlerExecutingLegAnimationMode == LegsAnimator.EGlueMode.Idle)
					{
						Vector3 b = leg.AnkleH.Bone.TransformVector(leg.AnkleToFeetEnd);
						Vector3 vector2 = this.Owner.ToRootLocalSpace(leg._PreviousFinalIKPosForStability + b);
						vector2.z = -vector2.z;
						float num = this.Owner.BaseLegAnimating.PushHipsOnMoveCurve.Evaluate(leg.G_GlueInternalTransition);
						Vector3 vector3 = -vector2 * num * 1f;
						vector3.y -= num * leg.G_LastLegMoveDistanceFactor * this.Owner.ScaleReferenceNoScale * 0.75f;
						Vector3 a;
						if (this.Owner.NormalizePush)
						{
							float num2 = Mathf.Min(1f, vector3.magnitude / (this.Owner.ScaleReferenceNoScale * 0.33f));
							num2 *= num2;
							a = vector3.normalized * this.Owner.ScaleReferenceNoScale * 0.33f * num2;
						}
						else
						{
							a = vector3;
						}
						a.y *= this.Owner.PushYBlend;
						vector += a * leg.BlendWeight;
					}
				}
				return vector;
			}

			// Token: 0x17000BB0 RID: 2992
			// (get) Token: 0x06008431 RID: 33841 RVA: 0x002E9DEC File Offset: 0x002E7FEC
			// (set) Token: 0x06008432 RID: 33842 RVA: 0x002E9DF4 File Offset: 0x002E7FF4
			public float _Hips_LastHipsOffset { get; private set; }

			// Token: 0x17000BB1 RID: 2993
			// (get) Token: 0x06008433 RID: 33843 RVA: 0x002E9E00 File Offset: 0x002E8000
			// (set) Token: 0x06008434 RID: 33844 RVA: 0x002E9E08 File Offset: 0x002E8008
			public float _Hips_StepHeightAdjustOffset { get; private set; }

			// Token: 0x17000BB2 RID: 2994
			// (get) Token: 0x06008435 RID: 33845 RVA: 0x002E9E14 File Offset: 0x002E8014
			// (set) Token: 0x06008436 RID: 33846 RVA: 0x002E9E1C File Offset: 0x002E801C
			public Vector3 ExtraNonElasticOffset { get; internal set; }

			// Token: 0x17000BB3 RID: 2995
			// (get) Token: 0x06008437 RID: 33847 RVA: 0x002E9E28 File Offset: 0x002E8028
			// (set) Token: 0x06008438 RID: 33848 RVA: 0x002E9E30 File Offset: 0x002E8030
			public Vector3 _PreHipsAdjustPosition { get; internal set; }

			// Token: 0x06008439 RID: 33849 RVA: 0x002E9E3C File Offset: 0x002E803C
			private void AnimateStepAdjustTo(float yOffset)
			{
				if (this.Owner.HipsHeightStepSpeed >= 1f)
				{
					this._Hips_StepHeightAdjustOffset = yOffset;
					return;
				}
				float landingBoost = this.Owner.GetLandingBoost();
				if (this.Owner.HipsAdjustStyle == LegsAnimator.EHipsAdjustStyle.FollowLegHeight && yOffset < this._Hips_StepHeightAdjustOffset && this._h_lowestHitLeg != -1)
				{
					Vector3 vector = this.Owner.Legs[this._h_lowestHitLeg]._PreviousFinalIKPos;
					vector = this.Owner.ToRootLocalSpace(vector);
					vector.y -= this.Owner.ScaleReferenceNoScale * 0.325f;
					if (vector.y > yOffset)
					{
						yOffset = vector.y;
					}
				}
				this._Hips_StepHeightAdjustOffset = Mathf.SmoothDamp(this._Hips_StepHeightAdjustOffset, yOffset, ref this._sd_Hips_StepHeightAdjustOffset, Mathf.LerpUnclamped(0.4f, 0.01f, landingBoost), 1000000f, this.Owner.DeltaTime);
				this._h_lowestHitLeg = -1;
			}

			// Token: 0x0600843A RID: 33850 RVA: 0x002E9F24 File Offset: 0x002E8124
			public float CalculateBodyAdjust()
			{
				this._Hips_LastHipsOffset = 0f;
				if (this.Owner.HipsHeightStepBlend <= 0f)
				{
					return 0f;
				}
				if (this.Owner.IsGrounded)
				{
					Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
					Vector3 vector2 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
					for (int i = 0; i < this.ChildLegs.Count; i++)
					{
						LegsAnimator.Leg leg = this.ChildLegs[i];
						if (leg.RaycastHitted)
						{
							Vector3 vector3 = leg.LastGroundHit.point;
							vector3 = this.Owner.ToRootLocalSpace(vector3);
							if (vector3.y <= 0f)
							{
								if (-vector3.y < this.Owner.BodyStepDown * this.Owner.ScaleReferenceNoScale && vector3.y < vector.y)
								{
									vector = vector3;
									this._h_lowestHitLeg = i;
								}
							}
							else if (vector3.y < this.Owner.MaxBodyStepUp * this.Owner.ScaleReferenceNoScale && vector3.y < vector.y)
							{
								vector2 = vector3;
							}
						}
					}
					bool flag = false;
					if (vector.x != 3.4028235E+38f && this.Owner.BodyStepDown > 0f && vector.y <= 0f)
					{
						this.AnimateStepAdjustTo(vector.y);
						flag = true;
					}
					if (!flag && this.Owner.MaxBodyStepUp > 0f && vector2.x != 3.4028235E+38f)
					{
						this.AnimateStepAdjustTo(vector2.y);
						flag = true;
					}
					if (!flag)
					{
						this.AnimateStepAdjustTo(0f);
					}
				}
				else
				{
					this.AnimateStepAdjustTo(0f);
				}
				float num = this.Owner.HipsBlendWeight * this.Owner._MainBlend * this.Owner.IsGroundedBlend * this.Owner.RagdolledDisablerBlend;
				this._Hips_LastHipsOffset = this._Hips_StepHeightAdjustOffset * this.Owner.baseTransform.lossyScale.y * num;
				return this._Hips_LastHipsOffset;
			}

			// Token: 0x0600843B RID: 33851 RVA: 0x002EA14C File Offset: 0x002E834C
			public Vector3 CalculateStretchReadjust()
			{
				Vector3 vector = Vector3.zero;
				for (int i = 0; i < this.ChildLegs.Count; i++)
				{
					LegsAnimator.Leg leg = this.ChildLegs[i];
					Vector3 vector2 = leg._FinalIKPos - vector;
					if (leg.IKProcessor.GetStretchValue(vector2) > this.Owner.LimitLegStretch)
					{
						Vector3 notStretchedPositionTowards = leg.IKProcessor.GetNotStretchedPositionTowards(vector2, this.Owner.LimitLegStretch);
						Vector3 b = vector2 - notStretchedPositionTowards;
						vector += b;
					}
				}
				vector = this.Owner.ToRootLocalSpaceVec(vector);
				this._reAdjustLocal = Vector3.SmoothDamp(this._reAdjustLocal, vector, ref this._sd_readj, 0.1f, 10000000f, this.Owner.DeltaTime);
				return this._reAdjustLocal;
			}

			// Token: 0x0600843C RID: 33852 RVA: 0x002EA214 File Offset: 0x002E8414
			public Vector3 SmoothPushOffset(Vector3 pushLocalOffset, float pushDuration)
			{
				this.Owner.ValueTowards(ref this._pushSmoothed, pushLocalOffset, ref this._sd_pushSmoothed, pushDuration);
				return this._pushSmoothed;
			}

			// Token: 0x0600843D RID: 33853 RVA: 0x002EA238 File Offset: 0x002E8438
			public Vector3 AnimateOffset(Vector3 hubOffset)
			{
				return hubOffset;
			}

			// Token: 0x04007D4D RID: 32077
			[Tooltip("Applying elasticity algorithm on the pelvis bone align motion, to make it look more organic.")]
			[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
			public float HipsElasticityBlend = 1f;

			// Token: 0x04007D4E RID: 32078
			public FIMSpace.FTools.FMuscle_Vector3 HipsMuscle;

			// Token: 0x04007D4F RID: 32079
			[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
			public float HipsRotElasticityBlend;

			// Token: 0x04007D50 RID: 32080
			public FIMSpace.FTools.FMuscle_Quaternion HipsRotMuscle;

			// Token: 0x04007D51 RID: 32081
			[NonSerialized]
			public Vector3 LastKeyframePosition;

			// Token: 0x04007D52 RID: 32082
			[NonSerialized]
			public Vector3 LastKeyframeLocalPosition;

			// Token: 0x04007D53 RID: 32083
			[NonSerialized]
			public Quaternion LastKeyframeRotation;

			// Token: 0x04007D54 RID: 32084
			[NonSerialized]
			public Quaternion LastKeyframeLocalRotation;

			// Token: 0x04007D55 RID: 32085
			[NonSerialized]
			public Vector3 LastRootLocalPos;

			// Token: 0x04007D57 RID: 32087
			[NonSerialized]
			public float LastHipsHeightDiff;

			// Token: 0x04007D58 RID: 32088
			[NonSerialized]
			public Vector3 InitHipsPositionRootSpace;

			// Token: 0x04007D59 RID: 32089
			[NonSerialized]
			public float InitialHipsHeightLocal;

			// Token: 0x04007D5A RID: 32090
			[NonSerialized]
			internal Quaternion _LastHipsRotationOffsetOutsideInfo = Quaternion.identity;

			// Token: 0x04007D5B RID: 32091
			private Transform root;

			// Token: 0x04007D5D RID: 32093
			private Vector3 initLocalPos;

			// Token: 0x04007D5E RID: 32094
			private Quaternion initLocalRot;

			// Token: 0x04007D61 RID: 32097
			private Vector3 _Hips_StabilityLocalAdjustement = Vector3.zero;

			// Token: 0x04007D62 RID: 32098
			private Vector3 _Hips_sd_StabilAdjustm = Vector3.zero;

			// Token: 0x04007D63 RID: 32099
			private Vector3 _stretchPreventerOff = Vector3.zero;

			// Token: 0x04007D68 RID: 32104
			private float _sd_Hips_StepHeightAdjustOffset;

			// Token: 0x04007D69 RID: 32105
			private int _h_lowestHitLeg = -1;

			// Token: 0x04007D6A RID: 32106
			private Vector3 _reAdjustLocal = Vector3.zero;

			// Token: 0x04007D6B RID: 32107
			private Vector3 _sd_readj = Vector3.zero;

			// Token: 0x04007D6C RID: 32108
			private Vector3 _pushSmoothed = Vector3.zero;

			// Token: 0x04007D6D RID: 32109
			private Vector3 _sd_pushSmoothed = Vector3.zero;

			// Token: 0x020016A3 RID: 5795
			public class HipsHubBackbone
			{
				// Token: 0x17000BB4 RID: 2996
				// (get) Token: 0x0600843F RID: 33855 RVA: 0x002EA2BC File Offset: 0x002E84BC
				// (set) Token: 0x06008440 RID: 33856 RVA: 0x002EA2C4 File Offset: 0x002E84C4
				public LegsAnimator Owner { get; private set; }

				// Token: 0x17000BB5 RID: 2997
				// (get) Token: 0x06008441 RID: 33857 RVA: 0x002EA2D0 File Offset: 0x002E84D0
				// (set) Token: 0x06008442 RID: 33858 RVA: 0x002EA2D8 File Offset: 0x002E84D8
				public Transform bone { get; private set; }

				// Token: 0x17000BB6 RID: 2998
				// (get) Token: 0x06008443 RID: 33859 RVA: 0x002EA2E4 File Offset: 0x002E84E4
				// (set) Token: 0x06008444 RID: 33860 RVA: 0x002EA2EC File Offset: 0x002E84EC
				public Quaternion initialLocalRotation { get; private set; }

				// Token: 0x17000BB7 RID: 2999
				// (get) Token: 0x06008445 RID: 33861 RVA: 0x002EA2F8 File Offset: 0x002E84F8
				// (set) Token: 0x06008446 RID: 33862 RVA: 0x002EA300 File Offset: 0x002E8500
				public Vector3 keyframePosition { get; private set; }

				// Token: 0x17000BB8 RID: 3000
				// (get) Token: 0x06008447 RID: 33863 RVA: 0x002EA30C File Offset: 0x002E850C
				// (set) Token: 0x06008448 RID: 33864 RVA: 0x002EA314 File Offset: 0x002E8514
				public Quaternion TargetRotation { get; internal set; }

				// Token: 0x06008449 RID: 33865 RVA: 0x002EA320 File Offset: 0x002E8520
				public HipsHubBackbone(LegsAnimator owner, Transform b)
				{
					this.Owner = owner;
					this.bone = b;
					this.initialLocalRotation = b.localRotation;
					this._FMuscle = new FIMSpace.FTools.FMuscle_Vector3();
					this._FMuscle.Initialize(Vector3.zero);
				}

				// Token: 0x0600844A RID: 33866 RVA: 0x002EA380 File Offset: 0x002E8580
				public void PreCalibrate()
				{
					this.bone.localRotation = this.initialLocalRotation;
				}

				// Token: 0x0600844B RID: 33867 RVA: 0x002EA394 File Offset: 0x002E8594
				public void Calibrate()
				{
					this.keyframePosition = this.bone.position;
				}

				// Token: 0x0600844C RID: 33868 RVA: 0x002EA3A8 File Offset: 0x002E85A8
				public Vector3 AnimateTargetDirection(Vector3 toHubNewB)
				{
					if (this.Owner.HubBackBonesElasticity < 0.0001f)
					{
						return toHubNewB;
					}
					if (this.Owner.HubBackBonesElasticity <= 0.1f)
					{
						this._dir = Vector3.SmoothDamp(this._dir, toHubNewB, ref this._sd_dir, 0.001f + this.Owner.HubBackBonesElasticity, 10000000f, this.Owner.DeltaTime);
					}
					else
					{
						this._dir = Vector3.LerpUnclamped(toHubNewB, this._FMuscle.Update(this.Owner.DeltaTime, toHubNewB), this.Owner.HubBackBonesElasticity);
					}
					return this._dir;
				}

				// Token: 0x04007D72 RID: 32114
				public Transform frontBone;

				// Token: 0x04007D74 RID: 32116
				private Vector3 _dir = Vector3.zero;

				// Token: 0x04007D75 RID: 32117
				private Vector3 _sd_dir = Vector3.zero;

				// Token: 0x04007D76 RID: 32118
				private FIMSpace.FTools.FMuscle_Vector3 _FMuscle;
			}
		}

		// Token: 0x020016A4 RID: 5796
		public enum EStabilityMode
		{
			// Token: 0x04007D78 RID: 32120
			Biped_Deprecated,
			// Token: 0x04007D79 RID: 32121
			Universal
		}

		// Token: 0x020016A5 RID: 5797
		[Serializable]
		public class Leg
		{
			// Token: 0x17000BB9 RID: 3001
			// (get) Token: 0x0600844D RID: 33869 RVA: 0x002EA44C File Offset: 0x002E864C
			public bool G_AttachPossible
			{
				get
				{
					return this.RaycastHitted && this.C_Local_MidFootPosVsGroundHit.y < this.BelowFootRange * this.Owner.AllowGlueBelowFoot + this.FloorLevel;
				}
			}

			// Token: 0x17000BBA RID: 3002
			// (get) Token: 0x0600844E RID: 33870 RVA: 0x002EA480 File Offset: 0x002E8680
			// (set) Token: 0x0600844F RID: 33871 RVA: 0x002EA488 File Offset: 0x002E8688
			public bool _Glue_AskingForDetach { get; private set; }

			// Token: 0x06008450 RID: 33872 RVA: 0x002EA494 File Offset: 0x002E8694
			public bool Glue_CheckDetachement()
			{
				bool flag = this.Glue_Conditions_Detach();
				if (!flag)
				{
					flag = this.Glue_Conditions_DetachForced();
				}
				this._Glue_AskingForDetach = flag;
				return flag;
			}

			// Token: 0x06008451 RID: 33873 RVA: 0x002EA4BC File Offset: 0x002E86BC
			public bool Glue_CheckIdleDetachementConfirm()
			{
				if (this.Owner._glueModeExecuted != LegsAnimator.EGlueMode.Idle)
				{
					return true;
				}
				if (this.hasOppositeleg)
				{
					LegsAnimator.Leg oppositeLeg = this.GetOppositeLeg();
					if (this.Glue_CheckOppositeLegMovementRestriction(oppositeLeg))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x17000BBB RID: 3003
			// (get) Token: 0x06008452 RID: 33874 RVA: 0x002EA4F4 File Offset: 0x002E86F4
			public float BelowFootRange
			{
				get
				{
					return this.ScaleRef * this._C_DynamicYScale * 0.2f;
				}
			}

			// Token: 0x06008453 RID: 33875 RVA: 0x002EA50C File Offset: 0x002E870C
			private bool Glue_Conditions_Attach()
			{
				if (!this.Owner.IsGrounded)
				{
					return false;
				}
				if (this._glueTargetBlend < 0.0001f)
				{
					return false;
				}
				if (!this.RaycastHitted)
				{
					return false;
				}
				if (this.G_CustomForceNOTDetach)
				{
					return true;
				}
				if (this._gluingCulldown > 0f)
				{
					return false;
				}
				if (this.G_CustomForceAttach)
				{
					return true;
				}
				if (this.Owner.DontGlueAttachIfTooNearOppositeLeg > 0f && this.hasOppositeleg)
				{
					Vector3 vector = this.ToRootLocalSpace(this._PreviousFinalIKPos);
					LegsAnimator.Leg oppositeLeg = this.GetOppositeLeg();
					Vector3 vector2 = this.ToRootLocalSpace(oppositeLeg._PreviousFinalIKPos);
					float num = this.Owner.DontGlueAttachIfTooNearOppositeLeg * this.Owner.ScaleReference;
					if (Vector2.Distance(new Vector2(vector.x, vector.z), new Vector2(vector2.x, vector2.z)) < num)
					{
						return false;
					}
				}
				if (this.G_HandlerExecutingLegAnimationMode == LegsAnimator.EGlueMode.Moving)
				{
					bool flag = false;
					float y = this.C_Local_MidFootPosVsGroundHit.y;
					if (y > this.FloorLevel)
					{
						if (y < this.BelowFootRange * this.Owner.AllowGlueBelowFoot + this.FloorLevel)
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						return false;
					}
				}
				if (this.G_CustomForceNOTAttach)
				{
					return false;
				}
				if (this.Owner._glueModeExecuted == LegsAnimator.EGlueMode.Moving && this.Owner.SwingHelper > 0f && this.Owner.DesiredMovementDirection != Vector3.zero)
				{
					Vector3 vector3 = this.ToRootLocalSpaceDir(this.Owner.DesiredMovementDirection);
					Vector3 g_RefernceSwing = this._G_RefernceSwing;
					if (Vector3.Dot(vector3.normalized, g_RefernceSwing.normalized) > 1f - this.Owner.SwingHelper)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06008454 RID: 33876 RVA: 0x002EA6B8 File Offset: 0x002E88B8
			private bool Glue_CheckOppositeLegMovementRestriction(LegsAnimator.Leg oppositeLeg)
			{
				return this.RaycastHitted && this.Owner.IsGrounded && this.C_Local_MidFootPosVsGroundHit.y <= this.BelowFootRange && (this.G_CustomForceNOTDetach || (oppositeLeg.RaycastHitted && oppositeLeg.C_Local_MidFootPosVsGroundHit.y <= oppositeLeg.BelowFootRange && oppositeLeg.G_GlueInternalTransition < this.LegAnimatingSettings.AllowDetachBefore));
			}

			// Token: 0x06008455 RID: 33877 RVA: 0x002EA734 File Offset: 0x002E8934
			private LegsAnimator.Leg GetOppositeLeg()
			{
				if (this.OppositeLegIndex < 0)
				{
					return null;
				}
				if (this.OppositeLegIndex >= this.Owner.Legs.Count)
				{
					return null;
				}
				return this.Owner.Legs[this.OppositeLegIndex];
			}

			// Token: 0x06008456 RID: 33878 RVA: 0x002EA774 File Offset: 0x002E8974
			private void Gluing_SetCulldown(float minDuration = 0.01f)
			{
				this._gluingCulldown = Mathf.Max(this._gluingCulldown, minDuration + (0.02f - this.Owner.GlueFadeOutSpeed * 0.03f));
			}

			// Token: 0x06008457 RID: 33879 RVA: 0x002EA7A0 File Offset: 0x002E89A0
			public bool Glue_Conditions_Detach()
			{
				bool flag = false;
				if (this.G_CustomForceNOTDetach)
				{
					return flag;
				}
				if (this.G_AttachementHandler.legMoveAnimation.duringLegAdjustMovement)
				{
					return false;
				}
				if (!this.Glue_Conditions_Attach())
				{
					flag = true;
				}
				if (this.Owner.AnimateFeet && this.lastFootForwardAngleDiffABS > this.Owner.UnglueOn && !this.G_JustLanded)
				{
					if (this.Owner._glueModeExecuted != LegsAnimator.EGlueMode.Idle)
					{
						this.Gluing_SetCulldown(0.01f);
					}
					flag = true;
				}
				if (!flag && !this.G_JustLanded)
				{
					Vector3 b = Vector3.zero;
					if (this.GluePointOffset != Vector2.zero)
					{
						b = -this.GetGluePointOffset();
					}
					if (Vector3.Distance(this.ankleAlignedOnGroundHitRootLocal + b, this._GlueLastAttachPositionRootLocal) > this.G_GlueTesholdRange)
					{
						if (this.Owner._glueModeExecuted != LegsAnimator.EGlueMode.Idle)
						{
							this.Gluing_SetCulldown(0.01f);
						}
						flag = true;
					}
				}
				return flag;
			}

			// Token: 0x06008458 RID: 33880 RVA: 0x002EA884 File Offset: 0x002E8A84
			public Vector3 GetGluePointOffset()
			{
				float num = this.Owner.ScaleReferenceNoScale * this.Owner.GlueRangeThreshold;
				return this.Owner.RootToWorldSpaceVec(new Vector3(this.GluePointOffset.x * num, 0f, this.GluePointOffset.y * num));
			}

			// Token: 0x06008459 RID: 33881 RVA: 0x002EA8D8 File Offset: 0x002E8AD8
			private bool Glue_Conditions_DetachForced()
			{
				if (this.G_CustomForceDetach)
				{
					return true;
				}
				if (this.G_RequestRepose != LegsAnimator.Leg.GlueReposeRequest.None)
				{
					if (this.G_RequestRepose != LegsAnimator.Leg.GlueReposeRequest.ReposeIfFar)
					{
						this.G_RequestRepose = LegsAnimator.Leg.GlueReposeRequest.None;
						return true;
					}
					this.G_RequestRepose = LegsAnimator.Leg.GlueReposeRequest.None;
					if (this.G_Attached && Vector3.Distance(this._GluePosition, this.ankleAlignedOnGroundHitWorldPos) > this.ScaleRef * 0.1f)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600845A RID: 33882 RVA: 0x002EA93C File Offset: 0x002E8B3C
			private void ExtraProcessingApply()
			{
				if (this.G_LegAnimation.LegAdjustementYOffset != 0f)
				{
					this._FinalIKPos += this.RootSpaceToWorldVec(new Vector3(0f, this.G_LegAnimation.LegAdjustementYOffset * this.LegRaiseMultiplier * this._glueTargetBlend, 0f));
				}
				if (this.Owner.AnimateFeet)
				{
					this.PostCalculate_LimitFootYaw();
				}
			}

			// Token: 0x0600845B RID: 33883 RVA: 0x002EA9B0 File Offset: 0x002E8BB0
			private void ExtraIKPostProcessingApply()
			{
				if (this.Owner._stepPointsOverlapRadius > 0f)
				{
					this.PostCalculate_FeetOverlapRadius();
				}
				if (this.Owner.FeetYOffset != 0f)
				{
					this.PostCalculate_FeetYOffset();
				}
			}

			// Token: 0x0600845C RID: 33884 RVA: 0x002EA9E4 File Offset: 0x002E8BE4
			public void PostCalculate_LimitFootYaw()
			{
				Vector3 vector = this.ankleAlignedOnGroundHitRotation * this.AnkleIK.forward;
				vector = this.ToRootLocalSpaceDir(vector);
				vector.y = 0f;
				vector = this.RootSpaceToWorldVec(vector);
				Vector3 worldDir = this._FinalIKRot * this.AnkleIK.forward;
				vector = this.ToRootLocalSpaceDir(vector);
				vector.y = 0f;
				worldDir = this.ToRootLocalSpaceDir(worldDir);
				worldDir.y = 0f;
				float num = Mathf.Abs(Vector3.SignedAngle(vector.normalized, worldDir.normalized, Vector3.up));
				this.lastFootForwardAngleDiffABS = num;
				if (this.Owner.LimitFeetYaw > 0f && this.Owner.LimitFeetYaw < 90f && num > this.Owner.LimitFeetYaw)
				{
					float num2 = num - this.Owner.LimitFeetYaw;
					Quaternion a = this.A_WasAligning ? this.ankleAlignedOnGroundHitRotation : this.AnkleIK.srcRotation;
					this._FinalIKRot = Quaternion.LerpUnclamped(a, this._FinalIKRot, 1f - num2 / (90f - this.Owner.LimitFeetYaw));
				}
			}

			// Token: 0x0600845D RID: 33885 RVA: 0x002EAB14 File Offset: 0x002E8D14
			private void PostCalculate_FeetOverlapRadius()
			{
				float num = this.Owner._stepPointsOverlapRadius * this.GlueThresholdMultiplier;
				Vector3 vector = this.ToRootLocalSpace(this.IKProcessor.IKTargetPosition);
				LegsAnimator.Leg leg = this.Owner.Legs[0];
				while (leg != null)
				{
					if (leg == this)
					{
						leg = leg.NextLeg;
					}
					else
					{
						Vector3 vector2 = this.ToRootLocalSpace(leg.IKProcessor.IKTargetPosition);
						Vector2 a = new Vector2(vector2.x, vector2.z) - new Vector2(vector.x, vector.z);
						float magnitude = a.magnitude;
						if (magnitude < num)
						{
							Vector2 vector3 = -a * (num - magnitude) * 2f;
							this.IKProcessor.IKTargetPosition += this.RootSpaceToWorldVec(new Vector3(vector3.x, 0f, vector3.y));
						}
						leg = leg.NextLeg;
					}
				}
			}

			// Token: 0x0600845E RID: 33886 RVA: 0x002EAC14 File Offset: 0x002E8E14
			private void PostCalculate_FeetYOffset()
			{
				this.IKProcessor.IKTargetPosition += this._FinalIKRot * (this.Owner.FeetYOffset * this.Owner.Scale * this.A_AligningHelperBlend * this.AnkleIK.up);
			}

			// Token: 0x17000BBC RID: 3004
			// (get) Token: 0x0600845F RID: 33887 RVA: 0x002EAC70 File Offset: 0x002E8E70
			private LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation G_LegAnimation
			{
				get
				{
					return this.G_AttachementHandler.legMoveAnimation;
				}
			}

			// Token: 0x17000BBD RID: 3005
			// (get) Token: 0x06008460 RID: 33888 RVA: 0x002EAC80 File Offset: 0x002E8E80
			public Vector3 G_GluePosition
			{
				get
				{
					return this._GluePosition;
				}
			}

			// Token: 0x17000BBE RID: 3006
			// (get) Token: 0x06008461 RID: 33889 RVA: 0x002EAC88 File Offset: 0x002E8E88
			public float G_GlueAnimationBlend
			{
				get
				{
					return this.G_AttachementHandler.glueAnimationBlend;
				}
			}

			// Token: 0x17000BBF RID: 3007
			// (get) Token: 0x06008462 RID: 33890 RVA: 0x002EAC98 File Offset: 0x002E8E98
			public float G_GlueInternalTransition
			{
				get
				{
					return this.G_AttachementHandler.attachTransitionProgress;
				}
			}

			// Token: 0x17000BC0 RID: 3008
			// (get) Token: 0x06008463 RID: 33891 RVA: 0x002EACA8 File Offset: 0x002E8EA8
			public float G_LastAttachCompleteTime
			{
				get
				{
					return this.G_AttachementHandler.legMoveAnimation.lastAttachCompleteTime;
				}
			}

			// Token: 0x17000BC1 RID: 3009
			// (get) Token: 0x06008464 RID: 33892 RVA: 0x002EACBC File Offset: 0x002E8EBC
			public float G_GlueInternalTransitionLastFrame
			{
				get
				{
					return this.G_AttachementHandler.attachTransitionProgressLastFrame;
				}
			}

			// Token: 0x17000BC2 RID: 3010
			// (get) Token: 0x06008465 RID: 33893 RVA: 0x002EACCC File Offset: 0x002E8ECC
			public float G_LastLegMoveDistanceFactor
			{
				get
				{
					return this.G_AttachementHandler.legMoveDistanceFactor;
				}
			}

			// Token: 0x17000BC3 RID: 3011
			// (get) Token: 0x06008466 RID: 33894 RVA: 0x002EACDC File Offset: 0x002E8EDC
			public bool G_DuringLegAdjustMovement
			{
				get
				{
					return this.G_AttachementHandler.legMoveAnimation.duringLegAdjustMovement;
				}
			}

			// Token: 0x17000BC4 RID: 3012
			// (get) Token: 0x06008467 RID: 33895 RVA: 0x002EACF0 File Offset: 0x002E8EF0
			public LegsAnimator.EGlueMode G_HandlerExecutingLegAnimationMode
			{
				get
				{
					return this.G_AttachementHandler.legMoveAnimation.LastAnimationGlueMode;
				}
			}

			// Token: 0x17000BC5 RID: 3013
			// (get) Token: 0x06008468 RID: 33896 RVA: 0x002EAD04 File Offset: 0x002E8F04
			// (set) Token: 0x06008469 RID: 33897 RVA: 0x002EAD0C File Offset: 0x002E8F0C
			public bool A_PreWasAligning { get; private set; }

			// Token: 0x17000BC6 RID: 3014
			// (get) Token: 0x0600846A RID: 33898 RVA: 0x002EAD18 File Offset: 0x002E8F18
			// (set) Token: 0x0600846B RID: 33899 RVA: 0x002EAD20 File Offset: 0x002E8F20
			public bool A_PreWasAligningNearGround { get; private set; }

			// Token: 0x17000BC7 RID: 3015
			// (get) Token: 0x0600846C RID: 33900 RVA: 0x002EAD2C File Offset: 0x002E8F2C
			// (set) Token: 0x0600846D RID: 33901 RVA: 0x002EAD34 File Offset: 0x002E8F34
			public bool A_WasAligning { get; private set; }

			// Token: 0x17000BC8 RID: 3016
			// (get) Token: 0x0600846E RID: 33902 RVA: 0x002EAD40 File Offset: 0x002E8F40
			// (set) Token: 0x0600846F RID: 33903 RVA: 0x002EAD48 File Offset: 0x002E8F48
			public float A_AligningHelperBlend { get; private set; }

			// Token: 0x17000BC9 RID: 3017
			// (get) Token: 0x06008470 RID: 33904 RVA: 0x002EAD54 File Offset: 0x002E8F54
			// (set) Token: 0x06008471 RID: 33905 RVA: 0x002EAD5C File Offset: 0x002E8F5C
			public float A_LastAlignHeightDiff { get; private set; }

			// Token: 0x17000BCA RID: 3018
			// (get) Token: 0x06008472 RID: 33906 RVA: 0x002EAD68 File Offset: 0x002E8F68
			// (set) Token: 0x06008473 RID: 33907 RVA: 0x002EAD70 File Offset: 0x002E8F70
			public float A_LastAlignHeightCompareValue { get; private set; }

			// Token: 0x06008474 RID: 33908 RVA: 0x002EAD7C File Offset: 0x002E8F7C
			private void AlignStep_Init()
			{
				this.A_PreWasAligning = false;
				this.A_PreWasAligningNearGround = false;
				this.A_WasAligning = false;
				this.A_AligningHelperBlend = 0f;
				this.A_LastTargetAlignRot = this.BoneEnd.rotation;
				this.A_LastApppliedAlignRot = this.BoneEnd.rotation;
				this.A_PreIKPosForGluing = this._FinalIKPos;
			}

			// Token: 0x06008475 RID: 33909 RVA: 0x002EADD8 File Offset: 0x002E8FD8
			private void AlignStep_CheckAlignStatePre()
			{
				this.A_PreIKPosForGluing = this._FinalIKPos;
				if (this._noRaycast_skipFeetCalcs)
				{
					return;
				}
				bool flag = false;
				this.A_PreWasAligningNearGround = false;
				if (this.RaycastHitted)
				{
					float num = this.ParentHub._Hips_StepHeightAdjustOffset;
					if (num < 0f)
					{
						num *= -0.03f;
					}
					else
					{
						num = 0f;
					}
					this.A_LastAlignHeightDiff = this.C_Local_MidFootPosVsGroundHit.y;
					this.A_LastAlignHeightCompareValue = this.ScaleRef * (0.002f + this.Owner.AnimationFloorLevel) + num;
					if (this.Owner.FootAlignRapidity > 0.9999f)
					{
						if (this.A_LastAlignHeightDiff <= this.A_LastAlignHeightCompareValue)
						{
							flag = true;
							this.A_PreWasAligningNearGround = true;
						}
					}
					else if (this.A_LastAlignHeightDiff <= this.A_LastAlignHeightCompareValue + this.ScaleRef * (0.04f + (1f - this.Owner.FootAlignRapidity) * 0.04f))
					{
						this.A_PreWasAligningNearGround = true;
						if (this.A_LastAlignHeightDiff <= this.A_LastAlignHeightCompareValue)
						{
							flag = true;
						}
					}
				}
				else
				{
					this.A_LastAlignHeightDiff = 100f;
				}
				this.A_PreWasAligning = flag;
				if (flag)
				{
					Vector3 ankleAlignedOnGroundHitWorldPos = this.ankleAlignedOnGroundHitWorldPos;
					if (this.A_AligningHelperBlend > 0.99f)
					{
						this._FinalIKPos = ankleAlignedOnGroundHitWorldPos;
					}
					else
					{
						this._FinalIKPos = Vector3.Lerp(this._FinalIKPos, ankleAlignedOnGroundHitWorldPos, this.A_AligningHelperBlend * 8f);
					}
					this.A_PreIKPosForGluing = ankleAlignedOnGroundHitWorldPos;
					return;
				}
				if (this.A_AligningHelperBlend > 0.01f)
				{
					this._FinalIKPos = Vector3.Lerp(this._FinalIKPos, this.RootSpaceToWorld(this.A_LastApppliedAlignPosLocal), this.A_AligningHelperBlend);
				}
			}

			// Token: 0x06008476 RID: 33910 RVA: 0x002EAF64 File Offset: 0x002E9164
			private void AlignStep_ValidateFootRotation()
			{
				if (!this.Owner.AnimateFeet)
				{
					return;
				}
				if (this._noRaycast_skipFeetCalcs)
				{
					return;
				}
				if (this.A_PreWasAligningNearGround)
				{
					float num = this.Owner.FootRotationBlend * this.A_AligningHelperBlend;
					if (this.A_LastElevateH < 0.02f)
					{
						if (num >= 1f)
						{
							this.A_LastTargetAlignRot = this.ankleAlignedOnGroundHitRotation;
						}
						else
						{
							this.A_LastTargetAlignRot = Quaternion.LerpUnclamped(this._FinalIKRot, this.ankleAlignedOnGroundHitRotation, num);
						}
					}
					else
					{
						float num2 = this.A_LastElevateH / (this.ScaleRef * 0.15f);
						if (this.A_LastElevateH > 1f)
						{
							this.A_LastElevateH = 1f;
						}
						this.A_LastTargetAlignRot = Quaternion.LerpUnclamped(this.ankleAlignedOnGroundHitRotation, this._FinalIKRot, num2 * num);
					}
				}
				else if (this.A_AligningHelperBlend < 0.001f)
				{
					this.A_LastTargetAlignRot = this._FinalIKRot;
				}
				else
				{
					this.A_LastTargetAlignRot = Quaternion.Lerp(this._FinalIKRot, this.A_LastTargetAlignRot, this.A_AligningHelperBlend);
				}
				if (this.Owner.FootAlignRapidity >= 1f)
				{
					this.A_LastApppliedAlignRot = this.A_LastTargetAlignRot;
				}
				else
				{
					this.A_LastApppliedAlignRot = Quaternion.Lerp(this.A_LastApppliedAlignRot, this.A_LastTargetAlignRot, this.DeltaTime * (8f + this.Owner.FootAlignRapidity * 26f));
				}
				this._FinalIKRot = this.A_LastApppliedAlignRot;
			}

			// Token: 0x06008477 RID: 33911 RVA: 0x002EB0CC File Offset: 0x002E92CC
			private void AlignStep_OnGroundAlign()
			{
				if (this._noRaycast_skipFeetCalcs)
				{
					this.A_WasAligning = this.A_PreWasAligning;
					if (this.A_PreWasAligning)
					{
						if (this.A_AligningHelperBlend < 0.05f)
						{
							this.A_AligningHelperBlend = 0.05f;
						}
						this.A_AligningHelperBlend = Mathf.MoveTowards(this.A_AligningHelperBlend, 1f, this.Owner.DeltaTime * 8f);
						if (!this.A_WasFullAlign && this.A_AligningHelperBlend >= 1f - this.Owner.EventExecuteSooner)
						{
							this.A_WasFullAlign = true;
							if (!this.Owner.UseGluing)
							{
								this.SendStepEvent(1f, LegsAnimator.EStepType.IdleGluing);
							}
						}
					}
					else
					{
						if (this.A_AligningHelperBlend > 0.5f)
						{
							this.A_AligningHelperBlend = 0.5f;
						}
						this.A_AligningHelperBlend = Mathf.MoveTowards(this.A_AligningHelperBlend, 0f, this.Owner.DeltaTime * 14f);
					}
					if (this.A_AligningHelperBlend < 0.65f)
					{
						this.A_WasFullAlign = false;
					}
					return;
				}
				this.A_aligningBlendByGluing = 1f;
				if (this.Owner.UseGluing)
				{
					this.A_aligningBlendByGluing = 1f - this._glueTargetBlend * this.G_GlueAnimationBlend;
				}
				if (this.A_PreWasAligning)
				{
					if (this.A_WasAligning)
					{
						this.A_PreviousRelevantAnklePos = this.previousAnkleAlignedOnGroundHitWorldPos;
					}
					float num = this.A_aligningBlendByGluing * this.A_AligningHelperBlend;
					if (num >= 1f)
					{
						this._FinalIKPos = this.ankleAlignedOnGroundHitWorldPos;
					}
					else
					{
						this._FinalIKPos = Vector3.LerpUnclamped(this._FinalIKPos, this.ankleAlignedOnGroundHitWorldPos, num);
					}
					if (this.A_AligningHelperBlend < 0.05f)
					{
						this.A_AligningHelperBlend = 0.05f;
					}
					this.A_AligningHelperBlend = Mathf.MoveTowards(this.A_AligningHelperBlend, 1f, this.Owner.DeltaTime * 8f);
					if (!this.A_WasFullAlign && this.A_AligningHelperBlend >= 1f - this.Owner.EventExecuteSooner)
					{
						this.A_WasFullAlign = true;
						if (!this.Owner.UseGluing)
						{
							this.SendStepEvent(1f, LegsAnimator.EStepType.IdleGluing);
						}
					}
					this.A_LastApppliedAlignPosLocal = this.ToRootLocalSpace(this._FinalIKPos);
				}
				else
				{
					this.A_PreviousRelevantAnklePos = this._SourceIKPosUnchangedY;
					if (this.A_AligningHelperBlend > 0.75f)
					{
						this.A_AligningHelperBlend = 0.75f;
					}
					this.A_AligningHelperBlend = Mathf.MoveTowards(this.A_AligningHelperBlend, 0f, this.Owner.DeltaTime * 18f);
				}
				if (this.A_AligningHelperBlend < 0.6f)
				{
					this.A_WasFullAlign = false;
				}
				this.A_LastApppliedAlignPos = this._FinalIKPos;
				this.A_WasAligning = this.A_PreWasAligning;
			}

			// Token: 0x06008478 RID: 33912 RVA: 0x002EB368 File Offset: 0x002E9568
			private void AlignStep_LegElevation()
			{
				if (this.Owner.LegElevateBlend < 0.001f)
				{
					return;
				}
				if (this._noRaycast_skipFeetCalcs)
				{
					this.A_LastElevation = Vector3.zero;
					return;
				}
				float scaleRef = this.ScaleRef;
				float num = this.groundHitRootSpacePos.y - this.A_LastSuddenSmoothYOffset - this.ParentHub._Hips_StepHeightAdjustOffset;
				float num2 = this.Owner.AnimationFloorLevel * scaleRef;
				float num3 = this.C_Local_FootElevateInAnimation;
				if (num3 > num2 && num > 0.001f * scaleRef + num2 + 0.1f)
				{
					num3 -= num2;
					float num4 = num3;
					float num5 = num3 - num;
					float num6 = scaleRef * 0.015f;
					float num7 = scaleRef * 0.35f;
					float num8 = num5 / num7;
					num8 = Mathf.Clamp01(num8);
					if (num5 > num6)
					{
						num4 *= 1f - num8;
						if (this.A_AligningFor < 0f)
						{
							this.A_AligningFor = this.DeltaTime;
						}
						if (this.A_AligningFor < 0.3f)
						{
							this.A_AligningFor += this.DeltaTime;
						}
						else
						{
							this.A_AligningFor = 0.3f;
						}
					}
					else if (this.A_AligningFor > 0f)
					{
						this.A_AligningFor -= this.DeltaTime;
					}
					else
					{
						this.A_AligningFor = 0f;
					}
					float num9 = num4;
					float num10 = scaleRef * Mathf.LerpUnclamped(0.1f, 0.9f, this.Owner.LegElevateHeightLimit);
					if (num9 > num10)
					{
						num9 = num10;
					}
					if (this.groundHitRootSpacePos.y > 0f)
					{
						float num11 = this.ScaleRef * 0.2f;
						if (num11 > 0f)
						{
							float num12 = this.groundHitRootSpacePos.y / num11;
							if (num12 > 0.8f)
							{
								num9 = Mathf.LerpUnclamped(num9, 0f, Mathf.InverseLerp(0.8f, 1.1f, num12));
							}
						}
					}
					if (Mathf.Abs(num9 - this.A_LastElevateH) > scaleRef * this.Adj_A_ElevateSpeedupMargin)
					{
						this.A_LastElevateH = Mathf.Lerp(this.A_LastElevateH, num9, this.DeltaTime * this.Adj_A_ElevateLerpSpeedAfter);
					}
					else
					{
						this.A_LastElevateH = Mathf.Lerp(this.A_LastElevateH, num9, this.DeltaTime * this.Adj_A_ElevateLerpSpeedStart);
					}
					if (this.A_LastElevateH < 0f)
					{
						this.A_LastElevateH = 0f;
					}
				}
				else
				{
					this.A_LastElevateH = Mathf.SmoothDamp(this.A_LastElevateH, 0f, ref this._sd_A_Elev, 0.02f, 100000f, this.DeltaTime);
				}
				this.A_LastElevation = this.RootSpaceToWorldVec(new Vector3(0f, this.A_LastElevateH * this.Owner.LegElevateBlend * this.A_aligningBlendByGluing, 0f));
				this._FinalIKPos += this.A_LastElevation;
			}

			// Token: 0x06008479 RID: 33913 RVA: 0x002EB61C File Offset: 0x002E981C
			private void AlignStep_SmoothSuddenSteps()
			{
				if (this.Owner.SmoothSuddenSteps < 0.0001f)
				{
					return;
				}
				if (this._noRaycast_skipFeetCalcs || this.G_Attached)
				{
					this.A_WasAligningFrameBack = this.A_WasAligning;
					this.A_WasSmoothing = false;
					return;
				}
				float scaleRef = this.ScaleRef;
				if (this.A_WasAligning || this.A_WasAligningFrameBack)
				{
					if (!this.A_WasAligning)
					{
						this.A_PreviousRelevantAnklePos = this.previousAnkleAlignedOnGroundHitWorldPos;
					}
					Vector3 vector = this.ToRootLocalSpace(this.ankleAlignedOnGroundHitWorldPos);
					Vector3 vector2;
					if (this.A_WasSmoothing)
					{
						vector2 = this.ToRootLocalSpace(this.previousAnkleAlignedOnGroundHitWorldPos);
					}
					else
					{
						vector2 = this.ToRootLocalSpace(this.A_PreviousRelevantAnklePos);
					}
					float num = vector2.y - vector.y;
					num = Mathf.Abs(num);
					float num2 = scaleRef * 0.006f;
					if ((this.raycastSlopeAngle < 17f || this.raycastSlopeAngle > 80f || this.Owner.RaycastShape == LegsAnimator.ERaycastMode.Spherecast) && num > num2)
					{
						float num3 = num / (scaleRef * 0.275f);
						if (num3 > 1f)
						{
							num3 = 1f;
						}
						if (num3 > Mathf.LerpUnclamped(0.25f, 0.1f, this.Owner.SmoothSuddenSteps))
						{
							float num4 = Mathf.LerpUnclamped(0.3f, 0.1f, this.Owner.SmoothSuddenSteps);
							if (this.A_lastSuddenSmoothingDiff == 0f || this.A_SuddenSmoothing < num3)
							{
								this.A_lastSuddenSmoothingDiff = num;
								this.A_LastAlignRootSpacePos = this.ToRootLocalSpace(this.previousAnkleAlignedOnGroundHitWorldPos);
								num4 *= 0.7f;
							}
							else if (this.Owner.SmoothSuddenSteps < 0.5f)
							{
								float t = Mathf.LerpUnclamped(0.5f, 0f, this.Owner.SmoothSuddenSteps);
								this.A_lastSuddenSmoothingDiff = Mathf.LerpUnclamped(this.A_lastSuddenSmoothingDiff, num, t);
							}
							this.A_SuddenSmoothing += Mathf.Clamp01(this.A_lastSuddenSmoothingDiff / (scaleRef * num4));
							float num5 = 0.85f + this.Owner.SmoothSuddenSteps * 0.165f;
							if (this.A_SuddenSmoothing > num5)
							{
								this.A_SuddenSmoothing = num5;
							}
						}
					}
				}
				if (this.A_SuddenSmoothing > 0f)
				{
					Vector3 vector3 = this.ToRootLocalSpace(this._FinalIKPos);
					this.A_LastSuddenSmoothYOffset = vector3.y;
					this.A_SuddenSmoothing -= this.Owner.DeltaTime * Mathf.LerpUnclamped(60f, 7.5f, this.Owner.SmoothSuddenSteps);
					vector3.y = Mathf.Lerp(vector3.y, this.A_LastAlignRootSpacePos.y, this.A_SuddenSmoothing);
					this.A_LastSuddenSmoothYOffset = vector3.y - this.A_LastSuddenSmoothYOffset;
					this.A_LastSmoothTargetedPosLocal = vector3;
					this.A_SmoothedIKPos = this.RootSpaceToWorld(vector3);
					this._FinalIKPos = this.A_SmoothedIKPos;
					if (this.A_SuddenSmoothing < 0f)
					{
						this.A_SuddenSmoothing = 0f;
					}
					this.A_WasSmoothing = true;
					return;
				}
				this.A_LastSuddenSmoothYOffset = 0f;
				this.A_WasSmoothing = false;
			}

			// Token: 0x0600847A RID: 33914 RVA: 0x002EB918 File Offset: 0x002E9B18
			private void AlignStep_Complete()
			{
				this.A_WasAligningFrameBack = this.A_WasAligning;
			}

			// Token: 0x17000BCB RID: 3019
			// (get) Token: 0x0600847B RID: 33915 RVA: 0x002EB928 File Offset: 0x002E9B28
			// (set) Token: 0x0600847C RID: 33916 RVA: 0x002EB930 File Offset: 0x002E9B30
			public bool G_Attached { get; private set; }

			// Token: 0x17000BCC RID: 3020
			// (get) Token: 0x0600847D RID: 33917 RVA: 0x002EB93C File Offset: 0x002E9B3C
			public bool G_DuringAttaching
			{
				get
				{
					return this.G_LegAnimation.duringLegAdjustMovement;
				}
			}

			// Token: 0x17000BCD RID: 3021
			// (get) Token: 0x0600847E RID: 33918 RVA: 0x002EB94C File Offset: 0x002E9B4C
			public bool G_FadingIn
			{
				get
				{
					return this.G_LegAnimation.duringLegAdjustMovement;
				}
			}

			// Token: 0x17000BCE RID: 3022
			// (get) Token: 0x0600847F RID: 33919 RVA: 0x002EB95C File Offset: 0x002E9B5C
			// (set) Token: 0x06008480 RID: 33920 RVA: 0x002EB964 File Offset: 0x002E9B64
			public Vector3 _G_RefernceSwing { get; private set; }

			// Token: 0x17000BCF RID: 3023
			// (get) Token: 0x06008481 RID: 33921 RVA: 0x002EB970 File Offset: 0x002E9B70
			private float G_GlueTesholdRange
			{
				get
				{
					return this.Owner.ScaleReferenceNoScale * this.GlueThresholdMultiplier * this.Owner.GlueRangeThreshold * 0.5f;
				}
			}

			// Token: 0x06008482 RID: 33922 RVA: 0x002EB998 File Offset: 0x002E9B98
			private void Gluing_Init()
			{
				this.G_AttachementHandler = new LegsAnimator.Leg.GlueAttachementHandler(this);
				this.Glue_Reset(true);
			}

			// Token: 0x06008483 RID: 33923 RVA: 0x002EB9B0 File Offset: 0x002E9BB0
			public void Glue_Reset(bool initializing)
			{
				this.G_Attached = false;
				if (initializing)
				{
					this._GlueLastAttachPosition = this.BoneEnd.position;
					this._GlueLastAttachRotation = this.BoneEnd.rotation;
					this._GluePosition = this.BoneEnd.position;
					this._GlueLastAttachPositionRootLocal = this.ToRootLocalSpace(this.BoneEnd.position);
					this._G_LastPreGlueSourceLocalIKPos = this._GlueLastAttachPosition;
					this._G_PreGlueSourceLocalIKPos = this._SourceIKPos;
					this.A_PreIKPosForGluing = this.BoneEnd.position;
					this._G_LasGroundedPosLocal = this._GlueLastAttachPositionRootLocal;
				}
				this.G_Attachement = new LegsAnimator.Leg.GlueAttachement
				{
					PosInAttachementLocal = this._FinalIKPos,
					RotInAttachementLocal = this._FinalIKRot
				};
				this._G_RefernceSwing = Vector3.zero;
				this._G_WasDisabled = true;
				this.G_AttachementHandler.Reset(initializing);
			}

			// Token: 0x06008484 RID: 33924 RVA: 0x002EBA90 File Offset: 0x002E9C90
			private void Gluing_Update()
			{
				this._glueTargetBlend = this.Owner.GlueBlend * this.ExtraGluingBlend * this.Owner.RagdolledDisablerBlend * this.Owner.NotSlidingBlend;
				if (this.Owner.GlueOnlyOnIdle)
				{
					this._glueTargetBlend *= 1f - this.Owner.IsMovingBlend;
				}
				if (this.Owner.IsGrounded)
				{
					if (this.Owner.GroundedTime < 0.25f)
					{
						this.G_JustLanded = true;
						this._glueTargetBlend *= 0.1f + Mathf.InverseLerp(0f, 0.25f, this.Owner.GroundedTime) * 0.9f;
					}
					else
					{
						this.G_JustLanded = false;
					}
				}
				else
				{
					this.G_JustLanded = false;
					this._glueTargetBlend *= this.Owner.IsGroundedBlend;
				}
				if (this._glueTargetBlend < 0.0001f)
				{
					this._glueTargetBlend = 0f;
					this._G_WasDisabled = true;
					return;
				}
				if (this._G_WasDisabled)
				{
					this.Glue_Reset(false);
					this._G_WasDisabled = false;
				}
				if (this._gluingCulldown > 0f)
				{
					this._gluingCulldown -= this.Owner.DeltaTime;
				}
				if (!this.Owner.IsGrounded)
				{
					if (this._G_WasGrounded)
					{
						this._G_WasGrounded = false;
						this._G_LasGroundedPosLocal = this.ToRootLocalSpace(this._GluePosition);
						this._G_LasGroundedRotLocal = this._GlueRotation;
						this.G_AttachementHandler.legMoveAnimation.Reset();
					}
					this._GluePosition = this.RootSpaceToWorld(this._G_LasGroundedPosLocal);
					this._GlueRotation = this._G_LasGroundedRotLocal;
					return;
				}
				this._G_WasGrounded = true;
				if (this.Owner._glueModeExecuted == LegsAnimator.EGlueMode.Moving && this.Owner.SwingHelper > 0f)
				{
					Vector3 a = this.AnkleH.LastKeyframeRootPos - this._G_LastPreGlueSourceLocalIKPos;
					if (a.magnitude > this.Owner.ScaleReferenceNoScale * 0.001f)
					{
						this._G_LastPreGlueSourceLocalIKPos = this._G_PreGlueSourceLocalIKPos;
					}
					this._G_PreGlueSourceLocalIKPos = this.AnkleH.LastKeyframeRootPos;
					this._G_RefernceSwing = Vector3.SmoothDamp(this._G_RefernceSwing, a * 2f, ref this._G_sd_RefSwing, 0.04f, 100000f, this.Owner.DeltaTime);
				}
				else
				{
					this._G_RefernceSwing = Vector3.zero;
					this._G_sd_RefSwing = Vector3.zero;
				}
				this._Glue_AskingForDetach = false;
				if (this.G_Attached)
				{
					bool flag = !this.Glue_CheckDetachement();
					if (!flag)
					{
						flag = !this.Glue_CheckIdleDetachementConfirm();
					}
					if (!flag)
					{
						this.G_Attached = flag;
						this.G_AttachementHandler.OnLegRequireRepose();
						flag = this.Glue_Conditions_Attach();
					}
					else if (!this.Glue_Conditions_Attach())
					{
						flag = false;
					}
					if (flag)
					{
						this.G_AttachementHandler.TransitionToGlueAnimation();
					}
					else
					{
						this.G_AttachementHandler.TransitionToDisableGlueAnimation();
					}
				}
				else if (this.Glue_Conditions_Attach())
				{
					this.G_AttachementHandler.TransitionToGlueAnimation();
				}
				else
				{
					this.G_AttachementHandler.TransitionToDisableGlueAnimation();
				}
				if (this.G_InstantReglue)
				{
					this.G_AttachementHandler.SheduleInstantTransition();
					this.G_InstantReglue = false;
				}
				this.G_AttachementHandler.UpdateTransitioning(this.G_DuringAttaching);
				this.Gluing_UpdateAttachement();
			}

			// Token: 0x06008485 RID: 33925 RVA: 0x002EBDC8 File Offset: 0x002E9FC8
			private bool Glue_TriggerFinalAttach()
			{
				if (this.legGroundHit.transform || this._UsingEmptyRaycast)
				{
					this.G_Attached = true;
					this.G_Attachement = new LegsAnimator.Leg.GlueAttachement(this, this.legGroundHit);
					return true;
				}
				return false;
			}

			// Token: 0x06008486 RID: 33926 RVA: 0x002EBE00 File Offset: 0x002EA000
			private void Gluing_UpdateAttachement()
			{
				if (!this.G_Attachement.NoTransform && this.G_Attachement.AttachedTo == null)
				{
					this.G_Attachement = default(LegsAnimator.Leg.GlueAttachement);
					this.G_AttachementHandler.OnLegRequireRepose();
					this.G_Attached = false;
				}
				if (!this.G_Attached)
				{
					this._GluePosition = this.G_AttachementHandler.GetGluePosition();
					this.Gluing_DragStretchApply();
					if (this.Owner.AnimateFeet)
					{
						if (this.Owner.LimitFeetYaw > 0f)
						{
							this._GlueRotation = this.G_AttachementHandler.GetGlueRotation();
						}
						else
						{
							this._GlueRotation = this.A_LastApppliedAlignRot;
						}
					}
				}
				else
				{
					this._GlueLastAttachPosition = this.G_Attachement.GetRelevantAlignedHitPoint(this);
					this._GlueLastAttachPositionRootLocal = this.ToRootLocalSpace(this._GlueLastAttachPosition);
					Quaternion relevantAttachementRotation = this.G_Attachement.GetRelevantAttachementRotation();
					this._GlueLastAttachRotation = relevantAttachementRotation;
					this._GluePosition = this.G_AttachementHandler.GetGluePosition();
					this.Gluing_DragStretchApply();
					if (this.Owner.AnimateFeet)
					{
						if (this.Owner.LimitFeetYaw > 0f)
						{
							this._GlueRotation = this.G_AttachementHandler.GetGlueRotation();
						}
						else
						{
							this._GlueRotation = this.A_LastApppliedAlignRot;
						}
					}
				}
				this.G_AttachementHandler.PostUpdate();
			}

			// Token: 0x06008487 RID: 33927 RVA: 0x002EBF4C File Offset: 0x002EA14C
			private void Gluing_DragStretchApply()
			{
				if (this.Owner.AllowGlueDrag > 0f)
				{
					float stretchValue = this.IKProcessor.GetStretchValue(this._GluePosition - this.Owner._LastAppliedHipsStabilityOffset);
					float num = Mathf.LerpUnclamped(1f, 0.825f, this.Owner.AllowGlueDrag);
					float num2 = num * Mathf.LerpUnclamped(1f, this.LegStretchLimit, this.Owner.AllowGlueDrag);
					if (num2 > num)
					{
						num2 = num;
					}
					Vector3 a = this._GluePosition;
					if (stretchValue > num2 * 1.1f)
					{
						float t = (stretchValue - num2 * 1.1f) * 2f * Mathf.Min(1f, this.Owner.AllowGlueDrag);
						if (this.A_PreWasAligning)
						{
							a = Vector3.Lerp(this._GluePosition, this.ankleAlignedOnGroundHitWorldPos, t);
						}
						else
						{
							a = Vector3.Lerp(this._GluePosition, this.A_PreIKPosForGluing, t);
						}
					}
					Vector3 b = a - this._GluePosition;
					this.G_GlueDragOffset = Vector3.Lerp(this.G_GlueDragOffset, b, this.Owner.DeltaTime * 14f);
					if (float.IsNaN(this.G_GlueDragOffset.x) || float.IsNaN(this.G_GlueDragOffset.z))
					{
						this.G_GlueDragOffset = Vector3.zero;
					}
				}
			}

			// Token: 0x06008488 RID: 33928 RVA: 0x002EC09C File Offset: 0x002EA29C
			private void Gluing_ApplyCoords()
			{
				if (this._glueTargetBlend < 0.0001f)
				{
					return;
				}
				float num = this._glueTargetBlend * this.G_AttachementHandler.glueAnimationBlend;
				if (num >= 1f)
				{
					this._FinalIKPos = this._GluePosition + this.G_GlueDragOffset;
					if (this.Owner.AnimateFeet)
					{
						this._FinalIKRot = this._GlueRotation;
						return;
					}
				}
				else
				{
					this._FinalIKPos = Vector3.LerpUnclamped(this.A_PreIKPosForGluing, this._GluePosition + this.G_GlueDragOffset, num);
					if (this.Owner.AnimateFeet)
					{
						this._FinalIKRot = Quaternion.LerpUnclamped(this._FinalIKRot, this._GlueRotation, num);
					}
				}
			}

			// Token: 0x17000BD0 RID: 3024
			// (get) Token: 0x06008489 RID: 33929 RVA: 0x002EC14C File Offset: 0x002EA34C
			private Transform Root
			{
				get
				{
					return this.Owner.BaseTransform;
				}
			}

			// Token: 0x17000BD1 RID: 3025
			// (get) Token: 0x0600848A RID: 33930 RVA: 0x002EC15C File Offset: 0x002EA35C
			private float ScaleRef
			{
				get
				{
					return this.Owner.ScaleReference;
				}
			}

			// Token: 0x17000BD2 RID: 3026
			// (get) Token: 0x0600848B RID: 33931 RVA: 0x002EC16C File Offset: 0x002EA36C
			private float FloorLevel
			{
				get
				{
					return this.Owner._glueingFloorLevel;
				}
			}

			// Token: 0x17000BD3 RID: 3027
			// (get) Token: 0x0600848C RID: 33932 RVA: 0x002EC17C File Offset: 0x002EA37C
			private float DeltaTime
			{
				get
				{
					return this.Owner.DeltaTime;
				}
			}

			// Token: 0x17000BD4 RID: 3028
			// (get) Token: 0x0600848D RID: 33933 RVA: 0x002EC18C File Offset: 0x002EA38C
			public LegsAnimator.Leg.LegHelper ThighH
			{
				get
				{
					return this._h_boneStart;
				}
			}

			// Token: 0x17000BD5 RID: 3029
			// (get) Token: 0x0600848E RID: 33934 RVA: 0x002EC194 File Offset: 0x002EA394
			private FIMSpace.FTools.FimpIK_Limb.IKBone ThighIK
			{
				get
				{
					return this.IKProcessor.StartIKBone;
				}
			}

			// Token: 0x17000BD6 RID: 3030
			// (get) Token: 0x0600848F RID: 33935 RVA: 0x002EC1A4 File Offset: 0x002EA3A4
			public LegsAnimator.Leg.LegHelper LowerLegH
			{
				get
				{
					return this._h_boneMid;
				}
			}

			// Token: 0x17000BD7 RID: 3031
			// (get) Token: 0x06008490 RID: 33936 RVA: 0x002EC1AC File Offset: 0x002EA3AC
			private FIMSpace.FTools.FimpIK_Limb.IKBone LowerLegIK
			{
				get
				{
					return this.IKProcessor.MiddleIKBone;
				}
			}

			// Token: 0x17000BD8 RID: 3032
			// (get) Token: 0x06008491 RID: 33937 RVA: 0x002EC1BC File Offset: 0x002EA3BC
			public LegsAnimator.Leg.LegHelper AnkleH
			{
				get
				{
					return this._h_boneEnd;
				}
			}

			// Token: 0x17000BD9 RID: 3033
			// (get) Token: 0x06008492 RID: 33938 RVA: 0x002EC1C4 File Offset: 0x002EA3C4
			public FIMSpace.FTools.FimpIK_Limb.IKBone AnkleIK
			{
				get
				{
					return this.IKProcessor.EndIKBone;
				}
			}

			// Token: 0x17000BDA RID: 3034
			// (get) Token: 0x06008493 RID: 33939 RVA: 0x002EC1D4 File Offset: 0x002EA3D4
			// (set) Token: 0x06008494 RID: 33940 RVA: 0x002EC1DC File Offset: 0x002EA3DC
			public Vector3 C_LastMidRefFootWorldPos { get; private set; }

			// Token: 0x17000BDB RID: 3035
			// (get) Token: 0x06008495 RID: 33941 RVA: 0x002EC1E8 File Offset: 0x002EA3E8
			// (set) Token: 0x06008496 RID: 33942 RVA: 0x002EC1F0 File Offset: 0x002EA3F0
			public Vector3 C_LastMidRefFootRootSpacePos { get; private set; }

			// Token: 0x17000BDC RID: 3036
			// (get) Token: 0x06008497 RID: 33943 RVA: 0x002EC1FC File Offset: 0x002EA3FC
			// (set) Token: 0x06008498 RID: 33944 RVA: 0x002EC204 File Offset: 0x002EA404
			public Vector3 C_Local_MidFootPosVsGroundHit { get; private set; }

			// Token: 0x17000BDD RID: 3037
			// (get) Token: 0x06008499 RID: 33945 RVA: 0x002EC210 File Offset: 0x002EA410
			// (set) Token: 0x0600849A RID: 33946 RVA: 0x002EC218 File Offset: 0x002EA418
			public float C_Local_FootElevateInAnimation { get; private set; }

			// Token: 0x17000BDE RID: 3038
			// (get) Token: 0x0600849B RID: 33947 RVA: 0x002EC224 File Offset: 0x002EA424
			// (set) Token: 0x0600849C RID: 33948 RVA: 0x002EC22C File Offset: 0x002EA42C
			public float C_AnkleToHeelWorldHeight { get; private set; }

			// Token: 0x17000BDF RID: 3039
			// (get) Token: 0x0600849D RID: 33949 RVA: 0x002EC238 File Offset: 0x002EA438
			// (set) Token: 0x0600849E RID: 33950 RVA: 0x002EC240 File Offset: 0x002EA440
			public float C_AnimatedAnkleFlatHeight { get; private set; }

			// Token: 0x0600849F RID: 33951 RVA: 0x002EC24C File Offset: 0x002EA44C
			private void Controll_Init()
			{
				this.C_AnkleToHeelRootSpace = this.ToRootLocalSpace(this.Root.position + this.BoneEnd.TransformVector(this.AnkleToHeel));
				this.ThighH.Calibrate(this, this.ThighH.Bone.position);
				this.AnkleH.Calibrate(this, this.AnkleH.Bone.position);
			}

			// Token: 0x060084A0 RID: 33952 RVA: 0x002EC2C0 File Offset: 0x002EA4C0
			private Vector3 TransformVectorAnkleWithAlignedRotation(Vector3 offset)
			{
				return this.ankleAlignedOnGroundHitRotation * Vector3.Scale(offset, this.BoneEnd.lossyScale);
			}

			// Token: 0x060084A1 RID: 33953 RVA: 0x002EC2E0 File Offset: 0x002EA4E0
			private void Controll_Calibrate()
			{
				this._C_DynamicYScale = this.Owner.DynamicYScale;
				this.ThighH.Calibrate(this, this.ThighH.Bone.position);
				this.AnkleH.Calibrate(this, this._SourceIKPosUnchangedY);
				Vector3 ankleToHeel = this.AnkleToHeel;
				Vector3 vector = this.TransformVectorAnkleWithAlignedRotation(this.AnkleToHeel);
				this.C_LastFootEndWorldPos = this._SourceIKPosUnchangedY + this.TransformVectorAnkleWithAlignedRotation(ankleToHeel);
				this.C_LastFootEndRootSpacePos = this.ToRootLocalSpace(this.C_LastFootEndWorldPos);
				this.C_AnimatedAnkleFlatHeight = this.ToRootLocalSpaceDir(vector).y;
				this.C_LastHeelWorldPos = this._SourceIKPosUnchangedY + vector;
				this.C_LastHeelRootSpacePos = this.ToRootLocalSpace(this.C_LastHeelWorldPos);
				if (this.Owner.AnimateFeet)
				{
					this.C_LastMidRefFootWorldPos = Vector3.LerpUnclamped(this.C_LastFootEndWorldPos, this.C_LastHeelWorldPos, this.FootMiddlePosition);
					this.C_LastMidRefFootRootSpacePos = Vector3.LerpUnclamped(this.C_LastFootEndRootSpacePos, this.C_LastHeelRootSpacePos, this.FootMiddlePosition);
				}
				else
				{
					this.C_LastMidRefFootRootSpacePos = this.C_LastHeelRootSpacePos;
					this.C_LastMidRefFootWorldPos = this.C_LastHeelWorldPos;
				}
				this.C_Local_MidFootPosVsGroundHit = this.C_LastMidRefFootRootSpacePos - this.groundHitRootSpacePos;
				this.C_Local_FootElevateInAnimation = this.C_LastMidRefFootRootSpacePos.y - this.ParentHub._Hips_LastHipsOffset;
				this.C_Local_AnkleToHeelRotated = this.ToRootLocalSpace(this.Root.position + this.BoneEnd.TransformVector(this.AnkleToHeel));
				this.C_AnkleToHeelWorldHeight = this.BoneEnd.TransformVector(this.AnkleToHeel).magnitude;
			}

			// Token: 0x060084A2 RID: 33954 RVA: 0x002EC484 File Offset: 0x002EA684
			private Vector3 RootSpaceToWorldVec(Vector3 localVec)
			{
				return this.Owner.RootToWorldSpaceVec(localVec);
			}

			// Token: 0x060084A3 RID: 33955 RVA: 0x002EC494 File Offset: 0x002EA694
			private Vector3 RootSpaceToWorld(Vector3 rootLocal)
			{
				return this.Owner.RootToWorldSpace(rootLocal);
			}

			// Token: 0x060084A4 RID: 33956 RVA: 0x002EC4A4 File Offset: 0x002EA6A4
			private Vector3 ToRootLocalSpaceDir(Vector3 worldDir)
			{
				return this.Owner.ToRootLocalSpaceVec(worldDir);
			}

			// Token: 0x060084A5 RID: 33957 RVA: 0x002EC4B4 File Offset: 0x002EA6B4
			private Vector3 ToRootLocalSpace(Vector3 worldPos)
			{
				return this.Owner.ToRootLocalSpace(worldPos);
			}

			// Token: 0x060084A6 RID: 33958 RVA: 0x002EC4C4 File Offset: 0x002EA6C4
			private Vector3 ChangeLocalY(Vector3 worldPos, float targetLocalY)
			{
				worldPos = this.ToRootLocalSpace(worldPos);
				worldPos.y = targetLocalY;
				return this.RootSpaceToWorld(worldPos);
			}

			// Token: 0x060084A7 RID: 33959 RVA: 0x002EC4E0 File Offset: 0x002EA6E0
			private Vector3 ChangeLocalPosExceptY(Vector3 worldPos, Vector3 targetWorldPos)
			{
				worldPos = this.ToRootLocalSpace(worldPos);
				Vector3 vector = this.ToRootLocalSpace(targetWorldPos);
				worldPos.x = vector.x;
				worldPos.z = vector.z;
				return this.RootSpaceToWorld(worldPos);
			}

			// Token: 0x060084A8 RID: 33960 RVA: 0x002EC520 File Offset: 0x002EA720
			private void Control_StepEventCalcs()
			{
				this.StepEventRestore();
				if (!this.Owner.UseGluing)
				{
					return;
				}
				if (this._StepSent)
				{
					return;
				}
				if (this.Owner._glueModeExecuted == LegsAnimator.EGlueMode.Idle)
				{
					if (this.G_GlueInternalTransition < 0.85f - this.Owner.EventExecuteSooner)
					{
						this._ToConfirmStepEvent = 0f;
						return;
					}
					if (this._ToConfirmStepEvent > 0.1f)
					{
						this.SendStepEvent(this.G_AttachementHandler.legMoveDistanceFactor, LegsAnimator.EStepType.IdleGluing);
						return;
					}
					float num = Mathf.InverseLerp(1f, 0f, this.LegAnimatingSettings.RaiseYAxisCurve.Evaluate(this.G_GlueInternalTransition));
					this._ToConfirmStepEvent += this.DeltaTime * (3f + 3f * num);
					return;
				}
				else
				{
					if (this.G_HandlerExecutingLegAnimationMode != LegsAnimator.EGlueMode.Moving)
					{
						return;
					}
					if (!this.Owner.SendOnMovingGlue)
					{
						return;
					}
					if (this.G_CustomForceNOTAttach)
					{
						return;
					}
					float num2 = this.FloorLevel * this.Owner.BaseTransform.lossyScale.y + this.C_AnkleToHeelWorldHeight * 0.5f + this.A_LastAlignHeightCompareValue * (1.65f + this.Owner.EventExecuteSooner);
					if (this.G_CustomForceAttach)
					{
						this._ToConfirmStepEvent += this.DeltaTime * 5f;
						num2 += this.ScaleRef * 0.1f;
					}
					if (this.A_LastAlignHeightDiff <= num2)
					{
						if (this._ToConfirmStepEvent > 0.2f)
						{
							this.SendStepEvent(1f, LegsAnimator.EStepType.MovementGluing);
							this._ToConfirmStepEvent = 0f;
							return;
						}
						this._ToConfirmStepEvent += this.DeltaTime;
						if (this.A_LastAlignHeightDiff < num2 * 0.75f)
						{
							this._ToConfirmStepEvent += this.DeltaTime * 1f;
						}
						if (this.A_LastAlignHeightDiff < num2 * 0.5f)
						{
							this._ToConfirmStepEvent += this.DeltaTime * 1f;
							return;
						}
					}
					else
					{
						this._ToConfirmStepEvent = 0f;
					}
					return;
				}
			}

			// Token: 0x060084A9 RID: 33961 RVA: 0x002EC71C File Offset: 0x002EA91C
			internal void StepEventSentInCustomWay()
			{
				this._StepSent = true;
				this._StepSentAt = Time.unscaledTime;
			}

			// Token: 0x17000BE0 RID: 3040
			// (get) Token: 0x060084AA RID: 33962 RVA: 0x002EC730 File Offset: 0x002EA930
			// (set) Token: 0x060084AB RID: 33963 RVA: 0x002EC738 File Offset: 0x002EA938
			public int PlaymodeIndex { get; private set; }

			// Token: 0x17000BE1 RID: 3041
			// (get) Token: 0x060084AC RID: 33964 RVA: 0x002EC744 File Offset: 0x002EA944
			// (set) Token: 0x060084AD RID: 33965 RVA: 0x002EC74C File Offset: 0x002EA94C
			public float BlendWeight { get; private set; }

			// Token: 0x17000BE2 RID: 3042
			// (get) Token: 0x060084AE RID: 33966 RVA: 0x002EC758 File Offset: 0x002EA958
			// (set) Token: 0x060084AF RID: 33967 RVA: 0x002EC760 File Offset: 0x002EA960
			public LegsAnimator.Leg NextLeg { get; private set; }

			// Token: 0x17000BE3 RID: 3043
			// (get) Token: 0x060084B0 RID: 33968 RVA: 0x002EC76C File Offset: 0x002EA96C
			// (set) Token: 0x060084B1 RID: 33969 RVA: 0x002EC774 File Offset: 0x002EA974
			public LegsAnimator.HipsReference ParentHub { get; private set; }

			// Token: 0x17000BE4 RID: 3044
			// (get) Token: 0x060084B2 RID: 33970 RVA: 0x002EC780 File Offset: 0x002EA980
			public LegsAnimator.LegStepAnimatingParameters LegAnimatingSettings
			{
				get
				{
					return this.targetLegAnimating;
				}
			}

			// Token: 0x17000BE5 RID: 3045
			// (get) Token: 0x060084B3 RID: 33971 RVA: 0x002EC788 File Offset: 0x002EA988
			// (set) Token: 0x060084B4 RID: 33972 RVA: 0x002EC790 File Offset: 0x002EA990
			public float LegStretchLimit { get; private set; } = 1f;

			// Token: 0x060084B5 RID: 33973 RVA: 0x002EC79C File Offset: 0x002EA99C
			public void InitLegBasics(LegsAnimator creator, int index, LegsAnimator.Leg nextLeg)
			{
				if (creator != null)
				{
					this.Owner = creator;
				}
				this.PlaymodeIndex = index;
				this.NextLeg = nextLeg;
				this.LegStretchLimit = 1f;
				this.BlendWeight = 1f;
				this.InternalModuleBlendWeight = 1f;
				this.EnsureAxesNormalization();
				this._h_boneStart = new LegsAnimator.Leg.LegHelper(this, this.BoneStart);
				this._h_boneMid = new LegsAnimator.Leg.LegHelper(this, this.BoneMid);
				this._h_boneEnd = new LegsAnimator.Leg.LegHelper(this, this.BoneEnd);
				this._h_boneStart.Child = this._h_boneMid;
				this._h_boneMid.Child = this._h_boneEnd;
				this.Gluing_Init();
				this.Reset();
				this.Controll_Init();
				this.Raycasting_Init();
				this.Stability_Init();
				this.AlignStep_Init();
				this.RefreshHasOppositeLeg();
				this.targetLegAnimating = (this.CustomLegAnimating ? this.CustomLegAnimating.Settings : creator.LegAnimatingSettings);
				this.ankleAlignedOnGroundHitWorldPos = this._FinalIKPos;
			}

			// Token: 0x060084B6 RID: 33974 RVA: 0x002EC8A4 File Offset: 0x002EAAA4
			public void RefreshHasOppositeLeg()
			{
				this.hasOppositeleg = false;
				if (this.GetOppositeLeg() != null)
				{
					this.hasOppositeleg = true;
				}
			}

			// Token: 0x060084B7 RID: 33975 RVA: 0x002EC8BC File Offset: 0x002EAABC
			public void Leg_UpdateParams()
			{
				this.targetLegAnimating = (this.CustomLegAnimating ? this.CustomLegAnimating.Settings : this.Owner.LegAnimatingSettings);
				this.IK_UpdateParams();
			}

			// Token: 0x060084B8 RID: 33976 RVA: 0x002EC8F0 File Offset: 0x002EAAF0
			internal void AssignParentHub(LegsAnimator.HipsReference hipsReference)
			{
				this.ParentHub = hipsReference;
			}

			// Token: 0x060084B9 RID: 33977 RVA: 0x002EC8FC File Offset: 0x002EAAFC
			internal void Reset()
			{
				this._SourceIKPos = this.BoneEnd.position;
				this._SourceIKRot = this.BoneEnd.rotation;
				this._FinalIKPos = this._SourceIKPos;
				this._FinalIKRot = this._SourceIKRot;
				this._PreviousFinalIKPos = this._FinalIKPos;
				this._PreviousFinalIKRot = this._FinalIKRot;
				this.legGroundHit = default(RaycastHit);
				this.legGroundHit.point = this._FinalIKPos;
				this.legGroundHit.normal = this.Owner.Up;
				this._PreviousFinalIKPosForStability = this._SourceIKPos;
				this.ankleAlignedOnGroundHitRotation = this._SourceIKRot;
				this.A_LastApppliedAlignRot = this._SourceIKRot;
				this.A_LastTargetAlignRot = this._SourceIKRot;
				this.groundHitRootSpacePos = this.ToRootLocalSpace(this._SourceIKPos);
				this._SourceIKPosUnchangedY = this.groundHitRootSpacePos;
				this.legGroundHit = new RaycastHit
				{
					point = this._FinalIKPos,
					normal = this.Owner.Up
				};
				this.Glue_Reset(true);
			}

			// Token: 0x060084BA RID: 33978 RVA: 0x002ECA14 File Offset: 0x002EAC14
			public void PreCalibrate()
			{
				this.BlendWeight *= this.InternalModuleBlendWeight;
				this.finalBoneBlend = this.BlendWeight * this.Owner._MainBlend;
				if (this.finalBoneBlend < 0.0001f)
				{
					if (!this._G_WasDisabled)
					{
						this.G_Attached = false;
						this.G_AttachementHandler.Reset(false);
						this.G_Attachement = default(LegsAnimator.Leg.GlueAttachement);
						this._G_WasDisabled = true;
						this.legGroundHit = default(RaycastHit);
						this.RaycastHitted = false;
					}
					return;
				}
				if (this.Owner.Calibrate == LegsAnimator.ECalibrateMode.Calibrate)
				{
					this.IKProcessor.PreCalibrate();
					return;
				}
				if (this.Owner.Calibrate == LegsAnimator.ECalibrateMode.FixedCalibrate)
				{
					if (!this._wasFixedCalibrateAnimationCaptured)
					{
						this.IKProcessor.PreCalibrate();
						return;
					}
					this.BoneStart.localRotation = this._AnimatorStartBoneLocRot;
					this.BoneMid.localRotation = this._AnimatorMidBoneLocRot;
					this.BoneEnd.localRotation = this._AnimatorEndBoneLocRot;
				}
			}

			// Token: 0x060084BB RID: 33979 RVA: 0x002ECB0C File Offset: 0x002EAD0C
			public void CheckAnimatorPose()
			{
				this._AnimatorStartBonePos = this.BoneStart.position;
				this._AnimatorMidBonePos = this.BoneMid.position;
				this._AnimatorEndBonePos = this.BoneEnd.position;
				if (this.Owner.Calibrate == LegsAnimator.ECalibrateMode.FixedCalibrate)
				{
					this._wasFixedCalibrateAnimationCaptured = true;
					this._AnimatorStartBoneLocRot = this.BoneStart.localRotation;
					this._AnimatorMidBoneLocRot = this.BoneMid.localRotation;
					this._AnimatorEndBoneLocRot = this.BoneEnd.localRotation;
				}
			}

			// Token: 0x060084BC RID: 33980 RVA: 0x002ECB94 File Offset: 0x002EAD94
			public void BeginLateUpdate()
			{
				if (this.finalBoneBlend < 0.0001f)
				{
					return;
				}
				this.G_CustomForceAttach = false;
				this.G_CustomForceNOTDetach = false;
				this.G_CustomForceDetach = false;
				this.G_CustomForceNOTAttach = false;
				this.IK_PreUpdate();
				this.LegStretchLimit = this.Owner.LimitLegStretch * this.LegStretchMultiplier;
			}

			// Token: 0x060084BD RID: 33981 RVA: 0x002ECBEC File Offset: 0x002EADEC
			public void PreLateUpdate()
			{
				if (this.customOverwritingIKPos)
				{
					return;
				}
				if (this._G_WasDisabled && this.finalBoneBlend < 0.0001f)
				{
					return;
				}
				this.Owner.Modules_LegBeforeRaycastingUpdate(this);
				this.Raycasting_PreLateUpdate();
				this.Controll_Calibrate();
			}

			// Token: 0x060084BE RID: 33982 RVA: 0x002ECC28 File Offset: 0x002EAE28
			public void LateUpdate()
			{
				if (this.finalBoneBlend < 0.0001f)
				{
					return;
				}
				if (this.customOverwritingIKPos)
				{
					return;
				}
				this.Owner.Modules_Leg_LateUpdate(this);
				this.AlignStep_CheckAlignStatePre();
				this.AlignStep_ValidateFootRotation();
				this.Gluing_Update();
				this.Gluing_ApplyCoords();
				this.AlignStep_OnGroundAlign();
				this.AlignStep_SmoothSuddenSteps();
				this.AlignStep_LegElevation();
				this.AlignStep_Complete();
				this.Control_StepEventCalcs();
				this.ExtraProcessingApply();
			}

			// Token: 0x060084BF RID: 33983 RVA: 0x002ECC94 File Offset: 0x002EAE94
			public void LateUpdate_Apply()
			{
				this.IK_PostUpdate();
			}

			// Token: 0x060084C0 RID: 33984 RVA: 0x002ECC9C File Offset: 0x002EAE9C
			public void FixedUpdate()
			{
			}

			// Token: 0x060084C1 RID: 33985 RVA: 0x002ECCA0 File Offset: 0x002EAEA0
			public float LegLimbLength()
			{
				if (this.BoneStart == null || this.BoneMid == null || this.BoneEnd == null)
				{
					return this.Owner.HipsToGroundDistance();
				}
				return 0f + Vector3.Distance(this.BoneStart.position, this.BoneMid.position) + Vector3.Distance(this.BoneEnd.position, this.BoneMid.position);
			}

			// Token: 0x060084C2 RID: 33986 RVA: 0x002ECD20 File Offset: 0x002EAF20
			public bool HasAllBonesSet()
			{
				return !(this.BoneStart == null) && !(this.BoneMid == null) && !(this.BoneEnd == null);
			}

			// Token: 0x060084C3 RID: 33987 RVA: 0x002ECD54 File Offset: 0x002EAF54
			public float R(float toRound, int digits = 2)
			{
				return (float)Math.Round((double)toRound, digits);
			}

			// Token: 0x060084C4 RID: 33988 RVA: 0x002ECD60 File Offset: 0x002EAF60
			private void SendStepEvent(float factor = 1f, LegsAnimator.EStepType type = LegsAnimator.EStepType.IdleGluing)
			{
				if (this._StepSent)
				{
					return;
				}
				if (this.Owner.GroundedTime < 0.1f)
				{
					type = LegsAnimator.EStepType.OnLanding;
				}
				else if (!this.Owner.IsMoving && this.Owner.StoppedTime < 0.15f)
				{
					type = LegsAnimator.EStepType.OnStopping;
				}
				this.Owner.Events_OnStep(this, factor, type);
				this._StepSent = true;
				this._StepSentAt = Time.unscaledTime;
				if (this.hasOppositeleg)
				{
					this._OppositeLegStepped = true;
					this.GetOppositeLeg()._OppositeLegStepped = !this.Owner.IsMoving;
				}
			}

			// Token: 0x060084C5 RID: 33989 RVA: 0x002ECDF8 File Offset: 0x002EAFF8
			private void SendRaiseEvent(float distanceToNew = 1f)
			{
				if (Time.unscaledTime - this._RaiseSentAt < 0.05f)
				{
					return;
				}
				this._RaiseSentAt = Time.unscaledTime;
				LegsAnimator.EStepType type = LegsAnimator.EStepType.IdleGluing;
				if (!this.Owner.IsMoving && this.Owner.StoppedTime < 0.15f)
				{
					type = LegsAnimator.EStepType.OnStopping;
				}
				this.Owner.Events_OnRaise(this, distanceToNew, type);
			}

			// Token: 0x060084C6 RID: 33990 RVA: 0x002ECE58 File Offset: 0x002EB058
			private void StepEventRestore()
			{
				if (!this.Owner.UseEvents)
				{
					return;
				}
				if (!this._StepSent)
				{
					return;
				}
				if (Time.unscaledTime - this._StepSentAt < 0.1f)
				{
					return;
				}
				if (this.Owner.GroundedTime < 0.1f)
				{
					return;
				}
				if (this.Owner.UseGluing)
				{
					if (this.G_AttachementHandler.glueAnimationBlend > 0.5f && this.G_GlueInternalTransition > 0.25f)
					{
						return;
					}
					if (this.Owner._glueModeExecuted == LegsAnimator.EGlueMode.Idle)
					{
						if (!this.G_DuringAttaching)
						{
							return;
						}
						if (this.Owner.GlueMode == LegsAnimator.EGlueMode.Automatic)
						{
							if (this.Owner.IsMoving)
							{
								return;
							}
							if (this.Owner.Helper_WasMoving)
							{
								return;
							}
						}
						if (!this.Owner.SendOnStopping && this.Owner.StoppedTime < 0.155f)
						{
							return;
						}
						if (this.G_AttachementHandler.lasGlueModeOnAttaching != LegsAnimator.EGlueMode.Idle)
						{
							return;
						}
						if (this.G_AttachementHandler.legMoveDistanceFactor < 0.05f)
						{
							return;
						}
					}
					else
					{
						if (this.Owner.GlueMode == LegsAnimator.EGlueMode.Automatic && !this.Owner.IsMoving)
						{
							return;
						}
						if (this.Owner.MovingTime < 0.06f)
						{
							return;
						}
						if (this.A_PreWasAligning)
						{
							return;
						}
						if (this.A_AligningHelperBlend > 0.5f - this.Owner.EventExecuteSooner)
						{
							return;
						}
						if (this.hasOppositeleg && !this.GetOppositeLeg()._OppositeLegStepped)
						{
							return;
						}
						float num = -this.ScaleRef * 0.2f + this.FloorLevel * this.Owner.BaseTransform.lossyScale.y + this.C_AnkleToHeelWorldHeight * 0.75f + this.A_LastAlignHeightCompareValue * (3f + this.Owner.EventExecuteSooner);
						if (this.A_LastAlignHeightDiff < num)
						{
							return;
						}
					}
				}
				else
				{
					if (this.A_PreWasAligning)
					{
						return;
					}
					if (this.A_AligningHelperBlend > 0.05f)
					{
						return;
					}
					if (this.Owner.IsMovingBlend < 0.05f)
					{
						this._StepSent = true;
						return;
					}
					if (!this.Owner.Helper_WasMoving)
					{
						this._StepSent = true;
						return;
					}
					if (!this.Owner.IsMoving)
					{
						this._StepSent = true;
						return;
					}
				}
				this._StepSent = false;
			}

			// Token: 0x17000BE6 RID: 3046
			// (get) Token: 0x060084C7 RID: 33991 RVA: 0x002ED07C File Offset: 0x002EB27C
			// (set) Token: 0x060084C8 RID: 33992 RVA: 0x002ED084 File Offset: 0x002EB284
			public FIMSpace.FTools.FimpIK_Limb IKProcessor { get; private set; }

			// Token: 0x060084C9 RID: 33993 RVA: 0x002ED090 File Offset: 0x002EB290
			public void IK_Initialize(bool generateNew = true)
			{
				if (generateNew)
				{
					this.IKProcessor = new FIMSpace.FTools.FimpIK_Limb();
				}
				if (this.BoneFeet)
				{
					this.IKProcessor.SetLegWithFeet(this.BoneStart, this.BoneMid, this.BoneEnd, this.BoneFeet);
				}
				else
				{
					this.IKProcessor.SetBones(this.BoneStart, this.BoneMid, this.BoneEnd);
				}
				this.IKProcessor.Init(this.Owner.BaseTransform);
				this.IKProcessor.UseEndBoneMapping = false;
				this.IKProcessor.IKWeight = 1f;
				this.IKProcessor.IKPositionWeight = 1f;
				this.IKProcessor.FootRotationWeight = 1f;
				this.IKProcessor.ManualHintPositionWeight = 0f;
				this.IKProcessor.FeetStretchSensitivity = 0.9f;
				this.IKProcessor.FeetFadeQuicker = 1.1f;
				this.IKProcessor.FeetStretchLimit = 0.8f;
				this.IKProcessor.HumanoidAnimator = this.Owner.Mecanim;
				this.IKProcessor.IsRight = (this.Side == LegsAnimator.ELegSide.Right);
				this._FinalIKPos = this.IKProcessor.EndIKBone.transform.position;
				this._PreviousFinalIKPos = this._FinalIKPos;
				this._PreviousFinalIKPosForStability = this._FinalIKPos;
				this._PreviousFinalIKPosRootLocal = this.ToRootLocalSpace(this._FinalIKPos);
				this.IKProcessor.IKTargetPosition = this._FinalIKPos;
				this.IKProcessor.IKTargetRotation = this._FinalIKRot;
			}

			// Token: 0x060084CA RID: 33994 RVA: 0x002ED220 File Offset: 0x002EB420
			public void AssignCustomIKProcessor(FIMSpace.FTools.FimpIK_Limb ik)
			{
				this.IKProcessor = ik;
				this.IK_Initialize(false);
			}

			// Token: 0x060084CB RID: 33995 RVA: 0x002ED230 File Offset: 0x002EB430
			public void OverrideTargetIKPosition(Vector3? targetIKPos)
			{
				if (targetIKPos == null)
				{
					this.customOverwritingIKPos = false;
					return;
				}
				this.customOverwritingIKPos = true;
				this.customOverwritePos = targetIKPos.Value;
			}

			// Token: 0x060084CC RID: 33996 RVA: 0x002ED258 File Offset: 0x002EB458
			public void OverrideTargetIKRotation(Quaternion? targetIKRot)
			{
				if (targetIKRot == null)
				{
					if (this.customOverwritingIKRot)
					{
						this.IKProcessor.FootRotationWeight = 1f;
					}
					this.customOverwritingIKRot = false;
					return;
				}
				this.customOverwritingIKRot = true;
				this.customOverwriteRot = targetIKRot.Value;
			}

			// Token: 0x060084CD RID: 33997 RVA: 0x002ED298 File Offset: 0x002EB498
			public void OverrideFinalIKPos(Vector3 pos)
			{
				this._FinalIKPos = pos;
			}

			// Token: 0x060084CE RID: 33998 RVA: 0x002ED2A4 File Offset: 0x002EB4A4
			public void OverrideFinalAndSourceIKPos(Vector3 pos)
			{
				this._FinalIKPos = pos;
				this._SourceIKPos = pos;
			}

			// Token: 0x060084CF RID: 33999 RVA: 0x002ED2B4 File Offset: 0x002EB4B4
			public Vector3 GetFinalIKPos()
			{
				return this._FinalIKPos;
			}

			// Token: 0x060084D0 RID: 34000 RVA: 0x002ED2BC File Offset: 0x002EB4BC
			public Vector3 GetSourceIKPos()
			{
				return this._SourceIKPos;
			}

			// Token: 0x060084D1 RID: 34001 RVA: 0x002ED2C4 File Offset: 0x002EB4C4
			public Quaternion GetFinalIKRot()
			{
				return this._FinalIKRot;
			}

			// Token: 0x060084D2 RID: 34002 RVA: 0x002ED2CC File Offset: 0x002EB4CC
			public Quaternion GetSourceIKRot()
			{
				return this._SourceIKRot;
			}

			// Token: 0x060084D3 RID: 34003 RVA: 0x002ED2D4 File Offset: 0x002EB4D4
			public void OverrideFinalIKRot(Quaternion rot)
			{
				this._FinalIKRot = rot;
			}

			// Token: 0x17000BE7 RID: 3047
			// (get) Token: 0x060084D4 RID: 34004 RVA: 0x002ED2E0 File Offset: 0x002EB4E0
			// (set) Token: 0x060084D5 RID: 34005 RVA: 0x002ED2E8 File Offset: 0x002EB4E8
			public Vector3 _PreviousFinalIKPos { get; private set; }

			// Token: 0x17000BE8 RID: 3048
			// (get) Token: 0x060084D6 RID: 34006 RVA: 0x002ED2F4 File Offset: 0x002EB4F4
			// (set) Token: 0x060084D7 RID: 34007 RVA: 0x002ED2FC File Offset: 0x002EB4FC
			public Vector3 _PreviousFinalIKPosRootLocal { get; private set; }

			// Token: 0x17000BE9 RID: 3049
			// (get) Token: 0x060084D8 RID: 34008 RVA: 0x002ED308 File Offset: 0x002EB508
			// (set) Token: 0x060084D9 RID: 34009 RVA: 0x002ED310 File Offset: 0x002EB510
			public Vector3 _PreviousFinalIKPosForStability { get; private set; }

			// Token: 0x17000BEA RID: 3050
			// (get) Token: 0x060084DA RID: 34010 RVA: 0x002ED31C File Offset: 0x002EB51C
			// (set) Token: 0x060084DB RID: 34011 RVA: 0x002ED324 File Offset: 0x002EB524
			public Quaternion _PreviousFinalIKRot { get; private set; }

			// Token: 0x17000BEB RID: 3051
			// (get) Token: 0x060084DC RID: 34012 RVA: 0x002ED330 File Offset: 0x002EB530
			// (set) Token: 0x060084DD RID: 34013 RVA: 0x002ED338 File Offset: 0x002EB538
			public Vector3 _AnimatorStartBonePos { get; private set; }

			// Token: 0x17000BEC RID: 3052
			// (get) Token: 0x060084DE RID: 34014 RVA: 0x002ED344 File Offset: 0x002EB544
			// (set) Token: 0x060084DF RID: 34015 RVA: 0x002ED34C File Offset: 0x002EB54C
			public Vector3 _AnimatorMidBonePos { get; private set; }

			// Token: 0x17000BED RID: 3053
			// (get) Token: 0x060084E0 RID: 34016 RVA: 0x002ED358 File Offset: 0x002EB558
			// (set) Token: 0x060084E1 RID: 34017 RVA: 0x002ED360 File Offset: 0x002EB560
			public Vector3 _AnimatorEndBonePos { get; private set; }

			// Token: 0x17000BEE RID: 3054
			// (get) Token: 0x060084E2 RID: 34018 RVA: 0x002ED36C File Offset: 0x002EB56C
			// (set) Token: 0x060084E3 RID: 34019 RVA: 0x002ED374 File Offset: 0x002EB574
			public Quaternion _AnimatorStartBoneLocRot { get; private set; }

			// Token: 0x17000BEF RID: 3055
			// (get) Token: 0x060084E4 RID: 34020 RVA: 0x002ED380 File Offset: 0x002EB580
			// (set) Token: 0x060084E5 RID: 34021 RVA: 0x002ED388 File Offset: 0x002EB588
			public Quaternion _AnimatorMidBoneLocRot { get; private set; }

			// Token: 0x17000BF0 RID: 3056
			// (get) Token: 0x060084E6 RID: 34022 RVA: 0x002ED394 File Offset: 0x002EB594
			// (set) Token: 0x060084E7 RID: 34023 RVA: 0x002ED39C File Offset: 0x002EB59C
			public Quaternion _AnimatorEndBoneLocRot { get; private set; }

			// Token: 0x060084E8 RID: 34024 RVA: 0x002ED3A8 File Offset: 0x002EB5A8
			public void IK_PreUpdate()
			{
				this.IKProcessor.CallPreCalibrate = (this.Owner.Calibrate == LegsAnimator.ECalibrateMode.Calibrate);
				if (!this.Owner.IsGrounded)
				{
					if (this._wasGrounded)
					{
						this._ungroundLocalIKCache = this.ToRootLocalSpace(this._PreviousFinalIKPos);
						this._wasGrounded = false;
					}
					this._SourceIKPos = this.RootSpaceToWorld(this._ungroundLocalIKCache);
					this._SourceIKPos = Vector3.Lerp(this._SourceIKPos, this.IKProcessor.EndIKBone.transform.position, 1f - this.Owner.IsGroundedBlend);
					this._ungroundLocalIKCache = this.ToRootLocalSpace(this._SourceIKPos);
					this._SourceIKRot = this.BoneEnd.rotation;
					this._SourceIKPosUnchangedY = this._SourceIKPos;
					this._FinalIKPos = this._SourceIKPos;
					this._FinalIKRot = this._SourceIKRot;
					return;
				}
				this._wasGrounded = true;
				if (!this._overwrittenSourceIKPos)
				{
					this._SourceIKPos = this.IKProcessor.EndIKBone.transform.position;
				}
				else
				{
					this._overwrittenSourceIKPos = false;
				}
				this._SourceIKRot = this.BoneEnd.rotation;
				this._SourceIKPosUnchangedY = this._SourceIKPos;
				this._FinalIKPos = this._SourceIKPos;
				this._FinalIKRot = this._SourceIKRot;
			}

			// Token: 0x060084E9 RID: 34025 RVA: 0x002ED4F8 File Offset: 0x002EB6F8
			public void IK_PostUpdate()
			{
				if (this.customOverwritingIKPos)
				{
					this._FinalIKPos = this.customOverwritePos;
					if (this.customOverwritingIKRot)
					{
						this.IKProcessor.FootRotationWeight = 1f;
						this._FinalIKRot = this.customOverwriteRot;
					}
					else
					{
						this.IKProcessor.FootRotationWeight = 0f;
					}
				}
				else if (this.G_LegAnimation.LegAdjustementFootAngleOffset != 0f || this.FootPitchOffset != 0f)
				{
					this._FinalIKRot = Quaternion.AngleAxis(this.G_LegAnimation.LegAdjustementFootAngleOffset + this.FootPitchOffset, this._SourceIKRot * this.AnkleIK.right) * this._FinalIKRot;
				}
				if (float.IsNaN(this._FinalIKPos.x) || float.IsNaN(this._FinalIKPos.y) || float.IsNaN(this._FinalIKPos.z))
				{
					this.Reset();
					this._FinalIKPos = this.RootSpaceToWorld(this.InitialPosInRootSpace);
					this.Gluing_Init();
				}
				this._PreviousFinalIKPosForStability = this._FinalIKPos;
				this.IKProcessor.IKTargetPosition = this._FinalIKPos;
				this.IKProcessor.IKTargetRotation = this._FinalIKRot;
				if (this.IKProcessor.IKWeight > 0f)
				{
					if (!this.Owner.UseCustomIK && this.LegStretchLimit < 1.1f)
					{
						this.IKProcessor.ApplyMaxStretchingPreprocessing(this.LegStretchLimit, 3f);
					}
					this.ExtraIKPostProcessingApply();
					if (!this.Owner.UseCustomIK)
					{
						this.IKProcessor.Update();
					}
				}
				this._PreviousFinalIKPos = this.IKProcessor.IKTargetPosition;
				this._PreviousFinalIKPosRootLocal = this.ToRootLocalSpace(this._PreviousFinalIKPos);
				if (this.Owner.AnimateFeet)
				{
					this._PreviousFinalIKRot = this.IKProcessor.IKTargetRotation;
				}
			}

			// Token: 0x060084EA RID: 34026 RVA: 0x002ED6D4 File Offset: 0x002EB8D4
			public void IK_UpdateParamsBase()
			{
				this.IKProcessor.IKWeight = this.Owner._MainBlend * this.LegBlendWeight * this.InternalModuleBlendWeight;
				this.BlendWeight = this.IKProcessor.IKWeight;
				this.IKProcessor.InverseHint = this.InverseHint;
			}

			// Token: 0x060084EB RID: 34027 RVA: 0x002ED728 File Offset: 0x002EB928
			public void IK_UpdateParams()
			{
				this.IK_UpdateParamsBase();
				this.IKProcessor.AutoHintMode = this.Owner.IKHintMode;
				this.IKProcessor.FeetStretchSensitivity = 0.7f + 0.6f * this.FeetSensitivity;
				this.IKProcessor.FeetFadeQuicker = 0.95f + 0.35f * this.FeetSensitivity;
				this.IKProcessor.FeetStretchLimit = 0.8f + 0.2f * this.FeetSensitivity;
				this.IKProcessor.disableFeet = !this.UseFeet;
			}

			// Token: 0x060084EC RID: 34028 RVA: 0x002ED7BC File Offset: 0x002EB9BC
			public void RandomizeIndividualSettings(float from, float to)
			{
				this.GlueThresholdMultiplier = UnityEngine.Random.Range(Mathf.Lerp(from, to, 0.4f), to);
				this.LegMoveSpeedMultiplier = UnityEngine.Random.Range(from, to);
				this.LegRaiseMultiplier = UnityEngine.Random.Range(from, to);
			}

			// Token: 0x060084ED RID: 34029 RVA: 0x002ED7F0 File Offset: 0x002EB9F0
			public void OverrideAnimatorAnklePosition(Vector3 targetPos)
			{
				this._overwrittenSourceIKPos = true;
				this._AnimatorEndBonePos = targetPos + (this.Owner._LastAppliedHipsFinalPosition - this.ParentHub.LastKeyframePosition);
				this._SourceIKPos = this._AnimatorEndBonePos;
			}

			// Token: 0x17000BF1 RID: 3057
			// (get) Token: 0x060084EE RID: 34030 RVA: 0x002ED82C File Offset: 0x002EBA2C
			// (set) Token: 0x060084EF RID: 34031 RVA: 0x002ED834 File Offset: 0x002EBA34
			public bool RaycastHitted { get; private set; }

			// Token: 0x17000BF2 RID: 3058
			// (get) Token: 0x060084F0 RID: 34032 RVA: 0x002ED840 File Offset: 0x002EBA40
			public RaycastHit LastGroundHit
			{
				get
				{
					return this.legGroundHit;
				}
			}

			// Token: 0x17000BF3 RID: 3059
			// (get) Token: 0x060084F1 RID: 34033 RVA: 0x002ED848 File Offset: 0x002EBA48
			// (set) Token: 0x060084F2 RID: 34034 RVA: 0x002ED850 File Offset: 0x002EBA50
			public Vector3 groundHitRootSpacePos { get; private set; }

			// Token: 0x17000BF4 RID: 3060
			// (get) Token: 0x060084F3 RID: 34035 RVA: 0x002ED85C File Offset: 0x002EBA5C
			// (set) Token: 0x060084F4 RID: 34036 RVA: 0x002ED864 File Offset: 0x002EBA64
			public Vector3 lastRaycastingOrigin { get; private set; }

			// Token: 0x17000BF5 RID: 3061
			// (get) Token: 0x060084F5 RID: 34037 RVA: 0x002ED870 File Offset: 0x002EBA70
			// (set) Token: 0x060084F6 RID: 34038 RVA: 0x002ED878 File Offset: 0x002EBA78
			public Vector3 lastRaycastingEndPoint { get; private set; }

			// Token: 0x17000BF6 RID: 3062
			// (get) Token: 0x060084F7 RID: 34039 RVA: 0x002ED884 File Offset: 0x002EBA84
			// (set) Token: 0x060084F8 RID: 34040 RVA: 0x002ED88C File Offset: 0x002EBA8C
			public Vector3 ankleAlignedOnGroundHitWorldPos { get; private set; }

			// Token: 0x17000BF7 RID: 3063
			// (get) Token: 0x060084F9 RID: 34041 RVA: 0x002ED898 File Offset: 0x002EBA98
			// (set) Token: 0x060084FA RID: 34042 RVA: 0x002ED8A0 File Offset: 0x002EBAA0
			public bool User_RaycastHittedSource { get; private set; }

			// Token: 0x060084FB RID: 34043 RVA: 0x002ED8AC File Offset: 0x002EBAAC
			public void User_OverrideRaycastHit(Transform tr, bool disableSourceRaycast = true)
			{
				if (!this._UsingCustomRaycast)
				{
					this._CustomRaycastBlendIn = 0f;
					this._PreviousCustomRaycastingStartIKPos = this.C_LastHeelWorldPos;
				}
				this._disableSourceRaycast = disableSourceRaycast;
				this._UsingCustomRaycast = true;
				this._CustomRaycastOnBlendIn(new RaycastHit
				{
					point = tr.position,
					normal = tr.up
				});
			}

			// Token: 0x060084FC RID: 34044 RVA: 0x002ED910 File Offset: 0x002EBB10
			public void User_OverrideRaycastHit(RaycastHit hit, bool disableSourceRaycast = true)
			{
				if (!this._UsingCustomRaycast)
				{
					this._CustomRaycastBlendIn = 0f;
					this._PreviousCustomRaycastingStartIKPos = this.C_LastHeelWorldPos;
				}
				this._disableSourceRaycast = disableSourceRaycast;
				this._UsingCustomRaycast = true;
				this._CustomRaycastOnBlendIn(hit);
			}

			// Token: 0x060084FD RID: 34045 RVA: 0x002ED948 File Offset: 0x002EBB48
			public void User_RestoreRaycasting()
			{
				if (this._UsingCustomRaycast)
				{
					this._CustomRaycastBlendIn = 1f;
				}
				this._UsingCustomRaycast = false;
				this._disableSourceRaycast = false;
			}

			// Token: 0x060084FE RID: 34046 RVA: 0x002ED96C File Offset: 0x002EBB6C
			private void _CustomRaycastOnBlendIn(RaycastHit hit)
			{
				this._CustomRaycastBlendIn += this.Owner.DeltaTime * 6f;
				if (this._CustomRaycastBlendIn > 1f)
				{
					this._CustomRaycastBlendIn = 1f;
				}
				hit.point = Vector3.LerpUnclamped(this._PreviousCustomRaycastingStartIKPos, hit.point, this._CustomRaycastBlendIn);
				this._CustomRaycastHit = hit;
				this._PreviousCustomRaycastingIKPos = hit.point;
			}

			// Token: 0x060084FF RID: 34047 RVA: 0x002ED9E4 File Offset: 0x002EBBE4
			private void _CustomRaycastOnBlendOut()
			{
				if (this._UsingCustomRaycast)
				{
					return;
				}
				if (this._CustomRaycastBlendIn <= 0f)
				{
					return;
				}
				this._CustomRaycastBlendIn -= this.Owner.DeltaTime * 8f;
				if (this._CustomRaycastBlendIn < 0f)
				{
					this._CustomRaycastBlendIn = 0f;
				}
				if (!this.RaycastHitted)
				{
					this.legGroundHit = this._CustomRaycastHit;
					return;
				}
				RaycastHit raycastHit = this.legGroundHit;
				raycastHit.point = Vector3.LerpUnclamped(raycastHit.point, this._PreviousCustomRaycastingIKPos, this._CustomRaycastBlendIn);
				raycastHit.normal = Vector3.SlerpUnclamped(raycastHit.normal, this._CustomRaycastHit.normal, this._CustomRaycastBlendIn);
				this.legGroundHit = raycastHit;
			}

			// Token: 0x17000BF8 RID: 3064
			// (get) Token: 0x06008500 RID: 34048 RVA: 0x002EDAA4 File Offset: 0x002EBCA4
			// (set) Token: 0x06008501 RID: 34049 RVA: 0x002EDAAC File Offset: 0x002EBCAC
			public float raycastSlopeAngle { get; private set; }

			// Token: 0x06008502 RID: 34050 RVA: 0x002EDAB8 File Offset: 0x002EBCB8
			private void Raycasting_Init()
			{
				this.ankleAlignedOnGroundHitWorldPos = this.BoneEnd.position;
				this.raycastSlopeAngle = 0f;
			}

			// Token: 0x06008503 RID: 34051 RVA: 0x002EDAD8 File Offset: 0x002EBCD8
			public void OverrideControlPositionsWithCurrentIKState()
			{
				this.AnkleH.LastKeyframeRootPos = this.ToRootLocalSpace(this._FinalIKPos);
				this._AnimatorEndBonePos = this._FinalIKPos;
			}

			// Token: 0x06008504 RID: 34052 RVA: 0x002EDB00 File Offset: 0x002EBD00
			public void OverrideSourceIKPos()
			{
				this.OverrideSourceIKPos(this._FinalIKPos);
			}

			// Token: 0x06008505 RID: 34053 RVA: 0x002EDB10 File Offset: 0x002EBD10
			public void OverrideSourceIKPos(Vector3 newSrc)
			{
				this._SourceIKPos = newSrc;
			}

			// Token: 0x06008506 RID: 34054 RVA: 0x002EDB1C File Offset: 0x002EBD1C
			public void Raycasting_PreLateUpdate()
			{
				this.RaycastHitted = false;
				this._noRaycast_skipFeetCalcs = false;
				if (!this._disableSourceRaycast)
				{
					if (this.Owner.RaycastStyle == LegsAnimator.ERaycastStyle.NoRaycasting)
					{
						this.GenerateZeroFloorRaycastHit();
						this.CustomRaycastValidate();
						this._noRaycast_skipFeetCalcs = true;
						this._UsingEmptyRaycast = true;
						this.ankleAlignedOnGroundHitRotation = this._SourceIKRot;
					}
					else
					{
						this._UsingEmptyRaycast = false;
						if (this.Owner.RaycastStyle == LegsAnimator.ERaycastStyle.StraightDown)
						{
							this.Raycast_StraightDown();
						}
						else if (this.Owner.RaycastStyle == LegsAnimator.ERaycastStyle.OriginToFoot)
						{
							this.Raycast_OriginToFoot();
						}
						else if (this.Owner.RaycastStyle == LegsAnimator.ERaycastStyle.OriginToFoot_DownOnNeed)
						{
							this.Raycast_OriginToFoot();
							if (!this.RaycastHitted)
							{
								this.Raycast_StraightDown();
							}
						}
						else if (this.Owner.RaycastStyle == LegsAnimator.ERaycastStyle.AlongBones)
						{
							this.Raycast_AlongBones();
							if (!this.RaycastHitted)
							{
								this.Raycast_StraightDown();
							}
						}
						if (!this.RaycastHitted)
						{
							this.NoRaycastBehaviour();
						}
					}
					this.User_RaycastHittedSource = this.RaycastHitted;
					this._CustomRaycastOnBlendOut();
				}
				if (this._UsingCustomRaycast)
				{
					this.RaycastHitted = true;
					this.legGroundHit = this._CustomRaycastHit;
					this.groundHitRootSpacePos = this.ToRootLocalSpace(this.legGroundHit.point);
					this._UsingEmptyRaycast = true;
					this._noRaycast_skipFeetCalcs = true;
					this._Raycasting_CalculateBasis();
					this.ankleAlignedOnGroundHitRotation = this.GetAlignedOnGroundHitRot(this._SourceIKRot, this.legGroundHit.normal);
				}
				if (this._noRaycast_skipFeetCalcs)
				{
					return;
				}
				if (this.RaycastHitted)
				{
					this.lastGroundHitWithTarget = this.legGroundHit;
					this.ankleAlignedOnGroundHitRotation = this.GetAlignedOnGroundHitRot(this._SourceIKRot, this.legGroundHit.normal);
					return;
				}
				this.ankleAlignedOnGroundHitRotation = this._SourceIKRot;
			}

			// Token: 0x06008507 RID: 34055 RVA: 0x002EDCC0 File Offset: 0x002EBEC0
			private void NoRaycastBehaviour()
			{
				if (this.Owner.NoRaycastGroundBehaviour == LegsAnimator.ENoRaycastBehviour.Detach)
				{
					return;
				}
				if (this.Owner.NoRaycastGroundBehaviour == LegsAnimator.ENoRaycastBehviour.ZeroFloorSteps)
				{
					this._noRaycast_skipFeetCalcs = true;
					this._UsingEmptyRaycast = true;
					this.GenerateZeroFloorRaycastHit();
					this.ankleAlignedOnGroundHitRotation = this._SourceIKRot;
					return;
				}
				if (this.Owner.NoRaycastGroundBehaviour == LegsAnimator.ENoRaycastBehviour.KeepAttached)
				{
					if (this.IKProcessor.GetStretchValue(this._PreviousFinalIKPos) > this.Owner.NoRaycast_KeepAttachedUntilStretch)
					{
						this.lastGroundHitWithTarget = default(RaycastHit);
						return;
					}
					if (this.lastGroundHitWithTarget.transform)
					{
						this._noRaycast_skipFeetCalcs = true;
						this.legGroundHit = this.lastGroundHitWithTarget;
						this.RaycastHitted = true;
						this._Raycasting_CalculateBasis();
						Vector3 groundHitRootSpacePos = this.ToRootLocalSpace(this.lastGroundHitWithTarget.point);
						groundHitRootSpacePos.y = 0f;
						this.groundHitRootSpacePos = groundHitRootSpacePos;
					}
				}
			}

			// Token: 0x06008508 RID: 34056 RVA: 0x002EDDA0 File Offset: 0x002EBFA0
			private void GenerateZeroFloorRaycastHit()
			{
				RaycastHit raycastHit = default(RaycastHit);
				Vector3 vector = this.ToRootLocalSpace(this._SourceIKPos);
				this.ankleAlignedOnGroundHitRootLocal = vector;
				vector.y = 0f;
				Vector3 point = this.RootSpaceToWorld(vector);
				raycastHit.point = point;
				raycastHit.normal = this.Owner.Up;
				this.legGroundHit = raycastHit;
				this.RaycastHitted = true;
				this.groundHitRootSpacePos = vector;
			}

			// Token: 0x06008509 RID: 34057 RVA: 0x002EDE0C File Offset: 0x002EC00C
			private void CustomRaycastValidate()
			{
				this._Raycasting_CalculateBasis();
				this.raycastSlopeAngle = 0f;
				this.A_WasAligning = true;
				this.A_WasAligningFrameBack = true;
				this.A_LastTargetAlignRot = this._SourceIKRot;
				this.A_LastApppliedAlignRot = this._SourceIKRot;
				this.A_PreviousRelevantAnklePos = this._SourceIKPos;
				this.A_LastAlignHeightDiff = this.C_Local_MidFootPosVsGroundHit.y;
				this.A_LastAlignHeightCompareValue = this.ScaleRef * 0.002f + this.ParentHub._Hips_StepHeightAdjustOffset;
			}

			// Token: 0x0600850A RID: 34058 RVA: 0x002EDE8C File Offset: 0x002EC08C
			private Vector3 Raycast_RefreshOrigin()
			{
				Vector3 vector = this.ParentHub.LastRootLocalPos;
				vector = this.RootSpaceToWorld(vector);
				this.lastRaycastingOrigin = vector;
				return vector;
			}

			// Token: 0x0600850B RID: 34059 RVA: 0x002EDEB8 File Offset: 0x002EC0B8
			private void Raycast_OriginToFoot()
			{
				Vector3 vector = this.Raycast_RefreshOrigin();
				Vector3 a = this.RootSpaceToWorld(this.AnkleH.LastKeyframeRootPos) - this.Owner.Up * this.C_AnkleToHeelWorldHeight - vector;
				float d = a.magnitude * 1.05f;
				a.Normalize();
				Vector3 end = vector + a * d;
				if (Physics.Linecast(vector, end, out this.legGroundHit, this.Owner.GroundMask, this.Owner.RaycastHitTrigger))
				{
					this.CaptureRaycastHitForLeg();
					return;
				}
				this.ankleAlignedOnGroundHitWorldPos = this.AnkleIK.srcPosition;
			}

			// Token: 0x0600850C RID: 34060 RVA: 0x002EDF64 File Offset: 0x002EC164
			private void Raycast_AlongBones()
			{
				this.Raycast_RefreshOrigin();
				if (this.DoRaycasting(this._AnimatorStartBonePos, this._AnimatorMidBonePos))
				{
					this.CaptureRaycastHitForLeg();
					return;
				}
				Vector3 rayEnd = this._AnimatorEndBonePos + (this._AnimatorEndBonePos - this._AnimatorMidBonePos) * 0.1f;
				if (this.DoRaycasting(this._AnimatorMidBonePos, rayEnd))
				{
					this.CaptureRaycastHitForLeg();
					return;
				}
				this.ankleAlignedOnGroundHitWorldPos = this.AnkleIK.srcPosition;
			}

			// Token: 0x0600850D RID: 34061 RVA: 0x002EDFE4 File Offset: 0x002EC1E4
			private void Raycast_StraightDown()
			{
				Vector3 lastKeyframeRootPos = this.AnkleH.LastKeyframeRootPos;
				Vector3 vector = this.ParentHub.LastRootLocalPos;
				float num;
				if (this.Owner.RaycastStartHeight == LegsAnimator.ERaycastStartHeight.FirstBone)
				{
					vector = this.BoneStart.position;
					num = this.IKProcessor.fullLength;
				}
				else
				{
					vector.x = lastKeyframeRootPos.x;
					vector.z = lastKeyframeRootPos.z;
					num = this.Owner.ScaleReference * (this.Owner.RaycastStartHeightMul / this.Root.lossyScale.y);
					if (this.Owner.RaycastStartHeight == LegsAnimator.ERaycastStartHeight.StaticScaleReference)
					{
						vector.y = num;
					}
					vector = this.RootSpaceToWorld(vector);
				}
				this.lastRaycastingOrigin = vector;
				Vector3 a = -this.Owner.Up;
				Vector3 a2 = vector + a * num;
				float d = this.ScaleRef * this.Owner.CastDistance;
				Vector3 vector2 = a2 + a * d;
				this.lastRaycastingEndPoint = vector2;
				if (this.DoRaycasting(vector, vector2))
				{
					this.CaptureRaycastHitForLeg();
					return;
				}
				this.ankleAlignedOnGroundHitWorldPos = this.AnkleIK.srcPosition;
			}

			// Token: 0x0600850E RID: 34062 RVA: 0x002EE108 File Offset: 0x002EC308
			internal bool DoRaycasting(Vector3 origin, Vector3 rayEnd)
			{
				bool flag;
				if (this.Owner.RaycastShape == LegsAnimator.ERaycastMode.Linecast)
				{
					flag = Physics.Linecast(origin, rayEnd, out this.legGroundHit, this.Owner.GroundMask, this.Owner.RaycastHitTrigger);
				}
				else
				{
					float num = this.Owner.ScaleReference * 0.065f * this.Owner.SpherecastResize;
					Vector3 vector = rayEnd - origin;
					float num2 = vector.magnitude - num;
					flag = Physics.SphereCast(origin, num, vector.normalized, out this.legGroundHit, num2 - num, this.Owner.GroundMask, this.Owner.RaycastHitTrigger);
					if (flag && this.Owner.SpherecastRealign > 0f)
					{
						Vector3 vector2 = this.ToRootLocalSpace(this.legGroundHit.point);
						vector2.x = Mathf.LerpUnclamped(vector2.x, this.AnkleH.LastKeyframeRootPos.x, this.Owner.SpherecastRealign);
						vector2.z = Mathf.LerpUnclamped(vector2.z, this.AnkleH.LastKeyframeRootPos.z, this.Owner.SpherecastRealign);
						this.legGroundHit.point = this.RootSpaceToWorld(vector2);
					}
				}
				return flag;
			}

			// Token: 0x0600850F RID: 34063 RVA: 0x002EE254 File Offset: 0x002EC454
			private void CaptureRaycastHitForLeg()
			{
				this.RaycastHitted = true;
				this.groundHitRootSpacePos = this.ToRootLocalSpace(this.legGroundHit.point);
				this.raycastSlopeAngle = Vector3.Angle(this.Owner.Up, this.legGroundHit.normal);
				if (this.raycastSlopeAngle > 45f)
				{
					RaycastHit raycastHit = this.legGroundHit;
					raycastHit.normal = Vector3.Slerp(this.legGroundHit.normal, this.Owner.Up, Mathf.InverseLerp(45f, 90f, this.raycastSlopeAngle) * 0.5f);
					this.legGroundHit = raycastHit;
				}
				this._Raycasting_CalculateBasis();
			}

			// Token: 0x06008510 RID: 34064 RVA: 0x002EE300 File Offset: 0x002EC500
			private void _Raycasting_CalculateBasis()
			{
				this.previousAnkleAlignedOnGroundHitWorldPos = this.ankleAlignedOnGroundHitWorldPos;
				this.ankleAlignedOnGroundHitWorldPos = this.GetAlignedOnGroundHitPos(this.groundHitRootSpacePos, this.legGroundHit.point, this.legGroundHit.normal);
				this.ankleAlignedOnGroundHitRootLocal = this.ToRootLocalSpace(this.ankleAlignedOnGroundHitWorldPos);
			}

			// Token: 0x06008511 RID: 34065 RVA: 0x002EE354 File Offset: 0x002EC554
			private Vector3 GetAlignedOnGroundHitPos(Vector3 rootSpaceHitPos, Vector3 worldHit, Vector3 normal)
			{
				Vector3 rootLocal = rootSpaceHitPos;
				rootLocal.y = this.ToRootLocalSpace(worldHit + normal * this.C_AnkleToHeelWorldHeight).y;
				return this.RootSpaceToWorld(rootLocal);
			}

			// Token: 0x06008512 RID: 34066 RVA: 0x002EE390 File Offset: 0x002EC590
			private Quaternion GetAlignedOnGroundHitRot(Quaternion sourceRotation, Vector3 normal)
			{
				return Quaternion.FromToRotation(sourceRotation * this.AnkleIK.up, normal) * sourceRotation;
			}

			// Token: 0x17000BF9 RID: 3065
			// (get) Token: 0x06008513 RID: 34067 RVA: 0x002EE3B0 File Offset: 0x002EC5B0
			// (set) Token: 0x06008514 RID: 34068 RVA: 0x002EE3B8 File Offset: 0x002EC5B8
			public Vector3 InitialPosInRootSpace { get; private set; }

			// Token: 0x06008515 RID: 34069 RVA: 0x002EE3C4 File Offset: 0x002EC5C4
			private void Stability_Init()
			{
				Vector3 initialPosInRootSpace = this.ToRootLocalSpace(this.BoneEnd.position);
				this.InitialPosInRootSpace = initialPosInRootSpace;
			}

			// Token: 0x17000BFA RID: 3066
			// (get) Token: 0x06008516 RID: 34070 RVA: 0x002EE3EC File Offset: 0x002EC5EC
			public List<LegsAnimator.Leg> Legs
			{
				get
				{
					return this.Owner.Legs;
				}
			}

			// Token: 0x06008517 RID: 34071 RVA: 0x002EE3FC File Offset: 0x002EC5FC
			public void DefineLegSide(LegsAnimator get, LegsAnimator.Leg knownOppositeLeg = null)
			{
				if (knownOppositeLeg == null || knownOppositeLeg.Side == LegsAnimator.ELegSide.Undefined)
				{
					if (this.BoneStart != null)
					{
						if (get.Util_OnLeftSide(this.BoneStart))
						{
							this.Side = LegsAnimator.ELegSide.Left;
							return;
						}
						this.Side = LegsAnimator.ELegSide.Right;
					}
					return;
				}
				if (knownOppositeLeg.Side == LegsAnimator.ELegSide.Left)
				{
					this.Side = LegsAnimator.ELegSide.Right;
					return;
				}
				this.Side = LegsAnimator.ELegSide.Left;
			}

			// Token: 0x06008518 RID: 34072 RVA: 0x002EE458 File Offset: 0x002EC658
			public void AssignOppositeLegIndex(int oppositeIndex)
			{
				if (oppositeIndex == this.OppositeLegIndex)
				{
					return;
				}
				if (this.Owner && this.Owner.Legs.ContainsIndex(oppositeIndex, true))
				{
					this.Owner.Legs[oppositeIndex].OppositeLegIndex = this.Owner.Leg_GetIndex(this);
				}
				this.OppositeLegIndex = oppositeIndex;
			}

			// Token: 0x06008519 RID: 34073 RVA: 0x002EE4BC File Offset: 0x002EC6BC
			public LegsAnimator.Leg GetOppositeLegReference(LegsAnimator legs)
			{
				if (this.OppositeLegIndex < 0)
				{
					return null;
				}
				if (!legs.Legs.ContainsIndex(this.OppositeLegIndex, true))
				{
					return null;
				}
				return legs.Legs[this.OppositeLegIndex];
			}

			// Token: 0x0600851A RID: 34074 RVA: 0x002EE4F0 File Offset: 0x002EC6F0
			public void RefreshLegAnkleToHeelAndFeetAndAxes(Transform baseT)
			{
				this.RefreshLegAnkleToHeelAndFeet(baseT);
				this.RefreshLegAnkleAxes(baseT);
			}

			// Token: 0x0600851B RID: 34075 RVA: 0x002EE500 File Offset: 0x002EC700
			public void RefreshLegAnkleToHeelAndFeet(Transform baseT)
			{
				if (this.BoneEnd == null)
				{
					return;
				}
				Vector3 position = this.BoneEnd.position;
				position.y = baseT.position.y;
				this.AnkleToHeel = this.BoneEnd.InverseTransformPoint(position);
				this.AnkleToFeetEnd = this.BoneEnd.InverseTransformPoint(position + baseT.forward * this.ScaleRef * 0.15f);
			}

			// Token: 0x0600851C RID: 34076 RVA: 0x002EE580 File Offset: 0x002EC780
			public void RefreshLegAnkleAxes(Transform baseT)
			{
				if (!this.BoneEnd)
				{
					return;
				}
				Quaternion rotation = baseT.rotation * Quaternion.Euler(0f, this.AnkleYawCorrection, 0f);
				this.AnkleForward = this.BoneEnd.InverseTransformDirection(rotation * Vector3.forward);
				this.AnkleUp = this.BoneEnd.InverseTransformDirection(rotation * Vector3.up);
				this.AnkleRight = this.BoneEnd.InverseTransformDirection(rotation * Vector3.right);
			}

			// Token: 0x0600851D RID: 34077 RVA: 0x002EE610 File Offset: 0x002EC810
			private void EnsureAxesNormalization()
			{
				this.AnkleRight.Normalize();
				this.AnkleUp.Normalize();
				this.AnkleForward.Normalize();
			}

			// Token: 0x04007D7A RID: 32122
			private LegsAnimator.Leg.GlueAttachement G_Attachement;

			// Token: 0x04007D7C RID: 32124
			public bool G_CustomForceAttach;

			// Token: 0x04007D7D RID: 32125
			public bool G_CustomForceNOTDetach;

			// Token: 0x04007D7E RID: 32126
			public bool G_CustomForceDetach;

			// Token: 0x04007D7F RID: 32127
			public bool G_CustomForceNOTAttach;

			// Token: 0x04007D80 RID: 32128
			private float lastFootForwardAngleDiffABS;

			// Token: 0x04007D81 RID: 32129
			private LegsAnimator.Leg.GlueAttachementHandler G_AttachementHandler;

			// Token: 0x04007D88 RID: 32136
			private Vector3 A_PreviousRelevantAnklePos;

			// Token: 0x04007D89 RID: 32137
			private Vector3 A_LastApppliedAlignPos;

			// Token: 0x04007D8A RID: 32138
			private Vector3 A_LastApppliedAlignPosLocal;

			// Token: 0x04007D8B RID: 32139
			private Vector3 A_PreIKPosForGluing;

			// Token: 0x04007D8C RID: 32140
			private Quaternion A_LastApppliedAlignRot;

			// Token: 0x04007D8D RID: 32141
			private Quaternion A_LastTargetAlignRot;

			// Token: 0x04007D8E RID: 32142
			private bool A_WasFullAlign;

			// Token: 0x04007D8F RID: 32143
			private float A_aligningBlendByGluing = 1f;

			// Token: 0x04007D90 RID: 32144
			private Vector3 A_LastElevation;

			// Token: 0x04007D91 RID: 32145
			private float A_LastElevateH;

			// Token: 0x04007D92 RID: 32146
			private float _sd_A_Elev;

			// Token: 0x04007D93 RID: 32147
			[NonSerialized]
			public float Adj_A_ElevateLerpSpeedStart = 8f;

			// Token: 0x04007D94 RID: 32148
			[NonSerialized]
			public float Adj_A_ElevateLerpSpeedAfter = 5f;

			// Token: 0x04007D95 RID: 32149
			[NonSerialized]
			public float Adj_A_ElevateSpeedupMargin = 0.014f;

			// Token: 0x04007D96 RID: 32150
			private float A_AligningFor;

			// Token: 0x04007D97 RID: 32151
			private Vector3 A_LastAlignRootSpacePos;

			// Token: 0x04007D98 RID: 32152
			private Vector3 A_LastSmoothTargetedPosLocal;

			// Token: 0x04007D99 RID: 32153
			private float A_LastSuddenSmoothYOffset;

			// Token: 0x04007D9A RID: 32154
			private float A_SuddenSmoothing;

			// Token: 0x04007D9B RID: 32155
			private float A_lastSuddenSmoothingDiff;

			// Token: 0x04007D9C RID: 32156
			private bool A_WasSmoothing;

			// Token: 0x04007D9D RID: 32157
			private bool A_WasAligningFrameBack;

			// Token: 0x04007D9E RID: 32158
			private Vector3 A_SmoothedIKPos;

			// Token: 0x04007D9F RID: 32159
			[NonSerialized]
			public bool G_InstantReglue;

			// Token: 0x04007DA1 RID: 32161
			private float _glueTargetBlend = 1f;

			// Token: 0x04007DA2 RID: 32162
			private float _gluingCulldown;

			// Token: 0x04007DA3 RID: 32163
			protected bool G_JustLanded;

			// Token: 0x04007DA4 RID: 32164
			[NonSerialized]
			public float ExtraGluingBlend = 1f;

			// Token: 0x04007DA5 RID: 32165
			private Vector3 _GlueLastAttachPosition;

			// Token: 0x04007DA6 RID: 32166
			private Vector3 _GlueLastAttachPositionRootLocal;

			// Token: 0x04007DA7 RID: 32167
			private Quaternion _GlueLastAttachRotation;

			// Token: 0x04007DA8 RID: 32168
			private Vector3 _GluePosition;

			// Token: 0x04007DA9 RID: 32169
			private Quaternion _GlueRotation;

			// Token: 0x04007DAA RID: 32170
			private Vector3 _G_LastPreGlueSourceLocalIKPos;

			// Token: 0x04007DAB RID: 32171
			private Vector3 _G_PreGlueSourceLocalIKPos;

			// Token: 0x04007DAC RID: 32172
			private Vector3 _G_sd_RefSwing = Vector3.zero;

			// Token: 0x04007DAE RID: 32174
			private bool _G_WasDisabled = true;

			// Token: 0x04007DAF RID: 32175
			[NonSerialized]
			public LegsAnimator.Leg.GlueReposeRequest G_RequestRepose;

			// Token: 0x04007DB0 RID: 32176
			private bool _G_WasGrounded = true;

			// Token: 0x04007DB1 RID: 32177
			private Vector3 _G_LasGroundedPosLocal;

			// Token: 0x04007DB2 RID: 32178
			private Quaternion _G_LasGroundedRotLocal;

			// Token: 0x04007DB3 RID: 32179
			private Vector3 G_GlueDragOffset = Vector3.zero;

			// Token: 0x04007DB4 RID: 32180
			private LegsAnimator.Leg.LegHelper _h_boneStart;

			// Token: 0x04007DB5 RID: 32181
			private LegsAnimator.Leg.LegHelper _h_boneMid;

			// Token: 0x04007DB6 RID: 32182
			private LegsAnimator.Leg.LegHelper _h_boneEnd;

			// Token: 0x04007DB7 RID: 32183
			private Vector3 C_AnkleToHeelRootSpace = Vector3.one;

			// Token: 0x04007DB8 RID: 32184
			private Vector3 C_LastHeelWorldPos;

			// Token: 0x04007DB9 RID: 32185
			private Vector3 C_LastHeelRootSpacePos;

			// Token: 0x04007DBC RID: 32188
			private Vector3 C_LastFootEndWorldPos;

			// Token: 0x04007DBD RID: 32189
			private Vector3 C_LastFootEndRootSpacePos;

			// Token: 0x04007DBF RID: 32191
			private Vector3 C_Local_AnkleToHeelRotated;

			// Token: 0x04007DC3 RID: 32195
			private float _C_DynamicYScale = 1f;

			// Token: 0x04007DC4 RID: 32196
			public LegsAnimator Owner;

			// Token: 0x04007DC6 RID: 32198
			[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
			public float LegBlendWeight = 1f;

			// Token: 0x04007DC7 RID: 32199
			internal float InternalModuleBlendWeight = 1f;

			// Token: 0x04007DC9 RID: 32201
			private float finalBoneBlend = 1f;

			// Token: 0x04007DCA RID: 32202
			[Tooltip("Make idle glue animation motion faster for this single leg")]
			public float LegMoveSpeedMultiplier = 1f;

			// Token: 0x04007DCB RID: 32203
			public float LegRaiseMultiplier = 1f;

			// Token: 0x04007DCC RID: 32204
			[Space(3f)]
			public float GlueThresholdMultiplier = 1f;

			// Token: 0x04007DCD RID: 32205
			public Vector2 GluePointOffset = Vector2.zero;

			// Token: 0x04007DCE RID: 32206
			[Range(0f, 1f)]
			[Space(3f)]
			public float LegStretchMultiplier = 1f;

			// Token: 0x04007DCF RID: 32207
			[Tooltip("Motion preset for the leg to be animated with different character than the other legs ('Idle Glue Motion' settings)")]
			public LegMotionSettingsPreset CustomLegAnimating;

			// Token: 0x04007DD0 RID: 32208
			[Range(-40f, 40f)]
			public float FootPitchOffset;

			// Token: 0x04007DD1 RID: 32209
			public Transform BoneStart;

			// Token: 0x04007DD2 RID: 32210
			public Transform BoneMid;

			// Token: 0x04007DD3 RID: 32211
			public Transform BoneEnd;

			// Token: 0x04007DD4 RID: 32212
			public LegsAnimator.ELegSide Side;

			// Token: 0x04007DD5 RID: 32213
			public int OppositeLegIndex = -1;

			// Token: 0x04007DD6 RID: 32214
			public LegsAnimator.ERaycastPrecision RaycastPrecision;

			// Token: 0x04007DD7 RID: 32215
			[Tooltip("(Experimental) If you want to animate in additional feet bone which in some cases can add nice animation feeling")]
			public bool UseFeet;

			// Token: 0x04007DD8 RID: 32216
			public Transform BoneFeet;

			// Token: 0x04007DD9 RID: 32217
			[Tooltip("Defining how quick heel should get up if leg gets stretched (change max stretching param under IK tab to be lower value that 1.1)")]
			[Range(0f, 1f)]
			public float FeetSensitivity = 0.5f;

			// Token: 0x04007DDC RID: 32220
			private bool hasOppositeleg;

			// Token: 0x04007DDD RID: 32221
			private LegsAnimator.LegStepAnimatingParameters targetLegAnimating;

			// Token: 0x04007DDF RID: 32223
			[Tooltip("Apply IK hint inversion, in case leg is bending in wrong direction.")]
			public bool InverseHint;

			// Token: 0x04007DE0 RID: 32224
			public Vector3 AnkleToHeel = Vector3.zero;

			// Token: 0x04007DE1 RID: 32225
			public Vector3 AnkleToFeetEnd = Vector3.zero;

			// Token: 0x04007DE2 RID: 32226
			public Vector3 AnkleRight = Vector3.right;

			// Token: 0x04007DE3 RID: 32227
			public Vector3 AnkleUp = Vector3.up;

			// Token: 0x04007DE4 RID: 32228
			public Vector3 AnkleForward = Vector3.forward;

			// Token: 0x04007DE5 RID: 32229
			[Range(0f, 1.001f)]
			public float FootMiddlePosition = 0.5f;

			// Token: 0x04007DE6 RID: 32230
			[Space(5f)]
			[global::FPD_Suffix(-45f, 45f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMax, "°", true, 0)]
			public float AnkleYawCorrection;

			// Token: 0x04007DE7 RID: 32231
			private bool _StepSent = true;

			// Token: 0x04007DE8 RID: 32232
			private float _StepSentAt = -100f;

			// Token: 0x04007DE9 RID: 32233
			private float _RaiseSentAt = -100f;

			// Token: 0x04007DEA RID: 32234
			private bool _OppositeLegStepped = true;

			// Token: 0x04007DEB RID: 32235
			private float _ToConfirmStepEvent;

			// Token: 0x04007DED RID: 32237
			private Vector3 _SourceIKPosUnchangedY;

			// Token: 0x04007DEE RID: 32238
			private Vector3 _SourceIKPos;

			// Token: 0x04007DEF RID: 32239
			public Vector3 _FinalIKPos;

			// Token: 0x04007DF0 RID: 32240
			private Quaternion _SourceIKRot;

			// Token: 0x04007DF1 RID: 32241
			private Quaternion _FinalIKRot;

			// Token: 0x04007DF2 RID: 32242
			private bool customOverwritingIKPos;

			// Token: 0x04007DF3 RID: 32243
			private Vector3 customOverwritePos = Vector3.zero;

			// Token: 0x04007DF4 RID: 32244
			private bool customOverwritingIKRot;

			// Token: 0x04007DF5 RID: 32245
			private Quaternion customOverwriteRot = Quaternion.identity;

			// Token: 0x04007DFD RID: 32253
			private bool _wasFixedCalibrateAnimationCaptured;

			// Token: 0x04007E01 RID: 32257
			private bool _wasGrounded = true;

			// Token: 0x04007E02 RID: 32258
			private Vector3 _ungroundLocalIKCache;

			// Token: 0x04007E03 RID: 32259
			private bool _overwrittenSourceIKPos;

			// Token: 0x04007E05 RID: 32261
			public RaycastHit legGroundHit;

			// Token: 0x04007E06 RID: 32262
			public RaycastHit lastGroundHitWithTarget;

			// Token: 0x04007E0A RID: 32266
			private Vector3 previousAnkleAlignedOnGroundHitWorldPos;

			// Token: 0x04007E0C RID: 32268
			private Vector3 ankleAlignedOnGroundHitRootLocal;

			// Token: 0x04007E0D RID: 32269
			private Quaternion ankleAlignedOnGroundHitRotation;

			// Token: 0x04007E0E RID: 32270
			private RaycastHit replacementHit;

			// Token: 0x04007E10 RID: 32272
			private bool _UsingEmptyRaycast;

			// Token: 0x04007E11 RID: 32273
			private bool _UsingCustomRaycast;

			// Token: 0x04007E12 RID: 32274
			private bool _disableSourceRaycast;

			// Token: 0x04007E13 RID: 32275
			private float _CustomRaycastBlendIn;

			// Token: 0x04007E14 RID: 32276
			private RaycastHit _CustomRaycastHit;

			// Token: 0x04007E15 RID: 32277
			private Vector3 _PreviousCustomRaycastingStartIKPos;

			// Token: 0x04007E16 RID: 32278
			private Vector3 _PreviousCustomRaycastingIKPos;

			// Token: 0x04007E18 RID: 32280
			private bool _noRaycast_skipFeetCalcs;

			// Token: 0x020016A6 RID: 5798
			private struct GlueAttachement
			{
				// Token: 0x17000BFB RID: 3067
				// (get) Token: 0x0600851F RID: 34079 RVA: 0x002EE7BC File Offset: 0x002EC9BC
				// (set) Token: 0x06008520 RID: 34080 RVA: 0x002EE7C4 File Offset: 0x002EC9C4
				public bool NoTransform { readonly get; private set; }

				// Token: 0x06008521 RID: 34081 RVA: 0x002EE7D0 File Offset: 0x002EC9D0
				public GlueAttachement(LegsAnimator.Leg leg, RaycastHit legGroundHit)
				{
					this.AttachHit = legGroundHit;
					this.AttachedTo = legGroundHit.transform;
					if (legGroundHit.transform == null)
					{
						this.NoTransform = true;
						this.PosInAttachementLocal = legGroundHit.point;
						this.NormalInAttachementLocal = legGroundHit.normal;
						this.RotInAttachementLocal = leg._PreviousFinalIKRot;
						return;
					}
					this.NoTransform = false;
					this.PosInAttachementLocal = legGroundHit.transform.InverseTransformPoint(legGroundHit.point);
					this.NormalInAttachementLocal = legGroundHit.transform.InverseTransformDirection(legGroundHit.normal);
					if (!leg.Owner.AnimateFeet)
					{
						this.RotInAttachementLocal = Quaternion.identity;
						return;
					}
					this.RotInAttachementLocal = this.AttachedTo.rotation.QToLocal(leg.GetAlignedOnGroundHitRot(leg._SourceIKRot, legGroundHit.normal));
				}

				// Token: 0x06008522 RID: 34082 RVA: 0x002EE8AC File Offset: 0x002ECAAC
				internal Vector3 GetRelevantAlignedHitPoint(LegsAnimator.Leg leg)
				{
					Vector3 relevantHitPoint = this.GetRelevantHitPoint();
					return leg.GetAlignedOnGroundHitPos(leg.ToRootLocalSpace(relevantHitPoint), relevantHitPoint, this.GetRelevantNormal());
				}

				// Token: 0x06008523 RID: 34083 RVA: 0x002EE8D4 File Offset: 0x002ECAD4
				internal Vector3 GetRelevantHitPoint()
				{
					if (this.NoTransform || this.AttachedTo == null)
					{
						return this.PosInAttachementLocal;
					}
					return this.AttachedTo.TransformPoint(this.PosInAttachementLocal);
				}

				// Token: 0x06008524 RID: 34084 RVA: 0x002EE904 File Offset: 0x002ECB04
				internal Vector3 GetRelevantNormal()
				{
					if (this.NoTransform)
					{
						return this.NormalInAttachementLocal;
					}
					return this.AttachedTo.TransformDirection(this.NormalInAttachementLocal);
				}

				// Token: 0x06008525 RID: 34085 RVA: 0x002EE928 File Offset: 0x002ECB28
				internal Quaternion GetRelevantAttachementRotation()
				{
					if (this.NoTransform)
					{
						return this.RotInAttachementLocal;
					}
					return this.AttachedTo.rotation.QToWorld(this.RotInAttachementLocal);
				}

				// Token: 0x06008526 RID: 34086 RVA: 0x002EE950 File Offset: 0x002ECB50
				internal void OverwritePosition(Vector3 legAnimPos)
				{
					if (this.AttachedTo == null)
					{
						this.PosInAttachementLocal = legAnimPos;
						return;
					}
					this.PosInAttachementLocal = this.AttachedTo.transform.InverseTransformPoint(legAnimPos);
				}

				// Token: 0x04007E1A RID: 32282
				public RaycastHit AttachHit;

				// Token: 0x04007E1B RID: 32283
				public Transform AttachedTo;

				// Token: 0x04007E1C RID: 32284
				public Vector3 PosInAttachementLocal;

				// Token: 0x04007E1D RID: 32285
				public Vector3 NormalInAttachementLocal;

				// Token: 0x04007E1E RID: 32286
				public Quaternion RotInAttachementLocal;
			}

			// Token: 0x020016A7 RID: 5799
			private class GlueAttachementHandler
			{
				// Token: 0x17000BFC RID: 3068
				// (get) Token: 0x06008527 RID: 34087 RVA: 0x002EE980 File Offset: 0x002ECB80
				// (set) Token: 0x06008528 RID: 34088 RVA: 0x002EE988 File Offset: 0x002ECB88
				public LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation legMoveAnimation { get; private set; }

				// Token: 0x17000BFD RID: 3069
				// (get) Token: 0x06008529 RID: 34089 RVA: 0x002EE994 File Offset: 0x002ECB94
				private LegsAnimator.Leg leg
				{
					get
					{
						return this.ParentLeg;
					}
				}

				// Token: 0x17000BFE RID: 3070
				// (get) Token: 0x0600852A RID: 34090 RVA: 0x002EE99C File Offset: 0x002ECB9C
				// (set) Token: 0x0600852B RID: 34091 RVA: 0x002EE9A4 File Offset: 0x002ECBA4
				public float glueAnimationBlend { get; private set; }

				// Token: 0x17000BFF RID: 3071
				// (get) Token: 0x0600852C RID: 34092 RVA: 0x002EE9B0 File Offset: 0x002ECBB0
				public float attachTransitionProgress
				{
					get
					{
						return this.legMoveAnimation.transitionProgress;
					}
				}

				// Token: 0x17000C00 RID: 3072
				// (get) Token: 0x0600852D RID: 34093 RVA: 0x002EE9C0 File Offset: 0x002ECBC0
				public float attachTransitionProgressLastFrame
				{
					get
					{
						return this.legMoveAnimation.transitionProgressLastFrame;
					}
				}

				// Token: 0x17000C01 RID: 3073
				// (get) Token: 0x0600852E RID: 34094 RVA: 0x002EE9D0 File Offset: 0x002ECBD0
				public float legMoveDistanceFactor
				{
					get
					{
						return this.legMoveAnimation.legMoveDistanceFactor;
					}
				}

				// Token: 0x17000C02 RID: 3074
				// (get) Token: 0x0600852F RID: 34095 RVA: 0x002EE9E0 File Offset: 0x002ECBE0
				// (set) Token: 0x06008530 RID: 34096 RVA: 0x002EE9E8 File Offset: 0x002ECBE8
				public LegsAnimator.EGlueMode lasGlueModeOnAttaching { get; private set; }

				// Token: 0x06008531 RID: 34097 RVA: 0x002EE9F4 File Offset: 0x002ECBF4
				public GlueAttachementHandler(LegsAnimator.Leg leg)
				{
					this.ParentLeg = leg;
					this.Owner = leg.Owner;
					this.legMoveAnimation = new LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation(this);
					this.lasGlueModeOnAttaching = this.Owner._glueModeExecuted;
					this.Reset(true);
				}

				// Token: 0x06008532 RID: 34098 RVA: 0x002EEA54 File Offset: 0x002ECC54
				public void Reset(bool initializing)
				{
					this.glueAnimationBlend = 0f;
					this._sd_glueAnimationBlend = 0f;
					if (initializing)
					{
						this.lastGluePosition = this.leg.BoneEnd.position;
						this.lastGlueRotation = this.leg.BoneEnd.rotation;
					}
					this.legMoveAnimation.Reset();
				}

				// Token: 0x06008533 RID: 34099 RVA: 0x002EEAB4 File Offset: 0x002ECCB4
				public void SheduleInstantTransition()
				{
					this._instantTransition = true;
					this.legMoveAnimation.ScheduleInstantTransition();
				}

				// Token: 0x06008534 RID: 34100 RVA: 0x002EEAC8 File Offset: 0x002ECCC8
				public void TransitionToGlueAnimation()
				{
					this.legMoveAnimation.DoAttaching(true);
					this.ChangeGlueAnimationBlendTo(1f, this.Owner.GlueFadeInSpeed);
				}

				// Token: 0x06008535 RID: 34101 RVA: 0x002EEAEC File Offset: 0x002ECCEC
				public void TransitionToDisableGlueAnimation()
				{
					this.legMoveAnimation.DoAttaching(false);
					this.ChangeGlueAnimationBlendTo(0f, this.Owner.GlueFadeOutSpeed);
				}

				// Token: 0x06008536 RID: 34102 RVA: 0x002EEB10 File Offset: 0x002ECD10
				public Vector3 GetGluePosition()
				{
					if (this.glueAnimationBlend > 0.9995f)
					{
						this.lastGluePosition = this.legMoveAnimation.GetTargetPosition();
					}
					else if (this.glueAnimationBlend < 0.0001f)
					{
						this.lastGluePosition = this.leg.A_PreIKPosForGluing;
					}
					else
					{
						this.lastGluePosition = Vector3.LerpUnclamped(this.leg.A_PreIKPosForGluing, this.legMoveAnimation.GetTargetPosition(), this.glueAnimationBlend);
					}
					return this.lastGluePosition;
				}

				// Token: 0x06008537 RID: 34103 RVA: 0x002EEB8C File Offset: 0x002ECD8C
				public Quaternion GetGlueRotation()
				{
					if (this.glueAnimationBlend > 0.999f)
					{
						this.lastGlueRotation = this.legMoveAnimation.GetTargetRotation();
					}
					else if (this.glueAnimationBlend < 0f)
					{
						this.lastGlueRotation = this.leg._FinalIKRot;
					}
					else
					{
						this.lastGlueRotation = Quaternion.LerpUnclamped(this.leg._FinalIKRot, this.legMoveAnimation.GetTargetRotation(), this.glueAnimationBlend);
					}
					return this.lastGlueRotation;
				}

				// Token: 0x06008538 RID: 34104 RVA: 0x002EEC08 File Offset: 0x002ECE08
				public void UpdateTransitioning(bool attaching)
				{
					this.legMoveAnimation.UpdateAnimation();
				}

				// Token: 0x06008539 RID: 34105 RVA: 0x002EEC18 File Offset: 0x002ECE18
				public void PostUpdate()
				{
					this.legMoveAnimation.PostUpdate();
				}

				// Token: 0x0600853A RID: 34106 RVA: 0x002EEC28 File Offset: 0x002ECE28
				internal void OnLegRequireRepose()
				{
					this.legMoveAnimation.RequireRepose();
				}

				// Token: 0x0600853B RID: 34107 RVA: 0x002EEC38 File Offset: 0x002ECE38
				private void ChangeGlueAnimationBlendTo(float target, float speed)
				{
					if (this.Owner.GroundedTime < 0f)
					{
						speed = 0.99f;
					}
					if (this._instantTransition && target > 0f)
					{
						this.glueAnimationBlend = target;
						this._instantTransition = false;
						return;
					}
					if (speed >= 1f)
					{
						this.glueAnimationBlend = target;
						return;
					}
					if (this.leg.G_JustLanded)
					{
						this.glueAnimationBlend = Mathf.MoveTowards(this.glueAnimationBlend, target, this.Owner.DeltaTime * 3f);
					}
					this.glueAnimationBlend = Mathf.SmoothDamp(this.glueAnimationBlend, target, ref this._sd_glueAnimationBlend, Mathf.LerpUnclamped(0.2f, 0.005f, speed), 100000f, this.Owner.DeltaTime);
					if (float.IsNaN(this._sd_glueAnimationBlend))
					{
						this._sd_glueAnimationBlend = 0f;
					}
				}

				// Token: 0x04007E21 RID: 32289
				private LegsAnimator Owner;

				// Token: 0x04007E22 RID: 32290
				private LegsAnimator.Leg ParentLeg;

				// Token: 0x04007E24 RID: 32292
				private float _sd_glueAnimationBlend;

				// Token: 0x04007E26 RID: 32294
				private bool _instantTransition;

				// Token: 0x04007E27 RID: 32295
				private Vector3 lastGluePosition = Vector3.zero;

				// Token: 0x04007E28 RID: 32296
				private Quaternion lastGlueRotation = Quaternion.identity;

				// Token: 0x020016A8 RID: 5800
				public class LegTransitionAnimation
				{
					// Token: 0x17000C03 RID: 3075
					// (get) Token: 0x0600853C RID: 34108 RVA: 0x002EED10 File Offset: 0x002ECF10
					private LegsAnimator Owner
					{
						get
						{
							return this.handler.Owner;
						}
					}

					// Token: 0x17000C04 RID: 3076
					// (get) Token: 0x0600853D RID: 34109 RVA: 0x002EED20 File Offset: 0x002ECF20
					private LegsAnimator.Leg leg
					{
						get
						{
							return this.handler.leg;
						}
					}

					// Token: 0x17000C05 RID: 3077
					// (get) Token: 0x0600853E RID: 34110 RVA: 0x002EED30 File Offset: 0x002ECF30
					// (set) Token: 0x0600853F RID: 34111 RVA: 0x002EED38 File Offset: 0x002ECF38
					public bool duringLegAdjustMovement { get; private set; }

					// Token: 0x17000C06 RID: 3078
					// (get) Token: 0x06008540 RID: 34112 RVA: 0x002EED44 File Offset: 0x002ECF44
					// (set) Token: 0x06008541 RID: 34113 RVA: 0x002EED4C File Offset: 0x002ECF4C
					public bool wasAttaching { get; private set; }

					// Token: 0x17000C07 RID: 3079
					// (get) Token: 0x06008542 RID: 34114 RVA: 0x002EED58 File Offset: 0x002ECF58
					// (set) Token: 0x06008543 RID: 34115 RVA: 0x002EED60 File Offset: 0x002ECF60
					public bool attached { get; private set; }

					// Token: 0x17000C08 RID: 3080
					// (get) Token: 0x06008544 RID: 34116 RVA: 0x002EED6C File Offset: 0x002ECF6C
					// (set) Token: 0x06008545 RID: 34117 RVA: 0x002EED74 File Offset: 0x002ECF74
					public float transitionProgress { get; private set; }

					// Token: 0x17000C09 RID: 3081
					// (get) Token: 0x06008546 RID: 34118 RVA: 0x002EED80 File Offset: 0x002ECF80
					// (set) Token: 0x06008547 RID: 34119 RVA: 0x002EED88 File Offset: 0x002ECF88
					public float lastAttachCompleteTime { get; private set; }

					// Token: 0x17000C0A RID: 3082
					// (get) Token: 0x06008548 RID: 34120 RVA: 0x002EED94 File Offset: 0x002ECF94
					// (set) Token: 0x06008549 RID: 34121 RVA: 0x002EED9C File Offset: 0x002ECF9C
					public float transitionProgressLastFrame { get; private set; }

					// Token: 0x17000C0B RID: 3083
					// (get) Token: 0x0600854A RID: 34122 RVA: 0x002EEDA8 File Offset: 0x002ECFA8
					public LegsAnimator.EGlueMode LastAnimationGlueMode
					{
						get
						{
							if (this.animationMoveType != LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation)
							{
								return LegsAnimator.EGlueMode.Idle;
							}
							return LegsAnimator.EGlueMode.Moving;
						}
					}

					// Token: 0x0600854B RID: 34123 RVA: 0x002EEDB8 File Offset: 0x002ECFB8
					public LegTransitionAnimation(LegsAnimator.Leg.GlueAttachementHandler glueTransitionHelper)
					{
						this.handler = glueTransitionHelper;
						this.Reset();
					}

					// Token: 0x0600854C RID: 34124 RVA: 0x002EEDE4 File Offset: 0x002ECFE4
					public void Reset()
					{
						this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation;
						this.transitionProgress = 0f;
						this.transitionProgressLastFrame = 0f;
						this.baseRotationOnStepUp = this.Owner.BaseTransform.rotation;
						this.duringLegAdjustMovement = false;
						this.wasAttaching = false;
						this.attached = false;
						this._legSpherizeLocalVector = Vector3.zero;
						this.ReInitialize();
					}

					// Token: 0x0600854D RID: 34125 RVA: 0x002EEE4C File Offset: 0x002ED04C
					public void ReInitialize()
					{
						this.lastAppliedGluePosition = this.leg._SourceIKPos;
						this.lastAppliedGlueRotation = this.leg._SourceIKRot;
						this.previousPositionWorld = this.leg._SourceIKPos;
						this.previousRotationWorld = this.leg._SourceIKRot;
						this.previousPositionLocal = this.leg.ToRootLocalSpace(this.leg._SourceIKPos);
					}

					// Token: 0x0600854E RID: 34126 RVA: 0x002EEEBC File Offset: 0x002ED0BC
					internal void ScheduleInstantTransition()
					{
						this._instantTransition = true;
					}

					// Token: 0x0600854F RID: 34127 RVA: 0x002EEEC8 File Offset: 0x002ED0C8
					internal void DoAttaching(bool canAttach)
					{
						if (canAttach != this.wasAttaching)
						{
							this.wasAttaching = canAttach;
							if (canAttach)
							{
								this.OnChangeTargetPosition();
							}
							else
							{
								this.attached = false;
								if (this.transitionProgress != 0f)
								{
									this.OnChangeTargetPosition();
								}
							}
						}
						if (this.duringLegAdjustMovement && this.transitionProgress >= 1f)
						{
							this.duringLegAdjustMovement = false;
						}
					}

					// Token: 0x06008550 RID: 34128 RVA: 0x002EEF28 File Offset: 0x002ED128
					internal Vector3 EnsureAnkleNotOverlappingGroundLevel(Vector3 legAnimPos)
					{
						if (this.leg.A_PreWasAligning && this.leg.A_WasAligningFrameBack)
						{
							Vector3 vector = this.Owner.ToRootLocalSpace(legAnimPos);
							Vector3 vector2;
							if (this.Owner.SmoothSuddenSteps < 0.0001f)
							{
								vector2 = this.leg.ankleAlignedOnGroundHitRootLocal;
							}
							else
							{
								vector2 = (this.leg.A_WasSmoothing ? this.leg.A_LastSmoothTargetedPosLocal : this.leg.ankleAlignedOnGroundHitRootLocal);
							}
							if (vector.y < vector2.y)
							{
								vector.y = vector2.y;
								legAnimPos = this.Owner.RootToWorldSpace(vector);
							}
						}
						return legAnimPos;
					}

					// Token: 0x06008551 RID: 34129 RVA: 0x002EEFD0 File Offset: 0x002ED1D0
					public Vector3 CalculateAnimatedLegPosition(Vector3 a, Vector3 b)
					{
						LegsAnimator.LegStepAnimatingParameters legAnimatingSettings = this.leg.LegAnimatingSettings;
						Vector3 vector = Vector3.LerpUnclamped(a, b, legAnimatingSettings.MoveToGoalCurve.Evaluate(this.transitionProgress));
						if (legAnimatingSettings.SpherizeTrack.length > 1)
						{
							float num = legAnimatingSettings.SpherizeTrack.Evaluate(this.transitionProgress) * legAnimatingSettings.SpherizePower * this.Owner.BaseTransform.lossyScale.x;
							vector += this.leg.RootSpaceToWorldVec(this._legSpherizeLocalVector * (num * 12f));
						}
						if (this.Owner.AnimateFeet)
						{
							this.LegAdjustementFootAngleOffset = legAnimatingSettings.FootRotationCurve.Evaluate(this.transitionProgress) * 90f * Mathf.Min(0.5f, this.legMoveDistanceFactor * 1.1f);
							this.LegAdjustementFootAngleOffset /= this.lastSpeedup;
						}
						float num2 = this.Owner.ScaleReferenceNoScale * 0.75f;
						float num3 = Mathf.Lerp(legAnimatingSettings.MinFootRaise, legAnimatingSettings.MaxFootRaise, this.legMoveDistanceFactor);
						num3 *= num2;
						this.LegAdjustementYOffset = num3 * legAnimatingSettings.RaiseYAxisCurve.Evaluate(this.transitionProgress);
						this._wasAnimatingLeg = true;
						return vector;
					}

					// Token: 0x06008552 RID: 34130 RVA: 0x002EF108 File Offset: 0x002ED308
					internal Vector3 GetTargetPosition()
					{
						float glueAnimationBlend = this.handler.glueAnimationBlend;
						if (this.animationMoveType == LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation)
						{
							if (glueAnimationBlend < 0.0001f)
							{
								return this.Owner.RootToWorldSpace(this.previousPositionLocal);
							}
							Vector3 vector = this.Owner.RootToWorldSpace(this.previousPositionLocal);
							if (this.transitionProgress < 0.0001f)
							{
								return vector;
							}
							Vector3 vector2;
							if (this.attached)
							{
								if (glueAnimationBlend > 0.9995f)
								{
									vector2 = this.leg._GlueLastAttachPosition;
								}
								else if (this.leg.Owner.OnlyLocalAnimation)
								{
									vector2 = this.leg.RootSpaceToWorld(this.leg._GlueLastAttachPositionRootLocal);
								}
								else
								{
									vector2 = Vector3.LerpUnclamped(this.leg.RootSpaceToWorld(this.leg._GlueLastAttachPositionRootLocal), this.leg._GlueLastAttachPosition, glueAnimationBlend);
								}
							}
							else
							{
								vector2 = this.leg.ankleAlignedOnGroundHitWorldPos;
							}
							if (this.transitionProgress > 0.9995f)
							{
								return vector2;
							}
							return Vector3.LerpUnclamped(vector, vector2, this.transitionProgress);
						}
						else
						{
							Vector3 vector3;
							if (this.leg.Owner.OnlyLocalAnimation)
							{
								vector3 = this.Owner.RootToWorldSpace(this.previousPositionLocal);
								if (this.transitionProgress < 0.0001f)
								{
									return vector3;
								}
							}
							else
							{
								vector3 = this.previousPositionWorld;
								if (this.transitionProgress < 0.0001f)
								{
									return vector3;
								}
								vector3 = Vector3.LerpUnclamped(this.previousPositionWorld, this.Owner.RootToWorldSpace(this.previousPositionLocal), this.transitionProgress);
							}
							Vector3 vector4;
							if (this.transitionProgress > 0.9995f)
							{
								vector4 = this.leg._GlueLastAttachPosition;
							}
							else
							{
								vector4 = this.CalculateAnimatedLegPosition(vector3, this.leg.ankleAlignedOnGroundHitWorldPos);
							}
							if (this.transitionProgress >= 1f)
							{
								return vector4;
							}
							float num = 1f - this.transitionProgress;
							return Vector3.LerpUnclamped(vector3, vector4, 1f - num * num);
						}
					}

					// Token: 0x06008553 RID: 34131 RVA: 0x002EF2D4 File Offset: 0x002ED4D4
					internal void RequireRepose()
					{
						if (this.attached)
						{
							this.attached = false;
							this.OnChangeTargetPosition();
						}
					}

					// Token: 0x06008554 RID: 34132 RVA: 0x002EF2EC File Offset: 0x002ED4EC
					internal Quaternion GetTargetRotation()
					{
						Quaternion quaternion = this.previousRotationWorld;
						if (this.transitionProgress < 0.001f)
						{
							return quaternion;
						}
						Quaternion quaternion2;
						if (this.attached)
						{
							quaternion2 = this.leg._GlueLastAttachRotation;
						}
						else
						{
							quaternion2 = this.leg.ankleAlignedOnGroundHitRotation;
						}
						Quaternion result;
						if (this.transitionProgress > 0.9995f)
						{
							result = quaternion2;
						}
						else
						{
							result = Quaternion.LerpUnclamped(quaternion, quaternion2, this.transitionProgress);
						}
						return result;
					}

					// Token: 0x06008555 RID: 34133 RVA: 0x002EF354 File Offset: 0x002ED554
					internal void OnChangeTargetPosition()
					{
						this.handler.lasGlueModeOnAttaching = this.Owner._glueModeExecuted;
						this.baseRotationOnStepUp = this.Owner.BaseTransform.rotation;
						if (this.handler.glueAnimationBlend < 0.2f)
						{
							this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation;
						}
						else if (this.handler.lasGlueModeOnAttaching == LegsAnimator.EGlueMode.Moving)
						{
							this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation;
						}
						else if (this.animationMoveType == LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromLastAttachement)
						{
							this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromLastAttachement;
						}
						else if (this.handler.glueAnimationBlend > 0.75f)
						{
							if (this.transitionProgress < 0.1f || this.transitionProgress > 0.9f)
							{
								this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromLastAttachement;
							}
							else
							{
								this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation;
							}
						}
						else
						{
							this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation;
						}
						if (this.leg.Owner.OnlyLocalAnimation)
						{
							this.previousPositionWorld = this.leg.RootSpaceToWorld(this.lastAppliedGluePositionLocal);
						}
						else
						{
							this.previousPositionWorld = this.lastAppliedGluePosition;
						}
						this.previousRotationWorld = this.lastAppliedGlueRotation;
						this.previousPositionLocal = this.Owner.ToRootLocalSpace(this.previousPositionWorld);
						if (this.animationMoveType != LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromLastAttachement)
						{
							this.duringLegAdjustMovement = false;
							this.transitionProgress = 0f;
							return;
						}
						if (this.transitionProgress <= 0.1f || this.transitionProgress >= 0.9f)
						{
							this.transitionProgress = 0f;
						}
						Vector3 b = this.previousPositionWorld;
						Vector3 vector = this.leg.ankleAlignedOnGroundHitWorldPos - b;
						float magnitude = vector.magnitude;
						this.legMoveDistanceFactor = magnitude / (this.Owner.ScaleReference * 0.6f);
						this.legMoveDistanceFactor = Mathf.Clamp(this.legMoveDistanceFactor, 0.05f, 1f);
						Vector3 vector2 = vector.normalized;
						vector2 = Vector3.ProjectOnPlane(vector2, this.Owner.Up);
						vector2.Normalize();
						this.leg.SendRaiseEvent(magnitude);
						if (this.legMoveDistanceFactor > 0.0401f)
						{
							this._legMoveDurMul = Mathf.Lerp(1.55f, 0.85f, this.legMoveDistanceFactor * 2f);
							Vector3 worldDir = Vector3.Cross(vector2, this.Owner.Up);
							worldDir.Normalize();
							this._legSpherizeLocalVector = this.leg.ToRootLocalSpaceDir(worldDir) * this.Owner.ScaleReferenceNoScale * -0.03f;
							this.duringLegAdjustMovement = true;
							return;
						}
						this.animationMoveType = LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromAnimation;
						this._legSpherizeLocalVector = Vector3.zero;
						this.duringLegAdjustMovement = false;
					}

					// Token: 0x06008556 RID: 34134 RVA: 0x002EF5CC File Offset: 0x002ED7CC
					public void UpdateAnimation()
					{
						float num = this.Owner.JustGrounded ? 0.2f : 1f;
						float num2 = this.Owner.JustGrounded ? 5f : 1f;
						this.transitionProgressLastFrame = this.transitionProgress;
						if (this._instantTransition)
						{
							this._instantTransition = false;
							this.transitionProgress = 1f;
							this.lastAttachCompleteTime = Time.time;
						}
						if (!this.Owner.IsGrounded)
						{
							return;
						}
						if (this.animationMoveType == LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType.FromLastAttachement)
						{
							float num3 = 1f / (this.leg.LegAnimatingSettings.StepMoveDuration * 0.8f);
							float num4 = 1f;
							this.lastSpeedup = 1f;
							if (this.leg.LegAnimatingSettings.AllowSpeedups > 0f)
							{
								if (this.leg.hasOppositeleg)
								{
									LegsAnimator.Leg oppositeLeg = this.leg.GetOppositeLeg();
									Vector3 targetPos = oppositeLeg._PreviousFinalIKPos;
									if (this.leg.Owner.OnlyLocalAnimation)
									{
										targetPos = this.leg.RootSpaceToWorld(oppositeLeg._PreviousFinalIKPosRootLocal);
									}
									float stretchValue = oppositeLeg.IKProcessor.GetStretchValue(targetPos);
									if (stretchValue > this.leg.LegStretchLimit * 0.95f)
									{
										float num5 = (stretchValue - this.leg.LegStretchLimit * 0.95f) * 2f;
										if (num5 < 0f)
										{
											num5 = 0f;
										}
										num4 += num5;
									}
									if (!oppositeLeg._UsingCustomRaycast && oppositeLeg.G_AttachementHandler.legMoveAnimation.attached)
									{
										float magnitude = (this.leg.RootSpaceToWorld(oppositeLeg.AnkleH.LastKeyframeRootPos) - oppositeLeg.G_Attachement.GetRelevantHitPoint()).magnitude;
										float num6 = this.Owner.ScaleReference * 0.4f;
										if (magnitude > num6)
										{
											float num7 = magnitude - num6;
											num4 += num7 / num6 * 2f;
										}
									}
								}
								if (this.leg.LegAnimatingSettings.AllowSpeedups > 0.25f)
								{
									float num8 = Quaternion.Angle(this.baseRotationOnStepUp, this.Owner.BaseTransform.rotation);
									if (num8 > 12f)
									{
										float num9 = Mathf.InverseLerp(30f, 135f, num8);
										num9 = Mathf.LerpUnclamped(0.5f, 2f, num9) * (0.4f + this.leg.LegAnimatingSettings.AllowSpeedups * 0.6f);
										this.transitionProgress += this.Owner.DeltaTime * num9 * num2;
									}
								}
								num4 = Mathf.LerpUnclamped(1f, num4, this.leg.LegAnimatingSettings.AllowSpeedups);
							}
							this.lastSpeedup = num4;
							this.transitionProgress = Mathf.MoveTowards(this.transitionProgress, 1f, num3 * num4 * this._legMoveDurMul * this.leg.LegMoveSpeedMultiplier * this.Owner.DeltaTime * num2);
							if (this.transitionProgress > 0.9995f && this.duringLegAdjustMovement)
							{
								this.TriggerAttach();
							}
							return;
						}
						if (this.transitionProgress > 0.9995f && this.handler.glueAnimationBlend > 0.95f)
						{
							this.TriggerAttach();
							return;
						}
						this.transitionProgress = Mathf.SmoothDamp(this.transitionProgress, 1.001f, ref this.sd_trProgress, (0.01f + Mathf.LerpUnclamped(0.225f, 0.01f, this.wasAttaching ? this.Owner.GlueFadeInSpeed : this.Owner.GlueFadeOutSpeed)) * num, 10000000f, this.Owner.DeltaTime);
					}

					// Token: 0x06008557 RID: 34135 RVA: 0x002EF964 File Offset: 0x002EDB64
					private void TriggerAttach()
					{
						if (!this.attached)
						{
							this.transitionProgress = 1f;
							this.lastAttachCompleteTime = Time.time;
							this.attached = this.leg.Glue_TriggerFinalAttach();
							this.duringLegAdjustMovement = false;
						}
					}

					// Token: 0x06008558 RID: 34136 RVA: 0x002EF99C File Offset: 0x002EDB9C
					public void PostUpdate()
					{
						this.lastAppliedGluePosition = this.leg._GluePosition;
						this.lastAppliedGluePositionLocal = this.leg.ToRootLocalSpace(this.lastAppliedGluePosition);
						this.lastAppliedGlueRotation = this.leg._GlueRotation;
						if (!this._wasAnimatingLeg)
						{
							this.LegAdjustementFootAngleOffset = Mathf.MoveTowards(this.LegAdjustementFootAngleOffset, 0f, this.leg.DeltaTime * 20f);
							this.LegAdjustementYOffset = Mathf.MoveTowards(this.LegAdjustementYOffset, 0f, this.leg.DeltaTime * 20f);
							return;
						}
						this._wasAnimatingLeg = false;
					}

					// Token: 0x04007E29 RID: 32297
					private LegsAnimator.Leg.GlueAttachementHandler handler;

					// Token: 0x04007E2A RID: 32298
					public float LegAdjustementYOffset;

					// Token: 0x04007E2B RID: 32299
					public float LegAdjustementFootAngleOffset;

					// Token: 0x04007E2C RID: 32300
					private Vector3 _legSpherizeLocalVector = Vector3.zero;

					// Token: 0x04007E2D RID: 32301
					private float _legMoveDurMul = 1f;

					// Token: 0x04007E2E RID: 32302
					private Quaternion baseRotationOnStepUp;

					// Token: 0x04007E2F RID: 32303
					public float legMoveDistanceFactor;

					// Token: 0x04007E30 RID: 32304
					private float sd_trProgress;

					// Token: 0x04007E37 RID: 32311
					private Vector3 previousPositionLocal;

					// Token: 0x04007E38 RID: 32312
					private Vector3 previousPositionWorld;

					// Token: 0x04007E39 RID: 32313
					private Quaternion previousRotationWorld;

					// Token: 0x04007E3A RID: 32314
					private Vector3 lastAppliedGluePosition;

					// Token: 0x04007E3B RID: 32315
					private Vector3 lastAppliedGluePositionLocal;

					// Token: 0x04007E3C RID: 32316
					private Quaternion lastAppliedGlueRotation;

					// Token: 0x04007E3D RID: 32317
					private float lastSpeedup;

					// Token: 0x04007E3E RID: 32318
					private LegsAnimator.Leg.GlueAttachementHandler.LegTransitionAnimation.EMoveType animationMoveType;

					// Token: 0x04007E3F RID: 32319
					private bool _instantTransition;

					// Token: 0x04007E40 RID: 32320
					private bool _wasAnimatingLeg;

					// Token: 0x020016A9 RID: 5801
					private enum EMoveType
					{
						// Token: 0x04007E42 RID: 32322
						FromAnimation,
						// Token: 0x04007E43 RID: 32323
						FromLastAttachement
					}
				}
			}

			// Token: 0x020016AA RID: 5802
			public enum GlueReposeRequest
			{
				// Token: 0x04007E45 RID: 32325
				None,
				// Token: 0x04007E46 RID: 32326
				Repose,
				// Token: 0x04007E47 RID: 32327
				ReposeIfFar
			}

			// Token: 0x020016AB RID: 5803
			public class LegHelper
			{
				// Token: 0x06008559 RID: 34137 RVA: 0x002EFA40 File Offset: 0x002EDC40
				public LegHelper(LegsAnimator.Leg leg, Transform bone)
				{
					this.Bone = bone;
					this.InitPositionRootSpace = leg.ToRootLocalSpace(bone.position);
				}

				// Token: 0x0600855A RID: 34138 RVA: 0x002EFA64 File Offset: 0x002EDC64
				public void Calibrate(LegsAnimator.Leg leg, Vector3 wPos)
				{
					this.LastKeyframeRootPos = leg.ToRootLocalSpace(wPos);
				}

				// Token: 0x04007E48 RID: 32328
				public Transform Bone;

				// Token: 0x04007E49 RID: 32329
				public LegsAnimator.Leg.LegHelper Child;

				// Token: 0x04007E4A RID: 32330
				public Vector3 InitPositionRootSpace;

				// Token: 0x04007E4B RID: 32331
				public Vector3 LastKeyframeRootPos;
			}
		}

		// Token: 0x020016AC RID: 5804
		public enum ELegSide
		{
			// Token: 0x04007E4D RID: 32333
			Undefined,
			// Token: 0x04007E4E RID: 32334
			Left,
			// Token: 0x04007E4F RID: 32335
			Right
		}

		// Token: 0x020016AD RID: 5805
		[Serializable]
		public class LegStepAnimatingParameters
		{
			// Token: 0x0600855B RID: 34139 RVA: 0x002EFA74 File Offset: 0x002EDC74
			public void RefreshDefaultCurves()
			{
				this.Curves_RefreshMoveToGoalCurve();
				this.Curves_RefreshRaiseYAxisCurve();
				this.Curves_RefreshSpherizeTrack();
				this.Curves_RefreshFootRotationCurve();
				this.Curves_RefreshPushHipsOnMoveCurve();
			}

			// Token: 0x0600855C RID: 34140 RVA: 0x002EFA94 File Offset: 0x002EDC94
			public void Curves_RefreshRaiseYAxisCurve()
			{
				this.RaiseYAxisCurve = new AnimationCurve();
				this.RaiseYAxisCurve.AddKey(new Keyframe(0f, 0f, 0.8504464f, 0.8504464f, 0f, 0.6517575f));
				this.RaiseYAxisCurve.AddKey(new Keyframe(0.2731183f, 0.45f, 0.9770691f, 0.9770691f, 0.3333333f, 0.3387407f));
				this.RaiseYAxisCurve.AddKey(new Keyframe(0.505118f, 0.5f, -0.2710344f, -0.2710344f, 0.3333333f, 0.3333333f));
				this.RaiseYAxisCurve.AddKey(new Keyframe(0.9110107f, 0f, -0.1500788f, -0.1500788f, 0.5409704f, 0f));
			}

			// Token: 0x0600855D RID: 34141 RVA: 0x002EFB68 File Offset: 0x002EDD68
			public void Curves_RefreshRaiseYAxisCurveSpiderPreset()
			{
				this.RaiseYAxisCurve = new AnimationCurve();
				this.RaiseYAxisCurve.AddKey(new Keyframe(0f, 0f, 0.8504464f, 0.8504464f, 0f, 0.6517575f));
				this.RaiseYAxisCurve.AddKey(new Keyframe(0.2731183f, 0.45f, 0.9770691f, 0.9770691f, 0.3333333f, 0.3387407f));
				this.RaiseYAxisCurve.AddKey(new Keyframe(0.5943514f, 0.7946472f, -0.2710344f, -0.2710344f, 0.3333333f, 0.3333333f));
				this.RaiseYAxisCurve.AddKey(new Keyframe(1f, 0f, -0.1500788f, -0.1500788f, 0.5409704f, 0f));
			}

			// Token: 0x0600855E RID: 34142 RVA: 0x002EFC3C File Offset: 0x002EDE3C
			public void Curves_RefreshMoveToGoalCurve()
			{
				this.MoveToGoalCurve = new AnimationCurve();
				this.MoveToGoalCurve.AddKey(new Keyframe(0f, 0f, 0f, 0f, 0f, 0.1842105f));
				this.MoveToGoalCurve.AddKey(new Keyframe(0.4885197f, 0.8972011f, 1.38764f, 1.38764f, 0.3333333f, 0.3333333f));
				this.MoveToGoalCurve.AddKey(new Keyframe(1f, 1f, 0f, 0f, 0f, 0f));
			}

			// Token: 0x0600855F RID: 34143 RVA: 0x002EFCE4 File Offset: 0x002EDEE4
			public void Curves_RefreshFootRotationCurve()
			{
				this.FootRotationCurve = new AnimationCurve();
				this.FootRotationCurve.AddKey(new Keyframe(0f, 0f, 0.5764588f, 0.5764588f, 0f, 0.4956417f));
				this.FootRotationCurve.AddKey(new Keyframe(0.4378169f, 0.2035736f, -0.2411275f, -0.2411275f, 0.3333333f, 0.4033037f));
				this.FootRotationCurve.AddKey(new Keyframe(0.7841034f, -0.1339308f, 0.3331003f, 0.3331003f, 0.3333333f, 0.3333333f));
				this.FootRotationCurve.AddKey(new Keyframe(1f, 0f, 0.3498169f, 0.3498169f, 0.5534658f, 0f));
			}

			// Token: 0x06008560 RID: 34144 RVA: 0x002EFDB8 File Offset: 0x002EDFB8
			public void Curves_RefreshPushHipsOnMoveCurve()
			{
				this.PushHipsOnMoveCurve = new AnimationCurve();
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(0f, 0f, 5.630541f, 5.630541f, 0f, 0.198735f));
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(0.383f, 0.3733972f, -0.1664574f, -0.1664574f, 0.333f, 0.2940554f));
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(0.7075226f, 0.1460427f, -1.565806f, -1.565806f, 0.3605607f, 0.3446763f));
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(1f, 0f, 0f, 0f, 0.09374858f, 0f));
			}

			// Token: 0x06008561 RID: 34145 RVA: 0x002EFE8C File Offset: 0x002EE08C
			public void Curves_RefreshPushHipsOnMoveCurveSpiderPreset()
			{
				this.PushHipsOnMoveCurve = new AnimationCurve();
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(0f, 0f, 5.630541f, 5.630541f, 0f, 0.198735f));
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(0.320017f, 0.654645f, -0.1664574f, -0.1664574f, 0.333f, 0.2940554f));
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(0.6681702f, 0.2174691f, -1.565806f, -1.565806f, 0.3605607f, 0.3446763f));
				this.PushHipsOnMoveCurve.AddKey(new Keyframe(1f, 0f, 0f, 0f, 0.09374858f, 0f));
			}

			// Token: 0x06008562 RID: 34146 RVA: 0x002EFF60 File Offset: 0x002EE160
			public void Curves_RefreshSpherizeTrack()
			{
				this.SpherizeTrack = new AnimationCurve();
				this.SpherizeTrack.AddKey(new Keyframe(0f, 0f, 0.6958197f, 0.6958197f, 0f, 0.460011f));
				this.SpherizeTrack.AddKey(new Keyframe(0.4f, 0.3f, -0.04204308f, -0.04204308f, 0.333f, 0.3410656f));
				this.SpherizeTrack.AddKey(new Keyframe(0.85f, 0f, -0.2721428f, -0.2721428f, 0.3953607f, 0f));
			}

			// Token: 0x06008563 RID: 34147 RVA: 0x002F0008 File Offset: 0x002EE208
			public void LogCurve(string name, AnimationCurve c)
			{
				string text = "";
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				for (int i = 0; i < c.keys.Length; i++)
				{
					Keyframe keyframe = c.keys[i];
					text = string.Concat(new string[]
					{
						text,
						"\n",
						name,
						".AddKey(new Keyframe(",
						keyframe.time.ToString(invariantCulture),
						"f, ",
						keyframe.value.ToString(invariantCulture),
						"f, ",
						keyframe.inTangent.ToString(invariantCulture),
						"f, ",
						keyframe.outTangent.ToString(invariantCulture),
						"f, ",
						keyframe.inWeight.ToString(invariantCulture),
						"f, ",
						keyframe.outWeight.ToString(invariantCulture),
						"f));"
					});
				}
				Debug.Log(text);
			}

			// Token: 0x04007E50 RID: 32336
			[Range(0.1f, 1f)]
			[Tooltip("Average duration of the automatic leg animation")]
			public float StepMoveDuration = 0.375f;

			// Token: 0x04007E51 RID: 32337
			[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1.25f, 0.4f, 0.5f, 1f, 1f)]
			[Tooltip("Curve of ik point going towards desired position (just XZ movement, to Y - no leg rise curve)")]
			public AnimationCurve MoveToGoalCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

			// Token: 0x04007E52 RID: 32338
			[global::FPD_FixedCurveWindow(0f, -1f, 1f, 1f, 0.4f, 0.6f, 0.9f, 1f)]
			[Tooltip("Making foot motion move towards target not in full linear straight towards target motion but adding a bit curve back (positive value) or forward (negative values) making movement a bit more natural")]
			public AnimationCurve SpherizeTrack = AnimationCurve.EaseInOut(0f, 0f, 1f, 0f);

			// Token: 0x04007E53 RID: 32339
			[Range(0f, 2f)]
			public float SpherizePower = 0.3f;

			// Token: 0x04007E54 RID: 32340
			[Tooltip("Minimum leg raise height. If distance of target step animation is small, then foot raise is smaller - down to this minimum raise value.")]
			[Range(0f, 1f)]
			public float MinFootRaise = 0.1f;

			// Token: 0x04007E55 RID: 32341
			[Tooltip("Maximum leg raise height. If distance of target step animation is very big, then foot raise is bigger - up to this maximum raise value.")]
			[Range(0f, 1f)]
			public float MaxFootRaise = 0.4f;

			// Token: 0x04007E56 RID: 32342
			[Tooltip("Raise height step animation curve evaluated on step animation duration.")]
			[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.5f, 1f, 0.5f, 1f)]
			public AnimationCurve RaiseYAxisCurve;

			// Token: 0x04007E57 RID: 32343
			[Space(3f)]
			[Tooltip("Allowing to speed up leg adjusting animation when leg is getting stretched, when opposite leg is requesting adjustement or when main character is rotating in place quickly")]
			[Range(0f, 1f)]
			public float AllowSpeedups = 0.4f;

			// Token: 0x04007E58 RID: 32344
			[Range(0.1f, 1f)]
			[Tooltip("You can allow to use opposite leg before idle glue leg adjustement finishes")]
			public float AllowDetachBefore = 1f;

			// Token: 0x04007E59 RID: 32345
			[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 1f, 0.6f, 0.6f, 1f)]
			[Tooltip("Extra hips push power animation curve evaluated on step animation duration.")]
			public AnimationCurve PushHipsOnMoveCurve;

			// Token: 0x04007E5A RID: 32346
			[Tooltip("Extra foot ankle rotation animation curve evaluated on step animation duration.")]
			[global::FPD_FixedCurveWindow(0f, -1f, 1f, 1f, 0f, 1f, 1f, 1f)]
			public AnimationCurve FootRotationCurve;
		}

		// Token: 0x020016AE RID: 5806
		public enum EGlueMode
		{
			// Token: 0x04007E5C RID: 32348
			[Tooltip("Idle Mode is applying leg animation with extra motion and is checking some extra conditions like opposite leg grounded state etc.")]
			Idle,
			// Token: 0x04007E5D RID: 32349
			[Tooltip("Moving Mode is dedicated to be applied during playing animations with dynamic legs, it's checking less conditions than Idle Mode and is snapping glue points in a more straight forward slide animation.")]
			Moving,
			// Token: 0x04007E5E RID: 32350
			[Tooltip("Automatic mode is syncing with IsMoving/IsIdling LegsAnimator flags.")]
			Automatic
		}

		// Token: 0x020016AF RID: 5807
		[Serializable]
		public class Variable
		{
			// Token: 0x17000C0C RID: 3084
			// (get) Token: 0x06008565 RID: 34149 RVA: 0x002F01B8 File Offset: 0x002EE3B8
			public bool TooltipAssigned
			{
				get
				{
					return this._tooltipWasSet;
				}
			}

			// Token: 0x06008566 RID: 34150 RVA: 0x002F01C0 File Offset: 0x002EE3C0
			public void AssignTooltip(string tooltip)
			{
				if (this._tooltipWasSet)
				{
					return;
				}
				this.Tooltip = tooltip;
				this._tooltipWasSet = true;
			}

			// Token: 0x06008567 RID: 34151 RVA: 0x002F01DC File Offset: 0x002EE3DC
			public Variable(string name, object value)
			{
				this.VariableName = name;
				this.SetValue(value);
			}

			// Token: 0x17000C0D RID: 3085
			// (get) Token: 0x06008568 RID: 34152 RVA: 0x002F0234 File Offset: 0x002EE434
			public int GetNameHash
			{
				get
				{
					if (this.nameHash == 0)
					{
						this.nameHash = this.VariableName.GetHashCode();
					}
					return this.nameHash;
				}
			}

			// Token: 0x06008569 RID: 34153 RVA: 0x002F0258 File Offset: 0x002EE458
			public void SetValue(object o)
			{
				if (o is int)
				{
					this._value = new Vector4((float)((int)o), 0f, 0f, 1f);
					this.VariableType = LegsAnimator.Variable.EVariableType.Number;
					return;
				}
				if (o is float)
				{
					this._value = new Vector4((float)o, 0f, 0f, 0f);
					this.VariableType = LegsAnimator.Variable.EVariableType.Number;
					return;
				}
				if (o is bool)
				{
					if ((bool)o)
					{
						this._value.x = 1f;
					}
					else
					{
						this._value.x = 0f;
					}
					this.VariableType = LegsAnimator.Variable.EVariableType.Bool;
					return;
				}
				if (o is Vector2)
				{
					Vector2 v = (Vector2)o;
					this._value = v;
					this.VariableType = LegsAnimator.Variable.EVariableType.Vector2;
					return;
				}
				if (o is Vector3)
				{
					Vector3 v2 = (Vector3)o;
					this._value = v2;
					this.VariableType = LegsAnimator.Variable.EVariableType.Vector3;
					return;
				}
				if (o is string)
				{
					this._string = (o as string);
					this.VariableType = LegsAnimator.Variable.EVariableType.String;
					return;
				}
				if (o is AnimationCurve)
				{
					this._curve = (o as AnimationCurve);
					this.VariableType = LegsAnimator.Variable.EVariableType.Curve;
					return;
				}
				if (o is UnityEngine.Object)
				{
					this._uObject = (o as UnityEngine.Object);
					this.VariableType = LegsAnimator.Variable.EVariableType.UnityObject;
					return;
				}
				this._object = o;
				this.VariableType = LegsAnimator.Variable.EVariableType.CustomObject;
			}

			// Token: 0x0600856A RID: 34154 RVA: 0x002F03A8 File Offset: 0x002EE5A8
			public int GetInt()
			{
				return (int)this._value.x;
			}

			// Token: 0x0600856B RID: 34155 RVA: 0x002F03B8 File Offset: 0x002EE5B8
			public float GetFloat()
			{
				return this._value.x;
			}

			// Token: 0x0600856C RID: 34156 RVA: 0x002F03C8 File Offset: 0x002EE5C8
			public bool GetBool()
			{
				return this._value.x == 1f;
			}

			// Token: 0x0600856D RID: 34157 RVA: 0x002F03DC File Offset: 0x002EE5DC
			public Vector2 GetVector2()
			{
				return new Vector2(this._value.x, this._value.y);
			}

			// Token: 0x0600856E RID: 34158 RVA: 0x002F03FC File Offset: 0x002EE5FC
			public Vector3 GetVector3()
			{
				return new Vector3(this._value.x, this._value.y, this._value.z);
			}

			// Token: 0x0600856F RID: 34159 RVA: 0x002F0424 File Offset: 0x002EE624
			public string GetString()
			{
				return this._string;
			}

			// Token: 0x06008570 RID: 34160 RVA: 0x002F042C File Offset: 0x002EE62C
			public AnimationCurve GetCurve()
			{
				return this._curve;
			}

			// Token: 0x06008571 RID: 34161 RVA: 0x002F0434 File Offset: 0x002EE634
			public UnityEngine.Object GetUnityObject()
			{
				return this._uObject;
			}

			// Token: 0x06008572 RID: 34162 RVA: 0x002F043C File Offset: 0x002EE63C
			public object GetObject()
			{
				return this._object;
			}

			// Token: 0x06008573 RID: 34163 RVA: 0x002F0444 File Offset: 0x002EE644
			public void SetMinMaxSlider(float min, float max)
			{
				this._rangeHelper = new Vector4(min, max, 0f, 0f);
			}

			// Token: 0x06008574 RID: 34164 RVA: 0x002F0460 File Offset: 0x002EE660
			public void SetCurveFixedRange(float startTime, float startValue, float endTime, float endValue)
			{
				this._rangeHelper = new Vector4(startTime, startValue, endTime, endValue);
			}

			// Token: 0x06008575 RID: 34165 RVA: 0x002F0474 File Offset: 0x002EE674
			public bool Editor_DisplayVariableGUI()
			{
				return false;
			}

			// Token: 0x04007E5F RID: 32351
			public string VariableName = "Variable";

			// Token: 0x04007E60 RID: 32352
			[SerializeField]
			private string Tooltip = "";

			// Token: 0x04007E61 RID: 32353
			private bool _tooltipWasSet;

			// Token: 0x04007E62 RID: 32354
			[SerializeField]
			private Vector4 _value = Vector4.zero;

			// Token: 0x04007E63 RID: 32355
			[SerializeField]
			private string _string = "";

			// Token: 0x04007E64 RID: 32356
			[SerializeField]
			private AnimationCurve _curve;

			// Token: 0x04007E65 RID: 32357
			[SerializeField]
			private UnityEngine.Object _uObject;

			// Token: 0x04007E66 RID: 32358
			[SerializeField]
			private object _object;

			// Token: 0x04007E67 RID: 32359
			[NonSerialized]
			private int nameHash;

			// Token: 0x04007E68 RID: 32360
			public LegsAnimator.Variable.EVariableType VariableType;

			// Token: 0x04007E69 RID: 32361
			[SerializeField]
			private Vector4 _rangeHelper = Vector4.zero;

			// Token: 0x020016B0 RID: 5808
			public enum EVariableType
			{
				// Token: 0x04007E6B RID: 32363
				Number,
				// Token: 0x04007E6C RID: 32364
				Bool,
				// Token: 0x04007E6D RID: 32365
				Vector2,
				// Token: 0x04007E6E RID: 32366
				Vector3,
				// Token: 0x04007E6F RID: 32367
				String,
				// Token: 0x04007E70 RID: 32368
				Curve,
				// Token: 0x04007E71 RID: 32369
				UnityObject,
				// Token: 0x04007E72 RID: 32370
				CustomObject
			}
		}

		// Token: 0x020016B1 RID: 5809
		[Serializable]
		public class ReferencePose
		{
			// Token: 0x06008576 RID: 34166 RVA: 0x002F0478 File Offset: 0x002EE678
			public bool IsSet(LegsAnimator animator)
			{
				return this.MainHipsPose.SourceTransform != null && this.HipsPoses.Count == animator.ExtraHipsHubs.Count && this.LegPoses.Count == animator.Legs.Count;
			}

			// Token: 0x06008577 RID: 34167 RVA: 0x002F04CC File Offset: 0x002EE6CC
			public void TweakListsFor(LegsAnimator animator)
			{
				while (this.HipsPoses.Count > animator.ExtraHipsHubs.Count)
				{
					this.HipsPoses.RemoveAt(this.HipsPoses.Count - 1);
				}
				while (this.HipsPoses.Count < animator.ExtraHipsHubs.Count)
				{
					this.HipsPoses.Add(new LegsAnimator.ReferencePose.BonePoseReference());
				}
				while (this.LegPoses.Count > animator.Legs.Count)
				{
					this.LegPoses.RemoveAt(this.LegPoses.Count - 1);
				}
				while (this.LegPoses.Count < animator.Legs.Count)
				{
					this.LegPoses.Add(new LegsAnimator.ReferencePose.LegPoseReference());
				}
			}

			// Token: 0x06008578 RID: 34168 RVA: 0x002F0594 File Offset: 0x002EE794
			public void Clear()
			{
				this.MainHipsPose.SourceTransform = null;
				this.HipsPoses.Clear();
				this.LegPoses.Clear();
			}

			// Token: 0x04007E73 RID: 32371
			public LegsAnimator.ReferencePose.BonePoseReference MainHipsPose = new LegsAnimator.ReferencePose.BonePoseReference();

			// Token: 0x04007E74 RID: 32372
			public List<LegsAnimator.ReferencePose.BonePoseReference> HipsPoses = new List<LegsAnimator.ReferencePose.BonePoseReference>();

			// Token: 0x04007E75 RID: 32373
			public List<LegsAnimator.ReferencePose.LegPoseReference> LegPoses = new List<LegsAnimator.ReferencePose.LegPoseReference>();

			// Token: 0x020016B2 RID: 5810
			[Serializable]
			public class LegPoseReference
			{
				// Token: 0x0600857A RID: 34170 RVA: 0x002F05E4 File Offset: 0x002EE7E4
				public void SaveLegPose(LegsAnimator.Leg leg, LegsAnimator animator)
				{
					this.UpperLegPose.SavePose(leg.BoneStart, animator);
					this.LowerLegPose.SavePose(leg.BoneMid, animator);
					this.AnklePose.SavePose(leg.BoneEnd, animator);
					this.FeetPose.SavePose(leg.BoneFeet, animator);
				}

				// Token: 0x0600857B RID: 34171 RVA: 0x002F063C File Offset: 0x002EE83C
				public void RestoreLegPose(LegsAnimator animator)
				{
					this.UpperLegPose.RestorePose(animator);
					this.LowerLegPose.RestorePose(animator);
					this.AnklePose.RestorePose(animator);
					this.FeetPose.RestorePose(animator);
				}

				// Token: 0x04007E76 RID: 32374
				public LegsAnimator.ReferencePose.BonePoseReference UpperLegPose = new LegsAnimator.ReferencePose.BonePoseReference();

				// Token: 0x04007E77 RID: 32375
				public LegsAnimator.ReferencePose.BonePoseReference LowerLegPose = new LegsAnimator.ReferencePose.BonePoseReference();

				// Token: 0x04007E78 RID: 32376
				public LegsAnimator.ReferencePose.BonePoseReference AnklePose = new LegsAnimator.ReferencePose.BonePoseReference();

				// Token: 0x04007E79 RID: 32377
				public LegsAnimator.ReferencePose.BonePoseReference FeetPose = new LegsAnimator.ReferencePose.BonePoseReference();
			}

			// Token: 0x020016B3 RID: 5811
			[Serializable]
			public class BonePoseReference
			{
				// Token: 0x0600857D RID: 34173 RVA: 0x002F06A4 File Offset: 0x002EE8A4
				public void SavePose(Transform transform, LegsAnimator animator)
				{
					if (animator == null)
					{
						return;
					}
					if (transform == null)
					{
						return;
					}
					this.SourceTransform = transform;
					this.PositionInRoot = animator.BaseTransform.InverseTransformPoint(transform.position);
					this.RotationInRoot = animator.BaseTransform.rotation.QToLocal(transform.rotation);
				}

				// Token: 0x0600857E RID: 34174 RVA: 0x002F0700 File Offset: 0x002EE900
				public void RestorePose(LegsAnimator animator)
				{
					if (animator == null)
					{
						return;
					}
					if (this.SourceTransform == null)
					{
						return;
					}
					this.SourceTransform.position = animator.BaseTransform.TransformPoint(this.PositionInRoot);
					this.SourceTransform.rotation = animator.BaseTransform.rotation.QToWorld(this.RotationInRoot);
				}

				// Token: 0x04007E7A RID: 32378
				public Transform SourceTransform;

				// Token: 0x04007E7B RID: 32379
				public Quaternion RotationInRoot;

				// Token: 0x04007E7C RID: 32380
				public Vector3 PositionInRoot;
			}
		}

		// Token: 0x020016B4 RID: 5812
		public enum ELegsScaleReference
		{
			// Token: 0x04007E7E RID: 32382
			PelvisToGroundDistance,
			// Token: 0x04007E7F RID: 32383
			FirstLegLength,
			// Token: 0x04007E80 RID: 32384
			Custom,
			// Token: 0x04007E81 RID: 32385
			PelvisLegAverage
		}

		// Token: 0x020016B5 RID: 5813
		public enum ECalibrateMode
		{
			// Token: 0x04007E83 RID: 32387
			[Tooltip("No Extra overhead")]
			None,
			// Token: 0x04007E84 RID: 32388
			[Tooltip("Resetting bones local rotations to the initialized state")]
			Calibrate,
			// Token: 0x04007E85 RID: 32389
			[Tooltip("Resetting bones local rotations to the captured animator state (can fix trigger colliders detection when colliders added on legs)")]
			FixedCalibrate
		}

		// Token: 0x020016B6 RID: 5814
		public enum ERaycastPrecision
		{
			// Token: 0x04007E87 RID: 32391
			Linecast,
			// Token: 0x04007E88 RID: 32392
			BoxcastPrecision
		}

		// Token: 0x020016B7 RID: 5815
		public enum ERaycastStartHeight
		{
			// Token: 0x04007E8A RID: 32394
			[Tooltip("Casting ray starting from current hips height position of the character. Can be bad for insect creatures!")]
			Hips,
			// Token: 0x04007E8B RID: 32395
			[Tooltip("Good for spiders! Casting raycast on defined height of the character")]
			StaticScaleReference,
			// Token: 0x04007E8C RID: 32396
			[Tooltip("Casting ray starting from first bone of the leg (it's affecting height + start raycast position).")]
			FirstBone
		}

		// Token: 0x020016B8 RID: 5816
		public enum ERaycastStyle
		{
			// Token: 0x04007E8E RID: 32398
			[Tooltip("Launching raycast from foot above origin point. Good for bipeds with whole body step down/up features.")]
			StraightDown,
			// Token: 0x04007E8F RID: 32399
			[Tooltip("Launching raycast from pelvis towards foot, good for spider like creatures to detect steep ground more effectively. Body step down/up will not work as precise with this option.")]
			OriginToFoot,
			// Token: 0x04007E90 RID: 32400
			[Tooltip("Doing raycast like OriginToFoot : but if no ground is found - using another raycast in StraightDown style to find ground below and allow to execute body step down/up feature.")]
			OriginToFoot_DownOnNeed,
			// Token: 0x04007E91 RID: 32401
			[Tooltip("Doing raycasts per bone : from start bone towards mid bone, mid bone towards end bone, then down. Best precision for insect creatures.")]
			AlongBones,
			// Token: 0x04007E92 RID: 32402
			[Tooltip("No Raycasting : provide raycast hits custom using code, or leave it custom for just gluing legs animation.")]
			NoRaycasting
		}

		// Token: 0x020016B9 RID: 5817
		public enum ERaycastMode
		{
			// Token: 0x04007E94 RID: 32404
			Linecast,
			// Token: 0x04007E95 RID: 32405
			Spherecast
		}

		// Token: 0x020016BA RID: 5818
		public enum ENoRaycastBehviour
		{
			// Token: 0x04007E97 RID: 32407
			[Tooltip("If ground raycast is lost, leg will detach and switch to ungrounded state")]
			Detach,
			// Token: 0x04007E98 RID: 32408
			[Tooltip("If no raycast hit detected, should character still animate leg steps in air on zero height floor level? (fake floor)")]
			ZeroFloorSteps,
			// Token: 0x04007E99 RID: 32409
			[Tooltip("If ground raycast is lost, leg will stick to lastest found raycast hit until leg get stretched")]
			KeepAttached
		}
	}
}
