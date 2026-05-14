using System;
using FIMSpace.Basics;
using UnityEngine;
using UnityEngine.AI;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016DE RID: 5854
	[RequireComponent(typeof(NavMeshAgent))]
	public class FGroundFitter_Demo_NavMesh : MonoBehaviour
	{
		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x0600863E RID: 34366 RVA: 0x002F5DC4 File Offset: 0x002F3FC4
		// (set) Token: 0x0600863F RID: 34367 RVA: 0x002F5DCC File Offset: 0x002F3FCC
		public bool moving { get; private set; }

		// Token: 0x06008640 RID: 34368 RVA: 0x002F5DD8 File Offset: 0x002F3FD8
		private void Reset()
		{
			this.TargetGroundFitter = base.GetComponent<FGroundFitter_Base>();
			if (this.TargetGroundFitter)
			{
				this.TargetGroundFitter.GlueToGround = false;
			}
			this.agent = base.GetComponent<NavMeshAgent>();
			if (this.agent)
			{
				this.agent.acceleration = 1000f;
				this.agent.angularSpeed = 100f;
			}
		}

		// Token: 0x06008641 RID: 34369 RVA: 0x002F5E44 File Offset: 0x002F4044
		protected virtual void Start()
		{
			if (this.TargetGroundFitter == null)
			{
				this.TargetGroundFitter = base.GetComponent<FGroundFitter_Base>();
			}
			if (this.TargetGroundFitter)
			{
				this.TargetGroundFitter.GlueToGround = false;
			}
			this.agent = base.GetComponent<NavMeshAgent>();
			this.agent.Warp(base.transform.position);
			this.agent.SetDestination(base.transform.position);
			this.moving = false;
			this.lastAgentPosition = base.transform.position;
			this.reachedDestination = true;
			this.animationClips = new FIMSpace.Basics.FAnimationClips(base.GetComponentInChildren<Animator>());
			this.animationClips.AddClip("Idle", false);
			if (this.animationClips.Animator.StateExists("Move", 0) || this.animationClips.Animator.StateExists("move", 0))
			{
				this.movementClip = "Move";
			}
			else
			{
				this.movementClip = "Walk";
			}
			this.animationClips.AddClip(this.movementClip, false);
		}

		// Token: 0x06008642 RID: 34370 RVA: 0x002F5F5C File Offset: 0x002F415C
		protected virtual void Update()
		{
			this.animationClips.SetFloat("AnimationSpeed", this.agent.desiredVelocity.magnitude * this.AnimationSpeedScale, 8f);
			this.IsMovingCheck();
			Vector3 vector = this.agent.nextPosition - this.lastAgentPosition;
			float magnitude = this.agent.velocity.magnitude;
			Vector3 normalized = vector.normalized;
			Vector3 vector2 = this.agent.nextPosition;
			if (this.DirectMovement > 0f)
			{
				if (magnitude > 0f)
				{
					Vector3 b = this.lastAgentPosition + base.transform.forward * magnitude * Time.deltaTime;
					float smoothTime = 0.25f;
					float target = 1f;
					if (this.agent.remainingDistance <= this.agent.stoppingDistance * 1.1f + 0.1f)
					{
						smoothTime = 0.1f;
						target = 0f;
					}
					this.dirMov = Mathf.SmoothDamp(this.dirMov, target, ref this.sd_dirMov, smoothTime, 1000f, Time.deltaTime);
					vector2 = Vector3.LerpUnclamped(vector2, b, this.dirMov);
				}
				else
				{
					this.dirMov = Mathf.SmoothDamp(this.dirMov, 0f, ref this.sd_dirMov, 0.1f, 1000f, Time.deltaTime);
				}
			}
			vector2.y = this.agent.nextPosition.y;
			base.transform.position = vector2;
			if (this.moving)
			{
				Vector3 vector3 = this.agent.nextPosition + this.agent.desiredVelocity;
				float y = Quaternion.LookRotation(new Vector3(vector3.x, 0f, vector3.z) - base.transform.position).eulerAngles.y;
				this.TargetGroundFitter.UpAxisRotation = Mathf.LerpAngle(this.TargetGroundFitter.UpAxisRotation, y, Time.deltaTime * this.RotationSpeed);
			}
			this.lastAgentPosition = vector2;
		}

		// Token: 0x06008643 RID: 34371 RVA: 0x002F617C File Offset: 0x002F437C
		private bool IsMovingCheck()
		{
			bool moving = this.moving;
			this.moving = true;
			if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance && (!this.agent.hasPath || this.agent.velocity.sqrMagnitude == 0f))
			{
				if (!this.reachedDestination)
				{
					this.OnReachDestination();
				}
				this.moving = false;
			}
			if (moving != this.moving)
			{
				this.OnStartMoving();
			}
			return this.moving;
		}

		// Token: 0x06008644 RID: 34372 RVA: 0x002F620C File Offset: 0x002F440C
		protected virtual void OnReachDestination()
		{
			this.reachedDestination = true;
			this.animationClips.CrossFadeInFixedTime("Idle", 0.25f, 0f, false);
		}

		// Token: 0x06008645 RID: 34373 RVA: 0x002F6230 File Offset: 0x002F4430
		protected virtual void OnStartMoving()
		{
			this.reachedDestination = false;
			this.animationClips.CrossFadeInFixedTime(this.movementClip, 0.25f, 0f, false);
		}

		// Token: 0x04007F89 RID: 32649
		public FGroundFitter_Base TargetGroundFitter;

		// Token: 0x04007F8A RID: 32650
		[Range(0.5f, 50f)]
		public float RotationSpeed = 3f;

		// Token: 0x04007F8B RID: 32651
		[Range(0f, 1f)]
		[Tooltip("Moving Accordingly to rotation after acceleration")]
		public float DirectMovement = 0.8f;

		// Token: 0x04007F8C RID: 32652
		public float AnimationSpeedScale = 1f;

		// Token: 0x04007F8D RID: 32653
		private NavMeshAgent agent;

		// Token: 0x04007F8E RID: 32654
		private FIMSpace.Basics.FAnimationClips animationClips;

		// Token: 0x04007F90 RID: 32656
		private bool reachedDestination;

		// Token: 0x04007F91 RID: 32657
		private Vector3 lastAgentPosition;

		// Token: 0x04007F92 RID: 32658
		private string movementClip;

		// Token: 0x04007F93 RID: 32659
		private float dirMov;

		// Token: 0x04007F94 RID: 32660
		private float sd_dirMov;
	}
}
