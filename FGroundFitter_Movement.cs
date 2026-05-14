using System;
using FIMSpace.Basics;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E3 RID: 5859
	[RequireComponent(typeof(FGroundFitter))]
	public class FGroundFitter_Movement : MonoBehaviour
	{
		// Token: 0x06008659 RID: 34393 RVA: 0x002F6940 File Offset: 0x002F4B40
		private void Reset()
		{
			if (!base.gameObject.GetComponent<FGroundFitter_Input>())
			{
				base.gameObject.AddComponent<FGroundFitter_Input>();
			}
		}

		// Token: 0x0600865A RID: 34394 RVA: 0x002F6960 File Offset: 0x002F4B60
		protected virtual void Start()
		{
			this.fitter = base.GetComponent<FGroundFitter>();
			this.animator = base.GetComponentInChildren<Animator>();
			this.rigb = base.GetComponent<Rigidbody>();
			this.itsCollider = base.GetComponentInChildren<Collider>();
			if (!string.IsNullOrEmpty(this.SetIsGroundedParam))
			{
				this._hash_IsGrounded = Animator.StringToHash(this.SetIsGroundedParam);
			}
			if (!string.IsNullOrEmpty(this.SetIsMovingParam))
			{
				this._hash_IsMov = Animator.StringToHash(this.SetIsMovingParam);
			}
			if (this.animator)
			{
				if (FGroundFitter_Movement.HasParameter(this.animator, "AnimationSpeed"))
				{
					this.animatorHaveAnimationSpeedProp = true;
				}
				this.animator.applyRootMotion = false;
			}
			this.fitter.UpAxisRotation = base.transform.rotation.eulerAngles.y;
			this.initialUpOffset = this.fitter.UpOffset;
			this.fitter.RefreshLastRaycast();
			this.clips = new FIMSpace.Basics.FAnimationClips(this.animator);
			this.clips.AddClip("Idle", false);
			this.clips.AddClip("Walk", false);
			this.clips.AddClip("Run", false);
		}

		// Token: 0x0600865B RID: 34395 RVA: 0x002F6A90 File Offset: 0x002F4C90
		protected virtual void Update()
		{
			this.HandleBaseVariables();
			this.HandleGravity();
			this.HandleAnimations();
			this.HandleTransforming();
			if (this.UsePhysics)
			{
				return;
			}
			this.ApplyTransforming();
		}

		// Token: 0x0600865C RID: 34396 RVA: 0x002F6ABC File Offset: 0x002F4CBC
		protected virtual void FixedUpdate()
		{
			if (this.rigb)
			{
				if (this.UsePhysics)
				{
					this.rigb.useGravity = false;
					this.rigb.isKinematic = false;
					if (!this.slidingAssigned)
					{
						Collider componentInChildren = base.GetComponentInChildren<Collider>();
						if (componentInChildren)
						{
							if (FGroundFitter_Movement.pm_Sliding == null)
							{
								FGroundFitter_Movement.pm_Sliding = new PhysicMaterial("Sliding");
								FGroundFitter_Movement.pm_Sliding.bounciness = 0f;
								FGroundFitter_Movement.pm_Sliding.frictionCombine = PhysicMaterialCombine.Minimum;
								FGroundFitter_Movement.pm_Sliding.dynamicFriction = 0f;
								FGroundFitter_Movement.pm_Sliding.staticFriction = 0f;
							}
							componentInChildren.material = FGroundFitter_Movement.pm_Sliding;
							this.slidingAssigned = true;
						}
					}
				}
				else
				{
					this.rigb.isKinematic = true;
				}
			}
			if (!this.UsePhysics)
			{
				this.fitter.ApplyRotation = true;
				return;
			}
			this.ApplyTransforming();
			this.rigb.angularVelocity = Vector3.zero;
			this.rigb.freezeRotation = true;
			this.fitter.ApplyRotation = false;
			this.rigb.rotation = this.fitter.targetRotationToApply;
		}

		// Token: 0x0600865D RID: 34397 RVA: 0x002F6BE4 File Offset: 0x002F4DE4
		protected virtual void HandleBaseVariables()
		{
			this.delta = Time.deltaTime;
			if (this.UseRootMotionTranslation)
			{
				this.fitter.HandleRootMotion = false;
				if (this.animator.gameObject != base.gameObject && !this.animator.applyRootMotion && !this.animator.GetComponent<FGroundFitter_RootMotionHelper>())
				{
					this.animator.gameObject.AddComponent<FGroundFitter_RootMotionHelper>().MovementController = this;
				}
				this.fitter.UpdateClock = FIMSpace.Basics.EFUpdateClock.LateUpdate;
				this.animator.applyRootMotion = true;
				return;
			}
			this.animator.applyRootMotion = false;
		}

		// Token: 0x0600865E RID: 34398 RVA: 0x002F6C84 File Offset: 0x002F4E84
		protected virtual void HandleGravity()
		{
			if (this.fitter.enabled)
			{
				if (this.fitter.UpOffset > this.initialUpOffset)
				{
					this.fitter.UpOffset += this.YVelocity * this.delta;
				}
				else
				{
					this.fitter.UpOffset = this.initialUpOffset;
				}
			}
			else
			{
				this.fitter.UpOffset += this.YVelocity * this.delta;
			}
			if (this.inAir)
			{
				this.YVelocity -= this.gravity * this.delta;
				this.fitter.RefreshDelta();
				this.fitter.RotateBack(this.RotateBackInAir);
			}
			if (this.fitter.enabled)
			{
				if (!this.fitter.LastRaycast.transform)
				{
					if (!this.inAir)
					{
						this.inAir = true;
						this.holdJumpPosition = base.transform.position;
						this.freezeJumpYPosition = this.holdJumpPosition.y;
						this.YVelocity = -1f;
						this.fitter.enabled = false;
					}
				}
				else if (this.YVelocity > 0f)
				{
					this.inAir = true;
				}
			}
			if (this.inAir)
			{
				if (this.fitter.enabled)
				{
					this.fitter.enabled = false;
				}
				if (this.YVelocity < 0f)
				{
					RaycastHit raycastHit = this.fitter.CastRay();
					if (raycastHit.transform && base.transform.position.y + this.YVelocity * this.delta <= raycastHit.point.y + this.initialUpOffset + 0.05f)
					{
						this.fitter.UpOffset -= raycastHit.point.y - this.freezeJumpYPosition;
						this.HitGround();
					}
				}
				else
				{
					RaycastHit raycastHit2 = this.fitter.CastRay();
					if (raycastHit2.transform && raycastHit2.point.y - 0.1f > base.transform.position.y)
					{
						this.fitter.UpOffset = this.initialUpOffset;
						this.YVelocity = -1f;
						this.HitGround();
					}
				}
				if (this.NotFallingThrough && this.inAir)
				{
					Vector3 forward = this.fitter.transform.forward;
					float raycastCheckRange = this.fitter.RaycastCheckRange;
					if (Physics.Raycast(this.fitter.GetRaycastOrigin() - forward * raycastCheckRange * 0.1f, forward, raycastCheckRange * 1.11f, this.fitter.GroundLayerMask, QueryTriggerInteraction.Ignore))
					{
						float raycastCheckRange2 = this.fitter.RaycastCheckRange;
						this.fitter.RaycastCheckRange *= 100f;
						this.fitter.UpOffset = this.initialUpOffset;
						this.YVelocity = -1f;
						this.HitGround();
						this.fitter.RaycastCheckRange = raycastCheckRange2;
					}
				}
			}
		}

		// Token: 0x0600865F RID: 34399 RVA: 0x002F6FAC File Offset: 0x002F51AC
		protected virtual void HandleAnimations()
		{
			float value = 1f;
			if (this.ActiveSpeed > 0.15f)
			{
				if (this.ActiveSpeed > (this.BaseSpeed + this.SprintingSpeed) * 0.25f)
				{
					value = this.ActiveSpeed / this.SprintingSpeed;
					this.CrossfadeTo("Run", 0.25f);
				}
				else
				{
					value = this.ActiveSpeed / this.BaseSpeed;
					this.CrossfadeTo("Walk", 0.25f);
				}
			}
			else
			{
				this.CrossfadeTo("Idle", 0.25f);
			}
			if (this.animatorHaveAnimationSpeedProp)
			{
				if (this.inAir)
				{
					this.animator.LerpFloatValue("AnimationSpeed", 0f, 8f);
				}
				else
				{
					this.animator.LerpFloatValue("AnimationSpeed", value, 8f);
				}
			}
			if (this.animator)
			{
				if (this._hash_IsGrounded != -1)
				{
					this.animator.SetBool(this._hash_IsGrounded, !this.inAir);
				}
				if (this._hash_IsMov != -1)
				{
					this.animator.SetBool(this._hash_IsMov, this.MoveVector != Vector3.zero);
				}
			}
		}

		// Token: 0x06008660 RID: 34400 RVA: 0x002F70D4 File Offset: 0x002F52D4
		protected void RefreshHitGroundVars(RaycastHit hit)
		{
			this.holdJumpPosition = hit.point;
			this.freezeJumpYPosition = hit.point.y;
			this.fitter.UpOffset = Mathf.Abs(hit.point.y - base.transform.position.y);
		}

		// Token: 0x06008661 RID: 34401 RVA: 0x002F7130 File Offset: 0x002F5330
		protected virtual void HandleTransforming()
		{
			if (!this.UseRootMotionTranslation)
			{
				this.lastVelocity = base.transform.TransformDirection(this.lastNotZeroMoveVector) * this.ActiveSpeed;
			}
			if (this.fitter.enabled)
			{
				if (this.fitter.LastRaycast.transform)
				{
					Vector3 vector = this.fitter.LastRaycast.point + this.fitter.UpOffset * Vector3.up;
					if (!this.UsePhysics)
					{
						base.transform.position = vector;
					}
					else if (this.rigb)
					{
						this.yAdjustPos = new float?(vector.y);
					}
					this.holdJumpPosition = base.transform.position;
					this.freezeJumpYPosition = this.holdJumpPosition.y;
				}
				else
				{
					this.inAir = true;
				}
			}
			else
			{
				this.holdJumpPosition.y = this.freezeJumpYPosition + this.fitter.UpOffset;
			}
			if (this.MoveVector != Vector3.zero)
			{
				if (!this.UseRootMotionRotation)
				{
					if (!this.fitter.enabled)
					{
						this.fitter.UpAxisRotation = Mathf.LerpAngle(this.fitter.UpAxisRotation, Camera.main.transform.eulerAngles.y + this.RotationOffset, this.delta * this.RotateToTargetSpeed * 0.15f);
						this.fitter.RotationCalculations();
					}
					else
					{
						this.fitter.UpAxisRotation = Mathf.LerpAngle(this.fitter.UpAxisRotation, Camera.main.transform.eulerAngles.y + this.RotationOffset, this.delta * this.RotateToTargetSpeed);
					}
				}
				if (!this.Sprint)
				{
					this.ActiveSpeed = Mathf.Lerp(this.ActiveSpeed, this.BaseSpeed, this.delta * this.AccelerationSpeed);
				}
				else
				{
					this.ActiveSpeed = Mathf.Lerp(this.ActiveSpeed, this.SprintingSpeed, this.delta * this.AccelerationSpeed);
				}
			}
			else if (this.ActiveSpeed > 0f)
			{
				this.ActiveSpeed = Mathf.Lerp(this.ActiveSpeed, -0.01f, this.delta * this.DecelerationSpeed);
			}
			else
			{
				this.ActiveSpeed = 0f;
			}
			this.holdJumpPosition += this.lastVelocity * this.delta;
			if (this.MoveVector != Vector3.zero)
			{
				this.lastNotZeroMoveVector = this.MoveVector;
			}
		}

		// Token: 0x06008662 RID: 34402 RVA: 0x002F73D8 File Offset: 0x002F55D8
		private void ApplyTransforming()
		{
			if (this.UsePhysics && this.rigb)
			{
				float y = this.YVelocity;
				if (!this.inAir && this.yAdjustPos != null)
				{
					y = (this.yAdjustPos.Value - this.rigb.position.y) / Time.fixedDeltaTime;
				}
				this.rigb.velocity = new Vector3(this.lastVelocity.x, y, this.lastVelocity.z);
				return;
			}
			base.transform.position = this.holdJumpPosition;
		}

		// Token: 0x06008663 RID: 34403 RVA: 0x002F7474 File Offset: 0x002F5674
		internal virtual void OnAnimatorMove()
		{
			if (this.UseRootMotionTranslation)
			{
				if (!this.inAir)
				{
					this.lastVelocity = this.animator.velocity;
				}
				this.animator.rootPosition = base.transform.position;
				this.animator.rootRotation = this.fitter.LastRotation;
			}
			if (this.UseRootMotionRotation)
			{
				this.animator.rootRotation = this.fitter.LastRotation;
				float d;
				Vector3 a;
				this.animator.deltaRotation.ToAngleAxis(out d, out a);
				float y = (a * d * 0.017453292f).y;
				this.fitter.UpAxisRotation += y / Time.deltaTime;
			}
		}

		// Token: 0x06008664 RID: 34404 RVA: 0x002F7534 File Offset: 0x002F5734
		protected virtual void HitGround()
		{
			this.fitter.RefreshLastRaycast();
			this.fitter.enabled = true;
			this.inAir = false;
			this.freezeJumpYPosition = 0f;
		}

		// Token: 0x06008665 RID: 34405 RVA: 0x002F7560 File Offset: 0x002F5760
		public virtual void Jump()
		{
			this.YVelocity = this.JumpPower;
			this.fitter.UpOffset += this.JumpPower * Time.deltaTime / 2f;
		}

		// Token: 0x06008666 RID: 34406 RVA: 0x002F7594 File Offset: 0x002F5794
		protected virtual void CrossfadeTo(string animation, float transitionTime = 0.25f)
		{
			if (!this.clips.ContainsKey(animation))
			{
				if (!(animation == "Run"))
				{
					return;
				}
				animation = "Walk";
			}
			if (this.lastAnim != animation)
			{
				this.animator.CrossFadeInFixedTime(this.clips[animation], transitionTime);
				this.lastAnim = animation;
			}
		}

		// Token: 0x06008667 RID: 34407 RVA: 0x002F75F4 File Offset: 0x002F57F4
		public static bool HasParameter(Animator animator, string paramName)
		{
			AnimatorControllerParameter[] parameters = animator.parameters;
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].name == paramName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04007FA1 RID: 32673
		[Header("> Main Tweak Variables <")]
		public float BaseSpeed = 3f;

		// Token: 0x04007FA2 RID: 32674
		public float RotateToTargetSpeed = 6f;

		// Token: 0x04007FA3 RID: 32675
		public float SprintingSpeed = 10f;

		// Token: 0x04007FA4 RID: 32676
		protected float ActiveSpeed;

		// Token: 0x04007FA5 RID: 32677
		public float AccelerationSpeed = 10f;

		// Token: 0x04007FA6 RID: 32678
		public float DecelerationSpeed = 10f;

		// Token: 0x04007FA7 RID: 32679
		[Header("> Additional Options <")]
		public float JumpPower = 7f;

		// Token: 0x04007FA8 RID: 32680
		public float gravity = 15f;

		// Token: 0x04007FA9 RID: 32681
		public bool MultiplySprintAnimation;

		// Token: 0x04007FAA RID: 32682
		[Range(0f, 20f)]
		public float RotateBackInAir;

		// Token: 0x04007FAB RID: 32683
		[Tooltip("Protecting from going through walls when slope is very big and ground fitter is jumping into it")]
		public bool NotFallingThrough;

		// Token: 0x04007FAC RID: 32684
		[Tooltip("You need collider and rigidbody on object to make it work right - ALSO CHANGE YOUR CAMERA UPDATE CLOCK TO FIXED UPDATE AND USE TIME.fixedDeltaTime - ! For now it can cause errors when jumping, character can go through floor sometimes ! - Will be upgraded in future versions")]
		[Header("(experimental)")]
		public bool UsePhysics;

		// Token: 0x04007FAD RID: 32685
		[Tooltip("Disabling translating object from code and running animation without need to hold minimum movement speed")]
		public bool UseRootMotionTranslation;

		// Token: 0x04007FAE RID: 32686
		public bool UseRootMotionRotation;

		// Token: 0x04007FAF RID: 32687
		internal float YVelocity;

		// Token: 0x04007FB0 RID: 32688
		protected bool inAir;

		// Token: 0x04007FB1 RID: 32689
		protected float gravitUpOffset;

		// Token: 0x04007FB2 RID: 32690
		internal Vector3 lastNotZeroMoveVector = Vector3.zero;

		// Token: 0x04007FB3 RID: 32691
		internal Vector3 MoveVector = Vector3.zero;

		// Token: 0x04007FB4 RID: 32692
		internal bool Sprint;

		// Token: 0x04007FB5 RID: 32693
		internal float RotationOffset;

		// Token: 0x04007FB6 RID: 32694
		protected string lastAnim = "";

		// Token: 0x04007FB7 RID: 32695
		protected Animator animator;

		// Token: 0x04007FB8 RID: 32696
		protected FGroundFitter fitter;

		// Token: 0x04007FB9 RID: 32697
		protected Rigidbody rigb;

		// Token: 0x04007FBA RID: 32698
		protected bool animatorHaveAnimationSpeedProp;

		// Token: 0x04007FBB RID: 32699
		protected float initialUpOffset;

		// Token: 0x04007FBC RID: 32700
		protected Vector3 holdJumpPosition;

		// Token: 0x04007FBD RID: 32701
		protected float freezeJumpYPosition;

		// Token: 0x04007FBE RID: 32702
		protected float delta;

		// Token: 0x04007FBF RID: 32703
		protected Vector3 lastVelocity;

		// Token: 0x04007FC0 RID: 32704
		protected Collider itsCollider;

		// Token: 0x04007FC1 RID: 32705
		protected FIMSpace.Basics.FAnimationClips clips;

		// Token: 0x04007FC2 RID: 32706
		internal static int _hash_animSp = Animator.StringToHash("AnimationSpeed");

		// Token: 0x04007FC3 RID: 32707
		private int _hash_IsGrounded = -1;

		// Token: 0x04007FC4 RID: 32708
		private int _hash_IsMov = -1;

		// Token: 0x04007FC5 RID: 32709
		private bool slidingAssigned;

		// Token: 0x04007FC6 RID: 32710
		private float? yAdjustPos;

		// Token: 0x04007FC7 RID: 32711
		[Tooltip("If you want to set some animator parameter during being grounded")]
		[HideInInspector]
		public string SetIsGroundedParam = "";

		// Token: 0x04007FC8 RID: 32712
		[HideInInspector]
		[Tooltip("If you want to set some animator parameter during accelerating moving")]
		public string SetIsMovingParam = "";

		// Token: 0x04007FC9 RID: 32713
		[Tooltip("If using physical move with collider, assigning to the collider sliding material")]
		[HideInInspector]
		public bool UseSlidingMat = true;

		// Token: 0x04007FCA RID: 32714
		private static PhysicMaterial pm_Sliding = null;
	}
}
