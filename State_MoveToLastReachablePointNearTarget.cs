using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018BC RID: 6332
	public class State_MoveToLastReachablePointNearTarget : State_MoveToTarget
	{
		// Token: 0x060091EB RID: 37355 RVA: 0x0033F5B8 File Offset: 0x0033D7B8
		public static bool CanJumpFromPosToPos(global::BaseEntity owner, Vector3 ownerLocation, Vector3 targetPos)
		{
			return Mathf.Abs(targetPos.y - ownerLocation.y) <= 2.7f && Vector3.Distance(ownerLocation, targetPos) <= 7f && owner.CanSee(ownerLocation + 1f * Vector3.up, targetPos + 1f * Vector3.up);
		}

		// Token: 0x060091EC RID: 37356 RVA: 0x0033F628 File Offset: 0x0033D828
		public override EFSMStateStatus OnStateEnter()
		{
			if (!this.FindReachableLocation(out this.reachableDestination))
			{
				return EFSMStateStatus.Failure;
			}
			this.targetLock = base.Senses.LockCurrentTarget();
			base.Agent.deceleration.Value = 6f;
			return base.OnStateEnter();
		}

		// Token: 0x060091ED RID: 37357 RVA: 0x0033F668 File Offset: 0x0033D868
		private bool FindReachableLocation(out Vector3 location)
		{
			location = default(Vector3);
			global::BaseEntity baseEntity;
			if (base.Senses.FindTarget(out baseEntity))
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null)
				{
					if (basePlayer.isMounted)
					{
						return false;
					}
					Vector3 position = baseEntity.transform.position;
					if (Vector3.Distance(this.Owner.transform.position, position) > 50f)
					{
						return false;
					}
					Vector3? vector = null;
					Vector3 vector2;
					if (base.Agent.lastValidDestination != null && Vector3.Distance(base.Agent.lastValidDestination.Value, position) <= 7f && base.Agent.SamplePosition(base.Agent.lastValidDestination.Value, out vector2, 7f) && State_MoveToLastReachablePointNearTarget.CanJumpFromPosToPos(this.Owner, vector2, position))
					{
						vector = new Vector3?(vector2);
					}
					Vector3 vector3;
					if (vector == null && base.Agent.SamplePosition(position, out vector3, 7f) && State_MoveToLastReachablePointNearTarget.CanJumpFromPosToPos(this.Owner, vector3, position))
					{
						vector = new Vector3?(vector3);
					}
					if (vector == null)
					{
						return false;
					}
					location = vector.Value;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060091EE RID: 37358 RVA: 0x0033F79C File Offset: 0x0033D99C
		protected override bool GetMoveDestination(out Vector3 destination)
		{
			destination = this.reachableDestination;
			return true;
		}

		// Token: 0x060091EF RID: 37359 RVA: 0x0033F7AC File Offset: 0x0033D9AC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (Trans_TargetIsNearFire.Test(this.Owner, base.Senses, false))
			{
				float ratio = Mathx.RemapValClamped(Vector3.Distance(this.Owner.transform.position, this.reachableDestination), 4f, 16f, 0f, 1f);
				base.Agent.SetSpeedRatio(ratio, LimitedTurnNavAgent.Speeds.Sneak, LimitedTurnNavAgent.Speeds.Jog, 0);
			}
			else
			{
				base.Agent.SetSpeed(this.speed);
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x060091F0 RID: 37360 RVA: 0x0033F82C File Offset: 0x0033DA2C
		public override void OnStateExit()
		{
			base.OnStateExit();
			base.Senses.UnlockTarget(ref this.targetLock);
			base.Agent.deceleration.Reset();
		}

		// Token: 0x04008BD9 RID: 35801
		private const float maxHorizontalDist = 7f;

		// Token: 0x04008BDA RID: 35802
		private const float maxVerticalDist = 2.7f;

		// Token: 0x04008BDB RID: 35803
		private const float traceVerticalOffset = 1f;

		// Token: 0x04008BDC RID: 35804
		private Vector3 reachableDestination;

		// Token: 0x04008BDD RID: 35805
		private LockState.LockHandle targetLock;
	}
}
