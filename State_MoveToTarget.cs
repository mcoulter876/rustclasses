using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018C7 RID: 6343
	[Serializable]
	public class State_MoveToTarget : FSMStateBase, IParametrized<global::BaseEntity>
	{
		// Token: 0x0600922C RID: 37420 RVA: 0x00340FA8 File Offset: 0x0033F1A8
		public void SetParameter(global::BaseEntity target)
		{
			base.Senses.TrySetTarget(target, true);
		}

		// Token: 0x0600922D RID: 37421 RVA: 0x00340FB8 File Offset: 0x0033F1B8
		public override EFSMStateStatus OnStateEnter()
		{
			base.Agent.ResetPath();
			base.Agent.desiredSwimDepth.Reset();
			base.Agent.shouldStopAtDestination = this.stopAtDestination;
			base.Agent.SetSpeed(this.speed);
			if (this.accelerationOverride > 0f)
			{
				base.Agent.acceleration.Value = this.accelerationOverride;
			}
			if (this.decelerationOverride > 0f)
			{
				base.Agent.deceleration.Value = this.decelerationOverride;
			}
			Vector3 newDestination;
			if (!this.GetMoveDestination(out newDestination) || !base.Agent.SetDestination(newDestination, false))
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateEnter();
		}

		// Token: 0x0600922E RID: 37422 RVA: 0x0034106C File Offset: 0x0033F26C
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (!base.Agent.IsFollowingPath && this.succeedWhenDestinationIsReached)
			{
				return EFSMStateStatus.Success;
			}
			Vector3 newDestination;
			if (!this.GetMoveDestination(out newDestination) || !base.Agent.SetDestination(newDestination, false))
			{
				return EFSMStateStatus.Failure;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x0600922F RID: 37423 RVA: 0x003410B4 File Offset: 0x0033F2B4
		public override void OnStateExit()
		{
			base.Agent.ResetPath();
			base.OnStateExit();
		}

		// Token: 0x06009230 RID: 37424 RVA: 0x003410C8 File Offset: 0x0033F2C8
		protected virtual bool GetMoveDestination(out Vector3 destination)
		{
			Vector3 vector;
			if (!base.Senses.FindTargetPosition(out vector))
			{
				destination = Vector3.zero;
				return false;
			}
			destination = vector;
			return true;
		}

		// Token: 0x04008C13 RID: 35859
		[SerializeField]
		public LimitedTurnNavAgent.Speeds speed = LimitedTurnNavAgent.Speeds.FullSprint;

		// Token: 0x04008C14 RID: 35860
		[SerializeField]
		public bool succeedWhenDestinationIsReached = true;

		// Token: 0x04008C15 RID: 35861
		[SerializeField]
		public bool stopAtDestination = true;

		// Token: 0x04008C16 RID: 35862
		[SerializeField]
		public float accelerationOverride;

		// Token: 0x04008C17 RID: 35863
		[SerializeField]
		public float decelerationOverride;
	}
}
