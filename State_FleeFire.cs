using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018AB RID: 6315
	[Serializable]
	public class State_FleeFire : State_Flee
	{
		// Token: 0x060091AB RID: 37291 RVA: 0x0033E00C File Offset: 0x0033C20C
		public override EFSMStateStatus OnStateEnter()
		{
			if (Time.timeAsDouble - this.timeOfLastExecution > 30.0)
			{
				this.numExecutions = 0;
			}
			this.timeOfLastExecution = Time.timeAsDouble;
			this.distance = 7f;
			this.desiredDistance = Mathx.RemapValClamped((float)this.numExecutions, 0f, (float)this.maxExecutionsBeforeMinDist, this.maxDistance, this.minDistance);
			this.numExecutions++;
			return base.OnStateEnter();
		}

		// Token: 0x060091AC RID: 37292 RVA: 0x0033E08C File Offset: 0x0033C28C
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			Vector3 b;
			if (base.Senses.FindTargetPosition(out b) && Time.timeAsDouble - this.timeOfLastExecution > 1.0 && Vector3.Distance(this.Owner.transform.position, b) > this.desiredDistance)
			{
				return EFSMStateStatus.Success;
			}
			return base.OnStateUpdate(deltaTime);
		}

		// Token: 0x04008BA1 RID: 35745
		private int numExecutions;

		// Token: 0x04008BA2 RID: 35746
		private int maxExecutionsBeforeMinDist = 2;

		// Token: 0x04008BA3 RID: 35747
		private float minDistance = 8f;

		// Token: 0x04008BA4 RID: 35748
		private float maxDistance = 20f;

		// Token: 0x04008BA5 RID: 35749
		private double timeOfLastExecution;
	}
}
