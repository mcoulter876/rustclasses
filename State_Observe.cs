using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200189A RID: 6298
	[Serializable]
	public class State_Observe : State_MoveToTarget
	{
		// Token: 0x06009175 RID: 37237 RVA: 0x0033BE50 File Offset: 0x0033A050
		public override EFSMStateStatus OnStateEnter()
		{
			EFSMStateStatus efsmstateStatus = base.OnStateEnter();
			if (efsmstateStatus == EFSMStateStatus.Failure)
			{
				return efsmstateStatus;
			}
			this.succeedWhenDestinationIsReached = false;
			this.stopAtDestination = false;
			base.Agent.deceleration.Value = 0.1f;
			base.Agent.SetSpeed(0f);
			this.startTime = Time.timeAsDouble;
			base.Agent.currentDeviation = 2f;
			return efsmstateStatus;
		}

		// Token: 0x06009176 RID: 37238 RVA: 0x0033BEBC File Offset: 0x0033A0BC
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (Time.timeAsDouble - this.startTime > 6.0)
			{
				base.Agent.SetSpeed(0.2f);
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x04008B4D RID: 35661
		private double startTime;
	}
}
