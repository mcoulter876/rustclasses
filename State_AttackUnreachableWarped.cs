using System;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200189B RID: 6299
	[Serializable]
	public class State_AttackUnreachableWarped : FSMStateBase
	{
		// Token: 0x06009178 RID: 37240 RVA: 0x0033BEF4 File Offset: 0x0033A0F4
		public static bool SampleGroundPositionUnderTarget(LimitedTurnNavAgent agent, global::BasePlayer targetAsPlayer, out Vector3 projectedLocation)
		{
			if (targetAsPlayer.IsOnGround() && !targetAsPlayer.OnLadder())
			{
				projectedLocation = targetAsPlayer.transform.position;
				return true;
			}
			float radius = global::BasePlayer.GetRadius();
			RaycastHit raycastHit;
			bool result = agent.SampleGroundPositionWithPhysics(targetAsPlayer.transform.position, out raycastHit, 2f, radius * 0.5f, 1503731969);
			projectedLocation = raycastHit.point;
			return result;
		}

		// Token: 0x06009179 RID: 37241 RVA: 0x0033BF5C File Offset: 0x0033A15C
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (base.Senses.FindTarget(out baseEntity))
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null)
				{
					this.destination = baseEntity.transform.position;
					if (!State_AttackUnreachableWarped.SampleGroundPositionUnderTarget(base.Agent, basePlayer, out this.destination))
					{
						return EFSMStateStatus.Failure;
					}
					if (!State_MoveToLastReachablePointNearTarget.CanJumpFromPosToPos(this.Owner, this.Owner.transform.position, this.destination))
					{
						return EFSMStateStatus.Failure;
					}
					this.movementLock = base.Agent.Pause();
					this.didHit = false;
					this.elapsedTime = 0f;
					this.targetLock = base.Senses.LockCurrentTarget();
					this.Owner.GetComponent<NavMeshAgent>().enabled = false;
					this.animState = RootMotionPlayer.PlayServerState.TakeFromPool(this.animClip, this.Owner.transform);
					this.animState.warps = this.warps;
					this.animState.constrainToNavmesh = false;
					base.AnimPlayer.PlayServer(this.animState);
					this.SetPhase(State_AttackUnreachableWarped.Phase.PreJump);
					return base.OnStateEnter();
				}
			}
			return EFSMStateStatus.Failure;
		}

		// Token: 0x0600917A RID: 37242 RVA: 0x0033C070 File Offset: 0x0033A270
		private EFSMStateStatus SetPhase(State_AttackUnreachableWarped.Phase newPhase)
		{
			this.phase = newPhase;
			if (this.phase == State_AttackUnreachableWarped.Phase.Jump)
			{
				global::BaseEntity baseEntity;
				if (base.Senses.FindTarget(out baseEntity))
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer != null)
					{
						Vector3 vector;
						if (State_AttackUnreachableWarped.SampleGroundPositionUnderTarget(base.Agent, basePlayer, out vector))
						{
							this.destination = vector;
						}
						Vector3 position = this.Owner.transform.position;
						this.animState.initialRotation = Quaternion.LookRotation((this.destination - this.Owner.transform.position).WithY(0f));
						this.Owner.transform.rotation = this.animState.initialRotation;
						float num = this.animClip.zMotionCurve.Evaluate(this.jumpOnEnd) - this.animClip.zMotionCurve.Evaluate(this.jumpOnStart);
						float num2 = this.animClip.yMotionCurve.Evaluate(this.jumpOnEnd) - this.animClip.yMotionCurve.Evaluate(this.jumpOnStart);
						RootMotionPlayer.Warp warp = new RootMotionPlayer.Warp(this.jumpOnStart, this.jumpOnEnd, Vector3.one, 1f);
						warp.translationScale.z = Vector3.Distance(this.destination.WithY(0f), position.WithY(0f)) / num;
						warp.translationScale.y = (this.destination.y - position.y) / num2;
						this.warps[0] = warp;
						float num3 = this.animClip.zMotionCurve.Evaluate(this.jumpOffStart) - this.animClip.zMotionCurve.Evaluate(this.jumpOffEnd);
						float num4 = this.animClip.yMotionCurve.Evaluate(this.jumpOffStart) - this.animClip.yMotionCurve.Evaluate(this.jumpOffEnd);
						RootMotionPlayer.Warp warp2 = new RootMotionPlayer.Warp(this.jumpOffStart, this.jumpOffEnd, Vector3.one, 1f);
						warp2.translationScale.z = Vector3.Distance(this.destination.WithY(0f), position.WithY(0f)) / num3;
						warp2.translationScale.y = (this.destination.y - position.y) / num4;
						this.warps[1] = warp2;
						base.Agent.IsJumping = true;
						return EFSMStateStatus.None;
					}
				}
				return EFSMStateStatus.Failure;
			}
			if (this.phase == State_AttackUnreachableWarped.Phase.Attack)
			{
				global::BaseEntity baseEntity2;
				if (base.Senses.FindTarget(out baseEntity2))
				{
					global::BaseCombatEntity baseCombatEntity = baseEntity2 as global::BaseCombatEntity;
					if (baseCombatEntity != null && Vector3.Distance(this.Owner.transform.position, baseCombatEntity.transform.position) <= 1.7f)
					{
						this.didHit = true;
						baseCombatEntity.OnAttacked(35f, DamageType.Bite, this.Owner, false);
					}
					global::BasePlayer basePlayer2 = baseEntity2 as global::BasePlayer;
					if (basePlayer2 != null && Vector3.Distance(this.Owner.transform.position, basePlayer2.transform.position) <= 1f)
					{
						basePlayer2.DoPush(this.Owner.transform.forward * 10f + Vector3.up * 3f, false);
					}
				}
			}
			else if (this.phase == State_AttackUnreachableWarped.Phase.PostJumpBack)
			{
				base.Agent.IsJumping = false;
			}
			return EFSMStateStatus.None;
		}

		// Token: 0x0600917B RID: 37243 RVA: 0x0033C3DC File Offset: 0x0033A5DC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			this.elapsedTime += deltaTime;
			Vector3 a;
			if (!base.Senses.FindTargetPosition(out a))
			{
				return EFSMStateStatus.Failure;
			}
			if (this.phase == State_AttackUnreachableWarped.Phase.PreJump)
			{
				Quaternion to = Quaternion.LookRotation((a - this.Owner.transform.position).WithY(0f));
				this.animState.initialRotation = Quaternion.RotateTowards(this.animState.initialRotation, to, Time.deltaTime * 60f);
				this.Owner.transform.rotation = this.animState.initialRotation;
				if (this.elapsedTime >= this.jumpOnStart && this.SetPhase(State_AttackUnreachableWarped.Phase.Jump) == EFSMStateStatus.Failure)
				{
					return EFSMStateStatus.Failure;
				}
			}
			if (this.phase == State_AttackUnreachableWarped.Phase.Jump && this.elapsedTime >= this.jumpOnEnd)
			{
				this.SetPhase(State_AttackUnreachableWarped.Phase.Attack);
			}
			if (this.phase == State_AttackUnreachableWarped.Phase.Attack && this.elapsedTime > this.jumpOffStart)
			{
				this.SetPhase(State_AttackUnreachableWarped.Phase.JumpBack);
			}
			if (this.phase == State_AttackUnreachableWarped.Phase.JumpBack && this.elapsedTime >= this.jumpOffEnd)
			{
				this.SetPhase(State_AttackUnreachableWarped.Phase.PostJumpBack);
			}
			if (this.elapsedTime < this.animClip.inPlaceAnimation.length - 0.25f)
			{
				return base.OnStateUpdate(deltaTime);
			}
			if (!this.didHit)
			{
				return EFSMStateStatus.Failure;
			}
			return EFSMStateStatus.Success;
		}

		// Token: 0x0600917C RID: 37244 RVA: 0x0033C524 File Offset: 0x0033A724
		public override void OnStateExit()
		{
			base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, true);
			this.Owner.GetComponent<NavMeshAgent>().enabled = true;
			base.Senses.UnlockTarget(ref this.targetLock);
			base.Agent.Unpause(ref this.movementLock);
			if (this.phase != State_AttackUnreachableWarped.Phase.PostJumpBack)
			{
				base.Agent.IsJumping = false;
			}
			base.OnStateExit();
		}

		// Token: 0x04008B4E RID: 35662
		public float jumpOnStart = 1.03f;

		// Token: 0x04008B4F RID: 35663
		public float jumpOnEnd = 1.63f;

		// Token: 0x04008B50 RID: 35664
		public float jumpOffStart = 2.9f;

		// Token: 0x04008B51 RID: 35665
		public float jumpOffEnd = 3.47f;

		// Token: 0x04008B52 RID: 35666
		public float totalDuration = 3.6f;

		// Token: 0x04008B53 RID: 35667
		private const float groundCheckDistance = 2f;

		// Token: 0x04008B54 RID: 35668
		private const float damage = 35f;

		// Token: 0x04008B55 RID: 35669
		private const float meleeAttackRange = 1.7f;

		// Token: 0x04008B56 RID: 35670
		private const DamageType damageType = DamageType.Bite;

		// Token: 0x04008B57 RID: 35671
		public global::RootMotionData animClip;

		// Token: 0x04008B58 RID: 35672
		private float elapsedTime;

		// Token: 0x04008B59 RID: 35673
		private LockState.LockHandle targetLock;

		// Token: 0x04008B5A RID: 35674
		private LockState.LockHandle movementLock;

		// Token: 0x04008B5B RID: 35675
		private State_AttackUnreachableWarped.Phase phase;

		// Token: 0x04008B5C RID: 35676
		private RootMotionPlayer.Warp[] warps = new RootMotionPlayer.Warp[2];

		// Token: 0x04008B5D RID: 35677
		private RootMotionPlayer.PlayServerState animState;

		// Token: 0x04008B5E RID: 35678
		private Vector3 destination;

		// Token: 0x04008B5F RID: 35679
		private bool didHit;

		// Token: 0x0200189C RID: 6300
		private enum Phase
		{
			// Token: 0x04008B61 RID: 35681
			PreJump,
			// Token: 0x04008B62 RID: 35682
			Jump,
			// Token: 0x04008B63 RID: 35683
			Attack,
			// Token: 0x04008B64 RID: 35684
			JumpBack,
			// Token: 0x04008B65 RID: 35685
			PostJumpBack
		}
	}
}
