using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D8 RID: 6360
	[Serializable]
	public class Trans_ElapsedTimeRandomized : Trans_ElapsedTime
	{
		// Token: 0x0600927C RID: 37500 RVA: 0x00341B54 File Offset: 0x0033FD54
		public override void OnStateEnter()
		{
			this.Duration = this.MinDuration + (double)UnityEngine.Random.value * (this.MaxDuration - this.MinDuration);
			base.OnStateEnter();
		}

		// Token: 0x04008C31 RID: 35889
		[SerializeField]
		public double MinDuration = 2.0;

		// Token: 0x04008C32 RID: 35890
		[SerializeField]
		public double MaxDuration = 6.0;
	}
}
