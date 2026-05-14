using System;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018BD RID: 6333
	[Serializable]
	public class State_AttackUnreachable : FSMStateBase
	{
		// Token: 0x060091F2 RID: 37362 RVA: 0x0033F860 File Offset: 0x0033DA60
		public static bool SampleGroundPositionUnderTarget(LimitedTurnNavAgent agent, global::BasePlayer targetAsPlayer, out Vector3 projectedLocation)
		{
			float radius = global::BasePlayer.GetRadius();
			RaycastHit raycastHit;
			bool result = agent.SampleGroundPositionWithPhysics(targetAsPlayer.transform.position, out raycastHit, 2f, radius, 1503731969);
			projectedLocation = raycastHit.point;
			return result;
		}

		// Token: 0x060091F3 RID: 37363 RVA: 0x0033F8A0 File Offset: 0x0033DAA0
		public override EFSMStateStatus OnStateEnter()
		{
			global::BaseEntity baseEntity;
			if (base.Senses.FindTarget(out baseEntity))
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null)
				{
					this.destination = baseEntity.transform.position;
					if (!basePlayer.IsOnGround() && !State_AttackUnreachable.SampleGroundPositionUnderTarget(base.Agent, basePlayer, out this.destination))
					{
						return EFSMStateStatus.Failure;
					}
					if (!State_MoveToLastReachablePointNearTarget.CanJumpFromPosToPos(this.Owner, this.Owner.transform.position, this.destination))
					{
						return EFSMStateStatus.Failure;
					}
					this.movementLock = base.Agent.Pause();
					this.elapsedTime = 0f;
					this.targetLock = base.Senses.LockCurrentTarget();
					this.animState = base.AnimPlayer.PlayServerAndTakeFromPool(this.animClip.inPlaceAnimation);
					this.Owner.GetComponent<NavMeshAgent>().enabled = false;
					this.SetPhase(State_AttackUnreachable.Phase.PreJump);
					return base.OnStateEnter();
				}
			}
			return EFSMStateStatus.Failure;
		}

		// Token: 0x060091F4 RID: 37364 RVA: 0x0033F984 File Offset: 0x0033DB84
		private void SetPhase(State_AttackUnreachable.Phase newPhase)
		{
			this.phase = newPhase;
			this.previousOffsetZ = this.animClip.zMotionCurve.Evaluate(this.elapsedTime);
			if (this.phase == State_AttackUnreachable.Phase.Jump)
			{
				global::BaseEntity baseEntity;
				if (base.Senses.FindTarget(out baseEntity))
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer != null)
					{
						State_AttackUnreachable.SampleGroundPositionUnderTarget(base.Agent, basePlayer, out this.destination);
					}
				}
				this.startLocation = this.Owner.transform.position;
				this.Owner.transform.rotation = Quaternion.LookRotation((this.destination - this.Owner.transform.position).WithY(0f));
				base.Agent.IsJumping = true;
				return;
			}
			if (this.phase == State_AttackUnreachable.Phase.Attack)
			{
				this.startRotation = this.Owner.transform.rotation;
				global::BaseEntity baseEntity2;
				if (base.Senses.FindTarget(out baseEntity2))
				{
					global::BaseCombatEntity baseCombatEntity = baseEntity2 as global::BaseCombatEntity;
					if (baseCombatEntity != null && Vector3.Distance(this.Owner.transform.position, baseCombatEntity.transform.position) <= 1.7f)
					{
						baseCombatEntity.OnAttacked(35f, DamageType.Bite, this.Owner, false);
					}
					global::BasePlayer basePlayer2 = baseEntity2 as global::BasePlayer;
					if (basePlayer2 != null && Vector3.Distance(this.Owner.transform.position, basePlayer2.transform.position) <= 1f)
					{
						basePlayer2.DoPush(this.Owner.transform.forward * 10f + Vector3.up * 3f, false);
						return;
					}
				}
			}
			else if (this.phase == State_AttackUnreachable.Phase.PostJumpBack)
			{
				base.Agent.IsJumping = false;
			}
		}

		// Token: 0x060091F5 RID: 37365 RVA: 0x0033FB44 File Offset: 0x0033DD44
		private Vector3 ThreePointLerp(Vector3 a, Vector3 b, Vector3 c, float t)
		{
			return Vector3.Lerp(Vector3.Lerp(a, b, t), Vector3.Lerp(b, c, t), t);
		}

		// Token: 0x060091F6 RID: 37366 RVA: 0x0033FB60 File Offset: 0x0033DD60
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			this.elapsedTime += deltaTime;
			float num = this.elapsedTime / Mathf.Max(this.animClip.inPlaceAnimation.length, 0.001f);
			if (this.phase == State_AttackUnreachable.Phase.PreJump)
			{
				Quaternion b = Quaternion.LookRotation((this.destination - this.Owner.transform.position).WithY(0f));
				this.Owner.transform.rotation = Quaternion.Slerp(this.Owner.transform.rotation, b, 2f * deltaTime);
				float num2 = this.animClip.zMotionCurve.Evaluate(this.elapsedTime);
				Vector3 b2 = this.Owner.transform.forward * (num2 - this.previousOffsetZ);
				this.previousOffsetZ = num2;
				this.Owner.transform.position += b2;
				if (num >= this.preJumpEnd)
				{
					this.SetPhase(State_AttackUnreachable.Phase.Jump);
				}
			}
			if (this.phase == State_AttackUnreachable.Phase.Jump)
			{
				Vector3 b3 = (this.startLocation + this.destination) * 0.5f;
				b3.y = Mathf.Max(this.startLocation.y, this.destination.y);
				float t = Mathx.RemapValClamped(num, this.preJumpEnd, this.jumpEnd, 0f, 1f);
				Vector3 position = this.ThreePointLerp(this.startLocation, b3, this.destination, t);
				this.Owner.transform.position = position;
				if (num >= this.jumpEnd)
				{
					this.SetPhase(State_AttackUnreachable.Phase.Attack);
				}
			}
			if (this.phase == State_AttackUnreachable.Phase.Attack)
			{
				this.Owner.transform.rotation = this.startRotation * Quaternion.AngleAxis(this.animClip.yRotationCurve.Evaluate(this.elapsedTime), Vector3.up);
				if (num > this.attackEnd)
				{
					this.SetPhase(State_AttackUnreachable.Phase.JumpBack);
				}
			}
			if (this.phase == State_AttackUnreachable.Phase.JumpBack)
			{
				Vector3 b4 = (this.startLocation + this.destination) * 0.5f;
				b4.y = Mathf.Max(this.startLocation.y, this.destination.y);
				float t2 = Mathx.RemapValClamped(num, this.attackEnd, this.jumpBackEnd, 0f, 1f);
				Vector3 position2 = this.ThreePointLerp(this.destination, b4, this.startLocation, t2);
				this.Owner.transform.position = position2;
				this.Owner.transform.rotation = Quaternion.LookRotation((this.startLocation - this.destination).WithY(0f));
				if (num >= this.jumpBackEnd)
				{
					this.SetPhase(State_AttackUnreachable.Phase.PostJumpBack);
				}
			}
			if (this.phase == State_AttackUnreachable.Phase.PostJumpBack)
			{
				float num3 = this.animClip.zMotionCurve.Evaluate(this.elapsedTime);
				Vector3 b5 = this.Owner.transform.forward * (num3 - this.previousOffsetZ);
				this.previousOffsetZ = num3;
				this.Owner.transform.position -= b5;
			}
			if (num >= this.postJumpBackEnd)
			{
				return EFSMStateStatus.Success;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x060091F7 RID: 37367 RVA: 0x0033FEAC File Offset: 0x0033E0AC
		public override void OnStateExit()
		{
			base.AnimPlayer.StopServerAndReturnToPool(ref this.animState, true);
			this.Owner.GetComponent<NavMeshAgent>().enabled = true;
			base.Senses.UnlockTarget(ref this.targetLock);
			base.Agent.Unpause(ref this.movementLock);
			if (this.phase != State_AttackUnreachable.Phase.PostJumpBack)
			{
				base.Agent.IsJumping = false;
			}
			base.OnStateExit();
		}

		// Token: 0x04008BDE RID: 35806
		public float preJumpEnd = 0.29f;

		// Token: 0x04008BDF RID: 35807
		public float jumpEnd = 0.395f;

		// Token: 0x04008BE0 RID: 35808
		public float attackEnd = 0.67f;

		// Token: 0x04008BE1 RID: 35809
		public float jumpBackEnd = 0.765f;

		// Token: 0x04008BE2 RID: 35810
		public float postJumpBackEnd = 0.95f;

		// Token: 0x04008BE3 RID: 35811
		private const float groundCheckDistance = 2f;

		// Token: 0x04008BE4 RID: 35812
		private const float damage = 35f;

		// Token: 0x04008BE5 RID: 35813
		private const float meleeAttackRange = 1.7f;

		// Token: 0x04008BE6 RID: 35814
		private const DamageType damageType = DamageType.Bite;

		// Token: 0x04008BE7 RID: 35815
		public global::RootMotionData animClip;

		// Token: 0x04008BE8 RID: 35816
		private Vector3 startLocation;

		// Token: 0x04008BE9 RID: 35817
		private Quaternion startRotation;

		// Token: 0x04008BEA RID: 35818
		private Vector3 destination;

		// Token: 0x04008BEB RID: 35819
		private float elapsedTime;

		// Token: 0x04008BEC RID: 35820
		private LockState.LockHandle targetLock;

		// Token: 0x04008BED RID: 35821
		private LockState.LockHandle movementLock;

		// Token: 0x04008BEE RID: 35822
		private State_AttackUnreachable.Phase phase;

		// Token: 0x04008BEF RID: 35823
		private float previousOffsetZ;

		// Token: 0x04008BF0 RID: 35824
		private RootMotionPlayer.PlayServerState animState;

		// Token: 0x020018BE RID: 6334
		private enum Phase
		{
			// Token: 0x04008BF2 RID: 35826
			PreJump,
			// Token: 0x04008BF3 RID: 35827
			Jump,
			// Token: 0x04008BF4 RID: 35828
			Attack,
			// Token: 0x04008BF5 RID: 35829
			JumpBack,
			// Token: 0x04008BF6 RID: 35830
			PostJumpBack
		}
	}
}
